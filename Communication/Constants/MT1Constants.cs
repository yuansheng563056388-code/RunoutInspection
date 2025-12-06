using System;

namespace RunoutInspection.Communication.Constants
{
    /// <summary>
    /// LG-1000 控制器数据编号常量定义
    /// 基于《OW-EN2 数据表-LG-1000》
    /// 用于构建寄存器地址：地址 = (设备地址 &lt;&lt; 8) | 数据编号
    /// 
    /// ⚠️ 重要警告：本文件已从 MT1 更新为 LG-1000 设备
    /// 地址映射已完全变更，请勿使用旧的 MT1 地址！
    /// </summary>
    public static class MT1Constants
    {
        #region 测量值读取（32位有符号整数，占用2个寄存器）

        /// <summary>
        /// 数据编号 1 - 判断值（P.V）⭐
        /// 核心测量结果，在P-P模式下即为偏摆度值
        /// 读取：功能码0x03，寄存器数=2
        /// 需结合 DATA_DISPLAY_DIGITS (129) 进行小数点换算
        /// </summary>
        public const byte DATA_PV = 1;

        /// <summary>
        /// 数据编号 3 - 原始值（R.V）
        /// 传感器实时原始测量值，未经过判定运算
        /// 适合调试、波形观察或自行运算时使用
        /// 读取：功能码0x03，寄存器数=2
        /// </summary>
        public const byte DATA_RV = 3;

        /// <summary>
        /// 数据编号 5 - 运算值/计算值
        /// LG内部根据"测量模式+运算功能"计算后的结果值
        /// 仅主机可读，P-P模式或多点计算时可视作"运算后的偏摆度数值"
        /// 读取：功能码0x03，寄存器数=2
        /// </summary>
        public const byte DATA_COMPUTED = 5;

        /// <summary>
        /// 数据编号 7 - 峰值保持（P-P模式）⭐
        /// 当前测量周期内的最大值
        /// 清除保持（执行复位）后重新累积
        /// 读取：功能码0x03，寄存器数=2
        /// </summary>
        public const byte DATA_PEAK = 7;

        /// <summary>
        /// 数据编号 9 - 谷值保持（P-P模式）⭐
        /// 当前测量周期内的最小值
        /// 与峰值(7)搭配可算出 P-P = 峰值 - 谷值
        /// 读取：功能码0x03，寄存器数=2
        /// </summary>
        public const byte DATA_VALLEY = 9;

        /// <summary>
        /// 数据编号 13 - 模拟输出值
        /// 当前模拟量输出的实际数值
        /// 电压：-5.000 ~ +5.000 V；电流：4.00 ~ 20.00 mA
        /// 仅主机可读，可用于校验模拟输出是否与数字值一致
        /// 读取：功能码0x03，寄存器数=2
        /// </summary>
        public const byte DATA_ANALOG_OUTPUT = 13;

        #endregion

        #region 状态读取（16位整数，占用1个寄存器）

        /// <summary>
        /// 数据编号 11 - 控制输出状态（判定/报警输出）⭐
        /// 各bit对应不同输出状态：
        /// - bit0: HIGH判定输出 (NG，超上限)
        /// - bit1: GO判定输出 (OK，合格) ⭐
        /// - bit2: LOW判定输出 (NG，低于下限)
        /// - bit3: 边缘确认输出
        /// 读取：功能码0x03，寄存器数=1
        /// </summary>
        public const byte DATA_OUTPUT_STATE = 11;

        /// <summary>
        /// 数据编号 12 - 放大器错误状态⭐
        /// 错误标志位（位标志）：
        /// - bit0: 过流错误 (ErC)
        /// - bit1: EEPROM错误 (ErE)
        /// - bit2: 发射/接收头反接错误 (ErH RT)
        /// - bit3: 发射/接收头均错误 (ERH TR)
        /// - bit4: 发射头错误 (ERH T)
        /// - bit5: 接收头错误 (ERH R)
        /// - bit6: 头激光错误 (ErH laser)
        /// - bit7: 头量程错误 (ErH range)
        /// - bit8: 发射头系统错误 (ErH r-sys)
        /// - bit9: 接收头系统错误 (ErH T-sys)
        /// - bit10: 通信错误 (ER.con)
        /// - bit11: 单元台数错误 (ER.unt)
        /// - bit12: 计算功能错误 (ER.CAL)
        /// 读取：功能码0x03，寄存器数=1
        /// </summary>
        public const byte DATA_ERROR_STATUS = 12;

