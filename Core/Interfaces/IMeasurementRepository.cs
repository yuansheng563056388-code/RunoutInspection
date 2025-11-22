using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using RunoutInspection.Core.Entities;
using RunoutInspection.Core.Enums;

namespace RunoutInspection.Core.Interfaces
{
    /// 测量记录仓储接口
    /// 封装RunoutMeasurement表的所有数据库操作
    public interface IMeasurementRepository
    {
        // 添加一条测量记录
        Task<long> AddAsync(RunoutMeasurement measurement);

        // 多条件查询测量记录（支持分页）
        Task<List<RunoutMeasurement>> QueryAsync(
            DateTime? startTime,
            DateTime? endTime,
            int? bitSpecId,
            MeasurementResult? result,//测量结果
            int pageIndex,//页索引
            int pageSize);//每页记录数

        // 获取符合条件的记录总数（用于分页）
        Task<int> GetCountAsync(
            DateTime? startTime,
            DateTime? endTime,
            int? bitSpecId,
            MeasurementResult? result
            );

        //根据ID获取单条记录
        /// 测量记录（不存在返回null）
        Task<RunoutMeasurement> GetByIdAsync(long id);

        /// 获取最近N条记录（按时间倒序）
        Task<List<RunoutMeasurement>> GetLatestAsync(int count);
    }
}