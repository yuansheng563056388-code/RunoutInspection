using System;
using System.Threading;
using System.Threading.Tasks;
using RunoutInspection.Core.Enums;

namespace RunoutInspection.Core.Interfaces
{
    /// <summary>
    /// 传感器通信客户端接口
    /// 封装与 OW-EN2/LG-1000 的所有 ModbusTCP 通信操作
    /// 
    /// ⚠️ 重要：接口已从 MT1 更新为 LG-1000 设备
    /// </summary>
    public interface ISensorClient
    {
        #region 连接管理

        /// <summary>
        /// 连接到OW-EN2模块
        /// </summary>
        /// <param name="ip">OW-EN2的IP地址</param>
        /// <param name="port">OW-EN2的TCP端口</param>
        /// <param name="timeoutMs">读写超时时间（毫秒），默认5000ms</param>
        /// <param name="cancellationToken">取消令牌</param>
        /// <returns>连接是否成功</returns>
        Task<bool> ConnectAsync(string ip, int port, int timeoutMs = 5000, CancellationToken cancellationToken = default);

        /// <summary>
        /// 从指定的OW-EN2模块断开连接
        /// </summary>
        Task<bool> DisconnectAsync(string ip, int port, CancellationToken cancellationToken = default);

        /// <summary>
        /// 当前是否已连接到OW-EN2模块
        /// </summary>
        bool IsConnected { get; }

        /// <summary>
        /// 连接状态变化事件
        /// 当连接建立、断开或重连时触发
        /// </summary>
        event EventHandler<ConnectionStateChangedEventArgs> ConnectionStateChanged;

        /// <summary>
        /// 启动自动重连
        /// </summary>
        /// <param name="ip">目标IP地址</param>
        /// <param name="port">目标端口</param>
        /// <param name="timeoutMs">连接超时（毫秒）</param>
        /// <param name="reconnectIntervalMs">重连间隔（毫秒）</param>
        /// <param name="maxAttempts">最大重连次数（0=无限）</param>
        void StartAutoReconnect(string ip, int port, int timeoutMs, int reconnectIntervalMs, int maxAttempts = 0);

        /// <summary>
        /// 停止自动重连
        /// </summary>
        void StopAutoReconnect();

        /// <summary>
        /// 是否正在自动重连中
        /// </summary>
        bool IsAutoReconnecting { get; }

        #endregion

        #region 测量值读取

        /// <summary>
        /// 读取判断值（P.V值）⭐
        /// 对应 LG-1000 数据编号 1，寄存器数 2
        /// 在 P-P 模式下即为偏摆度值
        /// </summary>
        /// <param name="deviceAddr">LG-1000 设备地址（通常为1）</param>
        /// <param name="cancellationToken">取消令牌</param>
        /// <returns>当前测量值（单位：mm，需结合显示位数换算）</returns>
        Task<double> ReadPVAsync(byte deviceAddr, CancellationToken cancellationToken = default);

        /// <summary>
        /// 读取原始值（R.V值）
        /// 对应 LG-1000 数据编号 3，寄存器数 2
        /// </summary>
        /// <param name="deviceAddr">LG-1000 设备地址（通常为1）</param>
        /// <param name="cancellationToken">取消令牌</param>
        /// <returns>当前实际测量值（单位：mm）</returns>
        Task<double> ReadRVAsync(byte deviceAddr, CancellationToken cancellationToken = default);

        /// <summary>
        /// 读取运算值
        /// 对应 LG-1000 数据编号 5，寄存器数 2
        /// </summary>
        /// <param name="deviceAddr">LG-1000 设备地址（通常为1）</param>
        /// <param name="cancellationToken">取消令牌</param>
        /// <returns>当前运算值（单位：mm，具体含义参考运算功能设置）</returns>
        Task<double> ReadComputedValueAsync(byte deviceAddr, CancellationToken cancellationToken = default);

