using System;
using System.Collections.Generic;
using System.Text;
using RunoutInspection.Communication.Converters;

namespace RunoutInspection.Communication.Modbus
{
    /// <summary>
    /// ModbusTCP 帧构建与解析器
    /// 负责MBAP Header的构建和PDU的封装/解析
    /// </summary>
    public static class ModbusTcpFrame
    {
        #region 请求帧构建（Client → Server）

        /// <summary>
        /// 构建读保持寄存器请求帧（功能码0x03）
        /// </summary>
        /// <param name="transactionId">事务ID（自增，用于匹配请求和响应）</param>
        /// <param name="unitId">从站地址（Unit ID）</param>
        /// <param name="startAddress">起始寄存器地址</param>
        /// <param name="quantity">读取寄存器数量（1~125）</param>
        /// <returns>完整的ModbusTCP请求帧</returns>
        /// <exception cref="ArgumentOutOfRangeException">参数超出范围</exception>
        public static byte[] BuildReadRequest(
            ushort transactionId,
            byte unitId,
            ushort startAddress,
            ushort quantity)
        {
            // 验证参数
            if (quantity == 0 || quantity > ModbusConstants.MAX_READ_REGISTER_COUNT)
            {
                throw new ArgumentOutOfRangeException(nameof(quantity),
                    $"寄存器数量必须在1~{ModbusConstants.MAX_READ_REGISTER_COUNT}范围内，当前值：{quantity}");
            }

            // PDU: 功能码(1) + 起始地址(2) + 数量(2) = 5字节
            // MBAP Length = PDU(5) + UnitID(1) = 6字节
            ushort length = 6;

            // 构建完整帧：MBAP Header(7) + PDU(5) = 12字节
            byte[] frame = new byte[ModbusConstants.MBAP_HEADER_LENGTH + 5];

            int offset = 0;

            // === MBAP Header (7字节) ===

            // 1. Transaction ID (2字节)
            frame[offset++] = (byte)(transactionId >> 8);
            frame[offset++] = (byte)(transactionId & 0xFF);

            // 2. Protocol ID (2字节，固定0x0000)
            frame[offset++] = (byte)(ModbusConstants.PROTOCOL_ID >> 8);
            frame[offset++] = (byte)(ModbusConstants.PROTOCOL_ID & 0xFF);

            // 3. Length (2字节，后续字节数)
            frame[offset++] = (byte)(length >> 8);
            frame[offset++] = (byte)(length & 0xFF);

            // 4. Unit ID (1字节)
            frame[offset++] = unitId;

            // === PDU (5字节) ===

            // 5. Function Code (1字节，0x03=读保持寄存器)
            frame[offset++] = ModbusConstants.FUNCTION_READ_HOLDING_REGISTERS;

            // 6. Start Address (2字节)
            frame[offset++] = (byte)(startAddress >> 8);
            frame[offset++] = (byte)(startAddress & 0xFF);

            // 7. Quantity (2字节)
            frame[offset++] = (byte)(quantity >> 8);
            frame[offset++] = (byte)(quantity & 0xFF);

            return frame;
        }

        /// <summary>
        /// 构建写单个寄存器请求帧（功能码0x06）
        /// </summary>
        /// <param name="transactionId">事务ID</param>
        /// <param name="unitId">从站地址</param>
        /// <param name="registerAddress">寄存器地址</param>
        /// <param name="value">写入的值</param>
        /// <returns>完整的ModbusTCP请求帧</returns>
        public static byte[] BuildWriteSingleRequest(
            ushort transactionId,
            byte unitId,
            ushort registerAddress,
            ushort value)
        {
            // PDU: 功能码(1) + 地址(2) + 值(2) = 5字节
            // MBAP Length = PDU(5) + UnitID(1) = 6字节
            ushort length = 6;

            // 构建完整帧：MBAP Header(7) + PDU(5) = 12字节
            byte[] frame = new byte[ModbusConstants.MBAP_HEADER_LENGTH + 5];

            int offset = 0;

            // === MBAP Header (7字节) ===
            frame[offset++] = (byte)(transactionId >> 8);
            frame[offset++] = (byte)(transactionId & 0xFF);
            frame[offset++] = (byte)(ModbusConstants.PROTOCOL_ID >> 8);
            frame[offset++] = (byte)(ModbusConstants.PROTOCOL_ID & 0xFF);
            frame[offset++] = (byte)(length >> 8);
            frame[offset++] = (byte)(length & 0xFF);
            frame[offset++] = unitId;

            // === PDU (5字节) ===
            frame[offset++] = ModbusConstants.FUNCTION_WRITE_SINGLE_REGISTER;
            frame[offset++] = (byte)(registerAddress >> 8);
            frame[offset++] = (byte)(registerAddress & 0xFF);
            frame[offset++] = (byte)(value >> 8);
            frame[offset++] = (byte)(value & 0xFF);

            return frame;
        }

