using System;

namespace RunoutInspection.Communication.Modbus
{
    /// <summary>
    /// ModbusTCP 协议常量定义
    /// 包含功能码、默认配置、错误码等标准定义
    /// </summary>
    public static class ModbusConstants
    {
        #region 协议基础常量

        /// <summary>
        /// ModbusTCP 协议标识符（固定值）
        /// </summary>
        public const ushort PROTOCOL_ID = 0x0000;

        /// <summary>
        /// ModbusTCP 默认端口号
        /// </summary>
        public const int DEFAULT_PORT = 64000;

        /// <summary>
        /// 默认超时时间（毫秒）
        /// </summary>
        public const int DEFAULT_TIMEOUT_MS = 3000;

        /// <summary>
        /// 默认从站地址（Unit ID）
        /// 对于 OW-EN2 模块，通常为 1
        /// </summary>
        public const byte DEFAULT_UNIT_ID = 1;

        #endregion

        #region MBAP Header 结构

        /// <summary>
        /// MBAP Header 长度（字节）
        /// Transaction ID (2) + Protocol ID (2) + Length (2) + Unit ID (1) = 7
        /// </summary>
        public const int MBAP_HEADER_LENGTH = 7;

        /// <summary>
        /// 事务ID字段偏移（字节）
        /// </summary>
        public const int OFFSET_TRANSACTION_ID = 0;

        /// <summary>
        /// 协议ID字段偏移（字节）
        /// </summary>
        public const int OFFSET_PROTOCOL_ID = 2;

        /// <summary>
        /// 长度字段偏移（字节）
        /// </summary>
        public const int OFFSET_LENGTH = 4;

        /// <summary>
        /// 单元ID字段偏移（字节）
        /// </summary>
        public const int OFFSET_UNIT_ID = 6;

        #endregion

        #region 功能码定义

        /// <summary>
        /// 功能码 0x01 - 读线圈状态
        /// </summary>
        public const byte FUNCTION_READ_COILS = 0x01;

        /// <summary>
        /// 功能码 0x02 - 读离散输入状态
        /// </summary>
        public const byte FUNCTION_READ_DISCRETE_INPUTS = 0x02;

        /// <summary>
        /// 功能码 0x03 - 读保持寄存器（最常用）⭐
        /// OW-EN2 主要使用此功能码读取 MT1 数据
        /// </summary>
        public const byte FUNCTION_READ_HOLDING_REGISTERS = 0x03;

        /// <summary>
        /// 功能码 0x04 - 读输入寄存器
        /// </summary>
        public const byte FUNCTION_READ_INPUT_REGISTERS = 0x04;

        /// <summary>
        /// 功能码 0x05 - 写单个线圈
        /// </summary>
        public const byte FUNCTION_WRITE_SINGLE_COIL = 0x05;

        /// <summary>
        /// 功能码 0x06 - 写单个寄存器⭐
        /// OW-EN2 用于写入控制命令（如清零、模式设置）
        /// </summary>
        public const byte FUNCTION_WRITE_SINGLE_REGISTER = 0x06;

        /// <summary>
        /// 功能码 0x0F - 写多个线圈
        /// </summary>
        public const byte FUNCTION_WRITE_MULTIPLE_COILS = 0x0F;

        /// <summary>
        /// 功能码 0x10 - 写多个寄存器
        /// 用于一次性写入多个配置参数
        /// </summary>
        public const byte FUNCTION_WRITE_MULTIPLE_REGISTERS = 0x10;

        /// <summary>
        /// 异常功能码标志（功能码 | 0x80）
        /// 例如：0x03 的异常响应为 0x83
        /// </summary>
        public const byte FUNCTION_ERROR_FLAG = 0x80;

        #endregion

        #region 数据长度限制

        /// <summary>
        /// 最大 PDU 长度（字节）
        /// Modbus 标准规定 PDU 最大 253 字节
        /// </summary>
        public const int MAX_PDU_LENGTH = 253;

        /// <summary>
        /// 单次读取寄存器的最大数量
        /// Modbus 标准：最多 125 个保持寄存器（125 * 2 = 250 字节）
        /// </summary>
        public const ushort MAX_READ_REGISTER_COUNT = 125;

        /// <summary>
        /// 单次写入寄存器的最大数量
        /// Modbus 标准：最多 123 个保持寄存器
        /// </summary>
        public const ushort MAX_WRITE_REGISTER_COUNT = 123;

        /// <summary>
        /// 最小寄存器地址
        /// </summary>
        public const ushort MIN_REGISTER_ADDRESS = 0x0000;

        /// <summary>
        /// 最大寄存器地址
        /// </summary>
        public const ushort MAX_REGISTER_ADDRESS = 0xFFFF;

        #endregion

        #region Modbus 异常代码

        /// <summary>
        /// 异常码 0x01 - 非法功能码
        /// 从站不支持此功能码
        /// </summary>
        public const byte EXCEPTION_ILLEGAL_FUNCTION = 0x01;

        /// <summary>
        /// 异常码 0x02 - 非法数据地址
        /// 寄存器地址超出范围或不存在
        /// </summary>
        public const byte EXCEPTION_ILLEGAL_DATA_ADDRESS = 0x02;

        /// <summary>
        /// 异常码 0x03 - 非法数据值
        /// 写入的数据值超出允许范围
        /// </summary>
        public const byte EXCEPTION_ILLEGAL_DATA_VALUE = 0x03;

        /// <summary>
        /// 异常码 0x04 - 从站设备故障
        /// 从站处理请求时发生不可恢复错误
        /// </summary>
        public const byte EXCEPTION_SLAVE_DEVICE_FAILURE = 0x04;

