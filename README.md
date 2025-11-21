# RunoutInspection
# Screw Runout Inspector （螺丝偏摆度检测上位机）

> 运行环境：WinForms + .NET Framework 4.8，Win7 X64 工控机（约 8GB 内存，建议编译为 x86）

本项目是一个用于 **螺丝头偏摆度检测** 的工业上位机软件，主要硬件包括：

- SENPUM 激光位移传感器系统（双测头）
- SENPUM 放大器/控制器（如 MT1 系列）
- SENPUM 以太网通讯模块 **OW-EP2**（ModbusTCP / EtherNet/IP）
- 可调高度夹具台 + 智能螺丝机
- 工控机（Win7 X64）

上位机通过网口与 OW-EP2 通讯，采集螺丝头在旋转过程中的位移/运算值，计算 **偏摆度（最大值/最小值/差值）**，按不同批头规格（3mm、4mm 等）做 OK/NG 判定，并保存测量记录，支持报警和数据追溯。

---

## 1. 工作流理念：6A + 5S

为了让“人 + AI + 工业软件”协作更顺利，本项目在开发过程中遵守以下原则：

### 6A 工作流（对 AI 下任务时遵守）

1. **Aim（目标）**  
   每个任务/对话先写清楚：想完成什么？边界是什么？例如：  
   > “实现一次偏摆度测量流程（不含数据库），包括采样 + Max/Min + 判定。”

2. **Analyze（分析）**  
   让 AI 简要分析：  
   - 会影响到哪些类/层？  
   - 已有代码中有哪些依赖？

3. **Architect（架构）**  
   先给一个小设计再写代码：  
   - 需要哪些类/接口？  
   - 这些类分别放在哪一层（Core / Services / UI）？  
   - 方法名 / 调用关系。

4. **Act（实现）**  
   在设计确认后再生成代码，**尽量给出完整可编译的最小版本**，而不是一堆片段。

5. **Assess（自查）**  
   代码生成后，让 AI 自查一次：  
   - 是否阻塞 UI？  
   - 是否破坏分层？  
   - 是否考虑 Win7 + .NET Framework 环境？

6. **Adjust（调整）**  
   根据实际运行效果和新需求，对设计/代码做小步调整，而不是频繁重构大改。

---

### 5S 个人敏捷规则（自己写代码时遵守）

1. **Scope（缩小范围）**：  
   大需求拆成 1–2 小时能完成的小任务，例如：  
   - “只实现 ModbusTCP 读取当前位移值”；  
   - “只实现批头规格的增删改 UI”。

2. **Slice（切片）**：  
   每个任务进一步分解成具体 TODO 步骤，放在 Cursor 的待办里。

3. **Schedule（安排）**：  
   每次打开项目先完成 1–3 个 TODO，而不是同时开很多分支。

4. **Ship（先跑起来）**：  
   优先保证主流程能跑通（连得上、测得出、存得进），UI 和优化放后面。

5. **Sharpen（打磨）**：  
   每完成一个里程碑（比如“测量流程 OK”），抽一点时间做：  
   - 命名/注释整理；  
   - 提取重复代码；  
   - 更新 README / 架构说明。

---

## 2. User Rules（给自己和 AI 的个人使用规则）

> 这些规则描述“我是谁、我怎么学、希望 AI 怎么帮我”。

1. **身份与目标**
   - 我是 C# 工控上位机初学者，有基础但缺少实战和架构经验。
   - 当前主项目：螺丝头偏摆度检测上位机（SENPUM 传感器 + OW-EP2 + WinForms）。
   - 长期目标：能独立设计、实现、维护工控上位机项目。

2. **AI 扮演的角色**
   - 作为 **工业软件架构师 + C# 上位机导师**：
     - 先给设计，再写代码；
     - 遇到新概念时给小 Demo + 图示/伪代码；
     - 指出潜在坑（线程、内存、异常、性能）。

3. **解释与沟通风格**
   - 默认中文解释，保留必要英文术语（ModbusTCP、Service、Repository 等）。
   - 重要点采用“三段式”：
     1. 一句话结论；  
     2. 核心原因/原理；  
     3. 一个小例子或简单代码。

