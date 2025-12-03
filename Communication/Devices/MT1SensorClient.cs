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
    /// MT1 传感器客户端
    /// 实现 ISensorClient 接口，封装与 OW-EN2/MT1 的所有通讯操作
    /// 将底层 ModbusTCP 协议转换为高级业务接口
    /// </summary>
    public class MT1SensorClient : ISensorClient, IDisposable
    {
        #region 私有字段

        private readonly ModbusTcpClient _modbus;
        private readonly ILogger _logger;
        private readonly byte _unitId;  // OW-EN2 模块的从站地址（Unit ID）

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

                bool success = await _modbus.ConnectAsync(ip, port, timeoutMs, cancellationToken);

                if (success)
                {
                    _logger?.InfoFormat("✓ MT1 传感器连接成功");
                }
                else
                {
                    _logger?.Warning("MT1 传感器连接失败");
                }

                return success;
            }
            catch (Exception ex)
            {
                _logger?.ErrorFormat(ex, "连接 MT1 传感器失败：{0}", ex.Message);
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
                _modbus.Disconnect();
                _logger?.InfoFormat("✓ MT1 传感器已断开连接");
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
        /// 清除 MT1 错误
        /// 对应 MT1 数据编号 32，写入 1 触发
        /// </summary>
        public async Task ClearErrorAsync(byte deviceAddr, CancellationToken cancellationToken = default)
        {
            await WriteTriggerCommandAsync(deviceAddr, MT1Constants.DATA_ERROR_CLEAR, "清除错误", cancellationToken);
        }

        /// <summary>
        /// 触发零点调整（零点偏移）
        /// 对应 MT1 数据编号 28，写入 1 触发
        /// </summary>
        public async Task TriggerZeroDriftAsync(byte deviceAddr, CancellationToken cancellationToken = default)
        {
            await WriteTriggerCommandAsync(deviceAddr, MT1Constants.DATA_ZERO_DRIFT, "零点漂移", cancellationToken);
        }

        /// <summary>
        /// 复位零点调整（零点偏移复位）
        /// 对应 MT1 数据编号 29，写入 1 触发
        /// </summary>
        public async Task ResetZeroDriftAsync(byte deviceAddr, CancellationToken cancellationToken = default)
        {
            await WriteTriggerCommandAsync(deviceAddr, MT1Constants.DATA_ZERO_RESET, "零点复位", cancellationToken);
        }

        /// <summary>
        /// 通常复位（测量复位 / 清除峰谷值）⭐
        /// 对应 MT1 数据编号 30，写入 1 触发
        /// 偏摆度测量流程必备：每次测量前执行此操作
        /// </summary>
        public async Task TriggerResetAsync(byte deviceAddr, CancellationToken cancellationToken = default)
        {
            await WriteTriggerCommandAsync(deviceAddr, MT1Constants.DATA_GENERAL_RESET, "通常复位（清峰谷）", cancellationToken);
        }

        /// <summary>
        /// 初始复位（恢复出厂初始状态，⚠️慎用）
        /// 对应 MT1 数据编号 31，写入 1 触发
        /// </summary>
        public async Task TriggerInitialResetAsync(byte deviceAddr, CancellationToken cancellationToken = default)
        {
            _logger?.Warning("⚠ 执行初始复位（可能清除用户配置），请确认此操作");
            await WriteTriggerCommandAsync(deviceAddr, MT1Constants.DATA_INITIAL_RESET, "初始复位", cancellationToken);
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

        #region MT1 模式配置

        /// <summary>
        /// 设置检测模式
        /// 对应 MT1 数据编号 140
        /// </summary>
        public async Task SetDetectionModeAsync(
            byte deviceAddr,
            DetectionMode mode,
            CancellationToken cancellationToken = default)
        {
            try
            {
                _logger?.InfoFormat("设置检测模式：{0}（设备={1}，数据编号={2}）",
                    mode, deviceAddr, MT1Constants.DATA_DETECTION_MODE);

                ushort regAddr = MT1Constants.BuildRegisterAddress(deviceAddr, MT1Constants.DATA_DETECTION_MODE);
                ushort modeValue = DataConverter.FromEnum(mode);

                await _modbus.WriteSingleRegisterAsync(_unitId, regAddr, modeValue, cancellationToken);

                _logger?.InfoFormat("✓ 检测模式设置成功：{0}（值={1}）", mode, modeValue);
            }
            catch (Exception ex)
            {
                _logger?.ErrorFormat(ex, "设置检测模式失败：{0}", ex.Message);
                throw;
            }
        }

        /// <summary>
        /// 设置响应时间
        /// 对应 MT1 数据编号 142
        /// </summary>
        public async Task SetResponseTimeAsync(
            byte deviceAddr,
            ResponseTime responseTime,
            CancellationToken cancellationToken = default)
        {
            try
            {
                _logger?.InfoFormat("设置响应时间：{0}（设备={1}，数据编号={2}）",
                    responseTime, deviceAddr, MT1Constants.DATA_RESPONSE_TIME);

                ushort regAddr = MT1Constants.BuildRegisterAddress(deviceAddr, MT1Constants.DATA_RESPONSE_TIME);
                ushort timeValue = DataConverter.FromEnum(responseTime);

                await _modbus.WriteSingleRegisterAsync(_unitId, regAddr, timeValue, cancellationToken);

                _logger?.InfoFormat("✓ 响应时间设置成功：{0}（值={1}）", responseTime, timeValue);
            }
            catch (Exception ex)
            {
                _logger?.ErrorFormat(ex, "设置响应时间失败：{0}", ex.Message);
                throw;
            }
        }

        #endregion
    }
}
