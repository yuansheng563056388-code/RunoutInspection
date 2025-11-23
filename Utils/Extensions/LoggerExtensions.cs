using System;
using System.Diagnostics;
using RunoutInspection.Core.Interfaces;

namespace RunoutInspection.Utils.Extensions
{
    /// <summary>
    /// ILogger 扩展方法集合
    /// 提供日志记录的便捷功能和增强方法
    /// </summary>
    public static class LoggerExtensions
    {
        #region 格式化日志扩展

        /// <summary>
        /// 记录格式化调试信息
        /// </summary>
        /// <param name="logger">日志记录器</param>
        /// <param name="format">格式化字符串</param>
        /// <param name="args">格式化参数</param>
        /// <example>
        /// <code>
        /// logger.DebugFormat("读取寄存器 0x{0:X4}，值：{1}", address, value);
        /// // 输出: "读取寄存器 0x0007，值：123.45"
        /// </code>
        /// </example>
        public static void DebugFormat(this ILogger logger, string format, params object[] args)
        {
            if (logger == null) return;
            try
            {
                logger.Debug(string.Format(format, args));
            }
            catch (FormatException)
            {
                logger.Debug($"[格式化失败] {format}");
            }
        }

        /// <summary>
        /// 记录格式化一般信息
        /// </summary>
        /// <param name="logger">日志记录器</param>
        /// <param name="format">格式化字符串</param>
        /// <param name="args">格式化参数</param>
        /// <example>
        /// <code>
        /// logger.InfoFormat("连接到设备 {0}:{1} 成功", ipAddress, port);
        /// // 输出: "连接到设备 192.168.1.100:502 成功"
        /// </code>
        /// </example>
        public static void InfoFormat(this ILogger logger, string format, params object[] args)
        {
            if (logger == null) return;
            try
            {
                logger.Info(string.Format(format, args));
            }
            catch (FormatException)
            {
                logger.Info($"[格式化失败] {format}");
            }
        }

        /// <summary>
        /// 记录格式化警告信息
        /// </summary>
        /// <param name="logger">日志记录器</param>
        /// <param name="format">格式化字符串</param>
        /// <param name="args">格式化参数</param>
        /// <example>
        /// <code>
        /// logger.WarningFormat("连接超时（第 {0} 次重试），延迟 {1}ms", retryCount, delayMs);
        /// // 输出: "连接超时（第 2 次重试），延迟 500ms"
        /// </code>
        /// </example>
        public static void WarningFormat(this ILogger logger, string format, params object[] args)
        {
            if (logger == null) return;
            try
            {
                logger.Warning(string.Format(format, args));
            }
            catch (FormatException)
            {
                logger.Warning($"[格式化失败] {format}");
            }
        }

        /// <summary>
        /// 记录格式化错误信息
        /// </summary>
        /// <param name="logger">日志记录器</param>
        /// <param name="format">格式化字符串</param>
        /// <param name="args">格式化参数</param>
        /// <example>
        /// <code>
        /// logger.ErrorFormat("设备 {0} 连接失败，错误码：{1}", deviceId, errorCode);
        /// // 输出: "设备 MT1-001 连接失败，错误码：1001"
        /// </code>
        /// </example>
        public static void ErrorFormat(this ILogger logger, string format, params object[] args)
        {
            if (logger == null) return;
            try
            {
                logger.Error(string.Format(format, args));
            }
            catch (FormatException)
            {
                logger.Error($"[格式化失败] {format}");
            }
        }

        /// <summary>
        /// 记录格式化错误信息（带异常）
        /// </summary>
        /// <param name="logger">日志记录器</param>
        /// <param name="exception">异常对象</param>
        /// <param name="format">格式化字符串</param>
        /// <param name="args">格式化参数</param>
        /// <example>
        /// <code>
        /// logger.ErrorFormat(ex, "处理测量数据失败，ID：{0}", measurementId);
        /// // 输出: "处理测量数据失败，ID：12345" + 异常堆栈
        /// </code>
        /// </example>
        public static void ErrorFormat(this ILogger logger, Exception exception, string format, params object[] args)
        {
            if (logger == null) return;
            try
            {
                logger.Error(string.Format(format, args), exception);
            }
            catch (FormatException)
            {
                logger.Error($"[格式化失败] {format}", exception);
            }
        }