        /// <summary>
        /// 数据编号 15 - 外部输入状态
        /// 各bit对应外部输入：
        /// - bit0: 外部输入1
        /// - bit1: 外部输入2
        /// - bit2: 外部输入3
        /// - bit3: 外部输入4
        /// 读取：功能码0x03，寄存器数=1
        /// </summary>
        public const byte DATA_EXTERNAL_INPUT = 15;

        /// <summary>
        /// 数据编号 16 - 定时状态
        /// 表示当前定时/采样状态：
        /// - 0: 采样中
        /// - 1: 非采样中
        /// 配合定时输入/定时器使用
        /// 读取：功能码0x03，寄存器数=1
        /// </summary>
        public const byte DATA_TIMING_STATUS = 16;

        /// <summary>
        /// 数据编号 17 - 发光停止状态
        /// 激光当前是否发光：
        /// - 0: 发光中
        /// - 1: 发光停止
        /// 用于确认节能或安全状态
        /// 读取：功能码0x03，寄存器数=1
        /// </summary>
        public const byte DATA_LASER_STATUS = 17;

        /// <summary>
        /// 数据编号 18 - 设置异常
        /// - 0: 设置正常
        /// - 1: 设置异常
        /// 通常在参数写入错误或不一致时置位
        /// 读取：功能码0x03，寄存器数=1
        /// </summary>
        public const byte DATA_SETTING_ERROR = 18;

        /// <summary>
        /// 数据编号 27 - 特殊错误输出⭐
        /// 与测量值有效性相关：
        /// - 0: PV正常输出
        /// - 1: PV无效输出
        /// - 2: PV超过显示屏上限值
        /// - 3: PV超过显示屏下限值
        /// 上位机可在此错误置位时屏蔽当前测量
        /// 读取：功能码0x03，寄存器数=1
        /// </summary>
        public const byte DATA_SPECIAL_ERROR = 27;

        /// <summary>
        /// 数据编号 28 - 光轴对准状态
        /// - 0: 光轴未对准
        /// - 1: 光轴对准
        /// 调试工位时非常有用，用于指导传感头与被测物位置调整
        /// 读取：功能码0x03，寄存器数=1
        /// </summary>
        public const byte DATA_AXIS_ALIGN_STATUS = 28;

        /// <summary>
        /// 数据编号 29 - 检测到的边缘数量
        /// 范围：0~99
        /// 边缘检测模式下可用来确认被测物是否到位、边缘数量是否正确
        /// 读取：功能码0x03，寄存器数=1
        /// </summary>
        public const byte DATA_EDGE_COUNT = 29;

        #endregion

        #region 控制操作（写入1触发，占用1个寄存器）

        /// <summary>
        /// 数据编号 86 - 零点漂移（归零）⭐
        /// 写入：功能码0x06，值=1触发
        /// 功能：将当前测量值强制设为0
        /// 使用场景：现场校准，消除安装误差
        /// 
        /// ⚠️ LG-1000地址变更：原MT1为28，现为86
        /// </summary>
        public const byte DATA_ZERO_DRIFT = 86;

        /// <summary>
        /// 数据编号 87 - 零点漂移复位⭐
        /// 写入：功能码0x06，值=1触发
        /// 功能：取消零点漂移，恢复原始测量值
        /// 
        /// ⚠️ LG-1000地址变更：原MT1为29，现为87
        /// </summary>
        public const byte DATA_ZERO_RESET = 87;

        /// <summary>
        /// 数据编号 88 - 执行复位（测量复位）⭐⭐⭐
        /// 写入：功能码0x06，值=1触发
        /// 功能：清除峰值/谷值保持值，用于开始新的测量周期
        /// 
        /// 偏摆度测量流程必备：每次测量新螺丝前必须执行此操作！
        /// 
        /// ⚠️ LG-1000地址变更：原MT1为30，现为88
        /// </summary>
        public const byte DATA_GENERAL_RESET = 88;

