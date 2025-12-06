using System;
using System.Drawing;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using RunoutInspection.Core.Entities;
using RunoutInspection.Core.Enums;
using RunoutInspection.Core.Interfaces;
using RunoutInspection.Services.Measurement;
using RunoutInspection.UserControls;
using RunoutInspection.Services.Configuration;

namespace RunoutInspection.UI
{
    /// <summary>
    /// 主窗体 - 使用依赖注入接收 Services
    /// </summary>
    public partial class MainForm : Form
    {
        #region 字段

        private readonly RunoutMeasurementService _measurementService;
        private readonly IBitSpecRepository _bitSpecRepo;
        private readonly IMeasurementRepository _measurementRepo;
        private readonly IConfigRepository _configRepo;
        private readonly ISensorClient _sensorClient;
        private readonly ILogger _logger;
        private readonly DeviceConfig _deviceConfig;
        private readonly SystemConfigService _configService;

        private UserControl _currentPanel;  // 当前显示的子面板
        private CancellationTokenSource _cts;

        #endregion

        #region 构造函数

        /// <summary>
        /// 构造函数 - 依赖注入所有需要的 Services
        /// </summary>
        public MainForm(
            RunoutMeasurementService measurementService,
            IBitSpecRepository bitSpecRepo,
            IMeasurementRepository measurementRepo,
            IConfigRepository configRepo,
            ISensorClient sensorClient,
            DeviceConfig deviceConfig,
            SystemConfigService configService,
            ILogger logger)
        {
            _measurementService = measurementService ?? throw new ArgumentNullException(nameof(measurementService));
            _bitSpecRepo = bitSpecRepo ?? throw new ArgumentNullException(nameof(bitSpecRepo));
            _measurementRepo = measurementRepo ?? throw new ArgumentNullException(nameof(measurementRepo));
            _configRepo = configRepo ?? throw new ArgumentNullException(nameof(configRepo));
            _sensorClient = sensorClient ?? throw new ArgumentNullException(nameof(sensorClient));
            _deviceConfig = deviceConfig ?? throw new ArgumentNullException(nameof(deviceConfig));
            _configService = configService ?? throw new ArgumentNullException(nameof(configService));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));

            _cts = new CancellationTokenSource();

            InitializeComponent();

