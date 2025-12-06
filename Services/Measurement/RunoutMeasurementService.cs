using System;
using System.Threading;
using System.Threading.Tasks;
using RunoutInspection.Communication.Converters;
using RunoutInspection.Core.Entities;
using RunoutInspection.Core.Enums;
using RunoutInspection.Core.Interfaces;
using RunoutInspection.Utils.Extensions;

namespace RunoutInspection.Services.Measurement
{
    /// 偏摆度测量服务
    /// 负责管理测量流程、协调各层依赖、执行业务逻辑
    /// 
    /// 正确的 P-P 模式测量流程（LG-1000）：
    /// 1. Preparing: 设置保持功能为 P-P 模式（Data ID 146 = 3）+ 执行复位（Data ID 88 = 1）
    /// 2. Measuring: 等待测量窗口（让螺丝旋转）
    /// 3. Completed: 读取 Data ID 1（P.V.值，在 P-P 模式下即偏摆度）
    public class RunoutMeasurementService
    {
        #region 私有字段

        // 依赖注入
        private readonly ISensorClient _sensorClient;    // 传感器通讯客户端
        private readonly IMeasurementRepository _measurementRepo; // 测量记录仓储
        private readonly IBitSpecRepository _specRepo;   // 批头规格仓储
        private readonly DeviceConfig _deviceConfig;     // 设备配置（含测量窗口时间）
        private readonly ILogger _logger;                // 日志记录器

        private MeasurementState _currentState;          // 当前测量状态
        private RunoutMeasurement _lastResult;           // 最后一次测量结果

        #endregion

        #region 公共属性

        /// 当前测量状态
        public MeasurementState CurrentState
        {
            get { return _currentState; }
            private set { _currentState = value; }
        }

        /// 最后一次测量结果（缓存）
        public RunoutMeasurement LastResult
        {
            get { return _lastResult; }
            private set { _lastResult = value; }
        }

        /// 是否处于空闲状态（可以开始新测量）
        public bool IsIdle => CurrentState == MeasurementState.Idle;

        /// 是否正在测量中
        public bool IsMeasuring => CurrentState == MeasurementState.Measuring;

        #endregion

        #region 事件定义

        /// 测量完成事件（成功或失败都会触发）
        public event EventHandler<MeasurementCompletedEventArgs> MeasurementCompleted;

        /// 状态改变事件（可选，用于 UI 实时更新）
        public event EventHandler<MeasurementStateChangedEventArgs> StateChanged;

        #endregion

        #region 构造函数

        /// 构造函数（依赖注入）
        public RunoutMeasurementService(
            ISensorClient sensorClient,
            IMeasurementRepository measurementRepo,
            IBitSpecRepository specRepo,
            DeviceConfig deviceConfig,
            ILogger logger)
        {
            _sensorClient = sensorClient ?? throw new ArgumentNullException(nameof(sensorClient));
            _measurementRepo = measurementRepo ?? throw new ArgumentNullException(nameof(measurementRepo));
            _specRepo = specRepo ?? throw new ArgumentNullException(nameof(specRepo));
            _deviceConfig = deviceConfig ?? throw new ArgumentNullException(nameof(deviceConfig));
            _logger = logger;

            _currentState = MeasurementState.Idle;

            _logger?.InfoFormat("RunoutMeasurementService 已创建，初始状态：{0}，测量窗口：{1}ms",
                _currentState, _deviceConfig.MeasurementWindow);
        }

        #endregion

        #region 核心测量方法

