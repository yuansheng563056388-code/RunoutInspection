using System.Threading.Tasks;
using RunoutInspection.Core.Entities;

namespace RunoutInspection.Core.Interfaces
{
    /// <summary>
    /// 配置仓储接口
    /// 封装系统配置的持久化操作
    /// </summary>
    /// <remarks>
    /// 支持两种配置方式：
    /// 1. 结构化配置：DeviceConfig对象（网络、通信、测量参数）
    /// 2. Key-Value配置：灵活的键值对存储
    /// </remarks>
    public interface IConfigRepository
    {
        #region 设备配置（结构化）

        /// <summary>
        /// 获取设备配置
        /// </summary>
        /// <returns>设备配置对象（如果不存在则返回默认配置）</returns>
        Task<DeviceConfig> GetDeviceConfigAsync();

        /// <summary>
        /// 保存设备配置
        /// </summary>
        /// <param name="config">设备配置对象</param>
        Task SaveDeviceConfigAsync(DeviceConfig config);

        #endregion

        #region Key-Value配置（灵活）

        /// <summary>
        /// 获取配置值（字符串）
        /// </summary>
        /// <param name="key">配置键</param>
        /// <returns>配置值（不存在返回null）</returns>
        Task<string> GetValueAsync(string key);

        /// <summary>
        /// 设置配置值（字符串）
        /// </summary>
        /// <param name="key">配置键</param>
        /// <param name="value">配置值</param>
        Task SetValueAsync(string key, string value);

        /// <summary>
        /// 获取配置值（泛型，带默认值）
        /// </summary>
        /// <typeparam name="T">值类型</typeparam>
        /// <param name="key">配置键</param>
        /// <param name="defaultValue">默认值（键不存在时返回）</param>
        /// <returns>配置值</returns>
        /// <remarks>
        /// 支持的类型：string, int, double, bool, DateTime等
        /// 内部使用类型转换或JSON序列化
        /// </remarks>
        Task<T> GetValueAsync<T>(string key, T defaultValue = default);

        /// <summary>
        /// 设置配置值（泛型）
        /// </summary>
        /// <typeparam name="T">值类型</typeparam>
        /// <param name="key">配置键</param>
        /// <param name="value">配置值</param>
        Task SetValueAsync<T>(string key, T value);

        /// <summary>
        /// 删除配置项
        /// </summary>
        /// <param name="key">配置键</param>
        /// <returns>是否删除成功</returns>
        Task<bool> DeleteAsync(string key);

        /// <summary>
        /// 检查配置键是否存在
        /// </summary>
        /// <param name="key">配置键</param>
        /// <returns>true表示存在</returns>
        Task<bool> ExistsAsync(string key);

        #endregion
    }

    /// <summary>
    /// 预定义配置键常量（建议在Services层或UI层定义）
    /// </summary>
    /// <remarks>
    /// 示例：
    /// - "System.DefaultBitSpecId" - 默认批头规格ID
    /// - "System.AutoSaveEnabled" - 是否自动保存
    /// - "UI.RefreshInterval" - UI刷新间隔
    /// - "Measurement.AutoStart" - 是否自动开始测量
    /// - "Operator.CurrentName" - 当前操作员姓名
    /// </remarks>
}
