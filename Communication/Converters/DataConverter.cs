using System;
using RunoutInspection.Communication.Modbus;

namespace RunoutInspection.Communication.Converters
{
    /// <summary>
    /// 数据类型转换器
    /// 处理OW-EN2与上位机之间的数据类型转换
    /// </summary>
    public static class DataConverter
    {
        #region 字节序枚举

        /// <summary>
        /// 字节序（Byte Order / Endianness）
        /// 用于32位数据在2个寄存器中的存储顺序
        /// </summary>
        public enum ByteOrder
        {
            /// <summary>
            /// 大端序（Big-Endian）
            /// 高位寄存器在前，低位寄存器在后
            /// 寄存器[0]=高16位，寄存器[1]=低16位
            /// 示例：0x0000_0064 → [0x0000, 0x0064]
            /// </summary>
            BigEndian,

            /// <summary>
            /// 小端序（Little-Endian）
            /// 低位寄存器在前，高位寄存器在后
            /// 寄存器[0]=低16位，寄存器[1]=高16位
            /// 示例：0x0000_0064 → [0x0064, 0x0000]
            /// </summary>
            LittleEndian,

            /// <summary>
            /// 字交换（Word-Swap / Mid-Big-Endian）
            /// 寄存器顺序不变，但每个寄存器内部字节交换
            /// 寄存器[0]=高16位(字节交换)，寄存器[1]=低16位(字节交换)
            /// </summary>
            WordSwap
        }

        /// <summary>
        /// 默认字节序
        /// 根据实测结果调整，初始值设为大端序（最常见）
        /// </summary>
        public static ByteOrder DefaultByteOrder { get; set; } = ByteOrder.BigEndian;

        #endregion

        #region 32位整数 → 浮点数转换（OW-EN2测量值）

        /// <summary>
        /// 将2个寄存器（32位整数）转换为浮点数
        /// OW-EN2数据格式：整数值 / 10000.0 = 实际值（mm）
        /// </summary>
        /// <param name="registers">包含2个寄存器值的数组</param>
        /// <param name="byteOrder">字节序，默认使用全局DefaultByteOrder</param>
        /// <returns>转换后的浮点数（单位：mm）</returns>
        /// <exception cref="ArgumentNullException">registers为null</exception>
        /// <exception cref="ArgumentException">registers长度不为2</exception>
        /// <example>
        /// 示例1：测量值0.0100mm
        /// registers = [0x0000, 0x0064] (BigEndian)
        /// → 整数100 → 100 / 10000 = 0.0100mm
        /// </example>
        public static double ToDouble(ushort[] registers, ByteOrder? byteOrder = null)
        {
            if (registers == null)
                throw new ArgumentNullException(nameof(registers), "寄存器数组不能为null");

            if (registers.Length != 2)
                throw new ArgumentException($"寄存器数组长度必须为2，当前长度：{registers.Length}", nameof(registers));

            ByteOrder order = byteOrder ?? DefaultByteOrder;

            // 将2个16位寄存器组合为32位整数
            int rawValue = CombineRegisters(registers[0], registers[1], order);

            // 转换为浮点数（除以比例因子）
            return rawValue / ModbusConstants.SCALE_FACTOR;
        }

        /// <summary>
        /// 将浮点数转换为2个寄存器（32位整数）
        /// 用于写入测量值（如阈值配置等，较少使用）
        /// </summary>
        /// <param name="value">浮点数值（单位：mm）</param>
        /// <param name="byteOrder">字节序，默认使用全局DefaultByteOrder</param>
        /// <returns>包含2个寄存器值的数组</returns>
        /// <example>
        /// 示例：0.0100mm → 100 → [0x0000, 0x0064] (BigEndian)
        /// </example>
        public static ushort[] ToRegisters(double value, ByteOrder? byteOrder = null)
        {
            ByteOrder order = byteOrder ?? DefaultByteOrder;

            // 浮点数转为32位整数
            int rawValue = (int)(value * ModbusConstants.SCALE_FACTOR);

            // 拆分为2个16位寄存器
            return SplitToRegisters(rawValue, order);
        }

