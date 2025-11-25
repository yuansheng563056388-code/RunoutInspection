using System;

namespace RunoutInspection.Communication.Constants
{
    /// <summary>
    /// MT1 控制器数据编号常量定义
    /// 基于 OW-EN2 通讯网关用户手册
    /// 用于构建寄存器地址：地址 = (设备地址 << 8) | 数据编号
    /// </summary>
    public static class MT1Constants
    {
        #region 测量值读取（32位浮点数，占用2个寄存器）

        /// <summary>
        /// 数据编号 1 - 判断值（P.V）
        /// 当前测量的主显示值，单位：mm
        /// 读取：功能码0x03，寄存器数=2
        /// </summary>
        public const byte DATA_PV = 1;

        /// <summary>
        /// 数据编号 3 - 实际值（R.V）
        /// 传感器实际检测值（未经运算处理），单位：mm
        /// 读取：功能码0x03，寄存器数=2
        /// </summary>
        public const byte DATA_RV = 3;

        /// <summary>
        /// 数据编号 5 - 运算值
        /// 经过MT1内部运算功能处理后的值，单位：mm
        /// 读取：功能码0x03，寄存器数=2
        /// </summary>
        public const byte DATA_COMPUTED = 5;

        /// <summary>
        /// 数据编号 7 - 峰值（Peak）⭐
        /// P-P模式下的最大值，用于计算偏摆度
        /// 读取：功能码0x03，寄存器数=2
        /// </summary>
        public const byte DATA_PEAK = 7;

        /// <summary>
        /// 数据编号 9 - 谷值（Valley）⭐
        /// P-P模式下的最小值，用于计算偏摆度
        /// 读取：功能码0x03，寄存器数=2
        /// </summary>
        public const byte DATA_VALLEY = 9;

        #endregion

        #region 状态读取（16位整数，占用1个寄存器）

        /// <summary>
        /// 数据编号 11 - 控制输出状态⭐
        /// MT1的判定结果（GO/±NG）
        /// 读取：功能码0x03，寄存器数=1
        /// 值含义：
        /// - 0 = 无判定
        /// - 1 = +NG（超上限）
        /// - 2 = GO（合格）⭐
        /// - 4 = -NG（低于下限）
        /// </summary>
        public const byte DATA_OUTPUT_STATE = 11;

        /// <summary>
        /// 数据编号 12 - 错误状态⭐
        /// MT1设备错误标志位（位标志）
        /// 读取：功能码0x03，寄存器数=1
        /// 位含义（参考用户手册第4节）：
        /// - bit0: 零位错误
        /// - bit1: 超量程错误
        /// - bit2: 测量超时
        /// - bit3-15: 其他错误（参考手册）
        /// </summary>
        public const byte DATA_ERROR_STATUS = 12;

        #endregion

        #region 控制操作（写入1触发，占用1个寄存器）

        /// <summary>
        /// 数据编号 28 - 零点漂移（零点偏移）
        /// 写入：功能码0x06，值=1触发
        /// 功能：将当前测量值设置为新的零点基准
        /// 使用场景：现场校准，消除安装误差
        /// </summary>
        public const byte DATA_ZERO_DRIFT = 28;

        /// <summary>
        /// 数据编号 29 - 零点偏移复位
        /// 写入：功能码0x06，值=1触发
        /// 功能：取消零点漂移，恢复到原始零点
        /// </summary>
        public const byte DATA_ZERO_RESET = 29;

        /// <summary>
        /// 数据编号 30 - 通常复位（一般复位 / 测量复位）⭐
        /// 写入：功能码0x06，值=1触发
        /// 功能：清除峰值/谷值/P-P值，用于开始新的测量周期
        /// 偏摆度测量流程必备：每次测量前必须执行此操作
        /// </summary>
        public const byte DATA_GENERAL_RESET = 30;

        /// <summary>
        /// 数据编号 31 - 初始复位 ⚠️慎用
        /// 写入：功能码0x06，值=1触发
        /// 功能：恢复出厂相关初始状态（可能清除用户配置）
        /// 警告：此操作影响范围较大，仅在必要时使用
        /// 建议：工业软件不实现此功能，避免误操作
        /// </summary>
        public const byte DATA_INITIAL_RESET = 31;

