using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RunoutInspection.Core.Enums
{
    //测量枚举类型
    public enum MeasurementResult
    {
        //合格-在偏摆度合适范围之内
        OK = 0,

        //不合格-不在偏摆度合适范围之内
        NG = 1,

        //错误-设备出现故障或者连接失败
        Error= 2,
    }
}
