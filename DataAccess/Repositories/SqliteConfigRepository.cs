using System;
using System.Data.SQLite;
using System.Threading.Tasks;
using RunoutInspection.Core.Entities;
using RunoutInspection.Core.Interfaces;
using RunoutInspection.Utils.Extensions;

namespace RunoutInspection.DataAccess.Repositories
{
    /// <summary>
    /// 系统配置仓储实现类（SQLite）
    /// 实现对 SystemConfig 表的所有数据访问操作
    /// </summary>
    public class SqliteConfigRepository : IConfigRepository
    {
        private readonly string _connectionString;
        private readonly ILogger _logger;

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="connectionString">数据库连接字符串</param>
        /// <param name="logger">日志记录器（可选）</param>
        public SqliteConfigRepository(string connectionString, ILogger logger = null)
        {
            if (string.IsNullOrWhiteSpace(connectionString))
                throw new ArgumentNullException(nameof(connectionString), "数据库连接字符串不能为空");

            _connectionString = connectionString;
            _logger = logger;

            _logger?.DebugFormat("SqliteConfigRepository 已创建");
        }

        #region 设备配置（结构化）

        /// <summary>
        /// 获取设备配置
        /// </summary>
        public async Task<DeviceConfig> GetDeviceConfigAsync()
        {
            try
            {
                _logger?.Debug("读取设备配置...");

                var config = new DeviceConfig();

                // 从数据库读取各个配置项
                config.IP = await GetValueAsync("Device.IpAddress", config.IP);
                config.Port = await GetValueAsync("Device.Port", config.Port);
                config.UnitId = (byte)await GetValueAsync("Device.UnitId", (int)config.UnitId);
                config.MT1DeviceAddress = (byte)await GetValueAsync("Device.MT1DeviceAddress", (int)config.MT1DeviceAddress);

                config.ConnectionTimeout = await GetValueAsync("Device.ConnectionTimeout", config.ConnectionTimeout);
                config.ReadTimeout = await GetValueAsync("Device.ReadTimeout", config.ReadTimeout);
                config.RetryCount = await GetValueAsync("Device.RetryCount", config.RetryCount);
                config.RetryDelay = await GetValueAsync("Device.RetryDelay", config.RetryDelay);

                config.MeasurementWindow = await GetValueAsync("Measurement.MeasurementDuration", config.MeasurementWindow);
                config.SamplingInterval = await GetValueAsync("Measurement.SamplingInterval", config.SamplingInterval);

                _logger?.InfoFormat("设备配置读取成功：{0}", config.ToString());
                return config;
            }
            catch (Exception ex)
            {
                _logger?.ErrorFormat(ex, "读取设备配置失败：{0}", ex.Message);
                
                // 返回默认配置
                _logger?.Warning("返回默认设备配置");
                return new DeviceConfig();
            }
        }

        /// <summary>
        /// 保存设备配置
        /// </summary>
        public async Task SaveDeviceConfigAsync(DeviceConfig config)
        {
            if (config == null)
                throw new ArgumentNullException(nameof(config), "设备配置对象不能为空");

            // 验证配置
            if (!config.Validate(out string errorMessage))
            {
                _logger?.ErrorFormat("设备配置验证失败：{0}", errorMessage);
                throw new ArgumentException(errorMessage, nameof(config));
            }

            try
            {
                _logger?.DebugFormat("保存设备配置：{0}", config.ToString());

                // 保存各个配置项到数据库
                await SetValueAsync("Device.IpAddress", config.IP);
                await SetValueAsync("Device.Port", config.Port);
                await SetValueAsync("Device.UnitId", (int)config.UnitId);
                await SetValueAsync("Device.MT1DeviceAddress", (int)config.MT1DeviceAddress);

                await SetValueAsync("Device.ConnectionTimeout", config.ConnectionTimeout);
                await SetValueAsync("Device.ReadTimeout", config.ReadTimeout);
                await SetValueAsync("Device.RetryCount", config.RetryCount);
                await SetValueAsync("Device.RetryDelay", config.RetryDelay);

                await SetValueAsync("Measurement.MeasurementDuration", config.MeasurementWindow);
                await SetValueAsync("Measurement.SamplingInterval", config.SamplingInterval);

                _logger?.InfoFormat("设备配置保存成功");
            }
            catch (Exception ex)
            {
                _logger?.ErrorFormat(ex, "保存设备配置失败：{0}", ex.Message);
                throw new InvalidOperationException($"保存设备配置失败：{ex.Message}", ex);
            }
        }

