using System;
using System.IO;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using RunoutInspection.Core.Entities;
using RunoutInspection.Core.Interfaces;

namespace RunoutInspection.Services.Configuration
{
    /// <summary>
    /// 系统配置服务
    /// 负责读写appsettings.json配置文件
    /// </summary>
    public class SystemConfigService
    {
        #region 字段与属性

        /// <summary>
        /// 配置文件路径
        /// </summary>
        private readonly string _configFilePath;

        /// <summary>
        /// 日志记录器（可选）
        /// </summary>
        private readonly ILogger _logger;

        /// <summary>
        /// 线程锁对象，保证配置文件读写安全
        /// </summary>
        private readonly object _lockObject = new object();

        /// <summary>
        /// 配置文件的JSON对象缓存
        /// </summary>
        private JObject _configCache;

        #endregion

        #region 构造函数

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="configFilePath">配置文件路径，默认为程序目录下的appsettings.json</param>
        /// <param name="logger">日志记录器（可选）</param>
        public SystemConfigService(string configFilePath = null, ILogger logger = null)
        {
            // 如果未指定配置文件路径，使用程序目录下的appsettings.json
            _configFilePath = configFilePath ?? Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "appsettings.json");
            _logger = logger;

            // 确保配置文件存在
            EnsureConfigFileExists();

            // 加载配置到缓存
            LoadConfigCache();
        }

        #endregion

        #region 设备配置管理

        /// <summary>
        /// 加载设备配置（异步）
        /// </summary>
        /// <returns>设备配置对象</returns>
        public async Task<DeviceConfig> LoadDeviceConfigAsync()
        {
            return await Task.Run(() =>
            {
                try
                {
                    lock (_lockObject)
                    {
                        // 从配置文件中获取Device和Measurement部分
                        var deviceSection = _configCache["Device"];
                        var measurementSection = _configCache["Measurement"];

                        if (deviceSection == null || measurementSection == null)
                        {
                            _logger?.Warning("配置文件中缺少Device或Measurement部分，使用默认配置");
                            return new DeviceConfig();
                        }

                        // 创建DeviceConfig对象并填充数据
                        var config = new DeviceConfig
                        {
                            // 网络配置
                            IP = deviceSection["IP"]?.ToString() ?? "192.168.2.99",
                            Port = deviceSection["Port"]?.ToObject<int>() ?? 64000,
                            UnitId = deviceSection["UnitId"]?.ToObject<byte>() ?? 1,
                            MT1DeviceAddress = deviceSection["MT1Address"]?.ToObject<byte>() ?? 1,

                            // 通信参数
                            ConnectionTimeout = deviceSection["ConnectionTimeout"]?.ToObject<int>() ?? 5000,
                            ReadTimeout = deviceSection["ReadTimeout"]?.ToObject<int>() ?? 5000,
                            RetryCount = deviceSection["RetryCount"]?.ToObject<int>() ?? 3,
                            RetryDelay = deviceSection["RetryDelay"]?.ToObject<int>() ?? 500,

                            // 测量参数
                            MeasurementWindow = measurementSection["Window"]?.ToObject<int>() ?? 3000,
                            SamplingInterval = measurementSection["SamplingInterval"]?.ToObject<int>() ?? 100,

                            // 自动重连参数
                            AutoReconnect = deviceSection["AutoReconnect"]?.ToObject<bool>() ?? true,
                            ReconnectInterval = deviceSection["ReconnectInterval"]?.ToObject<int>() ?? 5000,
                            MaxReconnectAttempts = deviceSection["MaxReconnectAttempts"]?.ToObject<int>() ?? 0
                        };

                        _logger?.Debug($"已加载设备配置: {config}");
                        return config;
                    }
                }
                catch (Exception ex)
                {
                    _logger?.Error("加载设备配置失败", ex);
                    return new DeviceConfig(); // 返回默认配置
                }
            });
        }

