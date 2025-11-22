using System;
using RunoutInspection.Core.Enums;

namespace RunoutInspection.Core.Entities
{
    /// 传感器状态实体类
    /// 用于实时监控设备状态
    public class SensorStatus
    {
        // 是否已连接到OW-EN2
        public bool IsConnected { get; set; }

        /// 已连接的MT1设备数量（读取OW-EN2数据编号15）
        /// 正常应为1
        public int ConnectedDeviceCount { get; set; }

        /// MT1错误状态（数据编号12）
        /// 0表示无错误
        public ushort Mt1ErrorStatus { get; set; }

        /// OW-EN2模块错误状态（数据编号16）
        public ushort ModuleErrorStatus { get; set; }

        /// 当前P.V值（判断值，单位：mm）
        public double CurrentPV { get; set; }

        /// 当前控制输出状态（数据编号11）
        public ControlOutputState CurrentOutputState { get; set; }

        /// 最后更新时间
        public DateTime LastUpdateTime { get; set; }

        public SensorStatus()
        {
            IsConnected = false;
            ConnectedDeviceCount = 0;
            Mt1ErrorStatus = 0;
            ModuleErrorStatus = 0;
            CurrentPV = 0;
            CurrentOutputState = ControlOutputState.AllOff;
            LastUpdateTime = DateTime.MinValue;
        }

        /// 是否有MT1错误
        public bool HasMt1Error => Mt1ErrorStatus != 0;

        /// 是否有模块错误
        public bool HasModuleError => ModuleErrorStatus != 0;

        /// 是否有任何错误
        public bool HasAnyError => HasMt1Error || HasModuleError;

        /// 获取状态描述
        public string StatusDescription
        {
            get
            {
                if (!IsConnected)
                    return "未连接";

                if (ConnectedDeviceCount == 0)
                    return "MT1未连接";

                if (HasAnyError)
                    return "设备错误";

                return "正常";
            }
        }

        /// 重写ToString
        public override string ToString()
        {
            return $"连接:{IsConnected}, 设备数:{ConnectedDeviceCount}, 状态:{StatusDescription}";
        }
    }
}
