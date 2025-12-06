using System;
using System.Threading;
using System.Threading.Tasks;
using RunoutInspection.Communication.Constants;
using RunoutInspection.Communication.Converters;
using RunoutInspection.Communication.Modbus;
using RunoutInspection.Core.Entities;
using RunoutInspection.Core.Enums;
using RunoutInspection.Core.Interfaces;
using RunoutInspection.Utils.Extensions;

namespace RunoutInspection.Communication.Devices
{
    /// <summary>
    /// LG-1000 传感器客户端（原 MT1）
    /// 实现 ISensorClient 接口，封装与 OW-EN2/LG-1000 的所有通讯操作
    /// 将底层 ModbusTCP 协议转换为高级业务接口
    /// 支持自动重连功能
    /// 
    /// ⚠️ 重要：本类已从 MT1 更新为 LG-1000 设备，地址映射已完全变更
    /// </summary>
    public class MT1SensorClient : ISensorClient, IDisposable
    {
        #region 私有字段

        private readonly ModbusTcpClient _modbus;
        private readonly ILogger _logger;
        private readonly byte _unitId;  // OW-EN2 模块的从站地址（Unit ID）

        // 自动重连相关字段
        private CancellationTokenSource _reconnectCts;
        private Task _reconnectTask;
        private readonly object _reconnectLock = new object();
        private bool _isAutoReconnecting;
        private bool _wasConnected;  // 用于检测连接丢失

        // 重连配置
        private string _targetIp;
        private int _targetPort;
        private int _targetTimeoutMs;
        private int _reconnectIntervalMs;
        private int _maxReconnectAttempts;
        private int _currentReconnectAttempt;

        #endregion

        #region 事件

        /// <summary>
        /// 连接状态变化事件
        /// </summary>
        public event EventHandler<ConnectionStateChangedEventArgs> ConnectionStateChanged;

        #endregion

        #region 构造函数与释放

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="unitId">OW-EN2 模块的 Modbus 从站地址（默认为1）</param>
        /// <param name="logger">日志记录器（可选）</param>
        public MT1SensorClient(byte unitId = ModbusConstants.DEFAULT_UNIT_ID, ILogger logger = null)
        {
            if (unitId == 0)
                throw new ArgumentException("Unit ID 不能为 0（0 被保留用于模块自身数据）", nameof(unitId));

            _unitId = unitId;
            _logger = logger;
            _modbus = new ModbusTcpClient(logger);

            _logger?.InfoFormat("MT1SensorClient 已创建，Unit ID={0}", unitId);
        }

        /// <summary>
        /// 释放资源
        /// </summary>
        public void Dispose()
        {
            StopAutoReconnect();
            _modbus?.Dispose();
            _logger?.DebugFormat("MT1SensorClient 已释放");
        }

        #endregion

        #region 连接管理

