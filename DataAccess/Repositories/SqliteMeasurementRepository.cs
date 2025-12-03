using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Text;
using System.Threading.Tasks;
using RunoutInspection.Core.Entities;
using RunoutInspection.Core.Enums;
using RunoutInspection.Core.Interfaces;
using RunoutInspection.Utils.Extensions;

namespace RunoutInspection.DataAccess.Repositories
{
    /// <summary>
    /// 测量记录仓储实现类（SQLite）
    /// 实现对 Measurements 表的所有数据访问操作
    /// </summary>
    public class SqliteMeasurementRepository : IMeasurementRepository
    {
        private readonly string _connectionString;
        private readonly ILogger _logger;

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="connectionString">数据库连接字符串</param>
        /// <param name="logger">日志记录器（可选）</param>
        public SqliteMeasurementRepository(string connectionString, ILogger logger = null)
        {
            if (string.IsNullOrWhiteSpace(connectionString))
                throw new ArgumentNullException(nameof(connectionString), "数据库连接字符串不能为空");

            _connectionString = connectionString;
            _logger = logger;

            _logger?.DebugFormat("SqliteMeasurementRepository 已创建");
        }

        #region 添加记录

        /// <summary>
        /// 添加一条测量记录
        /// </summary>
        public async Task<long> AddAsync(RunoutMeasurement measurement)
        {
            if (measurement == null)
                throw new ArgumentNullException(nameof(measurement), "测量记录对象不能为空");

            try
            {
                _logger?.DebugFormat("添加测量记录：{0}，Runout={1:F4}mm，Result={2}",
                    measurement.BitSpecName, measurement.RunoutValue, measurement.Result);

                using (var connection = new SQLiteConnection(_connectionString))
                {
                    await connection.OpenAsync();

                    string sql = @"
                        INSERT INTO Measurements 
                            (Timestamp, BitSpecId, BitSpecName, 
                             MaxValue, MinValue, Runout, 
                             RunoutMin, RunoutMax, Result, 
                             Operator, WorkStation, BatchNo, SerialNo, Comment, 
                             CreatedTime) 
                        VALUES 
                            (@Timestamp, @BitSpecId, @BitSpecName, 
                             @MaxValue, @MinValue, @Runout, 
                             @RunoutMin, @RunoutMax, @Result, 
                             @Operator, @WorkStation, @BatchNo, @SerialNo, @Comment, 
                             @CreatedTime);
                        SELECT last_insert_rowid();";

                    using (var command = new SQLiteCommand(sql, connection))
                    {
                        AddMeasurementParameters(command, measurement);

                        var result = await command.ExecuteScalarAsync();
                        long newId = Convert.ToInt64(result);

                        _logger?.InfoFormat("测量记录添加成功，ID={0}，Runout={1:F4}mm，Result={2}",
                            newId, measurement.RunoutValue, measurement.ResultText);
                        return newId;
                    }
                }
            }
            catch (SQLiteException ex)
            {
                _logger?.ErrorFormat(ex, "添加测量记录失败：{0}", ex.Message);
                throw new InvalidOperationException($"添加测量记录失败：{ex.Message}", ex);
            }
        }

        #endregion

        #region 查询记录

