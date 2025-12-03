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
                    _logger?.DebugFormat("[发送前] Stream状态: CanWrite={0}, CanRead={1}, DataAvailable={2}",
                        _stream?.CanWrite ?? false, _stream?.CanRead ?? false, _stream?.DataAvailable ?? false);
                    
                    _stream.Write(request, 0, request.Length);
                    _stream.Flush();
                    
                    _logger?.DebugFormat("[发送后] Write+Flush完成, 准备读取响应...");

                    // 接收响应（先读取MBAP Header，确定总长度）
                    byte[] header = new byte[ModbusConstants.MBAP_HEADER_LENGTH];
                    
                    _logger?.DebugFormat("[读取Header前] 期望读取{0}字节MBAP头, Stream.DataAvailable={1}",
                        header.Length, _stream?.DataAvailable ?? false);
                    
                    int headerBytesRead = ReadExactly(_stream, header, 0, header.Length);

                    if (headerBytesRead != header.Length)
                    {
                        throw new ModbusException($"MBAP Header接收不完整：期望{header.Length}字节，实际{headerBytesRead}字节");
                    }

                    // 解析长度字段（Length = UnitID(1) + PDU长度）
                    ushort length = (ushort)((header[4] << 8) | header[5]);
                    int remainingLength = length - 1; // Unit ID 已包含在 header 中

                    if (remainingLength <= 0)
                    {
                        throw new ModbusException($"Length字段无效：{length}");
                    }

                    _logger?.DebugFormat("[读取PDU前] Length字段={0}，实际需再读取={1}字节", length, remainingLength);

                    // 读取剩余数据（Function + ByteCount + Data...）
                    byte[] pdu = new byte[remainingLength];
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

                    // ========== 两步读取策略（支持异常响应） ==========
                    
                    // 第一步：读取 MBAP 头（7字节）获取 Length 字段
                    byte[] mbapHeader = new byte[ModbusConstants.MBAP_HEADER_LENGTH];
                    int headerRead = ReadExactly(_stream, mbapHeader, 0, ModbusConstants.MBAP_HEADER_LENGTH);

                    if (headerRead != ModbusConstants.MBAP_HEADER_LENGTH)
                    {
                        throw new ModbusException($"MBAP头接收不完整：期望{ModbusConstants.MBAP_HEADER_LENGTH}字节，实际{headerRead}字节");
                    }

                    // 从 MBAP 头解析 Length 字段（字节4-5，大端序）
                    // Length = Unit ID (1字节) + PDU 长度
                    ushort length = (ushort)((mbapHeader[4] << 8) | mbapHeader[5]);
                    
                    // 第二步：读取剩余数据（Length - 1 字节的 Unit ID 已包含在后续 PDU 中）
                    // 实际需要读取的是 Length 字节（包括 Unit ID）
                    // 但 MBAP 头中 Unit ID 还未读，所以需要读取 length 字节
                    // 注意：MBAP Header 是 7 字节，其中 Unit ID 算在 Length 里
                    // 所以 MBAP Header 实际只有 6 字节，第 7 字节（Unit ID）算在 Length 里
                    // 但我们已经读了完整的 7 字节 MBAP，所以只需读取 (length - 1) 字节的 PDU
                    int pduLength = length - 1;  // 减去 Unit ID 的 1 字节
                    
                    if (pduLength <= 0 || pduLength > 256)
                    {
                        throw new ModbusException($"PDU长度异常：{pduLength}字节");
                    }

                    byte[] pduData = new byte[pduLength];
                    int pduRead = ReadExactly(_stream, pduData, 0, pduLength);

                    if (pduRead != pduLength)
                    {
                        throw new ModbusException($"PDU数据接收不完整：期望{pduLength}字节，实际{pduRead}字节");
                    }

                    // 组装完整响应帧
                    byte[] response = new byte[ModbusConstants.MBAP_HEADER_LENGTH + pduLength];
                    Array.Copy(mbapHeader, 0, response, 0, ModbusConstants.MBAP_HEADER_LENGTH);
                    Array.Copy(pduData, 0, response, ModbusConstants.MBAP_HEADER_LENGTH, pduLength);

                    _logger?.DebugFormat("← 接收：{0}", ModbusTcpFrame.FormatFrame(response));

                    // 检查是否为异常响应（功能码 >= 0x80）
                    byte functionCode = pduData[0];
                    if (ModbusConstants.IsExceptionResponse(functionCode))
                    {
                        byte exceptionCode = pduData.Length > 1 ? pduData[1] : (byte)0;
                        string description = ModbusConstants.GetExceptionDescription(exceptionCode);
                        _logger?.ErrorFormat("Modbus异常响应：功能码=0x{0:X2}，异常码=0x{1:X2}，描述={2}",
                            functionCode, exceptionCode, description);
                        throw new ModbusException($"设备返回异常：{description}（异常码：0x{exceptionCode:X2}）");
                    }

                    // 解析正常响应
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
            // 【调试日志】记录读取开始
            int threadId = System.Threading.Thread.CurrentThread.ManagedThreadId;
            _logger?.DebugFormat("[ReadExactly] 开始读取: 期望={0}字节, 超时={1}ms, 线程ID={2}, Stream.CanRead={3}, DataAvailable={4}",
                count, 
                stream?.ReadTimeout ?? -1, 
                threadId,
                stream?.CanRead ?? false,
                stream?.DataAvailable ?? false);

            int totalRead = 0;
            int loopCount = 0;
            
            while (totalRead < count)
            {
                loopCount++;
                int remaining = count - totalRead;
                
                _logger?.DebugFormat("[ReadExactly] 循环#{0}: 已读={1}, 剩余={2}, DataAvailable={3}",
                    loopCount, totalRead, remaining, stream?.DataAvailable ?? false);
                
                int bytesRead = 0;
                try
                {
                    bytesRead = stream.Read(buffer, offset + totalRead, remaining);
                    
                    _logger?.DebugFormat("[ReadExactly] 循环#{0}: Read返回={1}字节",
                        loopCount, bytesRead);
                }
                catch (Exception ex)
                {
                    _logger?.ErrorFormat("[ReadExactly] 循环#{0}: Read异常! 类型={1}, 消息={2}",
                        loopCount, ex.GetType().Name, ex.Message);
                    throw;
                }
                
                if (bytesRead == 0)
                {
                    // 连接已关闭
                    _logger?.ErrorFormat("[ReadExactly] 连接已关闭! 已读={0}/{1}字节, 循环次数={2}",
                        totalRead, count, loopCount);
                    throw new IOException("连接已关闭，无法继续读取");
                }
                
                totalRead += bytesRead;
            }
            
            _logger?.DebugFormat("[ReadExactly] 读取完成: 总共={0}字节, 循环次数={1}, 线程ID={2}",
                totalRead, loopCount, threadId);
            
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
