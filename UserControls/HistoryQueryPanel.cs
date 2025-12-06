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

namespace RunoutInspection.UserControls
{
    /// <summary>
    /// 历史记录查询面板
    /// </summary>
    public partial class HistoryQueryPanel : UserControl
    {
        #region 字段

        private readonly IMeasurementRepository _measurementRepo;
        private readonly IBitSpecRepository _bitSpecRepo;
        private readonly ILogger _logger;

        private List<RunoutMeasurement> _currentPageData;  // 当前页数据
        private int _currentPage = 1;      // 当前页码
        private int _totalPages = 1;       // 总页数
        private int _totalRecords = 0;     // 总记录数
        private const int PAGE_SIZE = 50;  // 每页显示条数

        // 导出相关
        private CancellationTokenSource _exportCts;  // 导出取消令牌
        private bool _isExporting = false;           // 是否正在导出

        #endregion

        #region 构造函数

        /// <summary>
        /// 构造函数 - 依赖注入
        /// </summary>
        public HistoryQueryPanel(
            IMeasurementRepository measurementRepo,
            IBitSpecRepository bitSpecRepo,
            ILogger logger)
        {
            _measurementRepo = measurementRepo ?? throw new ArgumentNullException(nameof(measurementRepo));
            _bitSpecRepo = bitSpecRepo ?? throw new ArgumentNullException(nameof(bitSpecRepo));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));