        /// <summary>
        /// 构建写多个寄存器请求帧（功能码0x10）
        /// </summary>
        /// <param name="transactionId">事务ID</param>
        /// <param name="unitId">从站地址</param>
        /// <param name="startAddress">起始寄存器地址</param>
        /// <param name="values">写入的值数组</param>
        /// <returns>完整的ModbusTCP请求帧</returns>
        public static byte[] BuildWriteMultipleRequest(
            ushort transactionId,
            byte unitId,
            ushort startAddress,
            ushort[] values)
        {
            if (values == null || values.Length == 0)
                throw new ArgumentNullException(nameof(values), "写入值数组不能为空");

            if (values.Length > ModbusConstants.MAX_WRITE_REGISTER_COUNT)
            {
                throw new ArgumentOutOfRangeException(nameof(values),
                    $"寄存器数量不能超过 {ModbusConstants.MAX_WRITE_REGISTER_COUNT}，当前值：{values.Length}");
            }

            ushort quantity = (ushort)values.Length;
            byte byteCount = (byte)(quantity * 2);

            // PDU: 功能码(1) + 起始地址(2) + 数量(2) + 字节数(1) + 数据(N*2) = 6+N*2字节
            // MBAP Length = PDU + UnitID(1)
            ushort length = (ushort)(7 + byteCount);

            // 构建完整帧
            byte[] frame = new byte[ModbusConstants.MBAP_HEADER_LENGTH + 6 + byteCount];

            int offset = 0;

            // === MBAP Header (7字节) ===
            frame[offset++] = (byte)(transactionId >> 8);
            frame[offset++] = (byte)(transactionId & 0xFF);
            frame[offset++] = (byte)(ModbusConstants.PROTOCOL_ID >> 8);
            frame[offset++] = (byte)(ModbusConstants.PROTOCOL_ID & 0xFF);
            frame[offset++] = (byte)(length >> 8);
            frame[offset++] = (byte)(length & 0xFF);
            frame[offset++] = unitId;

            // === PDU ===
            frame[offset++] = ModbusConstants.FUNCTION_WRITE_MULTIPLE_REGISTERS;
            frame[offset++] = (byte)(startAddress >> 8);
            frame[offset++] = (byte)(startAddress & 0xFF);
            frame[offset++] = (byte)(quantity >> 8);
            frame[offset++] = (byte)(quantity & 0xFF);
            frame[offset++] = byteCount;

            // 写入数据（大端序）
            for (int i = 0; i < values.Length; i++)
            {
                frame[offset++] = (byte)(values[i] >> 8);
                frame[offset++] = (byte)(values[i] & 0xFF);
            }

            return frame;
        }

        #endregion

        #region 响应帧解析（Server → Client）

