namespace RunoutInspection.Core.Enums
{
    /// MT1响应时间枚举（对应数据编号142）
    /// 影响传感器采样速度和噪声
    public enum ResponseTime
    {
        //超高速 - 微秒级
        Hsp = 0,

        //高速5ms
        High5ms = 1,

        //高速10ms
        High10ms = 2,

        //普通20ms
        Normal20ms = 3,

        //普通50ms
        Normal50ms = 4,

        //慢速100ms
        Slow100ms = 5,

        //慢速200ms
        Slow200ms = 6,
    }
}