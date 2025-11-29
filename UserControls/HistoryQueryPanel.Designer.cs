namespace RunoutInspection.UserControls
{
    partial class HistoryQueryPanel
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.panelTop = new System.Windows.Forms.Panel();
            this.btnReset = new AntdUI.Button();
            this.btnQuery = new AntdUI.Button();
            this.cmbResult = new System.Windows.Forms.ComboBox();
            this.lblResult = new AntdUI.Label();
            this.cmbBitSpec = new System.Windows.Forms.ComboBox();
            this.lblBitSpec = new AntdUI.Label();
            this.dtpEndTime = new System.Windows.Forms.DateTimePicker();
            this.lblTo = new AntdUI.Label();
            this.dtpStartTime = new System.Windows.Forms.DateTimePicker();
            this.lblTimeRange = new AntdUI.Label();
            this.lblTitle = new AntdUI.Label();
            this.panelBottom = new System.Windows.Forms.Panel();
            this.btnExport = new AntdUI.Button();
            this.lblPageInfo = new AntdUI.Label();
            this.btnNextPage = new AntdUI.Button();
            this.btnPrevPage = new AntdUI.Button();
            this.lblStatistics = new AntdUI.Label();
            this.dataGridViewHistory = new System.Windows.Forms.DataGridView();
            this.panelTop.SuspendLayout();
            this.panelBottom.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewHistory)).BeginInit();
            this.SuspendLayout();
            // 
            // panelTop
            // 
            this.panelTop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(250)))), ((int)(((byte)(250)))));
            this.panelTop.Controls.Add(this.btnReset);
            this.panelTop.Controls.Add(this.btnQuery);
            this.panelTop.Controls.Add(this.cmbResult);
            this.panelTop.Controls.Add(this.lblResult);
            this.panelTop.Controls.Add(this.cmbBitSpec);
            this.panelTop.Controls.Add(this.lblBitSpec);
            this.panelTop.Controls.Add(this.dtpEndTime);
            this.panelTop.Controls.Add(this.lblTo);
            this.panelTop.Controls.Add(this.dtpStartTime);
            this.panelTop.Controls.Add(this.lblTimeRange);
            this.panelTop.Controls.Add(this.lblTitle);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Location = new System.Drawing.Point(0, 0);
            this.panelTop.Name = "panelTop";
            this.panelTop.Padding = new System.Windows.Forms.Padding(20, 15, 20, 15);
            this.panelTop.Size = new System.Drawing.Size(1040, 130);
            this.panelTop.TabIndex = 0;
            // 
            // btnReset
            // 
            this.btnReset.Font = new System.Drawing.Font("微软雅黑", 10F);
            this.btnReset.Location = new System.Drawing.Point(820, 80);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(100, 32);
            this.btnReset.TabIndex = 10;
            this.btnReset.Text = "重置";
            this.btnReset.Type = AntdUI.TTypeMini.Default;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // btnQuery
            // 
            this.btnQuery.Font = new System.Drawing.Font("微软雅黑", 10F);
            this.btnQuery.Location = new System.Drawing.Point(700, 80);
            this.btnQuery.Name = "btnQuery";
            this.btnQuery.Size = new System.Drawing.Size(100, 32);
            this.btnQuery.TabIndex = 9;
            this.btnQuery.Text = "查询";
            this.btnQuery.Type = AntdUI.TTypeMini.Primary;
            this.btnQuery.Click += new System.EventHandler(this.btnQuery_Click);
            // 
            // cmbResult
            // 
            this.cmbResult.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbResult.Font = new System.Drawing.Font("微软雅黑", 10F);
            this.cmbResult.FormattingEnabled = true;
            this.cmbResult.Location = new System.Drawing.Point(540, 83);
            this.cmbResult.Name = "cmbResult";
            this.cmbResult.Size = new System.Drawing.Size(120, 27);
            this.cmbResult.TabIndex = 8;
            // 
            // lblResult
            // 
            this.lblResult.Font = new System.Drawing.Font("微软雅黑", 10F);
            this.lblResult.Location = new System.Drawing.Point(460, 83);
            this.lblResult.Name = "lblResult";
            this.lblResult.Size = new System.Drawing.Size(70, 27);
            this.lblResult.TabIndex = 7;
            this.lblResult.Text = "结果：";
            this.lblResult.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cmbBitSpec
            // 
            this.cmbBitSpec.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbBitSpec.Font = new System.Drawing.Font("微软雅黑", 10F);
            this.cmbBitSpec.FormattingEnabled = true;
            this.cmbBitSpec.Location = new System.Drawing.Point(300, 83);
            this.cmbBitSpec.Name = "cmbBitSpec";
            this.cmbBitSpec.Size = new System.Drawing.Size(140, 27);
            this.cmbBitSpec.TabIndex = 6;
            // 
            // lblBitSpec
            // 
            this.lblBitSpec.Font = new System.Drawing.Font("微软雅黑", 10F);
            this.lblBitSpec.Location = new System.Drawing.Point(220, 83);
            this.lblBitSpec.Name = "lblBitSpec";
            this.lblBitSpec.Size = new System.Drawing.Size(70, 27);
            this.lblBitSpec.TabIndex = 5;
            this.lblBitSpec.Text = "规格：";
            this.lblBitSpec.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // dtpEndTime
            // 
            this.dtpEndTime.CalendarFont = new System.Drawing.Font("微软雅黑", 10F);
            this.dtpEndTime.Font = new System.Drawing.Font("微软雅黑", 10F);
            this.dtpEndTime.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpEndTime.Location = new System.Drawing.Point(540, 50);
            this.dtpEndTime.Name = "dtpEndTime";
            this.dtpEndTime.Size = new System.Drawing.Size(140, 25);
            this.dtpEndTime.TabIndex = 4;
            // 
            // lblTo
            // 
            this.lblTo.Font = new System.Drawing.Font("微软雅黑", 10F);
            this.lblTo.Location = new System.Drawing.Point(490, 48);
            this.lblTo.Name = "lblTo";
            this.lblTo.Size = new System.Drawing.Size(40, 27);
            this.lblTo.TabIndex = 3;
            this.lblTo.Text = "至";
            this.lblTo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // dtpStartTime
            // 
            this.dtpStartTime.CalendarFont = new System.Drawing.Font("微软雅黑", 10F);
            this.dtpStartTime.Font = new System.Drawing.Font("微软雅黑", 10F);
            this.dtpStartTime.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpStartTime.Location = new System.Drawing.Point(300, 50);
            this.dtpStartTime.Name = "dtpStartTime";
            this.dtpStartTime.Size = new System.Drawing.Size(140, 25);
            this.dtpStartTime.TabIndex = 2;
            // 
            // lblTimeRange
            // 
            this.lblTimeRange.Font = new System.Drawing.Font("微软雅黑", 10F);
            this.lblTimeRange.Location = new System.Drawing.Point(220, 48);
            this.lblTimeRange.Name = "lblTimeRange";
            this.lblTimeRange.Size = new System.Drawing.Size(70, 27);
            this.lblTimeRange.TabIndex = 1;
            this.lblTimeRange.Text = "时间：";
            this.lblTimeRange.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblTitle
            // 
            this.lblTitle.Font = new System.Drawing.Font("微软雅黑", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(144)))), ((int)(((byte)(255)))));
            this.lblTitle.Location = new System.Drawing.Point(20, 15);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(200, 30);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "📊 历史记录查询";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panelBottom
            // 
            this.panelBottom.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(250)))), ((int)(((byte)(250)))));
            this.panelBottom.Controls.Add(this.btnExport);
            this.panelBottom.Controls.Add(this.lblPageInfo);
            this.panelBottom.Controls.Add(this.btnNextPage);
            this.panelBottom.Controls.Add(this.btnPrevPage);
            this.panelBottom.Controls.Add(this.lblStatistics);
            this.panelBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelBottom.Location = new System.Drawing.Point(0, 568);
            this.panelBottom.Name = "panelBottom";
            this.panelBottom.Padding = new System.Windows.Forms.Padding(20, 10, 20, 10);
            this.panelBottom.Size = new System.Drawing.Size(1040, 60);
            this.panelBottom.TabIndex = 1;
            // 
            // btnExport
            // 
            this.btnExport.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnExport.Font = new System.Drawing.Font("微软雅黑", 10F);
            this.btnExport.Location = new System.Drawing.Point(900, 13);
            this.btnExport.Name = "btnExport";
            this.btnExport.Size = new System.Drawing.Size(120, 35);
            this.btnExport.TabIndex = 4;
            this.btnExport.Text = "导出 CSV";
            this.btnExport.Type = AntdUI.TTypeMini.Default;
            this.btnExport.Click += new System.EventHandler(this.btnExport_Click);
            // 
            // lblPageInfo
            // 
            this.lblPageInfo.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.lblPageInfo.Font = new System.Drawing.Font("微软雅黑", 10F);
            this.lblPageInfo.ForeColor = System.Drawing.Color.Gray;
            this.lblPageInfo.Location = new System.Drawing.Point(420, 13);
            this.lblPageInfo.Name = "lblPageInfo";
            this.lblPageInfo.Size = new System.Drawing.Size(200, 35);
            this.lblPageInfo.TabIndex = 3;
            this.lblPageInfo.Text = "第 1 / 1 页";
            this.lblPageInfo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnNextPage
            // 
            this.btnNextPage.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.btnNextPage.Font = new System.Drawing.Font("微软雅黑", 10F);
            this.btnNextPage.Location = new System.Drawing.Point(640, 13);
            this.btnNextPage.Name = "btnNextPage";
            this.btnNextPage.Size = new System.Drawing.Size(100, 35);
            this.btnNextPage.TabIndex = 2;
            this.btnNextPage.Text = "下一页 >";
            this.btnNextPage.Type = AntdUI.TTypeMini.Default;
            this.btnNextPage.Click += new System.EventHandler(this.btnNextPage_Click);
            // 
            // btnPrevPage
            // 
            this.btnPrevPage.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.btnPrevPage.Font = new System.Drawing.Font("微软雅黑", 10F);
            this.btnPrevPage.Location = new System.Drawing.Point(300, 13);
            this.btnPrevPage.Name = "btnPrevPage";
            this.btnPrevPage.Size = new System.Drawing.Size(100, 35);
            this.btnPrevPage.TabIndex = 1;
            this.btnPrevPage.Text = "< 上一页";
            this.btnPrevPage.Type = AntdUI.TTypeMini.Default;
            this.btnPrevPage.Click += new System.EventHandler(this.btnPrevPage_Click);
            // 
            // lblStatistics
            // 
            this.lblStatistics.Dock = System.Windows.Forms.DockStyle.Left;
            this.lblStatistics.Font = new System.Drawing.Font("微软雅黑", 10F);
            this.lblStatistics.ForeColor = System.Drawing.Color.Gray;
            this.lblStatistics.Location = new System.Drawing.Point(20, 10);
            this.lblStatistics.Name = "lblStatistics";
            this.lblStatistics.Size = new System.Drawing.Size(250, 40);
            this.lblStatistics.TabIndex = 0;
            this.lblStatistics.Text = "共 0 条记录";
            this.lblStatistics.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // dataGridViewHistory
            // 
            this.dataGridViewHistory.AllowUserToAddRows = false;
            this.dataGridViewHistory.AllowUserToDeleteRows = false;
            this.dataGridViewHistory.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(245)))), ((int)(((byte)(245)))));
            this.dataGridViewHistory.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dataGridViewHistory.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridViewHistory.BackgroundColor = System.Drawing.Color.White;
            this.dataGridViewHistory.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dataGridViewHistory.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(144)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("微软雅黑", 10F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(144)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridViewHistory.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dataGridViewHistory.ColumnHeadersHeight = 40;
            this.dataGridViewHistory.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("微软雅黑", 9F);
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(244)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGridViewHistory.DefaultCellStyle = dataGridViewCellStyle3;
            this.dataGridViewHistory.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridViewHistory.EnableHeadersVisualStyles = false;
            this.dataGridViewHistory.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(230)))), ((int)(((byte)(230)))));
            this.dataGridViewHistory.Location = new System.Drawing.Point(0, 130);
            this.dataGridViewHistory.MultiSelect = false;
            this.dataGridViewHistory.Name = "dataGridViewHistory";
            this.dataGridViewHistory.ReadOnly = true;
            this.dataGridViewHistory.RowHeadersVisible = false;
            this.dataGridViewHistory.RowTemplate.Height = 32;
            this.dataGridViewHistory.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridViewHistory.Size = new System.Drawing.Size(1040, 438);
            this.dataGridViewHistory.TabIndex = 2;
            // 
            // HistoryQueryPanel
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.dataGridViewHistory);
            this.Controls.Add(this.panelBottom);
            this.Controls.Add(this.panelTop);
            this.Name = "HistoryQueryPanel";
            this.Size = new System.Drawing.Size(1040, 628);
            this.Load += new System.EventHandler(this.HistoryQueryPanel_Load);
            this.panelTop.ResumeLayout(false);
            this.panelBottom.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewHistory)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelTop;
        private AntdUI.Label lblTitle;
        private AntdUI.Label lblTimeRange;
        private System.Windows.Forms.DateTimePicker dtpStartTime;
        private AntdUI.Label lblTo;
        private System.Windows.Forms.DateTimePicker dtpEndTime;
        private AntdUI.Label lblBitSpec;
        private System.Windows.Forms.ComboBox cmbBitSpec;
        private AntdUI.Label lblResult;
        private System.Windows.Forms.ComboBox cmbResult;
        private AntdUI.Button btnQuery;
        private AntdUI.Button btnReset;
        private System.Windows.Forms.Panel panelBottom;
        private AntdUI.Label lblStatistics;
        private AntdUI.Button btnPrevPage;
        private AntdUI.Button btnNextPage;
        private AntdUI.Label lblPageInfo;
        private AntdUI.Button btnExport;
        private System.Windows.Forms.DataGridView dataGridViewHistory;
    }
}
