using System;
using RunoutInspection.Core.Enums;

namespace RunoutInspection.Core.Entities
{
    /// 偏摆度测量记录实体类
    /// 保存每次测量的完整数据（包含规格快照，便于追溯）
    public class RunoutMeasurement
    {
        /// 测量记录ID（主键，数据库自增）
        public long Id { get; set; }

        /// 测量时间
        public DateTime MeasureTime { get; set; }

        /// 关联的批头规格ID（外键）
        public int BitSpecId { get; set; }

        /// 批头规格名称（快照，防止规格被修改后无法追溯）
        public string BitSpecName { get; set; }

        /// 峰值（单位：mm）
        //public double PeakValue { get; set; }

        /// 谷值（单位：mm）
        //public double ValleyValue { get; set; }

        /// 偏摆度（峰值-谷值，单位：mm）
        public double RunoutValue { get; set; }

        /// 允差下限（快照）
        public double RunoutMin { get; set; }

        /// 允差上限（快照）
        public double RunoutMax { get; set; }

        /// 测量结果（OK/NG/Error）
        public MeasurementResult Result { get; set; }

        /// MT1输出状态（数据编号11的值）
        /// 用于与上位机判定结果对比验证
        public int Mt1OutputState { get; set; }

        /// MT1错误状态（数据编号12的值）
        public ushort ErrorStatus { get; set; }

        /// 操作员姓名（可选）
        //public string OperatorName { get; set; }

        /// 工位编号（可选）
        //public string WorkstationId { get; set; }

        /// 备注信息
        public string Remark { get; set; }

        /// 构造函数
        public RunoutMeasurement()
        {
            MeasureTime = DateTime.Now;
            //OperatorName = string.Empty;
            //WorkstationId = string.Empty;
            Remark = string.Empty;
        }

        /// 判定结果是否为OK
        public bool IsOk => Result == MeasurementResult.OK;

        /// 判定结果是否为NG
        public bool IsNg => Result == MeasurementResult.NG;

        /// 获取结果的中文描述
        public string ResultText
        {
            get
            {
                switch (Result)
                {
                    case MeasurementResult.OK:
                        return "合格";
                    case MeasurementResult.NG:
                        return "不合格";
                    case MeasurementResult.Error:
                        return "错误";
                    default:
                        return "未知";
                }
            }
        }

        /// 重写ToString
        public override string ToString()
        {
            return $"[{MeasureTime:HH:mm:ss}] {BitSpecName}: {RunoutValue:F3}mm ({ResultText})";
        }
    }
}