        #endregion

        #region 32位整数组合/拆分（内部实现）

        /// <summary>
        /// 将2个16位寄存器组合为32位整数
        /// </summary>
        private static int CombineRegisters(ushort reg0, ushort reg1, ByteOrder byteOrder)
        {
            switch (byteOrder)
            {
                case ByteOrder.BigEndian:
                    // 寄存器0是高16位，寄存器1是低16位
                    return (reg0 << 16) | reg1;

                case ByteOrder.LittleEndian:
                    // 寄存器0是低16位，寄存器1是高16位
                    return (reg1 << 16) | reg0;

                case ByteOrder.WordSwap:
                    // 每个寄存器内部字节交换
                    ushort swapped0 = SwapBytes(reg0);
                    ushort swapped1 = SwapBytes(reg1);
                    return (swapped0 << 16) | swapped1;

                default:
                    throw new ArgumentException($"不支持的字节序：{byteOrder}", nameof(byteOrder));
            }
        }

        /// <summary>
        /// 将32位整数拆分为2个16位寄存器
        /// </summary>
        private static ushort[] SplitToRegisters(int value, ByteOrder byteOrder)
        {
            ushort high = (ushort)((value >> 16) & 0xFFFF);
            ushort low = (ushort)(value & 0xFFFF);

            switch (byteOrder)
            {
                case ByteOrder.BigEndian:
                    return new ushort[] { high, low };

                case ByteOrder.LittleEndian:
                    return new ushort[] { low, high };

                case ByteOrder.WordSwap:
                    return new ushort[] { SwapBytes(high), SwapBytes(low) };

                default:
                    throw new ArgumentException($"不支持的字节序：{byteOrder}", nameof(byteOrder));
            }
        }

        /// <summary>
        /// 交换16位值的高低字节
        /// </summary>
        private static ushort SwapBytes(ushort value)
        {
            return (ushort)(((value & 0xFF) << 8) | ((value >> 8) & 0xFF));
        }

        #endregion

        #region 枚举 ↔ ushort 转换

        /// <summary>
        /// 将寄存器值转换为枚举类型
        /// 用于读取MT1状态（如控制输出状态、检测模式等）
        /// </summary>
        /// <typeparam name="TEnum">枚举类型</typeparam>
        /// <param name="registerValue">寄存器值</param>
        /// <returns>枚举值</returns>
        /// <exception cref="ArgumentException">转换失败或值不在枚举定义范围内</exception>
        /// <example>
        /// ControlOutputState state = ToEnum<ControlOutputState>(2);
        /// // 返回：ControlOutputState.GO
        /// </example>
        public static TEnum ToEnum<TEnum>(ushort registerValue) where TEnum : struct, Enum
        {
            if (!Enum.IsDefined(typeof(TEnum), (int)registerValue))
            {
                throw new ArgumentException(
                    $"寄存器值 {registerValue} 不是有效的 {typeof(TEnum).Name} 枚举值",
                    nameof(registerValue));
            }

            return (TEnum)Enum.ToObject(typeof(TEnum), registerValue);
        }

        /// <summary>
        /// 将寄存器值转换为枚举类型（安全版本，失败返回默认值）
        /// </summary>
        public static TEnum ToEnumSafe<TEnum>(ushort registerValue, TEnum defaultValue = default) 
            where TEnum : struct, Enum
        {
            try
            {
                if (Enum.IsDefined(typeof(TEnum), (int)registerValue))
                {
                    return (TEnum)Enum.ToObject(typeof(TEnum), registerValue);
                }
            }
            catch
            {
                // 转换失败，返回默认值
            }

            return defaultValue;
        }

