namespace RunoutInspection.UI
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.panelTop = new System.Windows.Forms.Panel();
            this.lblCurrentTime = new AntdUI.Label();
            this.lblConnectionStatus = new AntdUI.Label();
            this.lblTitle = new AntdUI.Label();
            this.panelLeft = new System.Windows.Forms.Panel();
            this.btnSystemSettings = new AntdUI.Button();
            this.btnHistoryQuery = new AntdUI.Button();
            this.btnSpecManagement = new AntdUI.Button();
            this.btnRealTimeMeasure = new AntdUI.Button();
            this.panelCenter = new System.Windows.Forms.Panel();
            this.panelBottom = new System.Windows.Forms.Panel();
            this.lblVersion = new AntdUI.Label();
            this.lblLastOperation = new AntdUI.Label();
            this.lblStatus = new AntdUI.Label();
            this.timerUI = new System.Windows.Forms.Timer(this.components);
            this.panelTop.SuspendLayout();
            this.panelLeft.SuspendLayout();
            this.panelBottom.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelTop
            // 
            this.panelTop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(144)))), ((int)(((byte)(255)))));
            this.panelTop.Controls.Add(this.lblCurrentTime);
            this.panelTop.Controls.Add(this.lblConnectionStatus);
            this.panelTop.Controls.Add(this.lblTitle);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Location = new System.Drawing.Point(0, 0);
            this.panelTop.Name = "panelTop";
            this.panelTop.Size = new System.Drawing.Size(1280, 60);
            this.panelTop.TabIndex = 0;
            // 
            // lblCurrentTime
            // 
            this.lblCurrentTime.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblCurrentTime.BackColor = System.Drawing.Color.Transparent;
            this.lblCurrentTime.Font = new System.Drawing.Font("微软雅黑", 10F);
            this.lblCurrentTime.ForeColor = System.Drawing.Color.White;
            this.lblCurrentTime.Location = new System.Drawing.Point(1080, 15);
            this.lblCurrentTime.Name = "lblCurrentTime";
            this.lblCurrentTime.Size = new System.Drawing.Size(180, 30);
            this.lblCurrentTime.TabIndex = 2;
            this.lblCurrentTime.Text = "2025-11-27 10:00:00";
            this.lblCurrentTime.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblConnectionStatus
            // 
            this.lblConnectionStatus.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblConnectionStatus.BackColor = System.Drawing.Color.Transparent;
            this.lblConnectionStatus.Font = new System.Drawing.Font("微软雅黑", 10F);
            this.lblConnectionStatus.ForeColor = System.Drawing.Color.White;
            this.lblConnectionStatus.Location = new System.Drawing.Point(920, 15);
            this.lblConnectionStatus.Name = "lblConnectionStatus";
            this.lblConnectionStatus.Size = new System.Drawing.Size(150, 30);
            this.lblConnectionStatus.TabIndex = 1;
            this.lblConnectionStatus.Text = "● 已连接";
            this.lblConnectionStatus.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTitle
            // 
            this.lblTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblTitle.Font = new System.Drawing.Font("微软雅黑", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(20, 10);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(400, 40);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "🔧 螺丝偏摆度检测系统";
            // 
            // panelLeft
            // 
            this.panelLeft.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(242)))), ((int)(((byte)(245)))));
            this.panelLeft.Controls.Add(this.btnSystemSettings);
            this.panelLeft.Controls.Add(this.btnHistoryQuery);
            this.panelLeft.Controls.Add(this.btnSpecManagement);
            this.panelLeft.Controls.Add(this.btnRealTimeMeasure);
            this.panelLeft.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelLeft.Location = new System.Drawing.Point(0, 60);
            this.panelLeft.Name = "panelLeft";
            this.panelLeft.Padding = new System.Windows.Forms.Padding(10);
            this.panelLeft.Size = new System.Drawing.Size(200, 668);
            this.panelLeft.TabIndex = 1;
            // 
            // btnSystemSettings
            // 
            this.btnSystemSettings.BackColor = System.Drawing.Color.Transparent;
            this.btnSystemSettings.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnSystemSettings.Font = new System.Drawing.Font("微软雅黑", 11F);
            this.btnSystemSettings.Location = new System.Drawing.Point(10, 160);
            this.btnSystemSettings.Name = "btnSystemSettings";
            this.btnSystemSettings.Size = new System.Drawing.Size(180, 50);
            this.btnSystemSettings.TabIndex = 3;
            this.btnSystemSettings.Text = "⚙️ 系统设置";
            this.btnSystemSettings.Click += new System.EventHandler(this.btnSystemSettings_Click);
            // 
            // btnHistoryQuery
            // 
            this.btnHistoryQuery.BackColor = System.Drawing.Color.Transparent;
            this.btnHistoryQuery.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnHistoryQuery.Font = new System.Drawing.Font("微软雅黑", 11F);
            this.btnHistoryQuery.Location = new System.Drawing.Point(10, 110);
            this.btnHistoryQuery.Name = "btnHistoryQuery";
            this.btnHistoryQuery.Size = new System.Drawing.Size(180, 50);
            this.btnHistoryQuery.TabIndex = 2;
            this.btnHistoryQuery.Text = "📊 历史查询";
            this.btnHistoryQuery.Click += new System.EventHandler(this.btnHistoryQuery_Click);
            // 
            // btnSpecManagement
            // 
            this.btnSpecManagement.BackColor = System.Drawing.Color.Transparent;
            this.btnSpecManagement.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnSpecManagement.Font = new System.Drawing.Font("微软雅黑", 11F);
            this.btnSpecManagement.Location = new System.Drawing.Point(10, 60);
            this.btnSpecManagement.Name = "btnSpecManagement";
            this.btnSpecManagement.Size = new System.Drawing.Size(180, 50);
            this.btnSpecManagement.TabIndex = 1;
            this.btnSpecManagement.Text = "📝 规格管理";
            this.btnSpecManagement.Click += new System.EventHandler(this.btnSpecManagement_Click);
            // 
            // btnRealTimeMeasure
            // 
            this.btnRealTimeMeasure.BackColor = System.Drawing.Color.Transparent;
            this.btnRealTimeMeasure.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnRealTimeMeasure.Font = new System.Drawing.Font("微软雅黑", 11F);
            this.btnRealTimeMeasure.Location = new System.Drawing.Point(10, 10);
            this.btnRealTimeMeasure.Name = "btnRealTimeMeasure";
            this.btnRealTimeMeasure.Size = new System.Drawing.Size(180, 50);
            this.btnRealTimeMeasure.TabIndex = 0;
            this.btnRealTimeMeasure.Text = "📈 实时测量";
            this.btnRealTimeMeasure.Type = AntdUI.TTypeMini.Primary;
            this.btnRealTimeMeasure.Click += new System.EventHandler(this.btnRealTimeMeasure_Click);
            // 
            // panelCenter
            // 
            this.panelCenter.BackColor = System.Drawing.Color.White;
            this.panelCenter.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelCenter.Location = new System.Drawing.Point(200, 60);
            this.panelCenter.Name = "panelCenter";
            this.panelCenter.Padding = new System.Windows.Forms.Padding(20);
            this.panelCenter.Size = new System.Drawing.Size(1080, 668);
            this.panelCenter.TabIndex = 2;
            // 
            // panelBottom
            // 
            this.panelBottom.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(250)))), ((int)(((byte)(250)))));
            this.panelBottom.Controls.Add(this.lblVersion);
            this.panelBottom.Controls.Add(this.lblLastOperation);
            this.panelBottom.Controls.Add(this.lblStatus);
            this.panelBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelBottom.Location = new System.Drawing.Point(0, 728);
            this.panelBottom.Name = "panelBottom";
            this.panelBottom.Size = new System.Drawing.Size(1280, 40);
            this.panelBottom.TabIndex = 3;
            // 
            // lblVersion
            // 
            this.lblVersion.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.lblVersion.BackColor = System.Drawing.Color.Transparent;
            this.lblVersion.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblVersion.ForeColor = System.Drawing.Color.Gray;
            this.lblVersion.Location = new System.Drawing.Point(1140, 5);
            this.lblVersion.Name = "lblVersion";
            this.lblVersion.Size = new System.Drawing.Size(120, 30);
            this.lblVersion.TabIndex = 2;
            this.lblVersion.Text = "版本：1.0.0";
            this.lblVersion.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblLastOperation
            // 
            this.lblLastOperation.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.lblLastOperation.BackColor = System.Drawing.Color.Transparent;
            this.lblLastOperation.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblLastOperation.ForeColor = System.Drawing.Color.Gray;
            this.lblLastOperation.Location = new System.Drawing.Point(440, 5);
            this.lblLastOperation.Name = "lblLastOperation";
            this.lblLastOperation.Size = new System.Drawing.Size(400, 30);
            this.lblLastOperation.TabIndex = 1;
            this.lblLastOperation.Text = "最后操作：无";
            this.lblLastOperation.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblStatus
            // 
            this.lblStatus.BackColor = System.Drawing.Color.Transparent;
            this.lblStatus.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblStatus.ForeColor = System.Drawing.Color.Gray;
            this.lblStatus.Location = new System.Drawing.Point(20, 5);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(400, 30);
            this.lblStatus.TabIndex = 0;
            this.lblStatus.Text = "状态：就绪";
            // 
            // timerUI
            // 
            this.timerUI.Enabled = true;
            this.timerUI.Interval = 1000;
            this.timerUI.Tick += new System.EventHandler(this.timerUI_Tick);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1280, 768);
            this.Controls.Add(this.panelCenter);
            this.Controls.Add(this.panelLeft);
            this.Controls.Add(this.panelBottom);
            this.Controls.Add(this.panelTop);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.MinimumSize = new System.Drawing.Size(1024, 600);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "螺丝偏摆度检测系统 v1.0";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MainForm_FormClosing);
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.panelTop.ResumeLayout(false);
            this.panelLeft.ResumeLayout(false);
            this.panelBottom.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelTop;
        private AntdUI.Label lblTitle;
        private AntdUI.Label lblConnectionStatus;
        private AntdUI.Label lblCurrentTime;
        private System.Windows.Forms.Panel panelLeft;
        private AntdUI.Button btnRealTimeMeasure;
        private AntdUI.Button btnSpecManagement;
        private AntdUI.Button btnHistoryQuery;
        private AntdUI.Button btnSystemSettings;
        private System.Windows.Forms.Panel panelCenter;
        private System.Windows.Forms.Panel panelBottom;
        private AntdUI.Label lblStatus;
        private AntdUI.Label lblLastOperation;
        private AntdUI.Label lblVersion;
        private System.Windows.Forms.Timer timerUI;
    }
}