using System;
using System.Data.SQLite;
using System.IO;
using RunoutInspection.Core.Interfaces;
using RunoutInspection.DataAccess.Sql;
using RunoutInspection.DataAccess.Sql.Migrations;
using RunoutInspection.Utils.Extensions;

namespace RunoutInspection.DataAccess.Initializers
{
    /// <summary>
    /// 数据库初始化器
    /// 负责数据库文件创建、表结构初始化、默认数据插入等
    /// </summary>
    public class DatabaseInitializer
    {
        private readonly string _connectionString;
        private readonly string _databaseFilePath;
        private readonly ILogger _logger;

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="connectionString">数据库连接字符串</param>
        /// <param name="logger">日志记录器（可选）</param>
        /// <example>
        /// <code>
        /// string connStr = "Data Source=D:\\Data\\RunoutInspection.db;Version=3;";
        /// var initializer = new DatabaseInitializer(connStr, logger);
        /// initializer.Initialize();
        /// </code>
        /// </example>
        public DatabaseInitializer(string connectionString, ILogger logger = null)
        {
            if (string.IsNullOrWhiteSpace(connectionString))
                throw new ArgumentNullException(nameof(connectionString), "数据库连接字符串不能为空");

            _connectionString = connectionString;
            _logger = logger;

            // 从连接字符串中提取数据库文件路径
            _databaseFilePath = ExtractDatabasePath(connectionString);

            _logger?.DebugFormat("DatabaseInitializer 已创建，数据库路径：{0}", _databaseFilePath);
        }

        #region 公共方法

        /// <summary>
        /// 初始化数据库（如果不存在则创建，如果已存在则验证）
        /// </summary>
        /// <param name="insertDefaultConfig">是否插入默认配置，默认为 true</param>
        /// <param name="insertSampleSpecs">是否插入示例规格（测试用），默认为 false</param>
        /// <returns>初始化是否成功</returns>
        /// <example>
        /// <code>
        /// bool success = initializer.Initialize(
        ///     insertDefaultConfig: true,   // 插入默认配置
        ///     insertSampleSpecs: false      // 不插入测试数据
        /// );
        /// </code>
        /// </example>
        public bool Initialize(bool insertDefaultConfig = true, bool insertSampleSpecs = false)
        {
            try
            {
                _logger?.Begin("数据库初始化");

                // 1. 确保数据库目录存在
                EnsureDatabaseDirectoryExists();

                // 2. 检查数据库是否已存在
                bool isNewDatabase = !DatabaseExists();

                if (isNewDatabase)
                {
                    _logger?.Info("数据库文件不存在，准备创建新数据库...");
                    CreateDatabase();
                }
                else
                {
                    _logger?.Info("数据库文件已存在，验证表结构...");
                }

                // 3. 创建或验证表结构
                InitializeTables();

                // 4. 验证数据库连接
                if (!TestConnection())
                {
                    _logger?.Error("数据库连接测试失败");
                    return false;
                }

                // 5. 插入默认数据
                if (insertDefaultConfig)
                {
                    InsertDefaultConfig();
                }

                if (insertSampleSpecs)
                {
                    InsertSampleSpecs();
                }

                // 6. 执行数据库迁移（如果需要）
                ExecuteMigrations();

                // 7. 显示数据库信息
                int version = GetDatabaseVersion();
                _logger?.InfoFormat("数据库版本：{0}", version);

                _logger?.Success("数据库初始化", isNewDatabase ? "新数据库创建成功" : "数据库验证通过");
                _logger?.Complete("数据库初始化");

                return true;
            }
            catch (Exception ex)
            {
                _logger?.Exception(ex, "数据库初始化");
                throw new InvalidOperationException("数据库初始化失败", ex);
            }
        }

        /// <summary>
        /// 检查数据库文件是否存在
        /// </summary>
        /// <returns>存在返回 true，否则返回 false</returns>
        public bool DatabaseExists()
        {
            bool exists = File.Exists(_databaseFilePath);
            _logger?.DebugFormat("数据库文件存在性检查：{0} - {1}", _databaseFilePath, exists ? "存在" : "不存在");
            return exists;
        }

        /// <summary>
        /// 测试数据库连接
        /// </summary>
        /// <returns>连接成功返回 true，否则返回 false</returns>
        public bool TestConnection()
        {
            try
            {
                using (var connection = new SQLiteConnection(_connectionString))
                {
                    connection.Open();

                    // 执行简单查询测试
                    using (var command = new SQLiteCommand("SELECT 1", connection))
                    {
                        var result = command.ExecuteScalar();
                        
                        if (result != null && result.ToString() == "1")
                        {
                            _logger?.Debug("数据库连接测试成功");
                            return true;
                        }
                    }
                }

                _logger?.Warning("数据库连接测试失败：查询结果异常");
                return false;
            }
            catch (Exception ex)
            {
                _logger?.ErrorFormat(ex, "数据库连接测试失败：{0}", ex.Message);
                return false;
            }
        }

