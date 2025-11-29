using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using RunoutInspection.Core.Entities;
using RunoutInspection.Core.Interfaces;

namespace RunoutInspection.UserControls
{
    /// <summary>
    /// 规格管理面板
    /// </summary>
    public partial class SpecManagementPanel : UserControl
    {
        #region 字段

        private readonly IBitSpecRepository _bitSpecRepo;
        private readonly IMeasurementRepository _measurementRepo;
        private readonly ILogger _logger;

        private List<ScrewBitSpec> _bitSpecs;  // 规格列表

        #endregion

        #region 构造函数

        /// <summary>
        /// 构造函数 - 依赖注入
        /// </summary>
        public SpecManagementPanel(
            IBitSpecRepository bitSpecRepo,
            IMeasurementRepository measurementRepo,
            ILogger logger)
        {
            _bitSpecRepo = bitSpecRepo ?? throw new ArgumentNullException(nameof(bitSpecRepo));
            _measurementRepo = measurementRepo ?? throw new ArgumentNullException(nameof(measurementRepo));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));

            InitializeComponent();
        }

        #endregion

        #region 窗体事件

        private async void SpecManagementPanel_Load(object sender, EventArgs e)
        {
            try
            {
                _logger.Info("规格管理面板加载中...");

                // 配置 DataGridView 列
                ConfigureDataGridView();

                // 加载规格列表
                await LoadSpecsAsync();

                _logger.Info("规格管理面板加载完成");
            }
            catch (Exception ex)
            {
                _logger.Error("规格管理面板加载失败", ex);
                ShowError($"面板加载失败：{ex.Message}");
            }
        }

        #endregion

        #region DataGridView 配置

        //配置 DataGridView 列
        private void ConfigureDataGridView()
        {
            dataGridViewSpecs.AutoGenerateColumns = false;
            dataGridViewSpecs.Columns.Clear();

            // ID 列
            var colId = new DataGridViewTextBoxColumn
            {
                Name = "Id",
                HeaderText = "ID",
                DataPropertyName = "Id",
                Width = 60,
                ReadOnly = true
            };
            dataGridViewSpecs.Columns.Add(colId);

            // 规格名称列
            var colName = new DataGridViewTextBoxColumn
            {
                Name = "Name",
                HeaderText = "规格名称",
                DataPropertyName = "Name",
                Width = 150,
                ReadOnly = true
            };
            dataGridViewSpecs.Columns.Add(colName);

            // 允差下限列
            var colMin = new DataGridViewTextBoxColumn
            {
                Name = "RunoutMin",
                HeaderText = "允差下限(mm)",
                DataPropertyName = "RunoutMin",
                Width = 120,
                ReadOnly = true,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "F4" }
            };
            dataGridViewSpecs.Columns.Add(colMin);

            // 允差上限列
            var colMax = new DataGridViewTextBoxColumn
            {
                Name = "RunoutMax",
                HeaderText = "允差上限(mm)",
                DataPropertyName = "RunoutMax",
                Width = 120,
                ReadOnly = true,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "F4" }
            };
            dataGridViewSpecs.Columns.Add(colMax);

            // 状态列（自定义格式）
            var colStatus = new DataGridViewTextBoxColumn
            {
                Name = "IsActive",
                HeaderText = "状态",
                DataPropertyName = "IsActive",
                Width = 80,
                ReadOnly = true
            };
            dataGridViewSpecs.Columns.Add(colStatus);

            // 描述列
            var colDesc = new DataGridViewTextBoxColumn
            {
                Name = "Description",
                HeaderText = "描述",
                DataPropertyName = "Description",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                ReadOnly = true
            };
            dataGridViewSpecs.Columns.Add(colDesc);

            // 编辑按钮列
            var colEdit = new DataGridViewButtonColumn
            {
                Name = "Edit",
                HeaderText = "编辑",
                Text = "编辑",
                UseColumnTextForButtonValue = true,
                Width = 80
            };
            dataGridViewSpecs.Columns.Add(colEdit);

            // 删除按钮列
            var colDelete = new DataGridViewButtonColumn
            {
                Name = "Delete",
                HeaderText = "删除",
                Text = "删除",
                UseColumnTextForButtonValue = true,
                Width = 80
            };
            dataGridViewSpecs.Columns.Add(colDelete);

            // 格式化事件（显示状态为 ✓启用 / ○禁用）
            dataGridViewSpecs.CellFormatting += DataGridViewSpecs_CellFormatting;
        }

        /// <summary>
        /// 格式化单元格显示
        /// </summary>
        private void DataGridViewSpecs_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dataGridViewSpecs.Columns[e.ColumnIndex].Name == "IsActive" && e.Value != null)
            {
                bool isActive = (bool)e.Value;
                e.Value = isActive ? "✓ 启用" : "○ 禁用";
                e.FormattingApplied = true;

                // 设置颜色
                e.CellStyle.ForeColor = isActive ? Color.FromArgb(82, 196, 26) : Color.Gray;
            }
        }

        #endregion

        #region 加载数据

        /// <summary>
        /// 加载规格列表
        /// </summary>
        private async Task LoadSpecsAsync()
        {
            try
            {
                btnAddSpec.Enabled = false;
                btnRefresh.Enabled = false;

                _bitSpecs = await _bitSpecRepo.GetAllAsync();
                dataGridViewSpecs.DataSource = null;
                dataGridViewSpecs.DataSource = _bitSpecs;

                UpdateStatistics();

                _logger.Info($"已加载 {_bitSpecs.Count} 条规格数据");
            }
            catch (Exception ex)
            {
                _logger.Error("加载规格列表失败", ex);
                ShowError($"加载失败：{ex.Message}");
            }
            finally
            {
                btnAddSpec.Enabled = true;
                btnRefresh.Enabled = true;
            }
        }

        /// <summary>
        /// 更新统计信息
        /// </summary>
        private void UpdateStatistics()
        {
            if (_bitSpecs == null)
            {
                lblStatistics.Text = "共 0 条规格，其中 0 条启用";
                return;
            }

            int total = _bitSpecs.Count;
            int active = _bitSpecs.Count(s => s.IsActive);

            lblStatistics.Text = $"共 {total} 条规格，其中 {active} 条启用";
        }

        #endregion

        #region 按钮事件

        /// <summary>
        /// 新增规格按钮
        /// </summary>
        private async void btnAddSpec_Click(object sender, EventArgs e)
        {
            try
            {
                // 创建新规格对象
                var newSpec = new ScrewBitSpec
                {
                    Name = "",
                    RunoutMin = 0.0,
                    RunoutMax = 0.1,
                    Description = "",
                    IsActive = true,
                    CreatedTime = DateTime.Now
                };

                // 显示编辑对话框
                if (ShowEditDialog(newSpec, isNew: true))
                {
                    // 验证数据
                    if (!ValidateSpec(newSpec, out string errorMessage))
                    {
                        ShowError(errorMessage);
                        return;
                    }

                    // 保存到数据库
                    btnAddSpec.Enabled = false;
                    await _bitSpecRepo.AddAsync(newSpec);

                    _logger.Info($"新增规格成功：{newSpec.Name}");
                    ShowSuccess($"规格 [{newSpec.Name}] 添加成功");

                    // 刷新列表
                    await LoadSpecsAsync();
                }
            }
            catch (Exception ex)
            {
                _logger.Error("新增规格失败", ex);
                ShowError($"新增失败：{ex.Message}");
            }
            finally
            {
                btnAddSpec.Enabled = true;
            }
        }

        /// <summary>
        /// 刷新按钮
        /// </summary>
        private async void btnRefresh_Click(object sender, EventArgs e)
        {
            await LoadSpecsAsync();
        }

        #endregion

        #region DataGridView 单元格点击事件

        /// <summary>
        /// 单元格点击事件（编辑/删除按钮）
        /// </summary>
        private async void dataGridViewSpecs_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // 忽略表头
            if (e.RowIndex < 0) return;

            var columnName = dataGridViewSpecs.Columns[e.ColumnIndex].Name;
            var spec = _bitSpecs[e.RowIndex];

            if (columnName == "Edit")
            {
                await EditSpecAsync(spec);
            }
            else if (columnName == "Delete")
            {
                await DeleteSpecAsync(spec);
            }
        }

        #endregion

        #region 编辑/删除功能

        /// <summary>
        /// 编辑规格
        /// </summary>
        private async Task EditSpecAsync(ScrewBitSpec spec)
        {
            try
            {
                // 克隆对象，避免直接修改
                var editSpec = new ScrewBitSpec
                {
                    Id = spec.Id,
                    Name = spec.Name,
                    RunoutMin = spec.RunoutMin,
                    RunoutMax = spec.RunoutMax,
                    Description = spec.Description,
                    IsActive = spec.IsActive,
                    CreatedTime = spec.CreatedTime
                };

                // 显示编辑对话框
                if (ShowEditDialog(editSpec, isNew: false))
                {
                    // 验证数据
                    if (!ValidateSpec(editSpec, out string errorMessage))
                    {
                        ShowError(errorMessage);
                        return;
                    }

                    // 更新到数据库
                    dataGridViewSpecs.Enabled = false;
                    await _bitSpecRepo.UpdateAsync(editSpec);

                    _logger.Info($"更新规格成功：{editSpec.Name}");
                    ShowSuccess($"规格 [{editSpec.Name}] 更新成功");

                    // 刷新列表
                    await LoadSpecsAsync();
                }
            }
            catch (Exception ex)
            {
                _logger.Error("编辑规格失败", ex);
                ShowError($"编辑失败：{ex.Message}");
            }
            finally
            {
                dataGridViewSpecs.Enabled = true;
            }
        }

        /// <summary>
        /// 删除规格
        /// </summary>
        private async Task DeleteSpecAsync(ScrewBitSpec spec)
        {
            try
            {
                // 检查是否有测量记录引用（使用现有的 GetCountAsync 方法）
                var count = await _measurementRepo.GetCountAsync(
                    startTime: null,
                    endTime: null,
                    bitSpecId: spec.Id,
                    result: null
                );
                
                if (count > 0)
                {
                    ShowWarning($"该规格已被 {count} 条测量记录使用，无法删除。\n建议改为禁用该规格。");
                    return;
                }

                // 确认对话框
                var result = MessageBox.Show(
                    $"确定要删除规格 [{spec.Name}] 吗？\n此操作不可恢复！",
                    "确认删除",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (result != DialogResult.Yes)
                    return;

                // 删除
                dataGridViewSpecs.Enabled = false;
                await _bitSpecRepo.DeleteAsync(spec.Id);

                _logger.Info($"删除规格成功：{spec.Name}");
                ShowSuccess($"规格 [{spec.Name}] 已删除");

                // 刷新列表
                await LoadSpecsAsync();
            }
            catch (Exception ex)
            {
                _logger.Error("删除规格失败", ex);
                ShowError($"删除失败：{ex.Message}");
            }
            finally
            {
                dataGridViewSpecs.Enabled = true;
            }
        }

        #endregion

        #region 编辑对话框

        /// <summary>
        /// 显示编辑对话框（简化版，使用 InputBox）
        /// </summary>
        private bool ShowEditDialog(ScrewBitSpec spec, bool isNew)
        {
            var dialog = new Form
            {
                Text = isNew ? "新增规格" : $"编辑规格 - {spec.Name}",
                Size = new Size(500, 400),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false
            };

            // 规格名称
            var lblName = new Label { Text = "规格名称：", Location = new Point(20, 20), Size = new Size(100, 25) };
            var txtName = new TextBox { Location = new Point(120, 20), Size = new Size(340, 25), Text = spec.Name };

            // 允差下限
            var lblMin = new Label { Text = "允差下限(mm)：", Location = new Point(20, 60), Size = new Size(100, 25) };
            var txtMin = new TextBox { Location = new Point(120, 60), Size = new Size(340, 25), Text = spec.RunoutMin.ToString("F4") };

            // 允差上限
            var lblMax = new Label { Text = "允差上限(mm)：", Location = new Point(20, 100), Size = new Size(100, 25) };
            var txtMax = new TextBox { Location = new Point(120, 100), Size = new Size(340, 25), Text = spec.RunoutMax.ToString("F4") };

            // 描述
            var lblDesc = new Label { Text = "描述：", Location = new Point(20, 140), Size = new Size(100, 25) };
            var txtDesc = new TextBox { Location = new Point(120, 140), Size = new Size(340, 80), Text = spec.Description, Multiline = true };

            // 启用状态
            var chkActive = new CheckBox { Text = "启用", Location = new Point(120, 230), Checked = spec.IsActive };

            // 按钮
            var btnOK = new Button { Text = "确定", Location = new Point(250, 280), Size = new Size(100, 35), DialogResult = DialogResult.OK };
            var btnCancel = new Button { Text = "取消", Location = new Point(360, 280), Size = new Size(100, 35), DialogResult = DialogResult.Cancel };

            dialog.Controls.AddRange(new Control[] { lblName, txtName, lblMin, txtMin, lblMax, txtMax, lblDesc, txtDesc, chkActive, btnOK, btnCancel });
            dialog.AcceptButton = btnOK;
            dialog.CancelButton = btnCancel;

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                spec.Name = txtName.Text.Trim();
                spec.Description = txtDesc.Text.Trim();
                spec.IsActive = chkActive.Checked;

                if (double.TryParse(txtMin.Text, out double min))
                    spec.RunoutMin = min;

                if (double.TryParse(txtMax.Text, out double max))
                    spec.RunoutMax = max;

                return true;
            }

            return false;
        }

        #endregion

        #region 数据验证

        /// <summary>
        /// 验证规格数据
        /// </summary>
        private bool ValidateSpec(ScrewBitSpec spec, out string errorMessage)
        {
            // 名称不能为空
            if (string.IsNullOrWhiteSpace(spec.Name))
            {
                errorMessage = "规格名称不能为空";
                return false;
            }

            // 名称不能重复
            var existing = _bitSpecs?.FirstOrDefault(s => s.Name == spec.Name && s.Id != spec.Id);
            if (existing != null)
            {
                errorMessage = $"规格名称 [{spec.Name}] 已存在";
                return false;
            }

            // 允差值不能为负
            if (spec.RunoutMin < 0 || spec.RunoutMax < 0)
            {
                errorMessage = "允差值不能为负数";
                return false;
            }

            // 上限必须大于下限
            if (spec.RunoutMax <= spec.RunoutMin)
            {
                errorMessage = "允差上限必须大于下限";
                return false;
            }

            errorMessage = null;
            return true;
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
