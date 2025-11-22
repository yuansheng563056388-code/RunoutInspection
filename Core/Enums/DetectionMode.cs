using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RunoutInspection.Core.Enums
{
    //检测模式
    public enum DetectionMode
    {
        //标准模式
        Standard = 0,

        //NG保持模式
        NgHold = 1,

        // 峰值模式
        Peak = 2,

        //谷值模式
        Valley = 3,

        //峰值至峰值模式（P-P）
        PeakToPeak = 4
    }
}