        /// <summary>
        /// 获取数据库版本号
        /// </summary>
        /// <returns>版本号，如果获取失败返回 0</returns>
        public int GetDatabaseVersion()
        {
            try
            {
                using (var connection = new SQLiteConnection(_connectionString))
                {
                    connection.Open();

                    string sql = "SELECT MAX(Version) FROM DatabaseVersion";
                    using (var command = new SQLiteCommand(sql, connection))
                    {
                        var result = command.ExecuteScalar();
                        
                        if (result != null && result != DBNull.Value)
                        {
                            return Convert.ToInt32(result);
                        }
                    }
                }

                return 0;
            }
            catch (Exception ex)
            {
                _logger?.WarningFormat("获取数据库版本失败：{0}", ex.Message);
                return 0;
            }
        }

        /// <summary>
        /// 获取数据库统计信息
        /// </summary>
        /// <returns>统计信息字符串</returns>
        public string GetDatabaseStatistics()
        {
            try
            {
                using (var connection = new SQLiteConnection(_connectionString))
                {
                    connection.Open();

                    int specCount = ExecuteCountQuery(connection, "SELECT COUNT(*) FROM ScrewBitSpecs WHERE IsActive = 1");
                    int measurementCount = ExecuteCountQuery(connection, "SELECT COUNT(*) FROM Measurements");
                    int configCount = ExecuteCountQuery(connection, "SELECT COUNT(*) FROM SystemConfig");
                    int version = GetDatabaseVersion();

                    long fileSize = new FileInfo(_databaseFilePath).Length;
                    string fileSizeStr = FormatFileSize(fileSize);

                    return $"数据库版本：{version}\n" +
                           $"批头规格：{specCount} 条\n" +
                           $"测量记录：{measurementCount} 条\n" +
                           $"系统配置：{configCount} 条\n" +
                           $"文件大小：{fileSizeStr}";
                }
            }
            catch (Exception ex)
            {
                _logger?.WarningFormat("获取数据库统计信息失败：{0}", ex.Message);
                return "统计信息获取失败";
            }
        }

        /// <summary>
        /// 备份数据库文件
        /// </summary>
        /// <param name="backupDirectory">备份目录路径，默认为数据库文件所在目录的 Backups 子目录</param>
        /// <returns>备份文件路径，失败返回 null</returns>
        public string BackupDatabase(string backupDirectory = null)
        {
            try
            {
                _logger?.Begin("数据库备份");

                if (!DatabaseExists())
                {
                    _logger?.Warning("数据库文件不存在，无法备份");
                    return null;
                }

                // 确定备份目录
                if (string.IsNullOrWhiteSpace(backupDirectory))
                {
                    string dbDirectory = Path.GetDirectoryName(_databaseFilePath);
                    backupDirectory = Path.Combine(dbDirectory, "Backups");
                }

                // 确保备份目录存在
                if (!Directory.Exists(backupDirectory))
                {
                    Directory.CreateDirectory(backupDirectory);
                    _logger?.InfoFormat("创建备份目录：{0}", backupDirectory);
                }

                // 生成备份文件名（带时间戳）
                string fileName = Path.GetFileNameWithoutExtension(_databaseFilePath);
                string timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
                string backupFileName = $"{fileName}_Backup_{timestamp}.db";
                string backupFilePath = Path.Combine(backupDirectory, backupFileName);

                // 复制数据库文件
                File.Copy(_databaseFilePath, backupFilePath, overwrite: false);

                long fileSize = new FileInfo(backupFilePath).Length;
                _logger?.Success("数据库备份", $"文件：{backupFileName}，大小：{FormatFileSize(fileSize)}");
                _logger?.Complete("数据库备份");

                return backupFilePath;
            }
            catch (Exception ex)
            {
                _logger?.Exception(ex, "数据库备份");
                return null;
            }
        }