        #endregion

        #region Key-Value配置（灵活）

        /// <summary>
        /// 获取配置值（字符串）
        /// </summary>
        public async Task<string> GetValueAsync(string key)
        {
            if (string.IsNullOrWhiteSpace(key))
                throw new ArgumentNullException(nameof(key), "配置键不能为空");

            try
            {
                _logger?.DebugFormat("读取配置：Key={0}", key);

                using (var connection = new SQLiteConnection(_connectionString))
                {
                    await connection.OpenAsync();

                    string sql = "SELECT Value FROM SystemConfig WHERE Key = @Key";

                    using (var command = new SQLiteCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@Key", key);

                        var result = await command.ExecuteScalarAsync();

                        if (result != null && result != DBNull.Value)
                        {
                            string value = result.ToString();
                            _logger?.DebugFormat("配置读取成功：{0}={1}", key, value);
                            return value;
                        }
                    }
                }

                _logger?.DebugFormat("配置键 '{0}' 不存在", key);
                return null;
            }
            catch (SQLiteException ex)
            {
                _logger?.ErrorFormat(ex, "读取配置失败：Key={0}，错误：{1}", key, ex.Message);
                throw new InvalidOperationException($"读取配置失败：{ex.Message}", ex);
            }
        }

        /// <summary>
        /// 设置配置值（字符串）
        /// </summary>
        public async Task SetValueAsync(string key, string value)
        {
            if (string.IsNullOrWhiteSpace(key))
                throw new ArgumentNullException(nameof(key), "配置键不能为空");

            if (value == null)
                value = string.Empty;

            try
            {
                _logger?.DebugFormat("保存配置：{0}={1}", key, value);

                using (var connection = new SQLiteConnection(_connectionString))
                {
                    await connection.OpenAsync();

                    // 使用 INSERT OR REPLACE 实现 UPSERT 语义
                    string sql = @"
                        INSERT OR REPLACE INTO SystemConfig (Key, Value, Type, Category, Description, UpdatedTime)
                        VALUES (
                            @Key, 
                            @Value, 
                            COALESCE((SELECT Type FROM SystemConfig WHERE Key = @Key), 'String'),
                            COALESCE((SELECT Category FROM SystemConfig WHERE Key = @Key), NULL),
                            COALESCE((SELECT Description FROM SystemConfig WHERE Key = @Key), NULL),
                            @UpdatedTime
                        )";

                    using (var command = new SQLiteCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@Key", key);
                        command.Parameters.AddWithValue("@Value", value);
                        command.Parameters.AddWithValue("@UpdatedTime", DateTime.Now.ToStandardString());

                        await command.ExecuteNonQueryAsync();
                        _logger?.DebugFormat("配置保存成功：{0}={1}", key, value);
                    }
                }
            }
            catch (SQLiteException ex)
            {
                _logger?.ErrorFormat(ex, "保存配置失败：Key={0}，错误：{1}", key, ex.Message);
                throw new InvalidOperationException($"保存配置失败：{ex.Message}", ex);
            }
        }

        /// <summary>
        /// 获取配置值（泛型）
        /// </summary>
        public async Task<T> GetValueAsync<T>(string key, T defaultValue = default)
        {
            try
            {
                string stringValue = await GetValueAsync(key);

                if (string.IsNullOrWhiteSpace(stringValue))
                {
                    _logger?.DebugFormat("配置 '{0}' 不存在，返回默认值：{1}", key, defaultValue);
                    return defaultValue;
                }

                // 类型转换
                return ConvertValue<T>(stringValue, defaultValue);
            }
            catch (Exception ex)
            {
                _logger?.WarningFormat("读取配置 '{0}' 失败：{1}，返回默认值", key, ex.Message);
                return defaultValue;
            }
        }

        /// <summary>
        /// 设置配置值（泛型）
        /// </summary>
        public async Task SetValueAsync<T>(string key, T value)
        {
            // 将值转换为字符串
            string stringValue = ConvertToString(value);
            await SetValueAsync(key, stringValue);
        }