        /// <summary>
        /// 开始测量（异步）- P-P 模式正确流程
        /// 
        /// 流程：
        /// 1. Preparing: 复位（清峰谷值）
        /// 2. Measuring: 等待测量窗口（螺丝旋转）
        /// 3. Completed: 读取 P.V.（在 P-P 模式下即偏摆度）
        /// </summary>
        /// <param name="specId">批头规格 ID</param>
        /// <param name="cancellationToken">取消令牌</param>
        /// <returns>测量结果对象，失败返回 null</returns>
        public async Task<RunoutMeasurement> StartMeasurementAsync(
            int specId,
            CancellationToken cancellationToken = default)
        {
            byte deviceAddr = _deviceConfig.MT1DeviceAddress;

            try
            {
                _logger?.Begin("测量流程（P-P模式）");
                _logger?.InfoFormat("开始测量，规格ID={0}，设备地址={1}，测量窗口={2}ms",
                    specId, deviceAddr, _deviceConfig.MeasurementWindow);

                // ========== 步骤 1：前置验证（快速失败） ==========

                // 1.1 检查当前状态
                if (CurrentState != MeasurementState.Idle)
                {
                    string error = $"当前状态为 {CurrentState}，无法开始新测量";
                    _logger?.Warning(error);
                    throw new InvalidOperationException(error);
                }

                // 1.2 检查传感器连接
                if (!_sensorClient.IsConnected)
                {
                    string error = "传感器未连接，请先连接设备";
                    _logger?.Warning(error);
                    throw new InvalidOperationException(error);
                }

                _logger?.Debug("传感器连接正常");

                // 1.3 查询规格信息
                var spec = await _specRepo.GetByIdAsync(specId);

                if (spec == null)
                {
                    string error = $"规格 ID={specId} 不存在";
                    _logger?.ErrorFormat(error);
                    throw new ArgumentException(error, nameof(specId));
                }

                if (!spec.IsActive)
                {
                    string error = $"规格 '{spec.Name}' 未启用，无法使用";
                    _logger?.WarningFormat(error);
                    throw new ArgumentException(error, nameof(specId));
                }

                _logger?.InfoFormat("使用规格：{0}，允差范围：{1:F4}~{2:F4}mm",
                    spec.Name, spec.RunoutMin, spec.RunoutMax);

                // ========== 步骤 2：Preparing 阶段 - 设置 P-P 模式并复位 ==========

                ChangeState(MeasurementState.Preparing);

                // 2.1 设置保持功能为 P-P 模式（LG-1000 Data ID 146 = 3）
                _logger?.Info("【Preparing】正在设置保持功能为 P-P 模式（Data ID 146 = 3）...");

                try
                {
                    await _sensorClient.SetPPModeAsync(deviceAddr, cancellationToken);
                    _logger?.Info("✓ P-P 模式设置成功");
                }
                catch (Exception ex)
                {
                    _logger?.ErrorFormat(ex, "设置 P-P 模式失败：{0}", ex.Message);
                    throw new InvalidOperationException("设置保持功能失败：" + ex.Message, ex);
                }

                // 2.2 执行复位（清除峰谷保持值，LG-1000 Data ID 88 = 1）
                _logger?.Info("【Preparing】正在执行复位（清峰谷值，Data ID 88 = 1）...");

                try
                {
                    await _sensorClient.TriggerResetAsync(deviceAddr, cancellationToken);
                    _logger?.Info("✓ 复位成功，峰谷值已清除");
                }
                catch (Exception ex)
                {
                    _logger?.ErrorFormat(ex, "执行复位失败：{0}", ex.Message);
                    throw new InvalidOperationException("执行复位失败：" + ex.Message, ex);
                }

                // 2.3（可选）检查设备错误状态
                try
                {
                    ushort errorStatus = await _sensorClient.ReadErrorStatusAsync(deviceAddr, cancellationToken);
                    if (errorStatus != 0)
                    {
                        _logger?.WarningFormat("⚠ 设备存在错误状态：0x{0:X4}，继续测量但结果可能不准确", errorStatus);
                    }
                }
                catch (Exception ex)
                {
                    _logger?.WarningFormat("读取错误状态失败（非致命）：{0}", ex.Message);
                    // 不中断流程
                }

                // ========== 步骤 3：Measuring 阶段 - 等待测量窗口 ==========

                ChangeState(MeasurementState.Measuring);

                int windowMs = _deviceConfig.MeasurementWindow;
                _logger?.InfoFormat("【Measuring】等待测量窗口 {0}ms（螺丝应在此期间旋转）...", windowMs);

                // 等待测量窗口，期间 MT1 自动跟踪峰值和谷值
                await Task.Delay(windowMs, cancellationToken);

                _logger?.Info("✓ 测量窗口结束");

                // ========== 步骤 4：读取 P.V.（偏摆度） ==========

                _logger?.Info("正在读取 P.V. 判断值（Data ID 1）...");

                double runout;

                try
                {
                    // 在 P-P 模式下，P.V. 值 = 峰值 - 谷值 = 偏摆度
                    runout = await _sensorClient.ReadPVAsync(deviceAddr, cancellationToken);
                }
                catch (Exception ex)
                {
                    _logger?.ErrorFormat(ex, "读取 P.V. 失败：{0}", ex.Message);
                    throw new InvalidOperationException("读取偏摆度失败：" + ex.Message, ex);
                }

                _logger?.InfoFormat("✓ P.V.（偏摆度）= {0:F4} mm", runout);

                // 4.1 数据验证
                ValidateRunoutValue(runout);

                // ========== 步骤 5：判定 OK/NG ==========

                MeasurementResult result = JudgeResult(runout, spec);

                _logger?.InfoFormat("判定结果：{0}（允差：{1:F4}~{2:F4}mm）",
                    result, spec.RunoutMin, spec.RunoutMax);

                // ========== 步骤 6：构建测量记录对象 ==========

                var measurement = new RunoutMeasurement
                {
                    // 时间戳
                    MeasureTime = DateTime.Now,

                    // 规格信息（快照）
                    BitSpecId = spec.Id,
                    BitSpecName = spec.Name,

                    // 测量数据（P-P 模式下只有偏摆度，峰谷为 0）
                    //PeakValue = 0,      // P-P 模式不单独读取峰值
                    //ValleyValue = 0,    // P-P 模式不单独读取谷值
                    RunoutValue = runout,

                    // 允差信息（快照）
                    RunoutMin = spec.RunoutMin,
                    RunoutMax = spec.RunoutMax,

                    // 判定结果
                    Result = result,

                    // MT1 状态
                    Mt1OutputState = 0,
                    ErrorStatus = 0,

                    // 备注
                    Remark = "P-P模式测量"
                };

                _logger?.Debug("测量记录对象已创建");

                // ========== 步骤 7：保存到数据库 ==========

                bool saveSuccess = await SaveMeasurementAsync(measurement);

                if (!saveSuccess)
                {
                    _logger?.Warning("测量记录保存失败，但测量流程继续完成");
                }

                // ========== 步骤 8：状态切换与事件通知 ==========

                ChangeState(MeasurementState.Completed);

                // 缓存最后结果
                LastResult = measurement;

                // 触发测量完成事件
                OnMeasurementCompleted(new MeasurementCompletedEventArgs
                {
                    Success = true,
                    Result = measurement,
                    ErrorMessage = saveSuccess ? null : "测量成功但保存失败",
                    SavedToDatabase = saveSuccess
                });

                _logger?.Success("测量流程", $"{result}，偏摆度={runout:F4}mm");
                _logger?.Complete("测量流程");

                // ========== 步骤 9：自动重置状态 ==========

                // 延时 2 秒后自动切换回 Idle
                _ = Task.Run(async () =>
                {
                    try
                    {
                        await Task.Delay(2000, CancellationToken.None);
                        if (CurrentState == MeasurementState.Completed)
                        {
                            ResetToIdle();
                        }
                    }
                    catch { /* 忽略 */ }
                });

                // ========== 步骤 10：返回结果 ==========

                return measurement;
            }
            catch (InvalidOperationException ex)
            {
                // 业务规则异常
                _logger?.ErrorFormat(ex, "测量失败：{0}", ex.Message);
                HandleMeasurementError(ex, "测量失败：" + ex.Message);
                throw;
            }
            catch (ArgumentException ex)
            {
                // 参数错误
                _logger?.ErrorFormat(ex, "测量失败：{0}", ex.Message);
                HandleMeasurementError(ex, "测量失败：" + ex.Message);
                throw;
            }
            catch (OperationCanceledException)
            {
                // 用户取消
                _logger?.Warning("测量已取消");
                HandleMeasurementError(null, "测量已取消");
                throw;
            }
            catch (Exception ex)
            {
                // 未预期的异常
                _logger?.Exception(ex, "测量流程");
                HandleMeasurementError(ex, "测量过程中发生未预期的错误：" + ex.Message);
                throw;
            }
        }