        #endregion

        #region 参数配置（读/写，占用1-2个寄存器）

        /// <summary>
        /// 数据编号 97 - 通道选择状态
        /// 选择当前通道功能：0~3（通道号）
        /// 偏摆工位常长期固定在通道0
        /// 读写：功能码0x03/0x06，寄存器数=1
        /// </summary>
        public const byte DATA_CHANNEL_SELECT = 97;

        /// <summary>
        /// 数据编号 98 - 通道0的HIGH侧设定值⭐
        /// 通道0的上限阈值（高限）
        /// P.V超过此值可判为HIGH NG
        /// 可用来配置"最大允许偏摆度"
        /// 读写：功能码0x03/0x10，寄存器数=2
        /// </summary>
        public const byte DATA_HIGH_THRESHOLD = 98;

        /// <summary>
        /// 数据编号 106 - 通道0的LOW侧设定值⭐
        /// 通道0的下限阈值（低限）
        /// 在"在窗口内OK"模式时，下限可为0或负值
        /// 读写：功能码0x03/0x10，寄存器数=2
        /// </summary>
        public const byte DATA_LOW_THRESHOLD = 106;

        /// <summary>
        /// 数据编号 114 - 通道0的预设值（漂移目标值）
        /// 零点漂移功能的目标值，一般设为0.000
        /// 配合零点漂移命令使用，可对基准位置漂移做补偿
        /// 读写：功能码0x03/0x10，寄存器数=2
        /// </summary>
        public const byte DATA_PRESET_VALUE = 114;

        /// <summary>
        /// 数据编号 127 - 滞后（Hysteresis）
        /// 判定迟滞量，范围：0 ~ +99.999
        /// 增大此值可避免接近阈值时输出频繁抖动
        /// 偏摆度判定一般可设一个较小的正值
        /// 读写：功能码0x03/0x10，寄存器数=2
        /// </summary>
        public const byte DATA_HYSTERESIS = 127;

        /// <summary>
        /// 数据编号 129 - 显示位数⭐
        /// 设置主显示的分辨率，用于换算倍率：
        /// - 0: 显示到0.0001（除以10000）
        /// - 1: 显示到0.001（除以1000）
        /// - 2: 显示到0.01（除以100）
        /// - 3: 显示到0.1（除以10）
        /// - 4: 显示到1（不除）
        /// 偏摆检测通常保持默认高分辨率(0)
        /// 读写：功能码0x03/0x06，寄存器数=1
        /// </summary>
        public const byte DATA_DISPLAY_DIGITS = 129;

        /// <summary>
        /// 数据编号 136 - 运算功能（运算模式设定）
        /// - 0: OFF（不进行附加运算）
        /// - 1: 加法
        /// - 2: 减法
        /// - 3: 双头模式等
        /// 影响数据编号5"运算值"的含义
        /// 偏摆度工位常用"单头+P-P模式"，可保持OFF
        /// 读写：功能码0x03/0x06，寄存器数=1
        /// </summary>
        public const byte DATA_COMPUTE_MODE = 136;

        /// <summary>
        /// 数据编号 146 - 保持功能设置⭐⭐⭐
        /// 设置测量保持模式：
        /// - 0: 样本保持（OFF，实时值）
        /// - 1: 峰值保持
        /// - 2: 谷值保持
        /// - 3: 峰-峰保持（P-P模式）⭐ 偏摆度测量必须使用
        /// - 4: 自动峰值保持
        /// - 5: 自动谷值保持
        /// 
        /// ⚠️ LG-1000地址变更：原MT1检测模式为140，现保持功能为146
        /// 
        /// 初始化时必须写入3以启用P-P模式！
        /// 读写：功能码0x03/0x06，寄存器数=1
        /// </summary>
        public const byte DATA_HOLD_MODE = 146;

