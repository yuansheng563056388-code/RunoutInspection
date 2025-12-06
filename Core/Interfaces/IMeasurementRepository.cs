using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using RunoutInspection.Core.Entities;
using RunoutInspection.Core.Enums;

namespace RunoutInspection.Core.Interfaces
{
    /// <summary>
    /// 测量记录仓储接口
    /// 封装 RunoutMeasurement 表的所有数据库操作
    /// </summary>
    public interface IMeasurementRepository
    {
        /// <summary>
        /// 添加一条测量记录
        /// </summary>
        Task<long> AddAsync(RunoutMeasurement measurement);

        /// <summary>
        /// 多条件查询测量记录（支持分页）
        /// </summary>
        /// <param name="startTime">开始时间</param>
        /// <param name="endTime">结束时间</param>
        /// <param name="bitSpecId">批头规格ID</param>
        /// <param name="result">测量结果</param>
        /// <param name="pageIndex">页索引（1-based）</param>
        /// <param name="pageSize">每页记录数</param>
        Task<List<RunoutMeasurement>> QueryAsync(
            DateTime? startTime,
            DateTime? endTime,
            int? bitSpecId,
            MeasurementResult? result,
            int pageIndex,
            int pageSize);

        /// <summary>
        /// 获取符合条件的记录总数（用于分页）
        /// </summary>
        Task<int> GetCountAsync(
            DateTime? startTime,
            DateTime? endTime,
            int? bitSpecId,
            MeasurementResult? result);

        /// <summary>
        /// 根据ID获取单条记录
        /// </summary>
        /// <returns>测量记录（不存在返回 null）</returns>
        Task<RunoutMeasurement> GetByIdAsync(long id);

        /// <summary>
        /// 获取最近N条记录（按时间倒序）
        /// </summary>
        Task<List<RunoutMeasurement>> GetLatestAsync(int count);

        /// <summary>
        /// 流式导出到 CSV 文件（避免大数据量 OOM）
        /// </summary>
        /// <param name="filePath">导出文件路径</param>
        /// <param name="startTime">开始时间</param>
        /// <param name="endTime">结束时间</param>
        /// <param name="bitSpecId">批头规格ID</param>
        /// <param name="result">测量结果</param>
        /// <param name="progress">进度报告</param>
        /// <param name="cancellationToken">取消令牌</param>
        /// <returns>导出的记录数</returns>
        Task<int> ExportToCsvStreamAsync(
            string filePath,
            DateTime? startTime,
            DateTime? endTime,
            int? bitSpecId,
            MeasurementResult? result,
            IProgress<ExportProgress> progress,
            CancellationToken cancellationToken);
    }
}