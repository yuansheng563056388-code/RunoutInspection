namespace RunoutInspection.UserControls
{
    partial class SpecManagementPanel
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
            this.btnRefresh = new AntdUI.Button();
            this.btnAddSpec = new AntdUI.Button();
            this.lblTitle = new AntdUI.Label();
            this.panelBottom = new System.Windows.Forms.Panel();
            this.lblStatistics = new AntdUI.Label();
            this.dataGridViewSpecs = new System.Windows.Forms.DataGridView();
            this.panelTop.SuspendLayout();
            this.panelBottom.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewSpecs)).BeginInit();
            this.SuspendLayout();
            // 
            // panelTop
            // 
            this.panelTop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(250)))), ((int)(((byte)(250)))));
            this.panelTop.Controls.Add(this.btnRefresh);
            this.panelTop.Controls.Add(this.btnAddSpec);
            this.panelTop.Controls.Add(this.lblTitle);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Location = new System.Drawing.Point(0, 0);
            this.panelTop.Name = "panelTop";
            this.panelTop.Padding = new System.Windows.Forms.Padding(20, 15, 20, 15);
            this.panelTop.Size = new System.Drawing.Size(1040, 70);
            this.panelTop.TabIndex = 0;
            // 
            // btnRefresh
            // 
            this.btnRefresh.Font = new System.Drawing.Font("微软雅黑", 11F);
            this.btnRefresh.Location = new System.Drawing.Point(240, 17);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(120, 35);
            this.btnRefresh.TabIndex = 2;
            this.btnRefresh.Text = "刷新";
            this.btnRefresh.Type = AntdUI.TTypeMini.Default;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // btnAddSpec
            // 
            this.btnAddSpec.Font = new System.Drawing.Font("微软雅黑", 11F);
            this.btnAddSpec.Location = new System.Drawing.Point(400, 17);
            this.btnAddSpec.Name = "btnAddSpec";
            this.btnAddSpec.Size = new System.Drawing.Size(150, 35);
            this.btnAddSpec.TabIndex = 1;
            this.btnAddSpec.Text = "+ 新增规格";
            this.btnAddSpec.Type = AntdUI.TTypeMini.Primary;
            this.btnAddSpec.Click += new System.EventHandler(this.btnAddSpec_Click);
            // 
            // lblTitle
            // 
            this.lblTitle.Font = new System.Drawing.Font("微软雅黑", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(144)))), ((int)(((byte)(255)))));
            this.lblTitle.Location = new System.Drawing.Point(20, 17);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(200, 35);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "📝 批头规格管理";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panelBottom
            // 
            this.panelBottom.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(250)))), ((int)(((byte)(250)))));
            this.panelBottom.Controls.Add(this.lblStatistics);
            this.panelBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelBottom.Location = new System.Drawing.Point(0, 588);
            this.panelBottom.Name = "panelBottom";
            this.panelBottom.Padding = new System.Windows.Forms.Padding(20, 10, 20, 10);
            this.panelBottom.Size = new System.Drawing.Size(1040, 40);
            this.panelBottom.TabIndex = 1;
            // 
            // lblStatistics
            // 
            this.lblStatistics.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblStatistics.Font = new System.Drawing.Font("微软雅黑", 10F);
            this.lblStatistics.ForeColor = System.Drawing.Color.Gray;
            this.lblStatistics.Location = new System.Drawing.Point(20, 10);
            this.lblStatistics.Name = "lblStatistics";
            this.lblStatistics.Size = new System.Drawing.Size(1000, 20);
            this.lblStatistics.TabIndex = 0;
            this.lblStatistics.Text = "共 0 条规格，其中 0 条启用";
            this.lblStatistics.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // dataGridViewSpecs
            // 
            this.dataGridViewSpecs.AllowUserToAddRows = false;
            this.dataGridViewSpecs.AllowUserToDeleteRows = false;
            this.dataGridViewSpecs.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(245)))), ((int)(((byte)(245)))));
            this.dataGridViewSpecs.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dataGridViewSpecs.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridViewSpecs.BackgroundColor = System.Drawing.Color.White;
            this.dataGridViewSpecs.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dataGridViewSpecs.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(144)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("微软雅黑", 10F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(144)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridViewSpecs.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dataGridViewSpecs.ColumnHeadersHeight = 40;
            this.dataGridViewSpecs.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("微软雅黑", 10F);
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(244)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGridViewSpecs.DefaultCellStyle = dataGridViewCellStyle3;
            this.dataGridViewSpecs.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridViewSpecs.EnableHeadersVisualStyles = false;
            this.dataGridViewSpecs.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(230)))), ((int)(((byte)(230)))));
            this.dataGridViewSpecs.Location = new System.Drawing.Point(0, 70);
            this.dataGridViewSpecs.MultiSelect = false;
            this.dataGridViewSpecs.Name = "dataGridViewSpecs";
            this.dataGridViewSpecs.ReadOnly = true;
            this.dataGridViewSpecs.RowHeadersVisible = false;
            this.dataGridViewSpecs.RowTemplate.Height = 35;
            this.dataGridViewSpecs.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridViewSpecs.Size = new System.Drawing.Size(1040, 518);
            this.dataGridViewSpecs.TabIndex = 2;
            this.dataGridViewSpecs.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridViewSpecs_CellContentClick);
            // 
            // SpecManagementPanel
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.dataGridViewSpecs);
            this.Controls.Add(this.panelBottom);
            this.Controls.Add(this.panelTop);
            this.Name = "SpecManagementPanel";
            this.Size = new System.Drawing.Size(1040, 628);
            this.Load += new System.EventHandler(this.SpecManagementPanel_Load);
            this.panelTop.ResumeLayout(false);
            this.panelBottom.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewSpecs)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelTop;
        private AntdUI.Label lblTitle;
        private AntdUI.Button btnAddSpec;
        private AntdUI.Button btnRefresh;
        private System.Windows.Forms.Panel panelBottom;
        private AntdUI.Label lblStatistics;
        private System.Windows.Forms.DataGridView dataGridViewSpecs;
    }
}
