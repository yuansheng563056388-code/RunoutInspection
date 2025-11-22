using System;

namespace RunoutInspection.Core.Interfaces
{
    /// <summary>
    /// 日志接口
    /// 用于记录系统运行日志
    /// </summary>
    /// <remarks>
    /// 日志级别（从低到高）：
    /// Debug → Info → Warning → Error
    /// 
    /// 实现要求：
    /// - 线程安全
    /// - 按日期分文件（如：Log_20250119.txt）
    /// - 自动清理旧日志
    /// - 格式：[时间] [级别] 消息 [异常堆栈]
    /// </remarks>
    public interface ILogger
    {
        /// <summary>
        /// 记录调试信息
        /// </summary>
        /// <param name="message">日志消息</param>
        /// <remarks>
        /// 用于开发调试，生产环境通常不记录
        /// 例如：参数值、中间结果、详细流程等
        /// </remarks>
        void Debug(string message);

        /// <summary>
        /// 记录一般信息
        /// </summary>
        /// <param name="message">日志消息</param>
        /// <remarks>
        /// 用于记录正常业务流程
        /// 例如：测量开始、连接成功、配置更新等
        /// </remarks>
        void Info(string message);

        /// <summary>
        /// 记录警告信息
        /// </summary>
        /// <param name="message">日志消息</param>
        /// <remarks>
        /// 用于记录可恢复的异常情况
        /// 例如：通信超时重试、设备临时错误等
        /// </remarks>
        void Warning(string message);

        /// <summary>
        /// 记录错误信息
        /// </summary>
        /// <param name="message">日志消息</param>
        /// <param name="exception">异常对象（可选）</param>
        /// <remarks>
        /// 用于记录严重错误
        /// 例如：通信失败、数据库错误、未处理异常等
        /// </remarks>
        void Error(string message, Exception exception = null);

        /// <summary>
        /// 获取或设置当前日志级别
        /// </summary>
        /// <remarks>
        /// 只记录大于等于此级别的日志
        /// 例如：MinLevel = Warning 时，只记录 Warning 和 Error
        /// </remarks>
        LogLevel MinLevel { get; set; }
    }

    /// <summary>
    /// 日志级别枚举
    /// </summary>
    public enum LogLevel
    {
        /// <summary>调试</summary>
        Debug = 0,

        /// <summary>信息</summary>
        Info = 1,

        /// <summary>警告</summary>
        Warning = 2,

        /// <summary>错误</summary>
        Error = 3
    }
}
