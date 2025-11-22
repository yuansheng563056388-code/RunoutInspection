using System;
using System.Collections.Generic;
using System.Text;

namespace RunoutInspection.Core.Entities
{
    /// 诊断报告实体类
    /// 用于设备诊断界面
    public class DiagnosticsReport
    {
        // 诊断时间

        public DateTime DiagnosticsTime { get; set; }

        // 诊断项目列表
        public List<DiagnosticsItem> Items { get; set; }

        // 错误列表
        public List<string> Errors { get; set; }

        // 警告列表
        public List<string> Warnings { get; set; }

        // 建议操作
        public List<string> Suggestions { get; set; }

        // 诊断是否全部通过
        public bool AllPassed { get; set; }

        // 总耗时（毫秒）
        public long TotalElapsedMs { get; set; }

        public DiagnosticsReport()
        {
            DiagnosticsTime = DateTime.Now;
            Items = new List<DiagnosticsItem>();
            Errors = new List<string>();
            Warnings = new List<string>();
            Suggestions = new List<string>();
            AllPassed = true;
        }

        // 添加诊断项
        public void AddItem(string name, bool success, string message, long elapsedMs = 0)
        {
            Items.Add(new DiagnosticsItem
            {
                Name = name,
                Success = success,
                Message = message,
                ElapsedMs = elapsedMs
            });

            if (!success)
                AllPassed = false;
        }

        // 添加错误
        public void AddError(string error)
        {
            Errors.Add(error);
            AllPassed = false;
        }

        // 添加警告
        public void AddWarning(string warning)
        {
            Warnings.Add(warning);
        }

        // 添加建议
        public void AddSuggestion(string suggestion)
        {
            Suggestions.Add(suggestion);
        }

        // 生成报告文本（用于日志或导出）
        public string GenerateReportText()
        {
            var sb = new StringBuilder();
            sb.AppendLine("========================================");
            sb.AppendLine($"诊断报告 - {DiagnosticsTime:yyyy-MM-dd HH:mm:ss}");
            sb.AppendLine("========================================");
            sb.AppendLine();

            sb.AppendLine($"总体结果: {(AllPassed ? "✓ 全部通过" : "✗ 存在问题")}");
            sb.AppendLine($"总耗时: {TotalElapsedMs}ms");
            sb.AppendLine();

            sb.AppendLine("诊断项目:");
            foreach (var item in Items)
            {
                sb.AppendLine($"  {(item.Success ? "✓" : "✗")} {item.Name}: {item.Message} ({item.ElapsedMs}ms)");
            }
            sb.AppendLine();

            if (Errors.Count > 0)
            {
                sb.AppendLine("错误列表:");
                foreach (var error in Errors)
                {
                    sb.AppendLine($"  ✗ {error}");
                }
                sb.AppendLine();
            }

            if (Warnings.Count > 0)
            {
                sb.AppendLine("警告列表:");
                foreach (var warning in Warnings)
                {
                    sb.AppendLine($"  ⚠ {warning}");
                }
                sb.AppendLine();
            }

            if (Suggestions.Count > 0)
            {
                sb.AppendLine("建议操作:");
                foreach (var suggestion in Suggestions)
                {
                    sb.AppendLine($"  → {suggestion}");
                }
                sb.AppendLine();
            }

            sb.AppendLine("========================================");
            return sb.ToString();
        }

        /// 重写ToString
        public override string ToString()
        {
            return $"诊断报告: {(AllPassed ? "通过" : "失败")}, 项目数:{Items.Count}, 错误数:{Errors.Count}";
        }
    }

    /// 诊断项目类（嵌套类）
    public class DiagnosticsItem
    {
        /// <summary>
        /// 诊断项目名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 是否成功
        /// </summary>
        public bool Success { get; set; }

        /// <summary>
        /// 消息描述
        /// </summary>
        public string Message { get; set; }

        /// <summary>
        /// 耗时（毫秒）
        /// </summary>
        public long ElapsedMs { get; set; }
    }
}