        #endregion

        #region 状态管理方法

        /// 重置状态到 Idle（用于错误恢复或手动重置）
        public void ResetToIdle()
        {
            if (CurrentState == MeasurementState.Idle)
            {
                _logger?.Debug("状态已经是 Idle，无需重置");
                return;
            }

            ChangeState(MeasurementState.Idle);
            _logger?.Info("状态已重置为 Idle");
        }

        /// 检查是否可以开始测量
        /// 可以开始返回 true，否则返回 false
        public bool CanStartMeasurement()
        {
            if (CurrentState != MeasurementState.Idle)
            {
                _logger?.DebugFormat("无法开始测量：当前状态为 {0}", CurrentState);
                return false;
            }

            if (!_sensorClient.IsConnected)
            {
                _logger?.Debug("无法开始测量：传感器未连接");
                return false;
            }

            return true;
        }

        /// 获取当前状态
        /// 返回当前测量状态
        public MeasurementState GetCurrentState()
        {
            return CurrentState;
        }

        #endregion

        #region 私有辅助方法

        /// 改变状态并触发事件
        private void ChangeState(MeasurementState newState)
        {
            var oldState = CurrentState;

            if (oldState == newState)
                return;

            CurrentState = newState;

            _logger?.DebugFormat("状态切换：{0} → {1}", oldState, newState);

            // 触发状态改变事件
            StateChanged?.Invoke(this, new MeasurementStateChangedEventArgs
            {
                OldState = oldState,
                NewState = newState
            });
        }