        /// <summary>
        /// 解析读保持寄存器响应帧（功能码0x03）
        /// </summary>
        /// <param name="response">响应帧字节数组</param>
        /// <param name="expectedTransactionId">期望的事务ID（用于验证）</param>
        /// <returns>寄存器值数组</returns>
        /// <exception cref="ModbusException">协议错误或异常响应</exception>
        public static ushort[] ParseReadResponse(byte[] response, ushort expectedTransactionId)
        {
            // 验证基本长度
            if (response == null || response.Length < ModbusConstants.MIN_READ_RESPONSE_LENGTH)
            {
                throw new ModbusException(
                    $"响应帧长度不足：期望至少{ModbusConstants.MIN_READ_RESPONSE_LENGTH}字节，实际{response?.Length ?? 0}字节");
            }

            int offset = 0;

            // === 解析 MBAP Header ===

            // 1. Transaction ID (2字节)
            ushort transactionId = (ushort)((response[offset++] << 8) | response[offset++]);
            if (transactionId != expectedTransactionId)
            {
                throw new ModbusException(
                    $"事务ID不匹配：期望{expectedTransactionId}，实际{transactionId}");
            }

            // 2. Protocol ID (2字节)
            ushort protocolId = (ushort)((response[offset++] << 8) | response[offset++]);
            if (protocolId != ModbusConstants.PROTOCOL_ID)
            {
                throw new ModbusException(
                    $"协议ID错误：期望{ModbusConstants.PROTOCOL_ID}，实际{protocolId}");
            }

            // 3. Length (2字节)
            ushort length = (ushort)((response[offset++] << 8) | response[offset++]);

            // 4. Unit ID (1字节)
            byte unitId = response[offset++];

            // === 解析 PDU ===

            // 5. Function Code (1字节)
            byte functionCode = response[offset++];

            // 检查是否为异常响应
            if (ModbusConstants.IsExceptionResponse(functionCode))
            {
                byte exceptionCode = response[offset];
                string description = ModbusConstants.GetExceptionDescription(exceptionCode);
                throw new ModbusException($"Modbus异常响应：{description}（异常码：0x{exceptionCode:X2}）");
            }

            // 验证功能码
            if (functionCode != ModbusConstants.FUNCTION_READ_HOLDING_REGISTERS)
            {
                throw new ModbusException(
                    $"功能码错误：期望0x03，实际0x{functionCode:X2}");
            }

            // 6. Byte Count (1字节)
            byte byteCount = response[offset++];

            // 验证字节数
            if (byteCount % 2 != 0)
            {
                throw new ModbusException($"字节数必须是偶数：{byteCount}");
            }

            int registerCount = byteCount / 2;

            // 验证响应帧总长度
            int expectedLength = ModbusConstants.MBAP_HEADER_LENGTH + 2 + byteCount;  // Header + 功能码 + 字节数 + 数据
            if (response.Length < expectedLength)
            {
                throw new ModbusException(
                    $"响应帧数据不完整：期望{expectedLength}字节，实际{response.Length}字节");
            }

            // 7. 解析寄存器值（大端序）
            ushort[] registers = new ushort[registerCount];
            for (int i = 0; i < registerCount; i++)
            {
                registers[i] = (ushort)((response[offset++] << 8) | response[offset++]);
            }

            return registers;
        }

        /// <summary>
        /// 解析写单个寄存器响应帧（功能码0x06）
        /// </summary>
        /// <param name="response">响应帧字节数组</param>
        /// <param name="expectedTransactionId">期望的事务ID</param>
        /// <param name="expectedAddress">期望的寄存器地址</param>
        /// <param name="expectedValue">期望的写入值</param>
        /// <exception cref="ModbusException">协议错误或异常响应</exception>
        public static void ParseWriteSingleResponse(
            byte[] response,
            ushort expectedTransactionId,
            ushort expectedAddress,
            ushort expectedValue)
        {
            // 写单个寄存器的响应应该回显请求内容
            if (response == null || response.Length < ModbusConstants.WRITE_SINGLE_REQUEST_LENGTH)
            {
                throw new ModbusException(
                    $"响应帧长度不足：期望{ModbusConstants.WRITE_SINGLE_REQUEST_LENGTH}字节，实际{response?.Length ?? 0}字节");
            }

            int offset = 0;

            // === 解析 MBAP Header ===
            ushort transactionId = (ushort)((response[offset++] << 8) | response[offset++]);
            if (transactionId != expectedTransactionId)
            {
                throw new ModbusException($"事务ID不匹配：期望{expectedTransactionId}，实际{transactionId}");
            }

            offset += 4;  // 跳过 Protocol ID (2) + Length (2)
            byte unitId = response[offset++];

            // === 解析 PDU ===
            byte functionCode = response[offset++];

            // 检查异常响应
            if (ModbusConstants.IsExceptionResponse(functionCode))
            {
                byte exceptionCode = response[offset];
                string description = ModbusConstants.GetExceptionDescription(exceptionCode);
                throw new ModbusException($"Modbus异常响应：{description}（异常码：0x{exceptionCode:X2}）");
            }

            // 验证功能码
            if (functionCode != ModbusConstants.FUNCTION_WRITE_SINGLE_REGISTER)
            {
                throw new ModbusException($"功能码错误：期望0x06，实际0x{functionCode:X2}");
            }

            // 解析地址和值
            ushort address = (ushort)((response[offset++] << 8) | response[offset++]);
            ushort value = (ushort)((response[offset++] << 8) | response[offset++]);

            // 验证地址
            if (address != expectedAddress)
            {
                throw new ModbusException($"寄存器地址不匹配：期望0x{expectedAddress:X4}，实际0x{address:X4}");
            }

            // 验证值
            if (value != expectedValue)
            {
                throw new ModbusException($"写入值不匹配：期望0x{expectedValue:X4}，实际0x{value:X4}");
            }

            // 写入成功
        }

