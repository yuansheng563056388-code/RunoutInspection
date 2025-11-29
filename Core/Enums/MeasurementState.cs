using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RunoutInspection.Core.Enums
{
    //测试状态机枚举
    public enum MeasurementState
    {
        // 空闲状态 - 等待开始测量
        Idle = 0,

        // 准备中 - 检查设备状态、清除错误
        Preparing = 1,

        // 测量中 - 正在采集峰谷值
        Measuring = 2,

        // 已完成 - 测量完成，结果已生成
        Completed = 3,

        // 已中止 - 测量被取消或发生错误
        Aborted = 4,

        // 错误状态 - 测量过程中发生错误
        Error = 5
    }
}
