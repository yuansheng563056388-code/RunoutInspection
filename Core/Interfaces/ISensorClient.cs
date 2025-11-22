using System;
using System.Threading;
using System.Threading.Tasks;
using RunoutInspection.Core.Enums;

namespace RunoutInspection.Core.Interfaces
{
    // 传感器通信客户端接口
    // 封装与OW-EN2/MT1的所有ModbusTCP通信操作

    public interface ISensorClient
    {
        #region 连接管理

        // 连接到OW-EN2模块
        Task<bool> ConnectAsync(string ip, int port, CancellationToken cancellationToken = default);

        // 从指定的OW-EN2模块断开连接
        Task<bool> DisconnectAsync(string ip, int port, CancellationToken cancellationToken = default);


        // 当前是否已连接到OW-EN2模块
        bool IsConnected { get; }

        #endregion

        #region 系统级读取（OW-EN2模块）

        /// 获取已连接的MT1设备数量
        /// 对应OW-EN2模块数据编号15
        Task<int> GetConnectedDeviceCountAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// 读取OW-EN2模块错误状态
        /// 对应OW-EN2模块数据编号16
        /// </summary>
        /// <param name="cancellationToken">取消令牌</param>
        /// <returns>错误状态位标志（具体含义参考用户手册）</returns>
        Task<ushort> GetModuleErrorStatusAsync(CancellationToken cancellationToken = default);

        #endregion

        #region MT1测量值读取

        /// <summary>
        /// 读取判断值（P.V值）
        /// 对应MT1数据编号1，寄存器数2
        /// </summary>
        /// <param name="deviceAddr">MT1设备地址（通常为1）</param>
        /// <param name="cancellationToken">取消令牌</param>
        /// <returns>当前测量值（单位：mm）</returns>
        Task<double> ReadPVAsync(byte deviceAddr, CancellationToken cancellationToken = default);

        /// <summary>
        /// 读取实际值（R.V值）
        /// 对应MT1数据编号3，寄存器数2
        /// </summary>
        /// <param name="deviceAddr">MT1设备地址（通常为1）</param>
        /// <param name="cancellationToken">取消令牌</param>
        /// <returns>当前实际测量值（单位：mm）</returns>
        Task<double> ReadRVAsync(byte deviceAddr, CancellationToken cancellationToken = default);

        /// <summary>
        /// 读取运算值
        /// 对应MT1数据编号5，寄存器数2
        /// </summary>
        /// <param name="deviceAddr">MT1设备地址（通常为1）</param>
        /// <param name="cancellationToken">取消令牌</param>
        /// <returns>当前运算值（单位：mm，具体含义参考运算功能设置）</returns>
        Task<double> ReadComputedValueAsync(byte deviceAddr, CancellationToken cancellationToken = default);

        /// <summary>
        /// 读取峰值
        /// 对应MT1数据编号7，寄存器数2
        /// </summary>
        /// <param name="deviceAddr">MT1设备地址（通常为1）</param>
        /// <param name="cancellationToken">取消令牌</param>
        /// <returns>当前峰值（单位：mm）</returns>
        Task<double> ReadPeakValueAsync(byte deviceAddr, CancellationToken cancellationToken = default);

        /// <summary>
        /// 读取谷值
        /// 对应MT1数据编号9，寄存器数2
        /// </summary>
        /// <param name="deviceAddr">MT1设备地址（通常为1）</param>
        /// <param name="cancellationToken">取消令牌</param>
        /// <returns>当前谷值（单位：mm）</returns>
        Task<double> ReadValleyValueAsync(byte deviceAddr, CancellationToken cancellationToken = default);

        /// <summary>
        /// 一次读取峰值和谷值（优化性能）
        /// 对应MT1数据编号7和9，共4个寄存器
        /// </summary>
        /// <param name="deviceAddr">MT1设备地址</param>
        /// <param name="cancellationToken">取消令牌</param>
        /// <returns>峰值和谷值的元组</returns>
        Task<(double peak, double valley)> ReadPeakValleyAsync(byte deviceAddr, CancellationToken cancellationToken = default);