        /// <summary>
        /// 清理旧备份文件
        /// </summary>
        /// <param name="backupDirectory">备份目录路径</param>
        /// <param name="retentionDays">保留天数，默认 30 天</param>
        /// <returns>删除的文件数量</returns>
        public int CleanupOldBackups(string backupDirectory, int retentionDays = 30)
        {
            try
            {
                if (!Directory.Exists(backupDirectory))
                    return 0;

                DateTime cutoffDate = DateTime.Now.AddDays(-retentionDays);
                string[] backupFiles = Directory.GetFiles(backupDirectory, "*_Backup_*.db");

                int deletedCount = 0;

                foreach (string filePath in backupFiles)
                {
                    FileInfo fileInfo = new FileInfo(filePath);
                    
                    if (fileInfo.CreationTime < cutoffDate)
                    {
                        File.Delete(filePath);
                        deletedCount++;
                        _logger?.DebugFormat("删除旧备份：{0}", fileInfo.Name);
                    }
                }

                if (deletedCount > 0)
                {
                    _logger?.InfoFormat("清理旧备份完成，删除 {0} 个文件（保留 {1} 天内的备份）", deletedCount, retentionDays);
                }

                return deletedCount;
            }
            catch (Exception ex)
            {
                _logger?.WarningFormat("清理旧备份失败：{0}", ex.Message);
                return 0;
            }
        }

        #endregion

        #region 私有方法

        /// <summary>
        /// 从连接字符串中提取数据库文件路径
        /// </summary>
        private string ExtractDatabasePath(string connectionString)
        {
            try
            {
                // 解析连接字符串，提取 Data Source
                var builder = new SQLiteConnectionStringBuilder(connectionString);
                return builder.DataSource;
            }
            catch
            {
                // 如果解析失败，尝试简单的字符串匹配
                string[] parts = connectionString.Split(';');
                foreach (string part in parts)
                {
                    string trimmed = part.Trim();
                    if (trimmed.StartsWith("Data Source=", StringComparison.OrdinalIgnoreCase))
                    {
                        return trimmed.Substring("Data Source=".Length).Trim();
                    }
                }

                throw new ArgumentException("无法从连接字符串中提取数据库文件路径");
            }
        }

        /// <summary>
        /// 确保数据库目录存在
        /// </summary>
        private void EnsureDatabaseDirectoryExists()
        {
            string directory = Path.GetDirectoryName(_databaseFilePath);

            if (string.IsNullOrWhiteSpace(directory))
            {
                directory = AppDomain.CurrentDomain.BaseDirectory;
            }

            if (!Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
                _logger?.InfoFormat("创建数据库目录：{0}", directory);
            }
        }

        /// <summary>
        /// 创建数据库文件
        /// </summary>
        private void CreateDatabase()
        {
            try
            {
                _logger?.Info("创建数据库文件...");

                // SQLiteConnection.CreateFile 方法创建空数据库文件
                SQLiteConnection.CreateFile(_databaseFilePath);

                _logger?.InfoFormat("数据库文件创建成功：{0}", _databaseFilePath);
            }
            catch (Exception ex)
            {
                _logger?.ErrorFormat(ex, "创建数据库文件失败：{0}", ex.Message);
                throw;
            }
        }

        /// <summary>
        /// 创建所有表结构
        /// </summary>
        private void InitializeTables()
        {
            try
            {
                using (var connection = new SQLiteConnection(_connectionString))
                {
                    connection.Open();

                    _logger?.Info("执行建表脚本...");

                    // 执行完整的建表脚本
                    using (var command = new SQLiteCommand(Sql.CreateTables.AllTables, connection))
                    {
                        command.CommandTimeout = 60; // 60秒超时
                        command.ExecuteNonQuery();
                    }

                    _logger?.Success("建表脚本执行", "所有表和索引创建成功");
                }
            }
            catch (SQLiteException ex)
            {
                _logger?.ErrorFormat(ex, "执行建表脚本失败：{0}", ex.Message);
                throw;
            }
        }

        /// <summary>
        /// 插入默认配置
        /// </summary>
        private void InsertDefaultConfig()
        {
            try
            {
                using (var connection = new SQLiteConnection(_connectionString))
                {
                    connection.Open();

                    _logger?.Info("插入默认配置...");

                    using (var command = new SQLiteCommand(Sql.CreateTables.InsertDefaultConfig, connection))
                    {
                        int affected = command.ExecuteNonQuery();
                        _logger?.InfoFormat("插入默认配置成功，影响 {0} 行", affected);
                    }
                }
            }
            catch (SQLiteException ex)
            {
                _logger?.WarningFormat("插入默认配置失败：{0}（可能已存在）", ex.Message);
            }
        }