        /// <summary>
        /// 删除配置项
        /// </summary>
        public async Task<bool> DeleteAsync(string key)
        {
            if (string.IsNullOrWhiteSpace(key))
                throw new ArgumentNullException(nameof(key), "配置键不能为空");

            try
            {
                _logger?.DebugFormat("删除配置：Key={0}", key);

                using (var connection = new SQLiteConnection(_connectionString))
                {
                    await connection.OpenAsync();

                    string sql = "DELETE FROM SystemConfig WHERE Key = @Key";

                    using (var command = new SQLiteCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@Key", key);

                        int affected = await command.ExecuteNonQueryAsync();

                        if (affected > 0)
                        {
                            _logger?.InfoFormat("配置删除成功：Key={0}", key);
                            return true;
                        }
                        else
                        {
                            _logger?.DebugFormat("配置键 '{0}' 不存在", key);
                            return false;
                        }
                    }
                }
            }
            catch (SQLiteException ex)
            {
                _logger?.ErrorFormat(ex, "删除配置失败：Key={0}，错误：{1}", key, ex.Message);
                throw new InvalidOperationException($"删除配置失败：{ex.Message}", ex);
            }
        }

        /// <summary>
        /// 检查配置键是否存在
        /// </summary>
        public async Task<bool> ExistsAsync(string key)
        {
            if (string.IsNullOrWhiteSpace(key))
                return false;

            try
            {
                using (var connection = new SQLiteConnection(_connectionString))
                {
                    await connection.OpenAsync();

                    string sql = "SELECT COUNT(*) FROM SystemConfig WHERE Key = @Key";

                    using (var command = new SQLiteCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@Key", key);

                        var result = await command.ExecuteScalarAsync();
                        int count = Convert.ToInt32(result);

                        bool exists = count > 0;
                        _logger?.DebugFormat("配置 '{0}' 存在性检查：{1}", key, exists ? "存在" : "不存在");
                        return exists;
                    }
                }
            }
            catch (SQLiteException ex)
            {
                _logger?.WarningFormat("检查配置存在性失败：Key={0}，错误：{1}", key, ex.Message);
                return false;
            }
        }

        #endregion

        #region 私有辅助方法

        /// <summary>
        /// 将字符串转换为指定类型
        /// </summary>
        private T ConvertValue<T>(string stringValue, T defaultValue)
        {
            Type targetType = typeof(T);

            try
            {
                // 处理空值
                if (string.IsNullOrWhiteSpace(stringValue))
                    return defaultValue;

                // 字符串类型直接返回
                if (targetType == typeof(string))
                    return (T)(object)stringValue;

                // int 类型
                if (targetType == typeof(int))
                {
                    if (int.TryParse(stringValue, out int intValue))
                        return (T)(object)intValue;
                    return defaultValue;
                }

                // double 类型
                if (targetType == typeof(double))
                {
                    if (double.TryParse(stringValue, out double doubleValue))
                        return (T)(object)doubleValue;
                    return defaultValue;
                }

                // bool 类型
                if (targetType == typeof(bool))
                {
                    // 支持多种布尔值表示
                    string lower = stringValue.ToLower().Trim();
                    if (lower == "true" || lower == "1" || lower == "yes" || lower == "on")
                        return (T)(object)true;
                    if (lower == "false" || lower == "0" || lower == "no" || lower == "off")
                        return (T)(object)false;
                    return defaultValue;
                }

                // DateTime 类型
                if (targetType == typeof(DateTime))
                {
                    if (DateTime.TryParse(stringValue, out DateTime dateValue))
                        return (T)(object)dateValue;
                    return defaultValue;
                }

                // 尝试使用 Convert.ChangeType
                return (T)Convert.ChangeType(stringValue, targetType);
            }
            catch (Exception ex)
            {
                _logger?.WarningFormat("类型转换失败：{0} → {1}，错误：{2}", stringValue, targetType.Name, ex.Message);
                return defaultValue;
            }
        }

        /// <summary>
        /// 将值转换为字符串
        /// </summary>
        private string ConvertToString<T>(T value)
        {
            if (value == null)
                return string.Empty;

            Type type = typeof(T);

            // bool 类型转换为小写字符串
            if (type == typeof(bool))
            {
                return value.ToString().ToLower();
            }

            // DateTime 类型转换为标准格式
            if (type == typeof(DateTime))
            {
                DateTime dateValue = (DateTime)(object)value;
                return dateValue.ToStandardString();
            }

            // 其他类型直接转换
            return value.ToString();
        }

        #endregion
    }
}