        #endregion

        #region 帧验证与诊断

        /// <summary>
        /// 验证响应帧的基本有效性（不解析具体内容）
        /// </summary>
        public static bool ValidateResponse(byte[] response, out string errorMessage)
        {
            errorMessage = null;

            if (response == null || response.Length < ModbusConstants.MIN_READ_RESPONSE_LENGTH)
            {
                errorMessage = $"响应帧长度不足：{response?.Length ?? 0}字节";
                return false;
            }

            // 验证协议ID
            ushort protocolId = (ushort)((response[2] << 8) | response[3]);
            if (protocolId != ModbusConstants.PROTOCOL_ID)
            {
                errorMessage = $"协议ID错误：0x{protocolId:X4}";
                return false;
            }

            // 检查功能码是否为异常
            byte functionCode = response[7];
            if (ModbusConstants.IsExceptionResponse(functionCode))
            {
                byte exceptionCode = response[8];
                errorMessage = $"异常响应：{ModbusConstants.GetExceptionDescription(exceptionCode)}";
                return false;
            }

            return true;
        }

        /// <summary>
        /// 格式化帧为易读的十六进制字符串（用于日志调试）
        /// </summary>
        public static string FormatFrame(byte[] frame, int maxBytes = 32)
        {
            if (frame == null || frame.Length == 0)
                return "[]";

            int displayLength = Math.Min(frame.Length, maxBytes);
            var sb = new StringBuilder();

            sb.Append("[");
            for (int i = 0; i < displayLength; i++)
            {
                if (i > 0) sb.Append(" ");
                sb.AppendFormat("{0:X2}", frame[i]);
            }

            if (frame.Length > maxBytes)
            {
                sb.Append(" ...");
            }

            sb.AppendFormat("] ({0} bytes)", frame.Length);

            return sb.ToString();
        }

        /// <summary>
        /// 详细解析帧结构（用于调试）
        /// </summary>
        public static string ParseFrameDetails(byte[] frame)
        {
            if (frame == null || frame.Length < ModbusConstants.MBAP_HEADER_LENGTH)
                return "帧长度不足";

            var sb = new StringBuilder();
            sb.AppendLine("=== MBAP Header ===");
            sb.AppendFormat("Transaction ID: 0x{0:X4}\n", (frame[0] << 8) | frame[1]);
            sb.AppendFormat("Protocol ID:    0x{0:X4}\n", (frame[2] << 8) | frame[3]);
            sb.AppendFormat("Length:         {0}\n", (frame[4] << 8) | frame[5]);
            sb.AppendFormat("Unit ID:        {0}\n", frame[6]);

            if (frame.Length > 7)
            {
                sb.AppendLine("=== PDU ===");
                byte functionCode = frame[7];
                sb.AppendFormat("Function Code:  0x{0:X2} ({1})\n",
                    functionCode,
                    GetFunctionCodeName(functionCode));

                if (frame.Length > 8)
                {
                    sb.Append("Data:           ");
                    for (int i = 8; i < Math.Min(frame.Length, 24); i++)
                    {
                        sb.AppendFormat("{0:X2} ", frame[i]);
                    }
                    if (frame.Length > 24)
                        sb.Append("...");
                }
            }

            return sb.ToString();
        }

        private static string GetFunctionCodeName(byte functionCode)
        {
            if (ModbusConstants.IsExceptionResponse(functionCode))
            {
                return $"异常响应 (原功能码: 0x{ModbusConstants.GetOriginalFunctionCode(functionCode):X2})";
            }

            switch (functionCode)
            {
                case ModbusConstants.FUNCTION_READ_HOLDING_REGISTERS:
                    return "读保持寄存器";
                case ModbusConstants.FUNCTION_WRITE_SINGLE_REGISTER:
                    return "写单个寄存器";
                case ModbusConstants.FUNCTION_WRITE_MULTIPLE_REGISTERS:
                    return "写多个寄存器";
                default:
                    return "未知";
            }
        }

        #endregion
    }

    #region ModbusException 自定义异常类

    /// <summary>
    /// ModbusTCP 通讯异常
    /// </summary>
    public class ModbusException : Exception
    {
        public ModbusException(string message) : base(message)
        {
        }

        public ModbusException(string message, Exception innerException)
            : base(message, innerException)
        {
        }
    }

    #endregion
}
