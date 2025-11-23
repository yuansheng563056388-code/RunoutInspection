using System;
using System.IO;
using System.Text;
using RunoutInspection.Core.Interfaces;

namespace RunoutInspection.Utils.Logging
{
    /// <summary>
    /// 基于文件的日志记录器
    /// 实现ILogger接口，提供线程安全的文件日志功能
    /// </summary>
    public class FileLogger : ILogger
    {
        #region 字段与属性

        /// <summary>
        /// 线程锁对象，保证多线程写入安全
        /// </summary>
        private readonly object _lockObject = new object();

        /// <summary>
        /// 日志文件存放目录
        /// </summary>
        public string LogDirectory { get; set; }

        /// <summary>
        /// 最大日志保留天数（超过此天数的日志文件将被自动删除）
        /// </summary>
        public int MaxLogFileDays { get; set; }

        /// <summary>
        /// 最小日志级别（只记录大于等于此级别的日志）
        /// </summary>
        public LogLevel MinLevel { get; set; }

        #endregion

        #region 构造函数

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="logDirectory">日志目录，默认为程序目录下的Logs文件夹</param>
        /// <param name="minLevel">最小日志级别，默认为Debug</param>
        /// <param name="maxLogFileDays">最大日志保留天数，默认为30天</param>
        public FileLogger(string logDirectory = null, LogLevel minLevel = LogLevel.Debug, int maxLogFileDays = 30)
        {
            // 如果未指定日志目录，使用程序目录下的Logs文件夹
            LogDirectory = logDirectory ?? Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Logs");
            MinLevel = minLevel;
            MaxLogFileDays = maxLogFileDays;

            // 确保日志目录存在
            EnsureLogDirectoryExists();

            // 启动时清理旧日志
            CleanOldLogs();
        }

        #endregion

        #region ILogger接口实现

        /// <summary>
        /// 记录调试信息
        /// </summary>
        public void Debug(string message)
        {
            Log(LogLevel.Debug, message);
        }

        /// <summary>
        /// 记录一般信息
        /// </summary>
        public void Info(string message)
        {
            Log(LogLevel.Info, message);
        }

        /// <summary>
        /// 记录警告信息
        /// </summary>
        public void Warning(string message)
        {
            Log(LogLevel.Warning, message);
        }

        /// <summary>
        /// 记录错误信息
        /// </summary>
        public void Error(string message, Exception exception = null)
        {
            // 如果有异常对象，附加异常信息
            if (exception != null)
            {
                message = $"{message}{Environment.NewLine}异常类型: {exception.GetType().Name}{Environment.NewLine}异常消息: {exception.Message}{Environment.NewLine}堆栈跟踪: {exception.StackTrace}";
            }
            Log(LogLevel.Error, message);
        }

        #endregion

        #region 私有方法

        /// <summary>
        /// 通用日志记录方法
        /// </summary>
        /// <param name="level">日志级别</param>
        /// <param name="message">日志消息</param>
        private void Log(LogLevel level, string message)
        {
            // 日志级别过滤：只记录大于等于MinLevel的日志
            if (level < MinLevel)
            {
                return;
            }

            try
            {
                // 格式化日志条目
                string logEntry = FormatLogEntry(level, message);

                // 线程安全地写入文件
                WriteToFile(logEntry);
            }
            catch (Exception ex)
            {
                // 日志记录失败时，尝试写入Windows事件日志或输出到控制台
                // 这里简单地输出到控制台（避免无限递归）
                Console.WriteLine($"[FileLogger Error] 写入日志失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 格式化日志条目
        /// </summary>
        /// <param name="level">日志级别</param>
        /// <param name="message">日志消息</param>
        /// <returns>格式化后的日志字符串</returns>
        private string FormatLogEntry(LogLevel level, string message)
        {
            // 格式：[2025-01-19 14:23:45.123] [INFO] 消息内容
            string timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff");
            string levelText = level.ToString().ToUpper().PadRight(7); // 对齐显示
            return $"[{timestamp}] [{levelText}] {message}";
        }

        /// <summary>
        /// 写入日志到文件（线程安全）
        /// </summary>
        /// <param name="logEntry">日志条目</param>
        private void WriteToFile(string logEntry)
        {
            lock (_lockObject)
            {
                // 获取当前日志文件路径
                string logFilePath = GetLogFilePath();

                // 追加写入文件
                // 使用UTF-8编码，确保中文正常显示
                File.AppendAllText(logFilePath, logEntry + Environment.NewLine, Encoding.UTF8);
            }
        }

        /// <summary>
        /// 获取当前日志文件路径
        /// </summary>
        /// <returns>日志文件完整路径</returns>
        private string GetLogFilePath()
        {
            // 文件名格式：Log_20250119.txt
            string fileName = $"Log_{DateTime.Now:yyyyMMdd}.txt";
            return Path.Combine(LogDirectory, fileName);
        }

        /// <summary>
        /// 确保日志目录存在
        /// </summary>
        private void EnsureLogDirectoryExists()
        {
            try
            {
                if (!Directory.Exists(LogDirectory))
                {
                    Directory.CreateDirectory(LogDirectory);
                }
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"无法创建日志目录: {LogDirectory}", ex);
            }
        }

        /// <summary>
        /// 清理旧日志文件
        /// </summary>
        private void CleanOldLogs()
        {
            try
            {
                if (!Directory.Exists(LogDirectory))
                {
                    return;
                }

                // 获取所有日志文件
                string[] logFiles = Directory.GetFiles(LogDirectory, "Log_*.txt");

                // 计算过期时间
                DateTime expireDate = DateTime.Now.AddDays(-MaxLogFileDays);

                foreach (string logFile in logFiles)
                {
                    try
                    {
                        // 获取文件创建时间
                        DateTime fileCreateTime = File.GetCreationTime(logFile);

                        // 如果文件早于过期时间，删除
                        if (fileCreateTime < expireDate)
                        {
                            File.Delete(logFile);
                            Console.WriteLine($"[FileLogger] 已清理旧日志: {Path.GetFileName(logFile)}");
                        }
                    }
                    catch (Exception ex)
                    {
                        // 删除单个文件失败不影响其他文件
                        Console.WriteLine($"[FileLogger] 清理日志失败: {Path.GetFileName(logFile)}, 原因: {ex.Message}");
                    }
                }
            }
            catch (Exception ex)
            {
                // 清理失败不影响程序运行
                Console.WriteLine($"[FileLogger] 清理旧日志时发生错误: {ex.Message}");
            }
        }

        #endregion
    }
}