        /// <summary>
        /// 数据编号 32 - 错误清除⭐
        /// 写入：功能码0x06，值=1触发
        /// 功能：清除MT1的错误状态（DATA_ERROR_STATUS）
        /// 使用场景：排除故障后，恢复正常测量
        /// </summary>
        public const byte DATA_ERROR_CLEAR = 32;

        #endregion

        #region 模式配置（写入配置值，占用1个寄存器）

        /// <summary>
        /// 数据编号 140 - 检测模式⭐
        /// 写入：功能码0x06
        /// 值含义：
        /// - 1 = PV值标准检测（Hi/Go/Lo判定）
        /// - 2 = 谷值判定（检测最小值）
        /// - 3 = 峰值判定（检测最大值）
        /// - 4 = 峰值至峰值判定（P-P模式）⭐偏摆度测量使用
        /// - 5 = 运算值判定
        /// 
        /// 偏摆度测量必须设置为模式4（P-P模式）
        /// </summary>
        public const byte DATA_DETECTION_MODE = 140;

        /// <summary>
        /// 数据编号 142 - 响应时间
        /// 写入：功能码0x06
        /// 值含义：
        /// - 1 = FAST（快速，约1ms）
        /// - 2 = MID（中速，约10ms）
        /// - 3 = SLOW（慢速，约100ms）
        /// 
        /// 根据测量对象的稳定性选择：
        /// - 高速旋转：FAST
        /// - 低速/手动旋转：MID或SLOW
        /// </summary>
        public const byte DATA_RESPONSE_TIME = 142;

        /// <summary>
        /// 数据编号 143 - 外部触发模式
        /// 写入：功能码0x06
        /// 值含义：
        /// - 0 = 禁用外部触发
        /// - 1 = 上升沿触发
        /// - 2 = 下降沿触发
        /// 
        /// 用于与PLC/外部设备联动测量
        /// </summary>
        public const byte DATA_EXTERNAL_TRIGGER_MODE = 143;

        #endregion

        #region 寄存器数量常量

        /// <summary>
        /// 32位数据（PV/峰值/谷值等）占用的寄存器数量
        /// </summary>
        public const ushort REG_COUNT_32BIT = 2;

        /// <summary>
        /// 16位数据（状态/控制命令）占用的寄存器数量
        /// </summary>
        public const ushort REG_COUNT_16BIT = 1;

        /// <summary>
        /// 一次读取峰值+谷值的寄存器数量
        /// 峰值（2个）+ 谷值（2个）= 4个寄存器
        /// 前提：数据编号7和9在寄存器地址上连续（需实测验证）
        /// </summary>
        public const ushort REG_COUNT_PEAK_VALLEY = 4;

        #endregion

        #region 辅助方法

        /// <summary>
        /// 构建OW-EN2完整寄存器地址
        /// OW-EN2特殊编码：地址 = [高字节:设备地址] [低字节:数据编号]
        /// </summary>
        /// <param name="deviceAddr">MT1设备地址（1~8），0表示OW-EN2模块自身</param>
        /// <param name="dataNumber">数据编号（参考本类常量定义）</param>
        /// <returns>完整的16位寄存器地址</returns>
        /// <example>
        /// 示例1：读取第1台MT1的峰值
        /// ushort addr = BuildRegisterAddress(1, MT1Constants.DATA_PEAK);
        /// // 返回：0x0107（高字节0x01=设备1，低字节0x07=峰值）
        /// 
        /// 示例2：读取OW-EN2模块已连接设备数
        /// ushort addr = BuildRegisterAddress(0, MT1Constants.DATA_DEVICE_COUNT);
        /// // 返回：0x000F（高字节0x00=模块自身，低字节0x0F=数据编号15）
        /// </example>
        public static ushort BuildRegisterAddress(byte deviceAddr, byte dataNumber)
        {
            // 验证设备地址范围
            if (deviceAddr > 8)
            {
                throw new ArgumentOutOfRangeException(nameof(deviceAddr),
                    $"设备地址必须在0~8范围内，当前值：{deviceAddr}");
            }

            // 地址编码：高字节=设备地址，低字节=数据编号
            return (ushort)((deviceAddr << 8) | dataNumber);
        }