        /// <summary>
        /// 将枚举转换为寄存器值
        /// 用于写入MT1配置（如设置检测模式、响应时间等）
        /// </summary>
        /// <typeparam name="TEnum">枚举类型</typeparam>
        /// <param name="enumValue">枚举值</param>
        /// <returns>寄存器值（ushort）</returns>
        /// <example>
        /// ushort value = FromEnum(DetectionMode.PeakToPeak);
        /// // 返回：4
        /// </example>
        public static ushort FromEnum<TEnum>(TEnum enumValue) where TEnum : struct, Enum
        {
            return (ushort)Convert.ToInt32(enumValue);
        }

        #endregion

        #region 字节数组转换（用于Modbus帧处理）

        /// <summary>
        /// 将ushort转换为大端序字节数组（高字节在前）
        /// Modbus协议使用大端序
        /// </summary>
        public static byte[] ToBytesBigEndian(ushort value)
        {
            return new byte[]
            {
                (byte)((value >> 8) & 0xFF),  // 高字节
                (byte)(value & 0xFF)          // 低字节
            };
        }

        /// <summary>
        /// 将大端序字节数组转换为ushort
        /// </summary>
        public static ushort FromBytesBigEndian(byte[] bytes, int offset = 0)
        {
            if (bytes == null)
                throw new ArgumentNullException(nameof(bytes));

            if (offset + 2 > bytes.Length)
                throw new ArgumentException("字节数组长度不足", nameof(bytes));

            return (ushort)((bytes[offset] << 8) | bytes[offset + 1]);
        }

        /// <summary>
        /// 将ushort数组转换为大端序字节数组
        /// </summary>
        public static byte[] ToBytesBigEndian(ushort[] values)
        {
            if (values == null)
                throw new ArgumentNullException(nameof(values));

            byte[] bytes = new byte[values.Length * 2];
            for (int i = 0; i < values.Length; i++)
            {
                bytes[i * 2] = (byte)((values[i] >> 8) & 0xFF);
                bytes[i * 2 + 1] = (byte)(values[i] & 0xFF);
            }
            return bytes;
        }

        /// <summary>
        /// 从大端序字节数组提取ushort数组
        /// </summary>
        public static ushort[] FromBytesBigEndian(byte[] bytes, int offset, int count)
        {
            if (bytes == null)
                throw new ArgumentNullException(nameof(bytes));

            if (offset + count * 2 > bytes.Length)
                throw new ArgumentException("字节数组长度不足", nameof(bytes));

            ushort[] values = new ushort[count];
            for (int i = 0; i < count; i++)
            {
                values[i] = FromBytesBigEndian(bytes, offset + i * 2);
            }
            return values;
        }

        #endregion

        #region 辅助诊断方法

        /// <summary>
        /// 测试不同字节序的转换结果（用于现场调试）
        /// </summary>
        /// <param name="registers">寄存器数组（长度=2）</param>
        /// <returns>三种字节序的转换结果</returns>
        public static (double bigEndian, double littleEndian, double wordSwap) TestByteOrders(ushort[] registers)
        {
            if (registers == null || registers.Length != 2)
                throw new ArgumentException("需要2个寄存器值", nameof(registers));

            return (
                ToDouble(registers, ByteOrder.BigEndian),
                ToDouble(registers, ByteOrder.LittleEndian),
                ToDouble(registers, ByteOrder.WordSwap)
            );
        }

        /// <summary>
        /// 格式化寄存器值为易读字符串（用于日志）
        /// </summary>
        public static string FormatRegisters(ushort[] registers)
        {
            if (registers == null || registers.Length == 0)
                return "[]";

            return $"[{string.Join(", ", Array.ConvertAll(registers, r => $"0x{r:X4}"))}]";
        }

        /// <summary>
        /// 验证测量值是否在合理范围内
        /// MT1传感器通常测量范围：-10mm ~ +10mm
        /// </summary>
        public static bool IsValidMeasurement(double value, double minRange = -10.0, double maxRange = 10.0)
        {
            return !double.IsNaN(value) 
                && !double.IsInfinity(value) 
                && value >= minRange 
                && value <= maxRange;
        }

        #endregion
    }
}