        /// <summary>
        /// 保存设备配置（异步）
        /// </summary>
        /// <param name="config">设备配置对象</param>
        public async Task SaveDeviceConfigAsync(DeviceConfig config)
        {
            await Task.Run(() =>
            {
                try
                {
                    lock (_lockObject)
                    {
                        // 验证配置
                        if (!config.Validate(out string errorMessage))
                        {
                            throw new ArgumentException($"配置验证失败: {errorMessage}");
                        }

                        // 更新Device部分
                        if (_configCache["Device"] == null)
                        {
                            _configCache["Device"] = new JObject();
                        }

                        _configCache["Device"]["IP"] = config.IP;
                        _configCache["Device"]["Port"] = config.Port;
                        _configCache["Device"]["UnitId"] = config.UnitId;
                        _configCache["Device"]["MT1Address"] = config.MT1DeviceAddress;
                        _configCache["Device"]["ConnectionTimeout"] = config.ConnectionTimeout;
                        _configCache["Device"]["ReadTimeout"] = config.ReadTimeout;
                        _configCache["Device"]["RetryCount"] = config.RetryCount;
                        _configCache["Device"]["RetryDelay"] = config.RetryDelay;
                        _configCache["Device"]["AutoReconnect"] = config.AutoReconnect;
                        _configCache["Device"]["ReconnectInterval"] = config.ReconnectInterval;
                        _configCache["Device"]["MaxReconnectAttempts"] = config.MaxReconnectAttempts;

                        // 更新Measurement部分
                        if (_configCache["Measurement"] == null)
                        {
                            _configCache["Measurement"] = new JObject();
                        }

                        _configCache["Measurement"]["Window"] = config.MeasurementWindow;
                        _configCache["Measurement"]["SamplingInterval"] = config.SamplingInterval;

                        // 保存到文件
                        SaveConfigCache();

                        _logger?.Info($"已保存设备配置: {config}");
                    }
                }
                catch (Exception ex)
                {
                    _logger?.Error("保存设备配置失败", ex);
                    throw;
                }
            });
        }

        #endregion

        #region Key-Value配置管理

        /// <summary>
        /// 获取字符串配置值（异步）
        /// </summary>
        /// <param name="key">配置键（支持点分隔符，如"Device.IP"）</param>
        /// <param name="defaultValue">默认值</param>
        /// <returns>配置值</returns>
        public async Task<string> GetValueAsync(string key, string defaultValue = "")
        {
            return await Task.Run(() =>
            {
                try
                {
                    lock (_lockObject)
                    {
                        JToken token = GetTokenByPath(key);
                        return token?.ToString() ?? defaultValue;
                    }
                }
                catch (Exception ex)
                {
                    _logger?.Warning($"获取配置失败: {key}, 原因: {ex.Message}");
                    return defaultValue;
                }
            });
        }

        /// <summary>
        /// 设置字符串配置值（异步）
        /// </summary>
        /// <param name="key">配置键（支持点分隔符，如"Device.IP"）</param>
        /// <param name="value">配置值</param>
        public async Task SetValueAsync(string key, string value)
        {
            await Task.Run(() =>
            {
                try
                {
                    lock (_lockObject)
                    {
                        SetTokenByPath(key, value);
                        SaveConfigCache();
                        _logger?.Debug($"已设置配置: {key} = {value}");
                    }
                }
                catch (Exception ex)
                {
                    _logger?.Error($"设置配置失败: {key}", ex);
                    throw;
                }
            });
        }

        /// <summary>
        /// 获取泛型配置值（异步）
        /// </summary>
        /// <typeparam name="T">配置值类型</typeparam>
        /// <param name="key">配置键</param>
        /// <param name="defaultValue">默认值</param>
        /// <returns>配置值</returns>
        public async Task<T> GetValueAsync<T>(string key, T defaultValue = default(T))
        {
            return await Task.Run(() =>
            {
                try
                {
                    lock (_lockObject)
                    {
                        JToken token = GetTokenByPath(key);
                        if (token == null)
                        {
                            return defaultValue;
                        }

                        // 类型转换
                        return token.ToObject<T>();
                    }
                }
                catch (Exception ex)
                {
                    _logger?.Warning($"获取配置失败: {key}, 原因: {ex.Message}");
                    return defaultValue;
                }
            });
        }

        /// <summary>
        /// 设置泛型配置值（异步）
        /// </summary>
        /// <typeparam name="T">配置值类型</typeparam>
        /// <param name="key">配置键</param>
        /// <param name="value">配置值</param>
        public async Task SetValueAsync<T>(string key, T value)
        {
            await Task.Run(() =>
            {
                try
                {
                    lock (_lockObject)
                    {
                        SetTokenByPath(key, JToken.FromObject(value));
                        SaveConfigCache();
                        _logger?.Debug($"已设置配置: {key} = {value}");
                    }
                }
                catch (Exception ex)
                {
                    _logger?.Error($"设置配置失败: {key}", ex);
                    throw;
                }
            });
        }

        #endregion

        #region 特定配置管理（数据库、日志）

        /// <summary>
        /// 获取数据库路径（异步）
        /// </summary>
        public async Task<string> GetDatabasePathAsync()
        {
            return await GetValueAsync("Database.Path", "runout.db");
        }

        /// <summary>
        /// 设置数据库路径（异步）
        /// </summary>
        public async Task SetDatabasePathAsync(string path)
        {
            await SetValueAsync("Database.Path", path);
        }

        /// <summary>
        /// 获取日志目录（异步）
        /// </summary>
        public async Task<string> GetLogDirectoryAsync()
        {
            return await GetValueAsync("RunoutLogging.Directory", "Logs");
        }