        /// <summary>
        /// 连接到 OW-EN2 模块
        /// </summary>
        /// <param name="ip">OW-EN2的IP地址</param>
        /// <param name="port">OW-EN2的TCP端口</param>
        /// <param name="timeoutMs">读写超时时间（毫秒），默认5000ms</param>
        /// <param name="cancellationToken">取消令牌</param>
        /// <returns>连接是否成功</returns>
        public async Task<bool> ConnectAsync(
            string ip,
            int port,
            int timeoutMs = 5000,
            CancellationToken cancellationToken = default)
        {
            try
            {
                _logger?.InfoFormat("正在连接 MT1 传感器：{0}:{1}（Unit ID={2}，超时={3}ms）", 
                    ip, port, _unitId, timeoutMs);

                // 保存连接参数（用于自动重连）
                _targetIp = ip;
                _targetPort = port;
                _targetTimeoutMs = timeoutMs;

                bool success = await _modbus.ConnectAsync(ip, port, timeoutMs, cancellationToken);

                if (success)
                {
                    _logger?.InfoFormat("✓ MT1 传感器连接成功");
                    _wasConnected = true;
                    _currentReconnectAttempt = 0;

                    // 触发连接成功事件
                    OnConnectionStateChanged(new ConnectionStateChangedEventArgs
                    {
                        IsConnected = true,
                        Reason = ConnectionStateReason.ManualConnectSuccess,
                        TargetIP = ip,
                        TargetPort = port
                    });
                }
                else
                {
                    _logger?.Warning("MT1 传感器连接失败");

                    // 触发连接失败事件
                    OnConnectionStateChanged(new ConnectionStateChangedEventArgs
                    {
                        IsConnected = false,
                        Reason = ConnectionStateReason.ManualConnectFailed,
                        TargetIP = ip,
                        TargetPort = port,
                        ErrorMessage = "连接超时或目标不可达"
                    });
                }

                return success;
            }
            catch (Exception ex)
            {
                _logger?.ErrorFormat(ex, "连接 MT1 传感器失败：{0}", ex.Message);

                // 触发连接失败事件
                OnConnectionStateChanged(new ConnectionStateChangedEventArgs
                {
                    IsConnected = false,
                    Reason = ConnectionStateReason.ManualConnectFailed,
                    TargetIP = ip,
                    TargetPort = port,
                    ErrorMessage = ex.Message
                });

                return false;
            }
        }

        /// <summary>
        /// 断开连接
        /// </summary>
        public async Task<bool> DisconnectAsync(
            string ip,
            int port,
            CancellationToken cancellationToken = default)
        {
            try
            {
                // 停止自动重连
                StopAutoReconnect();

                _modbus.Disconnect();
                _wasConnected = false;

                _logger?.InfoFormat("✓ MT1 传感器已断开连接");

                // 触发断开连接事件
                OnConnectionStateChanged(new ConnectionStateChangedEventArgs
                {
                    IsConnected = false,
                    Reason = ConnectionStateReason.ManualDisconnect,
                    TargetIP = ip,
                    TargetPort = port
                });

                return await Task.FromResult(true);
            }
            catch (Exception ex)
            {
                _logger?.ErrorFormat(ex, "断开连接失败：{0}", ex.Message);
                return false;
            }
        }

        /// <summary>
        /// 当前是否已连接
        /// </summary>
        public bool IsConnected => _modbus?.IsConnected ?? false;

        /// <summary>
        /// 是否正在自动重连中
        /// </summary>
        public bool IsAutoReconnecting
        {
            get
            {
                lock (_reconnectLock)
                {
                    return _isAutoReconnecting;
                }
            }
        }

        #endregion

        #region 自动重连

        /// <summary>
        /// 启动自动重连
        /// </summary>
        /// <param name="ip">目标IP地址</param>
        /// <param name="port">目标端口</param>
        /// <param name="timeoutMs">连接超时（毫秒）</param>
        /// <param name="reconnectIntervalMs">重连间隔（毫秒）</param>
        /// <param name="maxAttempts">最大重连次数（0=无限）</param>
        public void StartAutoReconnect(string ip, int port, int timeoutMs, int reconnectIntervalMs, int maxAttempts = 0)
        {
            lock (_reconnectLock)
            {
                if (_isAutoReconnecting)
                {
                    _logger?.Warning("自动重连已在运行中，忽略重复启动请求");
                    return;
                }

                _targetIp = ip;
                _targetPort = port;
                _targetTimeoutMs = timeoutMs;
                _reconnectIntervalMs = reconnectIntervalMs;
                _maxReconnectAttempts = maxAttempts;
                _currentReconnectAttempt = 0;
                _isAutoReconnecting = true;

                _reconnectCts = new CancellationTokenSource();
                _reconnectTask = Task.Run(() => AutoReconnectLoopAsync(_reconnectCts.Token));

                _logger?.InfoFormat("✓ 自动重连已启动：{0}:{1}，间隔={2}ms，最大次数={3}",
                    ip, port, reconnectIntervalMs, maxAttempts == 0 ? "无限" : maxAttempts.ToString());
            }
        }

