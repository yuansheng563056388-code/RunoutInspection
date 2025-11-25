using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RunoutInspection.Core.Enums
{
    /// <summary>
    /// MT1控制输出状态枚举
    /// 对应数据编号11，表示MT1的判定结果
    /// </summary>
    public enum ControlOutputState
    {
        /// <summary>
        /// 未知状态（用于初始化或读取失败）
        /// </summary>
        Unknown = -1,

        /// <summary>
        /// 所有输出OFF（无判定）
        /// </summary>
        AllOff = 0,

        /// <summary>
        /// HIGH输出ON - 测量值超过上限（+NG）
        /// </summary>
        HighOn = 1,

        /// <summary>
        /// GO输出ON - 测量值在合格范围内（OK）⭐
        /// </summary>
        GoOn = 2,

        /// <summary>
        /// LOW输出ON - 测量值低于下限（-NG）
        /// </summary>
        LowOn = 4,

        /// <summary>
        /// 错误输出 - 设备发生错误
        /// </summary>
        ErrorOn = 5,

        /// <summary>
        /// HH输出ON - 测量值超过上上限
        /// </summary>
        HhOn = 8,

        /// <summary>
        /// LL输出ON - 测量值低于下下限
        /// </summary>
        LlOn = 16
    }
}
