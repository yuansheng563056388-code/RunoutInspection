using System;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace RunoutInspection.Utils.Extensions
{
    /// <summary>
    /// String 扩展方法集合
    /// 提供字符串验证、转换、格式化等常用功能
    /// </summary>
    public static class StringExtensions
    {
        #region 验证扩展

        /// <summary>
        /// 判断字符串是否为 null 或空字符串
        /// </summary>
        /// <param name="str">字符串对象</param>
        /// <returns>为 null 或空返回 true，否则返回 false</returns>
        /// <example>
        /// <code>
        /// string str1 = null;
        /// bool isEmpty1 = str1.IsNullOrEmpty();  // true
        /// 
        /// string str2 = "";
        /// bool isEmpty2 = str2.IsNullOrEmpty();  // true
        /// 
        /// string str3 = "test";
        /// bool isEmpty3 = str3.IsNullOrEmpty();  // false
        /// </code>
        /// </example>
        public static bool IsNullOrEmpty(this string str)
        {
            return string.IsNullOrEmpty(str);
        }

        /// <summary>
        /// 判断字符串是否为 null、空字符串或仅包含空白字符
        /// </summary>
        /// <param name="str">字符串对象</param>
        /// <returns>为 null、空或仅空白返回 true，否则返回 false</returns>
        /// <example>
        /// <code>
        /// string str1 = "   ";
        /// bool isEmpty1 = str1.IsNullOrWhiteSpace();  // true
        /// 
        /// string str2 = "test";
        /// bool isEmpty2 = str2.IsNullOrWhiteSpace();  // false
        /// </code>
        /// </example>
        public static bool IsNullOrWhiteSpace(this string str)
        {
            return string.IsNullOrWhiteSpace(str);
        }

        /// <summary>
        /// 判断字符串是否有实际内容（非 null、非空、非纯空白）
        /// </summary>
        /// <param name="str">字符串对象</param>
        /// <returns>有内容返回 true，否则返回 false</returns>
        /// <example>
        /// <code>
        /// string str1 = "test";
        /// bool hasContent = str1.HasValue();  // true
        /// 
        /// string str2 = "   ";
        /// bool hasContent2 = str2.HasValue();  // false
        /// </code>
        /// </example>
        public static bool HasValue(this string str)
        {
            return !string.IsNullOrWhiteSpace(str);
        }

        /// <summary>
        /// 判断字符串是否为纯数字
        /// </summary>
        /// <param name="str">字符串对象</param>
        /// <returns>为纯数字返回 true，否则返回 false</returns>
        /// <example>
        /// <code>
        /// string str1 = "12345";
        /// bool isNumeric1 = str1.IsNumeric();  // true
        /// 
        /// string str2 = "123.45";
        /// bool isNumeric2 = str2.IsNumeric();  // false（包含小数点）
        /// 
        /// string str3 = "abc";
        /// bool isNumeric3 = str3.IsNumeric();  // false
        /// </code>
        /// </example>
        public static bool IsNumeric(this string str)
        {
            if (string.IsNullOrWhiteSpace(str))
                return false;

            return str.All(char.IsDigit);
        }

        /// <summary>
        /// 判断字符串是否为有效的整数
        /// </summary>
        /// <param name="str">字符串对象</param>
        /// <returns>可转换为整数返回 true，否则返回 false</returns>
        /// <example>
        /// <code>
        /// string str1 = "123";
        /// bool isInt1 = str1.IsInteger();  // true
        /// 
        /// string str2 = "-456";
        /// bool isInt2 = str2.IsInteger();  // true
        /// 
        /// string str3 = "123.45";
        /// bool isInt3 = str3.IsInteger();  // false
        /// </code>
        /// </example>
        public static bool IsInteger(this string str)
        {
            if (string.IsNullOrWhiteSpace(str))
                return false;

            return int.TryParse(str, out _);
        }

        /// <summary>
        /// 判断字符串是否为有效的浮点数
        /// </summary>
        /// <param name="str">字符串对象</param>
        /// <returns>可转换为浮点数返回 true，否则返回 false</returns>
        /// <example>
        /// <code>
        /// string str1 = "123.45";
        /// bool isDecimal1 = str1.IsDecimal();  // true
        /// 
        /// string str2 = "-0.001";
        /// bool isDecimal2 = str2.IsDecimal();  // true
        /// 
        /// string str3 = "abc";
        /// bool isDecimal3 = str3.IsDecimal();  // false
        /// </code>
        /// </example>
        public static bool IsDecimal(this string str)
        {
            if (string.IsNullOrWhiteSpace(str))
                return false;

            return double.TryParse(str, NumberStyles.Float, CultureInfo.InvariantCulture, out _);
        }

        /// <summary>
        /// 判断字符串是否为有效的 Email 地址（简单验证）
        /// </summary>
        /// <param name="str">字符串对象</param>
        /// <returns>符合Email格式返回 true，否则返回 false</returns>
        /// <example>
        /// <code>
        /// string email1 = "test@example.com";
        /// bool isValid1 = email1.IsEmail();  // true
        /// 
        /// string email2 = "invalid-email";
        /// bool isValid2 = email2.IsEmail();  // false
        /// </code>
        /// </example>
        public static bool IsEmail(this string str)
        {
            if (string.IsNullOrWhiteSpace(str))
                return false;

            try
            {
                var addr = new System.Net.Mail.MailAddress(str);
                return addr.Address == str;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// 判断字符串是否为有效的 IP 地址
        /// </summary>
        /// <param name="str">字符串对象</param>
        /// <returns>符合IP地址格式返回 true，否则返回 false</returns>
        /// <example>
        /// <code>
        /// string ip1 = "192.168.1.100";
        /// bool isValid1 = ip1.IsIpAddress();  // true
        /// 
        /// string ip2 = "256.1.1.1";
        /// bool isValid2 = ip2.IsIpAddress();  // false（超出范围）
        /// </code>
        /// </example>
        public static bool IsIpAddress(this string str)
        {
            if (string.IsNullOrWhiteSpace(str))
                return false;

            return System.Net.IPAddress.TryParse(str, out _);
        }

        #endregion

        #region 转换扩展（安全转换）

        /// <summary>
        /// 安全转换为整数，失败返回默认值
        /// </summary>
        /// <param name="str">字符串对象</param>
        /// <param name="defaultValue">转换失败时的默认值，默认为 0</param>
        /// <returns>转换结果，失败返回默认值</returns>
        /// <example>
        /// <code>
        /// string str1 = "123";
        /// int value1 = str1.ToInt();  // 123
        /// 
        /// string str2 = "abc";
        /// int value2 = str2.ToInt();  // 0（默认值）
        /// 
        /// string str3 = "invalid";
        /// int value3 = str3.ToInt(-1);  // -1（自定义默认值）
        /// </code>
        /// </example>
        public static int ToInt(this string str, int defaultValue = 0)
        {
            if (string.IsNullOrWhiteSpace(str))
                return defaultValue;

            return int.TryParse(str, out int result) ? result : defaultValue;
        }

        /// <summary>
        /// 安全转换为长整数，失败返回默认值
        /// </summary>
        /// <param name="str">字符串对象</param>
        /// <param name="defaultValue">转换失败时的默认值，默认为 0</param>
        /// <returns>转换结果，失败返回默认值</returns>
        /// <example>
        /// <code>
        /// string str1 = "9223372036854775807";
        /// long value1 = str1.ToLong();  // 9223372036854775807
        /// 
        /// string str2 = "abc";
        /// long value2 = str2.ToLong();  // 0
        /// </code>
        /// </example>
        public static long ToLong(this string str, long defaultValue = 0)
        {
            if (string.IsNullOrWhiteSpace(str))
                return defaultValue;

            return long.TryParse(str, out long result) ? result : defaultValue;
        }

        /// <summary>
        /// 安全转换为双精度浮点数，失败返回默认值
        /// </summary>
        /// <param name="str">字符串对象</param>
        /// <param name="defaultValue">转换失败时的默认值，默认为 0.0</param>
        /// <returns>转换结果，失败返回默认值</returns>
        /// <example>
        /// <code>
        /// string str1 = "123.456";
        /// double value1 = str1.ToDouble();  // 123.456
        /// 
        /// string str2 = "abc";
        /// double value2 = str2.ToDouble();  // 0.0
        /// 
        /// string str3 = "invalid";
        /// double value3 = str3.ToDouble(-1.0);  // -1.0
        /// </code>
        /// </example>
        public static double ToDouble(this string str, double defaultValue = 0.0)
        {
            if (string.IsNullOrWhiteSpace(str))
                return defaultValue;

            return double.TryParse(str, NumberStyles.Float, CultureInfo.InvariantCulture, out double result) 
                ? result 
                : defaultValue;
        }

        /// <summary>
        /// 安全转换为布尔值，失败返回默认值
        /// 支持：true/false, 1/0, yes/no, on/off
        /// </summary>
        /// <param name="str">字符串对象</param>
        /// <param name="defaultValue">转换失败时的默认值，默认为 false</param>
        /// <returns>转换结果，失败返回默认值</returns>
        /// <example>
        /// <code>
        /// string str1 = "true";
        /// bool value1 = str1.ToBool();  // true
        /// 
        /// string str2 = "1";
        /// bool value2 = str2.ToBool();  // true
        /// 
        /// string str3 = "yes";
        /// bool value3 = str3.ToBool();  // true
        /// 
        /// string str4 = "invalid";
        /// bool value4 = str4.ToBool();  // false
        /// </code>
        /// </example>
        public static bool ToBool(this string str, bool defaultValue = false)
        {
            if (string.IsNullOrWhiteSpace(str))
                return defaultValue;

            string lower = str.Trim().ToLower();

            if (lower == "true" || lower == "1" || lower == "yes" || lower == "on")
                return true;

            if (lower == "false" || lower == "0" || lower == "no" || lower == "off")
                return false;

            return defaultValue;
        }

        /// <summary>
        /// 安全转换为 DateTime，失败返回默认值
        /// </summary>
        /// <param name="str">字符串对象</param>
        /// <param name="defaultValue">转换失败时的默认值，默认为 DateTime.MinValue</param>
        /// <returns>转换结果，失败返回默认值</returns>
        /// <example>
        /// <code>
        /// string str1 = "2025-11-23 14:30:45";
        /// DateTime value1 = str1.ToDateTime();  // 2025-11-23 14:30:45
        /// 
        /// string str2 = "invalid";
        /// DateTime value2 = str2.ToDateTime();  // DateTime.MinValue
        /// </code>
        /// </example>
        public static DateTime ToDateTime(this string str, DateTime? defaultValue = null)
        {
            if (string.IsNullOrWhiteSpace(str))
                return defaultValue ?? DateTime.MinValue;

            return DateTime.TryParse(str, out DateTime result) 
                ? result 
                : (defaultValue ?? DateTime.MinValue);
        }

        #endregion

        #region 格式化和截取扩展

        /// <summary>
        /// 截取字符串到指定长度，超出部分用省略号替代
        /// </summary>
        /// <param name="str">字符串对象</param>
        /// <param name="maxLength">最大长度</param>
        /// <param name="suffix">超出时的后缀，默认为 "..."</param>
        /// <returns>截取后的字符串</returns>
        /// <example>
        /// <code>
        /// string str1 = "这是一个很长的字符串";
        /// string truncated1 = str1.Truncate(5);  // "这是一个很..."
        /// 
        /// string str2 = "短字符串";
        /// string truncated2 = str2.Truncate(10);  // "短字符串"（不截取）
        /// </code>
        /// </example>
        public static string Truncate(this string str, int maxLength, string suffix = "...")
        {
            if (string.IsNullOrEmpty(str) || str.Length <= maxLength)
                return str;

            return str.Substring(0, maxLength) + suffix;
        }

        /// <summary>
        /// 左侧填充字符串到指定长度
        /// </summary>
        /// <param name="str">字符串对象</param>
        /// <param name="totalWidth">总宽度</param>
        /// <param name="paddingChar">填充字符，默认为空格</param>
        /// <returns>填充后的字符串</returns>
        /// <example>
        /// <code>
        /// string str1 = "123";
        /// string padded1 = str1.PadLeft(5, '0');  // "00123"
        /// 
        /// string str2 = "test";
        /// string padded2 = str2.PadLeft(8);  // "    test"
        /// </code>
        /// </example>
        public static string PadLeft(this string str, int totalWidth, char paddingChar = ' ')
        {
            if (string.IsNullOrEmpty(str))
                return new string(paddingChar, totalWidth);

            return str.PadLeft(totalWidth, paddingChar);
        }

        /// <summary>
        /// 右侧填充字符串到指定长度
        /// </summary>
        /// <param name="str">字符串对象</param>
        /// <param name="totalWidth">总宽度</param>
        /// <param name="paddingChar">填充字符，默认为空格</param>
        /// <returns>填充后的字符串</returns>
        /// <example>
        /// <code>
        /// string str1 = "123";
        /// string padded1 = str1.PadRight(5, '0');  // "12300"
        /// </code>
        /// </example>
        public static string PadRight(this string str, int totalWidth, char paddingChar = ' ')
        {
            if (string.IsNullOrEmpty(str))
                return new string(paddingChar, totalWidth);

            return str.PadRight(totalWidth, paddingChar);
        }

        /// <summary>
        /// 移除字符串中的所有空白字符
        /// </summary>
        /// <param name="str">字符串对象</param>
        /// <returns>移除空白后的字符串</returns>
        /// <example>
        /// <code>
        /// string str1 = "  hello  world  ";
        /// string result = str1.RemoveWhitespace();  // "helloworld"
        /// </code>
        /// </example>
        public static string RemoveWhitespace(this string str)
        {
            if (string.IsNullOrEmpty(str))
                return str;

            return new string(str.Where(c => !char.IsWhiteSpace(c)).ToArray());
        }

        /// <summary>
        /// 反转字符串
        /// </summary>
        /// <param name="str">字符串对象</param>
        /// <returns>反转后的字符串</returns>
        /// <example>
        /// <code>
        /// string str1 = "hello";
        /// string reversed = str1.Reverse();  // "olleh"
        /// </code>
        /// </example>
        public static string Reverse(this string str)
        {
            if (string.IsNullOrEmpty(str))
                return str;

            char[] chars = str.ToCharArray();
            Array.Reverse(chars);
            return new string(chars);
        }

        /// <summary>
        /// 首字母大写
        /// </summary>
        /// <param name="str">字符串对象</param>
        /// <returns>首字母大写后的字符串</returns>
        /// <example>
        /// <code>
        /// string str1 = "hello";
        /// string capitalized = str1.Capitalize();  // "Hello"
        /// </code>
        /// </example>
        public static string Capitalize(this string str)
        {
            if (string.IsNullOrEmpty(str))
                return str;

            if (str.Length == 1)
                return str.ToUpper();

            return char.ToUpper(str[0]) + str.Substring(1);
        }

        #endregion

        #region 字符串匹配扩展

        /// <summary>
        /// 判断字符串是否包含指定的任一子串
        /// </summary>
        /// <param name="str">字符串对象</param>
        /// <param name="values">要检查的子串数组</param>
        /// <returns>包含任一子串返回 true，否则返回 false</returns>
        /// <example>
        /// <code>
        /// string str1 = "hello world";
        /// bool contains1 = str1.ContainsAny("world", "test");  // true
        /// bool contains2 = str1.ContainsAny("foo", "bar");     // false
        /// </code>
        /// </example>
        public static bool ContainsAny(this string str, params string[] values)
        {
            if (string.IsNullOrEmpty(str) || values == null || values.Length == 0)
                return false;

            return values.Any(value => !string.IsNullOrEmpty(value) && str.Contains(value));
        }

        /// <summary>
        /// 判断字符串是否包含所有指定的子串
        /// </summary>
        /// <param name="str">字符串对象</param>
        /// <param name="values">要检查的子串数组</param>
        /// <returns>包含所有子串返回 true，否则返回 false</returns>
        /// <example>
        /// <code>
        /// string str1 = "hello world";
        /// bool contains1 = str1.ContainsAll("hello", "world");  // true
        /// bool contains2 = str1.ContainsAll("hello", "test");   // false
        /// </code>
        /// </example>
        public static bool ContainsAll(this string str, params string[] values)
        {
            if (string.IsNullOrEmpty(str) || values == null || values.Length == 0)
                return false;

            return values.All(value => !string.IsNullOrEmpty(value) && str.Contains(value));
        }

        /// <summary>
        /// 不区分大小写的字符串比较
        /// </summary>
        /// <param name="str">字符串对象</param>
        /// <param name="other">要比较的字符串</param>
        /// <returns>相等返回 true，否则返回 false</returns>
        /// <example>
        /// <code>
        /// string str1 = "Hello";
        /// bool equals1 = str1.EqualsIgnoreCase("hello");  // true
        /// bool equals2 = str1.EqualsIgnoreCase("world");  // false
        /// </code>
        /// </example>
        public static bool EqualsIgnoreCase(this string str, string other)
        {
            if (str == null && other == null)
                return true;

            if (str == null || other == null)
                return false;

            return str.Equals(other, StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// 不区分大小写的字符串包含判断
        /// </summary>
        /// <param name="str">字符串对象</param>
        /// <param name="value">要检查的子串</param>
        /// <returns>包含子串返回 true，否则返回 false</returns>
        /// <example>
        /// <code>
        /// string str1 = "Hello World";
        /// bool contains1 = str1.ContainsIgnoreCase("hello");  // true
        /// bool contains2 = str1.ContainsIgnoreCase("WORLD");  // true
        /// </code>
        /// </example>
        public static bool ContainsIgnoreCase(this string str, string value)
        {
            if (string.IsNullOrEmpty(str) || string.IsNullOrEmpty(value))
                return false;

            return str.IndexOf(value, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        #endregion

        #region 编码和安全扩展

        /// <summary>
        /// 转换为 Base64 编码
        /// </summary>
        /// <param name="str">字符串对象</param>
        /// <param name="encoding">字符编码，默认为 UTF8</param>
        /// <returns>Base64 编码后的字符串</returns>
        /// <example>
        /// <code>
        /// string str1 = "hello";
        /// string base64 = str1.ToBase64();  // "aGVsbG8="
        /// </code>
        /// </example>
        public static string ToBase64(this string str, Encoding encoding = null)
        {
            if (string.IsNullOrEmpty(str))
                return str;

            encoding = encoding ?? Encoding.UTF8;
            byte[] bytes = encoding.GetBytes(str);
            return Convert.ToBase64String(bytes);
        }

        /// <summary>
        /// 从 Base64 编码解码
        /// </summary>
        /// <param name="str">Base64 编码的字符串</param>
        /// <param name="encoding">字符编码，默认为 UTF8</param>
        /// <returns>解码后的字符串</returns>
        /// <example>
        /// <code>
        /// string base64 = "aGVsbG8=";
        /// string decoded = base64.FromBase64();  // "hello"
        /// </code>
        /// </example>
        public static string FromBase64(this string str, Encoding encoding = null)
        {
            if (string.IsNullOrEmpty(str))
                return str;

            encoding = encoding ?? Encoding.UTF8;
            byte[] bytes = Convert.FromBase64String(str);
            return encoding.GetString(bytes);
        }

        /// <summary>
        /// 计算字符串的 MD5 哈希值（用于配置文件校验等非安全场景）
        /// </summary>
        /// <param name="str">字符串对象</param>
        /// <returns>MD5 哈希值（32位十六进制字符串）</returns>
        /// <example>
        /// <code>
        /// string str1 = "hello";
        /// string hash = str1.ToMd5();  // "5d41402abc4b2a76b9719d911017c592"
        /// </code>
        /// </example>
        public static string ToMd5(this string str)
        {
            if (string.IsNullOrEmpty(str))
                return str;

            using (var md5 = System.Security.Cryptography.MD5.Create())
            {
                byte[] inputBytes = Encoding.UTF8.GetBytes(str);
                byte[] hashBytes = md5.ComputeHash(inputBytes);

                StringBuilder sb = new StringBuilder();
                for (int i = 0; i < hashBytes.Length; i++)
                {
                    sb.Append(hashBytes[i].ToString("x2"));
                }
                return sb.ToString();
            }
        }

        /// <summary>
        /// 掩码敏感信息（保留前后字符，中间用星号替换）
        /// </summary>
        /// <param name="str">字符串对象</param>
        /// <param name="keepStart">保留开头字符数，默认为 3</param>
        /// <param name="keepEnd">保留结尾字符数，默认为 3</param>
        /// <param name="maskChar">掩码字符，默认为 '*'</param>
        /// <returns>掩码后的字符串</returns>
        /// <example>
        /// <code>
        /// string phone = "13812345678";
        /// string masked1 = phone.Mask();  // "138*****678"
        /// 
        /// string email = "test@example.com";
        /// string masked2 = email.Mask(2, 4);  // "te*******com"
        /// </code>
        /// </example>
        public static string Mask(this string str, int keepStart = 3, int keepEnd = 3, char maskChar = '*')
        {
            if (string.IsNullOrEmpty(str))
                return str;

            int length = str.Length;
            if (length <= keepStart + keepEnd)
                return new string(maskChar, length);

            string start = str.Substring(0, keepStart);
            string end = str.Substring(length - keepEnd);
            string middle = new string(maskChar, length - keepStart - keepEnd);

            return start + middle + end;
        }

        #endregion

        #region 其他实用扩展

        /// <summary>
        /// 重复字符串指定次数
        /// </summary>
        /// <param name="str">字符串对象</param>
        /// <param name="count">重复次数</param>
        /// <returns>重复后的字符串</returns>
        /// <example>
        /// <code>
        /// string str1 = "hello";
        /// string repeated = str1.Repeat(3);  // "hellohellohello"
        /// 
        /// string line = "-";
        /// string divider = line.Repeat(50);  // "--------------------------------------------------"
        /// </code>
        /// </example>
        public static string Repeat(this string str, int count)
        {
            if (string.IsNullOrEmpty(str) || count <= 0)
                return string.Empty;

            if (count == 1)
                return str;

            StringBuilder sb = new StringBuilder(str.Length * count);
            for (int i = 0; i < count; i++)
            {
                sb.Append(str);
            }
            return sb.ToString();
        }

        /// <summary>
        /// 默认值处理：如果字符串为空，返回指定的默认值
        /// </summary>
        /// <param name="str">字符串对象</param>
        /// <param name="defaultValue">默认值</param>
        /// <returns>字符串有值返回原值，否则返回默认值</returns>
        /// <example>
        /// <code>
        /// string str1 = null;
        /// string result1 = str1.DefaultIfEmpty("未知");  // "未知"
        /// 
        /// string str2 = "test";
        /// string result2 = str2.DefaultIfEmpty("未知");  // "test"
        /// </code>
        /// </example>
        public static string DefaultIfEmpty(this string str, string defaultValue)
        {
            return string.IsNullOrWhiteSpace(str) ? defaultValue : str;
        }

        /// <summary>
        /// 安全的子串提取（防止索引越界）
        /// </summary>
        /// <param name="str">字符串对象</param>
        /// <param name="startIndex">起始索引</param>
        /// <param name="length">长度</param>
        /// <returns>提取的子串，越界返回空字符串</returns>
        /// <example>
        /// <code>
        /// string str1 = "hello";
        /// string sub1 = str1.SafeSubstring(0, 3);    // "hel"
        /// string sub2 = str1.SafeSubstring(10, 5);   // ""（索引越界）
        /// string sub3 = str1.SafeSubstring(3, 100);  // "lo"（长度超出）
        /// </code>
        /// </example>
        public static string SafeSubstring(this string str, int startIndex, int length)
        {
            if (string.IsNullOrEmpty(str))
                return string.Empty;

            if (startIndex < 0 || startIndex >= str.Length)
                return string.Empty;

            int actualLength = Math.Min(length, str.Length - startIndex);
            return str.Substring(startIndex, actualLength);
        }

        #endregion
    }
}