        /// <summary>
        /// 停止自动重连
        /// </summary>
        public void StopAutoReconnect()
        {
            lock (_reconnectLock)
            {
                if (!_isAutoReconnecting)
                {
                    return;
                }

                _logger?.Info("正在停止自动重连...");

                try
                {
                    _reconnectCts?.Cancel();

                    // 等待重连任务结束（最多等待 3 秒）
                    if (_reconnectTask != null && !_reconnectTask.IsCompleted)
                    {
                        _reconnectTask.Wait(3000);
                    }
                }
                catch (Exception ex)
                {
                    _logger?.WarningFormat("停止自动重连时出现异常：{0}", ex.Message);
                }
                finally
                {
                    _reconnectCts?.Dispose();
                    _reconnectCts = null;
                    _reconnectTask = null;
                    _isAutoReconnecting = false;

                    _logger?.Info("✓ 自动重连已停止");

                    // 触发事件
                    OnConnectionStateChanged(new ConnectionStateChangedEventArgs
                    {
                        IsConnected = IsConnected,
                        Reason = ConnectionStateReason.AutoReconnectStopped,
                        TargetIP = _targetIp,
                        TargetPort = _targetPort
                    });
                }
            }
        }

        /// <summary>
        /// 自动重连循环（后台任务）
        /// </summary>
        private async Task AutoReconnectLoopAsync(CancellationToken ct)
        {
            _logger?.Info("自动重连监控任务已启动");

            while (!ct.IsCancellationRequested)
            {
                try
                {
                    // 检查连接状态
                    bool currentlyConnected = _modbus?.IsConnected ?? false;

                    // 检测连接丢失
                    if (_wasConnected && !currentlyConnected)
                    {
                        _logger?.Warning("⚠ 检测到连接丢失！");
                        _wasConnected = false;

                        // 触发连接丢失事件
                        OnConnectionStateChanged(new ConnectionStateChangedEventArgs
                        {
                            IsConnected = false,
                            Reason = ConnectionStateReason.ConnectionLost,
                            TargetIP = _targetIp,
                            TargetPort = _targetPort,
                            ErrorMessage = "网络连接丢失"
                        });
                    }

                    // 如果未连接，尝试重连
                    if (!currentlyConnected)
                    {
                        // 检查是否达到最大重连次数
                        if (_maxReconnectAttempts > 0 && _currentReconnectAttempt >= _maxReconnectAttempts)
                        {
                            _logger?.ErrorFormat("已达到最大重连次数（{0}），停止重连", _maxReconnectAttempts);

                            OnConnectionStateChanged(new ConnectionStateChangedEventArgs
                            {
                                IsConnected = false,
                                Reason = ConnectionStateReason.AutoReconnectFailed,
                                ReconnectAttempt = _currentReconnectAttempt,
                                TargetIP = _targetIp,
                                TargetPort = _targetPort,
                                ErrorMessage = $"已达到最大重连次数（{_maxReconnectAttempts}）"
                            });

                            break;  // 退出重连循环
                        }

                        _currentReconnectAttempt++;

                        _logger?.InfoFormat("尝试重连（第 {0} 次）：{1}:{2}",
                            _currentReconnectAttempt, _targetIp, _targetPort);

                        // 触发重连中事件
                        OnConnectionStateChanged(new ConnectionStateChangedEventArgs
                        {
                            IsConnected = false,
                            Reason = ConnectionStateReason.AutoReconnecting,
                            ReconnectAttempt = _currentReconnectAttempt,
                            TargetIP = _targetIp,
                            TargetPort = _targetPort
                        });

                        // 尝试连接
                        bool success = await _modbus.ConnectAsync(_targetIp, _targetPort, _targetTimeoutMs, ct);

                        if (success)
                        {
                            _logger?.InfoFormat("✓ 重连成功！（第 {0} 次尝试）", _currentReconnectAttempt);
                            _wasConnected = true;
                            _currentReconnectAttempt = 0;

                            // 触发重连成功事件
                            OnConnectionStateChanged(new ConnectionStateChangedEventArgs
                            {
                                IsConnected = true,
                                Reason = ConnectionStateReason.AutoReconnectSuccess,
                                ReconnectAttempt = _currentReconnectAttempt,
                                TargetIP = _targetIp,
                                TargetPort = _targetPort
                            });
                        }
                        else
                        {
                            _logger?.WarningFormat("重连失败（第 {0} 次），将在 {1}ms 后重试",
                                _currentReconnectAttempt, _reconnectIntervalMs);
                        }
                    }

                    // 等待指定间隔
                    await Task.Delay(_reconnectIntervalMs, ct);
                }
                catch (OperationCanceledException)
                {
                    _logger?.Debug("自动重连任务已取消");
                    break;
                }
                catch (Exception ex)
                {
                    _logger?.WarningFormat("自动重连过程中出现异常：{0}", ex.Message);

                    // 继续尝试，不退出循环
                    await Task.Delay(_reconnectIntervalMs, ct);
                }
            }

            _logger?.Info("自动重连监控任务已结束");
        }

