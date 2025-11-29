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
    public class RunoutMeasurementService
    {
        #region 私有字段

        //依赖注入
        private readonly ISensorClient _sensorClient;//传感器通讯客户端
        private readonly IMeasurementRepository _measurementRepo;//测量记录仓储
        private readonly IBitSpecRepository _specRepo;//批头规格仓储
        private readonly ILogger _logger;//日志记录器

        private MeasurementState _currentState;//当前测量状态
        private RunoutMeasurement _lastResult;//最后一次测量结果

        private const byte DEFAULT_DEVICE_ADDRESS = 1; // MT1 设备地址（默认为 1）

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
            ILogger logger)
        {
            _sensorClient = sensorClient ?? throw new ArgumentNullException(nameof(sensorClient));
            _measurementRepo = measurementRepo ?? throw new ArgumentNullException(nameof(measurementRepo));
            _specRepo = specRepo ?? throw new ArgumentNullException(nameof(specRepo));
            _logger = logger;

            _currentState = MeasurementState.Idle;

            _logger?.InfoFormat("RunoutMeasurementService 已创建，初始状态：{0}", _currentState);
        }

        #endregion

        #region 核心测量方法

        /// 开始测量（异步）
        /// <param name="specId">批头规格 ID</param>
        /// <param name="cancellationToken">取消令牌</param>
        /// <returns>测量结果对象，失败返回 null</returns>
        /// <exception cref="InvalidOperationException">当前状态不允许测量或传感器未连接</exception>
        /// <exception cref="ArgumentException">规格 ID 无效或规格未启用
   
        public async Task<RunoutMeasurement> StartMeasurementAsync(
            int specId,
            CancellationToken cancellationToken = default)
        {
            try
            {
                _logger?.Begin("测量流程");
                _logger?.InfoFormat("开始测量，规格 ID={0}", specId);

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

                // ========== 步骤 2：状态切换 ==========

                ChangeState(MeasurementState.Measuring);

                // ========== 步骤 3：读取传感器数据 ==========

                _logger?.Info("正在读取传感器峰谷值...");

                double peak, valley;

                try
                {
                    (peak, valley) = await _sensorClient.ReadPeakValleyAsync(
                        DEFAULT_DEVICE_ADDRESS,
                        cancellationToken);
                }
                catch (Exception ex)
                {
                    _logger?.ErrorFormat(ex, "读取传感器数据失败：{0}", ex.Message);
                    throw new InvalidOperationException("传感器通讯失败：" + ex.Message, ex);
                }

                _logger?.InfoFormat("读取成功，峰值={0:F4}mm，谷值={1:F4}mm", peak, valley);

                // 3.1 数据验证
                ValidateMeasurementData(peak, valley);

                // ========== 步骤 4：计算偏摆度 ==========

                double runout = peak - valley;

                // 逻辑检查（冗余但安全）
                if (runout < 0)
                {
                    _logger?.ErrorFormat("计算错误：偏摆度为负值（{0:F4}mm）", runout);
                    throw new InvalidOperationException("偏摆度计算异常");
                }

                _logger?.InfoFormat("偏摆度={0:F4}mm", runout);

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

                    // 测量数据
                    PeakValue = peak,
                    ValleyValue = valley,
                    RunoutValue = runout,

                    // 允差信息（快照）
                    RunoutMin = spec.RunoutMin,
                    RunoutMax = spec.RunoutMax,

                    // 判定结果
                    Result = result,

                    // MT1 状态（阶段 1 暂不填充）
                    Mt1OutputState = 0,
                    ErrorStatus = 0,

                    // 备注
                    Remark = string.Empty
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

                // 延时 2 秒后自动切换回 Idle（可选）
                _ = Task.Run(async () =>
                {
                    await Task.Delay(2000, cancellationToken);
                    if (CurrentState == MeasurementState.Completed)
                    {
                        ResetToIdle();
                    }
                });

                // ========== 步骤 10：返回结果 ==========

                return measurement;
            }
            catch (InvalidOperationException ex)
            {
                // 业务规则异常（状态错误、传感器未连接、数据异常）
                _logger?.ErrorFormat(ex, "测量失败：{0}", ex.Message);
                HandleMeasurementError(ex, "测量失败：" + ex.Message);
                throw;
            }
            catch (ArgumentException ex)
            {
                // 参数错误（规格不存在、规格未启用）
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

        /// 验证测量数据的有效性
        private void ValidateMeasurementData(double peak, double valley)
        {
            // 1. 检查峰值 >= 谷值（物理规律）
            if (peak < valley)
            {
                string error = $"传感器数据异常：峰值（{peak:F4}mm）< 谷值（{valley:F4}mm）";
                _logger?.ErrorFormat(error);
                throw new InvalidOperationException(error);
            }

            // 2. 检查数值在合理范围内（-10 ~ +10 mm）
            if (!DataConverter.IsValidMeasurement(peak))
            {
                string error = $"峰值超出量程：{peak:F4}mm（有效范围：-10~+10mm）";
                _logger?.ErrorFormat(error);
                throw new InvalidOperationException(error);
            }

            if (!DataConverter.IsValidMeasurement(valley))
            {
                string error = $"谷值超出量程：{valley:F4}mm（有效范围：-10~+10mm）";
                _logger?.ErrorFormat(error);
                throw new InvalidOperationException(error);
            }

            // 3. 检查偏摆度是否异常（警告级别）
            double runout = peak - valley;

            if (runout > 5.0)
            {
                _logger?.WarningFormat("偏摆度异常大：{0:F4}mm（请检查传感器或工件）", runout);
            }
            else if (runout < 0.001)
            {
                _logger?.WarningFormat("偏摆度异常小：{0:F4}mm（可能未旋转或传感器故障）", runout);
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