        #endregion

        #region MT1状态读取

        /// <summary>
        /// 读取控制输出状态
        /// 对应MT1数据编号11
        /// </summary>
        /// <param name="deviceAddr">MT1设备地址</param>
        /// <param name="cancellationToken">取消令牌</param>
        /// <returns>控制输出状态枚举（2=GO表示OK）</returns>
        Task<ControlOutputState> ReadOutputStateAsync(byte deviceAddr, CancellationToken cancellationToken = default);

        /// <summary>
        /// 读取错误状态
        /// 对应MT1数据编号12
        /// </summary>
        /// <param name="deviceAddr">MT1设备地址</param>
        /// <param name="cancellationToken">取消令牌</param>
        /// <returns>错误状态位标志（具体含义参考用户手册）</returns>
        Task<ushort> ReadErrorStatusAsync(byte deviceAddr, CancellationToken cancellationToken = default);

        #endregion

        #region MT1控制操作

        /// <summary>
        /// 清除MT1错误
        /// 对应MT1数据编号32，写入1触发
        /// </summary>
        /// <param name="deviceAddr">MT1设备地址</param>
        /// <param name="cancellationToken">取消令牌</param>
        Task ClearErrorAsync(byte deviceAddr, CancellationToken cancellationToken = default);

        /// <summary>
        /// 触发零点调整（零点偏移）
        /// 对应MT1数据编号28，写入1触发
        /// </summary>
        /// <param name="deviceAddr">MT1设备地址</param>
        /// <param name="cancellationToken">取消令牌</param>
        Task TriggerZeroDriftAsync(byte deviceAddr, CancellationToken cancellationToken = default);

        /// <summary>
        /// 复位零点调整（零点偏移复位）
        /// 对应MT1数据编号29，写入1触发
        /// </summary>
        /// <param name="deviceAddr">MT1设备地址</param>
        /// <param name="cancellationToken">取消令牌</param>
        Task ResetZeroDriftAsync(byte deviceAddr, CancellationToken cancellationToken = default);

        /// <summary>
        /// 通常复位（测量复位 / 一般复位）
        /// 对应MT1数据编号30，写入1触发
        /// </summary>
        /// <param name="deviceAddr">MT1设备地址</param>
        /// <param name="cancellationToken">取消令牌</param>
        Task TriggerResetAsync(byte deviceAddr, CancellationToken cancellationToken = default);

        /// <summary>
        /// 初始复位（恢复出厂相关初始状态，⚠️慎用）
        /// 对应MT1数据编号31，写入1触发
        /// </summary>
        /// <param name="deviceAddr">MT1设备地址</param>
        /// <param name="cancellationToken">取消令牌</param>
        Task TriggerInitialResetAsync(byte deviceAddr, CancellationToken cancellationToken = default);

        #endregion

        #region MT1模式配置

        /// <summary>
        /// 设置检测模式
        /// 对应MT1数据编号140
        /// </summary>
        /// <param name="deviceAddr">MT1设备地址</param>
        /// <param name="mode">检测模式（4=峰值至峰值）</param>
        /// <param name="cancellationToken">取消令牌</param>
        Task SetDetectionModeAsync(byte deviceAddr, DetectionMode mode, CancellationToken cancellationToken = default);

        /// <summary>
        /// 设置响应时间
        /// 对应MT1数据编号142
        /// </summary>
        /// <param name="deviceAddr">MT1设备地址</param>
        /// <param name="responseTime">响应时间枚举（具体值参考说明书）</param>
        /// <param name="cancellationToken">取消令牌</param>
        Task SetResponseTimeAsync(byte deviceAddr, ResponseTime responseTime, CancellationToken cancellationToken = default);

        #endregion
    }
}