        /// <summary>
        /// 触发连接状态变化事件
        /// </summary>
        private void OnConnectionStateChanged(ConnectionStateChangedEventArgs e)
        {
            try
            {
                ConnectionStateChanged?.Invoke(this, e);
            }
            catch (Exception ex)
            {
                _logger?.WarningFormat("触发 ConnectionStateChanged 事件时发生异常：{0}", ex.Message);
            }
        }

        #endregion

        #region MT1 测量值读取

        /// <summary>
        /// 读取判断值（P.V值）
        /// 对应 MT1 数据编号 1
        /// </summary>
        public async Task<double> ReadPVAsync(byte deviceAddr, CancellationToken cancellationToken = default)
        {
            return await ReadMeasurementValueAsync(deviceAddr, MT1Constants.DATA_PV, "P.V值", cancellationToken);
        }

        /// <summary>
        /// 读取实际值（R.V值）
        /// 对应 MT1 数据编号 3
        /// </summary>
        public async Task<double> ReadRVAsync(byte deviceAddr, CancellationToken cancellationToken = default)
        {
            return await ReadMeasurementValueAsync(deviceAddr, MT1Constants.DATA_RV, "R.V值", cancellationToken);
        }

        /// <summary>
        /// 读取运算值
        /// 对应 MT1 数据编号 5
        /// </summary>
        public async Task<double> ReadComputedValueAsync(byte deviceAddr, CancellationToken cancellationToken = default)
        {
            return await ReadMeasurementValueAsync(deviceAddr, MT1Constants.DATA_COMPUTED, "运算值", cancellationToken);
        }

        /// <summary>
        /// 读取峰值
        /// 对应 MT1 数据编号 7
        /// </summary>
        public async Task<double> ReadPeakValueAsync(byte deviceAddr, CancellationToken cancellationToken = default)
        {
            return await ReadMeasurementValueAsync(deviceAddr, MT1Constants.DATA_PEAK, "峰值", cancellationToken);
        }

        /// <summary>
        /// 读取谷值
        /// 对应 MT1 数据编号 9
        /// </summary>
        public async Task<double> ReadValleyValueAsync(byte deviceAddr, CancellationToken cancellationToken = default)
        {
            return await ReadMeasurementValueAsync(deviceAddr, MT1Constants.DATA_VALLEY, "谷值", cancellationToken);
        }