        /// <summary>
        /// 数据编号 164 - 测量模式
        /// 选择测量模式类型：
        /// - 0: 边缘控制定位模式
        /// - 1: 外径/宽度测量
        /// - 2: 内径/空隙
        /// - 3: 玻璃边缘
        /// - 4: 引脚位置
        /// - 5: 引脚间隔判断
        /// - 6: 引脚直径判断
        /// - 7: 指定边缘间隔测量
        /// 
        /// 螺丝偏摆检测需要根据实际光路选择最合适的模式
        /// 读写：功能码0x03/0x06，寄存器数=1
        /// </summary>
        public const byte DATA_MEASURE_MODE = 164;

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

        #region 特殊值定义

        /// <summary>
        /// 保持模式值：峰-峰保持（P-P模式）⭐
        /// 写入DATA_HOLD_MODE时使用
        /// </summary>
        public const ushort HOLD_MODE_PP = 3;

        /// <summary>
        /// 保持模式值：样本保持（实时值，OFF）
        /// </summary>
        public const ushort HOLD_MODE_OFF = 0;

        /// <summary>
        /// 保持模式值：峰值保持
        /// </summary>
        public const ushort HOLD_MODE_PEAK = 1;

        /// <summary>
        /// 保持模式值：谷值保持
        /// </summary>
        public const ushort HOLD_MODE_VALLEY = 2;

        /// <summary>
        /// 控制输出状态掩码：GO（合格）- bit1
        /// 读取DATA_OUTPUT_STATE后，与此值按位与，非零表示OK
        /// </summary>
        public const ushort OUTPUT_MASK_GO = 0x02;

        /// <summary>
        /// 控制输出状态掩码：HIGH NG（超上限）- bit0
        /// </summary>
        public const ushort OUTPUT_MASK_HIGH_NG = 0x01;

        /// <summary>
        /// 控制输出状态掩码：LOW NG（低于下限）- bit2
        /// </summary>
        public const ushort OUTPUT_MASK_LOW_NG = 0x04;

        /// <summary>
        /// 特殊错误值：PV正常输出
        /// </summary>
        public const ushort SPECIAL_ERROR_NORMAL = 0;

        /// <summary>
        /// 特殊错误值：PV无效输出
        /// </summary>
        public const ushort SPECIAL_ERROR_INVALID = 1;

        /// <summary>
        /// 特殊错误值：PV超过显示屏上限值
        /// </summary>
        public const ushort SPECIAL_ERROR_OVER_HIGH = 2;

        /// <summary>
        /// 特殊错误值：PV超过显示屏下限值
        /// </summary>
        public const ushort SPECIAL_ERROR_OVER_LOW = 3;

        /// <summary>
        /// 触发复位/清零操作的写入值
        /// 写入DATA_GENERAL_RESET、DATA_ZERO_DRIFT等时使用
        /// </summary>
        public const ushort TRIGGER_VALUE = 1;

        #endregion

        #region 显示位数换算因子

        /// <summary>
        /// 根据显示位数设置获取换算因子
        /// </summary>
        /// <param name="displayDigits">DATA_DISPLAY_DIGITS读取的值</param>
        /// <returns>原始整数值需要除以此因子得到实际mm值</returns>
        public static double GetScaleFactor(int displayDigits)
        {
            switch (displayDigits)
            {
                case 0: return 10000.0; // 0.0001
                case 1: return 1000.0;  // 0.001
                case 2: return 100.0;   // 0.01
                case 3: return 10.0;    // 0.1
                case 4: return 1.0;     // 1
                default: return 10000.0; // 默认最高精度
            }
        }

        #endregion

        #region 辅助方法

        /// <summary>
        /// 构建OW-EN2完整寄存器地址
        /// OW-EN2特殊编码：地址 = [高字节:设备地址] [低字节:数据编号]
        /// </summary>
        /// <param name="deviceAddr">LG-1000设备地址（1~8），0表示OW-EN2模块自身</param>
        /// <param name="dataNumber">数据编号（参考本类常量定义）</param>
        /// <returns>完整的16位寄存器地址</returns>
        public static ushort BuildRegisterAddress(byte deviceAddr, byte dataNumber)
        {
            if (deviceAddr > 8)
            {
                throw new ArgumentOutOfRangeException(nameof(deviceAddr),
                    $"设备地址必须在0~8范围内，当前值：{deviceAddr}");
            }

            return (ushort)((deviceAddr << 8) | dataNumber);
        }