            InitializeComponent();
        }

        #endregion

        #region 窗体事件

        private async void HistoryQueryPanel_Load(object sender, EventArgs e)
        {
            try
            {
                _logger.Info("历史查询面板加载中...");

                // 配置 DataGridView 列
                ConfigureDataGridView();

                // 加载查询条件
                await LoadQueryConditionsAsync();

                // 初始化日期范围（默认最近7天）
                dtpStartTime.Value = DateTime.Now.AddDays(-7);
                dtpEndTime.Value = DateTime.Now;

                // 自动执行一次查询
                await QueryDataAsync();

                _logger.Info("历史查询面板加载完成");
            }
            catch (Exception ex)
            {
                _logger.Error("历史查询面板加载失败", ex);
                ShowError($"面板加载失败：{ex.Message}");
            }
        }

        #endregion

        #region DataGridView 配置

        /// <summary>
        /// 配置 DataGridView 列
        /// </summary>
        private void ConfigureDataGridView()
        {
            dataGridViewHistory.AutoGenerateColumns = false;
            dataGridViewHistory.Columns.Clear();

            // ID 列
            var colId = new DataGridViewTextBoxColumn
            {
                Name = "Id",
                HeaderText = "ID",
                DataPropertyName = "Id",
                Width = 60,
                ReadOnly = true
            };
            dataGridViewHistory.Columns.Add(colId);

            // 测量时间列
            var colTime = new DataGridViewTextBoxColumn
            {
                Name = "MeasureTime",
                HeaderText = "测量时间",
                DataPropertyName = "MeasureTime",
                Width = 150,
                ReadOnly = true,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "yyyy-MM-dd HH:mm:ss" }
            };
            dataGridViewHistory.Columns.Add(colTime);

            // 规格名称列
            var colSpec = new DataGridViewTextBoxColumn
            {
                Name = "BitSpecName",
                HeaderText = "规格名称",
                DataPropertyName = "BitSpecName",
                Width = 120,
                ReadOnly = true
            };
            dataGridViewHistory.Columns.Add(colSpec);

            // 峰值列
            var colPeak = new DataGridViewTextBoxColumn
            {
                Name = "PeakValue",
                HeaderText = "峰值(mm)",
                DataPropertyName = "PeakValue",
                Width = 100,
                ReadOnly = true,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "F4" }
            };
            dataGridViewHistory.Columns.Add(colPeak);

            // 谷值列
            var colValley = new DataGridViewTextBoxColumn
            {
                Name = "ValleyValue",
                HeaderText = "谷值(mm)",
                DataPropertyName = "ValleyValue",
                Width = 100,
                ReadOnly = true,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "F4" }
            };
            dataGridViewHistory.Columns.Add(colValley);

            // 偏摆度列
            var colRunout = new DataGridViewTextBoxColumn
            {
                Name = "RunoutValue",
                HeaderText = "偏摆度(mm)",
                DataPropertyName = "RunoutValue",
                Width = 110,
                ReadOnly = true,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "F4", Font = new Font("微软雅黑", 9F, FontStyle.Bold) }
            };
            dataGridViewHistory.Columns.Add(colRunout);

            // 允差范围列
            var colTolerance = new DataGridViewTextBoxColumn
            {
                Name = "Tolerance",
                HeaderText = "允差范围(mm)",
                Width = 130,
                ReadOnly = true
            };
            dataGridViewHistory.Columns.Add(colTolerance);

            // 结果列
            var colResult = new DataGridViewTextBoxColumn
            {
                Name = "Result",
                HeaderText = "结果",
                DataPropertyName = "Result",
                Width = 80,
                ReadOnly = true
            };
            dataGridViewHistory.Columns.Add(colResult);

            // 备注列
            var colRemark = new DataGridViewTextBoxColumn
            {
                Name = "Remark",
                HeaderText = "备注",
                DataPropertyName = "Remark",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                ReadOnly = true
            };
            dataGridViewHistory.Columns.Add(colRemark);

            // 格式化事件
            dataGridViewHistory.CellFormatting += DataGridViewHistory_CellFormatting;
        }

        /// <summary>
        /// 格式化单元格显示
        /// </summary>
        private void DataGridViewHistory_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dataGridViewHistory.Columns[e.ColumnIndex].Name == "Result" && e.Value != null)
            {
                var result = (MeasurementResult)e.Value;
                if (result == MeasurementResult.OK)
                {
                    e.Value = "✓ OK";
                    e.CellStyle.ForeColor = Color.FromArgb(82, 196, 26);  // 绿色
                    e.CellStyle.Font = new Font("微软雅黑", 9F, FontStyle.Bold);
                }
                else if (result == MeasurementResult.NG)
                {
                    e.Value = "✗ NG";
                    e.CellStyle.ForeColor = Color.FromArgb(245, 34, 45);  // 红色
                    e.CellStyle.Font = new Font("微软雅黑", 9F, FontStyle.Bold);
                }
                else
                {
                    e.Value = "错误";
                    e.CellStyle.ForeColor = Color.Gray;
                }
                e.FormattingApplied = true;
            }
            else if (dataGridViewHistory.Columns[e.ColumnIndex].Name == "Tolerance")
            {
                // 显示允差范围（从 RunoutMin 和 RunoutMax 组合）
                if (e.RowIndex >= 0 && e.RowIndex < _currentPageData.Count)
                {
                    var measurement = _currentPageData[e.RowIndex];
                    e.Value = $"{measurement.RunoutMin:F4} ~ {measurement.RunoutMax:F4}";
                    e.FormattingApplied = true;
                }
            }
        }

        #endregion

        #region 加载查询条件

        /// <summary>
        /// 加载查询条件（规格列表、结果选项）
        /// </summary>
        private async Task LoadQueryConditionsAsync()
        {
            try
            {
                // 加载规格列表
                var specs = await _bitSpecRepo.GetAllAsync();
                cmbBitSpec.Items.Clear();
                cmbBitSpec.Items.Add("全部");
                foreach (var spec in specs.Where(s => s.IsActive))
                {
                    cmbBitSpec.Items.Add(spec);
                }
                cmbBitSpec.DisplayMember = "Name";
                cmbBitSpec.SelectedIndex = 0;

                // 加载结果选项
                cmbResult.Items.Clear();
                cmbResult.Items.Add("全部");
                cmbResult.Items.Add("OK");
                cmbResult.Items.Add("NG");
                cmbResult.SelectedIndex = 0;

                _logger.Info("查询条件加载完成");
            }
            catch (Exception ex)
            {
                _logger.Error("加载查询条件失败", ex);
                ShowError($"加载失败：{ex.Message}");
            }
        }

        #endregion

        #region 查询功能

        /// <summary>
        /// 查询数据
        /// </summary>
        private async Task QueryDataAsync()
        {
            try
            {
                btnQuery.Enabled = false;
                btnReset.Enabled = false;
                dataGridViewHistory.Enabled = false;

                // 获取查询条件
                DateTime? startTime = dtpStartTime.Value.Date;
                DateTime? endTime = dtpEndTime.Value.Date.AddDays(1).AddSeconds(-1);  // 包含当天

                int? bitSpecId = null;
                if (cmbBitSpec.SelectedIndex > 0 && cmbBitSpec.SelectedItem is ScrewBitSpec spec)
                {
                    bitSpecId = spec.Id;
                }

                MeasurementResult? result = null;
                if (cmbResult.SelectedIndex == 1)
                    result = MeasurementResult.OK;
                else if (cmbResult.SelectedIndex == 2)
                    result = MeasurementResult.NG;

                // 获取总记录数
                _totalRecords = await _measurementRepo.GetCountAsync(startTime, endTime, bitSpecId, result);

                // 计算总页数
                _totalPages = _totalRecords > 0 ? (int)Math.Ceiling((double)_totalRecords / PAGE_SIZE) : 1;

                // 确保当前页码有效
                if (_currentPage > _totalPages)
                    _currentPage = _totalPages;

                // 查询当前页数据
                _currentPageData = await _measurementRepo.QueryAsync(
                    startTime,
                    endTime,
                    bitSpecId,
                    result,
                    _currentPage,
                    PAGE_SIZE
                );

                // 绑定到 DataGridView
                dataGridViewHistory.DataSource = null;
                dataGridViewHistory.DataSource = _currentPageData;

                // 更新统计和分页信息
                UpdateStatistics();
                UpdatePagingControls();

                _logger.Info($"查询完成，共 {_totalRecords} 条记录，当前第 {_currentPage}/{_totalPages} 页");
            }
            catch (Exception ex)
            {
                _logger.Error("查询数据失败", ex);
                ShowError($"查询失败：{ex.Message}");
            }
            finally
            {
                btnQuery.Enabled = true;
                btnReset.Enabled = true;
                dataGridViewHistory.Enabled = true;
            }
        }

        /// <summary>
        /// 更新统计信息
        /// </summary>
        private void UpdateStatistics()
        {
            if (_totalRecords == 0)
            {
                lblStatistics.Text = "共 0 条记录";
                btnExport.Enabled = false;
            }
            else
            {
                var okCount = _currentPageData.Count(m => m.Result == MeasurementResult.OK);
                var ngCount = _currentPageData.Count(m => m.Result == MeasurementResult.NG);
                lblStatistics.Text = $"共 {_totalRecords} 条记录（本页：OK {okCount} / NG {ngCount}）";
                btnExport.Enabled = true;
            }
        }

        /// <summary>
        /// 更新分页控件状态
        /// </summary>
        private void UpdatePagingControls()
        {
            lblPageInfo.Text = $"第 {_currentPage} / {_totalPages} 页";
            btnPrevPage.Enabled = _currentPage > 1;
            btnNextPage.Enabled = _currentPage < _totalPages;
        }

        #endregion

        #region 按钮事件

        /// <summary>
        /// 查询按钮
        /// </summary>
        private async void btnQuery_Click(object sender, EventArgs e)
        {
            _currentPage = 1;  // 重置到第一页
            await QueryDataAsync();
        }

        /// <summary>
        /// 重置按钮
        /// </summary>
        private async void btnReset_Click(object sender, EventArgs e)
        {
            // 重置查询条件
            dtpStartTime.Value = DateTime.Now.AddDays(-7);
            dtpEndTime.Value = DateTime.Now;
            cmbBitSpec.SelectedIndex = 0;
            cmbResult.SelectedIndex = 0;

            _currentPage = 1;
            await QueryDataAsync();
        }

        /// <summary>
        /// 上一页按钮
        /// </summary>
        private async void btnPrevPage_Click(object sender, EventArgs e)
        {
            if (_currentPage > 1)
            {
                _currentPage--;
                await QueryDataAsync();
            }
        }

        /// <summary>
        /// 下一页按钮
        /// </summary>
        private async void btnNextPage_Click(object sender, EventArgs e)
        {
            if (_currentPage < _totalPages)
            {
                _currentPage++;
                await QueryDataAsync();
            }
        }

        /// <summary>
        /// 导出 CSV 按钮
        /// </summary>
        private async void btnExport_Click(object sender, EventArgs e)
        {
            // 如果正在导出，则取消
            if (_isExporting)
            {
                _exportCts?.Cancel();
                return;
            }

            try
            {
                if (_totalRecords == 0)
                {
                    ShowWarning("没有可导出的数据");
                    return;
                }

                // 弹出保存对话框
                using (var dialog = new SaveFileDialog())
                {
                    dialog.Filter = "CSV 文件|*.csv";
                    dialog.FileName = $"测量记录_{DateTime.Now:yyyyMMdd_HHmmss}.csv";

                    if (dialog.ShowDialog() == DialogResult.OK)
                    {
                        await ExportWithProgressAsync(dialog.FileName);
                    }
                }
            }
            catch (OperationCanceledException)
            {
                _logger.Info("导出已取消");
                ShowWarning("导出已取消");
            }
            catch (Exception ex)
            {
                _logger.Error("导出 CSV 失败", ex);
                ShowError($"导出失败：{ex.Message}");
            }
            finally
            {
                ResetExportState();
            }
        }

        #endregion

        #region 导出功能

        /// <summary>
        /// 带进度的流式导出
        /// </summary>
        private async Task ExportWithProgressAsync(string filePath)
        {
            // 初始化导出状态
            _isExporting = true;
            _exportCts = new CancellationTokenSource();

            // 更新按钮状态
            btnExport.Text = "取消导出";
            btnQuery.Enabled = false;
            btnReset.Enabled = false;

            // 创建进度报告器
            var progress = new Progress<ExportProgress>(p =>
            {
                // 在 UI 线程更新进度
                UpdateExportProgress(p);
            });

            try
            {
                // 获取查询条件
                DateTime? startTime = dtpStartTime.Value.Date;
                DateTime? endTime = dtpEndTime.Value.Date.AddDays(1).AddSeconds(-1);

                int? bitSpecId = null;
                if (cmbBitSpec.SelectedIndex > 0 && cmbBitSpec.SelectedItem is ScrewBitSpec spec)
                {
                    bitSpecId = spec.Id;
                }

                MeasurementResult? result = null;
                if (cmbResult.SelectedIndex == 1)
                    result = MeasurementResult.OK;
                else if (cmbResult.SelectedIndex == 2)
                    result = MeasurementResult.NG;

                // 调用流式导出
                int exportedCount = await _measurementRepo.ExportToCsvStreamAsync(
                    filePath,
                    startTime,
                    endTime,
                    bitSpecId,
                    result,
                    progress,
                    _exportCts.Token
                );

                _logger.Info($"导出 CSV 成功：{filePath}，共 {exportedCount} 条记录");
                ShowSuccess($"成功导出 {exportedCount} 条记录到 CSV 文件");
            }
            finally
            {
                _exportCts?.Dispose();
                _exportCts = null;
            }
        }

        /// <summary>
        /// 更新导出进度显示
        /// </summary>
        private void UpdateExportProgress(ExportProgress progress)
        {
            if (progress == null) return;

            // 更新状态栏或标签显示进度
            lblStatistics.Text = $"导出进度：{progress.Percentage}% ({progress.ExportedCount}/{progress.TotalCount})";

            // 如果完成，显示完成信息
            if (progress.IsCompleted)
            {
                lblStatistics.Text = $"导出完成：共 {progress.TotalCount} 条记录";
            }
        }

        /// <summary>
        /// 重置导出状态
        /// </summary>
        private void ResetExportState()
        {
            _isExporting = false;
            btnExport.Text = "导出 CSV";
            btnExport.Enabled = true;
            btnQuery.Enabled = true;
            btnReset.Enabled = true;

            // 恢复统计显示
            UpdateStatistics();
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

        #endregion
    }
}
