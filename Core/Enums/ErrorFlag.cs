namespace RunoutInspection.Core.Enums
{
    /// 传感器错误标志枚举（对应数据编号12）
    /// 这是一个位标志枚举，每一位代表一种错误
    /// 可以同时发生多个错误（位或操作）
    [System.Flags]
    public enum ErrorFlag
    {
        // 无错误
        None = 0x0000,

        // 过流错误 (ErC)
        OverCurrent = 0x0001,

        // 传感器头错误 (ErH)
        SensorHead = 0x0002,

        // 头系统错误 (ErH.sys)
        HeadSystem = 0x0004,

        // EEPROM错误 (ErE)
        EepromError = 0x0008,

        // 堵塞检测错误 (Er.chk)
        Blockage = 0x0010,

        // 自定时延迟错误 (Er.dLY)
        TimingDelay = 0x0020,

        // 单元台数错误 (Er.unt)
        UnitCountError = 0x0040,

        // 通信错误
        CommunicationError = 0x0080,

        // 运算错误 (Er.CAL)
        CalculationError = 0x0100,

        // 运算专用模式错误
        ComputationModeError = 0x0200,

        // ALL.GO输出错误
        AllGoOutputError = 0x0400,

        // 模拟量输出错误 (ErA)
        AnalogOutputError = 0x0800
    }
}
