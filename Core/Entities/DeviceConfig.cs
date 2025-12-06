namespace RunoutInspection.Core.Entities
{
    /// <summary>
    /// 设备配置实体类
    /// 包含OW-EN2/MT1的所有通信和测量参数
    /// </summary>
    public class DeviceConfig
    {
        #region 网络配置

        // OW-EN2的IP地址
        public string IP { get; set; }

        //OW-EN2的TCP端口
        public int Port { get; set; }

        // OW-EN2通讯模块的Unit ID（Modbus从站地址）
        public byte UnitId { get; set; }

        // 设备地址（用于计算寄存器地址的高字节）
        public byte MT1DeviceAddress { get; set; }

        #endregion

        #region 通信参数

        // 连接超时时间（毫秒）
        public int ConnectionTimeout { get; set; }

        // 读取超时时间（毫秒）
        public int ReadTimeout { get; set; }

        // 通信失败重试次数
        public int RetryCount { get; set; }
        // 重试延迟时间（毫秒）
        public int RetryDelay { get; set; }

        #endregion

        #region 测量参数

        // 测量窗口时长（毫秒）
        // P-P模式下等待峰谷值稳定的时间
        public int MeasurementWindow { get; set; }

        // 采样间隔（毫秒）
        public int SamplingInterval { get; set; }

        #endregion

        #region 自动重连配置

        //是否启用自动重连
        public bool AutoReconnect { get; set; }

        //重连间隔（毫秒）
        public int ReconnectInterval { get; set; }

        //最大重连次数（0 = 无限重试）
        public int MaxReconnectAttempts { get; set; }

        #endregion

        // 构造函数（设置默认值）
        public DeviceConfig()
        {
            // 网络配置默认值
            IP = "192.168.2.99";
            Port = 64000;
            UnitId = 1;
            MT1DeviceAddress = 1;

            // 通信参数默认值
            ConnectionTimeout = 5000;
            ReadTimeout = 3000;
            RetryCount = 3;
            RetryDelay = 500;

            // 测量参数默认值
            MeasurementWindow = 3000;
            SamplingInterval = 100;

            // 自动重连默认值
            AutoReconnect = true;
            ReconnectInterval = 5000;      // 5秒重试一次
            MaxReconnectAttempts = 0;      // 无限重试
        }

        // 验证配置是否有效
        public bool Validate(out string errorMessage)
        {
            if (string.IsNullOrWhiteSpace(IP))
            {
                errorMessage = "IP地址不能为空";
                return false;
            }

            if (Port <= 0 || Port > 65535)
            {
                errorMessage = "端口必须在1-65535之间";
                return false;
            }

            if (MeasurementWindow < 100)
            {
                errorMessage = "测量窗口不能小于100ms";
                return false;
            }

            errorMessage = string.Empty;
            return true;
        }

        /// 重写ToString
        public override string ToString()
        {
            return $"{IP}:{Port} (Unit={UnitId}, MT1={MT1DeviceAddress})";
        }
    }
}
