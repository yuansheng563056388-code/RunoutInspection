using System;

namespace RunoutInspection.Utils.Extensions
{
    /// <summary>
    /// DateTime 扩展方法集合
    /// 提供常用的时间格式化、计算和判断功能
    /// </summary>
    public static class DateTimeExtensions
    {
        #region 格式化扩展

        /// <summary>
        /// 转换为标准日期时间字符串（yyyy-MM-dd HH:mm:ss）
        /// </summary>
        /// <param name="dateTime">时间对象</param>
        /// <returns>格式化后的字符串，如 "2025-11-23 14:30:45"</returns>
        /// <example>
        /// <code>
        /// DateTime now = DateTime.Now;
        /// string formatted = now.ToStandardString();  // "2025-11-23 14:30:45"
        /// </code>
        /// </example>
        public static string ToStandardString(this DateTime dateTime)
        {
            return dateTime.ToString("yyyy-MM-dd HH:mm:ss");
        }

        /// <summary>
        /// 转换为标准日期字符串（yyyy-MM-dd）
        /// </summary>
        /// <param name="dateTime">时间对象</param>
        /// <returns>格式化后的字符串，如 "2025-11-23"</returns>
        /// <example>
        /// <code>
        /// DateTime now = DateTime.Now;
        /// string formatted = now.ToDateString();  // "2025-11-23"
        /// </code>
        /// </example>
        public static string ToDateString(this DateTime dateTime)
        {
            return dateTime.ToString("yyyy-MM-dd");
        }

        /// <summary>
        /// 转换为标准时间字符串（HH:mm:ss）
        /// </summary>
        /// <param name="dateTime">时间对象</param>
        /// <returns>格式化后的字符串，如 "14:30:45"</returns>
        /// <example>
        /// <code>
        /// DateTime now = DateTime.Now;
        /// string formatted = now.ToTimeString();  // "14:30:45"
        /// </code>
        /// </example>
        public static string ToTimeString(this DateTime dateTime)
        {
            return dateTime.ToString("HH:mm:ss");
        }

        /// <summary>
        /// 转换为带毫秒的日期时间字符串（yyyy-MM-dd HH:mm:ss.fff）
        /// </summary>
        /// <param name="dateTime">时间对象</param>
        /// <returns>格式化后的字符串，如 "2025-11-23 14:30:45.123"</returns>
        /// <example>
        /// <code>
        /// DateTime now = DateTime.Now;
        /// string formatted = now.ToFullString();  // "2025-11-23 14:30:45.123"
        /// </code>
        /// </example>
        public static string ToFullString(this DateTime dateTime)
        {
            return dateTime.ToString("yyyy-MM-dd HH:mm:ss.fff");
        }

        /// <summary>
        /// 转换为文件名安全的时间戳字符串（yyyyMMdd_HHmmss）
        /// </summary>
        /// <param name="dateTime">时间对象</param>
        /// <returns>格式化后的字符串，如 "20251123_143045"</returns>
        /// <example>
        /// <code>
        /// DateTime now = DateTime.Now;
        /// string filename = $"Measurement_{now.ToFileNameString()}.csv";
        /// // "Measurement_20251123_143045.csv"
        /// </code>
        /// </example>
        public static string ToFileNameString(this DateTime dateTime)
        {
            return dateTime.ToString("yyyyMMdd_HHmmss");
        }

        /// <summary>
        /// 转换为紧凑的时间戳字符串（yyyyMMddHHmmss）
        /// </summary>
        /// <param name="dateTime">时间对象</param>
        /// <returns>格式化后的字符串，如 "20251123143045"</returns>
        /// <example>
        /// <code>
        /// DateTime now = DateTime.Now;
        /// string compact = now.ToCompactString();  // "20251123143045"
        /// </code>
        /// </example>
        public static string ToCompactString(this DateTime dateTime)
        {
            return dateTime.ToString("yyyyMMddHHmmss");
        }

        #endregion

        #region 时间判断扩展

        /// <summary>
        /// 判断是否是今天
        /// </summary>
        /// <param name="dateTime">时间对象</param>
        /// <returns>是今天返回 true，否则返回 false</returns>
        /// <example>
        /// <code>
        /// DateTime time = DateTime.Now;
        /// bool isToday = time.IsToday();  // true
        /// </code>
        /// </example>
        public static bool IsToday(this DateTime dateTime)
        {
            return dateTime.Date == DateTime.Today;
        }

        /// <summary>
        /// 判断是否在指定日期范围内（包含边界）
        /// </summary>
        /// <param name="dateTime">时间对象</param>
        /// <param name="start">起始时间</param>
        /// <param name="end">结束时间</param>
        /// <returns>在范围内返回 true，否则返回 false</returns>
        /// <example>
        /// <code>
        /// DateTime time = DateTime.Now;
        /// DateTime start = DateTime.Today;
        /// DateTime end = DateTime.Today.AddDays(1);
        /// bool inRange = time.IsBetween(start, end);  // true
        /// </code>
        /// </example>
        public static bool IsBetween(this DateTime dateTime, DateTime start, DateTime end)
        {
            return dateTime >= start && dateTime <= end;
        }

