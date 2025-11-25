using System;
using System.IO;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;
using RunoutInspection.Core.Interfaces;
using RunoutInspection.Utils.Extensions;

namespace RunoutInspection.Communication.Modbus
{
    /// <summary>
    /// ModbusTCP 客户端
    /// 封装TCP连接管理和Modbus协议通讯
    /// 线程安全：所有公共方法都加锁保护
    /// </summary>
    public class ModbusTcpClient : IDisposable
    {
        #region 私有字段

        private TcpClient _tcpClient;
        private NetworkStream _stream;
        private ushort _transactionId = 0;
        private readonly object _lock = new object();
        private readonly ILogger _logger;

        private string _currentIp;
        private int _currentPort;
        private int _timeoutMs;

        #endregion

        #region 构造函数与释放

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="logger">日志记录器（可选）</param>
        public ModbusTcpClient(ILogger logger = null)
        {
            _logger = logger;
            _timeoutMs = ModbusConstants.DEFAULT_TIMEOUT_MS;
            _logger?.DebugFormat("ModbusTcpClient 已创建，默认超时：{0}ms", _timeoutMs);
        }

        /// <summary>
        /// 释放资源
        /// </summary>
        public void Dispose()
        {
            Disconnect();
        }

        #endregion

        #region 连接管理

        /// <summary>
        /// 当前是否已连接
        /// </summary>
        public bool IsConnected
        {
            get
            {
                lock (_lock)
                {
                    return _tcpClient != null && _tcpClient.Connected && _stream != null;
                }
            }
        }

        /// <summary>
        /// 连接到OW-EN2模块
        /// </summary>
        /// <param name="ip">IP地址</param>
        /// <param name="port">端口号（默认502）</param>
        /// <param name="timeoutMs">超时时间（毫秒）</param>
        /// <param name="cancellationToken">取消令牌</param>
        /// <returns>连接是否成功</returns>
        public async Task<bool> ConnectAsync(
            string ip,
            int port = ModbusConstants.DEFAULT_PORT,
            int timeoutMs = ModbusConstants.DEFAULT_TIMEOUT_MS,
            CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(ip))
                throw new ArgumentNullException(nameof(ip), "IP地址不能为空");

            if (port <= 0 || port > 65535)
                throw new ArgumentOutOfRangeException(nameof(port), $"端口号无效：{port}");

            try
            {
                _logger?.InfoFormat("正在连接 OW-EN2：{0}:{1}，超时={2}ms", ip, port, timeoutMs);

                lock (_lock)
                {
                    // 如果已连接到同一地址，直接返回成功
                    if (IsConnected && _currentIp == ip && _currentPort == port)
                    {
                        _logger?.DebugFormat("已连接到目标地址，无需重复连接");
                        return true;
                    }

                    // 断开现有连接
                    DisconnectInternal();

                    _currentIp = ip;
                    _currentPort = port;
                    _timeoutMs = timeoutMs;
                }

                // 创建TCP客户端
                _tcpClient = new TcpClient();

                // 设置连接超时（使用Task.WhenAny实现）
                var connectTask = _tcpClient.ConnectAsync(ip, port);
                var timeoutTask = Task.Delay(timeoutMs, cancellationToken);

                var completedTask = await Task.WhenAny(connectTask, timeoutTask);

                if (completedTask == timeoutTask)
                {
                    _logger?.WarningFormat("连接超时：{0}:{1}（超过{2}ms）", ip, port, timeoutMs);
                    Disconnect();
                    return false;
                }

                // 等待连接任务完成（可能抛出异常）
                await connectTask;

                // 获取网络流
                _stream = _tcpClient.GetStream();
                _stream.ReadTimeout = timeoutMs;
                _stream.WriteTimeout = timeoutMs;

                // 重置事务ID
                _transactionId = 0;

                _logger?.InfoFormat("✓ 连接成功：{0}:{1}", ip, port);
                return true;
            }
            catch (SocketException ex)
            {
                _logger?.ErrorFormat(ex, "TCP连接失败：{0}:{1}，错误码={2}", ip, port, ex.SocketErrorCode);
                Disconnect();
                return false;
            }
            catch (OperationCanceledException)
            {
                _logger?.WarningFormat("连接操作已取消：{0}:{1}", ip, port);
                Disconnect();
                return false;
            }
            catch (Exception ex)
            {
                _logger?.ErrorFormat(ex, "连接失败：{0}:{1}，异常={2}", ip, port, ex.Message);
                Disconnect();
                return false;
            }
        }

        /// <summary>
        /// 断开连接
        /// </summary>
        public void Disconnect()
        {
            lock (_lock)
            {
                DisconnectInternal();
            }
        }

