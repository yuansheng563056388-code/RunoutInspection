using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Threading.Tasks;
using RunoutInspection.Core.Entities;
using RunoutInspection.Core.Interfaces;
using RunoutInspection.Utils.Extensions;

namespace RunoutInspection.DataAccess.Repositories
{
    /// <summary>
    /// 批头规格仓储实现类（SQLite）
    /// 实现对 ScrewBitSpecs 表的所有数据访问操作
    /// </summary>
    public class SqliteBitSpecRepository : IBitSpecRepository
    {
        private readonly string _connectionString;
        private readonly ILogger _logger;

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="connectionString">数据库连接字符串</param>
        /// <param name="logger">日志记录器（可选）</param>
        public SqliteBitSpecRepository(string connectionString, ILogger logger = null)
        {
            if (string.IsNullOrWhiteSpace(connectionString))
                throw new ArgumentNullException(nameof(connectionString), "数据库连接字符串不能为空");

            _connectionString = connectionString;
            _logger = logger;

            _logger?.DebugFormat("SqliteBitSpecRepository 已创建，连接字符串：{0}", 
                connectionString.Substring(0, Math.Min(50, connectionString.Length)));
        }

        #region 添加和更新

        /// <summary>
        /// 添加新规格
        /// </summary>
        public async Task<int> AddAsync(ScrewBitSpec spec)
        {
            if (spec == null)
                throw new ArgumentNullException(nameof(spec), "批头规格对象不能为空");

            // 验证数据
            if (!spec.Validate(out string errorMessage))
            {
                _logger?.ErrorFormat("规格数据验证失败：{0}", errorMessage);
                throw new ArgumentException(errorMessage, nameof(spec));
            }

            try
            {
                _logger?.DebugFormat("添加新规格：{0}", spec.Name);

                // 检查名称是否已存在
                if (await IsNameExistsAsync(spec.Name))
                {
                    string error = $"规格名称 '{spec.Name}' 已存在";
                    _logger?.Warning(error);
                    throw new InvalidOperationException(error);
                }

                using (var connection = new SQLiteConnection(_connectionString))
                {
                    await connection.OpenAsync();

                    string sql = @"
                        INSERT INTO ScrewBitSpecs 
                            (Name, RunoutMin, RunoutMax, Description, IsActive, CreatedTime, UpdatedTime) 
                        VALUES 
                            (@Name, @RunoutMin, @RunoutMax, @Description, @IsActive, @CreatedTime, @UpdatedTime);
                        SELECT last_insert_rowid();";

                    using (var command = new SQLiteCommand(sql, connection))
                    {
                        AddSpecParameters(command, spec);

                        var result = await command.ExecuteScalarAsync();
                        int newId = Convert.ToInt32(result);

                        _logger?.InfoFormat("规格添加成功，ID={0}，名称={1}", newId, spec.Name);
                        return newId;
                    }
                }
            }
            catch (SQLiteException ex)
            {
                _logger?.ErrorFormat(ex, "添加规格失败：{0}", ex.Message);
                throw new InvalidOperationException($"添加规格失败：{ex.Message}", ex);
            }
        }