            // 订阅测量服务的事件
            _measurementService.StateChanged += OnMeasurementStateChanged;
            _measurementService.MeasurementCompleted += OnMeasurementCompleted;
        }

        #endregion

        #region 窗体事件

        private void MainForm_Load(object sender, EventArgs e)
        {
            _logger.Info("主窗体加载中...");

            // 默认显示实时测量面板
            ShowRealTimeMeasurePanel();

            // 启动后台任务：定期更新连接状态
            Task.Run(() => UpdateConnectionStatusAsync(_cts.Token));

            _logger.Info("主窗体加载完成");
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            try
            {
                _logger.Info("主窗体正在关闭...");

                // 取消所有后台任务
                _cts?.Cancel();

                // 取消订阅事件
                _measurementService.StateChanged -= OnMeasurementStateChanged;
                _measurementService.MeasurementCompleted -= OnMeasurementCompleted;

                // 注：传感器连接由 MT1SensorClient 内部管理，窗体关闭时不需要主动断开

                _logger.Info("主窗体已关闭");
            }
            catch (Exception ex)
            {
                _logger.Error("关闭窗体时出现异常", ex);
            }
        }

        #endregion

        #region 导航按钮事件

        private void btnRealTimeMeasure_Click(object sender, EventArgs e)
        {
            ShowRealTimeMeasurePanel();
            UpdateNavButtonStyle(btnRealTimeMeasure);
        }

        private void btnSpecManagement_Click(object sender, EventArgs e)
        {
            ShowSpecManagementPanel();
            UpdateNavButtonStyle(btnSpecManagement);
        }

        private void btnHistoryQuery_Click(object sender, EventArgs e)
        {
            ShowHistoryQueryPanel();
            UpdateNavButtonStyle(btnHistoryQuery);
        }

        private void btnSystemSettings_Click(object sender, EventArgs e)
        {
            ShowSystemSettingsPanel();
            UpdateNavButtonStyle(btnSystemSettings);
        }

        #endregion

        #region 面板切换

        private void ShowRealTimeMeasurePanel()
        {
            SwitchPanel("实时测量", () =>
            {
                // 创建实时测量面板
                var panel = new MeasurementPanel(
                    _measurementService,
                    _bitSpecRepo,
                    _measurementRepo,
                    _sensorClient,
                    _deviceConfig,
                    _logger
                );
                return panel;
            });
        }

        private void ShowSpecManagementPanel()
        {
            SwitchPanel("规格管理", () =>
            {
                // 创建规格管理面板
                var panel = new SpecManagementPanel(
                    _bitSpecRepo,
                    _measurementRepo,
                    _logger
                );
                return panel;
            });
        }

        private void ShowHistoryQueryPanel()
        {
            SwitchPanel("历史查询", () =>
            {
                // 创建历史查询面板
                var panel = new HistoryQueryPanel(
                    _measurementRepo,
                    _bitSpecRepo,
                    _logger
                );
                return panel;
            });
        }

        private void ShowSystemSettingsPanel()
        {
            SwitchPanel("系统设置", () =>
            {
                // 创建系统设置面板
                var panel = new SystemSettingsPanel(
                    _sensorClient,
                    _logger,
                    _configService
                );
                return panel;
            });
        }

        /// <summary>
        /// 切换中央面板
        /// </summary>
        private void SwitchPanel(string panelName, Func<UserControl> createPanel)
        {
            try
            {
                // 清空当前面板
                if (_currentPanel != null)
                {
                    panelCenter.Controls.Remove(_currentPanel);
                    _currentPanel.Dispose();
                    _currentPanel = null;
                }

                // 创建新面板
                _currentPanel = createPanel();
                _currentPanel.Dock = DockStyle.Fill;
                panelCenter.Controls.Add(_currentPanel);

                UpdateStatusBar($"已切换到：{panelName}");
                _logger.Info($"切换面板：{panelName}");
            }
            catch (Exception ex)
            {
                _logger.Error($"切换面板失败：{panelName}", ex);
                AntdUI.Message.error(this, $"切换面板失败：{ex.Message}");
            }
        }

        /// <summary>
        /// 创建占位面板（临时用）
        /// </summary>
        private UserControl CreatePlaceholderPanel(string title, string description)
        {
            var panel = new UserControl
            {
                BackColor = Color.White,
                Dock = DockStyle.Fill
            };

            var lblTitle = new AntdUI.Label
            {
                Text = title,
                Font = new Font("微软雅黑", 18F, FontStyle.Bold),
                ForeColor = Color.FromArgb(24, 144, 255),
                Location = new Point(50, 100),
                Size = new Size(600, 50),
                TextAlign = ContentAlignment.MiddleCenter
            };

            var lblDesc = new AntdUI.Label
            {
                Text = description,
                Font = new Font("微软雅黑", 12F),
                ForeColor = Color.Gray,
                Location = new Point(50, 170),
                Size = new Size(600, 40),
                TextAlign = ContentAlignment.MiddleCenter
            };

            panel.Controls.Add(lblTitle);
            panel.Controls.Add(lblDesc);

            return panel;
        }

        #endregion

        #region 导航按钮样式更新

        private void UpdateNavButtonStyle(AntdUI.Button activeButton)
        {
            // 重置所有按钮为默认样式
            btnRealTimeMeasure.Type = AntdUI.TTypeMini.Default;
            btnSpecManagement.Type = AntdUI.TTypeMini.Default;
            btnHistoryQuery.Type = AntdUI.TTypeMini.Default;
            btnSystemSettings.Type = AntdUI.TTypeMini.Default;

            // 设置当前按钮为主色
            activeButton.Type = AntdUI.TTypeMini.Primary;
        }

        #endregion

        #region UI 定时器

        private void timerUI_Tick(object sender, EventArgs e)
        {
            // 更新当前时间
            lblCurrentTime.Text = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        }

        #endregion

        #region 后台任务：更新连接状态

        private async Task UpdateConnectionStatusAsync(CancellationToken ct)
        {
            while (!ct.IsCancellationRequested)
            {
                try
                {
                    // 检查传感器连接状态
                    bool isConnected = _sensorClient.IsConnected;
                    this.InvokeIfRequired(() =>
                    {
                        if (isConnected)
                        {
                            lblConnectionStatus.Text = "● 已连接";
                            lblConnectionStatus.ForeColor = Color.FromArgb(82, 196, 26);  // 绿色
                        }
                        else
                        {
                            lblConnectionStatus.Text = "○ 未连接";
                            lblConnectionStatus.ForeColor = Color.FromArgb(245, 34, 45);  // 红色
                        }
                    });

                    await Task.Delay(2000, ct);  // 每 2 秒检查一次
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

        #region 测量服务事件响应

        private void OnMeasurementStateChanged(object sender, MeasurementStateChangedEventArgs e)
        {
            this.InvokeIfRequired(() =>
            {
                string statusText;
                switch (e.NewState)
                {
                    case MeasurementState.Idle:
                        statusText = "状态：就绪";
                        break;
                    case MeasurementState.Preparing:
                        statusText = "状态：准备中...";
                        break;
                    case MeasurementState.Measuring:
                        statusText = "状态：测量中...";
                        break;
                    case MeasurementState.Completed:
                        statusText = "状态：测量完成";
                        break;
                    case MeasurementState.Aborted:
                        statusText = "状态：测量中止";
                        break;
                    default:
                        statusText = "状态：未知";
                        break;
                }

                lblStatus.Text = statusText;
            });
        }

        private void OnMeasurementCompleted(object sender, MeasurementCompletedEventArgs e)
        {
            this.InvokeIfRequired(() =>
            {
                if (!e.Success || e.Result == null)
                {
                    // 测量失败
                    _logger.Error("测量过程出错", e.Exception);
                    AntdUI.Message.error(this, $"测量失败：{e.ErrorMessage}");
                    UpdateStatusBar("状态：测量失败");
                    return;
                }

                // 测量成功
                var measurement = e.Result;
                string resultText = measurement.Result == MeasurementResult.OK ? "✓ OK" : "✗ NG";
                UpdateStatusBar($"测量完成：{resultText} | Runout={measurement.RunoutValue:F4}mm");
                
                // 播放提示音或显示动画（可选）
                if (measurement.Result == MeasurementResult.NG)
                {
                    AntdUI.Message.error(this, $"测量 NG：偏摆度 {measurement.RunoutValue:F4}mm 超出允差范围");
                }
                else
                {
                    AntdUI.Message.success(this, $"测量 OK：偏摆度 {measurement.RunoutValue:F4}mm");
                }
            });
        }

        #endregion

        #region 状态栏更新

        private void UpdateStatusBar(string message)
        {
            lblStatus.Text = message;
            lblLastOperation.Text = $"最后操作：{DateTime.Now:HH:mm:ss}";
        }

        #endregion
    }

    #region UI 跨线程调用扩展方法

    /// <summary>
    /// Control 跨线程调用扩展
    /// </summary>
    public static class ControlExtensions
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