        /// <summary>
        /// 断开连接（内部方法，不加锁）
        /// </summary>
        private void DisconnectInternal()
        {
            try
            {
                if (_stream != null)
                {
                    _stream.Close();
                    _stream.Dispose();
                    _stream = null;
                    _logger?.DebugFormat("网络流已关闭");
                }

                if (_tcpClient != null)
                {
                    _tcpClient.Close();
                    _tcpClient.Dispose();
                    _tcpClient = null;
                    _logger?.InfoFormat("✓ 已断开连接：{0}:{1}", _currentIp, _currentPort);
                }
            }
            catch (Exception ex)
            {
                _logger?.WarningFormat("断开连接时出现异常：{0}", ex.Message);
            }
        }

        #endregion

        #region Modbus 读操作

        /// <summary>
        /// 读取保持寄存器（功能码0x03）
        /// 注意：此方法虽然返回Task，但内部操作是同步的（使用同步NetworkStream方法）
        /// 方法返回已完成的Task，主要用于接口兼容性和调用侧的异步写法一致
        /// </summary>
        /// <param name="unitId">从站地址</param>
        /// <param name="startAddress">起始寄存器地址</param>
        /// <param name="quantity">读取寄存器数量</param>
        /// <param name="cancellationToken">取消令牌</param>
        /// <returns>寄存器值数组</returns>
        /// <exception cref="InvalidOperationException">未连接</exception>
        /// <exception cref="ModbusException">Modbus协议错误</exception>
        /// <exception cref="TimeoutException">读取超时</exception>
        public Task<ushort[]> ReadHoldingRegistersAsync(
            byte unitId,
            ushort startAddress,
            ushort quantity,
            CancellationToken cancellationToken = default)
        {
            // 验证连接
            if (!IsConnected)
                return Task.FromException<ushort[]>(
                    new InvalidOperationException("未连接到设备，请先调用ConnectAsync"));

            try
            {
                lock (_lock)
                {
                    // 生成新的事务ID
                    ushort currentTransactionId = ++_transactionId;

                    _logger?.DebugFormat("→ 读取寄存器：地址=0x{0:X4}，数量={1}，TxID={2}",
                        startAddress, quantity, currentTransactionId);

                    // 构建请求帧
                    byte[] request = ModbusTcpFrame.BuildReadRequest(
                        currentTransactionId, unitId, startAddress, quantity);

                    _logger?.DebugFormat("  发送：{0}", ModbusTcpFrame.FormatFrame(request));

                    // 发送请求
                    _stream.Write(request, 0, request.Length);
                    _stream.Flush();

                    // 接收响应（先读取MBAP Header，确定总长度）
                    byte[] header = new byte[ModbusConstants.MBAP_HEADER_LENGTH];
                    int headerBytesRead = ReadExactly(_stream, header, 0, header.Length);

                    if (headerBytesRead != header.Length)
                    {
                        throw new ModbusException($"MBAP Header接收不完整：期望{header.Length}字节，实际{headerBytesRead}字节");
                    }

                    // 解析长度字段
                    ushort length = (ushort)((header[4] << 8) | header[5]);
                    int pduLength = length - 1;  // 长度包含Unit ID(1字节) + PDU

                    // 读取剩余数据（Unit ID + PDU）
                    byte[] pdu = new byte[length];
                    int pduBytesRead = ReadExactly(_stream, pdu, 0, pdu.Length);

                    if (pduBytesRead != pdu.Length)
                    {
                        throw new ModbusException($"PDU接收不完整：期望{pdu.Length}字节，实际{pduBytesRead}字节");
                    }

                    // 组合完整响应
                    byte[] response = new byte[header.Length + pdu.Length];
                    Array.Copy(header, 0, response, 0, header.Length);
                    Array.Copy(pdu, 0, response, header.Length, pdu.Length);

                    _logger?.DebugFormat("← 接收：{0}", ModbusTcpFrame.FormatFrame(response));

                    // 解析响应
                    ushort[] registers = ModbusTcpFrame.ParseReadResponse(response, currentTransactionId);

                    _logger?.InfoFormat("✓ 读取成功：地址=0x{0:X4}，数量={1}，值={2}",
                        startAddress, quantity, FormatRegisters(registers));

                    return Task.FromResult(registers);
                }
            }
            catch (ModbusException ex)
            {
                _logger?.ErrorFormat(ex, "Modbus协议错误：{0}", ex.Message);
                return Task.FromException<ushort[]>(ex);
            }
            catch (IOException ex)
            {
                _logger?.ErrorFormat(ex, "网络IO错误：{0}", ex.Message);
                Disconnect();  // 网络错误，断开连接
                return Task.FromException<ushort[]>(new ModbusException("网络读取失败", ex));
            }
            catch (SocketException ex)
            {
                _logger?.ErrorFormat(ex, "Socket错误：{0}", ex.Message);
                Disconnect();
                return Task.FromException<ushort[]>(new ModbusException("Socket通讯失败", ex));
            }
            catch (Exception ex)
            {
                _logger?.ErrorFormat(ex, "读取寄存器失败：{0}", ex.Message);
                return Task.FromException<ushort[]>(new ModbusException($"读取失败：{ex.Message}", ex));
            }
        }