        /// <summary>
        /// 一次读取峰值和谷值（性能优化）⭐
        /// 假设数据编号 7 和 9 在寄存器地址上连续（需实测验证）
        /// 如果不连续，此方法会失败，需要分两次读取
        /// </summary>
        public async Task<(double peak, double valley)> ReadPeakValleyAsync(
            byte deviceAddr,
            CancellationToken cancellationToken = default)
        {
            try
            {
                _logger?.DebugFormat("一次读取峰值+谷值（设备地址={0}）", deviceAddr);

                // 从峰值地址开始读取 4 个寄存器（峰值2个 + 谷值2个）
                ushort regAddr = MT1Constants.BuildRegisterAddress(deviceAddr, MT1Constants.DATA_PEAK);

                ushort[] registers = await _modbus.ReadHoldingRegistersAsync(
                    _unitId, regAddr, MT1Constants.REG_COUNT_PEAK_VALLEY, cancellationToken);

                // 解析峰值（前2个寄存器）
                double peak = DataConverter.ToDouble(new[] { registers[0], registers[1] });

                // 解析谷值（后2个寄存器）
                double valley = DataConverter.ToDouble(new[] { registers[2], registers[3] });

                _logger?.InfoFormat("✓ 峰值={0:F4}mm，谷值={1:F4}mm", peak, valley);

                return (peak, valley);
            }
            catch (Exception ex)
            {
                _logger?.WarningFormat("一次读取峰谷值失败（可能不连续），改为分两次读取：{0}", ex.Message);

                // 降级方案：分两次读取
                double peak = await ReadPeakValueAsync(deviceAddr, cancellationToken);
                double valley = await ReadValleyValueAsync(deviceAddr, cancellationToken);

                return (peak, valley);
            }
        }

        /// <summary>
        /// 读取测量值的通用方法（32位浮点数）
        /// </summary>
        private async Task<double> ReadMeasurementValueAsync(
            byte deviceAddr,
            byte dataNumber,
            string description,
            CancellationToken cancellationToken)
        {
            try
            {
                _logger?.DebugFormat("读取{0}（设备={1}，数据编号={2}）", description, deviceAddr, dataNumber);

                ushort regAddr = MT1Constants.BuildRegisterAddress(deviceAddr, dataNumber);

                ushort[] registers = await _modbus.ReadHoldingRegistersAsync(
                    _unitId, regAddr, MT1Constants.REG_COUNT_32BIT, cancellationToken);

                double value = DataConverter.ToDouble(registers);

                _logger?.DebugFormat("✓ {0}={1:F4}mm", description, value);

                return value;
            }
            catch (Exception ex)
            {
                _logger?.ErrorFormat(ex, "读取{0}失败：{1}", description, ex.Message);
                throw;
            }
        }

        #endregion

        #region MT1 状态读取

        /// <summary>
        /// 读取控制输出状态
        /// 对应 MT1 数据编号 11
        /// </summary>
        public async Task<ControlOutputState> ReadOutputStateAsync(
            byte deviceAddr,
            CancellationToken cancellationToken = default)
        {
            try
            {
                _logger?.DebugFormat("读取控制输出状态（设备={0}，数据编号={1}）",
                    deviceAddr, MT1Constants.DATA_OUTPUT_STATE);

                ushort regAddr = MT1Constants.BuildRegisterAddress(deviceAddr, MT1Constants.DATA_OUTPUT_STATE);

                ushort[] registers = await _modbus.ReadHoldingRegistersAsync(
                    _unitId, regAddr, MT1Constants.REG_COUNT_16BIT, cancellationToken);

                ControlOutputState state = DataConverter.ToEnumSafe<ControlOutputState>(
                    registers[0], ControlOutputState.Unknown);

                _logger?.InfoFormat("✓ 控制输出状态：{0}（{1}）", state, registers[0]);

                return state;
            }
            catch (Exception ex)
            {
                _logger?.ErrorFormat(ex, "读取控制输出状态失败：{0}", ex.Message);
                throw;
            }
        }

