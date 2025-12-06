using System;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;
using RunoutInspection.Core.Interfaces;
using RunoutInspection.Services.Configuration;

namespace RunoutInspection.UserControls
{
    /// <summary>
    /// 系统设置面板
    /// </summary>
    public partial class SystemSettingsPanel : UserControl
    {
        #region 字段

        private readonly ISensorClient _sensorClient;
        private readonly ILogger _logger;
        private readonly SystemConfigService _configService;

        // 自动重连配置控件（动态创建）
        private System.Windows.Forms.GroupBox groupAutoReconnect;
        private System.Windows.Forms.CheckBox chkAutoReconnect;
        private System.Windows.Forms.Label lblReconnectInterval;
        private System.Windows.Forms.TextBox txtReconnectInterval;
        private System.Windows.Forms.Label lblMaxReconnectAttempts;
        private System.Windows.Forms.TextBox txtMaxReconnectAttempts;

        #endregion

        #region 构造函数

        /// <summary>
        /// 构造函数 - 依赖注入
        /// </summary>
        public SystemSettingsPanel(
            ISensorClient sensorClient,
            ILogger logger,
            SystemConfigService configService)
        {
            _sensorClient = sensorClient ?? throw new ArgumentNullException(nameof(sensorClient));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _configService = configService ?? throw new ArgumentNullException(nameof(configService));

            InitializeComponent();
        }

        #endregion

        #region 窗体事件

        private async void SystemSettingsPanel_Load(object sender, EventArgs e)
        {
            try
            {
                _logger.Info("系统设置面板加载中...");

                // 动态创建自动重连配置控件
                CreateAutoReconnectControls();

                // 加载当前配置
                await LoadConfigAsync();

                _logger.Info("系统设置面板加载完成");
            }
            catch (Exception ex)
            {
                _logger.Error("系统设置面板加载失败", ex);
                ShowError($"面板加载失败：{ex.Message}");
            }
        }

        /// <summary>
        /// 动态创建自动重连配置控件
        /// </summary>
        private void CreateAutoReconnectControls()
        {
            // 创建分组框
            groupAutoReconnect = new System.Windows.Forms.GroupBox
            {
                Text = "自动重连配置",
                Font = new System.Drawing.Font("微软雅黑", 10F, System.Drawing.FontStyle.Bold),
                Location = new System.Drawing.Point(30, 320),
                Size = new System.Drawing.Size(480, 120),
                Padding = new System.Windows.Forms.Padding(15)
            };

            // 启用自动重连复选框
            chkAutoReconnect = new System.Windows.Forms.CheckBox
            {
                Text = "启用自动重连",
                Font = new System.Drawing.Font("微软雅黑", 9F),
                Location = new System.Drawing.Point(20, 30),
                Size = new System.Drawing.Size(150, 25),
                Checked = true
            };

            // 重连间隔标签
            lblReconnectInterval = new System.Windows.Forms.Label
            {
                Text = "重连间隔(毫秒)：",
                Font = new System.Drawing.Font("微软雅黑", 9F),
                Location = new System.Drawing.Point(20, 60),
                AutoSize = true
            };

            // 重连间隔输入框
            txtReconnectInterval = new System.Windows.Forms.TextBox
            {
                Font = new System.Drawing.Font("微软雅黑", 9F),
                Location = new System.Drawing.Point(140, 57),
                Size = new System.Drawing.Size(100, 23),
                Text = "5000"
            };

            // 最大重连次数标签
            lblMaxReconnectAttempts = new System.Windows.Forms.Label
            {
                Text = "最大重连次数：",
                Font = new System.Drawing.Font("微软雅黑", 9F),
                Location = new System.Drawing.Point(260, 60),
                AutoSize = true
            };

            // 最大重连次数输入框（提示 0 = 无限）
            txtMaxReconnectAttempts = new System.Windows.Forms.TextBox
            {
                Font = new System.Drawing.Font("微软雅黑", 9F),
                Location = new System.Drawing.Point(380, 57),
                Size = new System.Drawing.Size(80, 23),
                Text = "0"
            };

            // 提示标签
            var lblHint = new System.Windows.Forms.Label
            {
                Text = "（0 = 无限重试）",
                Font = new System.Drawing.Font("微软雅黑", 8F),
                ForeColor = System.Drawing.Color.Gray,
                Location = new System.Drawing.Point(380, 82),
                AutoSize = true
            };

            // 添加控件到分组框
            groupAutoReconnect.Controls.Add(chkAutoReconnect);
            groupAutoReconnect.Controls.Add(lblReconnectInterval);
            groupAutoReconnect.Controls.Add(txtReconnectInterval);
            groupAutoReconnect.Controls.Add(lblMaxReconnectAttempts);
            groupAutoReconnect.Controls.Add(txtMaxReconnectAttempts);
            groupAutoReconnect.Controls.Add(lblHint);

            // 添加分组框到内容面板
            panelContent.Controls.Add(groupAutoReconnect);
        }