        #endregion

        #region 条件日志扩展

        /// <summary>
        /// 条件调试日志：只在条件为 true 时记录
        /// </summary>
        /// <param name="logger">日志记录器</param>
        /// <param name="condition">条件</param>
        /// <param name="message">日志消息</param>
        /// <example>
        /// <code>
        /// logger.DebugIf(isVerboseMode, "详细调试信息...");
        /// // 只有 isVerboseMode 为 true 时才记录
        /// </code>
        /// </example>
        public static void DebugIf(this ILogger logger, bool condition, string message)
        {
            if (logger == null || !condition) return;
            logger.Debug(message);
        }

        /// <summary>
        /// 条件信息日志：只在条件为 true 时记录
        /// </summary>
        /// <param name="logger">日志记录器</param>
        /// <param name="condition">条件</param>
        /// <param name="message">日志消息</param>
        /// <example>
        /// <code>
        /// logger.InfoIf(measurement.Result == MeasurementResult.OK, "测量通过");
        /// </code>
        /// </example>
        public static void InfoIf(this ILogger logger, bool condition, string message)
        {
            if (logger == null || !condition) return;
            logger.Info(message);
        }

        /// <summary>
        /// 条件警告日志：只在条件为 true 时记录
        /// </summary>
        /// <param name="logger">日志记录器</param>
        /// <param name="condition">条件</param>
        /// <param name="message">日志消息</param>
        /// <example>
        /// <code>
        /// logger.WarningIf(retryCount > 3, "重试次数过多");
        /// </code>
        /// </example>
        public static void WarningIf(this ILogger logger, bool condition, string message)
        {
            if (logger == null || !condition) return;
            logger.Warning(message);
        }

        /// <summary>
        /// 条件错误日志：只在条件为 true 时记录
        /// </summary>
        /// <param name="logger">日志记录器</param>
        /// <param name="condition">条件</param>
        /// <param name="message">日志消息</param>
        /// <param name="exception">异常对象（可选）</param>
        /// <example>
        /// <code>
        /// logger.ErrorIf(connection == null, "连接对象为空");
        /// </code>
        /// </example>
        public static void ErrorIf(this ILogger logger, bool condition, string message, Exception exception = null)
        {
            if (logger == null || !condition) return;
            logger.Error(message, exception);
        }

        #endregion

        #region 异常日志增强扩展

        /// <summary>
        /// 记录异常详细信息（包含内部异常）
        /// </summary>
        /// <param name="logger">日志记录器</param>
        /// <param name="exception">异常对象</param>
        /// <param name="context">上下文描述</param>
        /// <example>
        /// <code>
        /// try
        /// {
        ///     await sensorClient.ConnectAsync();
        /// }
        /// catch (Exception ex)
        /// {
        ///     logger.Exception(ex, "传感器连接");
        ///     // 输出: "[传感器连接] SocketException: 连接超时 → InnerException: ..."
        /// }
        /// </code>
        /// </example>
        public static void Exception(this ILogger logger, Exception exception, string context = null)
        {
            if (logger == null || exception == null) return;

            string message = string.IsNullOrWhiteSpace(context) 
                ? $"发生异常：{exception.GetType().Name}" 
                : $"[{context}] {exception.GetType().Name}";

            // 构建完整异常信息（包含内部异常）
            var ex = exception;
            int depth = 0;
            while (ex != null && depth < 5)  // 最多5层内部异常
            {
                string indent = new string(' ', depth * 2);
                message += $"\n{indent}→ {ex.GetType().Name}: {ex.Message}";
                ex = ex.InnerException;
                depth++;
            }

            logger.Error(message, exception);
        }

