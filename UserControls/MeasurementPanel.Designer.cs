namespace RunoutInspection.UserControls
{
    partial class MeasurementPanel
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
            this.panelSpec = new System.Windows.Forms.Panel();
            this.lblToleranceRange = new AntdUI.Label();
            this.lblSpecTitle = new AntdUI.Label();
            this.selectBitSpec = new AntdUI.Select();
            this.panelConnection = new System.Windows.Forms.Panel();
            this.lblConnectionStatus = new AntdUI.Label();
            this.btnConnect = new AntdUI.Button();
            this.panelControl = new System.Windows.Forms.Panel();
            this.btnStopMeasure = new AntdUI.Button();
            this.btnStartMeasure = new AntdUI.Button();
            this.panelMeasureValue = new System.Windows.Forms.Panel();
            this.lblRunoutValue = new AntdUI.Label();
            this.lblRunoutTitle = new AntdUI.Label();
            this.lblMinValue = new AntdUI.Label();
            this.lblMinTitle = new AntdUI.Label();
            this.lblMaxValue = new AntdUI.Label();
            this.lblMaxTitle = new AntdUI.Label();
            this.lblMeasureTitle = new AntdUI.Label();
            this.panelResult = new System.Windows.Forms.Panel();
            this.lblResultRange = new AntdUI.Label();
            this.lblResultText = new AntdUI.Label();
            this.lblResultTitle = new AntdUI.Label();
            this.panelActions = new System.Windows.Forms.Panel();
            this.btnExport = new AntdUI.Button();
            this.btnClear = new AntdUI.Button();
            this.btnSave = new AntdUI.Button();
            this.panelSpec.SuspendLayout();
            this.panelConnection.SuspendLayout();
            this.panelControl.SuspendLayout();
            this.panelMeasureValue.SuspendLayout();
            this.panelResult.SuspendLayout();
            this.panelActions.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelSpec
            // 
            this.panelSpec.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(250)))), ((int)(((byte)(250)))));
            this.panelSpec.Controls.Add(this.lblToleranceRange);
            this.panelSpec.Controls.Add(this.lblSpecTitle);
            this.panelSpec.Controls.Add(this.selectBitSpec);
            this.panelSpec.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelSpec.Location = new System.Drawing.Point(0, 0);
            this.panelSpec.Name = "panelSpec";
            this.panelSpec.Padding = new System.Windows.Forms.Padding(20, 15, 20, 15);
            this.panelSpec.Size = new System.Drawing.Size(1040, 70);
            this.panelSpec.TabIndex = 0;
            // 
            // lblToleranceRange
            // 
            this.lblToleranceRange.Font = new System.Drawing.Font("微软雅黑", 11F);
            this.lblToleranceRange.ForeColor = System.Drawing.Color.Gray;
            this.lblToleranceRange.Location = new System.Drawing.Point(480, 20);
            this.lblToleranceRange.Name = "lblToleranceRange";
            this.lblToleranceRange.Size = new System.Drawing.Size(400, 30);
            this.lblToleranceRange.TabIndex = 2;
            this.lblToleranceRange.Text = "允差范围：0.0000 ~ 0.0800 mm";
            this.lblToleranceRange.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblSpecTitle
            // 
            this.lblSpecTitle.Font = new System.Drawing.Font("微软雅黑", 11F);
            this.lblSpecTitle.Location = new System.Drawing.Point(20, 20);
            this.lblSpecTitle.Name = "lblSpecTitle";
            this.lblSpecTitle.Size = new System.Drawing.Size(100, 30);
            this.lblSpecTitle.TabIndex = 1;
            this.lblSpecTitle.Text = "批头规格：";
            this.lblSpecTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // selectBitSpec
            // 
            this.selectBitSpec.Font = new System.Drawing.Font("微软雅黑", 11F);
            this.selectBitSpec.Location = new System.Drawing.Point(120, 20);
            this.selectBitSpec.Name = "selectBitSpec";
            this.selectBitSpec.Size = new System.Drawing.Size(320, 30);
            this.selectBitSpec.TabIndex = 0;
            // 
            // panelConnection
            // 
            this.panelConnection.BackColor = System.Drawing.Color.White;
            this.panelConnection.Controls.Add(this.lblConnectionStatus);
            this.panelConnection.Controls.Add(this.btnConnect);
            this.panelConnection.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelConnection.Location = new System.Drawing.Point(0, 70);
            this.panelConnection.Name = "panelConnection";
            this.panelConnection.Padding = new System.Windows.Forms.Padding(20, 10, 20, 10);
            this.panelConnection.Size = new System.Drawing.Size(1040, 60);
            this.panelConnection.TabIndex = 1;
            // 
            // lblConnectionStatus
            // 
            this.lblConnectionStatus.Font = new System.Drawing.Font("微软雅黑", 11F);
            this.lblConnectionStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(34)))), ((int)(((byte)(45)))));
            this.lblConnectionStatus.Location = new System.Drawing.Point(250, 15);
            this.lblConnectionStatus.Name = "lblConnectionStatus";
            this.lblConnectionStatus.Size = new System.Drawing.Size(200, 30);
            this.lblConnectionStatus.TabIndex = 1;
            this.lblConnectionStatus.Text = "状态：○ 未连接";
            this.lblConnectionStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnConnect
            // 
            this.btnConnect.Font = new System.Drawing.Font("微软雅黑", 11F);
            this.btnConnect.Location = new System.Drawing.Point(20, 15);
            this.btnConnect.Name = "btnConnect";
            this.btnConnect.Size = new System.Drawing.Size(200, 35);
            this.btnConnect.TabIndex = 0;
            this.btnConnect.Text = "连接传感器";
            this.btnConnect.Type = AntdUI.TTypeMini.Default;
            this.btnConnect.Click += new System.EventHandler(this.btnConnect_Click);
            // 
            // panelControl
            // 
            this.panelControl.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(250)))), ((int)(((byte)(250)))));
            this.panelControl.Controls.Add(this.btnStopMeasure);
            this.panelControl.Controls.Add(this.btnStartMeasure);
            this.panelControl.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelControl.Location = new System.Drawing.Point(0, 130);
            this.panelControl.Name = "panelControl";
            this.panelControl.Padding = new System.Windows.Forms.Padding(20, 10, 20, 10);
            this.panelControl.Size = new System.Drawing.Size(1040, 60);
            this.panelControl.TabIndex = 2;
            // 
            // btnStopMeasure
            // 
            this.btnStopMeasure.Enabled = false;
            this.btnStopMeasure.Font = new System.Drawing.Font("微软雅黑", 11F);
            this.btnStopMeasure.Location = new System.Drawing.Point(240, 15);
            this.btnStopMeasure.Name = "btnStopMeasure";
            this.btnStopMeasure.Size = new System.Drawing.Size(200, 35);
            this.btnStopMeasure.TabIndex = 1;
            this.btnStopMeasure.Text = "停止测量";
            this.btnStopMeasure.Type = AntdUI.TTypeMini.Default;
            this.btnStopMeasure.Click += new System.EventHandler(this.btnStopMeasure_Click);
            // 
            // btnStartMeasure
            // 
            this.btnStartMeasure.Enabled = false;
            this.btnStartMeasure.Font = new System.Drawing.Font("微软雅黑", 11F);
            this.btnStartMeasure.Location = new System.Drawing.Point(20, 15);
            this.btnStartMeasure.Name = "btnStartMeasure";
            this.btnStartMeasure.Size = new System.Drawing.Size(200, 35);
            this.btnStartMeasure.TabIndex = 0;
            this.btnStartMeasure.Text = "开始测量";
            this.btnStartMeasure.Type = AntdUI.TTypeMini.Primary;
            this.btnStartMeasure.Click += new System.EventHandler(this.btnStartMeasure_Click);
            // 
            // panelMeasureValue
            // 
            this.panelMeasureValue.BackColor = System.Drawing.Color.White;
            this.panelMeasureValue.Controls.Add(this.lblRunoutValue);
            this.panelMeasureValue.Controls.Add(this.lblRunoutTitle);
            this.panelMeasureValue.Controls.Add(this.lblMinValue);
            this.panelMeasureValue.Controls.Add(this.lblMinTitle);
            this.panelMeasureValue.Controls.Add(this.lblMaxValue);
            this.panelMeasureValue.Controls.Add(this.lblMaxTitle);
            this.panelMeasureValue.Controls.Add(this.lblMeasureTitle);
            this.panelMeasureValue.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelMeasureValue.Location = new System.Drawing.Point(0, 190);
            this.panelMeasureValue.Name = "panelMeasureValue";
            this.panelMeasureValue.Padding = new System.Windows.Forms.Padding(20);
            this.panelMeasureValue.Size = new System.Drawing.Size(1040, 200);
            this.panelMeasureValue.TabIndex = 3;
            // 
            // lblRunoutValue
            // 
            this.lblRunoutValue.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(245)))), ((int)(((byte)(245)))));
            this.lblRunoutValue.Font = new System.Drawing.Font("Consolas", 16F, System.Drawing.FontStyle.Bold);
            this.lblRunoutValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(144)))), ((int)(((byte)(255)))));
            this.lblRunoutValue.Location = new System.Drawing.Point(250, 140);
            this.lblRunoutValue.Name = "lblRunoutValue";
            this.lblRunoutValue.Size = new System.Drawing.Size(300, 40);
            this.lblRunoutValue.TabIndex = 6;
            this.lblRunoutValue.Text = "0.0000 mm";
            this.lblRunoutValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblRunoutTitle
            // 
            this.lblRunoutTitle.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Bold);
            this.lblRunoutTitle.Location = new System.Drawing.Point(30, 140);
            this.lblRunoutTitle.Name = "lblRunoutTitle";
            this.lblRunoutTitle.Size = new System.Drawing.Size(200, 40);
            this.lblRunoutTitle.TabIndex = 5;
            this.lblRunoutTitle.Text = "偏摆度 (P-P)：";
            this.lblRunoutTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblMinValue
            // 
            this.lblMinValue.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(245)))), ((int)(((byte)(245)))));
            this.lblMinValue.Font = new System.Drawing.Font("Consolas", 14F);
            this.lblMinValue.Location = new System.Drawing.Point(250, 90);
            this.lblMinValue.Name = "lblMinValue";
            this.lblMinValue.Size = new System.Drawing.Size(300, 35);
            this.lblMinValue.TabIndex = 4;
            this.lblMinValue.Text = "0.0000 mm";
            this.lblMinValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblMinTitle
            // 
            this.lblMinTitle.Font = new System.Drawing.Font("微软雅黑", 11F);
            this.lblMinTitle.Location = new System.Drawing.Point(30, 90);
            this.lblMinTitle.Name = "lblMinTitle";
            this.lblMinTitle.Size = new System.Drawing.Size(200, 35);
            this.lblMinTitle.TabIndex = 3;
            this.lblMinTitle.Text = "谷值 (Min)：";
            this.lblMinTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblMaxValue
            // 
            this.lblMaxValue.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(245)))), ((int)(((byte)(245)))));
            this.lblMaxValue.Font = new System.Drawing.Font("Consolas", 14F);
            this.lblMaxValue.Location = new System.Drawing.Point(250, 45);
            this.lblMaxValue.Name = "lblMaxValue";
            this.lblMaxValue.Size = new System.Drawing.Size(300, 35);
            this.lblMaxValue.TabIndex = 2;
            this.lblMaxValue.Text = "0.0000 mm";
            this.lblMaxValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblMaxTitle
            // 
            this.lblMaxTitle.Font = new System.Drawing.Font("微软雅黑", 11F);
            this.lblMaxTitle.Location = new System.Drawing.Point(30, 45);
            this.lblMaxTitle.Name = "lblMaxTitle";
            this.lblMaxTitle.Size = new System.Drawing.Size(200, 35);
            this.lblMaxTitle.TabIndex = 1;
            this.lblMaxTitle.Text = "峰值 (Max)：";
            this.lblMaxTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblMeasureTitle
            // 
            this.lblMeasureTitle.Font = new System.Drawing.Font("微软雅黑", 11F, System.Drawing.FontStyle.Bold);
            this.lblMeasureTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(144)))), ((int)(((byte)(255)))));
            this.lblMeasureTitle.Location = new System.Drawing.Point(20, 10);
            this.lblMeasureTitle.Name = "lblMeasureTitle";
            this.lblMeasureTitle.Size = new System.Drawing.Size(300, 30);
            this.lblMeasureTitle.TabIndex = 0;
            this.lblMeasureTitle.Text = "📊 测量值显示";
            this.lblMeasureTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panelResult
            // 
            this.panelResult.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(250)))), ((int)(((byte)(250)))));
            this.panelResult.Controls.Add(this.lblResultRange);
            this.panelResult.Controls.Add(this.lblResultText);
            this.panelResult.Controls.Add(this.lblResultTitle);
            this.panelResult.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelResult.Location = new System.Drawing.Point(0, 390);
            this.panelResult.Name = "panelResult";
            this.panelResult.Padding = new System.Windows.Forms.Padding(20);
            this.panelResult.Size = new System.Drawing.Size(1040, 130);
            this.panelResult.TabIndex = 4;
            // 
            // lblResultRange
            // 
            this.lblResultRange.Font = new System.Drawing.Font("微软雅黑", 10F);
            this.lblResultRange.ForeColor = System.Drawing.Color.Gray;
            this.lblResultRange.Location = new System.Drawing.Point(30, 85);
            this.lblResultRange.Name = "lblResultRange";
            this.lblResultRange.Size = new System.Drawing.Size(600, 30);
            this.lblResultRange.TabIndex = 2;
            this.lblResultRange.Text = "允差范围：0.0000 ~ 0.0800 mm";
            this.lblResultRange.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblResultText
            // 
            this.lblResultText.Font = new System.Drawing.Font("微软雅黑", 20F, System.Drawing.FontStyle.Bold);
            this.lblResultText.ForeColor = System.Drawing.Color.Gray;
            this.lblResultText.Location = new System.Drawing.Point(30, 40);
            this.lblResultText.Name = "lblResultText";
            this.lblResultText.Size = new System.Drawing.Size(600, 45);
            this.lblResultText.TabIndex = 1;
            this.lblResultText.Text = "－－－";
            this.lblResultText.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblResultTitle
            // 
            this.lblResultTitle.Font = new System.Drawing.Font("微软雅黑", 11F, System.Drawing.FontStyle.Bold);
            this.lblResultTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(144)))), ((int)(((byte)(255)))));
            this.lblResultTitle.Location = new System.Drawing.Point(20, 10);
            this.lblResultTitle.Name = "lblResultTitle";
            this.lblResultTitle.Size = new System.Drawing.Size(300, 30);
            this.lblResultTitle.TabIndex = 0;
            this.lblResultTitle.Text = "📋 判定结果";
            this.lblResultTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panelActions
            // 
            this.panelActions.BackColor = System.Drawing.Color.White;
            this.panelActions.Controls.Add(this.btnExport);
            this.panelActions.Controls.Add(this.btnClear);
            this.panelActions.Controls.Add(this.btnSave);
            this.panelActions.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelActions.Location = new System.Drawing.Point(0, 520);
            this.panelActions.Name = "panelActions";
            this.panelActions.Padding = new System.Windows.Forms.Padding(20, 15, 20, 15);
            this.panelActions.Size = new System.Drawing.Size(1040, 70);
            this.panelActions.TabIndex = 5;
            // 
            // btnExport
            // 
            this.btnExport.Enabled = false;
            this.btnExport.Font = new System.Drawing.Font("微软雅黑", 11F);
            this.btnExport.Location = new System.Drawing.Point(460, 17);
            this.btnExport.Name = "btnExport";
            this.btnExport.Size = new System.Drawing.Size(200, 35);
            this.btnExport.TabIndex = 2;
            this.btnExport.Text = "导出 CSV";
            this.btnExport.Type = AntdUI.TTypeMini.Default;
            this.btnExport.Click += new System.EventHandler(this.btnExport_Click);
            // 
            // btnClear
            // 
            this.btnClear.Font = new System.Drawing.Font("微软雅黑", 11F);
            this.btnClear.Location = new System.Drawing.Point(240, 17);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(200, 35);
            this.btnClear.TabIndex = 1;
            this.btnClear.Text = "清除";
            this.btnClear.Type = AntdUI.TTypeMini.Default;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // btnSave
            // 
            this.btnSave.Enabled = false;
            this.btnSave.Font = new System.Drawing.Font("微软雅黑", 11F);
            this.btnSave.Location = new System.Drawing.Point(20, 17);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(200, 35);
            this.btnSave.TabIndex = 0;
            this.btnSave.Text = "保存数据";
            this.btnSave.Type = AntdUI.TTypeMini.Primary;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // MeasurementPanel
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.panelActions);
            this.Controls.Add(this.panelResult);
            this.Controls.Add(this.panelMeasureValue);
            this.Controls.Add(this.panelControl);
            this.Controls.Add(this.panelConnection);
            this.Controls.Add(this.panelSpec);
            this.Name = "MeasurementPanel";
            this.Size = new System.Drawing.Size(1040, 628);
            this.Load += new System.EventHandler(this.MeasurementPanel_Load);
            this.panelSpec.ResumeLayout(false);
            this.panelConnection.ResumeLayout(false);
            this.panelControl.ResumeLayout(false);
            this.panelMeasureValue.ResumeLayout(false);
            this.panelResult.ResumeLayout(false);
            this.panelActions.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelSpec;
        private AntdUI.Label lblSpecTitle;
        private AntdUI.Select selectBitSpec;
        private AntdUI.Label lblToleranceRange;
        private System.Windows.Forms.Panel panelConnection;
        private AntdUI.Button btnConnect;
        private AntdUI.Label lblConnectionStatus;
        private System.Windows.Forms.Panel panelControl;
        private AntdUI.Button btnStartMeasure;
        private AntdUI.Button btnStopMeasure;
        private System.Windows.Forms.Panel panelMeasureValue;
        private AntdUI.Label lblMeasureTitle;
        private AntdUI.Label lblMaxTitle;
        private AntdUI.Label lblMaxValue;
        private AntdUI.Label lblMinTitle;
        private AntdUI.Label lblMinValue;
        private AntdUI.Label lblRunoutTitle;
        private AntdUI.Label lblRunoutValue;
        private System.Windows.Forms.Panel panelResult;
        private AntdUI.Label lblResultTitle;
        private AntdUI.Label lblResultText;
        private AntdUI.Label lblResultRange;
        private System.Windows.Forms.Panel panelActions;
        private AntdUI.Button btnSave;
        private AntdUI.Button btnClear;
        private AntdUI.Button btnExport;
    }
}