        /// <summary>
        /// 读取峰值保持值
        /// 对应 LG-1000 数据编号 7，寄存器数 2
        /// </summary>
        /// <param name="deviceAddr">LG-1000 设备地址（通常为1）</param>
        /// <param name="cancellationToken">取消令牌</param>
        /// <returns>当前峰值（单位：mm）</returns>
        Task<double> ReadPeakValueAsync(byte deviceAddr, CancellationToken cancellationToken = default);

        /// <summary>
        /// 读取谷值保持值
        /// 对应 LG-1000 数据编号 9，寄存器数 2
        /// </summary>
        /// <param name="deviceAddr">LG-1000 设备地址（通常为1）</param>
        /// <param name="cancellationToken">取消令牌</param>
        /// <returns>当前谷值（单位：mm）</returns>
        Task<double> ReadValleyValueAsync(byte deviceAddr, CancellationToken cancellationToken = default);

        /// <summary>
        /// 一次读取峰值和谷值（优化性能）
        /// 对应 LG-1000 数据编号 7 和 9，共 4 个寄存器
        /// </summary>
        /// <param name="deviceAddr">LG-1000 设备地址</param>
        /// <param name="cancellationToken">取消令牌</param>
        /// <returns>峰值和谷值的元组</returns>
        Task<(double peak, double valley)> ReadPeakValleyAsync(byte deviceAddr, CancellationToken cancellationToken = default);

        #endregion

        #region 状态读取

        /// <summary>
        /// 读取控制输出状态（判定结果）⭐
        /// 对应 LG-1000 数据编号 11
        /// 
        /// 返回值为位标志：
        /// - bit0: HIGH 判定 (NG)
        /// - bit1: GO 判定 (OK) ⭐
        /// - bit2: LOW 判定 (NG)
        /// </summary>
        /// <param name="deviceAddr">LG-1000 设备地址</param>
        /// <param name="cancellationToken">取消令牌</param>
        /// <returns>控制输出状态枚举</returns>
        Task<ControlOutputState> ReadOutputStateAsync(byte deviceAddr, CancellationToken cancellationToken = default);

        /// <summary>
        /// 读取错误状态
        /// 对应 LG-1000 数据编号 12
        /// </summary>
        /// <param name="deviceAddr">LG-1000 设备地址</param>
        /// <param name="cancellationToken">取消令牌</param>
        /// <returns>错误状态位标志（具体含义参考 MT1Constants.ParseErrorStatus）</returns>
        Task<ushort> ReadErrorStatusAsync(byte deviceAddr, CancellationToken cancellationToken = default);

        /// <summary>
        /// 读取特殊错误输出状态
        /// 对应 LG-1000 数据编号 27
        /// </summary>
        /// <param name="deviceAddr">LG-1000 设备地址</param>
        /// <param name="cancellationToken">取消令牌</param>
        /// <returns>
        /// 0: PV正常输出
        /// 1: PV无效输出
        /// 2: PV超过显示屏上限值
        /// 3: PV超过显示屏下限值
        /// </returns>
        Task<ushort> ReadSpecialErrorAsync(byte deviceAddr, CancellationToken cancellationToken = default);

        /// <summary>
        /// 读取显示位数设置（用于确定数值换算倍率）
        /// 对应 LG-1000 数据编号 129
        /// </summary>
        /// <param name="deviceAddr">LG-1000 设备地址</param>
        /// <param name="cancellationToken">取消令牌</param>
        /// <returns>显示位数值（0-4），用于 MT1Constants.GetScaleFactor() 换算</returns>
        Task<int> ReadDisplayDigitsAsync(byte deviceAddr, CancellationToken cancellationToken = default);

        #endregion

        #region 控制操作

        /// <summary>
        /// 触发零点调整（归零）
        /// 对应 LG-1000 数据编号 86，写入 1 触发
        /// 功能：将当前测量值强制设为 0
        /// </summary>
        /// <param name="deviceAddr">LG-1000 设备地址</param>
        /// <param name="cancellationToken">取消令牌</param>
        Task TriggerZeroDriftAsync(byte deviceAddr, CancellationToken cancellationToken = default);