        #endregion

        #region 加载配置

        /// <summary>
        /// 加载配置到界面
        /// </summary>
        private async Task LoadConfigAsync()
        {
            try
            {
                // 加载设备配置
                var deviceConfig = await _configService.LoadDeviceConfigAsync();
                txtIP.Text = deviceConfig.IP;
                txtPort.Text = deviceConfig.Port.ToString();
                txtUnitId.Text = deviceConfig.UnitId.ToString();
                txtConnectionTimeout.Text = deviceConfig.ConnectionTimeout.ToString();
                txtReadTimeout.Text = deviceConfig.ReadTimeout.ToString();
                txtRetryCount.Text = deviceConfig.RetryCount.ToString();
                txtRetryDelay.Text = deviceConfig.RetryDelay.ToString();

                // 加载自动重连配置
                chkAutoReconnect.Checked = deviceConfig.AutoReconnect;
                txtReconnectInterval.Text = deviceConfig.ReconnectInterval.ToString();
                txtMaxReconnectAttempts.Text = deviceConfig.MaxReconnectAttempts.ToString();

                // 加载测量参数
                txtMeasureWindow.Text = (await _configService.GetMeasurementWindowAsync()).ToString();
                txtSamplingInterval.Text = (await _configService.GetSamplingIntervalAsync()).ToString();

                // 加载日志配置
                var logLevel = await _configService.GetLogLevelAsync();
                cmbLogLevel.SelectedItem = logLevel;
                txtLogDirectory.Text = await _configService.GetLogDirectoryAsync();
                txtMaxLogFileDays.Text = (await _configService.GetMaxLogFileDaysAsync()).ToString();

                // 加载数据库配置
                txtDatabasePath.Text = await _configService.GetDatabasePathAsync();

                _logger.Info("配置加载完成");
            }
            catch (Exception ex)
            {
                _logger.Error("加载配置失败", ex);
                throw;
            }
        }

        #endregion

        #region 按钮事件

        /// <summary>
        /// 保存配置按钮
        /// </summary>
        private async void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                // 验证输入
                if (!ValidateInputs(out string errorMessage))
                {
                    ShowError(errorMessage);
                    return;
                }

                btnSave.Enabled = false;

                // 保存配置到 appsettings.json
                await SaveConfigAsync();