        /// <summary>
        /// 读取错误状态
        /// 对应 MT1 数据编号 12
        /// </summary>
        public async Task<ushort> ReadErrorStatusAsync(
            byte deviceAddr,
            CancellationToken cancellationToken = default)
        {
            try
            {
                _logger?.DebugFormat("读取错误状态（设备={0}，数据编号={1}）",
                    deviceAddr, MT1Constants.DATA_ERROR_STATUS);

                ushort regAddr = MT1Constants.BuildRegisterAddress(deviceAddr, MT1Constants.DATA_ERROR_STATUS);

                ushort[] registers = await _modbus.ReadHoldingRegistersAsync(
                    _unitId, regAddr, MT1Constants.REG_COUNT_16BIT, cancellationToken);

                ushort errorStatus = registers[0];

                if (errorStatus != 0)
                {
                    _logger?.WarningFormat("⚠ 设备错误状态：0x{0:X4}（位标志）", errorStatus);
                }
                else
                {
                    _logger?.DebugFormat("✓ 无错误（错误状态=0）");
                }

                return errorStatus;
            }
            catch (Exception ex)
            {
                _logger?.ErrorFormat(ex, "读取错误状态失败：{0}", ex.Message);
                throw;
            }
        }

        #endregion

        #region MT1 控制操作

        /// <summary>
        /// 触发零点调整（归零）
        /// 对应 LG-1000 数据编号 86，写入 1 触发
        /// 功能：将当前测量值强制设为 0
        /// </summary>
        public async Task TriggerZeroDriftAsync(byte deviceAddr, CancellationToken cancellationToken = default)
        {
            await WriteTriggerCommandAsync(deviceAddr, MT1Constants.DATA_ZERO_DRIFT, "零点漂移", cancellationToken);
        }

        /// <summary>
        /// 复位零点调整（取消归零）
        /// 对应 LG-1000 数据编号 87，写入 1 触发
        /// 功能：取消零点漂移，恢复原始测量值
        /// </summary>
        public async Task ResetZeroDriftAsync(byte deviceAddr, CancellationToken cancellationToken = default)
        {
            await WriteTriggerCommandAsync(deviceAddr, MT1Constants.DATA_ZERO_RESET, "零点复位", cancellationToken);
        }

        /// <summary>
        /// 执行复位（测量复位 / 清除峰谷保持值）⭐⭐⭐
        /// 对应 LG-1000 数据编号 88，写入 1 触发
        /// 偏摆度测量流程必备：每次测量新螺丝前必须执行此操作！
        /// </summary>
        public async Task TriggerResetAsync(byte deviceAddr, CancellationToken cancellationToken = default)
        {
            await WriteTriggerCommandAsync(deviceAddr, MT1Constants.DATA_GENERAL_RESET, "执行复位（清峰谷）", cancellationToken);
        }

        /// <summary>
        /// 写入触发命令的通用方法
        /// </summary>
        private async Task WriteTriggerCommandAsync(
            byte deviceAddr,
            byte dataNumber,
            string description,
            CancellationToken cancellationToken)
        {
            try
            {
                _logger?.InfoFormat("执行：{0}（设备={1}，数据编号={2}）", description, deviceAddr, dataNumber);

                ushort regAddr = MT1Constants.BuildRegisterAddress(deviceAddr, dataNumber);

                await _modbus.WriteSingleRegisterAsync(
                    _unitId, regAddr, MT1Constants.TRIGGER_VALUE, cancellationToken);

                _logger?.InfoFormat("✓ {0} 执行成功", description);
            }
            catch (Exception ex)
            {
                _logger?.ErrorFormat(ex, "{0} 执行失败：{1}", description, ex.Message);
                throw;
            }
        }

        #endregion

        #region LG-1000 模式配置