        /// <summary>
        /// 从完整寄存器地址解析设备地址
        /// </summary>
        public static byte ExtractDeviceAddress(ushort registerAddress)
        {
            return (byte)((registerAddress >> 8) & 0xFF);
        }

        /// <summary>
        /// 从完整寄存器地址解析数据编号
        /// </summary>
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
                || dataNumber == DATA_VALLEY
                || dataNumber == DATA_ANALOG_OUTPUT
                || dataNumber == DATA_HIGH_THRESHOLD
                || dataNumber == DATA_LOW_THRESHOLD
                || dataNumber == DATA_PRESET_VALUE
                || dataNumber == DATA_HYSTERESIS;
        }

        /// <summary>
        /// 判断数据编号是否为16位状态值（占用1个寄存器）
        /// </summary>
        public static bool Is16BitData(byte dataNumber)
        {
            return dataNumber == DATA_OUTPUT_STATE
                || dataNumber == DATA_ERROR_STATUS
                || dataNumber == DATA_EXTERNAL_INPUT
                || dataNumber == DATA_TIMING_STATUS
                || dataNumber == DATA_LASER_STATUS
                || dataNumber == DATA_SETTING_ERROR
                || dataNumber == DATA_SPECIAL_ERROR
                || dataNumber == DATA_AXIS_ALIGN_STATUS
                || dataNumber == DATA_EDGE_COUNT
                || dataNumber == DATA_ZERO_DRIFT
                || dataNumber == DATA_ZERO_RESET
                || dataNumber == DATA_GENERAL_RESET
                || dataNumber == DATA_CHANNEL_SELECT
                || dataNumber == DATA_DISPLAY_DIGITS
                || dataNumber == DATA_COMPUTE_MODE
                || dataNumber == DATA_HOLD_MODE
                || dataNumber == DATA_MEASURE_MODE;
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
                    return "原始值(R.V)";
                case DATA_COMPUTED:
                    return "运算值";
                case DATA_PEAK:
                    return "峰值保持";
                case DATA_VALLEY:
                    return "谷值保持";
                case DATA_ANALOG_OUTPUT:
                    return "模拟输出值";
                case DATA_OUTPUT_STATE:
                    return "控制输出状态";
                case DATA_ERROR_STATUS:
                    return "错误状态";
                case DATA_EXTERNAL_INPUT:
                    return "外部输入状态";
                case DATA_TIMING_STATUS:
                    return "定时状态";
                case DATA_LASER_STATUS:
                    return "发光停止状态";
                case DATA_SETTING_ERROR:
                    return "设置异常";
                case DATA_SPECIAL_ERROR:
                    return "特殊错误输出";
                case DATA_AXIS_ALIGN_STATUS:
                    return "光轴对准状态";
                case DATA_EDGE_COUNT:
                    return "边缘数量";
                case DATA_ZERO_DRIFT:
                    return "零点漂移";
                case DATA_ZERO_RESET:
                    return "零点复位";
                case DATA_GENERAL_RESET:
                    return "执行复位";
                case DATA_CHANNEL_SELECT:
                    return "通道选择";
                case DATA_HIGH_THRESHOLD:
                    return "HIGH阈值";
                case DATA_LOW_THRESHOLD:
                    return "LOW阈值";
                case DATA_PRESET_VALUE:
                    return "预设值";
                case DATA_HYSTERESIS:
                    return "滞后";
                case DATA_DISPLAY_DIGITS:
                    return "显示位数";
                case DATA_COMPUTE_MODE:
                    return "运算功能";
                case DATA_HOLD_MODE:
                    return "保持功能";
                case DATA_MEASURE_MODE:
                    return "测量模式";
                default:
                    return $"未知数据编号({dataNumber})";
            }
        }

        /// <summary>
        /// 解析控制输出状态，返回判定结果描述
        /// </summary>
        /// <param name="outputState">DATA_OUTPUT_STATE读取的值</param>
        /// <returns>判定结果描述</returns>
        public static string ParseOutputState(ushort outputState)
        {
            if ((outputState & OUTPUT_MASK_GO) != 0)
                return "GO (OK)";
            if ((outputState & OUTPUT_MASK_HIGH_NG) != 0)
                return "HIGH NG (超上限)";
            if ((outputState & OUTPUT_MASK_LOW_NG) != 0)
                return "LOW NG (低于下限)";
            return "无判定";
        }

        /// <summary>
        /// 判断控制输出状态是否为OK
        /// </summary>
        public static bool IsOutputStateOK(ushort outputState)
        {
            return (outputState & OUTPUT_MASK_GO) != 0;
        }

        /// <summary>
        /// 解析错误状态位，返回错误列表
        /// </summary>
        /// <param name="errorStatus">DATA_ERROR_STATUS读取的值</param>
        /// <returns>错误描述列表</returns>
        public static string[] ParseErrorStatus(ushort errorStatus)
        {
            var errors = new System.Collections.Generic.List<string>();

            if ((errorStatus & 0x0001) != 0) errors.Add("过流错误(ErC)");
            if ((errorStatus & 0x0002) != 0) errors.Add("EEPROM错误(ErE)");
            if ((errorStatus & 0x0004) != 0) errors.Add("发射/接收头反接(ErH RT)");
            if ((errorStatus & 0x0008) != 0) errors.Add("发射/接收头均错误(ERH TR)");
            if ((errorStatus & 0x0010) != 0) errors.Add("发射头错误(ERH T)");
            if ((errorStatus & 0x0020) != 0) errors.Add("接收头错误(ERH R)");
            if ((errorStatus & 0x0040) != 0) errors.Add("头激光错误(ErH laser)");
            if ((errorStatus & 0x0080) != 0) errors.Add("头量程错误(ErH range)");
            if ((errorStatus & 0x0100) != 0) errors.Add("发射头系统错误(ErH r-sys)");
            if ((errorStatus & 0x0200) != 0) errors.Add("接收头系统错误(ErH T-sys)");
            if ((errorStatus & 0x0400) != 0) errors.Add("通信错误(ER.con)");
            if ((errorStatus & 0x0800) != 0) errors.Add("单元台数错误(ER.unt)");
            if ((errorStatus & 0x1000) != 0) errors.Add("计算功能错误(ER.CAL)");

            return errors.ToArray();
        }

        #endregion

        #region 兼容性警告（已废弃的MT1常量）

        // ⚠️ 以下常量为旧MT1设备使用，在LG-1000上地址已变更
        // 保留这些定义仅用于迁移期间的警告提示，请勿使用！

        /// <summary>
        /// ❌ 已废弃：MT1的零点漂移地址，在LG-1000上为光轴对准状态（只读）
        /// 请使用 DATA_ZERO_DRIFT (86) 替代
        /// </summary>
        [Obsolete("MT1地址已废弃，LG-1000请使用DATA_ZERO_DRIFT(86)", true)]
        public const byte OBSOLETE_MT1_ZERO_DRIFT = 28;

        /// <summary>
        /// ❌ 已废弃：MT1的零点复位地址，在LG-1000上为边缘数量（只读）
        /// 请使用 DATA_ZERO_RESET (87) 替代
        /// </summary>
        [Obsolete("MT1地址已废弃，LG-1000请使用DATA_ZERO_RESET(87)", true)]
        public const byte OBSOLETE_MT1_ZERO_RESET = 29;

        /// <summary>
        /// ❌ 已废弃：MT1的复位地址，在LG-1000上为引脚1判定值
        /// 请使用 DATA_GENERAL_RESET (88) 替代
        /// </summary>
        [Obsolete("MT1地址已废弃，LG-1000请使用DATA_GENERAL_RESET(88)", true)]
        public const byte OBSOLETE_MT1_GENERAL_RESET = 30;

        /// <summary>
        /// ❌ 已废弃：MT1的检测模式地址，在LG-1000上为显示颜色
        /// 请使用 DATA_HOLD_MODE (146) 替代
        /// </summary>
        [Obsolete("MT1地址已废弃，LG-1000请使用DATA_HOLD_MODE(146)", true)]
        public const byte OBSOLETE_MT1_DETECTION_MODE = 140;

        #endregion
    }
}