        /// <summary>
        /// 更新规格信息
        /// </summary>
        public async Task UpdateAsync(ScrewBitSpec spec)
        {
            if (spec == null)
                throw new ArgumentNullException(nameof(spec), "批头规格对象不能为空");

            if (spec.Id <= 0)
                throw new ArgumentException("规格ID无效", nameof(spec));

            // 验证数据
            if (!spec.Validate(out string errorMessage))
            {
                _logger?.ErrorFormat("规格数据验证失败：{0}", errorMessage);
                throw new ArgumentException(errorMessage, nameof(spec));
            }

            try
            {
                _logger?.DebugFormat("更新规格：ID={0}，名称={1}", spec.Id, spec.Name);

                // 检查名称是否与其他规格冲突
                if (await IsNameExistsAsync(spec.Name, spec.Id))
                {
                    string error = $"规格名称 '{spec.Name}' 已被其他规格使用";
                    _logger?.Warning(error);
                    throw new InvalidOperationException(error);
                }

                using (var connection = new SQLiteConnection(_connectionString))
                {
                    await connection.OpenAsync();

                    string sql = @"
                        UPDATE ScrewBitSpecs 
                        SET 
                            Name = @Name,
                            RunoutMin = @RunoutMin,
                            RunoutMax = @RunoutMax,
                            Description = @Description,
                            IsActive = @IsActive,
                            UpdatedTime = @UpdatedTime
                        WHERE Id = @Id";

                    using (var command = new SQLiteCommand(sql, connection))
                    {
                        AddSpecParameters(command, spec);
                        command.Parameters.AddWithValue("@Id", spec.Id);

                        int affected = await command.ExecuteNonQueryAsync();

                        if (affected == 0)
                        {
                            _logger?.WarningFormat("规格ID={0}不存在，更新失败", spec.Id);
                            throw new InvalidOperationException($"规格ID={spec.Id}不存在");
                        }

                        _logger?.InfoFormat("规格更新成功，ID={0}，名称={1}", spec.Id, spec.Name);
                    }
                }
            }
            catch (SQLiteException ex)
            {
                _logger?.ErrorFormat(ex, "更新规格失败：{0}", ex.Message);
                throw new InvalidOperationException($"更新规格失败：{ex.Message}", ex);
            }
        }

        #endregion

        #region 删除

        /// <summary>
        /// 删除规格（软删除）
        /// </summary>
        public async Task<bool> DeleteAsync(int id)
        {
            if (id <= 0)
                throw new ArgumentException("规格ID无效", nameof(id));

            try
            {
                _logger?.DebugFormat("删除规格：ID={0}", id);

                // 检查是否有关联的测量记录
                if (await HasMeasurementsAsync(id))
                {
                    _logger?.WarningFormat("规格ID={0}有关联的测量记录，使用软删除", id);
                    
                    // 软删除：设置 IsActive = 0
                    using (var connection = new SQLiteConnection(_connectionString))
                    {
                        await connection.OpenAsync();

                        string sql = @"
                            UPDATE ScrewBitSpecs 
                            SET IsActive = 0, UpdatedTime = @UpdatedTime 
                            WHERE Id = @Id";

                        using (var command = new SQLiteCommand(sql, connection))
                        {
                            command.Parameters.AddWithValue("@Id", id);
                            command.Parameters.AddWithValue("@UpdatedTime", DateTime.Now.ToStandardString());

                            int affected = await command.ExecuteNonQueryAsync();

                            if (affected > 0)
                            {
                                _logger?.InfoFormat("规格软删除成功，ID={0}（设置为未启用）", id);
                                return true;
                            }
                        }
                    }
                }
                else
                {
                    // 物理删除：直接从数据库中删除
                    using (var connection = new SQLiteConnection(_connectionString))
                    {
                        await connection.OpenAsync();

                        string sql = "DELETE FROM ScrewBitSpecs WHERE Id = @Id";

                        using (var command = new SQLiteCommand(sql, connection))
                        {
                            command.Parameters.AddWithValue("@Id", id);

                            int affected = await command.ExecuteNonQueryAsync();

                            if (affected > 0)
                            {
                                _logger?.InfoFormat("规格物理删除成功，ID={0}", id);
                                return true;
                            }
                        }
                    }
                }

                _logger?.WarningFormat("规格ID={0}不存在，删除失败", id);
                return false;
            }
            catch (SQLiteException ex)
            {
                _logger?.ErrorFormat(ex, "删除规格失败：ID={0}，错误：{1}", id, ex.Message);
                throw new InvalidOperationException($"删除规格失败：{ex.Message}", ex);
            }
        }

        #endregion

        #region 查询