4. **代码风格偏好**
   - C#，目标：.NET Framework 4.8，平台：x86，UI：WinForms。
   - 多用接口和分层，不把业务逻辑直接写在 Form 事件里。
   - 命名清晰可读，异步方法以 `Async` 结尾，必要时加中文注释说明 **“为什么这样写”**。
   - 对于复杂方法，希望有小的 summary 注释和简单流程说明。

5. **学习优先级**
   - 当我说“听不懂/还是有点懵”的时候，希望 AI：
     - 先换更通俗的解释；  
     - 然后给更小的 Demo；  
     - 最后再回到当前项目的真实代码。

6. **与 Cursor 协作的习惯**
   - 每次开新任务时，在对话顶部写上简短背景 + 当前需求；
   - 先粘贴相关代码，再让 AI 修改/重构，而不是只口头描述；
   - 大改动前先请求“设计方案”，确认层次/类名后再让 AI 生成实现。

---

## 3. Project Rules（本项目通用规则）

> 这些是给项目本身的“开发规范”，重点让 AI 和人都遵守。

### 3.1 技术栈与环境约束

- 系统：Windows 7 X64 旗舰版，物理内存 ~8GB，可用 ~6GB。
- 运行时：.NET Framework 4.8（必须兼容 Win7）。
- UI：WinForms
- 架构：**分层架构 + 工业类库模式**：
  - UI（WinForms Shell）
  - Application/Services
  - Domain/Core
  - Communication（Modbus/EtherNet/IP）
  - DataAccess（SQLite 或 SQL Server）
  - Common/Base（日志、配置、工具）

### 3.2 分层结构约定

**1）UI 层（`ScrewRunout.App.WinForms`）**

- 只负责：
  - 展示：主界面、测量界面、历史记录、批头规格管理、系统设置；
  - 用户输入：按钮、下拉框、文本框。
- 不直接使用 Socket、不直接访问数据库、不做复杂业务逻辑。
- 与业务交互通过接口，例如：
  - `IRunoutMeasurementService`
  - `IBitSpecService`
  - `IMeasurementQueryService`

**2）Application / Services 层**

- 承接 UI 用例：
  - `RunoutMeasurementService`：一次测量流程（采样 → Max/Min → 判定 → 保存 → 事件通知）。
  - `BitSpecService`：批头规格增删改查。
  - `SystemConfigService`：读取/保存 IP、端口、采样周期等。
- 只依赖 Domain 接口和 Repository/Communication 接口，不依赖 WinForms。

**3）Domain/Core 层**

- 定义项目的业务概念和规则：
  - 实体：`ScrewBitSpec`, `RunoutMeasurement`, `DeviceConfig`, `SensorStatus` 等。
  - 接口：`ISensorClient`, `IMeasurementRepository`, `IBitSpecRepository`, `IAlarmOutput` 等。
- 不处理具体协议/数据库，只描述“我们想要什么能力”。

**4）Communication 层**

- 实现 `ISensorClient`，封装与 SENPUM/OW-EP2 的通讯：
  - 负责连接、重连、超时处理；
  - 提供高层方法：  
    - `Task<double> ReadCurrentValueAsync()`  
    - `Task<(double max, double min)> MeasurePeakValleyAsync(...)`  
    - `Task<SensorStatus> ReadStatusAsync()` 等。
- 内部可以使用已有 Modbus SDK 或新写的 ModbusTCP 客户端，但细节对上层透明。

**5）DataAccess 层**

- 使用 SQLite（优先）或 SQL Server 存储：
  - 批头规格 `ScrewBitSpec`；
  - 测量记录 `RunoutMeasurement`；
  - 基本配置。
- Repository 接口需要支持分页查询，避免一次取出所有历史记录。

**6）Common/Base 层**

- 日志封装（NLog/log4net）；
- 配置工具（ini/json）；
- 重试/超时辅助类；
- 时间、单位换算等通用工具。

---

