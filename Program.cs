using System;
using System.Data.SQLite;
using System.Drawing;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;
using RunoutInspection.Communication.Devices;
using RunoutInspection.Core.Entities;
using RunoutInspection.Core.Interfaces;
using RunoutInspection.DataAccess.Repositories;
using RunoutInspection.DataAccess.Sql;
using RunoutInspection.Services.Measurement;
using RunoutInspection.UI;
using RunoutInspection.Utils.Configuration;
using RunoutInspection.Utils.Logging;

namespace RunoutInspection
{
    /// <summary>
    /// 应用程序主入口
    /// </summary>
    static class Program
    {
        #region 全局对象（供其他模块使用）

        /// <summary>
        /// 全局日志记录器
        /// </summary>
        public static ILogger Logger { get; private set; }

        /// <summary>
        /// 全局配置管理器
        /// </summary>
        public static ConfigManager ConfigManager { get; private set; }

        #endregion

        /// <summary>
        /// 应用程序的主入口点。
        /// </summary>
        [STAThread]
        static void Main()
        {
            // 基础 UI 配置
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // 设置全局异常处理
            SetupGlobalExceptionHandlers();

            try
            {
                // 同步初始化所有模块
                var initResult = InitializeAllModules();

                if (!initResult.Success)
                {
                    MessageBox.Show(
                        $"程序初始化失败：\n\n{initResult.ErrorMessage}\n\n请检查日志文件或联系技术支持。",
                        "初始化错误",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    return;
                }

                // 初始化成功，创建并启动主窗体
                Logger.Info("创建主窗体...");
                
                var mainForm = new MainForm(
                    initResult.MeasurementService,
                    initResult.BitSpecRepository,
                    initResult.MeasurementRepository,
                    new SqliteConfigRepository(ConfigManager.GetDatabasePathAsync().GetAwaiter().GetResult(), Logger),
                    initResult.SensorClient,
                    initResult.DeviceConfig,
                    ConfigManager,
                    Logger
                );

                Logger.Info("主窗体创建成功，启动应用程序...");
                
                // 启动应用程序
                Application.Run(mainForm);
                
                Logger.Info("应用程序正常退出");
                Logger.Info("========================================");
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"程序启动失败：\n\n{ex.Message}\n\n请联系技术支持。",
                    "严重错误",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                Logger?.Error($"程序启动失败: {ex}");
            }
        }

        #region 初始化方法

        /// <summary>
        /// 初始化所有模块
        /// </summary>
        /// <returns>初始化结果</returns>
        private static InitializationResult InitializeAllModules()
        {
            var result = new InitializationResult();

            try
            {
                // ==============================
                // 步骤 1：配置管理器初始化
                // ==============================
                ConfigManager = new ConfigManager(); // 默认使用 appsettings.json
                result.AddStep("配置管理器创建成功");

                // ==============================
                // 步骤 2：日志系统初始化
                // ==============================
                var logDirectory = ConfigManager.GetLogDirectoryAsync().GetAwaiter().GetResult();
                var logLevel = ConfigManager.GetLogLevelAsync().GetAwaiter().GetResult();
                var maxLogFileDays = ConfigManager.GetMaxLogFileDaysAsync().GetAwaiter().GetResult();
                
                // 确保日志目录存在
                if (!Directory.Exists(logDirectory))
                {
                    Directory.CreateDirectory(logDirectory);
                }

                Logger = new FileLogger(
                    logDirectory,
                    logLevel,
                    maxLogFileDays
                );

                Logger.Info("========================================");
                Logger.Info("RunoutInspection 应用程序启动");
                Logger.Info($"启动时间: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
                Logger.Info("========================================");
                result.AddStep("日志系统初始化成功");

                // ==============================
                // 步骤 3：数据库初始化
                // ==============================
                var dbPath = ConfigManager.GetDatabasePathAsync().GetAwaiter().GetResult();
                Logger.Info($"数据库路径: {dbPath}");

                // 确保数据库目录存在
                var dbDir = Path.GetDirectoryName(dbPath);
                if (!string.IsNullOrEmpty(dbDir) && !Directory.Exists(dbDir))
                {
                    Directory.CreateDirectory(dbDir);
                    Logger.Info($"创建数据库目录: {dbDir}");
                }

                // 构建连接字符串
                var connectionString = $"Data Source={dbPath};Version=3;";

                // 创建数据库并初始化表结构
                using (var connection = new SQLiteConnection(connectionString))
                {
                    connection.Open();
                    using (var command = new SQLiteCommand(CreateTables.AllTables, connection))
                    {
                        command.ExecuteNonQuery();
                    }
                    Logger.Info("数据库表结构创建/验证成功");
                }

                result.AddStep("数据库初始化成功");

                // ==============================
                // 步骤 4：插入默认数据
                // ==============================
                var bitSpecRepo = new SqliteBitSpecRepository(connectionString, Logger);
                var existingSpecs = bitSpecRepo.GetAllAsync().GetAwaiter().GetResult();

                if (existingSpecs.Count == 0)
                {
                    Logger.Info("数据库为空，插入默认批头规格...");

                    // 插入默认规格：Bit-3mm
                    var spec3mm = new ScrewBitSpec
                    {
                        Name = "Bit-3mm",
                        RunoutMin = 0.0,
                        RunoutMax = 0.05,
                        Description = "3mm螺丝批头，允差0~0.05mm",
                        IsActive = true,
                        CreatedTime = DateTime.Now
                    };
                    bitSpecRepo.AddAsync(spec3mm).GetAwaiter().GetResult();
                    Logger.Info("插入默认规格: Bit-3mm");

                    // 插入默认规格：Bit-4mm
                    var spec4mm = new ScrewBitSpec
                    {
                        Name = "Bit-4mm",
                        RunoutMin = 0.0,
                        RunoutMax = 0.08,
                        Description = "4mm螺丝批头，允差0~0.08mm",
                        IsActive = true,
                        CreatedTime = DateTime.Now
                    };
                    bitSpecRepo.AddAsync(spec4mm).GetAwaiter().GetResult();
                    Logger.Info("插入默认规格: Bit-4mm");

                    result.AddStep("默认数据插入成功");
                }
                else
                {
                    Logger.Info($"数据库已有 {existingSpecs.Count} 条批头规格数据");
                    result.AddStep($"数据库已有 {existingSpecs.Count} 条规格数据");
                }

                // ==============================
                // 步骤 5：创建 Repository 层
                // ==============================
                var measurementRepo = new SqliteMeasurementRepository(connectionString, Logger);
                result.AddStep("Repository 层创建成功");

                // ==============================
                // 步骤 6：创建 Communication 层
                // ==============================
                var deviceConfig = ConfigManager.LoadDeviceConfigAsync().GetAwaiter().GetResult();
                Logger.Info($"设备配置: IP={deviceConfig.IP}, Port={deviceConfig.Port}, UnitId={deviceConfig.UnitId}");

                var sensorClient = new MT1SensorClient(deviceConfig.UnitId, Logger);
                result.AddStep("传感器客户端创建成功");

                // ==============================
                // 步骤 7：创建 Service 层
                // ==============================
                var measurementService = new RunoutMeasurementService(
                    sensorClient,
                    measurementRepo,  // 第2个参数：IMeasurementRepository
                    bitSpecRepo,      // 第3个参数：IBitSpecRepository
                    deviceConfig,     // 第4个参数：DeviceConfig（含测量窗口配置）
                    Logger
                );
                result.AddStep("测量服务创建成功");

                // ==============================
                // 步骤 8：保存关键对象（供 UI 使用）
                // ==============================
                result.BitSpecRepository = bitSpecRepo;
                result.MeasurementRepository = measurementRepo;
                result.SensorClient = sensorClient;
                result.MeasurementService = measurementService;
                result.DeviceConfig = deviceConfig;

                Logger.Info("========================================");
                Logger.Info("所有模块初始化完成！");
                Logger.Info("========================================");

                result.Success = true;
                return result;
            }
            catch (Exception ex)
            {
                var errorMsg = $"初始化失败: {ex.Message}";
                Logger?.Error($"{errorMsg}\n{ex.StackTrace}");
                result.Success = false;
                result.ErrorMessage = errorMsg;
                return result;
            }
        }

        /// <summary>
        /// 显示临时验证窗体
        /// </summary>
        private static void ShowTemporaryForm(InitializationResult initResult)
        {
            var tempForm = new Form
            {
                Text = "RunoutInspection - 阶段1验证",
                Size = new Size(600, 500),
                StartPosition = FormStartPosition.CenterScreen,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false
            };

            // 标题标签
            var titleLabel = new Label
            {
                Text = "✅ 底层模块初始化成功！",
                Font = new Font("微软雅黑", 16, FontStyle.Bold),
                ForeColor = Color.Green,
                AutoSize = true,
                Location = new Point(20, 20)
            };
            tempForm.Controls.Add(titleLabel);

            // 初始化步骤详情
            var detailsTextBox = new TextBox
            {
                Multiline = true,
                ReadOnly = true,
                ScrollBars = ScrollBars.Vertical,
                Font = new Font("Consolas", 9),
                Location = new Point(20, 60),
                Size = new Size(550, 300),
                BackColor = Color.White
            };

            var detailsText = "初始化步骤：\n\n";
            for (int i = 0; i < initResult.Steps.Count; i++)
            {
                detailsText += $"{i + 1}. {initResult.Steps[i]}\n";
            }

            detailsText += $"\n日志文件: {Logger.GetType().Name}\n";
            detailsText += $"配置文件: appsettings.json\n";
            detailsText += $"\n下一步：实现主界面（使用 AntdUI 控件库）";

            detailsTextBox.Text = detailsText;
            tempForm.Controls.Add(detailsTextBox);

            // 提示标签
            var hintLabel = new Label
            {
                Text = "提示：关闭此窗口后程序将退出。\n正式版将在此处启动主窗体。",
                Font = new Font("微软雅黑", 9),
                ForeColor = Color.Gray,
                AutoSize = false,
                Size = new Size(550, 40),
                Location = new Point(20, 370),
                TextAlign = ContentAlignment.TopCenter
            };
            tempForm.Controls.Add(hintLabel);

            // 关闭按钮
            var closeButton = new Button
            {
                Text = "确定",
                Font = new Font("微软雅黑", 10),
                Size = new Size(100, 35),
                Location = new Point(250, 420),
                DialogResult = DialogResult.OK
            };
            tempForm.Controls.Add(closeButton);
            tempForm.AcceptButton = closeButton;

            // 显示窗体
            tempForm.ShowDialog();

            // 记录程序退出
            Logger?.Info("用户关闭验证窗体，程序正常退出");
        }

        #endregion

        #region 全局异常处理

        /// <summary>
        /// 设置全局异常处理器
        /// </summary>
        private static void SetupGlobalExceptionHandlers()
        {
            // UI 线程异常
            Application.ThreadException += (sender, e) =>
            {
                Logger?.Error($"UI 线程异常: {e.Exception}");
                MessageBox.Show(
                    $"程序遇到错误：\n\n{e.Exception.Message}\n\n请查看日志文件或联系技术支持。",
                    "错误",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            };

            // 非 UI 线程异常
            AppDomain.CurrentDomain.UnhandledException += (sender, e) =>
            {
                var ex = e.ExceptionObject as Exception;
                Logger?.Error($"非UI线程异常: {ex}");
                MessageBox.Show(
                    $"程序遇到严重错误：\n\n{ex?.Message}\n\n程序将退出。",
                    "严重错误",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            };
        }

        #endregion

        #region 辅助类

        /// <summary>
        /// 初始化结果
        /// </summary>
        private class InitializationResult
        {
            public bool Success { get; set; }
            public string ErrorMessage { get; set; }
            public System.Collections.Generic.List<string> Steps { get; } = new System.Collections.Generic.List<string>();

            // 初始化后的关键对象
            public IBitSpecRepository BitSpecRepository { get; set; }
            public IMeasurementRepository MeasurementRepository { get; set; }
            public ISensorClient SensorClient { get; set; }
            public RunoutMeasurementService MeasurementService { get; set; }
            public DeviceConfig DeviceConfig { get; set; }

            public void AddStep(string step)
            {
                Steps.Add(step);
            }
        }

        #endregion
    }
}