        /// <summary>
        /// 设置保持功能模式⭐⭐⭐
        /// 对应 LG-1000 数据编号 146
        /// 
        /// 模式值：
        /// - 0: 样本保持（OFF，实时值）
        /// - 1: 峰值保持
        /// - 2: 谷值保持
        /// - 3: 峰-峰保持（P-P模式）⭐ 偏摆度测量必须使用
        /// - 4: 自动峰值保持
        /// - 5: 自动谷值保持
        /// </summary>
        /// <param name="deviceAddr">设备地址</param>
        /// <param name="holdMode">保持模式值（推荐使用 MT1Constants.HOLD_MODE_PP = 3）</param>
        /// <param name="cancellationToken">取消令牌</param>
        public async Task SetHoldModeAsync(
            byte deviceAddr,
            ushort holdMode,
            CancellationToken cancellationToken = default)
        {
            try
            {
                string modeDesc = GetHoldModeDescription(holdMode);
                _logger?.InfoFormat("设置保持功能：{0}（设备={1}，数据编号={2}）",
                    modeDesc, deviceAddr, MT1Constants.DATA_HOLD_MODE);

                ushort regAddr = MT1Constants.BuildRegisterAddress(deviceAddr, MT1Constants.DATA_HOLD_MODE);

                await _modbus.WriteSingleRegisterAsync(_unitId, regAddr, holdMode, cancellationToken);

                _logger?.InfoFormat("✓ 保持功能设置成功：{0}（值={1}）", modeDesc, holdMode);
            }
            catch (Exception ex)
            {
                _logger?.ErrorFormat(ex, "设置保持功能失败：{0}", ex.Message);
                throw;
            }
        }

        /// <summary>
        /// 设置为 P-P 模式（偏摆度测量必备）⭐⭐⭐
        /// 便捷方法，等同于 SetHoldModeAsync(deviceAddr, MT1Constants.HOLD_MODE_PP)
        /// </summary>
        public async Task SetPPModeAsync(byte deviceAddr, CancellationToken cancellationToken = default)
        {
            await SetHoldModeAsync(deviceAddr, MT1Constants.HOLD_MODE_PP, cancellationToken);
        }

        /// <summary>
        /// 读取显示位数设置（用于确定数值换算倍率）
        /// 对应 LG-1000 数据编号 129
        /// </summary>
        /// <returns>显示位数值（0-4），用于 MT1Constants.GetScaleFactor() 换算</returns>
        public async Task<int> ReadDisplayDigitsAsync(
            byte deviceAddr,
            CancellationToken cancellationToken = default)
        {
            try
            {
                _logger?.DebugFormat("读取显示位数（设备={0}，数据编号={1}）",
                    deviceAddr, MT1Constants.DATA_DISPLAY_DIGITS);

                ushort regAddr = MT1Constants.BuildRegisterAddress(deviceAddr, MT1Constants.DATA_DISPLAY_DIGITS);

                ushort[] registers = await _modbus.ReadHoldingRegistersAsync(
                    _unitId, regAddr, MT1Constants.REG_COUNT_16BIT, cancellationToken);

                int digits = registers[0];
                double scaleFactor = MT1Constants.GetScaleFactor(digits);

                _logger?.InfoFormat("✓ 显示位数={0}，换算因子={1}", digits, scaleFactor);

                return digits;
            }
            catch (Exception ex)
            {
                _logger?.ErrorFormat(ex, "读取显示位数失败：{0}", ex.Message);
                throw;
            }
        }

        /// <summary>
        /// 读取特殊错误输出状态
        /// 对应 LG-1000 数据编号 27
        /// </summary>
        /// <returns>
        /// 0: PV正常输出
        /// 1: PV无效输出
        /// 2: PV超过显示屏上限值
        /// 3: PV超过显示屏下限值
        /// </returns>
        public async Task<ushort> ReadSpecialErrorAsync(
            byte deviceAddr,
            CancellationToken cancellationToken = default)
        {
            try
            {
                _logger?.DebugFormat("读取特殊错误状态（设备={0}，数据编号={1}）",
                    deviceAddr, MT1Constants.DATA_SPECIAL_ERROR);

                ushort regAddr = MT1Constants.BuildRegisterAddress(deviceAddr, MT1Constants.DATA_SPECIAL_ERROR);

                ushort[] registers = await _modbus.ReadHoldingRegistersAsync(
                    _unitId, regAddr, MT1Constants.REG_COUNT_16BIT, cancellationToken);

                ushort specialError = registers[0];

                if (specialError != MT1Constants.SPECIAL_ERROR_NORMAL)
                {
                    _logger?.WarningFormat("⚠ 特殊错误状态：{0}", GetSpecialErrorDescription(specialError));
                }
                else
                {
                    _logger?.DebugFormat("✓ PV正常输出");
                }

                return specialError;
            }
            catch (Exception ex)
            {
                _logger?.ErrorFormat(ex, "读取特殊错误状态失败：{0}", ex.Message);
                throw;
            }
        }