### 3.3 业务规则：偏摆度测量

1. **偏摆度定义**
   - 运行时可选择两种模式之一：
     - **设备模式**：利用传感器控制器的运算值/P-P 模式，直接读取偏摆度；
     - **上位机模式**：在指定时间窗口内周期性采样位移值，计算  
       `runout = maxValue - minValue`。
   - 项目优先支持“设备模式”，上位机模式作为备选。

2. **一次测量流程（简化状态机）**

```text
Idle
  ↓（选择批头规格 & 螺丝到位或点击开始）
Preparing
  ↓（清零/清峰谷等准备动作完成）
Measuring
  ↓（测量周期结束或收到停止信号）
Completed / Aborted

Idle → Preparing

条件：已选择批头规格，且收到“螺丝到位”信号（外部输入或操作员点击“开始测量”）。

Preparing → Measuring

执行动作示例：

向设备发送清零 / 清峰谷命令（视具体测量模式而定）；

读取传感器状态，确认无错误；

准备动作完成后进入 Measuring。

Measuring 状态内部逻辑

设备模式：

等待设定的测量窗口时间（例如 1～3 秒）；

在窗口结束时读取设备给出的 P-P / 运算值作为本次偏摆度。

上位机模式：

在测量窗口内按采样周期（例如 10–50 ms）循环读取当前值；

在内存中维护 maxValue 和 minValue；

窗口结束时计算 runout = maxValue - minValue。

Measuring → Completed / Aborted

正常测量结束 → Completed：

计算出 runout；

与当前批头规格允差做判定，生成 OK/NG 结果；

写入数据库；

通知 UI 和报警输出。

发生错误 / 用户中止 → Aborted：

记录原因（通讯异常、设备错误码、操作员取消等）；

保留必要日志，视情况是否写入一条“异常记录”。

批头规格与允差配置

使用 ScrewBitSpec 实体和数据库表保存不同螺丝批头规格的信息，例如：

Name：规格名称（如 “Bit-4mm”、“Bit-3mm”）；

RunoutMin：允许偏摆下限；

RunoutMax：允许偏摆上限；

Comment：备注（客户、产品型号等）。

UI 必须提供“批头规格管理”界面，支持：

新增 / 编辑 / 删除规格；

防止误删正在使用的规格（需要二次确认）。

主测量界面必须始终显示：

当前选择的规格名称；

对应允差区间 [RunoutMin, RunoutMax]；

当前 runout 和判定结果（OK/NG）。

判定与报警规则

判定逻辑（统一在服务层实现）：

若 runout < RunoutMin 或 runout > RunoutMax → 判为 NG；

否则判为 OK。

报警输出分为两类：

软件报警（UI 层）：

在界面上以明显颜色/图标显示 OK/NG；

NG 时可选弹出提示或高亮当前记录。

硬件报警（通过 IAlarmOutput 接口）：

OK：驱动绿灯 / 允许工件流转；

NG：驱动红灯 / 蜂鸣器 / 与螺丝机或 PLC 联锁。

业务规则中 禁止 在 UI 层直接控制 IO 或 PLC，必须通过 IAlarmOutput 抽象实现，方便后续替换硬件。

3.4 异步与线程规则

异步编程基本要求

所有耗时操作（通讯、测量循环、数据库访问）必须使用 async/await 实现。

禁止在 UI 线程上使用 .Result、.Wait() 等方式阻塞异步任务。

长周期 Task（如测量循环、自动重连）需支持 CancellationToken 取消。

UI 线程与跨线程访问

WinForms 控件只能在 UI 线程访问：

后台 Task 更新 UI 时必须使用 Invoke / BeginInvoke。

不允许在通讯层或服务层中直接引用 WinForms 控件类型。

循环与定时器

实时采样循环使用 await Task.Delay(...) 或基于 System.Threading.Timer 的封装，避免 while(true) + Thread.Sleep(1) 这类“死循环式”写法。

UI 实时刷新（曲线、当前值）建议使用 WinForms Timer，以固定刷新频率从服务层读取最新数据，而不是每次采样就立即刷新 UI。

3.5 数据存储与追溯

数据存储技术选择

默认使用 SQLite 作为本地数据库存储测量记录和配置。

如客户要求集中存储，可增加 SQL Server 实现，但通过 Repository 接口屏蔽差异。

核心数据表设计建议（示意）

ScrewBitSpec：批头规格

Id（主键）

Name

RunoutMin

RunoutMax

Comment

RunoutMeasurement：测量记录

Id

Timestamp

ScrewBitSpecId

MaxValue

MinValue

Runout

RunoutMin

RunoutMax

Result（OK / NG）

Operator

StationName / DeviceId

ExtraInfo（条码、批次号等可选）

SystemConfig：系统配置

Key

Value

查询与导出

数据查询需支持：

按时间范围过滤；

按批头规格过滤；

按结果（OK/NG）过滤；

查询结果分页加载（例如每页 100 条），避免一次性加载大量数据。

提供导出 CSV/Excel 的功能，用于客户分析和备份。

3.6 日志与异常处理

日志要求

使用统一的日志接口记录关键事件：

应用启动 / 关闭；

通讯连接 / 断开 / 超时 / 重连；

测量开始 / 结束 / NG 结果；

未处理异常。

日志文件存放在可写目录（例如 D:\ScrewRunoutData\Logs），避免写入 Program Files 受 UAC 限制。

异常处理策略

可恢复异常（如单次读写超时）：

记录 Warning 级日志；

增加重试 / 自动重连机制；

在 UI 上给出非阻塞提示（状态栏或小图标）。

不可恢复异常（如数据库损坏、配置严重错误）：

记录 Error 级日志；

向用户给出明确提示（需联系维护 / 重装系统等）。

禁止在库代码中“吞掉异常”，至少要记录日志或向上抛出。

3.7 配置与部署

配置管理

以下信息必须可配置（文件 + UI）：

传感器网关 IP、端口；

采样周期、测量窗口时长；

默认批头规格；

数据库文件路径、日志路径。

建议：

系统级配置（IP、端口等）→ ini/json 配置文件；

业务级配置（批头规格）→ 数据库存储。

部署目录规划

建议安装路径：C:\ScrewRunoutApp（程序文件）；

建议数据路径：D:\ScrewRunoutData（数据库、日志、导出文件等）。

程序编译为 x86，发布时仅包含必要依赖，减少现场维护成本。

更新与备份

更新程序时保留数据目录，确保数据库与日志不被覆盖；

定期备份数据库文件到服务器或 U 盘，防止工控机硬盘损坏导致数据丢失。

3.8 测试与质量保证

单元测试

对 Core 和 Services 层的重要逻辑编写单元测试，例如：

偏摆度 runout 计算；

判定 OK/NG 的逻辑；

批头规格配置的增删改查。

通讯层可通过模拟 ISensorClient（假设备）进行测试，减少对真实硬件依赖。

现场联调与长时间测试

在实际工控机 + 真实硬件环境中进行：

长时间运行测试（至少覆盖一个完整班次）；

断网、关机重启、传感器掉电等情况的行为验证；

异常场景下系统是否能恢复或给出正确提示。

3.9 6A + 5S 在项目中的落地（与 AI 协作）

6A 落地

每次在 Cursor / ChatGPT 中提新需求时：

明确写出 Aim（本次要实现什么）；

让 AI 简要 Analyze（会改动哪些层/类）；

先要 Architect（类、接口、方法设计），确认后再生成代码；

生成后的代码由 AI 自查（Assess），看是否符合本 README；

如有问题，再逐步 Adjust，而不是推翻重写。

5S 落地

Scope：一次只推进一个小任务，不在一个分支里混太多改动；

Slice：把大功能拆成若干可独立编译运行的小迭代；

Schedule：在 TODO/看板上排好优先级，先完成关键链路（通讯→测量→存储）；

Ship：先让功能“能用”，然后再考虑“好用”和“好看”；

Sharpen：每完成一个阶段，整理命名/注释/文档，让项目始终保持可读性。