                _logger.Info("配置保存成功");
                ShowSuccess("配置已保存，部分配置需要重启程序后生效");
            }
            catch (Exception ex)
            {
                _logger.Error("保存配置失败", ex);
                ShowError($"保存失败：{ex.Message}");
            }
            finally
            {
                btnSave.Enabled = true;
            }
        }

        /// <summary>
        /// 恢复默认按钮
        /// </summary>
        private void btnReset_Click(object sender, EventArgs e)
        {
            try
            {
                var result = MessageBox.Show(
                    "确定要恢复默认配置吗？\n当前配置将被覆盖！",
                    "确认恢复默认",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result != DialogResult.Yes)
                    return;

                // 恢复默认值
                LoadDefaultConfig();

                _logger.Info("已恢复默认配置");
                ShowInfo("已恢复默认配置，请保存后生效");
            }
            catch (Exception ex)
            {
                _logger.Error("恢复默认配置失败", ex);
                ShowError($"恢复失败：{ex.Message}");
            }
        }

        /// <summary>
        /// 测试连接按钮
        /// </summary>
        private async void btnTestConnection_Click(object sender, EventArgs e)
        {
            try
            {
                // 验证 IP 和端口
                if (!ValidateDeviceSettings(out string errorMessage))
                {
                    ShowError(errorMessage);
                    return;
                }

                btnTestConnection.Enabled = false;
                btnTestConnection.Text = "测试中...";

                // 尝试连接（使用界面上配置的超时值）
                int readTimeout = int.TryParse(txtReadTimeout.Text, out int rt) ? rt : 5000;
                bool success = await _sensorClient.ConnectAsync(
                    txtIP.Text.Trim(),
                    int.Parse(txtPort.Text),
                    readTimeout,
                    System.Threading.CancellationToken.None
                );

                if (success)
                {
                    _logger.Info($"传感器连接测试成功：{txtIP.Text}:{txtPort.Text}");
                    ShowSuccess("传感器连接测试成功！");
                }
                else
                {
                    _logger.Warning("传感器连接测试失败");
                    ShowError("传感器连接测试失败，请检查 IP 地址和端口");
                }
            }
            catch (Exception ex)
            {
                _logger.Error("测试连接失败", ex);
                ShowError($"测试失败：{ex.Message}");
            }
            finally
            {
                btnTestConnection.Enabled = true;
                btnTestConnection.Text = "测试连接";
            }
        }

        /// <summary>
        /// 浏览日志目录按钮
        /// </summary>
        private void btnBrowseLog_Click(object sender, EventArgs e)
        {
            using (var dialog = new FolderBrowserDialog())
            {
                dialog.Description = "选择日志目录";
                dialog.SelectedPath = txtLogDirectory.Text;

                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    txtLogDirectory.Text = dialog.SelectedPath;
                }
            }
        }

        /// <summary>
        /// 浏览数据库路径按钮
        /// </summary>
        private void btnBrowseDb_Click(object sender, EventArgs e)
        {
            using (var dialog = new SaveFileDialog())
            {
                dialog.Filter = "SQLite 数据库|*.db";
                dialog.Title = "选择数据库文件路径";
                dialog.FileName = Path.GetFileName(txtDatabasePath.Text);
                dialog.InitialDirectory = Path.GetDirectoryName(txtDatabasePath.Text);

                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    txtDatabasePath.Text = dialog.FileName;
                }
            }
        }

        #endregion

        #region 保存配置

        /// <summary>
        /// 保存配置到文件
        /// </summary>
        private async Task SaveConfigAsync()
        {
            // 注意：这里需要直接修改 appsettings.json 文件
            // 由于 SystemConfigService 已提供保存方法，后续可以直接调用

            var configPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "appsettings.json");
            
            if (!File.Exists(configPath))
            {
                throw new FileNotFoundException("配置文件不存在", configPath);
            }

            // 读取现有配置
            var json = await Task.Run(() => File.ReadAllText(configPath));
            var config = Newtonsoft.Json.Linq.JObject.Parse(json);

            // 确保各个配置节点存在
            if (config["Device"] == null)
                config["Device"] = new Newtonsoft.Json.Linq.JObject();
            if (config["Measurement"] == null)
                config["Measurement"] = new Newtonsoft.Json.Linq.JObject();
            if (config["RunoutLogging"] == null)
                config["RunoutLogging"] = new Newtonsoft.Json.Linq.JObject();
            if (config["Database"] == null)
                config["Database"] = new Newtonsoft.Json.Linq.JObject();

            // 更新设备配置
            config["Device"]["IP"] = txtIP.Text.Trim();
            config["Device"]["Port"] = int.Parse(txtPort.Text);
            config["Device"]["UnitId"] = int.Parse(txtUnitId.Text);
            config["Device"]["ConnectionTimeout"] = int.Parse(txtConnectionTimeout.Text);
            config["Device"]["ReadTimeout"] = int.Parse(txtReadTimeout.Text);
            config["Device"]["RetryCount"] = int.Parse(txtRetryCount.Text);
            config["Device"]["RetryDelay"] = int.Parse(txtRetryDelay.Text);
            
            // 更新自动重连配置
            config["Device"]["AutoReconnect"] = chkAutoReconnect.Checked;
            config["Device"]["ReconnectInterval"] = int.Parse(txtReconnectInterval.Text);
            config["Device"]["MaxReconnectAttempts"] = int.Parse(txtMaxReconnectAttempts.Text);

            // 更新测量参数
            config["Measurement"]["Window"] = int.Parse(txtMeasureWindow.Text);
            config["Measurement"]["SamplingInterval"] = int.Parse(txtSamplingInterval.Text);

            // 更新日志配置
            config["RunoutLogging"]["Level"] = cmbLogLevel.SelectedItem.ToString();
            config["RunoutLogging"]["Directory"] = txtLogDirectory.Text.Trim();
            config["RunoutLogging"]["MaxLogFileDays"] = int.Parse(txtMaxLogFileDays.Text);

            // 更新数据库配置
            config["Database"]["Path"] = txtDatabasePath.Text.Trim();

            // 写回文件（格式化输出）
            var newJson = config.ToString(Newtonsoft.Json.Formatting.Indented);
            await Task.Run(() => File.WriteAllText(configPath, newJson));
        }

        #endregion

        #region 数据验证

        /// <summary>
        /// 验证所有输入
        /// </summary>
        private bool ValidateInputs(out string errorMessage)
        {
            // 验证设备配置
            if (!ValidateDeviceSettings(out errorMessage))
                return false;

            // 验证测量参数
            if (!int.TryParse(txtMeasureWindow.Text, out int measureWindow) || measureWindow <= 0)
            {
                errorMessage = "测量窗口必须是正整数";
                return false;
            }

            if (!int.TryParse(txtSamplingInterval.Text, out int samplingInterval) || samplingInterval <= 0)
            {
                errorMessage = "采样间隔必须是正整数";
                return false;
            }

            // 验证日志配置
            if (cmbLogLevel.SelectedIndex < 0)
            {
                errorMessage = "请选择日志级别";
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtLogDirectory.Text))
            {
                errorMessage = "日志目录不能为空";
                return false;
            }

            if (!int.TryParse(txtMaxLogFileDays.Text, out int maxDays) || maxDays <= 0)
            {
                errorMessage = "日志保留天数必须是正整数";
                return false;
            }

            // 验证数据库路径
            if (string.IsNullOrWhiteSpace(txtDatabasePath.Text))
            {
                errorMessage = "数据库路径不能为空";
                return false;
            }

            errorMessage = null;
            return true;
        }

        /// <summary>
        /// 验证设备配置
        /// </summary>
        private bool ValidateDeviceSettings(out string errorMessage)
        {
            // 验证 IP 地址
            if (string.IsNullOrWhiteSpace(txtIP.Text))
            {
                errorMessage = "IP 地址不能为空";
                return false;
            }

            if (!System.Net.IPAddress.TryParse(txtIP.Text.Trim(), out _))
            {
                errorMessage = "IP 地址格式不正确";
                return false;
            }

            // 验证端口
            if (!int.TryParse(txtPort.Text, out int port) || port < 1 || port > 65535)
            {
                errorMessage = "端口必须在 1-65535 之间";
                return false;
            }

            // 验证 Unit ID
            if (!int.TryParse(txtUnitId.Text, out int unitId) || unitId < 0 || unitId > 255)
            {
                errorMessage = "Unit ID 必须在 0-255 之间";
                return false;
            }

            // 验证超时时间
            if (!int.TryParse(txtConnectionTimeout.Text, out int connTimeout) || connTimeout <= 0)
            {
                errorMessage = "连接超时必须是正整数";
                return false;
            }

            if (!int.TryParse(txtReadTimeout.Text, out int readTimeout) || readTimeout <= 0)
            {
                errorMessage = "读取超时必须是正整数";
                return false;
            }

            // 验证重试参数
            if (!int.TryParse(txtRetryCount.Text, out int retryCount) || retryCount < 0)
            {
                errorMessage = "重试次数必须是非负整数";
                return false;
            }

            if (!int.TryParse(txtRetryDelay.Text, out int retryDelay) || retryDelay < 0)
            {
                errorMessage = "重试延迟必须是非负整数";
                return false;
            }

            // 验证自动重连配置
            if (!int.TryParse(txtReconnectInterval.Text, out int reconnectInterval) || reconnectInterval < 1000)
            {
                errorMessage = "重连间隔必须至少为 1000 毫秒";
                return false;
            }

            if (!int.TryParse(txtMaxReconnectAttempts.Text, out int maxAttempts) || maxAttempts < 0)
            {
                errorMessage = "最大重连次数必须是非负整数（0 = 无限）";
                return false;
            }

            errorMessage = null;
            return true;
        }

        #endregion

        #region 恢复默认配置

        /// <summary>
        /// 加载默认配置
        /// </summary>
        private void LoadDefaultConfig()
        {
            // 设备配置默认值
            txtIP.Text = "192.168.1.100";
            txtPort.Text = "64000";
            txtUnitId.Text = "1";
            txtConnectionTimeout.Text = "5000";
            txtReadTimeout.Text = "3000";
            txtRetryCount.Text = "3";
            txtRetryDelay.Text = "500";

            // 自动重连配置默认值
            chkAutoReconnect.Checked = true;
            txtReconnectInterval.Text = "5000";
            txtMaxReconnectAttempts.Text = "0";

            // 测量参数默认值
            txtMeasureWindow.Text = "3000";
            txtSamplingInterval.Text = "100";

            // 日志配置默认值
            cmbLogLevel.SelectedItem = "Info";
            txtLogDirectory.Text = @"D:\ScrewRunoutData\Logs";
            txtMaxLogFileDays.Text = "30";

            // 数据库配置默认值
            txtDatabasePath.Text = @"D:\ScrewRunoutData\runout.db";
        }

        #endregion

        #region 辅助方法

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
    }
}