        /// <summary>
        /// 判断是否是工作日（周一到周五）
        /// </summary>
        /// <param name="dateTime">时间对象</param>
        /// <returns>是工作日返回 true，否则返回 false</returns>
        /// <example>
        /// <code>
        /// DateTime time = new DateTime(2025, 11, 24);  // 周一
        /// bool isWorkday = time.IsWorkday();  // true
        /// </code>
        /// </example>
        public static bool IsWorkday(this DateTime dateTime)
        {
            return dateTime.DayOfWeek != DayOfWeek.Saturday && 
                   dateTime.DayOfWeek != DayOfWeek.Sunday;
        }

        /// <summary>
        /// 判断是否是周末（周六或周日）
        /// </summary>
        /// <param name="dateTime">时间对象</param>
        /// <returns>是周末返回 true，否则返回 false</returns>
        /// <example>
        /// <code>
        /// DateTime time = new DateTime(2025, 11, 23);  // 周日
        /// bool isWeekend = time.IsWeekend();  // true
        /// </code>
        /// </example>
        public static bool IsWeekend(this DateTime dateTime)
        {
            return dateTime.DayOfWeek == DayOfWeek.Saturday || 
                   dateTime.DayOfWeek == DayOfWeek.Sunday;
        }

        #endregion

        #region 时间计算扩展

        /// <summary>
        /// 获取当天开始时间（00:00:00）
        /// </summary>
        /// <param name="dateTime">时间对象</param>
        /// <returns>当天开始时间</returns>
        /// <example>
        /// <code>
        /// DateTime now = new DateTime(2025, 11, 23, 14, 30, 45);
        /// DateTime start = now.StartOfDay();  // 2025-11-23 00:00:00
        /// </code>
        /// </example>
        public static DateTime StartOfDay(this DateTime dateTime)
        {
            return dateTime.Date;
        }

        /// <summary>
        /// 获取当天结束时间（23:59:59.999）
        /// </summary>
        /// <param name="dateTime">时间对象</param>
        /// <returns>当天结束时间</returns>
        /// <example>
        /// <code>
        /// DateTime now = new DateTime(2025, 11, 23, 14, 30, 45);
        /// DateTime end = now.EndOfDay();  // 2025-11-23 23:59:59.999
        /// </code>
        /// </example>
        public static DateTime EndOfDay(this DateTime dateTime)
        {
            return dateTime.Date.AddDays(1).AddMilliseconds(-1);
        }

        /// <summary>
        /// 获取本周开始时间（周一 00:00:00）
        /// </summary>
        /// <param name="dateTime">时间对象</param>
        /// <returns>本周开始时间</returns>
        /// <example>
        /// <code>
        /// DateTime now = new DateTime(2025, 11, 23);  // 周日
        /// DateTime weekStart = now.StartOfWeek();  // 2025-11-17（周一）
        /// </code>
        /// </example>
        public static DateTime StartOfWeek(this DateTime dateTime)
        {
            int diff = (7 + (dateTime.DayOfWeek - DayOfWeek.Monday)) % 7;
            return dateTime.AddDays(-diff).Date;
        }

        /// <summary>
        /// 获取本月开始时间（1号 00:00:00）
        /// </summary>
        /// <param name="dateTime">时间对象</param>
        /// <returns>本月开始时间</returns>
        /// <example>
        /// <code>
        /// DateTime now = new DateTime(2025, 11, 23);
        /// DateTime monthStart = now.StartOfMonth();  // 2025-11-01 00:00:00
        /// </code>
        /// </example>
        public static DateTime StartOfMonth(this DateTime dateTime)
        {
            return new DateTime(dateTime.Year, dateTime.Month, 1);
        }

        /// <summary>
        /// 获取本月结束时间（最后一天 23:59:59.999）
        /// </summary>
        /// <param name="dateTime">时间对象</param>
        /// <returns>本月结束时间</returns>
        /// <example>
        /// <code>
        /// DateTime now = new DateTime(2025, 11, 23);
        /// DateTime monthEnd = now.EndOfMonth();  // 2025-11-30 23:59:59.999
        /// </code>
        /// </example>
        public static DateTime EndOfMonth(this DateTime dateTime)
        {
            return dateTime.StartOfMonth().AddMonths(1).AddMilliseconds(-1);
        }

        /// <summary>
        /// 计算与另一个时间的差值（秒）
        /// </summary>
        /// <param name="dateTime">时间对象</param>
        /// <param name="other">另一个时间</param>
        /// <returns>时间差（秒），正数表示 dateTime 在 other 之后</returns>
        /// <example>
        /// <code>
        /// DateTime start = DateTime.Now;
        /// Thread.Sleep(2000);
        /// DateTime end = DateTime.Now;
        /// double seconds = end.SecondsSince(start);  // 约 2.0
        /// </code>
        /// </example>
        public static double SecondsSince(this DateTime dateTime, DateTime other)
        {
            return (dateTime - other).TotalSeconds;
        }