        /// <summary>
        /// 验证偏摆度值的有效性（P-P 模式专用）
        /// </summary>
        /// <param name="runout">从 P.V. 读取的偏摆度值</param>
        private void ValidateRunoutValue(double runout)
        {
            // 1. 偏摆度不能为负值（P-P 模式下，峰值 - 谷值 >= 0）
            if (runout < 0)
            {
                string error = $"偏摆度数据异常：值为负（{runout:F4}mm），请检查设备模式是否为 P-P";
                _logger?.ErrorFormat(error);
                throw new InvalidOperationException(error);
            }

            // 2. 检查数值在合理范围内（0 ~ 10 mm）
            // 偏摆度是差值，正常不会超过传感器量程
            if (runout > 10.0)
            {
                string error = $"偏摆度超出量程：{runout:F4}mm（有效范围：0~10mm）";
                _logger?.ErrorFormat(error);
                throw new InvalidOperationException(error);
            }

            // 3. 异常值警告（不中断流程）
            if (runout > 5.0)
            {
                _logger?.WarningFormat("⚠ 偏摆度异常大：{0:F4}mm（请检查传感器或工件）", runout);
            }
            else if (runout < 0.001)
            {
                _logger?.WarningFormat("⚠ 偏摆度异常小：{0:F4}mm（可能未旋转或传感器故障）", runout);
            }
        }

        /// 判定测量结果（OK/NG）
        private MeasurementResult JudgeResult(double runout, ScrewBitSpec spec)
        {
            // 判断偏摆度是否在允差范围内（包含边界）
            if (runout >= spec.RunoutMin && runout <= spec.RunoutMax)
            {
                return MeasurementResult.OK;
            }
            else
            {
                return MeasurementResult.NG;
            }
        }

        /// 保存测量记录到数据库
        private async Task<bool> SaveMeasurementAsync(RunoutMeasurement measurement)
        {
            try
            {
                _logger?.Debug("正在保存测量记录到数据库...");

                long newId = await _measurementRepo.AddAsync(measurement);
                measurement.Id = newId;

                _logger?.InfoFormat("测量记录已保存，ID={0}", newId);
                return true;
            }
            catch (Exception ex)
            {
                // 保存失败不应该阻断测量流程
                _logger?.ErrorFormat(ex, "测量记录保存失败：{0}", ex.Message);
                return false;
            }
        }

        /// 处理测量错误（统一错误处理逻辑）
        private void HandleMeasurementError(Exception ex, string errorMessage)
        {
            // 切换状态到 Aborted（错误/中止）
            ChangeState(MeasurementState.Aborted);

            // 触发测量完成事件（失败）
            OnMeasurementCompleted(new MeasurementCompletedEventArgs
            {
                Success = false,
                Result = null,
                ErrorMessage = errorMessage,
                Exception = ex,
                SavedToDatabase = false
            });

            // 自动重置到 Idle（延时 3 秒）
            _ = Task.Run(async () =>
            {
                await Task.Delay(3000);
                if (CurrentState == MeasurementState.Aborted)
                {
                    ResetToIdle();
                }
            });
        }

        /// 触发测量完成事件
        private void OnMeasurementCompleted(MeasurementCompletedEventArgs e)
        {
            try
            {
                MeasurementCompleted?.Invoke(this, e);
                _logger?.DebugFormat("测量完成事件已触发，Success={0}", e.Success);
            }
            catch (Exception ex)
            {
                // 事件处理异常不应该影响主流程
                _logger?.WarningFormat("触发测量完成事件时发生异常：{0}", ex.Message);
            }
        }

        #endregion
    }

    #region 事件参数类

    /// 测量完成事件参数
    public class MeasurementCompletedEventArgs : EventArgs
    {
        /// 测量是否成功
        public bool Success { get; set; }

        /// 测量结果对象（成功时不为 null）
        public RunoutMeasurement Result { get; set; }

        /// 错误消息（失败时不为 null）
        public string ErrorMessage { get; set; }

        /// 异常对象（失败时可能不为 null）
        public Exception Exception { get; set; }

        /// 是否已保存到数据库
        public bool SavedToDatabase { get; set; }
    }

    /// 状态改变事件参数
    public class MeasurementStateChangedEventArgs : EventArgs
    {
        /// 旧状态
        public MeasurementState OldState { get; set; }

        /// 新状态
        public MeasurementState NewState { get; set; }
    }

    #endregion
}