        /// <summary>
        /// 记录聚合异常（AggregateException）的所有内部异常
        /// </summary>
        /// <param name="logger">日志记录器</param>
        /// <param name="aggregateException">聚合异常</param>
        /// <param name="context">上下文描述</param>
        /// <example>
        /// <code>
        /// try
        /// {
        ///     await Task.WhenAll(task1, task2, task3);
        /// }
        /// catch (AggregateException aggEx)
        /// {
        ///     logger.AggregateException(aggEx, "并行测量");
        ///     // 输出所有内部异常
        /// }
        /// </code>
        /// </example>
        public static void AggregateException(this ILogger logger, AggregateException aggregateException, string context = null)
        {
            if (logger == null || aggregateException == null) return;

            string header = string.IsNullOrWhiteSpace(context)
                ? "发生多个异常"
                : $"[{context}] 发生多个异常";

            logger.Error($"{header}（共 {aggregateException.InnerExceptions.Count} 个）：");

            int index = 1;
            foreach (var innerEx in aggregateException.InnerExceptions)
            {
                logger.Error($"  异常 {index}: {innerEx.GetType().Name} - {innerEx.Message}", innerEx);
                index++;
            }
        }

        #endregion

        #region 性能监控扩展

        /// <summary>
        /// 测量操作执行时间并记录（同步版本）
        /// </summary>
        /// <param name="logger">日志记录器</param>
        /// <param name="operationName">操作名称</param>
        /// <param name="action">要执行的操作</param>
        /// <param name="warnThresholdMs">警告阈值（毫秒），超过此时间记录警告，默认 1000ms</param>
        /// <example>
        /// <code>
        /// logger.MeasureTime("数据库查询", () =>
        /// {
        ///     var data = repository.GetAll();
        /// }, warnThresholdMs: 500);
        /// // 输出: "[数据库查询] 执行耗时：345ms"
        /// // 如果超过500ms: "[数据库查询] ⚠️ 执行耗时：678ms（超出阈值 500ms）"
        /// </code>
        /// </example>
        public static void MeasureTime(this ILogger logger, string operationName, Action action, int warnThresholdMs = 1000)
        {
            if (logger == null || action == null) return;

            var sw = Stopwatch.StartNew();
            try
            {
                action();
            }
            finally
            {
                sw.Stop();
                LogExecutionTime(logger, operationName, sw.ElapsedMilliseconds, warnThresholdMs);
            }
        }

        /// <summary>
        /// 测量操作执行时间并记录（同步版本，带返回值）
        /// </summary>
        /// <typeparam name="T">返回值类型</typeparam>
        /// <param name="logger">日志记录器</param>
        /// <param name="operationName">操作名称</param>
        /// <param name="func">要执行的操作</param>
        /// <param name="warnThresholdMs">警告阈值（毫秒）</param>
        /// <returns>操作的返回值</returns>
        /// <example>
        /// <code>
        /// var data = logger.MeasureTime("数据库查询", () =>
        /// {
        ///     return repository.GetAll();
        /// });
        /// </code>
        /// </example>
        public static T MeasureTime<T>(this ILogger logger, string operationName, Func<T> func, int warnThresholdMs = 1000)
        {
            if (logger == null || func == null) return default(T);

            var sw = Stopwatch.StartNew();
            try
            {
                return func();
            }
            finally
            {
                sw.Stop();
                LogExecutionTime(logger, operationName, sw.ElapsedMilliseconds, warnThresholdMs);
            }
        }

        /// <summary>
        /// 创建性能监控作用域（用于 using 语句）
        /// </summary>
        /// <param name="logger">日志记录器</param>
        /// <param name="operationName">操作名称</param>
        /// <param name="warnThresholdMs">警告阈值（毫秒）</param>
        /// <returns>性能监控作用域</returns>
        /// <example>
        /// <code>
        /// using (logger.PerformanceScope("偏摆度测量", warnThresholdMs: 2000))
        /// {
        ///     // 执行测量操作
        ///     var result = await RunMeasurementAsync();
        /// }
        /// // 自动记录: "[偏摆度测量] 执行耗时：1456ms"
        /// </code>
        /// </example>
        public static PerformanceScope PerformanceScope(this ILogger logger, string operationName, int warnThresholdMs = 1000)
        {
            return new PerformanceScope(logger, operationName, warnThresholdMs);
        }