        /// <summary>
        /// 计算与另一个时间的差值（毫秒）
        /// </summary>
        /// <param name="dateTime">时间对象</param>
        /// <param name="other">另一个时间</param>
        /// <returns>时间差（毫秒），正数表示 dateTime 在 other 之后</returns>
        /// <example>
        /// <code>
        /// DateTime start = DateTime.Now;
        /// Thread.Sleep(100);
        /// DateTime end = DateTime.Now;
        /// double ms = end.MillisecondsSince(start);  // 约 100.0
        /// </code>
        /// </example>
        public static double MillisecondsSince(this DateTime dateTime, DateTime other)
        {
            return (dateTime - other).TotalMilliseconds;
        }

        #endregion

        #region 时间戳转换扩展

        /// <summary>
        /// 转换为 Unix 时间戳（秒）
        /// </summary>
        /// <param name="dateTime">时间对象</param>
        /// <returns>Unix 时间戳（秒）</returns>
        /// <example>
        /// <code>
        /// DateTime time = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        /// long timestamp = time.ToUnixTimestamp();  // 1735689600
        /// </code>
        /// </example>
        public static long ToUnixTimestamp(this DateTime dateTime)
        {
            DateTime epoch = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            return (long)(dateTime.ToUniversalTime() - epoch).TotalSeconds;
        }

        /// <summary>
        /// 转换为 Unix 时间戳（毫秒）
        /// </summary>
        /// <param name="dateTime">时间对象</param>
        /// <returns>Unix 时间戳（毫秒）</returns>
        /// <example>
        /// <code>
        /// DateTime time = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        /// long timestampMs = time.ToUnixTimestampMilliseconds();  // 1735689600000
        /// </code>
        /// </example>
        public static long ToUnixTimestampMilliseconds(this DateTime dateTime)
        {
            DateTime epoch = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            return (long)(dateTime.ToUniversalTime() - epoch).TotalMilliseconds;
        }

        #endregion

        #region 友好时间显示扩展

        /// <summary>
        /// 转换为友好的相对时间描述
        /// </summary>
        /// <param name="dateTime">时间对象</param>
        /// <returns>友好的时间描述，如 "刚刚"、"5分钟前"、"昨天"等</returns>
        /// <example>
        /// <code>
        /// DateTime time1 = DateTime.Now.AddSeconds(-30);
        /// string friendly1 = time1.ToFriendlyString();  // "刚刚"
        /// 
        /// DateTime time2 = DateTime.Now.AddMinutes(-5);
        /// string friendly2 = time2.ToFriendlyString();  // "5分钟前"
        /// 
        /// DateTime time3 = DateTime.Now.AddDays(-1);
        /// string friendly3 = time3.ToFriendlyString();  // "昨天"
        /// </code>
        /// </example>
        public static string ToFriendlyString(this DateTime dateTime)
        {
            TimeSpan span = DateTime.Now - dateTime;

            if (span.TotalSeconds < 60)
                return "刚刚";
            
            if (span.TotalMinutes < 60)
                return $"{(int)span.TotalMinutes}分钟前";
            
            if (span.TotalHours < 24)
                return $"{(int)span.TotalHours}小时前";
            
            if (span.TotalDays < 2)
                return "昨天";
            
            if (span.TotalDays < 7)
                return $"{(int)span.TotalDays}天前";
            
            if (span.TotalDays < 30)
                return $"{(int)(span.TotalDays / 7)}周前";
            
            if (span.TotalDays < 365)
                return $"{(int)(span.TotalDays / 30)}个月前";
            
            return $"{(int)(span.TotalDays / 365)}年前";
        }

        #endregion

        #region 时区转换扩展（可选）

        /// <summary>
        /// 确保时间为 UTC 时间
        /// </summary>
        /// <param name="dateTime">时间对象</param>
        /// <returns>UTC 时间</returns>
        /// <example>
        /// <code>
        /// DateTime local = DateTime.Now;
        /// DateTime utc = local.EnsureUtc();
        /// </code>
        /// </example>
        public static DateTime EnsureUtc(this DateTime dateTime)
        {
            if (dateTime.Kind == DateTimeKind.Utc)
                return dateTime;
            
            return dateTime.ToUniversalTime();
        }

        /// <summary>
        /// 确保时间为本地时间
        /// </summary>
        /// <param name="dateTime">时间对象</param>
        /// <returns>本地时间</returns>
        /// <example>
        /// <code>
        /// DateTime utc = DateTime.UtcNow;
        /// DateTime local = utc.EnsureLocal();
        /// </code>
        /// </example>
        public static DateTime EnsureLocal(this DateTime dateTime)
        {
            if (dateTime.Kind == DateTimeKind.Local)
                return dateTime;
            
            return dateTime.ToLocalTime();
        }

        #endregion
    }
}