        /// <summary>
        /// 根据ID获取规格
        /// </summary>
        public async Task<ScrewBitSpec> GetByIdAsync(int id)
        {
            if (id <= 0)
                throw new ArgumentException("规格ID无效", nameof(id));

            try
            {
                _logger?.DebugFormat("查询规格：ID={0}", id);

                using (var connection = new SQLiteConnection(_connectionString))
                {
                    await connection.OpenAsync();

                    string sql = @"
                        SELECT Id, Name, RunoutMin, RunoutMax, Description, IsActive, CreatedTime, UpdatedTime 
                        FROM ScrewBitSpecs 
                        WHERE Id = @Id";

                    using (var command = new SQLiteCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@Id", id);

                        using (var reader = await command.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                var spec = MapFromReader(reader);
                                _logger?.DebugFormat("规格查询成功：{0}", spec.Name);
                                return spec;
                            }
                        }
                    }
                }

                _logger?.DebugFormat("规格ID={0}不存在", id);
                return null;
            }
            catch (SQLiteException ex)
            {
                _logger?.ErrorFormat(ex, "查询规格失败：ID={0}，错误：{1}", id, ex.Message);
                throw new InvalidOperationException($"查询规格失败：{ex.Message}", ex);
            }
        }

        /// <summary>
        /// 获取所有规格（包括未启用的）
        /// </summary>
        public async Task<List<ScrewBitSpec>> GetAllAsync()
        {
            try
            {
                _logger?.Debug("查询所有规格（包括未启用）");

                using (var connection = new SQLiteConnection(_connectionString))
                {
                    await connection.OpenAsync();

                    string sql = @"
                        SELECT Id, Name, RunoutMin, RunoutMax, Description, IsActive, CreatedTime, UpdatedTime 
                        FROM ScrewBitSpecs 
                        ORDER BY Name";

                    using (var command = new SQLiteCommand(sql, connection))
                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        var specs = new List<ScrewBitSpec>();

                        while (await reader.ReadAsync())
                        {
                            specs.Add(MapFromReader(reader));
                        }

                        _logger?.InfoFormat("查询到 {0} 个规格", specs.Count);
                        return specs;
                    }
                }
            }
            catch (SQLiteException ex)
            {
                _logger?.ErrorFormat(ex, "查询所有规格失败：{0}", ex.Message);
                throw new InvalidOperationException($"查询所有规格失败：{ex.Message}", ex);
            }
        }

        /// <summary>
        /// 获取所有启用的规格
        /// </summary>
        public async Task<List<ScrewBitSpec>> GetActiveAsync()
        {
            try
            {
                _logger?.Debug("查询已启用的规格");

                using (var connection = new SQLiteConnection(_connectionString))
                {
                    await connection.OpenAsync();

                    string sql = @"
                        SELECT Id, Name, RunoutMin, RunoutMax, Description, IsActive, CreatedTime, UpdatedTime 
                        FROM ScrewBitSpecs 
                        WHERE IsActive = 1 
                        ORDER BY Name";

                    using (var command = new SQLiteCommand(sql, connection))
                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        var specs = new List<ScrewBitSpec>();

                        while (await reader.ReadAsync())
                        {
                            specs.Add(MapFromReader(reader));
                        }

                        _logger?.InfoFormat("查询到 {0} 个已启用规格", specs.Count);
                        return specs;
                    }
                }
            }
            catch (SQLiteException ex)
            {
                _logger?.ErrorFormat(ex, "查询已启用规格失败：{0}", ex.Message);
                throw new InvalidOperationException($"查询已启用规格失败：{ex.Message}", ex);
            }
        }

        #endregion

        #region 验证和检查

        /// <summary>
        /// 检查规格名称是否已存在
        /// </summary>
        public async Task<bool> IsNameExistsAsync(string name, int? excludeId = null)
        {
            if (string.IsNullOrWhiteSpace(name))
                return false;

            try
            {
                using (var connection = new SQLiteConnection(_connectionString))
                {
                    await connection.OpenAsync();

                    string sql = excludeId.HasValue
                        ? "SELECT COUNT(*) FROM ScrewBitSpecs WHERE Name = @Name AND Id != @ExcludeId"
                        : "SELECT COUNT(*) FROM ScrewBitSpecs WHERE Name = @Name";

                    using (var command = new SQLiteCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@Name", name);
                        if (excludeId.HasValue)
                        {
                            command.Parameters.AddWithValue("@ExcludeId", excludeId.Value);
                        }

                        var result = await command.ExecuteScalarAsync();
                        int count = Convert.ToInt32(result);

                        bool exists = count > 0;
                        _logger?.DebugFormat("规格名称 '{0}' 存在性检查：{1}", name, exists ? "已存在" : "不存在");
                        return exists;
                    }
                }
            }
            catch (SQLiteException ex)
            {
                _logger?.WarningFormat("检查规格名称存在性失败：{0}", ex.Message);
                return false;
            }
        }

        /// <summary>
        /// 检查规格是否有关联的测量记录
        /// </summary>
        public async Task<bool> HasMeasurementsAsync(int id)
        {
            if (id <= 0)
                return false;

            try
            {
                using (var connection = new SQLiteConnection(_connectionString))
                {
                    await connection.OpenAsync();

                    string sql = "SELECT COUNT(*) FROM Measurements WHERE BitSpecId = @Id";

                    using (var command = new SQLiteCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@Id", id);

                        var result = await command.ExecuteScalarAsync();
                        int count = Convert.ToInt32(result);

                        bool hasMeasurements = count > 0;
                        _logger?.DebugFormat("规格ID={0}关联测量记录检查：{1}条", id, count);
                        return hasMeasurements;
                    }
                }
            }
            catch (SQLiteException ex)
            {
                _logger?.WarningFormat("检查规格关联记录失败：{0}", ex.Message);
                return false;
            }
        }

        #endregion

        #region 私有辅助方法

        /// <summary>
        /// 添加规格参数到命令
        /// </summary>
        private void AddSpecParameters(SQLiteCommand command, ScrewBitSpec spec)
        {
            command.Parameters.AddWithValue("@Name", spec.Name);
            command.Parameters.AddWithValue("@RunoutMin", spec.RunoutMin);
            command.Parameters.AddWithValue("@RunoutMax", spec.RunoutMax);
            command.Parameters.AddWithValue("@Description", spec.Description ?? string.Empty);
            command.Parameters.AddWithValue("@IsActive", spec.IsActive ? 1 : 0);  // bool → int
            command.Parameters.AddWithValue("@CreatedTime", spec.CreatedTime.ToStandardString());
            command.Parameters.AddWithValue("@UpdatedTime", DateTime.Now.ToStandardString());
        }

        /// <summary>
        /// 从 DataReader 映射到实体对象
        /// </summary>
        private ScrewBitSpec MapFromReader(System.Data.Common.DbDataReader reader)
        {
            return new ScrewBitSpec
            {
                Id = reader.GetInt32(reader.GetOrdinal("Id")),
                Name = reader.GetString(reader.GetOrdinal("Name")),
                RunoutMin = reader.GetDouble(reader.GetOrdinal("RunoutMin")),
                RunoutMax = reader.GetDouble(reader.GetOrdinal("RunoutMax")),
                Description = reader.IsDBNull(reader.GetOrdinal("Description"))
                    ? string.Empty
                    : reader.GetString(reader.GetOrdinal("Description")),
                IsActive = reader.GetInt32(reader.GetOrdinal("IsActive")) == 1,  // int → bool
                CreatedTime = DateTime.Parse(reader.GetString(reader.GetOrdinal("CreatedTime"))),
                UpdatedTime = reader.IsDBNull(reader.GetOrdinal("UpdatedTime"))
                    ? DateTime.MinValue
                    : DateTime.Parse(reader.GetString(reader.GetOrdinal("UpdatedTime")))
            };
        }

        #endregion
    }
}