        /// <summary>
        /// 复位零点调整（取消归零）
        /// 对应 LG-1000 数据编号 87，写入 1 触发
        /// 功能：取消零点漂移，恢复原始测量值
        /// </summary>
        /// <param name="deviceAddr">LG-1000 设备地址</param>
        /// <param name="cancellationToken">取消令牌</param>
        Task ResetZeroDriftAsync(byte deviceAddr, CancellationToken cancellationToken = default);

        /// <summary>
        /// 执行复位（测量复位 / 清除峰谷保持值）⭐⭐⭐
        /// 对应 LG-1000 数据编号 88，写入 1 触发
        /// 
        /// 偏摆度测量流程必备：每次测量新螺丝前必须执行此操作！
        /// </summary>
        /// <param name="deviceAddr">LG-1000 设备地址</param>
        /// <param name="cancellationToken">取消令牌</param>
        Task TriggerResetAsync(byte deviceAddr, CancellationToken cancellationToken = default);

        #endregion

        #region 模式配置

        /// <summary>
        /// 设置保持功能模式⭐⭐⭐
        /// 对应 LG-1000 数据编号 146
        /// 
        /// 模式值：
        /// - 0: 样本保持（OFF，实时值）
        /// - 1: 峰值保持
        /// - 2: 谷值保持
        /// - 3: 峰-峰保持（P-P模式）⭐ 偏摆度测量必须使用
        /// - 4: 自动峰值保持
        /// - 5: 自动谷值保持
        /// </summary>
        /// <param name="deviceAddr">LG-1000 设备地址</param>
        /// <param name="holdMode">保持模式值（推荐使用 MT1Constants.HOLD_MODE_PP = 3）</param>
        /// <param name="cancellationToken">取消令牌</param>
        Task SetHoldModeAsync(byte deviceAddr, ushort holdMode, CancellationToken cancellationToken = default);

        /// <summary>
        /// 设置为 P-P 模式（偏摆度测量必备）⭐⭐⭐
        /// 便捷方法，等同于 SetHoldModeAsync(deviceAddr, 3)
        /// </summary>
        /// <param name="deviceAddr">LG-1000 设备地址</param>
        /// <param name="cancellationToken">取消令牌</param>
        Task SetPPModeAsync(byte deviceAddr, CancellationToken cancellationToken = default);

        #endregion
    }

    /// <summary>
    /// 连接状态变化事件参数
    /// </summary>
    public class ConnectionStateChangedEventArgs : EventArgs
    {
        /// <summary>
        /// 是否已连接
        /// </summary>
        public bool IsConnected { get; set; }

        /// <summary>
        /// 连接状态变化原因
        /// </summary>
        public ConnectionStateReason Reason { get; set; }

        /// <summary>
        /// 重连尝试次数（仅在重连时有意义）
        /// </summary>
        public int ReconnectAttempt { get; set; }

        /// <summary>
        /// 错误消息（断开或失败时）
        /// </summary>
        public string ErrorMessage { get; set; }

        /// <summary>
        /// 目标IP地址
        /// </summary>
        public string TargetIP { get; set; }

        /// <summary>
        /// 目标端口
        /// </summary>
        public int TargetPort { get; set; }
    }

    /// <summary>
    /// 连接状态变化原因
    /// </summary>
    public enum ConnectionStateReason
    {
        /// <summary>
        /// 手动连接成功
        /// </summary>
        ManualConnectSuccess,

        /// <summary>
        /// 手动连接失败
        /// </summary>
        ManualConnectFailed,

        /// <summary>
        /// 手动断开
        /// </summary>
        ManualDisconnect,

        /// <summary>
        /// 连接丢失（网络异常）
        /// </summary>
        ConnectionLost,

        /// <summary>
        /// 自动重连中
        /// </summary>
        AutoReconnecting,

        /// <summary>
        /// 自动重连成功
        /// </summary>
        AutoReconnectSuccess,

        /// <summary>
        /// 自动重连失败（达到最大次数）
        /// </summary>
        AutoReconnectFailed,

        /// <summary>
        /// 自动重连已停止
        /// </summary>
        AutoReconnectStopped
    }
}