        /// <summary>
        /// 获取保持模式的描述
        /// </summary>
        private static string GetHoldModeDescription(ushort holdMode)
        {
            switch (holdMode)
            {
                case MT1Constants.HOLD_MODE_OFF: return "样本保持(OFF)";
                case MT1Constants.HOLD_MODE_PEAK: return "峰值保持";
                case MT1Constants.HOLD_MODE_VALLEY: return "谷值保持";
                case MT1Constants.HOLD_MODE_PP: return "P-P保持⭐";
                case 4: return "自动峰值保持";
                case 5: return "自动谷值保持";
                default: return $"未知模式({holdMode})";
            }
        }

        /// <summary>
        /// 获取特殊错误的描述
        /// </summary>
        private static string GetSpecialErrorDescription(ushort specialError)
        {
            switch (specialError)
            {
                case MT1Constants.SPECIAL_ERROR_NORMAL: return "PV正常输出";
                case MT1Constants.SPECIAL_ERROR_INVALID: return "PV无效输出";
                case MT1Constants.SPECIAL_ERROR_OVER_HIGH: return "PV超过显示屏上限值";
                case MT1Constants.SPECIAL_ERROR_OVER_LOW: return "PV超过显示屏下限值";
                default: return $"未知错误({specialError})";
            }
        }

        #endregion

        #region 兼容性方法（已废弃）

        /// <summary>
        /// ❌ 已废弃：设置检测模式
        /// LG-1000 使用 SetHoldModeAsync 替代
        /// </summary>
        [Obsolete("LG-1000 不支持此方法，请使用 SetHoldModeAsync 或 SetPPModeAsync", true)]
        public Task SetDetectionModeAsync(byte deviceAddr, DetectionMode mode, CancellationToken cancellationToken = default)
        {
            throw new NotSupportedException("LG-1000 不支持 SetDetectionModeAsync，请使用 SetHoldModeAsync 或 SetPPModeAsync");
        }

        /// <summary>
        /// ❌ 已废弃：设置响应时间
        /// LG-1000 不支持此功能
        /// </summary>
        [Obsolete("LG-1000 不支持此方法", true)]
        public Task SetResponseTimeAsync(byte deviceAddr, ResponseTime responseTime, CancellationToken cancellationToken = default)
        {
            throw new NotSupportedException("LG-1000 不支持 SetResponseTimeAsync");
        }

        /// <summary>
        /// ❌ 已废弃：清除错误
        /// LG-1000 没有直接的清除错误功能
        /// </summary>
        [Obsolete("LG-1000 不支持此方法", true)]
        public Task ClearErrorAsync(byte deviceAddr, CancellationToken cancellationToken = default)
        {
            throw new NotSupportedException("LG-1000 不支持 ClearErrorAsync");
        }

        /// <summary>
        /// ❌ 已废弃：初始复位
        /// LG-1000 没有初始复位功能
        /// </summary>
        [Obsolete("LG-1000 不支持此方法", true)]
        public Task TriggerInitialResetAsync(byte deviceAddr, CancellationToken cancellationToken = default)
        {
            throw new NotSupportedException("LG-1000 不支持 TriggerInitialResetAsync");
        }

        #endregion
    }
}