        /// <summary>
        /// 多条件查询测量记录（支持分页）
        /// </summary>
        public async Task<List<RunoutMeasurement>> QueryAsync(
            DateTime? startTime,
            DateTime? endTime,
            int? bitSpecId,
            MeasurementResult? result,
            int pageIndex,
            int pageSize)
        {
            try
            {
                _logger?.DebugFormat("查询测量记录：时间={0}~{1}，规格ID={2}，结果={3}，页={4}，大小={5}",
                    startTime?.ToStandardString() ?? "不限",
                    endTime?.ToStandardString() ?? "不限",
                    bitSpecId?.ToString() ?? "不限",
                    result?.ToString() ?? "不限",
                    pageIndex, pageSize);

                using (var connection = new SQLiteConnection(_connectionString))
                {
                    await connection.OpenAsync();

                    // 构建动态查询条件
                    var sqlBuilder = new StringBuilder(@"
                        SELECT Id, Timestamp, BitSpecId, BitSpecName, 
                               MaxValue, MinValue, Runout, 
                               RunoutMin, RunoutMax, Result, 
                               Operator, WorkStation, BatchNo, SerialNo, Comment, 
                               CreatedTime 
                        FROM Measurements");

                    var whereConditions = new List<string>();
                    
                    if (startTime.HasValue)
                        whereConditions.Add("Timestamp >= @StartTime");
                    
                    if (endTime.HasValue)
                        whereConditions.Add("Timestamp <= @EndTime");
                    
                    if (bitSpecId.HasValue)
                        whereConditions.Add("BitSpecId = @BitSpecId");
                    
                    if (result.HasValue)
                        whereConditions.Add("Result = @Result");

                    if (whereConditions.Count > 0)
                    {
                        sqlBuilder.Append(" WHERE ");
                        sqlBuilder.Append(string.Join(" AND ", whereConditions));
                    }

                    // 排序和分页
                    sqlBuilder.Append(" ORDER BY Timestamp DESC");
                    sqlBuilder.AppendFormat(" LIMIT {0} OFFSET {1}", pageSize, pageIndex * pageSize);

                    using (var command = new SQLiteCommand(sqlBuilder.ToString(), connection))
                    {
                        AddQueryParameters(command, startTime, endTime, bitSpecId, result);

                        using (var reader = await command.ExecuteReaderAsync())
                        {
                            var measurements = new List<RunoutMeasurement>();

                            while (await reader.ReadAsync())
                            {
                                measurements.Add(MapFromReader(reader));
                            }

                            _logger?.InfoFormat("查询到 {0} 条测量记录", measurements.Count);
                            return measurements;
                        }
                    }
                }
            }
            catch (SQLiteException ex)
            {
                _logger?.ErrorFormat(ex, "查询测量记录失败：{0}", ex.Message);
                throw new InvalidOperationException($"查询测量记录失败：{ex.Message}", ex);
            }
        }

        /// <summary>
        /// 获取符合条件的记录总数（用于分页）
        /// </summary>
        public async Task<int> GetCountAsync(
            DateTime? startTime,
            DateTime? endTime,
            int? bitSpecId,
            MeasurementResult? result)
        {
            try
            {
                using (var connection = new SQLiteConnection(_connectionString))
                {
                    await connection.OpenAsync();

                    // 构建动态查询条件
                    var sqlBuilder = new StringBuilder("SELECT COUNT(*) FROM Measurements");

                    var whereConditions = new List<string>();
                    
                    if (startTime.HasValue)
                        whereConditions.Add("Timestamp >= @StartTime");
                    
                    if (endTime.HasValue)
                        whereConditions.Add("Timestamp <= @EndTime");
                    
                    if (bitSpecId.HasValue)
                        whereConditions.Add("BitSpecId = @BitSpecId");
                    
                    if (result.HasValue)
                        whereConditions.Add("Result = @Result");

                    if (whereConditions.Count > 0)
                    {
                        sqlBuilder.Append(" WHERE ");
                        sqlBuilder.Append(string.Join(" AND ", whereConditions));
                    }

                    using (var command = new SQLiteCommand(sqlBuilder.ToString(), connection))
                    {
                        AddQueryParameters(command, startTime, endTime, bitSpecId, result);

                        var queryResult = await command.ExecuteScalarAsync();
                        int count = Convert.ToInt32(queryResult);

                        _logger?.DebugFormat("符合条件的记录总数：{0}", count);
                        return count;
                    }
                }
            }
            catch (SQLiteException ex)
            {
                _logger?.WarningFormat("获取记录总数失败：{0}", ex.Message);
                return 0;
            }
        }

        /// <summary>
        /// 根据ID获取单条记录
        /// </summary>
        public async Task<RunoutMeasurement> GetByIdAsync(long id)
        {
            if (id <= 0)
                throw new ArgumentException("记录ID无效", nameof(id));

            try
            {
                _logger?.DebugFormat("查询测量记录：ID={0}", id);

                using (var connection = new SQLiteConnection(_connectionString))
                {
                    await connection.OpenAsync();

                    string sql = @"
                        SELECT Id, Timestamp, BitSpecId, BitSpecName, 
                               MaxValue, MinValue, Runout, 
                               RunoutMin, RunoutMax, Result, 
                               Operator, WorkStation, BatchNo, SerialNo, Comment, 
                               CreatedTime 
                        FROM Measurements 
                        WHERE Id = @Id";

                    using (var command = new SQLiteCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@Id", id);

                        using (var reader = await command.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                var measurement = MapFromReader(reader);
                                _logger?.DebugFormat("测量记录查询成功：{0}", measurement.ToString());
                                return measurement;
                            }
                        }
                    }
                }

                _logger?.DebugFormat("测量记录ID={0}不存在", id);
                return null;
            }
            catch (SQLiteException ex)
            {
                _logger?.ErrorFormat(ex, "查询测量记录失败：ID={0}，错误：{1}", id, ex.Message);
                throw new InvalidOperationException($"查询测量记录失败：{ex.Message}", ex);
            }
        }

