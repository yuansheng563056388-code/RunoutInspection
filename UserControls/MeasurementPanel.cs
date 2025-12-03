using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using RunoutInspection.Core.Entities;
using RunoutInspection.Core.Enums;
using RunoutInspection.Core.Interfaces;
using RunoutInspection.Services.Measurement;

namespace RunoutInspection.UserControls
{
    /// <summary>
    /// 实时测量面板
    /// </summary>
    public partial class MeasurementPanel : UserControl
    {
        #region 字段

        private readonly RunoutMeasurementService _measurementService;
        private readonly IBitSpecRepository _bitSpecRepo;
        private readonly IMeasurementRepository _measurementRepo;
        private readonly ISensorClient _sensorClient;
        private readonly DeviceConfig _deviceConfig;
        private readonly ILogger _logger;

        private List<ScrewBitSpec> _bitSpecs;  // 规格列表
        private ScrewBitSpec _currentSpec;     // 当前选中的规格
        private RunoutMeasurement _lastMeasurement;  // 最后一次测量结果
        private CancellationTokenSource _cts;  // 面板级取消令牌（用于后台任务）
        private CancellationTokenSource _measurementCts;  // 测量专用取消令牌

        #endregion

        #region 构造函数

        /// <summary>
        /// 构造函数 - 依赖注入
        /// </summary>
        public MeasurementPanel(
            RunoutMeasurementService measurementService,
            IBitSpecRepository bitSpecRepo,
            IMeasurementRepository measurementRepo,
            ISensorClient sensorClient,
            DeviceConfig deviceConfig,
            ILogger logger)
        {
            _measurementService = measurementService ?? throw new ArgumentNullException(nameof(measurementService));
            _bitSpecRepo = bitSpecRepo ?? throw new ArgumentNullException(nameof(bitSpecRepo));
            _measurementRepo = measurementRepo ?? throw new ArgumentNullException(nameof(measurementRepo));
            _sensorClient = sensorClient ?? throw new ArgumentNullException(nameof(sensorClient));
            _deviceConfig = deviceConfig ?? throw new ArgumentNullException(nameof(deviceConfig));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));

            _cts = new CancellationTokenSource();

            InitializeComponent();

            // 手动绑定规格选择事件（使用 lambda 避免委托签名问题）
            selectBitSpec.SelectedIndexChanged += (s, e) => UpdateSelectedSpec(selectBitSpec.SelectedIndex);