        /// <summary>
        /// 记录执行时间的内部方法
        /// </summary>
        private static void LogExecutionTime(ILogger logger, string operationName, long elapsedMs, int warnThresholdMs)
        {
            if (elapsedMs > warnThresholdMs)
            {
                logger.Warning($"[{operationName}] ⚠️ 执行耗时：{elapsedMs}ms（超出阈值 {warnThresholdMs}ms）");
            }
            else
            {
                logger.Debug($"[{operationName}] 执行耗时：{elapsedMs}ms");
            }
        }

        #endregion

        #region 结构化日志扩展

        /// <summary>
        /// 记录带标签的结构化信息
        /// </summary>
        /// <param name="logger">日志记录器</param>
        /// <param name="tag">标签（如模块名）</param>
        /// <param name="message">日志消息</param>
        /// <example>
        /// <code>
        /// logger.Tagged("ModbusTCP", "连接成功");
        /// // 输出: "[ModbusTCP] 连接成功"
        /// 
        /// logger.Tagged("Measurement", "测量开始");
        /// // 输出: "[Measurement] 测量开始"
        /// </code>
        /// </example>
        public static void Tagged(this ILogger logger, string tag, string message)
        {
            if (logger == null) return;
            logger.Info($"[{tag}] {message}");
        }

        /// <summary>
        /// 记录键值对信息（便于日志解析）
        /// </summary>
        /// <param name="logger">日志记录器</param>
        /// <param name="key">键</param>
        /// <param name="value">值</param>
        /// <example>
        /// <code>
        /// logger.KeyValue("DeviceIP", "192.168.1.100");
        /// logger.KeyValue("Runout", 0.0234);
        /// logger.KeyValue("Result", "OK");
        /// // 输出: "DeviceIP=192.168.1.100"
        /// // 输出: "Runout=0.0234"
        /// // 输出: "Result=OK"
        /// </code>
        /// </example>
        public static void KeyValue(this ILogger logger, string key, object value)
        {
            if (logger == null) return;
            logger.Info($"{key}={value}");
        }

        /// <summary>
        /// 记录分隔线（用于日志分段）
        /// </summary>
        /// <param name="logger">日志记录器</param>
        /// <param name="title">标题（可选）</param>
        /// <param name="length">分隔线长度，默认 50</param>
        /// <example>
        /// <code>
        /// logger.Separator("开始测量");
        /// // 输出: "==================== 开始测量 ===================="
        /// 
        /// logger.Separator();
        /// // 输出: "=================================================="
        /// </code>
        /// </example>
        public static void Separator(this ILogger logger, string title = null, int length = 50)
        {
            if (logger == null) return;

            if (string.IsNullOrWhiteSpace(title))
            {
                logger.Info(new string('=', length));
            }
            else
            {
                int sideLength = (length - title.Length - 2) / 2;
                string leftSide = new string('=', Math.Max(0, sideLength));
                string rightSide = new string('=', Math.Max(0, length - title.Length - 2 - sideLength));
                logger.Info($"{leftSide} {title} {rightSide}");
            }
        }

        #endregion

        #region 批量日志扩展

        /// <summary>
        /// 批量记录信息（用于记录集合）
        /// </summary>
        /// <param name="logger">日志记录器</param>
        /// <param name="title">标题</param>
        /// <param name="items">要记录的项</param>
        /// <example>
        /// <code>
        /// var errors = new[] { "错误1", "错误2", "错误3" };
        /// logger.Batch("发现以下错误", errors);
        /// // 输出:
        /// // "发现以下错误（共 3 项）："
        /// // "  - 错误1"
        /// // "  - 错误2"
        /// // "  - 错误3"
        /// </code>
        /// </example>
        public static void Batch(this ILogger logger, string title, System.Collections.IEnumerable items)
        {
            if (logger == null || items == null) return;

            var list = new System.Collections.Generic.List<object>();
            foreach (var item in items)
            {
                list.Add(item);
            }

            logger.Info($"{title}（共 {list.Count} 项）：");
            foreach (var item in list)
            {
                logger.Info($"  - {item}");
            }
        }