        /// <summary>
        /// 从完整寄存器地址解析设备地址
        /// </summary>
        /// <param name="registerAddress">完整寄存器地址</param>
        /// <returns>设备地址（0~8）</returns>
        public static byte ExtractDeviceAddress(ushort registerAddress)
        {
            return (byte)((registerAddress >> 8) & 0xFF);
        }

        /// <summary>
        /// 从完整寄存器地址解析数据编号
        /// </summary>
        /// <param name="registerAddress">完整寄存器地址</param>
        /// <returns>数据编号</returns>
        public static byte ExtractDataNumber(ushort registerAddress)
        {
            return (byte)(registerAddress & 0xFF);
        }

        /// <summary>
        /// 判断数据编号是否为32位测量值（占用2个寄存器）
        /// </summary>
        public static bool Is32BitData(byte dataNumber)
        {
            return dataNumber == DATA_PV
                || dataNumber == DATA_RV
                || dataNumber == DATA_COMPUTED
                || dataNumber == DATA_PEAK
                || dataNumber == DATA_VALLEY;
        }

        /// <summary>
        /// 判断数据编号是否为16位状态值（占用1个寄存器）
        /// </summary>
        public static bool Is16BitData(byte dataNumber)
        {
            return dataNumber == DATA_OUTPUT_STATE
                || dataNumber == DATA_ERROR_STATUS;
        }

        /// <summary>
        /// 获取数据编号的描述信息（用于日志）
        /// </summary>
        public static string GetDataNumberDescription(byte dataNumber)
        {
            switch (dataNumber)
            {
                case DATA_PV:
                    return "判断值(P.V)";
                case DATA_RV:
                    return "实际值(R.V)";
                case DATA_COMPUTED:
                    return "运算值";
                case DATA_PEAK:
                    return "峰值";
                case DATA_VALLEY:
                    return "谷值";
                case DATA_OUTPUT_STATE:
                    return "控制输出状态";
                case DATA_ERROR_STATUS:
                    return "错误状态";
                case DATA_ZERO_DRIFT:
                    return "零点漂移";
                case DATA_ZERO_RESET:
                    return "零点复位";
                case DATA_GENERAL_RESET:
                    return "通常复位";
                case DATA_INITIAL_RESET:
                    return "初始复位";
                case DATA_ERROR_CLEAR:
                    return "错误清除";
                case DATA_DETECTION_MODE:
                    return "检测模式";
                case DATA_RESPONSE_TIME:
                    return "响应时间";
                case DATA_EXTERNAL_TRIGGER_MODE:
                    return "外部触发模式";
                default:
                    return $"未知数据编号({dataNumber})";
            }
        }

        #endregion

        #region 特殊值定义

        /// <summary>
        /// 检测模式值：峰值至峰值（P-P模式）⭐
        /// 写入DATA_DETECTION_MODE时使用
        /// </summary>
        public const ushort DETECTION_MODE_PP = 4;

        /// <summary>
        /// 控制输出状态值：GO（合格）
        /// 读取DATA_OUTPUT_STATE返回此值表示测量OK
        /// </summary>
        public const ushort OUTPUT_STATE_GO = 2;

        /// <summary>
        /// 控制输出状态值：+NG（超上限）
        /// </summary>
        public const ushort OUTPUT_STATE_PLUS_NG = 1;

        /// <summary>
        /// 控制输出状态值：-NG（低于下限）
        /// </summary>
        public const ushort OUTPUT_STATE_MINUS_NG = 4;

        /// <summary>
        /// 触发复位/清零操作的写入值
        /// 写入DATA_GENERAL_RESET、DATA_ERROR_CLEAR等时使用
        /// </summary>
        public const ushort TRIGGER_VALUE = 1;

        #endregion
    }
}