        /// <summary>
        /// 插入示例规格（用于测试）
        /// </summary>
        private void InsertSampleSpecs()
        {
            try
            {
                using (var connection = new SQLiteConnection(_connectionString))
                {
                    connection.Open();

                    _logger?.Info("插入示例规格（测试数据）...");

                    using (var command = new SQLiteCommand(Sql.CreateTables.InsertSampleSpecs, connection))
                    {
                        int affected = command.ExecuteNonQuery();
                        _logger?.InfoFormat("插入示例规格成功，影响 {0} 行", affected);
                    }
                }
            }
            catch (SQLiteException ex)
            {
                _logger?.WarningFormat("插入示例规格失败：{0}（可能已存在）", ex.Message);
            }
        }

        /// <summary>
        /// 执行数据库迁移
        /// 检查当前版本并执行必要的迁移脚本
        /// </summary>
        private void ExecuteMigrations()
        {
            try
            {
                int currentVersion = GetDatabaseVersion();
                _logger?.InfoFormat("当前数据库版本：{0}，检查是否需要迁移...", currentVersion);

                // V1 -> V2 迁移
                if (currentVersion < Migration_V2.TargetVersion)
                {
                    ExecuteMigrationV2();
                }

                // 未来可以在这里添加更多迁移
                // if (currentVersion < Migration_V3.TargetVersion) { ExecuteMigrationV3(); }
            }
            catch (Exception ex)
            {
                _logger?.ErrorFormat(ex, "执行数据库迁移失败：{0}", ex.Message);
                throw new InvalidOperationException("数据库迁移失败", ex);
            }
        }

        /// <summary>
        /// 执行 V2 迁移：添加设备状态追溯字段
        /// </summary>
        private void ExecuteMigrationV2()
        {
            try
            {
                _logger?.Begin("数据库迁移 V2");
                _logger?.Info(Migration_V2.Description);

                // 先检查是否需要迁移（Mt1OutputState 列是否存在）
                if (IsMigrationV2Applied())
                {
                    _logger?.Info("V2 迁移已应用，跳过");
                    return;
                }

                // 备份数据库
                string backupPath = BackupDatabase();
                if (!string.IsNullOrEmpty(backupPath))
                {
                    _logger?.InfoFormat("迁移前已备份数据库：{0}", backupPath);
                }

                using (var connection = new SQLiteConnection(_connectionString))
                {
                    connection.Open();

                    // 使用事务执行迁移
                    using (var transaction = connection.BeginTransaction())
                    {
                        try
                        {
                            _logger?.Info("执行 V2 迁移脚本...");

                            // 执行迁移脚本
                            using (var command = new SQLiteCommand(Migration_V2.MigrationScript, connection, transaction))
                            {
                                command.CommandTimeout = 120; // 迁移可能需要较长时间
                                command.ExecuteNonQuery();
                            }

                            transaction.Commit();
                            _logger?.Success("数据库迁移 V2", "迁移成功完成");
                        }
                        catch (Exception ex)
                        {
                            transaction.Rollback();
                            _logger?.ErrorFormat(ex, "V2 迁移执行失败，已回滚：{0}", ex.Message);
                            throw;
                        }
                    }
                }

                _logger?.Complete("数据库迁移 V2");
            }
            catch (Exception ex)
            {
                _logger?.Exception(ex, "数据库迁移 V2");
                throw;
            }
        }

        /// <summary>
        /// 检查 V2 迁移是否已应用
        /// </summary>
        private bool IsMigrationV2Applied()
        {
            try
            {
                using (var connection = new SQLiteConnection(_connectionString))
                {
                    connection.Open();

                    // 检查 Mt1OutputState 列是否存在
                    using (var command = new SQLiteCommand(Migration_V2.CheckMigrationNeeded, connection))
                    {
                        var result = command.ExecuteScalar();
                        int count = Convert.ToInt32(result);
                        return count > 0; // 如果列存在，说明已迁移
                    }
                }
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// 执行统计查询（返回COUNT）
        /// </summary>
        private int ExecuteCountQuery(SQLiteConnection connection, string sql)
        {
            try
            {
                using (var command = new SQLiteCommand(sql, connection))
                {
                    var result = command.ExecuteScalar();
                    
                    if (result != null && result != DBNull.Value)
                    {
                        return Convert.ToInt32(result);
                    }
                }
            }
            catch
            {
                // 忽略错误，返回0
            }

            return 0;
        }

        /// <summary>
        /// 格式化文件大小
        /// </summary>
        private string FormatFileSize(long bytes)
        {
            string[] sizes = { "B", "KB", "MB", "GB" };
            double len = bytes;
            int order = 0;

            while (len >= 1024 && order < sizes.Length - 1)
            {
                order++;
                len = len / 1024;
            }

            return $"{len:F2} {sizes[order]}";
        }

        #endregion
    }
}