            // 订阅测量服务事件
            _measurementService.StateChanged += OnMeasurementStateChanged;
            _measurementService.MeasurementCompleted += OnMeasurementCompleted;
        }

        #endregion

        #region 窗体事件

        private async void MeasurementPanel_Load(object sender, EventArgs e)
        {
            try
            {
                _logger.Info("测量面板加载中...");

                // 加载批头规格列表
                await LoadBitSpecsAsync();

                // 启动后台任务：定期更新连接状态
                _ = Task.Run(() => UpdateConnectionStatusAsync(_cts.Token));

                _logger.Info("测量面板加载完成");
            }
            catch (Exception ex)
            {
                _logger.Error("测量面板加载失败", ex);
                ShowError($"面板加载失败：{ex.Message}");
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                // 取消订阅测量服务事件（控件自身的事件会在控件销毁时自动清理）
                _measurementService.StateChanged -= OnMeasurementStateChanged;
                _measurementService.MeasurementCompleted -= OnMeasurementCompleted;

                // 取消后台任务
                _cts?.Cancel();
                _cts?.Dispose();

                // 取消测量任务
                _measurementCts?.Cancel();
                _measurementCts?.Dispose();

                if (components != null)
                {
                    components.Dispose();
                }
            }
            base.Dispose(disposing);
        }

        #endregion

        #region 加载数据

        /// <summary>
        /// 加载批头规格列表
        /// </summary>
        private async Task LoadBitSpecsAsync()
        {
            try
            {
                _bitSpecs = await _bitSpecRepo.GetAllAsync();

                // 只显示启用的规格
                var activeSpecs = _bitSpecs.Where(s => s.IsActive).ToList();

                if (activeSpecs.Count == 0)
                {
                    ShowWarning("没有可用的批头规格，请先在规格管理中添加");
                    return;
                }

                // 填充下拉框
                selectBitSpec.Items.Clear();
                foreach (var spec in activeSpecs)
                {
                    // 使用字符串作为 Items 项，Tag 存储在别处
                    selectBitSpec.Items.Add(spec.Name);
                }

                // 默认选择第一个
                if (selectBitSpec.Items.Count > 0)
                {
                    selectBitSpec.SelectedIndex = 0;
                    // 手动触发选择逻辑
                    UpdateSelectedSpec(0);
                }

                _logger.Info($"已加载 {activeSpecs.Count} 个批头规格");
            }
            catch (Exception ex)
            {
                _logger.Error("加载规格列表失败", ex);
                ShowError($"加载规格失败：{ex.Message}");
            }
        }

        /// <summary>
        /// 更新选中的规格
        /// </summary>
        private void UpdateSelectedSpec(int index)
        {
            if (_bitSpecs == null || index < 0)
                return;

            var activeSpecs = _bitSpecs.Where(s => s.IsActive).ToList();
            if (index < activeSpecs.Count)
            {
                _currentSpec = activeSpecs[index];

                // 更新允差范围显示
                lblToleranceRange.Text = $"允差范围：{_currentSpec.RunoutMin:F4} ~ {_currentSpec.RunoutMax:F4} mm";
                lblResultRange.Text = $"允差范围：{_currentSpec.RunoutMin:F4} ~ {_currentSpec.RunoutMax:F4} mm";

                _logger.Info($"选择规格：{_currentSpec.Name}");
            }
        }

        #endregion

        #region UI 事件处理

        /// <summary>
        /// 连接传感器
        /// </summary>
        private async void btnConnect_Click(object sender, EventArgs e)
        {
            try
            {
                btnConnect.Enabled = false;
                btnConnect.Text = "连接中...";

                bool success = await _sensorClient.ConnectAsync(
                    _deviceConfig.IP,
                    _deviceConfig.Port,
                    _deviceConfig.ReadTimeout,  // 使用配置中的超时值
                    _cts.Token
                );

                if (success)
                {
                    _logger.Info($"传感器连接成功：{_deviceConfig.IP}:{_deviceConfig.Port}");
                    ShowSuccess("传感器连接成功");
                    btnStartMeasure.Enabled = true;
                }
                else
                {
                    _logger.Warning("传感器连接失败");
                    ShowError("传感器连接失败，请检查网络和设备");
                }
            }
            catch (Exception ex)
            {
                _logger.Error("连接传感器时出错", ex);
                ShowError($"连接失败：{ex.Message}");
            }
            finally
            {
                btnConnect.Enabled = true;
                btnConnect.Text = "连接传感器";
            }
        }

        /// <summary>
        /// 开始测量
        /// </summary>
        private async void btnStartMeasure_Click(object sender, EventArgs e)
        {
            try
            {
                // 检查是否选择规格
                if (_currentSpec == null)
                {
                    ShowWarning("请先选择批头规格");
                    return;
                }

                // 检查传感器连接
                if (!_sensorClient.IsConnected)
                {
                    ShowWarning("传感器未连接，请先连接传感器");
                    return;
                }

                // 禁用按钮，防止重复点击
                btnStartMeasure.Enabled = false;
                btnStopMeasure.Enabled = true;

                _logger.Info($"开始测量，规格：{_currentSpec.Name}");

                // 为本次测量创建专用的取消令牌
                _measurementCts?.Dispose();
                _measurementCts = new CancellationTokenSource();

                // 调用测量服务
                var result = await _measurementService.StartMeasurementAsync(
                    _currentSpec.Id,
                    _measurementCts.Token
                );

                // 测量完成后的处理在 OnMeasurementCompleted 事件中
            }
            catch (OperationCanceledException)
            {
                // 用户主动取消测量
                _logger.Info("用户取消测量");
                ShowInfo("测量已取消");
                btnStartMeasure.Enabled = _sensorClient.IsConnected;
                btnStopMeasure.Enabled = false;
            }
            catch (Exception ex)
            {
                _logger.Error("开始测量失败", ex);
                ShowError($"测量失败：{ex.Message}");
                btnStartMeasure.Enabled = true;
                btnStopMeasure.Enabled = false;
            }
        }

        /// <summary>
        /// 停止测量
        /// </summary>
        private void btnStopMeasure_Click(object sender, EventArgs e)
        {
            try
            {
                _logger.Info("用户请求停止测量");

                // 取消当前测量
                if (_measurementCts != null && !_measurementCts.IsCancellationRequested)
                {
                    _measurementCts.Cancel();
                    _logger.Info("已发送取消信号");
                }

                // 更新按钮状态
                btnStopMeasure.Enabled = false;
            }
            catch (Exception ex)
            {
                _logger.Error("停止测量失败", ex);
                ShowError($"停止测量失败：{ex.Message}");
            }
        }

        /// <summary>
        /// 保存数据
        /// </summary>
        private async void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (_lastMeasurement == null)
                {
                    ShowWarning("没有可保存的测量数据");
                    return;
                }

                btnSave.Enabled = false;

                // 保存到数据库
                await _measurementRepo.AddAsync(_lastMeasurement);

                _logger.Info($"手动保存测量记录成功，ID={_lastMeasurement.Id}");
                ShowSuccess("数据保存成功");

                btnSave.Enabled = false;  // 保存后禁用
                btnExport.Enabled = true; // 启用导出
            }
            catch (Exception ex)
            {
                _logger.Error("保存数据失败", ex);
                ShowError($"保存失败：{ex.Message}");
                btnSave.Enabled = true;
            }
        }

        /// <summary>
        /// 清除显示
        /// </summary>
        private void btnClear_Click(object sender, EventArgs e)
        {
            try
            {
                lblMaxValue.Text = "0.0000 mm";
                lblMinValue.Text = "0.0000 mm";
                lblRunoutValue.Text = "0.0000 mm";
                lblResultText.Text = "－－－";
                lblResultText.ForeColor = Color.Gray;

                _lastMeasurement = null;
                btnSave.Enabled = false;
                btnExport.Enabled = false;
                btnStartMeasure.Enabled = _sensorClient.IsConnected;

                _logger.Info("清除测量显示");
            }
            catch (Exception ex)
            {
                _logger.Error("清除显示失败", ex);
            }
        }

        /// <summary>
        /// 导出 CSV
        /// </summary>
        private void btnExport_Click(object sender, EventArgs e)
        {
            try
            {
                if (_lastMeasurement == null)
                {
                    ShowWarning("没有可导出的测量数据");
                    return;
                }

                // 弹出保存对话框
                using (var dialog = new SaveFileDialog())
                {
                    dialog.Filter = "CSV 文件|*.csv";
                    dialog.FileName = $"测量记录_{DateTime.Now:yyyyMMdd_HHmmss}.csv";

                    if (dialog.ShowDialog() == DialogResult.OK)
                    {
                        btnExport.Enabled = false;

                        ExportToCsv(dialog.FileName, _lastMeasurement);

                        _logger.Info($"导出 CSV 成功：{dialog.FileName}");
                        ShowSuccess("数据导出成功");

                        btnExport.Enabled = true;
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.Error("导出 CSV 失败", ex);
                ShowError($"导出失败：{ex.Message}");
                btnExport.Enabled = true;
            }
        }

        #endregion

        #region 测量服务事件响应

        /// <summary>
        /// 测量状态改变
        /// </summary>
        private void OnMeasurementStateChanged(object sender, MeasurementStateChangedEventArgs e)
        {
            this.InvokeIfRequired(() =>
            {
                switch (e.NewState)
                {
                    case MeasurementState.Preparing:
                        btnStartMeasure.Text = "准备中...";
                        break;
                    case MeasurementState.Measuring:
                        btnStartMeasure.Text = "测量中...";
                        break;
                    case MeasurementState.Completed:
                    case MeasurementState.Aborted:
                    case MeasurementState.Idle:
                        btnStartMeasure.Text = "开始测量";
                        btnStartMeasure.Enabled = _sensorClient.IsConnected;
                        btnStopMeasure.Enabled = false;
                        break;
                }
            });
        }

        /// <summary>
        /// 测量完成
        /// </summary>
        private void OnMeasurementCompleted(object sender, MeasurementCompletedEventArgs e)
        {
            this.InvokeIfRequired(() =>
            {
                if (!e.Success || e.Result == null)
                {
                    // 测量失败
                    ShowError($"测量失败：{e.ErrorMessage}");
                    btnStartMeasure.Enabled = true;
                    btnStopMeasure.Enabled = false;
                    return;
                }

                // 测量成功，更新显示
                _lastMeasurement = e.Result;

                //lblMaxValue.Text = $"{e.Result.PeakValue:F4} mm";
                //lblMinValue.Text = $"{e.Result.ValleyValue:F4} mm";
                lblRunoutValue.Text = $"{e.Result.RunoutValue:F4} mm";

                // 更新判定结果
                if (e.Result.Result == MeasurementResult.OK)
                {
                    lblResultText.Text = "✓ OK";
                    lblResultText.ForeColor = Color.FromArgb(82, 196, 26);  // 绿色
                    ShowSuccess($"测量 OK：偏摆度 {e.Result.RunoutValue:F4} mm");
                }
                else
                {
                    lblResultText.Text = "✗ NG";
                    lblResultText.ForeColor = Color.FromArgb(245, 34, 45);  // 红色
                    ShowError($"测量 NG：偏摆度 {e.Result.RunoutValue:F4} mm 超出允差范围");
                }

                // 启用保存和导出按钮
                if (e.SavedToDatabase)
                {
                    btnSave.Enabled = false;  // 已自动保存，无需手动保存
                    btnExport.Enabled = true;
                }
                else
                {
                    btnSave.Enabled = true;   // 未保存，允许手动保存
                    btnExport.Enabled = false;
                }

                _logger.Info($"测量完成并更新显示，结果：{e.Result.Result}");
            });
        }

        #endregion

        #region 后台任务

        /// <summary>
        /// 定期更新连接状态
        /// </summary>
        private async Task UpdateConnectionStatusAsync(CancellationToken ct)
        {
            while (!ct.IsCancellationRequested)
            {
                try
                {
                    bool isConnected = _sensorClient.IsConnected;

                    this.InvokeIfRequired(() =>
                    {
                        if (isConnected)
                        {
                            lblConnectionStatus.Text = "状态：● 已连接";
                            lblConnectionStatus.ForeColor = Color.FromArgb(82, 196, 26);
                            btnStartMeasure.Enabled = (_currentSpec != null);
                        }
                        else
                        {
                            lblConnectionStatus.Text = "状态：○ 未连接";
                            lblConnectionStatus.ForeColor = Color.FromArgb(245, 34, 45);
                            btnStartMeasure.Enabled = false;
                        }
                    });

                    await Task.Delay(2000, ct);
                }
                catch (OperationCanceledException)
                {
                    break;
                }
                catch (Exception ex)
                {
                    _logger.Warning($"更新连接状态失败: {ex.Message}");
                }
            }
        }

        #endregion

        #region 辅助方法

        /// <summary>
        /// 导出单条记录到 CSV（同步方法，兼容 .NET Framework 4.8）
        /// </summary>
        private void ExportToCsv(string filePath, RunoutMeasurement measurement)
        {
            var csv = new StringBuilder();

            // CSV 表头
            csv.AppendLine("测量时间,规格名称,峰值(mm),谷值(mm),偏摆度(mm),允差下限(mm),允差上限(mm),判定结果,备注");

            // CSV 数据行
            csv.AppendLine($"{measurement.MeasureTime:yyyy-MM-dd HH:mm:ss}," +
                           $"{measurement.BitSpecName}," +
                           //$"{measurement.PeakValue:F4}," +
                           //$"{measurement.ValleyValue:F4}," +
                           $"{measurement.RunoutValue:F4}," +
                           $"{measurement.RunoutMin:F4}," +
                           $"{measurement.RunoutMax:F4}," +
                           $"{measurement.ResultText}," +
                           $"{measurement.Remark}");

            // 使用同步方法（.NET Framework 4.8 兼容）
            File.WriteAllText(filePath, csv.ToString(), Encoding.UTF8);
        }

        /// <summary>
        /// 获取父窗体
        /// </summary>
        private Form GetParentForm()
        {
            Control parent = this.Parent;
            while (parent != null)
            {
                if (parent is Form form)
                    return form;
                parent = parent.Parent;
            }
            return null;
        }

        /// <summary>
        /// 显示成功消息
        /// </summary>
        private void ShowSuccess(string message)
        {
            var form = GetParentForm();
            if (form != null)
            {
                AntdUI.Message.success(form, message);
            }
            else
            {
                MessageBox.Show(message, "成功", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        /// <summary>
        /// 显示错误消息
        /// </summary>
        private void ShowError(string message)
        {
            var form = GetParentForm();
            if (form != null)
            {
                AntdUI.Message.error(form, message);
            }
            else
            {
                MessageBox.Show(message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// 显示警告消息
        /// </summary>
        private void ShowWarning(string message)
        {
            var form = GetParentForm();
            if (form != null)
            {
                AntdUI.Message.warn(form, message);
            }
            else
            {
                MessageBox.Show(message, "警告", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        /// <summary>
        /// 显示信息消息
        /// </summary>
        private void ShowInfo(string message)
        {
            var form = GetParentForm();
            if (form != null)
            {
                AntdUI.Message.info(form, message);
            }
            else
            {
                MessageBox.Show(message, "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        #endregion

        # region 测试读取基础数据
        /// 测试读取基础数据（验证通讯）
        //    private async void btnTestRead_Click(object sender, EventArgs e)
        //    {
        //        try
        //        {
        //            // 检查连接
        //            if (!_sensorClient.IsConnected)
        //            {
        //                ShowWarning("传感器未连接，请先连接传感器");
        //                return;
        //            }

        //            _logger.Info("=== 开始测试读取基础数据 ===");
        //            ShowInfo("开始测试读取...");

        //            // 设备地址（从配置读取）
        //            byte deviceAddr = (byte)_deviceConfig.MT1DeviceAddress;

        //            // ========== 测试1：读取 P.V（数据编号1，最基础的测量值） ==========
        //            _logger.Info("测试1：读取 P.V（数据编号1）...");
        //            try
        //            {
        //                double pv = await _sensorClient.ReadPVAsync(deviceAddr, _cts.Token);
        //                _logger.Info($"✓ P.V = {pv:F4} mm");
        //            }
        //            catch (Exception ex)
        //            {
        //                _logger.Error($"✗ 读取 P.V 失败：{ex.Message}", ex);
        //                ShowError($"读取 P.V 失败：{ex.Message}");
        //                return;  // P.V 都读不到，后续就不用测试了
        //            }

        //            await Task.Delay(200);  // 给设备喘息时间

        //            // ========== 测试2：读取控制输出状态（数据编号11） ==========
        //            _logger.Info("测试2：读取控制输出状态（数据编号11）...");
        //            try
        //            {
        //                var outputState = await _sensorClient.ReadOutputStateAsync(deviceAddr, _cts.Token);
        //                _logger.Info($"✓ 控制输出状态 = {outputState} ({(int)outputState})");

        //                string outputDesc;
        //                switch (outputState)
        //                {
        //                    case ControlOutputState.AllOff:
        //                        outputDesc = "所有输出关闭";
        //                        break;
        //                    case ControlOutputState.HighOn:
        //                        outputDesc = "HIGH输出";
        //                        break;
        //                    case ControlOutputState.GoOn:
        //                        outputDesc = "GO输出（OK）";
        //                        break;
        //                    case ControlOutputState.LowOn:
        //                        outputDesc = "LOW输出";
        //                        break;
        //                    case ControlOutputState.ErrorOn:
        //                        outputDesc = "错误输出";
        //                        break;
        //                    case ControlOutputState.HhOn:
        //                        outputDesc = "HH输出";
        //                        break;
        //                    case ControlOutputState.LlOn:
        //                        outputDesc = "LL输出";
        //                        break;
        //                    default:
        //                        outputDesc = "未知状态";
        //                        break;
        //                }
        //                _logger.Info($"  含义：{outputDesc}");
        //            }
        //            catch (Exception ex)
        //            {
        //                _logger.Error($"✗ 读取控制输出失败：{ex.Message}", ex);
        //            }

        //            await Task.Delay(200);

        //            // ========== 测试3：读取错误状态（数据编号12） ==========
        //            _logger.Info("测试3：读取错误状态（数据编号12）...");
        //            try
        //            {
        //                ushort errorStatus = await _sensorClient.ReadErrorStatusAsync(deviceAddr, _cts.Token);
        //                _logger.Info($"✓ 错误状态 = 0x{errorStatus:X4} ({errorStatus})");

        //                if (errorStatus == 0)
        //                {
        //                    _logger.Info("  ✓ 无错误");
        //                }
        //                else
        //                {
        //                    _logger.Warning("  ⚠ 检测到错误，错误位：");
        //                    // 解析错误位
        //                    if ((errorStatus & 0x0001) != 0) _logger.Warning("    - bit0: 过流错误（ErC）");
        //                    if ((errorStatus & 0x0002) != 0) _logger.Warning("    - bit1: 传感器头错误（ErH）");
        //                    if ((errorStatus & 0x0004) != 0) _logger.Warning("    - bit2: 头系统错误（ErH.sys）");
        //                    if ((errorStatus & 0x0008) != 0) _logger.Warning("    - bit3: EEPROM错误（ErE）");
        //                    if ((errorStatus & 0x0010) != 0) _logger.Warning("    - bit4: 堵塞检测错误（Er.chk）");
        //                    if ((errorStatus & 0x0020) != 0) _logger.Warning("    - bit5: 自定时延时错误（Er.dLY）");
        //                    if ((errorStatus & 0x0040) != 0) _logger.Warning("    - bit6: 单元台数错误（Er.unt）");
        //                    if ((errorStatus & 0x0080) != 0) _logger.Warning("    - bit7: 通信错误（Er.con）");
        //                    if ((errorStatus & 0x0100) != 0) _logger.Warning("    - bit8: 运算错误（Er.CAL）");
        //                    if ((errorStatus & 0x0200) != 0) _logger.Warning("    - bit9: 运算专用模式错误");
        //                    if ((errorStatus & 0x0400) != 0) _logger.Warning("    - bit10: ALL.GO输出错误");
        //                    if ((errorStatus & 0x0800) != 0) _logger.Warning("    - bit11: 模拟量输出错误（ErA）");
        //                }
        //            }
        //            catch (Exception ex)
        //            {
        //                _logger.Error($"✗ 读取错误状态失败：{ex.Message}", ex);
        //            }

        //            await Task.Delay(200);

        //            // ========== 测试4：读取 R.V（数据编号3，原始值） ==========
        //            _logger.Info("测试4：读取 R.V（数据编号3）...");
        //            try
        //            {
        //                double rv = await _sensorClient.ReadRVAsync(deviceAddr, _cts.Token);
        //                _logger.Info($"✓ R.V = {rv:F4} mm");
        //            }
        //            catch (Exception ex)
        //            {
        //                _logger.Error($"✗ 读取 R.V 失败：{ex.Message}", ex);
        //            }

        //            _logger.Info("=== 基础数据读取测试完成 ===");
        //            ShowSuccess("基础数据读取测试完成，请查看日志");
        //        }
        //        catch (Exception ex)
        //        {
        //            _logger.Error("测试读取过程出错", ex);
        //            ShowError($"测试失败：{ex.Message}");
        //        }
        //    }

    #endregion
    }

    #region 扩展方法

    /// <summary>
    /// Control 跨线程调用扩展
    /// </summary>
    public static class MeasurementPanelExtensions
    {
        public static void InvokeIfRequired(this Control control, Action action)
        {
            if (control.InvokeRequired)
            {
                control.Invoke(action);
            }
            else
            {
                action();
            }
        }
    }

    #endregion
}