        #endregion

        #region 便捷日志扩展

        /// <summary>
        /// 记录操作开始
        /// </summary>
        /// <param name="logger">日志记录器</param>
        /// <param name="operationName">操作名称</param>
        /// <example>
        /// <code>
        /// logger.Begin("偏摆度测量");
        /// // 输出: ">>> 开始：偏摆度测量"
        /// </code>
        /// </example>
        public static void Begin(this ILogger logger, string operationName)
        {
            if (logger == null) return;
            logger.Info($">>> 开始：{operationName}");
        }

        /// <summary>
        /// 记录操作完成
        /// </summary>
        /// <param name="logger">日志记录器</param>
        /// <param name="operationName">操作名称</param>
        /// <example>
        /// <code>
        /// logger.Complete("偏摆度测量");
        /// // 输出: "<<< 完成：偏摆度测量"
        /// </code>
        /// </example>
        public static void Complete(this ILogger logger, string operationName)
        {
            if (logger == null) return;
            logger.Info($"<<< 完成：{operationName}");
        }

        /// <summary>
        /// 记录操作失败
        /// </summary>
        /// <param name="logger">日志记录器</param>
        /// <param name="operationName">操作名称</param>
        /// <param name="reason">失败原因</param>
        /// <param name="exception">异常对象（可选）</param>
        /// <example>
        /// <code>
        /// logger.Failed("偏摆度测量", "传感器连接超时");
        /// // 输出: "✗ 失败：偏摆度测量 - 传感器连接超时"
        /// </code>
        /// </example>
        public static void Failed(this ILogger logger, string operationName, string reason, Exception exception = null)
        {
            if (logger == null) return;
            logger.Error($"✗ 失败：{operationName} - {reason}", exception);
        }

        /// <summary>
        /// 记录操作成功
        /// </summary>
        /// <param name="logger">日志记录器</param>
        /// <param name="operationName">操作名称</param>
        /// <param name="details">详细信息（可选）</param>
        /// <example>
        /// <code>
        /// logger.Success("偏摆度测量", "Runout=0.0234mm");
        /// // 输出: "✓ 成功：偏摆度测量 - Runout=0.0234mm"
        /// </code>
        /// </example>
        public static void Success(this ILogger logger, string operationName, string details = null)
        {
            if (logger == null) return;

            string message = string.IsNullOrWhiteSpace(details)
                ? $"✓ 成功：{operationName}"
                : $"✓ 成功：{operationName} - {details}";

            logger.Info(message);
        }

        #endregion
    }

    /// <summary>
    /// 性能监控作用域（用于 using 语句）
    /// </summary>
    public class PerformanceScope : IDisposable
    {
        private readonly ILogger _logger;
        private readonly string _operationName;
        private readonly int _warnThresholdMs;
        private readonly Stopwatch _stopwatch;

        /// <summary>
        /// 构造函数
        /// </summary>
        public PerformanceScope(ILogger logger, string operationName, int warnThresholdMs)
        {
            _logger = logger;
            _operationName = operationName;
            _warnThresholdMs = warnThresholdMs;
            _stopwatch = Stopwatch.StartNew();

            _logger?.Debug($"[{_operationName}] 开始执行...");
        }

        /// <summary>
        /// 释放资源并记录执行时间
        /// </summary>
        public void Dispose()
        {
            _stopwatch.Stop();

            if (_logger == null) return;

            long elapsedMs = _stopwatch.ElapsedMilliseconds;

            if (elapsedMs > _warnThresholdMs)
            {
                _logger.Warning($"[{_operationName}] ⚠️ 执行完成，耗时：{elapsedMs}ms（超出阈值 {_warnThresholdMs}ms）");
            }
            else
            {
                _logger.Debug($"[{_operationName}] 执行完成，耗时：{elapsedMs}ms");
            }
        }
    }
}
