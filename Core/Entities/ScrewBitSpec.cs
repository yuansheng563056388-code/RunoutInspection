using System;

namespace RunoutInspection.Core.Entities
{
    // 螺丝批头规格实体类
    // 用于定义不同规格批头的偏摆度允差范围
    public class ScrewBitSpec
    {
        /// 规格ID（主键，数据库自增）
        public int Id { get; set; }

        /// 规格名称（如"Bit-4mm"、"Bit-3mm"）
        /// 必须唯一
        public string Name { get; set; }

        /// 偏摆度允差下限（单位：mm）
        /// 必须 >= 0
        public double RunoutMin { get; set; }

        /// 偏摆度允差上限（单位：mm）
        /// 必须 > RunoutMin
        public double RunoutMax { get; set; }

        /// 规格描述/备注
        public string Description { get; set; }

        /// 是否启用（软删除标志）
        public bool IsActive { get; set; }

        /// 创建时间
        public DateTime CreatedTime { get; set; }

        /// 最后更新时间
        public DateTime UpdatedTime { get; set; }

        /// 构造函数（初始化默认值）
        public ScrewBitSpec()
        {
            IsActive = true;
            CreatedTime = DateTime.Now;
            UpdatedTime = DateTime.Now;
            Description = string.Empty;
        }

        /// 验证规格数据是否有效
        /// 验证是否通过
        public bool Validate(out string errorMessage)
        {
            // 名称不能为空
            if (string.IsNullOrWhiteSpace(Name))
            {
                errorMessage = "规格名称不能为空";
                return false;
            }

            // 允差下限必须 >= 0
            if (RunoutMin < 0)
            {
                errorMessage = "允差下限不能小于0";
                return false;
            }

            // 允差上限必须 > 允差下限
            if (RunoutMax <= RunoutMin)
            {
                errorMessage = "允差上限必须大于允差下限";
                return false;
            }

            errorMessage = string.Empty;
            return true;
        }

        /// 重写ToString方法，便于调试
        public override string ToString()
        {
            return $"{Name} ({RunoutMin:F3}~{RunoutMax:F3}mm)";
        }
    }
}