        /// <summary>
        /// 异常码 0x05 - 确认
        /// 从站已接受请求，正在处理（需要较长时间）
        /// </summary>
        public const byte EXCEPTION_ACKNOWLEDGE = 0x05;

        /// <summary>
        /// 异常码 0x06 - 从站设备忙
        /// 从站正在处理长时间命令，请稍后重试
        /// </summary>
        public const byte EXCEPTION_SLAVE_DEVICE_BUSY = 0x06;

        /// <summary>
        /// 异常码 0x08 - 内存奇偶校验错误
        /// 从站扩展内存中检测到奇偶校验错误
        /// </summary>
        public const byte EXCEPTION_MEMORY_PARITY_ERROR = 0x08;

        /// <summary>
        /// 异常码 0x0A - 网关路径不可用
        /// 网关无法分配输入端口到输出端口
        /// </summary>
        public const byte EXCEPTION_GATEWAY_PATH_UNAVAILABLE = 0x0A;

        /// <summary>
        /// 异常码 0x0B - 网关目标设备响应失败
        /// 网关发送请求后，目标设备未响应
        /// </summary>
        public const byte EXCEPTION_GATEWAY_TARGET_FAILED = 0x0B;

        #endregion

        #region 帧验证常量

        /// <summary>
        /// 读保持寄存器请求的最小长度
        /// MBAP Header (7) + Function (1) + Start Address (2) + Quantity (2) = 12 字节
        /// </summary>
        public const int MIN_READ_REQUEST_LENGTH = 12;

        /// <summary>
        /// 写单个寄存器请求的长度
        /// MBAP Header (7) + Function (1) + Address (2) + Value (2) = 12 字节
        /// </summary>
        public const int WRITE_SINGLE_REQUEST_LENGTH = 12;

        /// <summary>
        /// 读保持寄存器响应的最小长度
        /// MBAP Header (7) + Function (1) + Byte Count (1) = 9 字节（数据至少0字节）
        /// </summary>
        public const int MIN_READ_RESPONSE_LENGTH = 9;

        /// <summary>
        /// 异常响应的固定长度
        /// MBAP Header (7) + Function (1) + Exception Code (1) = 9 字节
        /// </summary>
        public const int EXCEPTION_RESPONSE_LENGTH = 9;

        #endregion

        #region OW-EN2 特定常量

        /// <summary>
        /// OW-EN2 模块自身的"虚拟设备地址"
        /// 用于读取模块自身数据（如已连接设备数）
        /// 寄存器地址高字节 = 0x00
        /// </summary>
        public const byte OW_EN2_MODULE_ADDRESS = 0x00;

        /// <summary>
        /// 32位数据占用的寄存器数量
        /// OW-EN2 的测量值（PV/峰值/谷值等）都是32位，占用2个连续寄存器
        /// </summary>
        public const ushort REGISTERS_PER_32BIT_VALUE = 2;

        /// <summary>
        /// 16位数据占用的寄存器数量
        /// 状态、控制命令等通常是16位，占用1个寄存器
        /// </summary>
        public const ushort REGISTERS_PER_16BIT_VALUE = 1;

        /// <summary>
        /// 数据转换比例因子
        /// OW-EN2 返回的32位整数需要除以此值得到实际浮点数
        /// 例如：寄存器值 100 → 100 / 10000 = 0.0100 mm
        /// </summary>
        public const double SCALE_FACTOR = 10000.0;

        #endregion

        #region 异常信息映射

        /// <summary>
        /// 获取异常码的描述信息
        /// </summary>
        public static string GetExceptionDescription(byte exceptionCode)
        {
            switch (exceptionCode)
            {
                case EXCEPTION_ILLEGAL_FUNCTION:
                    return "非法功能码：设备不支持此功能码";
                case EXCEPTION_ILLEGAL_DATA_ADDRESS:
                    return "非法数据地址：寄存器地址不存在或超出范围";
                case EXCEPTION_ILLEGAL_DATA_VALUE:
                    return "非法数据值：写入的数据值超出允许范围";
                case EXCEPTION_SLAVE_DEVICE_FAILURE:
                    return "从站设备故障：设备处理请求时发生不可恢复错误";
                case EXCEPTION_ACKNOWLEDGE:
                    return "确认：设备已接受请求，正在处理";
                case EXCEPTION_SLAVE_DEVICE_BUSY:
                    return "从站设备忙：设备正在处理长时间命令";
                case EXCEPTION_MEMORY_PARITY_ERROR:
                    return "内存奇偶校验错误：扩展内存错误";
                case EXCEPTION_GATEWAY_PATH_UNAVAILABLE:
                    return "网关路径不可用：网关无法分配路径";
                case EXCEPTION_GATEWAY_TARGET_FAILED:
                    return "网关目标设备响应失败：目标设备未响应";
                default:
                    return $"未知异常码：0x{exceptionCode:X2}";
            }
        }

        /// <summary>
        /// 判断功能码是否为异常响应
        /// </summary>
        public static bool IsExceptionResponse(byte functionCode)
        {
            return (functionCode & FUNCTION_ERROR_FLAG) == FUNCTION_ERROR_FLAG;
        }

        /// <summary>
        /// 从异常功能码提取原始功能码
        /// </summary>
        public static byte GetOriginalFunctionCode(byte exceptionFunctionCode)
        {
            return (byte)(exceptionFunctionCode & ~FUNCTION_ERROR_FLAG);
        }

        #endregion
    }
}