        /// <summary>
        /// 获取日志级别（异步）
        /// </summary>
        public async Task<LogLevel> GetLogLevelAsync()
        {
            string levelText = await GetValueAsync("RunoutLogging.Level", "Info");

            // 字符串转枚举
            if (Enum.TryParse<LogLevel>(levelText, true, out LogLevel level))
            {
                return level;
            }

            return LogLevel.Info; // 默认Info级别
        }

        /// <summary>
        /// 获取日志最大保留天数（异步）
        /// </summary>
        public async Task<int> GetMaxLogFileDaysAsync()
        {
            return await GetValueAsync<int>("RunoutLogging.MaxLogFileDays", 30);
        }

        /// <summary>
        /// 获取测量窗口时间（毫秒）（异步）
        /// </summary>
        public async Task<int> GetMeasurementWindowAsync()
        {
            return await GetValueAsync<int>("Measurement.Window", 3000);
        }

        /// <summary>
        /// 获取采样间隔（毫秒）（异步）
        /// </summary>
        public async Task<int> GetSamplingIntervalAsync()
        {
            return await GetValueAsync<int>("Measurement.SamplingInterval", 100);
        }

        #endregion

        #region 私有方法

        /// <summary>
        /// 确保配置文件存在
        /// </summary>
        private void EnsureConfigFileExists()
        {
            if (!File.Exists(_configFilePath))
            {
                // 创建默认配置文件
                CreateDefaultConfigFile();
            }
        }

        /// <summary>
        /// 创建默认配置文件
        /// </summary>
        private void CreateDefaultConfigFile()
        {
            try
            {
                var defaultConfig = new JObject
                {
                    ["Device"] = new JObject
                    {
                        ["IP"] = "192.168.1.100",
                        ["Port"] = 64000,
                        ["UnitId"] = 1,
                        ["MT1Address"] = 1,
                        ["ConnectionTimeout"] = 5000,
                        ["ReadTimeout"] = 3000,
                        ["RetryCount"] = 3,
                        ["RetryDelay"] = 500,
                        ["AutoReconnect"] = true,
                        ["ReconnectInterval"] = 5000,
                        ["MaxReconnectAttempts"] = 0
                    },
                    ["Measurement"] = new JObject
                    {
                        ["Window"] = 3000,
                        ["SamplingInterval"] = 100
                    },
                    ["Database"] = new JObject
                    {
                        ["Path"] = "D:\\ScrewRunoutData\\runout.db"
                    },
                    ["RunoutLogging"] = new JObject
                    {
                        ["Level"] = "Info",
                        ["Directory"] = "D:\\ScrewRunoutData\\Logs",
                        ["MaxLogFileDays"] = 30
                    }
                };

                // 写入文件
                File.WriteAllText(_configFilePath, defaultConfig.ToString(Formatting.Indented));
                _logger?.Info($"已创建默认配置文件: {_configFilePath}");
            }
            catch (Exception ex)
            {
                _logger?.Error("创建默认配置文件失败", ex);
                throw;
            }
        }

        /// <summary>
        /// 加载配置文件到缓存
        /// </summary>
        private void LoadConfigCache()
        {
            try
            {
                lock (_lockObject)
                {
                    string json = File.ReadAllText(_configFilePath);
                    _configCache = JObject.Parse(json);
                }
            }
            catch (Exception ex)
            {
                _logger?.Error("加载配置文件失败", ex);
                _configCache = new JObject();
            }
        }

        /// <summary>
        /// 保存缓存到配置文件
        /// </summary>
        private void SaveConfigCache()
        {
            try
            {
                string json = _configCache.ToString(Formatting.Indented);
                File.WriteAllText(_configFilePath, json);
            }
            catch (Exception ex)
            {
                _logger?.Error("保存配置文件失败", ex);
                throw;
            }
        }

        /// <summary>
        /// 根据路径获取JToken（支持点分隔符）
        /// </summary>
        /// <param name="path">配置路径，如"Device.IP"</param>
        /// <returns>JToken对象</returns>
        private JToken GetTokenByPath(string path)
        {
            string[] parts = path.Split('.');
            JToken current = _configCache;

            foreach (string part in parts)
            {
                if (current == null)
                {
                    return null;
                }

                current = current[part];
            }

            return current;
        }

        /// <summary>
        /// 根据路径设置JToken（支持点分隔符）
        /// </summary>
        /// <param name="path">配置路径，如"Device.IP"</param>
        /// <param name="value">值</param>
        private void SetTokenByPath(string path, object value)
        {
            string[] parts = path.Split('.');
            JToken current = _configCache;

            // 导航到最后一级的父对象
            for (int i = 0; i < parts.Length - 1; i++)
            {
                if (current[parts[i]] == null)
                {
                    current[parts[i]] = new JObject();
                }
                current = current[parts[i]];
            }

            // 设置最后一级的值
            if (current is JObject obj)
            {
                obj[parts[parts.Length - 1]] = JToken.FromObject(value);
            }
        }

        #endregion
    }
}
