using System;

namespace RunoutInspection.Core.Entities
{
    /// <summary>
    /// 导出进度信息
    /// 用于流式导出时报告进度
    /// </summary>
    public class ExportProgress
    {
        /// <summary>
        /// 已导出的记录数
        /// </summary>
        public int ExportedCount { get; set; }

        /// <summary>
        /// 总记录数
        /// </summary>
        public int TotalCount { get; set; }

        /// <summary>
        /// 进度百分比（0-100）
        /// </summary>
        public int Percentage => TotalCount > 0 ? (ExportedCount * 100 / TotalCount) : 0;

        /// <summary>
        /// 进度消息
        /// </summary>
        public string Message { get; set; }

        /// <summary>
        /// 是否已完成
        /// </summary>
        public bool IsCompleted => ExportedCount >= TotalCount && TotalCount > 0;

        /// <summary>
        /// 创建进度信息
        /// </summary>
        public static ExportProgress Create(int exported, int total, string message = null)
        {
            return new ExportProgress
            {
                ExportedCount = exported,
                TotalCount = total,
                Message = message ?? $"已导出 {exported}/{total} 条记录"
            };
        }
    }
}


