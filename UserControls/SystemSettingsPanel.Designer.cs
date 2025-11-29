namespace RunoutInspection.UserControls
{
    partial class SystemSettingsPanel
    {
        /// <summary> 
        /// 必需的设计器变量。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        #region 组件设计器生成的代码

        /// <summary> 
        /// 设计器支持所需的方法 - 不要修改
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            this.panelTop = new System.Windows.Forms.Panel();
            this.lblTitle = new AntdUI.Label();
            this.panelContent = new System.Windows.Forms.Panel();
            this.groupDatabase = new System.Windows.Forms.GroupBox();
            this.btnBrowseDb = new AntdUI.Button();
            this.txtDatabasePath = new System.Windows.Forms.TextBox();
            this.lblDatabasePath = new System.Windows.Forms.Label();
            this.groupLogging = new System.Windows.Forms.GroupBox();
            this.txtMaxLogFileDays = new System.Windows.Forms.TextBox();
            this.lblMaxLogFileDays = new System.Windows.Forms.Label();
            this.btnBrowseLog = new AntdUI.Button();
            this.txtLogDirectory = new System.Windows.Forms.TextBox();
            this.lblLogDirectory = new System.Windows.Forms.Label();
            this.cmbLogLevel = new System.Windows.Forms.ComboBox();
            this.lblLogLevel = new System.Windows.Forms.Label();
            this.groupMeasurement = new System.Windows.Forms.GroupBox();
            this.txtSamplingInterval = new System.Windows.Forms.TextBox();
            this.lblSamplingInterval = new System.Windows.Forms.Label();
            this.txtMeasureWindow = new System.Windows.Forms.TextBox();
            this.lblMeasureWindow = new System.Windows.Forms.Label();
            this.groupDevice = new System.Windows.Forms.GroupBox();
            this.txtRetryDelay = new System.Windows.Forms.TextBox();
            this.lblRetryDelay = new System.Windows.Forms.Label();
            this.txtRetryCount = new System.Windows.Forms.TextBox();
            this.lblRetryCount = new System.Windows.Forms.Label();
            this.txtReadTimeout = new System.Windows.Forms.TextBox();
            this.lblReadTimeout = new System.Windows.Forms.Label();
            this.txtConnectionTimeout = new System.Windows.Forms.TextBox();
            this.lblConnectionTimeout = new System.Windows.Forms.Label();
            this.txtUnitId = new System.Windows.Forms.TextBox();
            this.lblUnitId = new System.Windows.Forms.Label();
            this.txtPort = new System.Windows.Forms.TextBox();
            this.lblPort = new System.Windows.Forms.Label();
            this.txtIP = new System.Windows.Forms.TextBox();
            this.lblIP = new System.Windows.Forms.Label();
            this.panelBottom = new System.Windows.Forms.Panel();
            this.btnTestConnection = new AntdUI.Button();
            this.btnReset = new AntdUI.Button();
            this.btnSave = new AntdUI.Button();
            this.panelTop.SuspendLayout();
            this.panelContent.SuspendLayout();
            this.groupDatabase.SuspendLayout();
            this.groupLogging.SuspendLayout();
            this.groupMeasurement.SuspendLayout();
            this.groupDevice.SuspendLayout();
            this.panelBottom.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelTop
            // 
            this.panelTop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(250)))), ((int)(((byte)(250)))));
            this.panelTop.Controls.Add(this.lblTitle);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Location = new System.Drawing.Point(0, 0);
            this.panelTop.Name = "panelTop";
            this.panelTop.Padding = new System.Windows.Forms.Padding(20, 15, 20, 15);
            this.panelTop.Size = new System.Drawing.Size(1040, 60);
            this.panelTop.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.Font = new System.Drawing.Font("微软雅黑", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(144)))), ((int)(((byte)(255)))));
            this.lblTitle.Location = new System.Drawing.Point(20, 15);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(200, 30);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "⚙️ 系统设置";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panelContent
            // 
            this.panelContent.AutoScroll = true;
            this.panelContent.BackColor = System.Drawing.Color.White;
            this.panelContent.Controls.Add(this.groupDatabase);
            this.panelContent.Controls.Add(this.groupLogging);
            this.panelContent.Controls.Add(this.groupMeasurement);
            this.panelContent.Controls.Add(this.groupDevice);
            this.panelContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelContent.Location = new System.Drawing.Point(0, 60);
            this.panelContent.Name = "panelContent";
            this.panelContent.Padding = new System.Windows.Forms.Padding(20);
            this.panelContent.Size = new System.Drawing.Size(1040, 508);
            this.panelContent.TabIndex = 1;
            // 
            // groupDatabase
            // 
            this.groupDatabase.Controls.Add(this.btnBrowseDb);
            this.groupDatabase.Controls.Add(this.txtDatabasePath);
            this.groupDatabase.Controls.Add(this.lblDatabasePath);
            this.groupDatabase.Font = new System.Drawing.Font("微软雅黑", 10F, System.Drawing.FontStyle.Bold);
            this.groupDatabase.Location = new System.Drawing.Point(530, 320);
            this.groupDatabase.Name = "groupDatabase";
            this.groupDatabase.Padding = new System.Windows.Forms.Padding(15);
            this.groupDatabase.Size = new System.Drawing.Size(480, 100);
            this.groupDatabase.TabIndex = 3;
            this.groupDatabase.TabStop = false;
            this.groupDatabase.Text = "数据库配置";
            // 
            // btnBrowseDb
            // 
            this.btnBrowseDb.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.btnBrowseDb.Location = new System.Drawing.Point(390, 50);
            this.btnBrowseDb.Name = "btnBrowseDb";
            this.btnBrowseDb.Size = new System.Drawing.Size(70, 25);
            this.btnBrowseDb.TabIndex = 2;
            this.btnBrowseDb.Text = "浏览...";
            this.btnBrowseDb.Type = AntdUI.TTypeMini.Default;
            this.btnBrowseDb.Click += new System.EventHandler(this.btnBrowseDb_Click);
            // 
            // txtDatabasePath
            // 
            this.txtDatabasePath.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.txtDatabasePath.Location = new System.Drawing.Point(120, 50);
            this.txtDatabasePath.Name = "txtDatabasePath";
            this.txtDatabasePath.Size = new System.Drawing.Size(260, 23);
            this.txtDatabasePath.TabIndex = 1;
            // 
            // lblDatabasePath
            // 
            this.lblDatabasePath.AutoSize = true;
            this.lblDatabasePath.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblDatabasePath.Location = new System.Drawing.Point(20, 53);
            this.lblDatabasePath.Name = "lblDatabasePath";
            this.lblDatabasePath.Size = new System.Drawing.Size(80, 17);
            this.lblDatabasePath.TabIndex = 0;
            this.lblDatabasePath.Text = "数据库路径：";
            // 
            // groupLogging
            // 
            this.groupLogging.Controls.Add(this.txtMaxLogFileDays);
            this.groupLogging.Controls.Add(this.lblMaxLogFileDays);
            this.groupLogging.Controls.Add(this.btnBrowseLog);
            this.groupLogging.Controls.Add(this.txtLogDirectory);
            this.groupLogging.Controls.Add(this.lblLogDirectory);
            this.groupLogging.Controls.Add(this.cmbLogLevel);
            this.groupLogging.Controls.Add(this.lblLogLevel);
            this.groupLogging.Font = new System.Drawing.Font("微软雅黑", 10F, System.Drawing.FontStyle.Bold);
            this.groupLogging.Location = new System.Drawing.Point(530, 140);
            this.groupLogging.Name = "groupLogging";
            this.groupLogging.Padding = new System.Windows.Forms.Padding(15);
            this.groupLogging.Size = new System.Drawing.Size(480, 160);
            this.groupLogging.TabIndex = 2;
            this.groupLogging.TabStop = false;
            this.groupLogging.Text = "日志配置";
            // 
            // txtMaxLogFileDays
            // 
            this.txtMaxLogFileDays.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.txtMaxLogFileDays.Location = new System.Drawing.Point(120, 115);
            this.txtMaxLogFileDays.Name = "txtMaxLogFileDays";
            this.txtMaxLogFileDays.Size = new System.Drawing.Size(80, 23);
            this.txtMaxLogFileDays.TabIndex = 6;
            // 
            // lblMaxLogFileDays
            // 
            this.lblMaxLogFileDays.AutoSize = true;
            this.lblMaxLogFileDays.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblMaxLogFileDays.Location = new System.Drawing.Point(20, 118);
            this.lblMaxLogFileDays.Name = "lblMaxLogFileDays";
            this.lblMaxLogFileDays.Size = new System.Drawing.Size(92, 17);
            this.lblMaxLogFileDays.TabIndex = 5;
            this.lblMaxLogFileDays.Text = "保留天数(天)：";
            // 
            // btnBrowseLog
            // 
            this.btnBrowseLog.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.btnBrowseLog.Location = new System.Drawing.Point(390, 80);
            this.btnBrowseLog.Name = "btnBrowseLog";
            this.btnBrowseLog.Size = new System.Drawing.Size(70, 25);
            this.btnBrowseLog.TabIndex = 4;
            this.btnBrowseLog.Text = "浏览...";
            this.btnBrowseLog.Type = AntdUI.TTypeMini.Default;
            this.btnBrowseLog.Click += new System.EventHandler(this.btnBrowseLog_Click);
            // 
            // txtLogDirectory
            // 
            this.txtLogDirectory.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.txtLogDirectory.Location = new System.Drawing.Point(120, 80);
            this.txtLogDirectory.Name = "txtLogDirectory";
            this.txtLogDirectory.Size = new System.Drawing.Size(260, 23);
            this.txtLogDirectory.TabIndex = 3;
            // 
            // lblLogDirectory
            // 
            this.lblLogDirectory.AutoSize = true;
            this.lblLogDirectory.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblLogDirectory.Location = new System.Drawing.Point(20, 83);
            this.lblLogDirectory.Name = "lblLogDirectory";
            this.lblLogDirectory.Size = new System.Drawing.Size(68, 17);
            this.lblLogDirectory.TabIndex = 2;
            this.lblLogDirectory.Text = "日志目录：";
            // 
            // cmbLogLevel
            // 
            this.cmbLogLevel.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbLogLevel.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.cmbLogLevel.FormattingEnabled = true;
            this.cmbLogLevel.Items.AddRange(new object[] {
            "Debug",
            "Info",
            "Warning",
            "Error"});
            this.cmbLogLevel.Location = new System.Drawing.Point(120, 45);
            this.cmbLogLevel.Name = "cmbLogLevel";
            this.cmbLogLevel.Size = new System.Drawing.Size(120, 25);
            this.cmbLogLevel.TabIndex = 1;
            // 
            // lblLogLevel
            // 
            this.lblLogLevel.AutoSize = true;
            this.lblLogLevel.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblLogLevel.Location = new System.Drawing.Point(20, 48);
            this.lblLogLevel.Name = "lblLogLevel";
            this.lblLogLevel.Size = new System.Drawing.Size(68, 17);
            this.lblLogLevel.TabIndex = 0;
            this.lblLogLevel.Text = "日志级别：";
            // 
            // groupMeasurement
            // 
            this.groupMeasurement.Controls.Add(this.txtSamplingInterval);
            this.groupMeasurement.Controls.Add(this.lblSamplingInterval);
            this.groupMeasurement.Controls.Add(this.txtMeasureWindow);
            this.groupMeasurement.Controls.Add(this.lblMeasureWindow);
            this.groupMeasurement.Font = new System.Drawing.Font("微软雅黑", 10F, System.Drawing.FontStyle.Bold);
            this.groupMeasurement.Location = new System.Drawing.Point(530, 20);
            this.groupMeasurement.Name = "groupMeasurement";
            this.groupMeasurement.Padding = new System.Windows.Forms.Padding(15);
            this.groupMeasurement.Size = new System.Drawing.Size(480, 100);
            this.groupMeasurement.TabIndex = 1;
            this.groupMeasurement.TabStop = false;
            this.groupMeasurement.Text = "测量参数";
            // 
            // txtSamplingInterval
            // 
            this.txtSamplingInterval.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.txtSamplingInterval.Location = new System.Drawing.Point(170, 60);
            this.txtSamplingInterval.Name = "txtSamplingInterval";
            this.txtSamplingInterval.Size = new System.Drawing.Size(100, 23);
            this.txtSamplingInterval.TabIndex = 3;
            // 
            // lblSamplingInterval
            // 
            this.lblSamplingInterval.AutoSize = true;
            this.lblSamplingInterval.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblSamplingInterval.Location = new System.Drawing.Point(20, 63);
            this.lblSamplingInterval.Name = "lblSamplingInterval";
            this.lblSamplingInterval.Size = new System.Drawing.Size(116, 17);
            this.lblSamplingInterval.TabIndex = 2;
            this.lblSamplingInterval.Text = "采样间隔(毫秒)：";
            // 
            // txtMeasureWindow
            // 
            this.txtMeasureWindow.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.txtMeasureWindow.Location = new System.Drawing.Point(170, 30);
            this.txtMeasureWindow.Name = "txtMeasureWindow";
            this.txtMeasureWindow.Size = new System.Drawing.Size(100, 23);
            this.txtMeasureWindow.TabIndex = 1;
            // 
            // lblMeasureWindow
            // 
            this.lblMeasureWindow.AutoSize = true;
            this.lblMeasureWindow.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblMeasureWindow.Location = new System.Drawing.Point(20, 33);
            this.lblMeasureWindow.Name = "lblMeasureWindow";
            this.lblMeasureWindow.Size = new System.Drawing.Size(116, 17);
            this.lblMeasureWindow.TabIndex = 0;
            this.lblMeasureWindow.Text = "测量窗口(毫秒)：";
            // 
            // groupDevice
            // 
            this.groupDevice.Controls.Add(this.txtRetryDelay);
            this.groupDevice.Controls.Add(this.lblRetryDelay);
            this.groupDevice.Controls.Add(this.txtRetryCount);
            this.groupDevice.Controls.Add(this.lblRetryCount);
            this.groupDevice.Controls.Add(this.txtReadTimeout);
            this.groupDevice.Controls.Add(this.lblReadTimeout);
            this.groupDevice.Controls.Add(this.txtConnectionTimeout);
            this.groupDevice.Controls.Add(this.lblConnectionTimeout);
            this.groupDevice.Controls.Add(this.txtUnitId);
            this.groupDevice.Controls.Add(this.lblUnitId);
            this.groupDevice.Controls.Add(this.txtPort);
            this.groupDevice.Controls.Add(this.lblPort);
            this.groupDevice.Controls.Add(this.txtIP);
            this.groupDevice.Controls.Add(this.lblIP);
            this.groupDevice.Font = new System.Drawing.Font("微软雅黑", 10F, System.Drawing.FontStyle.Bold);
            this.groupDevice.Location = new System.Drawing.Point(30, 20);
            this.groupDevice.Name = "groupDevice";
            this.groupDevice.Padding = new System.Windows.Forms.Padding(15);
            this.groupDevice.Size = new System.Drawing.Size(480, 280);
            this.groupDevice.TabIndex = 0;
            this.groupDevice.TabStop = false;
            this.groupDevice.Text = "设备配置";
            // 
            // txtRetryDelay
            // 
            this.txtRetryDelay.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.txtRetryDelay.Location = new System.Drawing.Point(170, 235);
            this.txtRetryDelay.Name = "txtRetryDelay";
            this.txtRetryDelay.Size = new System.Drawing.Size(100, 23);
            this.txtRetryDelay.TabIndex = 13;
            // 
            // lblRetryDelay
            // 
            this.lblRetryDelay.AutoSize = true;
            this.lblRetryDelay.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblRetryDelay.Location = new System.Drawing.Point(20, 238);
            this.lblRetryDelay.Name = "lblRetryDelay";
            this.lblRetryDelay.Size = new System.Drawing.Size(116, 17);
            this.lblRetryDelay.TabIndex = 12;
            this.lblRetryDelay.Text = "重试延迟(毫秒)：";
            // 
            // txtRetryCount
            // 
            this.txtRetryCount.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.txtRetryCount.Location = new System.Drawing.Point(170, 200);
            this.txtRetryCount.Name = "txtRetryCount";
            this.txtRetryCount.Size = new System.Drawing.Size(100, 23);
            this.txtRetryCount.TabIndex = 11;
            // 
            // lblRetryCount
            // 
            this.lblRetryCount.AutoSize = true;
            this.lblRetryCount.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblRetryCount.Location = new System.Drawing.Point(20, 203);
            this.lblRetryCount.Name = "lblRetryCount";
            this.lblRetryCount.Size = new System.Drawing.Size(80, 17);
            this.lblRetryCount.TabIndex = 10;
            this.lblRetryCount.Text = "重试次数(次)：";
            // 
            // txtReadTimeout
            // 
            this.txtReadTimeout.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.txtReadTimeout.Location = new System.Drawing.Point(170, 165);
            this.txtReadTimeout.Name = "txtReadTimeout";
            this.txtReadTimeout.Size = new System.Drawing.Size(100, 23);
            this.txtReadTimeout.TabIndex = 9;
            // 
            // lblReadTimeout
            // 
            this.lblReadTimeout.AutoSize = true;
            this.lblReadTimeout.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblReadTimeout.Location = new System.Drawing.Point(20, 168);
            this.lblReadTimeout.Name = "lblReadTimeout";
            this.lblReadTimeout.Size = new System.Drawing.Size(116, 17);
            this.lblReadTimeout.TabIndex = 8;
            this.lblReadTimeout.Text = "读取超时(毫秒)：";
            // 
            // txtConnectionTimeout
            // 
            this.txtConnectionTimeout.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.txtConnectionTimeout.Location = new System.Drawing.Point(170, 130);
            this.txtConnectionTimeout.Name = "txtConnectionTimeout";
            this.txtConnectionTimeout.Size = new System.Drawing.Size(100, 23);
            this.txtConnectionTimeout.TabIndex = 7;
            // 
            // lblConnectionTimeout
            // 
            this.lblConnectionTimeout.AutoSize = true;
            this.lblConnectionTimeout.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblConnectionTimeout.Location = new System.Drawing.Point(20, 133);
            this.lblConnectionTimeout.Name = "lblConnectionTimeout";
            this.lblConnectionTimeout.Size = new System.Drawing.Size(116, 17);
            this.lblConnectionTimeout.TabIndex = 6;
            this.lblConnectionTimeout.Text = "连接超时(毫秒)：";
            // 
            // txtUnitId
            // 
            this.txtUnitId.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.txtUnitId.Location = new System.Drawing.Point(170, 95);
            this.txtUnitId.Name = "txtUnitId";
            this.txtUnitId.Size = new System.Drawing.Size(100, 23);
            this.txtUnitId.TabIndex = 5;
            // 
            // lblUnitId
            // 
            this.lblUnitId.AutoSize = true;
            this.lblUnitId.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblUnitId.Location = new System.Drawing.Point(20, 98);
            this.lblUnitId.Name = "lblUnitId";
            this.lblUnitId.Size = new System.Drawing.Size(56, 17);
            this.lblUnitId.TabIndex = 4;
            this.lblUnitId.Text = "Unit ID：";
            // 
            // txtPort
            // 
            this.txtPort.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.txtPort.Location = new System.Drawing.Point(170, 60);
            this.txtPort.Name = "txtPort";
            this.txtPort.Size = new System.Drawing.Size(100, 23);
            this.txtPort.TabIndex = 3;
            // 
            // lblPort
            // 
            this.lblPort.AutoSize = true;
            this.lblPort.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblPort.Location = new System.Drawing.Point(20, 63);
            this.lblPort.Name = "lblPort";
            this.lblPort.Size = new System.Drawing.Size(44, 17);
            this.lblPort.TabIndex = 2;
            this.lblPort.Text = "端口：";
            // 
            // txtIP
            // 
            this.txtIP.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.txtIP.Location = new System.Drawing.Point(170, 25);
            this.txtIP.Name = "txtIP";
            this.txtIP.Size = new System.Drawing.Size(200, 23);
            this.txtIP.TabIndex = 1;
            // 
            // lblIP
            // 
            this.lblIP.AutoSize = true;
            this.lblIP.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblIP.Location = new System.Drawing.Point(20, 28);
            this.lblIP.Name = "lblIP";
            this.lblIP.Size = new System.Drawing.Size(59, 17);
            this.lblIP.TabIndex = 0;
            this.lblIP.Text = "IP 地址：";
            // 
            // panelBottom
            // 
            this.panelBottom.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(250)))), ((int)(((byte)(250)))));
            this.panelBottom.Controls.Add(this.btnTestConnection);
            this.panelBottom.Controls.Add(this.btnReset);
            this.panelBottom.Controls.Add(this.btnSave);
            this.panelBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelBottom.Location = new System.Drawing.Point(0, 568);
            this.panelBottom.Name = "panelBottom";
            this.panelBottom.Padding = new System.Windows.Forms.Padding(20, 10, 20, 10);
            this.panelBottom.Size = new System.Drawing.Size(1040, 60);
            this.panelBottom.TabIndex = 2;
            // 
            // btnTestConnection
            // 
            this.btnTestConnection.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnTestConnection.Font = new System.Drawing.Font("微软雅黑", 10F);
            this.btnTestConnection.Location = new System.Drawing.Point(600, 13);
            this.btnTestConnection.Name = "btnTestConnection";
            this.btnTestConnection.Size = new System.Drawing.Size(120, 35);
            this.btnTestConnection.TabIndex = 2;
            this.btnTestConnection.Text = "测试连接";
            this.btnTestConnection.Type = AntdUI.TTypeMini.Default;
            this.btnTestConnection.Click += new System.EventHandler(this.btnTestConnection_Click);
            // 
            // btnReset
            // 
            this.btnReset.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnReset.Font = new System.Drawing.Font("微软雅黑", 10F);
            this.btnReset.Location = new System.Drawing.Point(780, 13);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(120, 35);
            this.btnReset.TabIndex = 1;
            this.btnReset.Text = "恢复默认";
            this.btnReset.Type = AntdUI.TTypeMini.Default;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // btnSave
            // 
            this.btnSave.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSave.Font = new System.Drawing.Font("微软雅黑", 10F);
            this.btnSave.Location = new System.Drawing.Point(900, 13);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(120, 35);
            this.btnSave.TabIndex = 0;
            this.btnSave.Text = "保存配置";
            this.btnSave.Type = AntdUI.TTypeMini.Primary;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // SystemSettingsPanel
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.panelContent);
            this.Controls.Add(this.panelBottom);
            this.Controls.Add(this.panelTop);
            this.Name = "SystemSettingsPanel";
            this.Size = new System.Drawing.Size(1040, 628);
            this.Load += new System.EventHandler(this.SystemSettingsPanel_Load);
            this.panelTop.ResumeLayout(false);
            this.panelContent.ResumeLayout(false);
            this.groupDatabase.ResumeLayout(false);
            this.groupDatabase.PerformLayout();
            this.groupLogging.ResumeLayout(false);
            this.groupLogging.PerformLayout();
            this.groupMeasurement.ResumeLayout(false);
            this.groupMeasurement.PerformLayout();
            this.groupDevice.ResumeLayout(false);
            this.groupDevice.PerformLayout();
            this.panelBottom.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelTop;
        private AntdUI.Label lblTitle;
        private System.Windows.Forms.Panel panelContent;
        private System.Windows.Forms.GroupBox groupDevice;
        private System.Windows.Forms.Label lblIP;
        private System.Windows.Forms.TextBox txtIP;
        private System.Windows.Forms.Label lblPort;
        private System.Windows.Forms.TextBox txtPort;
        private System.Windows.Forms.Label lblUnitId;
        private System.Windows.Forms.TextBox txtUnitId;
        private System.Windows.Forms.Label lblConnectionTimeout;
        private System.Windows.Forms.TextBox txtConnectionTimeout;
        private System.Windows.Forms.Label lblReadTimeout;
        private System.Windows.Forms.TextBox txtReadTimeout;
        private System.Windows.Forms.Label lblRetryCount;
        private System.Windows.Forms.TextBox txtRetryCount;
        private System.Windows.Forms.Label lblRetryDelay;
        private System.Windows.Forms.TextBox txtRetryDelay;
        private System.Windows.Forms.GroupBox groupMeasurement;
        private System.Windows.Forms.Label lblMeasureWindow;
        private System.Windows.Forms.TextBox txtMeasureWindow;
        private System.Windows.Forms.Label lblSamplingInterval;
        private System.Windows.Forms.TextBox txtSamplingInterval;
        private System.Windows.Forms.GroupBox groupLogging;
        private System.Windows.Forms.Label lblLogLevel;
        private System.Windows.Forms.ComboBox cmbLogLevel;
        private System.Windows.Forms.Label lblLogDirectory;
        private System.Windows.Forms.TextBox txtLogDirectory;
        private AntdUI.Button btnBrowseLog;
        private System.Windows.Forms.Label lblMaxLogFileDays;
        private System.Windows.Forms.TextBox txtMaxLogFileDays;
        private System.Windows.Forms.GroupBox groupDatabase;
        private System.Windows.Forms.Label lblDatabasePath;
        private System.Windows.Forms.TextBox txtDatabasePath;
        private AntdUI.Button btnBrowseDb;
        private System.Windows.Forms.Panel panelBottom;
        private AntdUI.Button btnSave;
        private AntdUI.Button btnReset;
        private AntdUI.Button btnTestConnection;
    }
}