        #endregion

        #region Modbus 写操作

        /// <summary>
        /// 写入单个寄存器（功能码0x06）
        /// </summary>
        /// <param name="unitId">从站地址</param>
        /// <param name="registerAddress">寄存器地址</param>
        /// <param name="value">写入的值</param>
        /// <param name="cancellationToken">取消令牌</param>
        /// <exception cref="InvalidOperationException">未连接</exception>
        /// <exception cref="ModbusException">Modbus协议错误</exception>
        public async Task WriteSingleRegisterAsync(
            byte unitId,
            ushort registerAddress,
            ushort value,
            CancellationToken cancellationToken = default)
        {
            // 验证连接
            if (!IsConnected)
                throw new InvalidOperationException("未连接到设备，请先调用ConnectAsync");

            lock (_lock)
            {
                try
                {
                    ushort currentTransactionId = ++_transactionId;

                    _logger?.DebugFormat("→ 写入寄存器：地址=0x{0:X4}，值=0x{1:X4}，TxID={2}",
                        registerAddress, value, currentTransactionId);

                    // 构建请求帧
                    byte[] request = ModbusTcpFrame.BuildWriteSingleRequest(
                        currentTransactionId, unitId, registerAddress, value);

                    _logger?.DebugFormat("  发送：{0}", ModbusTcpFrame.FormatFrame(request));

                    // 发送请求
                    _stream.Write(request, 0, request.Length);
                    _stream.Flush();

                    // 接收响应（写单个寄存器的响应固定12字节）
                    byte[] response = new byte[ModbusConstants.WRITE_SINGLE_REQUEST_LENGTH];
                    int bytesRead = ReadExactly(_stream, response, 0, response.Length);

                    if (bytesRead != response.Length)
                    {
                        throw new ModbusException($"响应接收不完整：期望{response.Length}字节，实际{bytesRead}字节");
                    }

                    _logger?.DebugFormat("← 接收：{0}", ModbusTcpFrame.FormatFrame(response));

                    // 解析响应
                    ModbusTcpFrame.ParseWriteSingleResponse(
                        response, currentTransactionId, registerAddress, value);

                    _logger?.InfoFormat("✓ 写入成功：地址=0x{0:X4}，值=0x{1:X4}", registerAddress, value);
                }
                catch (ModbusException)
                {
                    throw;
                }
                catch (IOException ex)
                {
                    _logger?.ErrorFormat(ex, "网络IO错误：{0}", ex.Message);
                    Disconnect();
                    throw new ModbusException("网络写入失败", ex);
                }
                catch (SocketException ex)
                {
                    _logger?.ErrorFormat(ex, "Socket错误：{0}", ex.Message);
                    Disconnect();
                    throw new ModbusException("Socket通讯失败", ex);
                }
                catch (Exception ex)
                {
                    _logger?.ErrorFormat(ex, "写入寄存器失败：{0}", ex.Message);
                    throw new ModbusException($"写入失败：{ex.Message}", ex);
                }
            }

            // 让异步方法编译通过
            await Task.CompletedTask;
        }

        #endregion

        #region 辅助方法

        /// <summary>
        /// 精确读取指定字节数（阻塞直到读满或出错）
        /// 解决NetworkStream.Read可能返回少于请求字节数的问题
        /// </summary>
        private int ReadExactly(NetworkStream stream, byte[] buffer, int offset, int count)
        {
            int totalRead = 0;
            while (totalRead < count)
            {
                int bytesRead = stream.Read(buffer, offset + totalRead, count - totalRead);
                if (bytesRead == 0)
                {
                    // 连接已关闭
                    throw new IOException("连接已关闭，无法继续读取");
                }
                totalRead += bytesRead;
            }
            return totalRead;
        }

        /// <summary>
        /// 格式化寄存器数组（用于日志）
        /// </summary>
        private string FormatRegisters(ushort[] registers)
        {
            if (registers == null || registers.Length == 0)
                return "[]";

            if (registers.Length <= 4)
            {
                return $"[{string.Join(", ", Array.ConvertAll(registers, r => $"0x{r:X4}"))}]";
            }
            else
            {
                return $"[0x{registers[0]:X4}, 0x{registers[1]:X4}, ... ({registers.Length} 个)]";
            }
        }

        #endregion
    }
}
