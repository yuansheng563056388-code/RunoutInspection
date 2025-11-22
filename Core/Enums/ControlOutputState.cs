using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RunoutInspection.Core.Enums
{
    //模块输出状态枚举
    public enum ControlOutputState
    {
        // 所有输出OFF
        AllOff = 0,

        // HIGH输出ON - 测量值超过上限
        HighOn = 1,

        // GO输出ON - 测量值在合格范围内（OK）
        GoOn = 2,

        // LOW输出ON - 测量值低于下限
        LowOn = 4,

        // 错误输出 - 设备发生错误
        ErrorOn = 5,

        // HH输出ON - 测量值超过上上限
        HhOn = 8,

        // LL输出ON - 测量值低于下下限
        LlOn = 16
    }
}