        /// <summary>
        /// 获取最近N条记录（按时间倒序）
        /// </summary>
        public async Task<List<RunoutMeasurement>> GetLatestAsync(int count)
        {
            if (count <= 0)
                throw new ArgumentException("记录数量必须大于0", nameof(count));

            try
            {
                _logger?.DebugFormat("查询最近 {0} 条测量记录", count);

                using (var connection = new SQLiteConnection(_connectionString))
                {
                    await connection.OpenAsync();

                    string sql = @"
                        SELECT Id, Timestamp, BitSpecId, BitSpecName, 
                               MaxValue, MinValue, Runout, 
                               RunoutMin, RunoutMax, Result, 
                               Operator, WorkStation, BatchNo, SerialNo, Comment, 
                               CreatedTime 
                        FROM Measurements 
                        ORDER BY Timestamp DESC 
                        LIMIT @Count";

                    using (var command = new SQLiteCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@Count", count);

                        using (var reader = await command.ExecuteReaderAsync())
                        {
                            var measurements = new List<RunoutMeasurement>();

                            while (await reader.ReadAsync())
                            {
                                measurements.Add(MapFromReader(reader));
                            }

                            _logger?.InfoFormat("查询到最近 {0} 条记录", measurements.Count);
                            return measurements;
                        }
                    }
                }
            }
            catch (SQLiteException ex)
            {
                _logger?.ErrorFormat(ex, "查询最近记录失败：{0}", ex.Message);
                throw new InvalidOperationException($"查询最近记录失败：{ex.Message}", ex);
            }
        }

        #endregion

        #region 私有辅助方法

        /// <summary>
        /// 添加测量记录参数到命令
        /// </summary>
        private void AddMeasurementParameters(SQLiteCommand command, RunoutMeasurement measurement)
        {
            command.Parameters.AddWithValue("@Timestamp", measurement.MeasureTime.ToStandardString());
            command.Parameters.AddWithValue("@BitSpecId", measurement.BitSpecId);
            command.Parameters.AddWithValue("@BitSpecName", measurement.BitSpecName ?? string.Empty);
            
            //command.Parameters.AddWithValue("@MaxValue", measurement.PeakValue);
            //command.Parameters.AddWithValue("@MinValue", measurement.ValleyValue);
            command.Parameters.AddWithValue("@Runout", measurement.RunoutValue);
            
            command.Parameters.AddWithValue("@RunoutMin", measurement.RunoutMin);
            command.Parameters.AddWithValue("@RunoutMax", measurement.RunoutMax);
            command.Parameters.AddWithValue("@Result", (int)measurement.Result);  // enum → int
            
            command.Parameters.AddWithValue("@Operator", DBNull.Value);  // 暂未使用
            command.Parameters.AddWithValue("@WorkStation", DBNull.Value);  // 暂未使用
            command.Parameters.AddWithValue("@BatchNo", DBNull.Value);  // 暂未使用
            command.Parameters.AddWithValue("@SerialNo", DBNull.Value);  // 暂未使用
            command.Parameters.AddWithValue("@Comment", measurement.Remark ?? string.Empty);
            
            command.Parameters.AddWithValue("@CreatedTime", DateTime.Now.ToStandardString());
        }

        /// <summary>
        /// 添加查询参数到命令
        /// </summary>
        private void AddQueryParameters(
            SQLiteCommand command,
            DateTime? startTime,
            DateTime? endTime,
            int? bitSpecId,
            MeasurementResult? result)
        {
            if (startTime.HasValue)
                command.Parameters.AddWithValue("@StartTime", startTime.Value.ToStandardString());
            
            if (endTime.HasValue)
                command.Parameters.AddWithValue("@EndTime", endTime.Value.ToStandardString());
            
            if (bitSpecId.HasValue)
                command.Parameters.AddWithValue("@BitSpecId", bitSpecId.Value);
            
            if (result.HasValue)
                command.Parameters.AddWithValue("@Result", (int)result.Value);
        }

        /// <summary>
        /// 从 DataReader 映射到实体对象
        /// </summary>
        private RunoutMeasurement MapFromReader(System.Data.Common.DbDataReader reader)
        {
            return new RunoutMeasurement
            {
                Id = reader.GetInt64(reader.GetOrdinal("Id")),
                MeasureTime = DateTime.Parse(reader.GetString(reader.GetOrdinal("Timestamp"))),
                BitSpecId = reader.GetInt32(reader.GetOrdinal("BitSpecId")),
                BitSpecName = reader.GetString(reader.GetOrdinal("BitSpecName")),
                
                //PeakValue = reader.GetDouble(reader.GetOrdinal("MaxValue")),
                //ValleyValue = reader.GetDouble(reader.GetOrdinal("MinValue")),
                RunoutValue = reader.GetDouble(reader.GetOrdinal("Runout")),
                
                RunoutMin = reader.GetDouble(reader.GetOrdinal("RunoutMin")),
                RunoutMax = reader.GetDouble(reader.GetOrdinal("RunoutMax")),
                Result = (MeasurementResult)reader.GetInt32(reader.GetOrdinal("Result")),
                
                Remark = reader.IsDBNull(reader.GetOrdinal("Comment"))
                    ? string.Empty
                    : reader.GetString(reader.GetOrdinal("Comment"))
            };
        }

        #endregion
    }
}
