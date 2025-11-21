# 分析ModbusTCP通信协议
_Exported on 2025/11/20 at GMT+8 9:39:13 from Cursor (1.7.54)_

---

**User**

详细分析这两个文件，重点分析通信协议部分，我需要实现ModbusTCP通信，仅分析不输出代码。

---

**Cursor**

我来详细分析这两个文件中的ModbusTCP通信协议部分。

[模式: 研究], [AI模型: 未知]

**观察目标：** OW-EN2系列传感器的ModbusTCP通信协议

**当前状况：** 
遇到技术限制 - 提供的两个文件均为二进制格式（PDF和DOCX），无法直接读取文本内容进行分析。

**提问澄清：**
为了完成ModbusTCP通信协议的详细分析，我需要以下任一方式的帮助：

1. **您能否提供文档的文本版本？** （.txt或.md格式）
2. **或者您可以直接告诉我关键信息：**
   - 设备的Modbus寄存器地址表
   - 支持的功能码（如03读保持寄存器、06写单个寄存器等）
   - TCP连接参数（默认端口、IP设置等）
   - 数据格式（大小端、数据类型等）
3. **或者您可以截图文档中的通信协议章节**，我可以从图片中提取信息

**当前已知：**
- ✅ 项目名称：RunoutInspection（偏摆度检测）
- ✅ 目标设备：OW-EN2系列传感器（可能是MT1型号）
- ✅ 通信需求：需要实现ModbusTCP协议
- ✅ 开发环境：C#（.NET Framework，从项目文件结构判断）
- ❓ 具体协议细节：待获取

**建议操作：**
如果您现在打开了文档，可以手动复制通信协议相关章节的文本内容粘贴给我，我将立即进行详细分析。通常这类文档的关键章节包括：
- Modbus寄存器映射表
- 通信参数配置
- 数据读写示例
- 错误码说明

您希望采用哪种方式提供信息？

---

**User**

详细分析这个txt文件，仅分析不输出代码

---

**Cursor**

[模式: 研究], [AI模型: 未知]

## OW-EN2 通信模块 MODBUS TCP 协议详细分析

基于提供的文档，我对ModbusTCP通信协议进行深入分析，以下是关键技术要点：

---

### 一、MODBUS TCP 帧结构分析

#### 1.1 **MBAP报文头（7字节固定头部）**

| 字段 | 字节数 | 说明 | 关键点 |
|------|--------|------|--------|
| **事务处理标识** | 2字节 | 请求/响应配对序号 | 需自增管理，用于并发请求的匹配 |
| **协议标识符** | 2字节 | 固定为 `0x0000` | MODBUS协议标准值 |
| **长度** | 2字节 | 后续数据字节长度 | 包括单元标识符+PDU部分 |
| **单元标识符** | 1字节 | OW-EN2通信模块ID | **初始值0x01，可修改** |

**关键发现：**
- TCP模式下无CRC校验（TCP层已保证）
- 单元标识符等同于RTU模式的从站地址
- 支持基于事务ID的并发通信

#### 1.2 **MODBUS PDU（协议数据单元）**

**支持的功能码：**
- `0x03`：读保持寄存器（Read Holding Registers）- **最常用**
- `0x06`：写单个寄存器（Write Single Register）
- `0x10`：写多个寄存器（Write Multiple Registers）

**特殊地址编码机制：**
```
寄存器地址 = [高字节：传感器设备地址] + [低字节：数据编号]
示例：0x010A 表示第1台传感器的0x0A号数据
```

**这是OW-EN2的核心特性：** 通过寄存器地址高字节管理多台下级传感器，与传统Modbus不同。

---

### 二、数据寄存器映射深度解析

#### 2.1 **只读数据寄存器（用于测量采集）**

```plaintext
寄存器地址 = [高字节：传感器设备地址] + [低字节：数据编号]
示例：0x010A 表示第1台传感器的0x0A号数据
```

| 寄存器地址 | 寄存器数 | 名称 | 数据范围 | 核心用途 |
|------------|----------|------|----------|----------|
| **0x01** (1) | 2 | **判断值 P.V.** | ±199.9999 | **主显示值，实时测量** |
| **0x03** (3) | 2 | **原始值 R.V.** | ±199.9999 | 未处理的瞬时值 |
| **0x05** (5) | 2 | **运算值** | ±199.9999 | 平均值/差值等计算结果 |
| **0x07** (7) | 2 | **峰值保持** | ±199.9999 | **P-P模式最大值** ⭐ |
| **0x09** (9) | 2 | **谷值保持** | ±199.9999 | **P-P模式最小值** ⭐ |
| **0x0B** (11) | 1 | 控制输出状态 | 见编码 | 判定结果编码 |
| **0x0C** (12) | 1 | 错误状态 | 位标志 | 12位错误标志 |
| **0x0D** (13) | 2 | 模拟输出值 | ±5V/4-20mA | 仅主机支持 |
| **0x0F** (15) | 1 | 外部输入状态 | bit0-4 | 外部触发信号 |

**偏摆度测量关键寄存器：**
- **峰值（0x07）和谷值（0x09）是实现偏摆度的核心**
- 偏摆度 = 峰值 - 谷值（Runout = Peak - Valley）
- 这两个寄存器各占2个16位寄存器（32位浮点数）

**控制输出状态编码规则：**
```
0 = 所有输出OFF
1 = HIGH输出ON（上限报警）
2 = GO输出ON（合格）
4 = LOW输出ON（下限报警）
5 = 错误输出
8 = HH输出ON（上上限）
16 = LL输出ON（下下限）
```

**错误状态位标志（12位）：**
- bit0: 过流错误 (ErC)
- bit1: 传感器头错误 (ErH)
- bit2: 头部系统错误 (ErH.sys)
- bit3: EEPROM错误 (ErE)
- bit4: 堵塞检测错误 (Er.chk)
- bit5: 自定时延迟错误 (Er.dLY)
- bit6: 单元台数错误 (Er.unt)
- bit7: 通信错误 (Er.con)
- bit8: 运算错误 (Er.CAL)
- bit9: 运算专用模式错误
- bit10: ALL.GO输出错误
- bit11: 模拟量输出错误 (ErA)

#### 2.2 **读写参数寄存器（用于控制和配置）**

**控制类寄存器（触发执行）：**
| 地址(十六进制) | 名称 | 功能 | 触发方式 |
|----------------|------|------|----------|
| **0x1C** (28) | 零点漂移执行 | 执行零点调整 | 写1触发 |
| **0x1D** (29) | 漂移复位 | 清除零点偏移 | 写1触发 |
| **0x1E** (30) | 设备复位 | 软件复位 | 写1触发 |
| **0x1F** (31) | 初始复位 | **恢复出厂设置** | 写1触发 ⚠️ |
| **0x20** (32) | 错误清除 | 清除可恢复错误 | 写1触发 |

**配置类寄存器（阈值设定）：**

通道结构（0-3通道）：
- 每个通道支持5种阈值：HIGH、LOW、HH、LL、预设值
- **通道0寄存器地址示例：**
  - HIGH设定值：0x30-0x31 (48-49，2个寄存器)
  - LOW设定值：0x39-0x3A (57-58，2个寄存器)
  - HH设定值：0x49-0x4A (73-74，2个寄存器)
  - LL设定值：0x51-0x52 (81-82，2个寄存器)
  - 预设值：0x41-0x42 (65-66，2个寄存器)

**系统配置寄存器：**
| 地址 | 名称 | 范围 | 说明 |
|------|------|------|------|
| 0x30 (48) | 通道选择 | 0-3 | 切换测量通道 |
| 0x69 (105) | 漂移值存储 | 0/1 | 0=保存，1=不保存 |
| 0x6A (106) | 键锁定 | 0/1/2 | 0=解锁，1=部分锁，2=全锁 |
| 0x6C (108) | 输出格式 | 0/1 | 0=常开NO，1=常闭NC |
| **0x77** (119) | **运算功能设定** | 见编码 | **多传感器计算模式** ⭐ |

**运算功能设定编码（0x77寄存器）：**
```
编码 = [十位：运算模式] + [个位：计算类型]

计算类型（个位）：
0 = 最大值
1 = 最小值
2 = 平面度
3 = 平均值
4 = 基准差
5 = 弯曲
6 = 翘曲
7 = 厚度

运算模式（十位）：
0 = 不使用运算功能
1 = 使用运算功能
2 = 运算专用模式

示例：值12表示"使用运算功能(1) + 平面度计算(2)"
```

---

### 三、通信异常处理机制

#### 3.1 **MODBUS标准异常响应**

**异常响应格式：**
```
功能码 = 原功能码 + 0x80
后跟1字节异常码
```

**标准异常码：**
| 异常码 | 名称 | 含义 | 应对策略 |
|--------|------|------|----------|
| 0x01 | 非法功能 | 不支持的功能码 | 检查功能码是否正确 |
| 0x02 | 非法地址 | 寄存器地址不存在/越界 | 检查地址范围 |
| 0x03 | 非法数据值 | 写入值超范围/无效 | 检查数据范围 |
| 0x04 | 从站故障 | 设备不可恢复错误 | 设备复位/维修 |
| 0x06 | 从站忙 | 设备正在处理长操作 | 延迟重试 |

**超时无响应情况：**
- CRC错误（RTU模式）
- TCP连接断开
- 设备离线

#### 3.2 **ASCII模式错误码（OW-EN2特定）**

虽然本项目使用ModbusTCP，但了解这些错误码有助于理解设备行为：

| 错误码 | 含义 | 可能原因 |
|--------|------|----------|
| 005 | 写入失败 | 只读寄存器/拒绝更改 |
| 009 | 数据超范围 | 写入值超限 |
| 012 | 无法执行动作 | 当前状态禁止操作 |
| 014 | 禁止写入 | 受保护寄存器 |
| 016 | 禁止读取 | 数据不可读/无效 |
| 020 | 数据编号超范围 | 寄存器不存在 |
| 022 | 读取值超范围 | 传感器值溢出 |
| 032 | 不支持ID/数据号 | 设备不兼容 |
| 155 | 控制器类型不支持 | 型号不兼容 |
| 252 | 设备ID错误 | ID不匹配 |
| 253 | CRC校验失败 | 数据损坏 |
| 255 | 命令格式错误 | 帧结构错误 |

---

### 四、偏摆度测量业务流程分析

基于寄存器映射，推导出两种测量模式：

#### 4.1 **设备模式（推荐）**

**流程：**
1. **准备阶段：**
   - 清除峰谷值（可能需要写入特定控制寄存器或执行复位）
   - 检查错误状态寄存器（0x0C）确保无故障

2. **测量阶段：**
   - 设备内部自动更新峰值（0x07）和谷值（0x09）
   - 等待测量窗口时长（如3秒）

3. **读取结果：**
   - 读取峰值寄存器（0x07，2个寄存器）
   - 读取谷值寄存器（0x09，2个寄存器）
   - 计算：Runout = Peak - Valley

4. **判定：**
   - 与预设的HIGH/LOW阈值比较
   - 读取控制输出状态（0x0B）验证判定结果

**优点：** 
- 设备硬件实时采样，不丢数据
- 上位机负载低
- 测量精度高

#### 4.2 **上位机模式（备选）**

**流程：**
1. 以固定周期（如50ms）循环读取P.V.值（0x01）
2. 上位机维护max/min变量
3. 测量窗口结束后计算runout

**缺点：**
- 受通信周期限制，可能丢失瞬时峰值
- 网络抖动影响测量
- 不推荐用于高精度场景

---

### 五、关键技术要点总结

#### 5.1 **寄存器地址编码规则**
- **高字节 = 传感器设备地址**（1-N台）
- **低字节 = 数据编号**（功能寄存器）
- 例如：读取第1台传感器的峰值 → 地址0x0107

#### 5.2 **数据类型与字节序**
- 测量值使用2个16位寄存器（32位）
- 数据范围：±199.9999（需确认是否为IEEE 754浮点数）
- **需要注意大小端转换**（Modbus标准为大端序）

#### 5.3 **P-P模式关键点**
- 峰值保持和谷值保持仅在P-P模式下有效
- 需确认如何启动/停止P-P采样
- 可能需要通过外部输入（0x0F）或控制寄存器触发

#### 5.4 **多传感器支持**
- 运算功能（0x77）支持多台传感器联动
- 平面度、弯曲度等计算需要多点测量
- 单台测量时该功能不可用

#### 5.5 **异常处理策略**
1. **连接层：** 超时重连机制
2. **协议层：** 解析异常响应码
3. **业务层：** 错误状态寄存器（0x0C）监控
4. **日志：** 记录所有通信异常和设备错误

#### 5.6 **批量操作优化**
- 功能码0x03支持一次读取多个连续寄存器
- 可一次读取峰值+谷值（地址0x07，数量4个寄存器）
- 减少通信往返次数，提高效率

---

### 六、项目实施建议（基于架构规则）

#### 6.1 **Communication层设计要点**
- 封装MBAP头构建逻辑
- 实现事务ID管理（线程安全自增）
- 处理大小端转换
- 实现功能码0x03/0x06/0x10的请求/响应解析
- 异常响应自动重试机制
- 连接池管理（长连接复用）

#### 6.2 **核心接口方法**
```
接口方法建议：
- ReadPeakValleyAsync() → (peak, valley)  // 读取峰谷值
- ReadCurrentPVAsync() → double  // 读取当前判断值
- ReadErrorStatusAsync() → ErrorFlags  // 读取错误状态
- WriteThresholdAsync(channel, high, low)  // 写入阈值
- TriggerZeroResetAsync()  // 零点复位
- ClearErrorAsync()  // 清除错误
```

#### 6.3 **数据实体设计**
```
实体建议：
- SensorRegisterAddress（传感器地址+数据编号的封装）
- ModbusRequest/ModbusResponse（请求响应对象）
- SensorErrorStatus（错误状态位标志枚举）
- ControlOutputState（输出状态枚举）
```

#### 6.4 **测试验证要点**
1. 单寄存器读写测试
2. 批量寄存器读取测试
3. 峰谷值实时性验证
4. 异常响应处理测试
5. 长时间稳定性测试（网络断线重连）
6. 多传感器并发测试

---

### 七、潜在风险与注意事项

⚠️ **高风险点：**
1. **峰谷值清除机制未明确** - 文档未说明如何清除P-P保持值，需实验验证
2. **数据格式未确认** - 32位数据的具体编码（浮点/定点）需实测
3. **P-P模式触发条件** - 如何启动峰谷保持模式未详细说明
4. **寄存器地址高字节** - 单台设备时高字节应为0x01还是0x00需确认

⚠️ **兼容性风险：**
- 运算功能寄存器（0x77）写入前需确认单台传感器是否允许
- 初始复位（0x1F）会清除所有用户配置，需严格权限控制

⚠️ **性能风险：**
- ModbusTCP默认端口502，需确认OW-EN2实际端口
- 连续读取峰谷值的最小间隔时间未说明
- 网络抖动对测量实时性的影响需评估

---

**结论：** 本文档提供了完整的ModbusTCP通信协议规范，寄存器映射清晰，但在峰谷值清除、P-P模式控制等关键细节上需要结合设备实测补充。建议优先实现基础的读写功能，再逐步完善偏摆度测量的完整流程。

```plaintext
0 = 所有输出OFF
1 = HIGH输出ON（上限报警）
2 = GO输出ON（合格）
4 = LOW输出ON（下限报警）
5 = 错误输出
8 = HH输出ON（上上限）
16 = LL输出ON（下下限）
```

```plaintext
0 = 所有输出OFF
1 = HIGH输出ON（上限报警）
2 = GO输出ON（合格）
4 = LOW输出ON（下限报警）
5 = 错误输出
8 = HH输出ON（上上限）
16 = LL输出ON（下下限）
```

```plaintext
编码 = [十位：运算模式] + [个位：计算类型]

计算类型（个位）：
0 = 最大值
1 = 最小值
2 = 平面度
3 = 平均值
4 = 基准差
5 = 弯曲
6 = 翘曲
7 = 厚度

运算模式（十位）：
0 = 不使用运算功能
1 = 使用运算功能
2 = 运算专用模式

示例：值12表示"使用运算功能(1) + 平面度计算(2)"
```

```plaintext
功能码 = 原功能码 + 0x80
后跟1字节异常码
```

```plaintext
接口方法建议：
- ReadPeakValleyAsync() → (peak, valley)  // 读取峰谷值
- ReadCurrentPVAsync() → double  // 读取当前判断值
- ReadErrorStatusAsync() → ErrorFlags  // 读取错误状态
- WriteThresholdAsync(channel, high, low)  // 写入阈值
- TriggerZeroResetAsync()  // 零点复位
- ClearErrorAsync()  // 清除错误
```

```plaintext
实体建议：
- SensorRegisterAddress（传感器地址+数据编号的封装）
- ModbusRequest/ModbusResponse（请求响应对象）
- SensorErrorStatus（错误状态位标志枚举）
- ControlOutputState（输出状态枚举）
```

---

**User**

这个说明书不能读取嘛

---

**Cursor**

[模式: 研究], [AI模型: 未知]

**观察目标：** DOCX文件读取限制

**当前已知：**
- ✅ DOCX文件存在于工作区（OW-EN2系列 说明书 20250611.docx）
- ❌ `read_file` 工具无法直接读取DOCX文件
- ✅ 已成功分析了提取的TXT文件（OW-EN2 通信模块 MODBUS TCP 通信帧结构与数据寄存器映.txt）

**技术原因说明：**

DOCX文件是 **二进制/压缩格式**，不是纯文本文件：
- DOCX实际上是一个ZIP压缩包，内部包含XML、图片等多种文件
- Cursor的 `read_file` 工具设计为读取纯文本文件（.txt、.cs、.py等）
- 直接读取会得到乱码的二进制数据，无法解析

**可行的替代方案：**

1. **您已经提供了TXT提取文件** ✅
   - 我刚才分析的 "OW-EN2 通信模块 MODBUS TCP 通信帧结构与数据寄存器映.txt" 包含了通信协议的核心内容
   - 这个方式是最有效的

2. **手动复制粘贴**
   - 您可以在Word中打开文档，复制需要的章节文本直接粘贴给我

3. **转换为PDF后提取** （如果您有OW-EN2数据表-MT1.pdf的文本版本）
   - 但PDF也面临同样的读取限制

4. **导出为TXT格式**
   - Word中"另存为" → 选择"纯文本(.txt)"格式

**提问澄清：**

现在我已经详细分析了通信协议的TXT文件。请问：

1. **说明书中是否有TXT文件未涵盖的重要内容？** 比如：
   - P-P模式的详细操作步骤
   - 峰谷值清除的具体方法
   - 设备默认IP/端口配置
   - 接线定义和硬件连接说明

2. **您希望我重点关注哪些方面？**
   - 硬件连接和配置？
   - 更详细的功能说明？
   - 应用示例和使用场景？

3. **或者直接告诉我具体想了解的问题**，我可以根据已有的协议知识回答

**建议操作：**
如果说明书中有关键章节（如"峰谷测量模式配置"、"网络参数设置"等），您可以：
- 截图发给我（我可以识别图片中的文字）
- 或复制相关段落文本粘贴在对话中

您希望了解说明书中的哪些具体内容？

---

**User**

详细分析这个文档

---

**Cursor**

[模式: 研究], [AI模型: 未知]

## OW-EN2_MT1_Comm.md 深度分析报告

这是一份**专门为螺丝偏摆度检测项目定制的通信速查文档**，相比之前的TXT文件，它更加系统化和业务导向。以下是详细分析：

---

## 一、系统架构与通信拓扑（第0-1节）

### 1.1 **三层架构清晰定义**

```
上位机（Win7 x64 + C# WinForms + .NET 4.8）
    ↓ TCP/IP (以太网)
OW-EN2 通讯模块（网关设备）
    ↓ 内部总线（扩展接口）
MT1 控制器（激光位移传感器）
```

**关键发现：**
- OW-EN2 是**网关型设备**，不是传感器本身
- MT1 才是实际的测量控制器
- 上位机不直接与 MT1 通信，必须通过 OW-EN2 中转

### 1.2 **网络配置要点**

| 配置项 | 默认值 | 注意事项 |
|--------|--------|----------|
| IP地址 | **无固定IP** | ⚠️ 需要DHCP或手动配置 |
| TCP端口 | **64000** | 非标准Modbus端口（标准为502） |
| Unit ID | **0x01** | 可修改，需掉电保存 |
| 协议模式 | **DIP开关选择** | 必须设为MODBUS_TCP |

**重要提醒：**
- ❗ 端口64000与标准Modbus（502）不同，上位机配置必须可调
- ❗ IP地址需要在OW-EN2**上电后**才能设置
- ❗ 协议模式通过**物理DIP开关**选择，不能软件切换

---

## 二、Modbus-TCP帧结构深化理解（第2-3节）

### 2.1 **MBAP头部详解**

与之前TXT文件一致，但文档强调了关键点：

```
[Transaction ID (2B)] [Protocol ID=0x0000 (2B)] [Length (2B)] [Unit ID (1B)]
                                                                    ↓
                                                           OW-EN2通讯模块ID
```

**Unit ID的特殊含义：**
- 在传统Modbus中，Unit ID = 从站设备地址
- 在OW-EN2体系中，Unit ID = **通讯模块ID**
- MT1设备地址通过**寄存器地址高字节**编码

### 2.2 **寄存器地址编码机制（核心重点）**

```plaintext
上位机（Win7 x64 + C# WinForms + .NET 4.8）
    ↓ TCP/IP (以太网)
OW-EN2 通讯模块（网关设备）
    ↓ 内部总线（扩展接口）
MT1 控制器（激光位移传感器）
```

```plaintext
[Transaction ID (2B)] [Protocol ID=0x0000 (2B)] [Length (2B)] [Unit ID (1B)]
                                                                    ↓
                                                           OW-EN2通讯模块ID
```

```
完整寄存器地址 = [高字节: MT1设备地址] [低字节: 数据编号]

示例1：读取第1台MT1的P.V值（数据编号=1）
  寄存器地址 = 0x0101
  高字节 0x01 → 第1台MT1
  低字节 0x01 → 数据编号1（P.V值）

示例2：读取第1台MT1的峰值（数据编号=7）
  寄存器地址 = 0x0107
```

**这个机制解决了什么问题？**
- 允许一个OW-EN2模块管理**多台MT1控制器**
- 通过一个Modbus连接访问不同设备的不同数据
- 与传统Modbus"一个从站地址对应一个设备"的模式不同

### 2.3 **通讯模块ID查询与修改**

文档提供了一个重要功能：**动态发现模块ID**

```
功能码 0x03，寄存器地址 0x00FF
↓
返回当前 OW-EN2 的 Unit ID
```

这对于现场调试非常有用，避免"不知道设备ID连不上"的问题。

---

## 三、OW-EN2自身数据编号（第4节）

这是TXT文件中**没有详细展开**的内容，非常重要：

### 3.1 **系统诊断寄存器**

| 数据编号 | 功能 | 类型 | 业务用途 |
|---------|------|------|----------|
| **15** | 已连接控制器数量 | R | **启动自检：验证MT1是否连接** ⭐ |
| **16** | 各控制器错误状态汇总 | R | **位图：bit0=设备1出错** |
| **17** | 当前值0属性状态 | R | 超量程/无效状态检测 |
| **23** | 通讯端口号 | R/W | **动态修改TCP端口** |
| **24-28** | 输出1-5汇总 | R | HIGH/GO/LOW/HH/LL输出状态 |
| **29** | 输出状态汇总 | R | 各控制器是否有输出 |
| **30-32** | 无效/欠范围/超范围 | R | 每位对应一个控制器ID |

**推荐的启动序列：**
1. 连接OW-EN2
2. 读取数据编号15 → 确认MT1数量（应为1）
3. 读取数据编号16 → 检查是否有错误
4. 继续正常业务流程

**诊断页面设计建议：**
```
设备状态面板：
- MT1连接数：[数据编号15] 
- 通讯模块错误：[数据编号16的bit解码]
- 测量值状态：[数据编号17/30-32]
```

---

## 四、MT1数据编号完整映射（第5节，核心）

### 4.1 **测量值寄存器（与偏摆度直接相关）**

| 数据编号 | 地址 | 字节数 | 名称 | 测量场景 |
|---------|------|--------|------|----------|
| **1** | 0x0001 | 2寄存器 | **P.V（判断值）** | **实时位移显示** ⭐ |
| **3** | 0x0003 | 2寄存器 | R.V（原始值） | 未滤波瞬时值 |
| **5** | 0x0005 | 2寄存器 | 运算值 | 多传感器计算结果 |
| **7** | 0x0007 | 2寄存器 | **峰值保持** | **P-P模式最大值** ⭐⭐⭐ |
| **9** | 0x0009 | 2寄存器 | **谷值保持** | **P-P模式最小值** ⭐⭐⭐ |

**偏摆度测量公式（明确）：**
```
Runout（偏摆度） = 峰值（数据编号7） - 谷值（数据编号9）
```

**数据格式说明（重要补充）：**
- 每个测量值占**2个16位寄存器** = 32位
- 范围：±199.9999
- 文档提示需根据"整数+小数位"换算，但未明确是否为IEEE 754浮点数
- **这是需要实测验证的关键点** ⚠️

### 4.2 **判定与错误状态寄存器**

#### 控制输出状态（数据编号11）

```
值 = 0  → 所有输出OFF
值 = 1  → HIGH输出ON（超上限）
值 = 2  → GO输出ON（合格）✅
值 = 4  → LOW输出ON（低于下限）
值 = 5  → 错误输出 ⚠️
值 = 8  → HH输出ON（超上上限）
值 = 16 → LL输出ON（低于下下限）
```

**业务逻辑映射：**
```csharp
// 伪代码
int outputState = ReadRegister(deviceAddr=1, dataNo=11);
if (outputState == 2) {
    // GO输出 → 显示绿灯，偏摆度合格
} else if (outputState == 5) {
    // 错误输出 → 显示黄灯，设备故障
} else {
    // 其他 → 显示红灯，偏摆度NG
}
```

#### 错误状态寄存器（数据编号12，12位标志）

| Bit | 错误类型 | 说明 | 恢复方式 |
|-----|----------|------|----------|
| 0 | 过流错误 ErC | 传感器电流异常 | 检查接线 |
| 1 | 传感器头错误 ErH | 传感器头故障 | 更换传感器头 |
| 2 | 头系统错误 ErH.sys | 系统级故障 | 重启设备 |
| 3 | EEPROM错误 ErE | 存储器损坏 | 初始复位 |
| 4 | 堵塞检测错误 Er.chk | 光路堵塞 | 清理遮挡物 |
| 7 | 通信错误 Er.con | OW-EN2与MT1通信失败 | 检查连接 |
| 8 | 运算错误 Er.CAL | 多传感器计算错误 | 检查运算配置 |

**错误处理建议：**
```
上位机逻辑：
1. 轮询数据编号12（如每500ms）
2. 解析bit标志
3. UI显示具体错误类型
4. 提供"清除错误"按钮 → 写数据编号32=1
```

### 4.3 **控制类寄存器（触发动作）**

| 数据编号 | 功能 | 触发方式 | 用途场景 |
|---------|------|----------|----------|
| **28** | 零点漂移执行 | 写1触发 | 温漂补偿 |
| **29** | 零点漂移复位 | 写1触发 | 取消补偿 |
| **30** | 设备复位 | 写1触发 | 软件重启 |
| **31** | 初始复位 | 写1触发 | **恢复出厂设置** ⚠️ |
| **32** | 错误清除 | 写1触发 | 清除可恢复错误 |

**写入模式说明（重要）：**
- 这些寄存器是**边沿触发型**
- 写入1 → 执行动作
- 读取时返回最后写入的值（不是动作状态）
- **建议写入后延迟100-500ms再读取状态确认**

### 4.4 **阈值配置寄存器（通道0-3）**

文档明确了**4个独立通道**的阈值结构：

```
每个通道包含5种阈值：
- HIGH设定值（上限）
- LOW设定值（下限）
- HH设定值（上上限）
- LL设定值（下下限）
- 预设值（漂移目标值）

通道0示例：
- HIGH: 数据编号48-49（2寄存器）
- LOW:  数据编号57-58（2寄存器）
- HH:   数据编号73-74（2寄存器）
- LL:   数据编号81-82（2寄存器）
- 预设: 数据编号65-66（2寄存器）
```

**业务决策点：**
> 文档建议："最简单的做法是先在MT1上手动设定阈值，上位机主要负责读取结果和记录数据"

这意味着：
- **初期**：不需要实现阈值配置界面
- **后期**：根据需求在"批头规格管理"中支持远程修改阈值

### 4.5 **检测模式配置（核心重点）**

#### 运算功能（数据编号119）

```
编码 = [十位: 运算模式] + [个位: 计算类型]

运算模式（十位）：
0 = 不使用运算功能
1 = 使用运算功能
2 = 运算专用模式

计算类型（个位）：
0 = 最大值
1 = 最小值
2 = 平面度
3 = 平均值
4 = 基准差
5 = 弯曲
6 = 翘曲
7 = 厚度

示例：
值 = 0  → 关闭运算
值 = 12 → 使用运算(1) + 平面度(2)
值 = 13 → 使用运算(1) + 平均值(3)
```

**螺丝偏摆项目的应用：**
- 单台传感器测量 → 运算功能设为**0**（不使用）
- 多点测量平面度 → 可能需要设为**12**（平面度）

#### 检测模式（数据编号140）⭐⭐⭐

**这是偏摆度测量的核心配置：**

```
0 = 标准模式（Std）
1 = NG保持
2 = 峰值模式
3 = 谷值模式
4 = 峰值至峰值模式（P-P）← 螺丝偏摆度使用
```

**P-P模式工作原理：**
```
1. 设置检测模式为4
2. 配置测量窗口（定时类别/自定时等级）
3. 测量周期内：
   - MT1自动记录最大值 → 数据编号7
   - MT1自动记录最小值 → 数据编号9
4. 上位机读取峰谷值并计算偏摆度
```

#### 响应时间（数据编号142）

影响测量速度与噪声的关键参数：

```
根据传感器型号不同：
- HSP模式：极高速（微秒级）
- 高速：5ms / 10ms
- 普通：20ms / 50ms
- 慢速：100ms / 200ms
```

**螺丝偏摆场景选择：**
- 螺丝旋转快（如<1秒/周） → 选择HSP或高速
- 螺丝旋转慢 → 选择普通或慢速（噪声更低）

#### 定时类别（数据编号143-149）

文档提到的**自定时测量**机制：

```
143: 定时类别
  - 外部计时：依赖外部输入信号
  - 自上升：测量值上升到阈值时开始
  - 自下降：测量值下降到阈值时开始

144: 自定时等级（触发阈值）
146: 自定时延迟类别
147: 用户指定延迟时间
149: 静止保持延迟稳定范围
```

**两种测量触发方式：**

| 方式 | 配置 | 适用场景 |
|------|------|----------|
| 外部触发 | 定时类别=外部计时 | 螺丝机提供"开始测量"信号 |
| 上位机控制 | 定时类别=标准，上位机定时读取 | 无外部信号，手动/软件触发 |

---

## 五、业务流程映射（第6-7节）

### 5.1 **推荐的偏摆度测量流程（方案A）**

文档在第7.1节给出了明确的推荐方案：

```
【准备阶段】
1. 设置MT1检测模式（数据编号140）= 4（P-P模式）
2. 配置响应时间（数据编号142）
3. 配置定时参数（数据编号143-149）

【测量阶段】
1. （可选）触发测量开始（外部信号或上位机控制）
2. 等待测量窗口结束（如3秒）
3. 读取峰值（数据编号7）
4. 读取谷值（数据编号9）

【判定阶段】
1. 上位机计算：Runout = Peak - Valley
2. 与预设允差比较：
   if RunoutMin < Runout < RunoutMax:
       结果 = OK
   else:
       结果 = NG
3. （可选）读取MT1判定结果（数据编号11）验证

【保存阶段】
1. 将测量记录写入数据库
2. 更新UI显示
3. 触发报警输出（红绿灯/蜂鸣器）
```

**与Project Rules中状态机的对应：**

| Project Rules状态 | MT1操作 | 数据编号 |
|-------------------|---------|----------|
| Idle | 等待触发 | - |
| Preparing | 检查错误状态，可选清除峰谷值 | 12, 32 |
| Measuring | 等待测量窗口 | - |
| Completed | 读取峰谷值，计算偏摆度 | 7, 9 |
| Aborted | 读取错误状态 | 12 |

### 5.2 **UI界面与数据编号对应（第7.2节）**

文档提供了非常明确的界面设计指导：

#### 实时测量界面

```
┌─────────────────────────────────┐
│ 当前测量值（P.V）: [数据编号1]  │
│ 原始值（R.V）:     [数据编号3]  │
│                                  │
│ P-P峰值:          [数据编号7]   │
│ P-P谷值:          [数据编号9]   │
│ 偏摆度:           [7-9]计算     │
│                                  │
│ 判定结果:         [数据编号11]  │
│   ● GO / ● NG / ● 错误          │
└─────────────────────────────────┘
```

#### 设备状态栏

```
┌──────────────────────────────────┐
│ MT1错误状态: [数据编号12 bit解码]│
│ ✓ 正常 / ⚠ 过流 / ⚠ 传感器头错误  │
│                                   │
│ OW-EN2状态:                       │
│ - 连接设备数: [数据编号15]        │
│ - 错误汇总:   [数据编号16]        │
└──────────────────────────────────┘
```

#### 控制/维护界面

```
┌─────────────────────────────────┐
│ [零点漂移] ← 写数据编号28=1      │
│ [漂移复位] ← 写数据编号29=1      │
│ [设备复位] ← 写数据编号30=1      │
│ [清除错误] ← 写数据编号32=1      │
│                                  │
│ 检测模式: [P-P模式▼]             │
│           ↑ 写数据编号140=4      │
│ 响应时间: [高速▼]                │
│           ↑ 写数据编号142        │
└─────────────────────────────────┘
```

---

## 六、功能码使用策略（第6节）

### 6.1 **功能码优先级建议**

文档明确给出了实施策略：

```
优先使用：
✅ 0x03（Read Holding Registers） - 读取所有数据
✅ 0x06（Write Single Register）  - 写入参数/触发控制

谨慎使用：
⚠️ 0x10（Write Multiple Registers）
   - 不推荐一次写很多不同数据编号
   - 多台设备时可能导致异常
   - 仅在必要时少量使用
```

**实施建议：**
- Communication层优先实现0x03和0x06
- 0x10功能作为可选扩展
- 批量操作通过多次0x06实现

### 6.2 **批量读取优化**

文档提到可以"从所有传感器同时读取"：

```
特殊起始功能码：0x53
用于批量读取多台MT1的相同数据
（本项目单台MT1，暂不需要）
```

**单台MT1的优化策略：**
```
方案1（分次读取）：
- 读取P.V：  功能码03，地址0x0101，数量2
- 读取峰值：功能码03，地址0x0107，数量2
- 读取谷值：功能码03，地址0x0109，数量2

方案2（连续读取）：
- 一次读取峰值+谷值：
  功能码03，地址0x0107，数量4
  （因为7和9是连续的数据编号）
```

---

## 七、与TXT文档的差异与补充

| 维度 | TXT文档 | MD文档（本文档） |
|------|---------|------------------|
| **定位** | 协议规范 | 项目应用指南 |
| **OW-EN2自身功能** | 未详述 | ✅ 完整列出诊断寄存器 |
| **系统拓扑** | 简单说明 | ✅ 明确三层架构关系 |
| **网络配置** | 仅帧结构 | ✅ IP/端口/DIP开关详细说明 |
| **业务流程** | 无 | ✅ 提供完整测量流程方案 |
| **UI设计** | 无 | ✅ 明确界面与数据编号对应 |
| **实施建议** | 无 | ✅ 分阶段实现策略（简单→复杂） |
| **错误处理** | 列出错误码 | ✅ 给出处理建议和恢复方式 |
| **检测模式** | 仅列表 | ✅ 详细说明P-P模式配置 |

**本MD文档的核心价值：**
- 🎯 **业务导向**：专门针对螺丝偏摆度项目
- 📋 **即用性强**：直接提供寄存器→UI的映射
- 🔧 **实施策略**：明确最简单方案（方案A）
- ⚠️ **风险提示**：标注关键配置点和注意事项

---

## 八、关键技术要点总结

### 8.1 **必须实现的核心功能**

#### 连接与诊断
```
1. 连接OW-EN2（IP + 端口64000）
2. 读取数据编号15：确认MT1已连接
3. 读取数据编号12：检查MT1错误状态
4. 读取数据编号16：检查OW-EN2错误汇总
```

#### P-P模式配置（一次性设置）
```
写入数据编号140 = 4（峰值至峰值模式）
写入数据编号142 = X（响应时间，根据螺丝转速）
```

#### 测量循环
```
循环：
  1. 读取数据编号7（峰值）
  2. 读取数据编号9（谷值）
  3. 计算：Runout = Peak - Valley
  4. 判定：OK/NG（与规格允差比较）
  5. 读取数据编号11（MT1判定结果，可选验证）
  6. 保存到数据库
```

#### 错误处理
```
if 读取超时:
    记录通信错误日志
    尝试重连
    
if 数据编号12 != 0:
    解析错误bit
    显示具体错误类型
    提供"清除错误"按钮（写数据编号32=1）
```

### 8.2 **可选的高级功能（后期扩展）**

```
1. 远程阈值配置（数据编号48-87）
2. 运算功能（多传感器，数据编号119）
3. 外部触发测量（数据编号143-149）
4. 零点漂移补偿（数据编号28-29）
5. 模拟量输出读取（数据编号13）
```

### 8.3 **需要实测确认的关键点**

| 项目 | 文档说明 | 需要确认 |
|------|----------|----------|
| 数据格式 | ±199.9999，2个寄存器 | 是否为IEEE 754浮点数？大小端？ |
| 峰谷清除 | 未明确说明 | 如何清除P-P保持值？ |
| P-P触发 | 检测模式+定时参数 | 具体的触发时序？ |
| 最小读取间隔 | 未说明 | 连续读取的最小间隔？ |
| 端口实际值 | 文档说64000 | 现场设备是否已配置？ |

### 8.4 **Communication层接口设计建议**

基于文档分析，建议的接口方法：

```csharp
// 系统级
Task<bool> ConnectAsync(string ip, int port)
Task<int> GetConnectedDeviceCountAsync()  // 数据编号15
Task<ushort> GetModuleErrorStatusAsync()  // 数据编号16

// MT1测量值读取
Task<double> ReadPVAsync(byte deviceAddr)          // 数据编号1
Task<double> ReadPeakValueAsync(byte deviceAddr)   // 数据编号7
Task<double> ReadValleyValueAsync(byte deviceAddr) // 数据编号9
Task<(double peak, double valley)> ReadPeakValleyAsync(byte deviceAddr)

// MT1状态读取
Task<ControlOutputState> ReadOutputStateAsync(byte deviceAddr)  // 数据编号11
Task<ushort> ReadErrorStatusAsync(byte deviceAddr)              // 数据编号12

// MT1控制
Task TriggerZeroDriftAsync(byte deviceAddr)   // 数据编号28
Task ResetZeroDriftAsync(byte deviceAddr)     // 数据编号29
Task ClearErrorAsync(byte deviceAddr)         // 数据编号32

// MT1配置
Task SetDetectionModeAsync(byte deviceAddr, DetectionMode mode)  // 数据编号140
Task SetResponseTimeAsync(byte deviceAddr, ResponseTime time)    // 数据编号142
```

---

## 九、风险点与注意事项汇总

### ⚠️ 高风险项

1. **端口非标准**
   - Modbus标准端口502，OW-EN2使用64000
   - 必须在配置界面提供端口可调选项

2. **IP地址无默认值**
   - 出厂无固定IP，依赖DHCP
   - 需要现场配置工具或手动设定

3. **寄存器地址编码复杂**
   - 高字节=设备地址，低字节=数据编号
   - 错误编码会读取到错误设备的数据

4. **数据格式未完全明确**
   - ±199.9999的具体编码方式需实测
   - 可能需要大小端转换

5. **峰谷清除机制不明**
   - 文档未说明如何清除P-P保持值
   - 可能需要通过复位或特定命令

### ⚠️ 中风险项

1. **响应时间选择**
   - 过快会增加噪声
   - 过慢会漏掉瞬时峰值
   - 需要根据螺丝转速实测调优

2. **测量窗口定义**
   - 定时类别/自定时参数配置复杂
   - 建议初期使用上位机固定时间窗口

3. **功能码0x10限制**
   - 文档强调不推荐批量写入
   - 优先使用0x06单次写入

### ✅ 低风险项

1. **协议模式选择**
   - 通过物理DIP开关，一次设定即可

2. **Unit ID**
   - 默认为1，通常无需修改

3. **错误处理**
   - 文档给出了完整的错误码列表
   - 错误清除机制明确（写数据编号32）

---

## 十、实施路线图建议

基于文档分析，建议的开发顺序：

### 阶段1：基础连接（1-2天）
```
✅ 实现ModbusTCP基础通信
✅ 读取数据编号15（验证连接）
✅ 读取数据编号1（P.V值）
✅ UI显示实时测量值
```

### 阶段2：P-P测量（2-3天）
```
✅ 写入数据编号140=4（P-P模式）
✅ 读取数据编号7/9（峰谷值）
✅ 计算偏摆度
✅ UI显示峰谷值和偏摆度
```

### 阶段3：判定与存储（2-3天）
```
✅ 读取数据编号11（判定结果）
✅ 实现OK/NG逻辑
✅ 数据库保存测量记录
✅ 批头规格管理
```

### 阶段4：错误处理（1-2天）
```
✅ 读取数据编号12（错误状态）
✅ 位标志解码
✅ UI错误显示
✅ 清除错误功能（数据编号32）
```

### 阶段5：高级功能（按需）
```
⭕ 零点漂移（数据编号28-29）
⭕ 远程阈值配置（数据编号48-87）
⭕ 响应时间调整（数据编号142）
⭕ 外部触发（数据编号143-149）
```

---

**结论：**

这份MD文档是**项目实施的最佳参考**，它不仅提供了完整的协议规范，更重要的是给出了：
1. ✅ 明确的业务流程（方案A）
2. ✅ 清晰的UI设计指导
3. ✅ 分阶段的实施建议
4. ✅ 风险点的明确标注

建议将此文档作为Communication层和Services层设计的直接依据，优先实现"方案A：P-P检测+上位机计算"，这是最清晰、最易调试的方案。

```plaintext
完整寄存器地址 = [高字节: MT1设备地址] [低字节: 数据编号]

示例1：读取第1台MT1的P.V值（数据编号=1）
  寄存器地址 = 0x0101
  高字节 0x01 → 第1台MT1
  低字节 0x01 → 数据编号1（P.V值）

示例2：读取第1台MT1的峰值（数据编号=7）
  寄存器地址 = 0x0107
```

```plaintext
功能码 0x03，寄存器地址 0x00FF
↓
返回当前 OW-EN2 的 Unit ID
```

```plaintext

**这个机制解决了什么问题？**
- 允许一个OW-EN2模块管理**多台MT1控制器**
- 通过一个Modbus连接访问不同设备的不同数据
- 与传统Modbus"一个从站地址对应一个设备"的模式不同

### 2.3 **通讯模块ID查询与修改**

文档提供了一个重要功能：**动态发现模块ID**

```

```plaintext

这对于现场调试非常有用，避免"不知道设备ID连不上"的问题。

---

## 三、OW-EN2自身数据编号（第4节）

这是TXT文件中**没有详细展开**的内容，非常重要：

### 3.1 **系统诊断寄存器**

| 数据编号 | 功能 | 类型 | 业务用途 |
|---------|------|------|----------|
| **15** | 已连接控制器数量 | R | **启动自检：验证MT1是否连接** ⭐ |
| **16** | 各控制器错误状态汇总 | R | **位图：bit0=设备1出错** |
| **17** | 当前值0属性状态 | R | 超量程/无效状态检测 |
| **23** | 通讯端口号 | R/W | **动态修改TCP端口** |
| **24-28** | 输出1-5汇总 | R | HIGH/GO/LOW/HH/LL输出状态 |
| **29** | 输出状态汇总 | R | 各控制器是否有输出 |
| **30-32** | 无效/欠范围/超范围 | R | 每位对应一个控制器ID |

**推荐的启动序列：**
1. 连接OW-EN2
2. 读取数据编号15 → 确认MT1数量（应为1）
3. 读取数据编号16 → 检查是否有错误
4. 继续正常业务流程

**诊断页面设计建议：**
```

```plaintext

---

## 四、MT1数据编号完整映射（第5节，核心）

### 4.1 **测量值寄存器（与偏摆度直接相关）**

| 数据编号 | 地址 | 字节数 | 名称 | 测量场景 |
|---------|------|--------|------|----------|
| **1** | 0x0001 | 2寄存器 | **P.V（判断值）** | **实时位移显示** ⭐ |
| **3** | 0x0003 | 2寄存器 | R.V（原始值） | 未滤波瞬时值 |
| **5** | 0x0005 | 2寄存器 | 运算值 | 多传感器计算结果 |
| **7** | 0x0007 | 2寄存器 | **峰值保持** | **P-P模式最大值** ⭐⭐⭐ |
| **9** | 0x0009 | 2寄存器 | **谷值保持** | **P-P模式最小值** ⭐⭐⭐ |

**偏摆度测量公式（明确）：**
```

```plaintext

**数据格式说明（重要补充）：**
- 每个测量值占**2个16位寄存器** = 32位
- 范围：±199.9999
- 文档提示需根据"整数+小数位"换算，但未明确是否为IEEE 754浮点数
- **这是需要实测验证的关键点** ⚠️

### 4.2 **判定与错误状态寄存器**

#### 控制输出状态（数据编号11）

```

```plaintext

**业务逻辑映射：**
```csharp
// 伪代码
int outputState = ReadRegister(deviceAddr=1, dataNo=11);
if (outputState == 2) {
    // GO输出 → 显示绿灯，偏摆度合格
} else if (outputState == 5) {
    // 错误输出 → 显示黄灯，设备故障
} else {
    // 其他 → 显示红灯，偏摆度NG
}
```

#### 错误状态寄存器（数据编号12，12位标志）

| Bit | 错误类型 | 说明 | 恢复方式 |
|-----|----------|------|----------|
| 0 | 过流错误 ErC | 传感器电流异常 | 检查接线 |
| 1 | 传感器头错误 ErH | 传感器头故障 | 更换传感器头 |
| 2 | 头系统错误 ErH.sys | 系统级故障 | 重启设备 |
| 3 | EEPROM错误 ErE | 存储器损坏 | 初始复位 |
| 4 | 堵塞检测错误 Er.chk | 光路堵塞 | 清理遮挡物 |
| 7 | 通信错误 Er.con | OW-EN2与MT1通信失败 | 检查连接 |
| 8 | 运算错误 Er.CAL | 多传感器计算错误 | 检查运算配置 |

**错误处理建议：**
```

```plaintext

### 4.3 **控制类寄存器（触发动作）**

| 数据编号 | 功能 | 触发方式 | 用途场景 |
|---------|------|----------|----------|
| **28** | 零点漂移执行 | 写1触发 | 温漂补偿 |
| **29** | 零点漂移复位 | 写1触发 | 取消补偿 |
| **30** | 设备复位 | 写1触发 | 软件重启 |
| **31** | 初始复位 | 写1触发 | **恢复出厂设置** ⚠️ |
| **32** | 错误清除 | 写1触发 | 清除可恢复错误 |

**写入模式说明（重要）：**
- 这些寄存器是**边沿触发型**
- 写入1 → 执行动作
- 读取时返回最后写入的值（不是动作状态）
- **建议写入后延迟100-500ms再读取状态确认**

### 4.4 **阈值配置寄存器（通道0-3）**

文档明确了**4个独立通道**的阈值结构：

```

```plaintext

**业务决策点：**
> 文档建议："最简单的做法是先在MT1上手动设定阈值，上位机主要负责读取结果和记录数据"

这意味着：
- **初期**：不需要实现阈值配置界面
- **后期**：根据需求在"批头规格管理"中支持远程修改阈值

### 4.5 **检测模式配置（核心重点）**

#### 运算功能（数据编号119）

```

```plaintext

**螺丝偏摆项目的应用：**
- 单台传感器测量 → 运算功能设为**0**（不使用）
- 多点测量平面度 → 可能需要设为**12**（平面度）

#### 检测模式（数据编号140）⭐⭐⭐

**这是偏摆度测量的核心配置：**

```

```plaintext

**P-P模式工作原理：**
```

```plaintext

#### 响应时间（数据编号142）

影响测量速度与噪声的关键参数：

```

```plaintext

**螺丝偏摆场景选择：**
- 螺丝旋转快（如<1秒/周） → 选择HSP或高速
- 螺丝旋转慢 → 选择普通或慢速（噪声更低）

#### 定时类别（数据编号143-149）

文档提到的**自定时测量**机制：

```

```plaintext

**两种测量触发方式：**

| 方式 | 配置 | 适用场景 |
|------|------|----------|
| 外部触发 | 定时类别=外部计时 | 螺丝机提供"开始测量"信号 |
| 上位机控制 | 定时类别=标准，上位机定时读取 | 无外部信号，手动/软件触发 |

---

## 五、业务流程映射（第6-7节）

### 5.1 **推荐的偏摆度测量流程（方案A）**

文档在第7.1节给出了明确的推荐方案：

```

```plaintext

**与Project Rules中状态机的对应：**

| Project Rules状态 | MT1操作 | 数据编号 |
|-------------------|---------|----------|
| Idle | 等待触发 | - |
| Preparing | 检查错误状态，可选清除峰谷值 | 12, 32 |
| Measuring | 等待测量窗口 | - |
| Completed | 读取峰谷值，计算偏摆度 | 7, 9 |
| Aborted | 读取错误状态 | 12 |

### 5.2 **UI界面与数据编号对应（第7.2节）**

文档提供了非常明确的界面设计指导：

#### 实时测量界面

```

```plaintext

#### 设备状态栏

```

```plaintext

#### 控制/维护界面

```

```plaintext

---

## 六、功能码使用策略（第6节）

### 6.1 **功能码优先级建议**

文档明确给出了实施策略：

```

```plaintext

**实施建议：**
- Communication层优先实现0x03和0x06
- 0x10功能作为可选扩展
- 批量操作通过多次0x06实现

### 6.2 **批量读取优化**

文档提到可以"从所有传感器同时读取"：

```

```plaintext

**单台MT1的优化策略：**
```

```plaintext

---

## 七、与TXT文档的差异与补充

| 维度 | TXT文档 | MD文档（本文档） |
|------|---------|------------------|
| **定位** | 协议规范 | 项目应用指南 |
| **OW-EN2自身功能** | 未详述 | ✅ 完整列出诊断寄存器 |
| **系统拓扑** | 简单说明 | ✅ 明确三层架构关系 |
| **网络配置** | 仅帧结构 | ✅ IP/端口/DIP开关详细说明 |
| **业务流程** | 无 | ✅ 提供完整测量流程方案 |
| **UI设计** | 无 | ✅ 明确界面与数据编号对应 |
| **实施建议** | 无 | ✅ 分阶段实现策略（简单→复杂） |
| **错误处理** | 列出错误码 | ✅ 给出处理建议和恢复方式 |
| **检测模式** | 仅列表 | ✅ 详细说明P-P模式配置 |

**本MD文档的核心价值：**
- 🎯 **业务导向**：专门针对螺丝偏摆度项目
- 📋 **即用性强**：直接提供寄存器→UI的映射
- 🔧 **实施策略**：明确最简单方案（方案A）
- ⚠️ **风险提示**：标注关键配置点和注意事项

---

## 八、关键技术要点总结

### 8.1 **必须实现的核心功能**

#### 连接与诊断
```

```plaintext

#### P-P模式配置（一次性设置）
```

```plaintext

#### 测量循环
```

```plaintext

#### 错误处理
```

```plaintext

### 8.2 **可选的高级功能（后期扩展）**

```

```plaintext

### 8.3 **需要实测确认的关键点**

| 项目 | 文档说明 | 需要确认 |
|------|----------|----------|
| 数据格式 | ±199.9999，2个寄存器 | 是否为IEEE 754浮点数？大小端？ |
| 峰谷清除 | 未明确说明 | 如何清除P-P保持值？ |
| P-P触发 | 检测模式+定时参数 | 具体的触发时序？ |
| 最小读取间隔 | 未说明 | 连续读取的最小间隔？ |
| 端口实际值 | 文档说64000 | 现场设备是否已配置？ |

### 8.4 **Communication层接口设计建议**

基于文档分析，建议的接口方法：

```csharp
// 系统级
Task<bool> ConnectAsync(string ip, int port)
Task<int> GetConnectedDeviceCountAsync()  // 数据编号15
Task<ushort> GetModuleErrorStatusAsync()  // 数据编号16

// MT1测量值读取
Task<double> ReadPVAsync(byte deviceAddr)          // 数据编号1
Task<double> ReadPeakValueAsync(byte deviceAddr)   // 数据编号7
Task<double> ReadValleyValueAsync(byte deviceAddr) // 数据编号9
Task<(double peak, double valley)> ReadPeakValleyAsync(byte deviceAddr)

// MT1状态读取
Task<ControlOutputState> ReadOutputStateAsync(byte deviceAddr)  // 数据编号11
Task<ushort> ReadErrorStatusAsync(byte deviceAddr)              // 数据编号12

// MT1控制
Task TriggerZeroDriftAsync(byte deviceAddr)   // 数据编号28
Task ResetZeroDriftAsync(byte deviceAddr)     // 数据编号29
Task ClearErrorAsync(byte deviceAddr)         // 数据编号32

// MT1配置
Task SetDetectionModeAsync(byte deviceAddr, DetectionMode mode)  // 数据编号140
Task SetResponseTimeAsync(byte deviceAddr, ResponseTime time)    // 数据编号142
```

---

## 九、风险点与注意事项汇总

### ⚠️ 高风险项

1. **端口非标准**
   - Modbus标准端口502，OW-EN2使用64000
   - 必须在配置界面提供端口可调选项

2. **IP地址无默认值**
   - 出厂无固定IP，依赖DHCP
   - 需要现场配置工具或手动设定

3. **寄存器地址编码复杂**
   - 高字节=设备地址，低字节=数据编号
   - 错误编码会读取到错误设备的数据

4. **数据格式未完全明确**
   - ±199.9999的具体编码方式需实测
   - 可能需要大小端转换

5. **峰谷清除机制不明**
   - 文档未说明如何清除P-P保持值
   - 可能需要通过复位或特定命令

### ⚠️ 中风险项

1. **响应时间选择**
   - 过快会增加噪声
   - 过慢会漏掉瞬时峰值
   - 需要根据螺丝转速实测调优

2. **测量窗口定义**
   - 定时类别/自定时参数配置复杂
   - 建议初期使用上位机固定时间窗口

3. **功能码0x10限制**
   - 文档强调不推荐批量写入
   - 优先使用0x06单次写入

### ✅ 低风险项

1. **协议模式选择**
   - 通过物理DIP开关，一次设定即可

2. **Unit ID**
   - 默认为1，通常无需修改

3. **错误处理**
   - 文档给出了完整的错误码列表
   - 错误清除机制明确（写数据编号32）

---

## 十、实施路线图建议

基于文档分析，建议的开发顺序：

### 阶段1：基础连接（1-2天）
```

```plaintext

### 阶段2：P-P测量（2-3天）
```

```plaintext

### 阶段2：P-P测量（2-3天）
```

```plaintext

### 阶段3：判定与存储（2-3天）
```

```plaintext

### 阶段3：判定与存储（2-3天）
```

```plaintext

### 阶段4：错误处理（1-2天）
```

```plaintext

### 阶段4：错误处理（1-2天）
```

```plaintext

### 阶段5：高级功能（按需）
```

```plaintext

### 阶段5：高级功能（按需）
```

```plaintext

---

**结论：**

这份MD文档是**项目实施的最佳参考**，它不仅提供了完整的协议规范，更重要的是给出了：
1. ✅ 明确的业务流程（方案A）
2. ✅ 清晰的UI设计指导
3. ✅ 分阶段的实施建议
4. ✅ 风险点的明确标注

建议将此文档作为Communication层和Services层设计的直接依据，优先实现"方案A：P-P检测+上位机计算"，这是最清晰、最易调试的方案。
```

```plaintext

---

**结论：**

这份MD文档是**项目实施的最佳参考**，它不仅提供了完整的协议规范，更重要的是给出了：
1. ✅ 明确的业务流程（方案A）
2. ✅ 清晰的UI设计指导
3. ✅ 分阶段的实施建议
4. ✅ 风险点的明确标注

建议将此文档作为Communication层和Services层设计的直接依据，优先实现"方案A：P-P检测+上位机计算"，这是最清晰、最易调试的方案。
```

---

**User**

先帮我总结出详细的项目实施方案，不输出代码

---

**Cursor**

[模式: 计划], [AI模型: 未知]

# 螺丝偏摆度检测系统 - 详细实施方案

---

## 一、项目概述

### 1.1 项目目标

开发一套基于工业以太网通信的螺丝偏摆度自动检测系统，实现：
- 通过OW-EN2网关与MT1激光位移传感器通信
- 实时测量螺丝偏摆度（峰值-谷值）
- 自动判定OK/NG并记录数据
- 支持多规格螺丝批头管理
- 提供历史数据查询与导出
- 可扩展的报警输出（红绿灯/蜂鸣器）

### 1.2 项目范围

**包含功能：**
- ✅ ModbusTCP通信（与OW-EN2/MT1）
- ✅ 实时测量与偏摆度计算
- ✅ OK/NG自动判定
- ✅ 批头规格管理（增删改查）
- ✅ 测量记录存储（SQLite）
- ✅ 历史数据查询与导出
- ✅ 设备状态监控与错误诊断
- ✅ 系统配置管理
- ✅ 日志记录

**不包含功能（后期扩展）：**
- ❌ MES系统集成
- ❌ 多工位联网
- ❌ 远程监控
- ❌ 统计过程控制（SPC）
- ❌ 条码扫描集成

### 1.3 技术约束

- 开发平台：Win7 x64 / Win10 x64
- 开发框架：.NET Framework 4.8
- UI技术：Windows Forms
- 数据库：SQLite 3.x
- 通信协议：Modbus TCP
- 编程语言：C# 7.3

---

## 二、系统架构设计

### 2.1 整体架构（UI驱动 + 工业类库）

```
┌─────────────────────────────────────────────────────────┐
│  ScrewRunout.App.WinForms（UI应用层）                   │
│  - 主界面（实时测量）                                    │
│  - 历史查询界面                                          │
│  - 批头规格管理界面                                      │
│  - 系统设置界面                                          │
│  - 设备诊断界面                                          │
└────────────────┬────────────────────────────────────────┘
                 │ 调用
┌────────────────▼────────────────────────────────────────┐
│  ScrewRunout.Services（业务服务层）                     │
│  - RunoutMeasurementService（测量流程管理）             │
│  - BitSpecService（批头规格服务）                       │
│  - SystemConfigService（系统配置服务）                  │
│  - DeviceDiagnosticsService（设备诊断服务）             │
└─────┬─────────────────┬─────────────────┬──────────────┘
      │                 │                 │
      │                 │                 │
┌─────▼─────┐  ┌────────▼────────┐  ┌─────▼──────────────┐
│ScrewRunout│  │ScrewRunout      │  │ScrewRunout         │
│.Communi-  │  │.DataAccess      │  │.Base               │
│cation     │  │                 │  │                    │
│           │  │SQLite持久化     │  │日志/工具/配置      │
│ModbusTCP  │  │Repository实现   │  │                    │
│与MT1通信  │  │                 │  │                    │
└───────────┘  └─────────────────┘  └────────────────────┘
      │
      │ 依赖接口
      ▼
┌─────────────────────────────────────────────────────────┐
│  ScrewRunout.Core（核心层：实体与接口）                 │
│  - 实体：ScrewBitSpec, RunoutMeasurement, DeviceConfig  │
│  - 接口：ISensorClient, IRepository, ILogger            │
└─────────────────────────────────────────────────────────┘
```

### 2.2 项目结构与依赖关系

#### 项目列表

| 项目名称 | 类型 | 职责 |
|---------|------|------|
| **ScrewRunout.Core** | Class Library | 实体类、接口定义、枚举 |
| **ScrewRunout.Communication** | Class Library | ModbusTCP驱动、OW-EN2/MT1通信封装 |
| **ScrewRunout.Services** | Class Library | 业务逻辑、测量流程、状态机 |
| **ScrewRunout.DataAccess** | Class Library | SQLite持久化、Repository实现 |
| **ScrewRunout.Base** | Class Library | 日志、配置、工具类 |
| **ScrewRunout.App.WinForms** | WinForms Application | UI界面、用户交互 |

#### 依赖方向（严格单向）

```
App.WinForms → Services → Core
                       → Communication → Core, Base
                       → DataAccess → Core, Base
                       → Base

禁止：
- ❌ Services → App.WinForms
- ❌ Core → 任何其他项目
- ❌ Base → 除.NET Framework外的任何项目
```

---

## 三、各层详细设计

### 3.1 Core层（ScrewRunout.Core）

#### 实体类设计

**ScrewBitSpec（批头规格）**
```
属性：
- Id: int（主键）
- Name: string（规格名称，如"Bit-4mm"）
- RunoutMin: double（偏摆度下限，单位mm）
- RunoutMax: double（偏摆度上限，单位mm）
- Description: string（备注说明）
- IsActive: bool（是否启用）
- CreatedTime: DateTime
- UpdatedTime: DateTime
```

**RunoutMeasurement（测量记录）**
```
属性：
- Id: long（主键）
- MeasureTime: DateTime（测量时间）
- BitSpecId: int（关联的批头规格ID）
- BitSpecName: string（规格名称快照）
- PeakValue: double（峰值，mm）
- ValleyValue: double（谷值，mm）
- RunoutValue: double（偏摆度=峰-谷）
- RunoutMin: double（允差下限快照）
- RunoutMax: double（允差上限快照）
- Result: MeasurementResult（OK/NG枚举）
- Mt1OutputState: int（MT1输出状态）
- ErrorStatus: ushort（错误状态）
- OperatorName: string（操作员，可选）
- WorkstationId: string（工位号，可选）
- Remark: string（备注）
```

**DeviceConfig（设备配置）**
```
属性：
- OW_EN2_IP: string（OW-EN2 IP地址）
- OW_EN2_Port: int（端口，默认64000）
- OW_EN2_UnitId: byte（模块ID，默认1）
- MT1_DeviceAddress: byte（MT1设备地址，默认1）
- SamplingInterval: int（采样间隔，ms）
- MeasurementWindow: int（测量窗口时长，ms）
- ConnectionTimeout: int（连接超时，ms）
- ReadTimeout: int（读取超时，ms）
- RetryCount: int（重试次数）
- RetryDelay: int（重试延迟，ms）
```

**SensorStatus（传感器状态）**
```
属性：
- IsConnected: bool
- ConnectedDeviceCount: int
- Mt1ErrorStatus: ushort（错误位标志）
- ModuleErrorStatus: ushort
- CurrentPV: double
- CurrentOutputState: ControlOutputState
- LastUpdateTime: DateTime
```

#### 枚举定义

```
MeasurementResult: OK, NG, Error
ControlOutputState: AllOff, HighOn, GoOn, LowOn, ErrorOn, HhOn, LlOn
DetectionMode: Standard, NgHold, Peak, Valley, PeakToPeak
ResponseTime: Hsp, High5ms, High10ms, Normal20ms, Normal50ms, Slow100ms, Slow200ms
MeasurementState: Idle, Preparing, Measuring, Completed, Aborted
```

#### 接口定义

**ISensorClient（传感器通信接口）**
```
方法：
- Task<bool> ConnectAsync(string ip, int port, CancellationToken ct)
- Task DisconnectAsync()
- Task<int> GetConnectedDeviceCountAsync()
- Task<double> ReadPVAsync(byte deviceAddr)
- Task<double> ReadPeakValueAsync(byte deviceAddr)
- Task<double> ReadValleyValueAsync(byte deviceAddr)
- Task<(double peak, double valley)> ReadPeakValleyAsync(byte deviceAddr)
- Task<ControlOutputState> ReadOutputStateAsync(byte deviceAddr)
- Task<ushort> ReadErrorStatusAsync(byte deviceAddr)
- Task<ushort> ReadModuleErrorStatusAsync()
- Task SetDetectionModeAsync(byte deviceAddr, DetectionMode mode)
- Task ClearErrorAsync(byte deviceAddr)
- Task TriggerResetAsync(byte deviceAddr)
```

**IMeasurementRepository（测量记录仓储）**
```
方法：
- Task<long> AddAsync(RunoutMeasurement measurement)
- Task<List<RunoutMeasurement>> QueryAsync(DateTime? startTime, DateTime? endTime, 
    int? bitSpecId, MeasurementResult? result, int pageIndex, int pageSize)
- Task<int> GetCountAsync(DateTime? startTime, DateTime? endTime, 
    int? bitSpecId, MeasurementResult? result)
- Task<RunoutMeasurement> GetByIdAsync(long id)
- Task<List<RunoutMeasurement>> GetLatestAsync(int count)
```

**IBitSpecRepository（批头规格仓储）**
```
方法：
- Task<int> AddAsync(ScrewBitSpec spec)
- Task UpdateAsync(ScrewBitSpec spec)
- Task DeleteAsync(int id)
- Task<ScrewBitSpec> GetByIdAsync(int id)
- Task<List<ScrewBitSpec>> GetAllAsync()
- Task<List<ScrewBitSpec>> GetActiveAsync()
- Task<bool> IsNameExistsAsync(string name, int? excludeId)
```

**IConfigRepository（配置仓储）**
```
方法：
- Task<DeviceConfig> GetDeviceConfigAsync()
- Task SaveDeviceConfigAsync(DeviceConfig config)
- Task<string> GetValueAsync(string key)
- Task SetValueAsync(string key, string value)
```

**ILogger（日志接口）**
```
方法：
- void Debug(string message)
- void Info(string message)
- void Warning(string message)
- void Error(string message, Exception ex = null)
```

---

### 3.2 Communication层（ScrewRunout.Communication）

#### 核心类设计

**ModbusTcpClient（Modbus TCP底层通信）**
```
职责：
- TCP连接管理（连接、断开、重连）
- MBAP头构建（事务ID管理）
- Modbus PDU封装与解析
- 功能码实现（0x03/0x06/0x10）
- 异常响应处理
- 超时与重试机制
- 线程安全保证

关键属性：
- TcpClient: Socket连接
- TransactionId: ushort（线程安全自增）
- ConnectionState: bool
- Timeout: int
- Lock: SemaphoreSlim（并发控制）

关键方法：
- Task<ushort[]> ReadHoldingRegistersAsync(byte unitId, ushort startAddr, ushort count)
- Task WriteSingleRegisterAsync(byte unitId, ushort addr, ushort value)
- Task WriteMultipleRegistersAsync(byte unitId, ushort startAddr, ushort[] values)
```

**OW_EN2_MT1_Client : ISensorClient（高级通信封装）**
```
职责：
- 封装OW-EN2/MT1的数据编号映射
- 寄存器地址计算（高字节=设备地址，低字节=数据编号）
- 数据类型转换（32位数值↔双浮点）
- 大小端处理
- 错误状态解码
- 对上层提供语义化接口

依赖：
- ModbusTcpClient（底层通信）
- DeviceConfig（配置）
- ILogger（日志）

数据编号常量定义：
- DN_PV = 1（判断值）
- DN_RV = 3（原始值）
- DN_COMPUTED = 5（运算值）
- DN_PEAK = 7（峰值）
- DN_VALLEY = 9（谷值）
- DN_OUTPUT_STATE = 11（输出状态）
- DN_ERROR_STATUS = 12（错误状态）
- DN_ZERO_DRIFT_EXEC = 28
- DN_CLEAR_ERROR = 32
- DN_DETECTION_MODE = 140
- DN_RESPONSE_TIME = 142
- MODULE_DN_DEVICE_COUNT = 15
- MODULE_DN_ERROR_STATUS = 16

实现示例逻辑：
- ReadPeakValleyAsync():
  1. 计算寄存器地址 = (deviceAddr << 8) | DN_PEAK
  2. 调用ReadHoldingRegistersAsync(unitId, addr, 4) // 峰值2+谷值2
  3. 解析前2个寄存器为峰值，后2个为谷值
  4. 转换为double（处理大小端）
  5. 返回(peak, valley)
```

**DataConverter（数据转换工具类）**
```
职责：
- 2个ushort ↔ double（32位数值转换）
- 大小端转换
- 位标志解析（错误状态）

方法：
- double RegistersToDouble(ushort reg1, ushort reg2)
- (ushort, ushort) DoubleToRegisters(double value)
- List<ErrorFlag> ParseErrorStatus(ushort errorBits)
- ushort SwapBytes(ushort value)
```

#### 关键实现要点

**寄存器地址计算**
```
完整地址 = (设备地址 << 8) | 数据编号

示例：
- 第1台MT1的峰值（数据编号7）
  地址 = (0x01 << 8) | 0x07 = 0x0107
  
- 第2台MT1的P.V值（数据编号1）
  地址 = (0x02 << 8) | 0x01 = 0x0201
```

**MBAP头构建**
```
[Transaction ID: 2B] [Protocol ID: 0x0000] [Length: 2B] [Unit ID: 1B]
                                                            ↓
                                                   OW-EN2模块ID（默认1）
```

**数据转换（需实测确认）**
```
方案1（假设为32位整数+小数位）：
- 读取2个寄存器 = [高16位][低16位]
- value = (reg1 << 16) | reg2
- double = value / 10000.0 // 假设4位小数

方案2（假设为IEEE 754浮点）：
- 读取2个寄存器
- 组合为4字节
- 转换为float/double
```

**连接管理与重连策略**
```
连接流程：
1. 创建TcpClient，连接IP:Port
2. 设置KeepAlive
3. 读取数据编号15验证连接
4. 设置IsConnected = true

重连策略：
- 检测到连接断开 → 触发重连
- 重连间隔：1s, 2s, 5s, 10s, 30s（递增）
- 最大重连次数：可配置（如无限次）
- 重连成功后触发事件通知UI
```

---

### 3.3 Services层（ScrewRunout.Services）

#### RunoutMeasurementService（测量流程服务）

**状态机设计**
```
状态：Idle → Preparing → Measuring → Completed
                              ↓
                          Aborted（错误/取消）

状态转换触发：
- StartMeasurementAsync() → Idle → Preparing
- 准备完成 → Preparing → Measuring
- 测量完成 → Measuring → Completed
- 发生错误/用户取消 → 任意状态 → Aborted
- CompleteCurrentMeasurement() → Completed → Idle
```

**属性**
```
- CurrentState: MeasurementState
- CurrentBitSpec: ScrewBitSpec（当前选择的规格）
- LatestMeasurement: RunoutMeasurement（最新测量结果）
- IsRunning: bool
- ErrorMessage: string

事件：
- StateChanged: EventHandler<MeasurementState>
- MeasurementCompleted: EventHandler<RunoutMeasurement>
- ErrorOccurred: EventHandler<string>
```

**核心方法**
```
Task StartMeasurementAsync(ScrewBitSpec spec, CancellationToken ct):
  1. 检查状态（必须为Idle）
  2. 检查设备连接
  3. 状态 → Preparing
  4. 检查MT1错误状态（数据编号12）
  5. （可选）清除错误
  6. 状态 → Measuring
  7. 等待测量窗口（MeasurementWindow ms）
  8. 读取峰谷值（数据编号7/9）
  9. 计算偏摆度 = peak - valley
  10. 判定OK/NG（与spec的RunoutMin/Max比较）
  11. 读取MT1输出状态（数据编号11）验证
  12. 创建RunoutMeasurement对象
  13. 保存到数据库
  14. 状态 → Completed
  15. 触发MeasurementCompleted事件
  16. 延迟后返回Idle状态

Task AbortMeasurementAsync():
  - 设置取消令牌
  - 状态 → Aborted → Idle

Task<SensorStatus> GetDeviceStatusAsync():
  - 读取连接状态
  - 读取设备数量（数据编号15）
  - 读取MT1错误（数据编号12）
  - 读取模块错误（数据编号16）
  - 读取当前P.V（数据编号1）
  - 返回SensorStatus对象
```

**偏摆度计算逻辑**
```
double CalculateRunout(double peak, double valley):
  runout = Math.Abs(peak - valley)
  return runout

MeasurementResult JudgeResult(double runout, ScrewBitSpec spec):
  if runout < spec.RunoutMin:
    return NG
  if runout > spec.RunoutMax:
    return NG
  return OK
```

#### BitSpecService（批头规格服务）

**方法**
```
Task<List<ScrewBitSpec>> GetAllSpecsAsync():
  - 从Repository加载所有规格

Task<ScrewBitSpec> GetActiveSpecAsync():
  - 获取当前激活的规格（用于测量）

Task<int> CreateSpecAsync(ScrewBitSpec spec):
  - 验证：名称不能重复
  - 验证：RunoutMax > RunoutMin > 0
  - 保存到数据库

Task UpdateSpecAsync(ScrewBitSpec spec):
  - 验证：名称不能与其他重复
  - 验证：允差范围合法
  - 检查：是否正在使用中（如果是，给出提示）
  - 更新数据库

Task DeleteSpecAsync(int id):
  - 检查：是否有测量记录关联（如有，禁止删除或软删除）
  - 检查：是否正在使用中
  - 删除

Task<bool> ValidateSpecAsync(ScrewBitSpec spec):
  - 名称非空
  - RunoutMax > RunoutMin
  - RunoutMin >= 0
```

#### SystemConfigService（系统配置服务）

**方法**
```
Task<DeviceConfig> GetDeviceConfigAsync()
Task SaveDeviceConfigAsync(DeviceConfig config)

Task<T> GetConfigValueAsync<T>(string key, T defaultValue)
Task SetConfigValueAsync<T>(string key, T value)

预定义配置键：
- "System.DefaultBitSpecId"
- "System.AutoSaveEnabled"
- "UI.RefreshInterval"
- "Measurement.AutoStart"
```

#### DeviceDiagnosticsService（设备诊断服务）

**方法**
```
Task<DiagnosticsReport> RunFullDiagnosticsAsync():
  1. 检查网络连接（Ping OW-EN2 IP）
  2. 检查Modbus连接
  3. 读取设备数量（数据编号15）
  4. 读取MT1错误状态（数据编号12）
  5. 读取模块错误状态（数据编号16）
  6. 读取P.V值测试（数据编号1）
  7. 读取峰谷值测试（数据编号7/9）
  8. 生成诊断报告

Task<List<ErrorInfo>> GetCurrentErrorsAsync():
  - 读取错误状态寄存器
  - 解析位标志
  - 返回错误列表（含中文描述）

Task ClearAllErrorsAsync():
  - 写入数据编号32 = 1
  - 延迟100ms
  - 验证错误是否清除

Task<string> ExportDiagnosticsLogAsync():
  - 生成诊断日志文件
  - 包含设备信息、错误历史、通信日志
```

---

### 3.4 DataAccess层（ScrewRunout.DataAccess）

#### 数据库设计

**表结构**

**ScrewBitSpecs（批头规格表）**
```sql
CREATE TABLE ScrewBitSpecs (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Name TEXT NOT NULL UNIQUE,
    RunoutMin REAL NOT NULL,
    RunoutMax REAL NOT NULL,
    Description TEXT,
    IsActive INTEGER NOT NULL DEFAULT 1,
    CreatedTime TEXT NOT NULL,
    UpdatedTime TEXT NOT NULL
);

索引：
CREATE INDEX idx_bitspecs_name ON ScrewBitSpecs(Name);
CREATE INDEX idx_bitspecs_active ON ScrewBitSpecs(IsActive);
```

**RunoutMeasurements（测量记录表）**
```sql
CREATE TABLE RunoutMeasurements (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    MeasureTime TEXT NOT NULL,
    BitSpecId INTEGER NOT NULL,
    BitSpecName TEXT NOT NULL,
    PeakValue REAL NOT NULL,
    ValleyValue REAL NOT NULL,
    RunoutValue REAL NOT NULL,
    RunoutMin REAL NOT NULL,
    RunoutMax REAL NOT NULL,
    Result INTEGER NOT NULL,  -- 0=OK, 1=NG, 2=Error
    Mt1OutputState INTEGER,
    ErrorStatus INTEGER,
    OperatorName TEXT,
    WorkstationId TEXT,
    Remark TEXT,
    FOREIGN KEY(BitSpecId) REFERENCES ScrewBitSpecs(Id)
);

索引：
CREATE INDEX idx_measurements_time ON RunoutMeasurements(MeasureTime);
CREATE INDEX idx_measurements_spec ON RunoutMeasurements(BitSpecId);
CREATE INDEX idx_measurements_result ON RunoutMeasurements(Result);
CREATE INDEX idx_measurements_time_spec ON RunoutMeasurements(MeasureTime, BitSpecId);
```

**SystemConfig（系统配置表）**
```sql
CREATE TABLE SystemConfig (
    Key TEXT PRIMARY KEY,
    Value TEXT NOT NULL,
    UpdatedTime TEXT NOT NULL
);
```

**初始数据**
```
默认批头规格：
- Name: "默认规格"
- RunoutMin: 0.0
- RunoutMax: 0.5
- Description: "系统默认规格"

默认配置：
- Device.IP: "192.168.1.100"
- Device.Port: "64000"
- Device.UnitId: "1"
- Device.MT1Address: "1"
- Measurement.Window: "3000"
- Measurement.SamplingInterval: "100"
```

#### Repository实现

**SqliteMeasurementRepository : IMeasurementRepository**
```
使用：
- System.Data.SQLite或Microsoft.Data.Sqlite
- 参数化查询防止SQL注入
- 事务处理
- 连接池管理

关键实现：
- QueryAsync(): 
  构建动态WHERE子句
  支持多条件组合（时间范围、规格、结果）
  分页查询：LIMIT pageSize OFFSET (pageIndex * pageSize)
  
- AddAsync():
  插入记录
  返回LAST_INSERT_ROWID()
```

**SqliteBitSpecRepository : IBitSpecRepository**
```
关键实现：
- IsNameExistsAsync():
  SELECT COUNT(*) WHERE Name=@name AND Id!=@excludeId
  
- DeleteAsync():
  检查是否有测量记录引用
  如有，抛出异常或标记IsActive=0（软删除）
```

#### 数据库初始化

**DbInitializer类**
```
方法：
- InitializeDatabaseAsync(string dbPath):
  1. 检查数据库文件是否存在
  2. 如不存在，创建数据库
  3. 执行建表SQL
  4. 创建索引
  5. 插入初始数据
  6. 返回成功/失败状态

- MigrateDatabaseAsync(string dbPath, int currentVersion):
  数据库版本升级逻辑（后期扩展）
```

---

### 3.5 Base层（ScrewRunout.Base）

#### 日志实现

**FileLogger : ILogger**
```
功能：
- 按日期分文件（如 Log_20250119.txt）
- 日志级别过滤（Debug/Info/Warning/Error）
- 线程安全写入
- 自动清理旧日志（保留30天）
- 日志格式：[时间] [级别] [消息] [异常堆栈]

配置：
- LogDirectory: D:\ScrewRunoutData\Logs
- LogLevel: Info（生产环境）/ Debug（开发环境）
- MaxLogFileDays: 30
```

#### 配置管理

**ConfigManager**
```
功能：
- 读写JSON配置文件（appsettings.json）
- 强类型配置对象
- 配置热更新监控（可选）

配置文件结构：
{
  "Device": {
    "IP": "192.168.1.100",
    "Port": 64000,
    "UnitId": 1,
    "MT1Address": 1,
    "ConnectionTimeout": 5000,
    "ReadTimeout": 3000,
    "RetryCount": 3,
    "RetryDelay": 500
  },
  "Measurement": {
    "Window": 3000,
    "SamplingInterval": 100
  },
  "Database": {
    "Path": "D:\\ScrewRunoutData\\runout.db"
  },
  "Logging": {
    "Level": "Info",
    "Directory": "D:\\ScrewRunoutData\\Logs"
  }
}
```

#### 工具类

**RetryHelper**
```
方法：
- Task<T> ExecuteWithRetryAsync<T>(
    Func<Task<T>> action, 
    int retryCount, 
    int delayMs,
    Func<Exception, bool> shouldRetry = null)
    
使用场景：
- 网络连接重试
- 数据库操作重试
- Modbus读写重试
```

**EventAggregator（事件总线）**
```
功能：
- 松耦合的跨模块通信
- 发布/订阅模式

事件定义：
- ConnectionStateChangedEvent
- MeasurementCompletedEvent
- ErrorOccurredEvent
- ConfigChangedEvent

使用：
- Services层发布事件
- UI层订阅事件并更新界面
```

---

### 3.6 UI层（ScrewRunout.App.WinForms）

#### 主界面设计（FormMain）

**布局结构**
```
┌─────────────────────────────────────────────────────────────┐
│ [菜单栏] 文件 | 测量 | 数据 | 设置 | 帮助                    │
├─────────────────────────────────────────────────────────────┤
│ [工具栏] [开始测量] [停止] [清除错误] [规格▼] [连接状态●]  │
├─────────────────────────────────────────────────────────────┤
│ ┌─────────────────────┐  ┌─────────────────────────────────┐ │
│ │ 实时测量显示         │  │ 测量参数                        │ │
│ │                     │  │ 当前规格: [Bit-4mm    ▼]       │ │
│ │  当前值(P.V)        │  │ 允差范围: 0.0 ~ 0.5 mm         │ │
│ │  [█████    ] 0.123mm│  │                                 │ │
│ │                     │  │ [更改规格]                     │ │
│ │  峰值: 0.245 mm     │  ├─────────────────────────────────┤ │
│ │  谷值: 0.122 mm     │  │ 测量结果                        │ │
│ │  偏摆度: 0.123 mm   │  │                                 │ │
│ │                     │  │  偏摆度: 0.123 mm               │ │
│ │  判定: ✓ OK         │  │  状态: ● OK                     │ │
│ │                     │  │                                 │ │
│ │ [实时曲线图]         │  │  合格率: 98.5%                 │ │
│ │                     │  │  今日测量: 1234 件              │ │
│ └─────────────────────┘  └─────────────────────────────────┘ │
├─────────────────────────────────────────────────────────────┤
│ [状态栏] 设备状态: 已连接 | MT1: 正常 | 最后测量: 14:23:15  │
└─────────────────────────────────────────────────────────────┘
```

**关键控件**
- 实时数值显示：Label（大字体）
- 曲线图：第三方控件（如ZedGraph）或自绘
- 进度条：ProgressBar（用于测量窗口倒计时）
- 状态指示：Panel（红/绿/黄背景色）
- 定时器：Timer（刷新间隔100-500ms）

**交互逻辑**
```
[开始测量]按钮点击：
  1. 禁用按钮
  2. 调用RunoutMeasurementService.StartMeasurementAsync()
  3. 订阅MeasurementCompleted事件
  4. 在后台Task中执行
  5. 完成后BeginInvoke更新UI
  6. 启用按钮

Timer刷新：
  1. 读取Services.LatestMeasurement
  2. 更新数值Label
  3. 更新曲线图（添加新数据点）
  4. 检查状态变化
```

#### 历史查询界面（FormHistory）

**布局**
```
┌───────────────────────────────────────────────────────────┐
│ 查询条件                                                   │
│ 时间范围: [2025-01-01] 至 [2025-01-19]                   │
│ 批头规格: [全部▼]  结果: [全部▼]                         │
│ [查询] [导出Excel] [清除条件]                             │
├───────────────────────────────────────────────────────────┤
│ [DataGridView - 测量记录列表]                             │
│ ID | 时间 | 规格 | 峰值 | 谷值 | 偏摆度 | 允差 | 结果    │
│ 1  | 14:23| Bit4 | 0.25 | 0.12 | 0.13   | 0-0.5| OK     │
│ 2  | 14:24| Bit4 | 0.28 | 0.11 | 0.17   | 0-0.5| OK     │
│ ...                                                        │
├───────────────────────────────────────────────────────────┤
│ [首页] [上一页] [1][2][3]...[10] [下一页] [末页]        │
│ 共 1234 条记录，当前第 1 页，共 13 页                     │
└───────────────────────────────────────────────────────────┘
```

**功能**
- 多条件组合查询
- 分页显示（每页100条）
- 双击记录查看详情
- 导出为CSV/Excel（使用EPPlus或NPOI）
- 统计汇总（合格率、平均值等）

#### 批头规格管理界面（FormBitSpecManagement）

**布局**
```
┌─────────────────────────────────────────────────────────┐
│ [新建规格] [编辑] [删除] [刷新]                          │
├─────────────────────────────────────────────────────────┤
│ [规格列表 - ListView/DataGridView]                      │
│ 名称     | 允差下限 | 允差上限 | 状态 | 创建时间        │
│ Bit-4mm  | 0.0     | 0.5     | 启用 | 2025-01-15     │
│ Bit-3mm  | 0.0     | 0.3     | 启用 | 2025-01-16     │
├─────────────────────────────────────────────────────────┤
│ [详情/编辑面板]                                          │
│ 规格名称: [__________________]                          │
│ 允差下限: [____] mm                                     │
│ 允差上限: [____] mm                                     │
│ 备注说明: [__________________]                          │
│           [__________________]                          │
│ 是否启用: [✓] 启用                                      │
│                                                          │
│ [保存] [取消]                                            │
└─────────────────────────────────────────────────────────┘
```

**验证规则**
- 名称：非空，唯一，长度≤50
- 允差下限：≥0
- 允差上限：>允差下限
- 删除：检查是否有测量记录关联

#### 系统设置界面（FormSettings）

**标签页结构**
```
[设备连接] [测量参数] [系统配置] [日志设置]

【设备连接】标签页：
  OW-EN2 IP地址: [192.168.1.100]
  TCP端口:       [64000]
  模块ID:        [1]
  MT1设备地址:   [1]
  连接超时:      [5000] ms
  读取超时:      [3000] ms
  重试次数:      [3]
  [测试连接] [保存]

【测量参数】标签页：
  测量窗口时长: [3000] ms
  采样间隔:     [100] ms
  检测模式:     [峰值至峰值(P-P)▼]
  响应时间:     [高速10ms▼]
  [保存]

【系统配置】标签页：
  数据库路径:   [D:\ScrewRunoutData\runout.db] [浏览]
  日志目录:     [D:\ScrewRunoutData\Logs] [浏览]
  默认规格:     [Bit-4mm▼]
  操作员姓名:   [__________]
  工位编号:     [__________]
  [保存]

【日志设置】标签页：
  日志级别:     [Info▼]
  保留天数:     [30] 天
  [清理旧日志] [打开日志目录]
```

#### 设备诊断界面（FormDiagnostics）

**布局**
```
┌───────────────────────────────────────────────────────┐
│ [运行诊断] [清除所有错误] [导出诊断报告]              │
├───────────────────────────────────────────────────────┤
│ 连接状态                                               │
│ ● OW-EN2连接:  ✓ 正常 (192.168.1.100:64000)          │
│ ● MT1设备数:   1 台                                   │
│ ● 通信延迟:    12 ms                                  │
├───────────────────────────────────────────────────────┤
│ MT1错误状态                                            │
│ ✓ 无错误                                              │
│                                                        │
│ （如有错误显示：）                                     │
│ ⚠ 过流错误 (ErC)                                      │
│ ⚠ 传感器头错误 (ErH)                                  │
├───────────────────────────────────────────────────────┤
│ 数据测试                                               │
│ P.V读取:   ✓ 成功 (0.123 mm)                         │
│ 峰值读取:  ✓ 成功 (0.245 mm)                         │
│ 谷值读取:  ✓ 成功 (0.122 mm)                         │
│ 写入测试:  ✓ 成功                                     │
├───────────────────────────────────────────────────────┤
│ [诊断日志 - TextBox多行]                              │
│ [14:23:15] 开始诊断...                                │
│ [14:23:16] 连接OW-EN2成功                             │
│ [14:23:17] 读取设备数量: 1                            │
│ [14:23:18] 读取MT1错误状态: 0x0000                    │
│ [14:23:19] 诊断完成，无异常                           │
└───────────────────────────────────────────────────────┘
```

---

## 四、核心业务流程

### 4.1 系统启动流程

```
1. 程序入口（Program.Main）
   ├─ 初始化日志系统
   ├─ 加载配置文件
   ├─ 初始化数据库（DbInitializer）
   │   ├─ 检查数据库文件
   │   ├─ 执行建表SQL
   │   └─ 插入初始数据
   ├─ 依赖注入容器配置（可选使用Autofac）
   │   ├─ 注册Repositories
   │   ├─ 注册Services
   │   ├─ 注册Communication
   │   └─ 注册Base工具
   ├─ 创建主窗体
   └─ Application.Run(formMain)

2. 主窗体加载（FormMain.OnLoad）
   ├─ 加载系统配置
   ├─ 加载批头规格列表
   ├─ 初始化UI控件
   ├─ 启动后台连接任务
   │   ├─ 连接OW-EN2（异步）
   │   ├─ 验证MT1连接
   │   └─ 更新连接状态指示
   ├─ 订阅Services事件
   │   ├─ StateChanged → 更新状态栏
   │   ├─ MeasurementCompleted → 更新显示
   │   └─ ErrorOccurred → 弹出提示
   └─ 启动定时刷新Timer
```

### 4.2 完整测量流程（详细步骤）

```
用户点击[开始测量]按钮
  ↓
【UI层处理】
  1. 检查：是否已选择批头规格
  2. 禁用[开始测量]按钮
  3. 清空上次测量结果显示
  4. 显示"正在测量..."状态
  5. 调用：await measurementService.StartMeasurementAsync(currentSpec, ct)
  
【Services层 - RunoutMeasurementService.StartMeasurementAsync()】
  6. 状态检查：CurrentState == Idle？
     否 → 抛出异常"当前正在测量中"
     
  7. 状态转换 → Preparing
     触发StateChanged事件 → UI更新状态为"准备中"
     
  8. 设备检查：
     a. 调用：sensorClient.GetConnectedDeviceCountAsync()
        ├─ 如果返回0 → 抛出异常"MT1未连接"
        └─ 继续
     b. 读取MT1错误状态（数据编号12）
        ├─ 如果有错误 → 记录日志，尝试清除
        └─ 继续
     
  9. 状态转换 → Measuring
     触发StateChanged事件 → UI更新状态为"测量中"
     UI显示进度条倒计时
     
  10. 等待测量窗口：
      await Task.Delay(config.MeasurementWindow, ct)
      （默认3000ms，期间MT1内部持续更新峰谷值）
      
  11. 读取峰谷值：
      a. (peak, valley) = await sensorClient.ReadPeakValleyAsync(mt1Addr)
         【Communication层】
           ├─ 计算寄存器地址：0x0107（峰值起始）
           ├─ 调用ModbusTCP功能码0x03，读取4个寄存器
           ├─ 解析：前2个→峰值，后2个→谷值
           ├─ 数据转换：ushort[] → double（处理大小端）
           └─ 返回(peak, valley)
      b. 记录日志："峰值=X, 谷值=Y"
      
  12. 计算偏摆度：
      runout = Math.Abs(peak - valley)
      
  13. 判定OK/NG：
      if (runout < spec.RunoutMin || runout > spec.RunoutMax):
          result = NG
      else:
          result = OK
      记录日志："偏摆度=X, 判定=Y"
      
  14. 读取MT1输出状态（可选验证）：
      outputState = await sensorClient.ReadOutputStateAsync(mt1Addr)
      【Communication层】
        ├─ 读取数据编号11（1个寄存器）
        ├─ 解析：2=GO, 其他=NG/Error
        └─ 返回枚举ControlOutputState
      
  15. 创建测量记录对象：
      measurement = new RunoutMeasurement {
          MeasureTime = DateTime.Now,
          BitSpecId = spec.Id,
          BitSpecName = spec.Name,
          PeakValue = peak,
          ValleyValue = valley,
          RunoutValue = runout,
          RunoutMin = spec.RunoutMin,
          RunoutMax = spec.RunoutMax,
          Result = result,
          Mt1OutputState = (int)outputState,
          ErrorStatus = 0,
          OperatorName = config.OperatorName,
          WorkstationId = config.WorkstationId
      }
      
  16. 保存到数据库：
      id = await measurementRepo.AddAsync(measurement)
      【DataAccess层】
        ├─ 构建INSERT SQL
        ├─ 参数化绑定
        ├─ 执行命令
        └─ 返回LAST_INSERT_ROWID()
      measurement.Id = id
      
  17. 状态转换 → Completed
      CurrentMeasurement = measurement
      触发MeasurementCompleted事件
      
  18. 延迟后返回Idle：
      await Task.Delay(500)
      状态转换 → Idle

【UI层 - 事件处理】
  19. 接收MeasurementCompleted事件：
      a. BeginInvoke到UI线程
      b. 更新测量结果显示：
         ├─ 峰值Label = measurement.PeakValue
         ├─ 谷值Label = measurement.ValleyValue
         ├─ 偏摆度Label = measurement.RunoutValue
         └─ 判定结果Panel背景色（绿色=OK，红色=NG）
      c. 更新曲线图（添加新数据点）
      d. 更新统计信息（合格率、今日测量数）
      e. 触发报警输出：
         ├─ OK → 绿灯亮，蜂鸣器短鸣1次
         └─ NG → 红灯亮，蜂鸣器长鸣3次
      f. 启用[开始测量]按钮
      
  20. 完成，等待下次测量
```

### 4.3 错误处理流程

```
【通信错误】
  场景：网络断开、超时、设备无响应
  
  检测点：
  1. ModbusTcpClient读写操作
     ├─ SocketException → 连接断开
     ├─ TimeoutException → 超时
     └─ ModbusException → 协议错误
  
  处理流程：
  1. 捕获异常
  2. 记录日志（Error级别）
  3. 尝试重连（RetryHelper）
     ├─ 最多3次
     ├─ 间隔500ms
     └─ 如果全部失败 → 进入断开状态
  4. 触发ErrorOccurred事件
  5. UI显示：
     ├─ 连接状态指示灯变红
     ├─ 状态栏显示"连接断开"
     └─ 弹出Toast提示"通信错误，正在重连..."
  6. 后台持续重连（间隔递增）
  7. 重连成功后：
     ├─ 触发ConnectionStateChanged事件
     ├─ UI更新连接状态
     └─ 继续正常测量

【MT1设备错误】
  场景：传感器故障、过流、EEPROM错误等
  
  检测点：
  1. 定期轮询数据编号12（错误状态寄存器）
  2. 测量前检查
  
  处理流程：
  1. 读取错误状态：errorBits = await ReadErrorStatusAsync()
  2. 解析位标志：
     if (errorBits & 0x01): 过流错误
     if (errorBits & 0x02): 传感器头错误
     ...
  3. 构建错误列表：List<ErrorInfo>
  4. 记录日志（Warning/Error级别）
  5. UI显示：
     ├─ 设备诊断界面实时更新
     ├─ 主界面状态栏显示"⚠MT1错误"
     └─ 可选：弹出错误详情对话框
  6. 提供清除错误按钮：
     点击 → 写入数据编号32=1 → 延迟100ms → 验证清除
  7. 如果错误持续 → 阻止测量
  
【测量异常】
  场景：峰谷值异常、数据超范围等
  
  处理流程：
  1. 数据验证：
     ├─ peak/valley在合理范围内？（如-200~+200）
     ├─ peak > valley？
     └─ runout不为NaN/Infinity？
  2. 如果异常：
     ├─ 记录日志（Warning级别）
     ├─ 标记测量结果为Error
     ├─ 保存到数据库（便于追溯）
     └─ UI显示黄色警告状态
  3. 不阻止后续测量
```

### 4.4 数据查询流程

```
用户打开历史查询界面
  ↓
1. FormHistory.OnLoad()
   ├─ 初始化日期选择器（默认今天）
   ├─ 加载批头规格下拉列表
   ├─ 设置分页参数（pageIndex=0, pageSize=100）
   └─ 自动执行一次查询
   
2. 用户点击[查询]按钮
   ↓
3. btnQuery_Click():
   a. 构建查询条件：
      startTime = dateStart.Value
      endTime = dateEnd.Value.AddDays(1).AddSeconds(-1)
      bitSpecId = cmbBitSpec.SelectedValue as int?
      result = cmbResult.SelectedValue as MeasurementResult?
      
   b. 调用Service：
      (records, totalCount) = await QueryMeasurementsAsync(
          startTime, endTime, bitSpecId, result, pageIndex, pageSize)
      
   c. 【Services层】→【DataAccess层】
      构建SQL：
      SELECT * FROM RunoutMeasurements
      WHERE (@startTime IS NULL OR MeasureTime >= @startTime)
        AND (@endTime IS NULL OR MeasureTime <= @endTime)
        AND (@bitSpecId IS NULL OR BitSpecId = @bitSpecId)
        AND (@result IS NULL OR Result = @result)
      ORDER BY MeasureTime DESC
      LIMIT @pageSize OFFSET @offset
      
      分别查询：
      - 记录列表（带LIMIT）
      - 总数量（COUNT(*)）
      
   d. 返回UI层，绑定DataGridView：
      dgvRecords.DataSource = records
      
   e. 更新分页控件：
      totalPages = (totalCount + pageSize - 1) / pageSize
      lblPageInfo.Text = $"共{totalCount}条，第{pageIndex+1}/{totalPages}页"
      
4. 用户点击[导出Excel]
   ↓
5. btnExport_Click():
   a. 弹出SaveFileDialog选择保存路径
   b. 调用导出服务：
      await ExportToExcelAsync(records, filePath)
      【使用EPPlus库】
        ├─ 创建ExcelPackage
        ├─ 添加Worksheet
        ├─ 写入表头（中文列名）
        ├─ 遍历记录写入行
        ├─ 设置列宽、格式
        └─ SaveAs(filePath)
   c. 弹出提示："导出成功，共X条记录"
   d. 可选：打开文件所在目录
```

---

## 五、实施路线图

### 阶段0：项目准备（1天）

**任务清单：**
- [x] 创建解决方案和项目结构（6个项目）
- [x] 配置项目依赖关系
- [x] 安装NuGet包：
  - System.Data.SQLite / Microsoft.Data.Sqlite
  - Newtonsoft.Json（配置管理）
  - EPPlus（Excel导出，可选）
- [x] 创建基础目录结构
- [x] 配置Git版本控制（.gitignore）
- [x] 编写README.md（项目说明）

### 阶段1：Core层基础（1-2天）

**任务清单：**
- [ ] 定义实体类（5个）
  - ScrewBitSpec
  - RunoutMeasurement
  - DeviceConfig
  - SensorStatus
  - DiagnosticsReport
- [ ] 定义枚举（5个）
  - MeasurementResult
  - ControlOutputState
  - DetectionMode
  - MeasurementState
  - ErrorFlag
- [ ] 定义接口（6个）
  - ISensorClient
  - IMeasurementRepository
  - IBitSpecRepository
  - IConfigRepository
  - ILogger
  - IAlarmOutput（可选）
- [ ] 编写XML文档注释
- [ ] 单元测试（实体验证逻辑）

### 阶段2：Base层工具（1-2天）

**任务清单：**
- [ ] 实现FileLogger
  - 日志分文件
  - 线程安全写入
  - 自动清理
- [ ] 实现ConfigManager
  - JSON配置读写
  - 强类型配置类
- [ ] 实现RetryHelper
  - 异步重试逻辑
  - 可配置策略
- [ ] 实现EventAggregator（可选）
- [ ] 单元测试（日志写入、配置读写）

### 阶段3：DataAccess层（2-3天）

**任务清单：**
- [ ] 设计数据库表结构（3个表）
- [ ] 编写建表SQL脚本
- [ ] 实现DbInitializer
  - 数据库创建
  - 初始数据插入
- [ ] 实现SqliteMeasurementRepository
  - AddAsync
  - QueryAsync（多条件+分页）
  - GetCountAsync
  - GetLatestAsync
- [ ] 实现SqliteBitSpecRepository
  - 完整CRUD
  - 名称唯一性验证
- [ ] 实现SqliteConfigRepository
  - Key-Value存储
- [ ] 集成测试（真实数据库操作）

### 阶段4：Communication层（3-4天）⭐核心

**任务清单：**
- [ ] 实现ModbusTcpClient
  - TCP连接管理
  - MBAP头构建（事务ID自增）
  - 功能码0x03（读寄存器）
  - 功能码0x06（写单寄存器）
  - 异常响应解析
  - 超时处理
  - 线程安全（SemaphoreSlim）
- [ ] 实现DataConverter
  - 寄存器↔double转换（需实测确认格式）
  - 大小端处理
  - 错误位标志解析
- [ ] 实现OW_EN2_MT1_Client
  - 实现ISensorClient所有方法
  - 寄存器地址计算
  - 数据编号常量定义
  - 连接状态管理
  - 重连机制
- [ ] 单元测试（模拟Socket响应）
- [ ] 集成测试（连接真实设备）
  - 验证数据格式
  - 验证大小端
  - 验证峰谷值读取

**关键验证点：**
- ✅ 成功连接OW-EN2
- ✅ 读取设备数量=1
- ✅ 读取P.V值显示正常
- ✅ 读取峰谷值数据正确

### 阶段5：Services层（3-4天）⭐核心

**任务清单：**
- [ ] 实现RunoutMeasurementService
  - 状态机（5个状态）
  - StartMeasurementAsync（完整流程）
  - AbortMeasurementAsync
  - GetDeviceStatusAsync
  - 事件定义与触发
- [ ] 实现BitSpecService
  - 完整CRUD封装
  - 业务验证逻辑
- [ ] 实现SystemConfigService
  - 配置加载/保存
  - 默认值管理
- [ ] 实现DeviceDiagnosticsService
  - RunFullDiagnosticsAsync
  - GetCurrentErrorsAsync
  - ClearAllErrorsAsync
- [ ] 单元测试（Mock依赖）
- [ ] 集成测试（真实设备+数据库）

**关键验证点：**
- ✅ 完整测量流程跑通
- ✅ 偏摆度计算正确
- ✅ OK/NG判定准确
- ✅ 数据成功保存到数据库
- ✅ 错误处理正常

### 阶段6：UI主界面（3-4天）

**任务清单：**
- [ ] 设计FormMain布局
  - 实时数值显示区
  - 测量参数区
  - 结果显示区
  - 状态栏
- [ ] 实现控件绑定
  - 批头规格下拉框
  - 数值Label绑定
  - 状态指示Panel
- [ ] 实现测量按钮逻辑
  - async/await异步调用
  - BeginInvoke更新UI
  - 异常处理
- [ ] 实现定时刷新
  - Timer（间隔500ms）
  - 读取最新数据
  - 更新显示
- [ ] 实现实时曲线图（可选）
  - 使用ZedGraph/OxyPlot
  - 动态添加数据点
  - 自动滚动
- [ ] 事件订阅
  - MeasurementCompleted
  - StateChanged
  - ErrorOccurred
- [ ] 测试（手动测量流程）

### 阶段7：UI其他界面（2-3天）

**任务清单：**
- [ ] 实现FormHistory
  - 查询条件UI
  - DataGridView绑定
  - 分页控件
  - 导出Excel功能
- [ ] 实现FormBitSpecManagement
  - 规格列表显示
  - 新建/编辑对话框
  - 删除确认
  - 验证提示
- [ ] 实现FormSettings
  - 标签页布局
  - 配置绑定
  - 测试连接功能
  - 保存逻辑
- [ ] 实现FormDiagnostics
  - 诊断按钮
  - 实时状态显示
  - 日志文本框
  - 导出报告
- [ ] 主菜单功能
  - 文件→退出
  - 测量→开始/停止
  - 数据→历史查询
  - 设置→系统设置
  - 帮助→关于

### 阶段8：集成测试与调优（2-3天）

**任务清单：**
- [ ] 完整业务流程测试
  - 启动→连接→测量→保存→查询
  - 连续测量100次
  - 验证数据一致性
- [ ] 异常场景测试
  - 网络断开→重连
  - MT1设备错误→清除
  - 数据库锁→重试
- [ ] 性能测试
  - 测量周期时间
  - UI响应速度
  - 数据库查询性能
- [ ] 稳定性测试
  - 长时间运行（8小时）
  - 内存泄漏检测
  - 日志文件大小
- [ ] 用户体验优化
  - 加载提示
  - 操作反馈
  - 错误提示友好化

### 阶段9：部署与文档（1-2天）

**任务清单：**
- [ ] 编写用户手册
  - 系统安装
  - 设备配置
  - 操作指南
  - 常见问题
- [ ] 编写技术文档
  - 架构说明
  - 数据库设计
  - 通信协议
  - 接口文档
- [ ] 制作安装程序
  - 使用Inno Setup
  - 包含.NET Framework检测
  - 自动创建数据目录
  - 桌面快捷方式
- [ ] 现场部署
  - 安装程序
  - 配置OW-EN2 IP
  - 验证通信
  - 测试测量流程
  - 培训操作员

### 阶段10：后期扩展（按需）

**可选功能：**
- [ ] 报警输出（红绿灯/蜂鸣器）
  - IAlarmOutput接口实现
  - PLC通信或IO卡控制
- [ ] 条码扫描集成
  - 批次号自动录入
- [ ] MES系统对接
  - HTTP API上传数据
- [ ] 多工位联网
  - 集中监控界面
- [ ] SPC统计分析
  - 控制图
  - CPK计算
- [ ] 远程访问
  - Web界面
  - 移动端查看

---

## 六、风险管理

### 6.1 技术风险

| 风险项 | 严重程度 | 可能性 | 应对措施 |
|--------|---------|--------|----------|
| **数据格式不明确** | 高 | 高 | 阶段4实测验证，准备多套转换方案 |
| **峰谷值清除机制不明** | 中 | 中 | 联系厂家确认，或通过复位实现 |
| **网络不稳定** | 中 | 中 | 实现重连机制，缓存历史数据 |
| **OW-EN2端口非标准** | 低 | 低 | 配置可调，文档明确说明 |
| **多线程并发问题** | 中 | 中 | 使用SemaphoreSlim保护临界区 |
| **数据库性能** | 低 | 低 | 索引优化，分页查询 |

### 6.2 业务风险

| 风险项 | 应对措施 |
|--------|----------|
| **测量精度不满足要求** | 调整响应时间、测量窗口，现场实测验证 |
| **判定结果与人工不一致** | 保留MT1输出状态对比，可追溯 |
| **操作员培训不足** | 编写详细操作手册，现场培训 |
| **规格变更频繁** | 提供批头规格管理界面，易于修改 |

### 6.3 进度风险

| 风险项 | 应对措施 |
|--------|----------|
| **Communication层实现时间超预期** | 预留缓冲时间，可先使用模拟数据 |
| **现场设备配置问题** | 提前与设备厂家沟通，准备工具 |
| **需求变更** | 采用分阶段交付，核心功能优先 |

---

## 七、质量保证

### 7.1 代码规范

- 遵循C#命名约定（PascalCase/camelCase）
- 所有公共接口添加XML文档注释
- 每个方法行数不超过100行
- 复杂逻辑添加注释说明
- 使用async/await，禁止.Result/.Wait()
- 异常必须记录日志

### 7.2 测试策略

**单元测试（覆盖率≥60%）：**
- Core层：实体验证逻辑
- Base层：日志、配置工具
- DataAccess层：Repository（使用内存数据库）
- Services层：业务逻辑（Mock依赖）

**集成测试（关键路径）：**
- Communication层↔真实设备
- Services层↔真实数据库
- 完整测量流程

**手动测试（用户场景）：**
- 系统启动→连接→测量→查询
- 异常场景（断网、设备错误）
- 长时间稳定性

### 7.3 代码审查

- 每个阶段完成后进行Code Review
- 重点检查：
  - 异步调用正确性
  - 异常处理完整性
  - UI线程操作安全性
  - 资源释放（Dispose）

---

## 八、部署方案

### 8.1 目标环境

- 操作系统：Windows 7 x64 / Windows 10 x64
- .NET Framework：4.8（需预装）
- 硬件：工控机（Intel Core i3及以上，4GB RAM）
- 网络：与OW-EN2同网段，延迟<20ms

### 8.2 目录结构

```
C:\ScrewRunoutApp\
  ├─ ScrewRunout.App.WinForms.exe
  ├─ ScrewRunout.*.dll（所有类库）
  ├─ appsettings.json
  ├─ Logs\ (日志目录)
  └─ README.txt

D:\ScrewRunoutData\
  ├─ runout.db（SQLite数据库）
  ├─ Backup\（备份目录）
  └─ Export\（导出文件目录）
```

### 8.3 安装步骤

1. 运行Setup.exe安装程序
2. 检测.NET Framework 4.8，如无则提示安装
3. 选择安装目录（默认C:\ScrewRunoutApp）
4. 创建数据目录（默认D:\ScrewRunoutData）
5. 创建桌面快捷方式
6. 首次运行自动初始化数据库

### 8.4 配置指南

1. 打开程序，进入"设置→设备连接"
2. 输入OW-EN2的IP地址
3. 保持端口64000（如设备已修改则相应调整）
4. 点击"测试连接"验证
5. 配置成功后进入主界面

### 8.5 维护计划

**日常维护：**
- 每天备份数据库（自动/手动）
- 每周检查日志文件大小
- 每月清理旧日志（保留30天）

**定期维护：**
- 每季度数据库压缩优化
- 每半年检查设备状态
- 每年软件版本升级

---

## 九、总结

### 9.1 项目特点

- ✅ **架构清晰**：严格分层，职责明确
- ✅ **可扩展性强**：接口驱动，易于替换实现
- ✅ **可维护性好**：代码规范，文档完整
- ✅ **用户体验佳**：WinForms友好界面，操作简单

### 9.2 核心交付物

1. **软件系统**：6个项目，完整功能
2. **数据库**：SQLite，含初始数据
3. **用户手册**：操作指南、故障排除
4. **技术文档**：架构设计、接口说明
5. **安装程序**：一键部署

### 9.3 成功标准

- ✅ 测量周期≤5秒
- ✅ 测量精度满足要求（与MT1输出一致）
- ✅ 连续稳定运行≥8小时
- ✅ 操作员可独立使用
- ✅ 数据可追溯、可导出

### 9.4 后续支持

- 现场调试与培训（1-2天）
- 试运行期技术支持（1个月）
- 软件维护与升级（1年）
- 功能扩展（按需求）

---

**预计总工期：20-25个工作日**

**建议实施顺序：阶段0→1→2→3→4（关键）→5（关键）→6→7→8→9→10（可选）**

**关键里程碑：**
- 第5天：Core+Base+DataAccess完成
- 第10天：Communication层联通真实设备
- 第15天：完整测量流程跑通
- 第20天：所有界面完成
- 第25天：部署上线

```plaintext
┌─────────────────────────────────────────────────────────┐
│  ScrewRunout.App.WinForms（UI应用层）                   │
│  - 主界面（实时测量）                                    │
│  - 历史查询界面                                          │
│  - 批头规格管理界面                                      │
│  - 系统设置界面                                          │
│  - 设备诊断界面                                          │
└────────────────┬────────────────────────────────────────┘
                 │ 调用
┌────────────────▼────────────────────────────────────────┐
│  ScrewRunout.Services（业务服务层）                     │
│  - RunoutMeasurementService（测量流程管理）             │
│  - BitSpecService（批头规格服务）                       │
│  - SystemConfigService（系统配置服务）                  │
│  - DeviceDiagnosticsService（设备诊断服务）             │
└─────┬─────────────────┬─────────────────┬──────────────┘
      │                 │                 │
      │                 │                 │
┌─────▼─────┐  ┌────────▼────────┐  ┌─────▼──────────────┐
│ScrewRunout│  │ScrewRunout      │  │ScrewRunout         │
│.Communi-  │  │.DataAccess      │  │.Base               │
│cation     │  │                 │  │                    │
│           │  │SQLite持久化     │  │日志/工具/配置      │
│ModbusTCP  │  │Repository实现   │  │                    │
│与MT1通信  │  │                 │  │                    │
└───────────┘  └─────────────────┘  └────────────────────┘
      │
      │ 依赖接口
      ▼
┌─────────────────────────────────────────────────────────┐
│  ScrewRunout.Core（核心层：实体与接口）                 │
│  - 实体：ScrewBitSpec, RunoutMeasurement, DeviceConfig  │
│  - 接口：ISensorClient, IRepository, ILogger            │
└─────────────────────────────────────────────────────────┘
```

```plaintext
App.WinForms → Services → Core
                       → Communication → Core, Base
                       → DataAccess → Core, Base
                       → Base

禁止：
- ❌ Services → App.WinForms
- ❌ Core → 任何其他项目
- ❌ Base → 除.NET Framework外的任何项目
```

```plaintext
属性：
- Id: int（主键）
- Name: string（规格名称，如"Bit-4mm"）
- RunoutMin: double（偏摆度下限，单位mm）
- RunoutMax: double（偏摆度上限，单位mm）
- Description: string（备注说明）
- IsActive: bool（是否启用）
- CreatedTime: DateTime
- UpdatedTime: DateTime
```

```plaintext
属性：
- Id: long（主键）
- MeasureTime: DateTime（测量时间）
- BitSpecId: int（关联的批头规格ID）
- BitSpecName: string（规格名称快照）
- PeakValue: double（峰值，mm）
- ValleyValue: double（谷值，mm）
- RunoutValue: double（偏摆度=峰-谷）
- RunoutMin: double（允差下限快照）
- RunoutMax: double（允差上限快照）
- Result: MeasurementResult（OK/NG枚举）
- Mt1OutputState: int（MT1输出状态）
- ErrorStatus: ushort（错误状态）
- OperatorName: string（操作员，可选）
- WorkstationId: string（工位号，可选）
- Remark: string（备注）
```

```plaintext
属性：
- OW_EN2_IP: string（OW-EN2 IP地址）
- OW_EN2_Port: int（端口，默认64000）
- OW_EN2_UnitId: byte（模块ID，默认1）
- MT1_DeviceAddress: byte（MT1设备地址，默认1）
- SamplingInterval: int（采样间隔，ms）
- MeasurementWindow: int（测量窗口时长，ms）
- ConnectionTimeout: int（连接超时，ms）
- ReadTimeout: int（读取超时，ms）
- RetryCount: int（重试次数）
- RetryDelay: int（重试延迟，ms）
```

```plaintext
属性：
- IsConnected: bool
- ConnectedDeviceCount: int
- Mt1ErrorStatus: ushort（错误位标志）
- ModuleErrorStatus: ushort
- CurrentPV: double
- CurrentOutputState: ControlOutputState
- LastUpdateTime: DateTime
```

```plaintext
MeasurementResult: OK, NG, Error
ControlOutputState: AllOff, HighOn, GoOn, LowOn, ErrorOn, HhOn, LlOn
DetectionMode: Standard, NgHold, Peak, Valley, PeakToPeak
ResponseTime: Hsp, High5ms, High10ms, Normal20ms, Normal50ms, Slow100ms, Slow200ms
MeasurementState: Idle, Preparing, Measuring, Completed, Aborted
```

```plaintext
方法：
- Task<bool> ConnectAsync(string ip, int port, CancellationToken ct)
- Task DisconnectAsync()
- Task<int> GetConnectedDeviceCountAsync()
- Task<double> ReadPVAsync(byte deviceAddr)
- Task<double> ReadPeakValueAsync(byte deviceAddr)
- Task<double> ReadValleyValueAsync(byte deviceAddr)
- Task<(double peak, double valley)> ReadPeakValleyAsync(byte deviceAddr)
- Task<ControlOutputState> ReadOutputStateAsync(byte deviceAddr)
- Task<ushort> ReadErrorStatusAsync(byte deviceAddr)
- Task<ushort> ReadModuleErrorStatusAsync()
- Task SetDetectionModeAsync(byte deviceAddr, DetectionMode mode)
- Task ClearErrorAsync(byte deviceAddr)
- Task TriggerResetAsync(byte deviceAddr)
```

```plaintext
方法：
- Task<long> AddAsync(RunoutMeasurement measurement)
- Task<List<RunoutMeasurement>> QueryAsync(DateTime? startTime, DateTime? endTime, 
    int? bitSpecId, MeasurementResult? result, int pageIndex, int pageSize)
- Task<int> GetCountAsync(DateTime? startTime, DateTime? endTime, 
    int? bitSpecId, MeasurementResult? result)
- Task<RunoutMeasurement> GetByIdAsync(long id)
- Task<List<RunoutMeasurement>> GetLatestAsync(int count)
```

```plaintext
方法：
- Task<int> AddAsync(ScrewBitSpec spec)
- Task UpdateAsync(ScrewBitSpec spec)
- Task DeleteAsync(int id)
- Task<ScrewBitSpec> GetByIdAsync(int id)
- Task<List<ScrewBitSpec>> GetAllAsync()
- Task<List<ScrewBitSpec>> GetActiveAsync()
- Task<bool> IsNameExistsAsync(string name, int? excludeId)
```

```plaintext
方法：
- Task<DeviceConfig> GetDeviceConfigAsync()
- Task SaveDeviceConfigAsync(DeviceConfig config)
- Task<string> GetValueAsync(string key)
- Task SetValueAsync(string key, string value)
```

```plaintext
方法：
- void Debug(string message)
- void Info(string message)
- void Warning(string message)
- void Error(string message, Exception ex = null)
```

```plaintext
职责：
- TCP连接管理（连接、断开、重连）
- MBAP头构建（事务ID管理）
- Modbus PDU封装与解析
- 功能码实现（0x03/0x06/0x10）
- 异常响应处理
- 超时与重试机制
- 线程安全保证

关键属性：
- TcpClient: Socket连接
- TransactionId: ushort（线程安全自增）
- ConnectionState: bool
- Timeout: int
- Lock: SemaphoreSlim（并发控制）

关键方法：
- Task<ushort[]> ReadHoldingRegistersAsync(byte unitId, ushort startAddr, ushort count)
- Task WriteSingleRegisterAsync(byte unitId, ushort addr, ushort value)
- Task WriteMultipleRegistersAsync(byte unitId, ushort startAddr, ushort[] values)
```

```plaintext
职责：
- 封装OW-EN2/MT1的数据编号映射
- 寄存器地址计算（高字节=设备地址，低字节=数据编号）
- 数据类型转换（32位数值↔双浮点）
- 大小端处理
- 错误状态解码
- 对上层提供语义化接口

依赖：
- ModbusTcpClient（底层通信）
- DeviceConfig（配置）
- ILogger（日志）

数据编号常量定义：
- DN_PV = 1（判断值）
- DN_RV = 3（原始值）
- DN_COMPUTED = 5（运算值）
- DN_PEAK = 7（峰值）
- DN_VALLEY = 9（谷值）
- DN_OUTPUT_STATE = 11（输出状态）
- DN_ERROR_STATUS = 12（错误状态）
- DN_ZERO_DRIFT_EXEC = 28
- DN_CLEAR_ERROR = 32
- DN_DETECTION_MODE = 140
- DN_RESPONSE_TIME = 142
- MODULE_DN_DEVICE_COUNT = 15
- MODULE_DN_ERROR_STATUS = 16

实现示例逻辑：
- ReadPeakValleyAsync():
  1. 计算寄存器地址 = (deviceAddr << 8) | DN_PEAK
  2. 调用ReadHoldingRegistersAsync(unitId, addr, 4) // 峰值2+谷值2
  3. 解析前2个寄存器为峰值，后2个为谷值
  4. 转换为double（处理大小端）
  5. 返回(peak, valley)
```

```plaintext
职责：
- 2个ushort ↔ double（32位数值转换）
- 大小端转换
- 位标志解析（错误状态）

方法：
- double RegistersToDouble(ushort reg1, ushort reg2)
- (ushort, ushort) DoubleToRegisters(double value)
- List<ErrorFlag> ParseErrorStatus(ushort errorBits)
- ushort SwapBytes(ushort value)
```

```plaintext
完整地址 = (设备地址 << 8) | 数据编号

示例：
- 第1台MT1的峰值（数据编号7）
  地址 = (0x01 << 8) | 0x07 = 0x0107
  
- 第2台MT1的P.V值（数据编号1）
  地址 = (0x02 << 8) | 0x01 = 0x0201
```

```plaintext
[Transaction ID: 2B] [Protocol ID: 0x0000] [Length: 2B] [Unit ID: 1B]
                                                            ↓
                                                   OW-EN2模块ID（默认1）
```

```plaintext
方案1（假设为32位整数+小数位）：
- 读取2个寄存器 = [高16位][低16位]
- value = (reg1 << 16) | reg2
- double = value / 10000.0 // 假设4位小数

方案2（假设为IEEE 754浮点）：
- 读取2个寄存器
- 组合为4字节
- 转换为float/double
```

```plaintext
连接流程：
1. 创建TcpClient，连接IP:Port
2. 设置KeepAlive
3. 读取数据编号15验证连接
4. 设置IsConnected = true

重连策略：
- 检测到连接断开 → 触发重连
- 重连间隔：1s, 2s, 5s, 10s, 30s（递增）
- 最大重连次数：可配置（如无限次）
- 重连成功后触发事件通知UI
```

```plaintext
状态：Idle → Preparing → Measuring → Completed
                              ↓
                          Aborted（错误/取消）

状态转换触发：
- StartMeasurementAsync() → Idle → Preparing
- 准备完成 → Preparing → Measuring
- 测量完成 → Measuring → Completed
- 发生错误/用户取消 → 任意状态 → Aborted
- CompleteCurrentMeasurement() → Completed → Idle
```

```plaintext
- CurrentState: MeasurementState
- CurrentBitSpec: ScrewBitSpec（当前选择的规格）
- LatestMeasurement: RunoutMeasurement（最新测量结果）
- IsRunning: bool
- ErrorMessage: string

事件：
- StateChanged: EventHandler<MeasurementState>
- MeasurementCompleted: EventHandler<RunoutMeasurement>
- ErrorOccurred: EventHandler<string>
```

```plaintext
Task StartMeasurementAsync(ScrewBitSpec spec, CancellationToken ct):
  1. 检查状态（必须为Idle）
  2. 检查设备连接
  3. 状态 → Preparing
  4. 检查MT1错误状态（数据编号12）
  5. （可选）清除错误
  6. 状态 → Measuring
  7. 等待测量窗口（MeasurementWindow ms）
  8. 读取峰谷值（数据编号7/9）
  9. 计算偏摆度 = peak - valley
  10. 判定OK/NG（与spec的RunoutMin/Max比较）
  11. 读取MT1输出状态（数据编号11）验证
  12. 创建RunoutMeasurement对象
  13. 保存到数据库
  14. 状态 → Completed
  15. 触发MeasurementCompleted事件
  16. 延迟后返回Idle状态

Task AbortMeasurementAsync():
  - 设置取消令牌
  - 状态 → Aborted → Idle

Task<SensorStatus> GetDeviceStatusAsync():
  - 读取连接状态
  - 读取设备数量（数据编号15）
  - 读取MT1错误（数据编号12）
  - 读取模块错误（数据编号16）
  - 读取当前P.V（数据编号1）
  - 返回SensorStatus对象
```

```plaintext
double CalculateRunout(double peak, double valley):
  runout = Math.Abs(peak - valley)
  return runout

MeasurementResult JudgeResult(double runout, ScrewBitSpec spec):
  if runout < spec.RunoutMin:
    return NG
  if runout > spec.RunoutMax:
    return NG
  return OK
```

```plaintext
Task<List<ScrewBitSpec>> GetAllSpecsAsync():
  - 从Repository加载所有规格

Task<ScrewBitSpec> GetActiveSpecAsync():
  - 获取当前激活的规格（用于测量）

Task<int> CreateSpecAsync(ScrewBitSpec spec):
  - 验证：名称不能重复
  - 验证：RunoutMax > RunoutMin > 0
  - 保存到数据库

Task UpdateSpecAsync(ScrewBitSpec spec):
  - 验证：名称不能与其他重复
  - 验证：允差范围合法
  - 检查：是否正在使用中（如果是，给出提示）
  - 更新数据库

Task DeleteSpecAsync(int id):
  - 检查：是否有测量记录关联（如有，禁止删除或软删除）
  - 检查：是否正在使用中
  - 删除

Task<bool> ValidateSpecAsync(ScrewBitSpec spec):
  - 名称非空
  - RunoutMax > RunoutMin
  - RunoutMin >= 0
```

```plaintext
Task<DeviceConfig> GetDeviceConfigAsync()
Task SaveDeviceConfigAsync(DeviceConfig config)

Task<T> GetConfigValueAsync<T>(string key, T defaultValue)
Task SetConfigValueAsync<T>(string key, T value)

预定义配置键：
- "System.DefaultBitSpecId"
- "System.AutoSaveEnabled"
- "UI.RefreshInterval"
- "Measurement.AutoStart"
```

```plaintext
Task<DiagnosticsReport> RunFullDiagnosticsAsync():
  1. 检查网络连接（Ping OW-EN2 IP）
  2. 检查Modbus连接
  3. 读取设备数量（数据编号15）
  4. 读取MT1错误状态（数据编号12）
  5. 读取模块错误状态（数据编号16）
  6. 读取P.V值测试（数据编号1）
  7. 读取峰谷值测试（数据编号7/9）
  8. 生成诊断报告

Task<List<ErrorInfo>> GetCurrentErrorsAsync():
  - 读取错误状态寄存器
  - 解析位标志
  - 返回错误列表（含中文描述）

Task ClearAllErrorsAsync():
  - 写入数据编号32 = 1
  - 延迟100ms
  - 验证错误是否清除

Task<string> ExportDiagnosticsLogAsync():
  - 生成诊断日志文件
  - 包含设备信息、错误历史、通信日志
```

```sql
CREATE TABLE ScrewBitSpecs (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Name TEXT NOT NULL UNIQUE,
    RunoutMin REAL NOT NULL,
    RunoutMax REAL NOT NULL,
    Description TEXT,
    IsActive INTEGER NOT NULL DEFAULT 1,
    CreatedTime TEXT NOT NULL,
    UpdatedTime TEXT NOT NULL
);

索引：
CREATE INDEX idx_bitspecs_name ON ScrewBitSpecs(Name);
CREATE INDEX idx_bitspecs_active ON ScrewBitSpecs(IsActive);
```

```sql
CREATE TABLE RunoutMeasurements (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    MeasureTime TEXT NOT NULL,
    BitSpecId INTEGER NOT NULL,
    BitSpecName TEXT NOT NULL,
    PeakValue REAL NOT NULL,
    ValleyValue REAL NOT NULL,
    RunoutValue REAL NOT NULL,
    RunoutMin REAL NOT NULL,
    RunoutMax REAL NOT NULL,
    Result INTEGER NOT NULL,  -- 0=OK, 1=NG, 2=Error
    Mt1OutputState INTEGER,
    ErrorStatus INTEGER,
    OperatorName TEXT,
    WorkstationId TEXT,
    Remark TEXT,
    FOREIGN KEY(BitSpecId) REFERENCES ScrewBitSpecs(Id)
);

索引：
CREATE INDEX idx_measurements_time ON RunoutMeasurements(MeasureTime);
CREATE INDEX idx_measurements_spec ON RunoutMeasurements(BitSpecId);
CREATE INDEX idx_measurements_result ON RunoutMeasurements(Result);
CREATE INDEX idx_measurements_time_spec ON RunoutMeasurements(MeasureTime, BitSpecId);
```

```sql
CREATE TABLE SystemConfig (
    Key TEXT PRIMARY KEY,
    Value TEXT NOT NULL,
    UpdatedTime TEXT NOT NULL
);
```

```plaintext
默认批头规格：
- Name: "默认规格"
- RunoutMin: 0.0
- RunoutMax: 0.5
- Description: "系统默认规格"

默认配置：
- Device.IP: "192.168.1.100"
- Device.Port: "64000"
- Device.UnitId: "1"
- Device.MT1Address: "1"
- Measurement.Window: "3000"
- Measurement.SamplingInterval: "100"
```

```plaintext
使用：
- System.Data.SQLite或Microsoft.Data.Sqlite
- 参数化查询防止SQL注入
- 事务处理
- 连接池管理

关键实现：
- QueryAsync(): 
  构建动态WHERE子句
  支持多条件组合（时间范围、规格、结果）
  分页查询：LIMIT pageSize OFFSET (pageIndex * pageSize)
  
- AddAsync():
  插入记录
  返回LAST_INSERT_ROWID()
```

```plaintext
关键实现：
- IsNameExistsAsync():
  SELECT COUNT(*) WHERE Name=@name AND Id!=@excludeId
  
- DeleteAsync():
  检查是否有测量记录引用
  如有，抛出异常或标记IsActive=0（软删除）
```

```plaintext
方法：
- InitializeDatabaseAsync(string dbPath):
  1. 检查数据库文件是否存在
  2. 如不存在，创建数据库
  3. 执行建表SQL
  4. 创建索引
  5. 插入初始数据
  6. 返回成功/失败状态

- MigrateDatabaseAsync(string dbPath, int currentVersion):
  数据库版本升级逻辑（后期扩展）
```

```plaintext
功能：
- 按日期分文件（如 Log_20250119.txt）
- 日志级别过滤（Debug/Info/Warning/Error）
- 线程安全写入
- 自动清理旧日志（保留30天）
- 日志格式：[时间] [级别] [消息] [异常堆栈]

配置：
- LogDirectory: D:\ScrewRunoutData\Logs
- LogLevel: Info（生产环境）/ Debug（开发环境）
- MaxLogFileDays: 30
```

```plaintext
功能：
- 读写JSON配置文件（appsettings.json）
- 强类型配置对象
- 配置热更新监控（可选）

配置文件结构：
{
  "Device": {
    "IP": "192.168.1.100",
    "Port": 64000,
    "UnitId": 1,
    "MT1Address": 1,
    "ConnectionTimeout": 5000,
    "ReadTimeout": 3000,
    "RetryCount": 3,
    "RetryDelay": 500
  },
  "Measurement": {
    "Window": 3000,
    "SamplingInterval": 100
  },
  "Database": {
    "Path": "D:\\ScrewRunoutData\\runout.db"
  },
  "Logging": {
    "Level": "Info",
    "Directory": "D:\\ScrewRunoutData\\Logs"
  }
}
```

```plaintext
方法：
- Task<T> ExecuteWithRetryAsync<T>(
    Func<Task<T>> action, 
    int retryCount, 
    int delayMs,
    Func<Exception, bool> shouldRetry = null)
    
使用场景：
- 网络连接重试
- 数据库操作重试
- Modbus读写重试
```

```plaintext
功能：
- 松耦合的跨模块通信
- 发布/订阅模式

事件定义：
- ConnectionStateChangedEvent
- MeasurementCompletedEvent
- ErrorOccurredEvent
- ConfigChangedEvent

使用：
- Services层发布事件
- UI层订阅事件并更新界面
```

```plaintext
┌─────────────────────────────────────────────────────────────┐
│ [菜单栏] 文件 | 测量 | 数据 | 设置 | 帮助                    │
├─────────────────────────────────────────────────────────────┤
│ [工具栏] [开始测量] [停止] [清除错误] [规格▼] [连接状态●]  │
├─────────────────────────────────────────────────────────────┤
│ ┌─────────────────────┐  ┌─────────────────────────────────┐ │
│ │ 实时测量显示         │  │ 测量参数                        │ │
│ │                     │  │ 当前规格: [Bit-4mm    ▼]       │ │
│ │  当前值(P.V)        │  │ 允差范围: 0.0 ~ 0.5 mm         │ │
│ │  [█████    ] 0.123mm│  │                                 │ │
│ │                     │  │ [更改规格]                     │ │
│ │  峰值: 0.245 mm     │  ├─────────────────────────────────┤ │
│ │  谷值: 0.122 mm     │  │ 测量结果                        │ │
│ │  偏摆度: 0.123 mm   │  │                                 │ │
│ │                     │  │  偏摆度: 0.123 mm               │ │
│ │  判定: ✓ OK         │  │  状态: ● OK                     │ │
│ │                     │  │                                 │ │
│ │ [实时曲线图]         │  │  合格率: 98.5%                 │ │
│ │                     │  │  今日测量: 1234 件              │ │
│ └─────────────────────┘  └─────────────────────────────────┘ │
├─────────────────────────────────────────────────────────────┤
│ [状态栏] 设备状态: 已连接 | MT1: 正常 | 最后测量: 14:23:15  │
└─────────────────────────────────────────────────────────────┘
```

```plaintext
[开始测量]按钮点击：
  1. 禁用按钮
  2. 调用RunoutMeasurementService.StartMeasurementAsync()
  3. 订阅MeasurementCompleted事件
  4. 在后台Task中执行
  5. 完成后BeginInvoke更新UI
  6. 启用按钮

Timer刷新：
  1. 读取Services.LatestMeasurement
  2. 更新数值Label
  3. 更新曲线图（添加新数据点）
  4. 检查状态变化
```

```plaintext
┌───────────────────────────────────────────────────────────┐
│ 查询条件                                                   │
│ 时间范围: [2025-01-01] 至 [2025-01-19]                   │
│ 批头规格: [全部▼]  结果: [全部▼]                         │
│ [查询] [导出Excel] [清除条件]                             │
├───────────────────────────────────────────────────────────┤
│ [DataGridView - 测量记录列表]                             │
│ ID | 时间 | 规格 | 峰值 | 谷值 | 偏摆度 | 允差 | 结果    │
│ 1  | 14:23| Bit4 | 0.25 | 0.12 | 0.13   | 0-0.5| OK     │
│ 2  | 14:24| Bit4 | 0.28 | 0.11 | 0.17   | 0-0.5| OK     │
│ ...                                                        │
├───────────────────────────────────────────────────────────┤
│ [首页] [上一页] [1][2][3]...[10] [下一页] [末页]        │
│ 共 1234 条记录，当前第 1 页，共 13 页                     │
└───────────────────────────────────────────────────────────┘
```

```plaintext
┌─────────────────────────────────────────────────────────┐
│ [新建规格] [编辑] [删除] [刷新]                          │
├─────────────────────────────────────────────────────────┤
│ [规格列表 - ListView/DataGridView]                      │
│ 名称     | 允差下限 | 允差上限 | 状态 | 创建时间        │
│ Bit-4mm  | 0.0     | 0.5     | 启用 | 2025-01-15     │
│ Bit-3mm  | 0.0     | 0.3     | 启用 | 2025-01-16     │
├─────────────────────────────────────────────────────────┤
│ [详情/编辑面板]                                          │
│ 规格名称: [__________________]                          │
│ 允差下限: [____] mm                                     │
│ 允差上限: [____] mm                                     │
│ 备注说明: [__________________]                          │
│           [__________________]                          │
│ 是否启用: [✓] 启用                                      │
│                                                          │
│ [保存] [取消]                                            │
└─────────────────────────────────────────────────────────┘
```

```plaintext
[设备连接] [测量参数] [系统配置] [日志设置]

【设备连接】标签页：
  OW-EN2 IP地址: [192.168.1.100]
  TCP端口:       [64000]
  模块ID:        [1]
  MT1设备地址:   [1]
  连接超时:      [5000] ms
  读取超时:      [3000] ms
  重试次数:      [3]
  [测试连接] [保存]

【测量参数】标签页：
  测量窗口时长: [3000] ms
  采样间隔:     [100] ms
  检测模式:     [峰值至峰值(P-P)▼]
  响应时间:     [高速10ms▼]
  [保存]

【系统配置】标签页：
  数据库路径:   [D:\ScrewRunoutData\runout.db] [浏览]
  日志目录:     [D:\ScrewRunoutData\Logs] [浏览]
  默认规格:     [Bit-4mm▼]
  操作员姓名:   [__________]
  工位编号:     [__________]
  [保存]

【日志设置】标签页：
  日志级别:     [Info▼]
  保留天数:     [30] 天
  [清理旧日志] [打开日志目录]
```

```plaintext
┌───────────────────────────────────────────────────────┐
│ [运行诊断] [清除所有错误] [导出诊断报告]              │
├───────────────────────────────────────────────────────┤
│ 连接状态                                               │
│ ● OW-EN2连接:  ✓ 正常 (192.168.1.100:64000)          │
│ ● MT1设备数:   1 台                                   │
│ ● 通信延迟:    12 ms                                  │
├───────────────────────────────────────────────────────┤
│ MT1错误状态                                            │
│ ✓ 无错误                                              │
│                                                        │
│ （如有错误显示：）                                     │
│ ⚠ 过流错误 (ErC)                                      │
│ ⚠ 传感器头错误 (ErH)                                  │
├───────────────────────────────────────────────────────┤
│ 数据测试                                               │
│ P.V读取:   ✓ 成功 (0.123 mm)                         │
│ 峰值读取:  ✓ 成功 (0.245 mm)                         │
│ 谷值读取:  ✓ 成功 (0.122 mm)                         │
│ 写入测试:  ✓ 成功                                     │
├───────────────────────────────────────────────────────┤
│ [诊断日志 - TextBox多行]                              │
│ [14:23:15] 开始诊断...                                │
│ [14:23:16] 连接OW-EN2成功                             │
│ [14:23:17] 读取设备数量: 1                            │
│ [14:23:18] 读取MT1错误状态: 0x0000                    │
│ [14:23:19] 诊断完成，无异常                           │
└───────────────────────────────────────────────────────┘
```

```plaintext
1. 程序入口（Program.Main）
   ├─ 初始化日志系统
   ├─ 加载配置文件
   ├─ 初始化数据库（DbInitializer）
   │   ├─ 检查数据库文件
   │   ├─ 执行建表SQL
   │   └─ 插入初始数据
   ├─ 依赖注入容器配置（可选使用Autofac）
   │   ├─ 注册Repositories
   │   ├─ 注册Services
   │   ├─ 注册Communication
   │   └─ 注册Base工具
   ├─ 创建主窗体
   └─ Application.Run(formMain)

2. 主窗体加载（FormMain.OnLoad）
   ├─ 加载系统配置
   ├─ 加载批头规格列表
   ├─ 初始化UI控件
   ├─ 启动后台连接任务
   │   ├─ 连接OW-EN2（异步）
   │   ├─ 验证MT1连接
   │   └─ 更新连接状态指示
   ├─ 订阅Services事件
   │   ├─ StateChanged → 更新状态栏
   │   ├─ MeasurementCompleted → 更新显示
   │   └─ ErrorOccurred → 弹出提示
   └─ 启动定时刷新Timer
```

```plaintext
用户点击[开始测量]按钮
  ↓
【UI层处理】
  1. 检查：是否已选择批头规格
  2. 禁用[开始测量]按钮
  3. 清空上次测量结果显示
  4. 显示"正在测量..."状态
  5. 调用：await measurementService.StartMeasurementAsync(currentSpec, ct)
  
【Services层 - RunoutMeasurementService.StartMeasurementAsync()】
  6. 状态检查：CurrentState == Idle？
     否 → 抛出异常"当前正在测量中"
     
  7. 状态转换 → Preparing
     触发StateChanged事件 → UI更新状态为"准备中"
     
  8. 设备检查：
     a. 调用：sensorClient.GetConnectedDeviceCountAsync()
        ├─ 如果返回0 → 抛出异常"MT1未连接"
        └─ 继续
     b. 读取MT1错误状态（数据编号12）
        ├─ 如果有错误 → 记录日志，尝试清除
        └─ 继续
     
  9. 状态转换 → Measuring
     触发StateChanged事件 → UI更新状态为"测量中"
     UI显示进度条倒计时
     
  10. 等待测量窗口：
      await Task.Delay(config.MeasurementWindow, ct)
      （默认3000ms，期间MT1内部持续更新峰谷值）
      
  11. 读取峰谷值：
      a. (peak, valley) = await sensorClient.ReadPeakValleyAsync(mt1Addr)
         【Communication层】
           ├─ 计算寄存器地址：0x0107（峰值起始）
           ├─ 调用ModbusTCP功能码0x03，读取4个寄存器
           ├─ 解析：前2个→峰值，后2个→谷值
           ├─ 数据转换：ushort[] → double（处理大小端）
           └─ 返回(peak, valley)
      b. 记录日志："峰值=X, 谷值=Y"
      
  12. 计算偏摆度：
      runout = Math.Abs(peak - valley)
      
  13. 判定OK/NG：
      if (runout < spec.RunoutMin || runout > spec.RunoutMax):
          result = NG
      else:
          result = OK
      记录日志："偏摆度=X, 判定=Y"
      
  14. 读取MT1输出状态（可选验证）：
      outputState = await sensorClient.ReadOutputStateAsync(mt1Addr)
      【Communication层】
        ├─ 读取数据编号11（1个寄存器）
        ├─ 解析：2=GO, 其他=NG/Error
        └─ 返回枚举ControlOutputState
      
  15. 创建测量记录对象：
      measurement = new RunoutMeasurement {
          MeasureTime = DateTime.Now,
          BitSpecId = spec.Id,
          BitSpecName = spec.Name,
          PeakValue = peak,
          ValleyValue = valley,
          RunoutValue = runout,
          RunoutMin = spec.RunoutMin,
          RunoutMax = spec.RunoutMax,
          Result = result,
          Mt1OutputState = (int)outputState,
          ErrorStatus = 0,
          OperatorName = config.OperatorName,
          WorkstationId = config.WorkstationId
      }
      
  16. 保存到数据库：
      id = await measurementRepo.AddAsync(measurement)
      【DataAccess层】
        ├─ 构建INSERT SQL
        ├─ 参数化绑定
        ├─ 执行命令
        └─ 返回LAST_INSERT_ROWID()
      measurement.Id = id
      
  17. 状态转换 → Completed
      CurrentMeasurement = measurement
      触发MeasurementCompleted事件
      
  18. 延迟后返回Idle：
      await Task.Delay(500)
      状态转换 → Idle

【UI层 - 事件处理】
  19. 接收MeasurementCompleted事件：
      a. BeginInvoke到UI线程
      b. 更新测量结果显示：
         ├─ 峰值Label = measurement.PeakValue
         ├─ 谷值Label = measurement.ValleyValue
         ├─ 偏摆度Label = measurement.RunoutValue
         └─ 判定结果Panel背景色（绿色=OK，红色=NG）
      c. 更新曲线图（添加新数据点）
      d. 更新统计信息（合格率、今日测量数）
      e. 触发报警输出：
         ├─ OK → 绿灯亮，蜂鸣器短鸣1次
         └─ NG → 红灯亮，蜂鸣器长鸣3次
      f. 启用[开始测量]按钮
      
  20. 完成，等待下次测量
```

```plaintext
【通信错误】
  场景：网络断开、超时、设备无响应
  
  检测点：
  1. ModbusTcpClient读写操作
     ├─ SocketException → 连接断开
     ├─ TimeoutException → 超时
     └─ ModbusException → 协议错误
  
  处理流程：
  1. 捕获异常
  2. 记录日志（Error级别）
  3. 尝试重连（RetryHelper）
     ├─ 最多3次
     ├─ 间隔500ms
     └─ 如果全部失败 → 进入断开状态
  4. 触发ErrorOccurred事件
  5. UI显示：
     ├─ 连接状态指示灯变红
     ├─ 状态栏显示"连接断开"
     └─ 弹出Toast提示"通信错误，正在重连..."
  6. 后台持续重连（间隔递增）
  7. 重连成功后：
     ├─ 触发ConnectionStateChanged事件
     ├─ UI更新连接状态
     └─ 继续正常测量

【MT1设备错误】
  场景：传感器故障、过流、EEPROM错误等
  
  检测点：
  1. 定期轮询数据编号12（错误状态寄存器）
  2. 测量前检查
  
  处理流程：
  1. 读取错误状态：errorBits = await ReadErrorStatusAsync()
  2. 解析位标志：
     if (errorBits & 0x01): 过流错误
     if (errorBits & 0x02): 传感器头错误
     ...
  3. 构建错误列表：List<ErrorInfo>
  4. 记录日志（Warning/Error级别）
  5. UI显示：
     ├─ 设备诊断界面实时更新
     ├─ 主界面状态栏显示"⚠MT1错误"
     └─ 可选：弹出错误详情对话框
  6. 提供清除错误按钮：
     点击 → 写入数据编号32=1 → 延迟100ms → 验证清除
  7. 如果错误持续 → 阻止测量
  
【测量异常】
  场景：峰谷值异常、数据超范围等
  
  处理流程：
  1. 数据验证：
     ├─ peak/valley在合理范围内？（如-200~+200）
     ├─ peak > valley？
     └─ runout不为NaN/Infinity？
  2. 如果异常：
     ├─ 记录日志（Warning级别）
     ├─ 标记测量结果为Error
     ├─ 保存到数据库（便于追溯）
     └─ UI显示黄色警告状态
  3. 不阻止后续测量
```

```plaintext
用户打开历史查询界面
  ↓
1. FormHistory.OnLoad()
   ├─ 初始化日期选择器（默认今天）
   ├─ 加载批头规格下拉列表
   ├─ 设置分页参数（pageIndex=0, pageSize=100）
   └─ 自动执行一次查询
   
2. 用户点击[查询]按钮
   ↓
3. btnQuery_Click():
   a. 构建查询条件：
      startTime = dateStart.Value
      endTime = dateEnd.Value.AddDays(1).AddSeconds(-1)
      bitSpecId = cmbBitSpec.SelectedValue as int?
      result = cmbResult.SelectedValue as MeasurementResult?
      
   b. 调用Service：
      (records, totalCount) = await QueryMeasurementsAsync(
          startTime, endTime, bitSpecId, result, pageIndex, pageSize)
      
   c. 【Services层】→【DataAccess层】
      构建SQL：
      SELECT * FROM RunoutMeasurements
      WHERE (@startTime IS NULL OR MeasureTime >= @startTime)
        AND (@endTime IS NULL OR MeasureTime <= @endTime)
        AND (@bitSpecId IS NULL OR BitSpecId = @bitSpecId)
        AND (@result IS NULL OR Result = @result)
      ORDER BY MeasureTime DESC
      LIMIT @pageSize OFFSET @offset
      
      分别查询：
      - 记录列表（带LIMIT）
      - 总数量（COUNT(*)）
      
   d. 返回UI层，绑定DataGridView：
      dgvRecords.DataSource = records
      
   e. 更新分页控件：
      totalPages = (totalCount + pageSize - 1) / pageSize
      lblPageInfo.Text = $"共{totalCount}条，第{pageIndex+1}/{totalPages}页"
      
4. 用户点击[导出Excel]
   ↓
5. btnExport_Click():
   a. 弹出SaveFileDialog选择保存路径
   b. 调用导出服务：
      await ExportToExcelAsync(records, filePath)
      【使用EPPlus库】
        ├─ 创建ExcelPackage
        ├─ 添加Worksheet
        ├─ 写入表头（中文列名）
        ├─ 遍历记录写入行
        ├─ 设置列宽、格式
        └─ SaveAs(filePath)
   c. 弹出提示："导出成功，共X条记录"
   d. 可选：打开文件所在目录
```

```plaintext
C:\ScrewRunoutApp\
  ├─ ScrewRunout.App.WinForms.exe
  ├─ ScrewRunout.*.dll（所有类库）
  ├─ appsettings.json
  ├─ Logs\ (日志目录)
  └─ README.txt

D:\ScrewRunoutData\
  ├─ runout.db（SQLite数据库）
  ├─ Backup\（备份目录）
  └─ Export\（导出文件目录）
```

[模式: 计划], [AI模型: 未知]

# 阶段0：项目准备 - 详细实施指导

## 📋 阶段目标

搭建完整的项目结构框架，配置好所有依赖关系，为后续开发打好基础。

**预计时间：** 4-6小时

---

## 任务清单与实施步骤

### ✅ 任务1：创建解决方案和项目结构（6个项目）

#### 📝 操作步骤

**1.1 创建解决方案**
```
在Visual Studio中：
1. 文件 → 新建 → 项目
2. 选择"空白解决方案"
3. 名称：ScrewRunout
4. 位置：D:\偏摆度\RunoutInspection\src
5. 创建
```

**1.2 创建Core项目（第一个，最底层）**
```
1. 右键解决方案 → 添加 → 新建项目
2. 选择"类库 (.NET Framework)"
3. 名称：ScrewRunout.Core
4. 位置：D:\偏摆度\RunoutInspection\src
5. 框架：.NET Framework 4.8
6. 创建后删除默认的Class1.cs
```

**1.3 创建Base项目**
```
重复1.2步骤
名称：ScrewRunout.Base
框架：.NET Framework 4.8
```

**1.4 创建Communication项目**
```
重复1.2步骤
名称：ScrewRunout.Communication
框架：.NET Framework 4.8
```

**1.5 创建DataAccess项目**
```
重复1.2步骤
名称：ScrewRunout.DataAccess
框架：.NET Framework 4.8
```

**1.6 创建Services项目**
```
重复1.2步骤
名称：ScrewRunout.Services
框架：.NET Framework 4.8
```

**1.7 创建UI项目（Windows Forms应用程序）**
```
1. 右键解决方案 → 添加 → 新建项目
2. 选择"Windows窗体应用(.NET Framework)"
3. 名称：ScrewRunout.App.WinForms
4. 位置：D:\偏摆度\RunoutInspection\src
5. 框架：.NET Framework 4.8
6. 创建
```

**✓ 验证标准：**
- 解决方案资源管理器中显示6个项目
- 所有项目均为.NET Framework 4.8
- 项目图标正确（类库vs应用程序）

**⚠️ 注意事项：**
- 确保所有项目在同一个src目录下，方便管理
- 项目名称必须严格按照规范，便于识别职责

---

### ✅ 任务2：配置项目依赖关系

#### 📝 操作步骤

**2.1 配置App.WinForms的依赖**
```
1. 右键"ScrewRunout.App.WinForms" → 添加 → 引用
2. 项目 → 勾选以下项目：
   ✓ ScrewRunout.Services
   ✓ ScrewRunout.Core
   ✓ ScrewRunout.Base
3. 确定
```

**2.2 配置Services的依赖**
```
右键"ScrewRunout.Services" → 添加 → 引用
勾选：
   ✓ ScrewRunout.Core
   ✓ ScrewRunout.Communication
   ✓ ScrewRunout.DataAccess
   ✓ ScrewRunout.Base
```

**2.3 配置Communication的依赖**
```
右键"ScrewRunout.Communication" → 添加 → 引用
勾选：
   ✓ ScrewRunout.Core
   ✓ ScrewRunout.Base
```

**2.4 配置DataAccess的依赖**
```
右键"ScrewRunout.DataAccess" → 添加 → 引用
勾选：
   ✓ ScrewRunout.Core
   ✓ ScrewRunout.Base
```

**2.5 验证Core和Base没有依赖**
```
检查：
- ScrewRunout.Core：引用中只有System相关
- ScrewRunout.Base：引用中只有System相关
```

**✓ 验证标准：**
- 依赖关系形成DAG（有向无环图）
- 编译顺序：Core → Base → Communication/DataAccess → Services → App
- 没有循环依赖

**📊 依赖关系图验证**
```
App.WinForms
    ↓
Services ─┬→ Communication → Core, Base
          ├→ DataAccess → Core, Base
          └→ Core, Base

Core ← 无依赖
Base ← 无依赖
```

**⚠️ 注意事项：**
- 如果出现循环依赖警告，立即检查并修正
- 依赖方向必须严格单向，这是架构的核心约束

---

### ✅ 任务3：安装NuGet包

#### 📝 操作步骤

**3.1 为DataAccess项目安装SQLite**
```
1. 右键"ScrewRunout.DataAccess" → 管理NuGet程序包
2. 浏览 → 搜索"System.Data.SQLite"
3. 选择"System.Data.SQLite" (by SQLite Development Team)
4. 版本：选择最新稳定版（推荐1.0.118或更高）
5. 安装
6. 接受许可协议
```

**替代方案（如果上面的包有问题）：**
```
搜索"Microsoft.Data.Sqlite"
版本：7.0或更高
```

**3.2 为Base项目安装JSON库**
```
1. 右键"ScrewRunout.Base" → 管理NuGet程序包
2. 搜索"Newtonsoft.Json"
3. 版本：13.0.3或更高
4. 安装
```

**3.3 为DataAccess项目安装Excel导出库（可选）**
```
搜索"EPPlus"
版本：6.2或更高
⚠️ 注意：EPPlus 5.0+为商业授权，需检查许可
如果有问题，后期可改用NPOI（开源）
```

**3.4 为Communication项目安装异步扩展（如果需要）**
```
搜索"System.Threading.Tasks.Extensions"
版本：4.5.4
（.NET Framework 4.8通常已包含，可选）
```

**✓ 验证标准：**
- 每个项目的"引用"节点下显示已安装的NuGet包
- 解决方案能成功生成（无警告）
- packages.config文件已创建（旧版NuGet格式）

**📋 最终NuGet包清单**
| 项目 | 包名 | 版本 | 用途 |
|------|------|------|------|
| DataAccess | System.Data.SQLite | 1.0.118+ | SQLite数据库 |
| Base | Newtonsoft.Json | 13.0.3+ | JSON配置 |
| DataAccess | EPPlus | 6.2+ | Excel导出（可选） |

**⚠️ 注意事项：**
- 使用NuGet包管理器而非手动下载DLL
- 确保包还原功能已启用（工具→选项→NuGet包管理器）
- 如果安装失败，检查网络代理设置

---

### ✅ 任务4：创建基础目录结构

#### 📝 操作步骤

**4.1 在Core项目中创建文件夹**
```
右键"ScrewRunout.Core" → 添加 → 新建文件夹

创建以下文件夹：
📁 Entities      - 实体类
📁 Interfaces    - 接口定义
📁 Enums         - 枚举类型
📁 Models        - 数据传输对象（DTO，如果需要）
```

**4.2 在Base项目中创建文件夹**
```
📁 Logging       - 日志实现
📁 Configuration - 配置管理
📁 Utils         - 工具类
📁 Events        - 事件定义（可选）
```

**4.3 在Communication项目中创建文件夹**
```
📁 Modbus        - Modbus协议实现
📁 Converters    - 数据转换器
📁 Constants     - 常量定义（数据编号等）
```

**4.4 在DataAccess项目中创建文件夹**
```
📁 Repositories  - Repository实现
📁 Migrations    - 数据库迁移脚本
📁 Initializers  - 数据库初始化
```

**4.5 在Services项目中创建文件夹**
```
📁 Measurement   - 测量服务
📁 Configuration - 配置服务
📁 Diagnostics   - 诊断服务
📁 StateMachines - 状态机（可选）
```

**4.6 在App.WinForms项目中创建文件夹**
```
📁 Forms         - 窗体文件
📁 UserControls  - 用户控件
📁 Utils         - UI工具类
📁 Resources     - 资源文件（图标、图片）
```

**✓ 验证标准：**
- 每个项目都有清晰的文件夹结构
- 文件夹命名符合C#命名规范（PascalCase）
- 可以在解决方案资源管理器中清晰看到层次

**⚠️ 注意事项：**
- 文件夹结构现在可以是空的，后续再添加文件
- 保持命名一致性，便于团队协作

---

### ✅ 任务5：配置Git版本控制

#### 📝 操作步骤

**5.1 初始化Git仓库（如果还没有）**
```
如果已有.git目录：
- 跳过此步骤

如果没有：
1. 打开Git Bash或命令提示符
2. cd D:\偏摆度\RunoutInspection
3. git init
4. git config user.name "你的名字"
5. git config user.email "你的邮箱"
```

**5.2 创建/更新.gitignore文件**
```
在D:\偏摆度\RunoutInspection\根目录创建.gitignore文件

包含以下内容（Visual Studio标准）：
```

**.gitignore关键内容（我给你提供标准模板）：**
```gitignore
## Visual Studio临时文件
*.suo
*.user
*.userosscache
*.sln.docstates

## 构建结果
[Dd]ebug/
[Rr]elease/
[Bb]in/
[Oo]bj/
packages/
.vs/

## NuGet包
*.nupkg
**/packages/*
!**/packages/build/

## 测试结果
[Tt]est[Rr]esult*/
[Bb]uild[Ll]og.*

## SQLite数据库（开发用）
*.db
*.db-journal
*.db-wal
*.db-shm

## 日志文件
Logs/
*.log

## 用户配置
appsettings.local.json
config.local.json

## ReSharper
_ReSharper*/
*.[Rr]e[Ss]harper

## Cursor
.cursor/
```

**5.3 创建.gitattributes文件（可选）**
```
在根目录创建.gitattributes

内容：
* text=auto
*.cs text diff=csharp
*.sln text eol=crlf
*.csproj text eol=crlf
```

**5.4 提交初始代码**
```
1. git status                    # 查看状态
2. git add .                     # 添加所有文件
3. git commit -m "Initial project structure - 6 projects with dependencies"
4. git branch                    # 验证分支（应该在master/main上）
```

**✓ 验证标准：**
- `.git`目录存在
- `.gitignore`文件生效（bin/obj不被追踪）
- `git status`显示干净（或只有未追踪的配置文件）

**⚠️ 注意事项：**
- 不要提交bin、obj、packages目录
- 不要提交.vs目录（VS的临时文件）
- 敏感信息（如数据库连接字符串）不要提交

---

### ✅ 任务6：编写README.md（项目说明）

#### 📝 操作步骤

**6.1 更新根目录的README.md**

你已经有了README.md，需要更新为项目结构说明：

```markdown
在现有README.md中添加"项目结构"章节：

## 项目结构

### 解决方案组成
本项目采用分层架构，包含6个子项目：

1. **ScrewRunout.Core** - 核心层
   - 实体类、接口定义、枚举
   - 无外部依赖

2. **ScrewRunout.Base** - 基础工具层
   - 日志、配置、工具类
   - 无业务依赖

3. **ScrewRunout.Communication** - 通信层
   - ModbusTCP协议实现
   - OW-EN2/MT1设备驱动

4. **ScrewRunout.DataAccess** - 数据访问层
   - SQLite数据库操作
   - Repository模式实现

5. **ScrewRunout.Services** - 业务服务层
   - 测量流程管理
   - 业务逻辑封装

6. **ScrewRunout.App.WinForms** - UI应用层
   - Windows Forms界面
   - 用户交互

### 依赖关系
```
App → Services → Core
              → Communication → Core, Base
              → DataAccess → Core, Base
              → Base
```

### 开发环境要求
- Visual Studio 2019 或更高版本
- .NET Framework 4.8
- SQLite 3.x
- Windows 7/10 x64

### 快速开始
1. 克隆仓库
2. 打开 `src/ScrewRunout.sln`
3. 还原NuGet包
4. 生成解决方案
5. 运行 `ScrewRunout.App.WinForms`
```

**✓ 验证标准：**
- README.md包含清晰的项目结构说明
- 依赖关系图准确
- 开发环境要求明确

---

### ✅ 任务7：生成解决方案并验证

#### 📝 操作步骤

**7.1 清理解决方案**
```
在Visual Studio中：
生成 → 清理解决方案
```

**7.2 还原NuGet包**
```
右键解决方案 → 还原NuGet包
等待完成
```

**7.3 重新生成解决方案**
```
生成 → 重新生成解决方案

观察输出窗口：
- 6个项目依次编译
- 无错误
- 警告（如有）应该只是空项目警告
```

**7.4 检查输出目录**
```
检查以下目录：
- src\ScrewRunout.App.WinForms\bin\Debug\
  应包含：
  ✓ ScrewRunout.App.WinForms.exe
  ✓ ScrewRunout.Core.dll
  ✓ ScrewRunout.Base.dll
  ✓ ScrewRunout.Communication.dll
  ✓ ScrewRunout.DataAccess.dll
  ✓ ScrewRunout.Services.dll
  ✓ System.Data.SQLite.dll（NuGet包）
  ✓ Newtonsoft.Json.dll
```

**✓ 验证标准：**
- ✅ 生成成功（0个错误）
- ✅ 所有DLL都输出到App的bin目录
- ✅ NuGet包依赖正确复制
- ✅ 可以运行App.WinForms（虽然只有空窗体）

**⚠️ 常见问题排查：**

| 问题 | 原因 | 解决方法 |
|------|------|----------|
| 找不到System.Data.SQLite | NuGet包未还原 | 右键解决方案→还原NuGet包 |
| 循环依赖错误 | 项目引用错误 | 检查依赖关系，移除错误引用 |
| 编译顺序错误 | 项目依赖未配置 | 重新配置项目引用 |
| 找不到某个DLL | 依赖传递失败 | 清理后重新生成 |

---

### ✅ 任务8：创建初始提交

#### 📝 操作步骤

**8.1 查看当前状态**
```
git status

应该看到：
- src/目录下的所有.sln、.csproj文件
- 各项目的Properties/目录
- .gitignore文件
- README.md更新
```

**8.2 添加并提交**
```
git add .
git commit -m "Phase 0: Project structure complete

- Created 6 projects with proper dependencies
- Added NuGet packages (SQLite, Json.NET)
- Configured folder structure
- Updated README.md
- All projects build successfully"
```

**8.3 创建阶段标签（可选）**
```
git tag -a "phase0-complete" -m "Phase 0: Project structure setup complete"
```

**✓ 验证标准：**
- 提交成功
- `git log`显示详细的提交信息
- 可以随时回滚到此状态

---

## 🎯 阶段0完成检查清单

在继续下一阶段前，请确认以下所有项：

### 项目结构
- [ ] 6个项目全部创建
- [ ] 所有项目都是.NET Framework 4.8
- [ ] 文件夹结构清晰

### 依赖关系
- [ ] App → Services → Core/Communication/DataAccess/Base
- [ ] Communication → Core, Base
- [ ] DataAccess → Core, Base
- [ ] Core 无外部项目依赖
- [ ] Base 无外部项目依赖
- [ ] 无循环依赖

### NuGet包
- [ ] System.Data.SQLite 已安装到DataAccess
- [ ] Newtonsoft.Json 已安装到Base
- [ ] （可选）EPPlus 已安装到DataAccess

### 编译验证
- [ ] 清理解决方案成功
- [ ] 重

```plaintext
在Visual Studio中：
1. 文件 → 新建 → 项目
2. 选择"空白解决方案"
3. 名称：ScrewRunout
4. 位置：D:\偏摆度\RunoutInspection\src
5. 创建
```

```plaintext
1. 右键解决方案 → 添加 → 新建项目
2. 选择"类库 (.NET Framework)"
3. 名称：ScrewRunout.Core
4. 位置：D:\偏摆度\RunoutInspection\src
5. 框架：.NET Framework 4.8
6. 创建后删除默认的Class1.cs
```

```plaintext
重复1.2步骤
名称：ScrewRunout.Base
框架：.NET Framework 4.8
```

```plaintext
重复1.2步骤
名称：ScrewRunout.Communication
框架：.NET Framework 4.8
```

```plaintext
重复1.2步骤
名称：ScrewRunout.DataAccess
框架：.NET Framework 4.8
```

```plaintext
重复1.2步骤
名称：ScrewRunout.Services
框架：.NET Framework 4.8
```

```plaintext
1. 右键解决方案 → 添加 → 新建项目
2. 选择"Windows窗体应用(.NET Framework)"
3. 名称：ScrewRunout.App.WinForms
4. 位置：D:\偏摆度\RunoutInspection\src
5. 框架：.NET Framework 4.8
6. 创建
```

```plaintext
1. 右键"ScrewRunout.App.WinForms" → 添加 → 引用
2. 项目 → 勾选以下项目：
   ✓ ScrewRunout.Services
   ✓ ScrewRunout.Core
   ✓ ScrewRunout.Base
3. 确定
```

```plaintext
右键"ScrewRunout.Services" → 添加 → 引用
勾选：
   ✓ ScrewRunout.Core
   ✓ ScrewRunout.Communication
   ✓ ScrewRunout.DataAccess
   ✓ ScrewRunout.Base
```

```plaintext
右键"ScrewRunout.Communication" → 添加 → 引用
勾选：
   ✓ ScrewRunout.Core
   ✓ ScrewRunout.Base
```

```plaintext
右键"ScrewRunout.DataAccess" → 添加 → 引用
勾选：
   ✓ ScrewRunout.Core
   ✓ ScrewRunout.Base
```

```plaintext
检查：
- ScrewRunout.Core：引用中只有System相关
- ScrewRunout.Base：引用中只有System相关
```

```plaintext
App.WinForms
    ↓
Services ─┬→ Communication → Core, Base
          ├→ DataAccess → Core, Base
          └→ Core, Base

Core ← 无依赖
Base ← 无依赖
```

```plaintext
1. 右键"ScrewRunout.DataAccess" → 管理NuGet程序包
2. 浏览 → 搜索"System.Data.SQLite"
3. 选择"System.Data.SQLite" (by SQLite Development Team)
4. 版本：选择最新稳定版（推荐1.0.118或更高）
5. 安装
6. 接受许可协议
```

```plaintext
搜索"Microsoft.Data.Sqlite"
版本：7.0或更高
```

```plaintext
1. 右键"ScrewRunout.Base" → 管理NuGet程序包
2. 搜索"Newtonsoft.Json"
3. 版本：13.0.3或更高
4. 安装
```

```plaintext
搜索"EPPlus"
版本：6.2或更高
⚠️ 注意：EPPlus 5.0+为商业授权，需检查许可
如果有问题，后期可改用NPOI（开源）
```

```plaintext
搜索"System.Threading.Tasks.Extensions"
版本：4.5.4
（.NET Framework 4.8通常已包含，可选）
```

```plaintext
右键"ScrewRunout.Core" → 添加 → 新建文件夹

创建以下文件夹：
📁 Entities      - 实体类
📁 Interfaces    - 接口定义
📁 Enums         - 枚举类型
📁 Models        - 数据传输对象（DTO，如果需要）
```

```plaintext
📁 Logging       - 日志实现
📁 Configuration - 配置管理
📁 Utils         - 工具类
📁 Events        - 事件定义（可选）
```

```plaintext
📁 Modbus        - Modbus协议实现
📁 Converters    - 数据转换器
📁 Constants     - 常量定义（数据编号等）
```

```plaintext
📁 Repositories  - Repository实现
📁 Migrations    - 数据库迁移脚本
📁 Initializers  - 数据库初始化
```

```plaintext
📁 Measurement   - 测量服务
📁 Configuration - 配置服务
📁 Diagnostics   - 诊断服务
📁 StateMachines - 状态机（可选）
```

```plaintext
📁 Forms         - 窗体文件
📁 UserControls  - 用户控件
📁 Utils         - UI工具类
📁 Resources     - 资源文件（图标、图片）
```

```plaintext
如果已有.git目录：
- 跳过此步骤

如果没有：
1. 打开Git Bash或命令提示符
2. cd D:\偏摆度\RunoutInspection
3. git init
4. git config user.name "你的名字"
5. git config user.email "你的邮箱"
```

```plaintext
在D:\偏摆度\RunoutInspection\根目录创建.gitignore文件

包含以下内容（Visual Studio标准）：
```

```plaintext
## Visual Studio临时文件
*.suo
*.user
*.userosscache
*.sln.docstates

## 构建结果
[Dd]ebug/
[Rr]elease/
[Bb]in/
[Oo]bj/
packages/
.vs/

## NuGet包
*.nupkg
**/packages/*
!**/packages/build/

## 测试结果
[Tt]est[Rr]esult*/
[Bb]uild[Ll]og.*

## SQLite数据库（开发用）
*.db
*.db-journal
*.db-wal
*.db-shm

## 日志文件
Logs/
*.log

## 用户配置
appsettings.local.json
config.local.json

## ReSharper
_ReSharper*/
*.[Rr]e[Ss]harper

## Cursor
.cursor/
```

```plaintext
在根目录创建.gitattributes

内容：
* text=auto
*.cs text diff=csharp
*.sln text eol=crlf
*.csproj text eol=crlf
```

```plaintext
1. git status                    # 查看状态
2. git add .                     # 添加所有文件
3. git commit -m "Initial project structure - 6 projects with dependencies"
4. git branch                    # 验证分支（应该在master/main上）
```

```markdown
在现有README.md中添加"项目结构"章节：

## 项目结构

### 解决方案组成
本项目采用分层架构，包含6个子项目：

1. **ScrewRunout.Core** - 核心层
   - 实体类、接口定义、枚举
   - 无外部依赖

2. **ScrewRunout.Base** - 基础工具层
   - 日志、配置、工具类
   - 无业务依赖

3. **ScrewRunout.Communication** - 通信层
   - ModbusTCP协议实现
   - OW-EN2/MT1设备驱动

4. **ScrewRunout.DataAccess** - 数据访问层
   - SQLite数据库操作
   - Repository模式实现

5. **ScrewRunout.Services** - 业务服务层
   - 测量流程管理
   - 业务逻辑封装

6. **ScrewRunout.App.WinForms** - UI应用层
   - Windows Forms界面
   - 用户交互

### 依赖关系
```

```plaintext

### 开发环境要求
- Visual Studio 2019 或更高版本
- .NET Framework 4.8
- SQLite 3.x
- Windows 7/10 x64

### 快速开始
1. 克隆仓库
2. 打开 `src/ScrewRunout.sln`
3. 还原NuGet包
4. 生成解决方案
5. 运行 `ScrewRunout.App.WinForms`
```

```plaintext
在Visual Studio中：
生成 → 清理解决方案
```

```plaintext
右键解决方案 → 还原NuGet包
等待完成
```

```plaintext
生成 → 重新生成解决方案

观察输出窗口：
- 6个项目依次编译
- 无错误
- 警告（如有）应该只是空项目警告
```

```plaintext
检查以下目录：
- src\ScrewRunout.App.WinForms\bin\Debug\
  应包含：
  ✓ ScrewRunout.App.WinForms.exe
  ✓ ScrewRunout.Core.dll
  ✓ ScrewRunout.Base.dll
  ✓ ScrewRunout.Communication.dll
  ✓ ScrewRunout.DataAccess.dll
  ✓ ScrewRunout.Services.dll
  ✓ System.Data.SQLite.dll（NuGet包）
  ✓ Newtonsoft.Json.dll
```

```plaintext
git status

应该看到：
- src/目录下的所有.sln、.csproj文件
- 各项目的Properties/目录
- .gitignore文件
- README.md更新
```

```plaintext
git add .
git commit -m "Phase 0: Project structure complete

- Created 6 projects with proper dependencies
- Added NuGet packages (SQLite, Json.NET)
- Configured folder structure
- Updated README.md
- All projects build successfully"
```

```plaintext
git tag -a "phase0-complete" -m "Phase 0: Project structure setup complete"
```

---

**User**

为什么要创建6个项目，查看当前项目，我已经创建了一个.NET Framework4.8 winforms应用窗体项目，这个上位机不能在当前项目中去实施吗

---

**Cursor**

[模式: 研究], [AI模型: 未知]

**观察目标：** 项目架构选择的合理性

**当前已知：**
- ✅ 您已创建了一个.NET Framework 4.8 WinForms项目
- ✅ 这是一个偏摆度检测上位机（功能相对聚焦）
- ✅ Project Rules中强调了分层架构

**提问澄清：**

您提出了一个**非常关键且合理**的问题！让我分析两种方案：

---

## 方案对比分析

### 方案A：单项目实施（使用您当前的项目）

### ✅ 方案A：单项目方案（推荐用于快速开发）

**结构建议：**
```
RunoutInspection/
├─ Core/                    // 文件夹（代替独立项目）
│  ├─ Entities/             // 实体类
│  ├─ Enums/                // 枚举
│  └─ Interfaces/           // 接口
├─ Communication/           // 通信模块
│  ├─ ModbusTcpClient.cs
│  ├─ OW_EN2_MT1_Client.cs
│  └─ DataConverter.cs
├─ DataAccess/              // 数据访问
│  ├─ Repositories/
│  └─ DbInitializer.cs
├─ Services/                // 业务服务
│  ├─ RunoutMeasurementService.cs
│  ├─ BitSpecService.cs
│  └─ SystemConfigService.cs
├─ Utils/                   // 工具类
│  ├─ Logger.cs
│  └─ ConfigManager.cs
└─ Forms/                   // 窗体
   ├─ FormMain.cs
   ├─ FormHistory.cs
   └─ FormSettings.cs
```

**优点：**
- ✅ **开发速度快**：无需管理项目间依赖
- ✅ **部署简单**：只有一个exe文件
- ✅ **编译快**：不需要多项目编译
- ✅ **调试方便**：所有代码在一个项目中
- ✅ **适合小团队**：1-2人开发完全够用
- ✅ **符合当前状态**：利用现有项目，无需重构

**缺点：**
- ⚠️ 职责分离靠自律（需要严格遵守文件夹结构）
- ⚠️ 单元测试稍麻烦（但可以用测试项目）
- ⚠️ 后期如需拆分会有一定成本

**适用场景：**
- 项目周期紧（20-25天） ✅
- 功能范围明确（偏摆度检测） ✅
- 团队规模小（1-3人） ✅
- 一次性交付项目 ✅

---

### 🔧 方案B：多项目方案（我之前建议的）

**优点：**
- ✅ **职责清晰**：物理隔离保证分层
- ✅ **可测试性强**：每层可独立测试
- ✅ **可复用性好**：Communication层可用于其他项目
- ✅ **符合规范**：完全符合Project Rules
- ✅ **易于维护**：大型项目更易管理

**缺点：**
- ⚠️ **开发效率低**：需要管理6个项目
- ⚠️ **编译时间长**：依次编译多个项目
- ⚠️ **部署复杂**：多个DLL需要一起打包
- ⚠️ **过度设计**：对小项目来说架构过重
- ⚠️ **学习成本**：团队需要理解分层架构

**适用场景：**
- 项目规模大（>10万行代码）
- 需要多人协作（>5人）
- 长期演进维护（>2年）
- 需要模块复用

---

## 💡 我的建议

### 针对您的项目，我建议：**采用方案A（单项目方案）**

**理由：**

1. **项目规模合适**
   - 核心功能有限：通信+测量+存储+UI
   - 预计代码量：5000-8000行
   - 开发周期：20-25天

2. **团队规模小**
   - 可能是1-2人开发
   - 多项目架构的优势发挥不出来

3. **已有项目基础**
   - 您已创建了WinForms项目
   - 避免推倒重来的成本

4. **交付目标明确**
   - 工业现场应用，稳定性优先
   - 单exe部署更简单可靠

---

## 📋 单项目实施方案（修正版）

### 第一步：调整当前项目结构

**在RunoutInspection项目中创建文件夹：**

```
RunoutInspection/
├─ Core/                           [右键项目→添加→新建文件夹]
│  ├─ Entities/                    - 实体类
│  ├─ Enums/                       - 枚举
│  └─ Interfaces/                  - 接口
├─ Communication/                  
│  ├─ Modbus/                      - Modbus协议
│  ├─ Converters/                  - 数据转换
│  └─ Constants/                   - 数据编号常量
├─ DataAccess/
│  ├─ Repositories/                - Repository实现
│  └─ Initializers/                - 数据库初始化
├─ Services/
│  ├─ Measurement/                 - 测量服务
│  └─ Configuration/               - 配置服务
├─ Utils/
│  ├─ Logging/                     - 日志
│  └─ Config/                      - 配置管理
├─ Forms/                          - 窗体
└─ UserControls/                   - 用户控件（可选）
```

### 第二步：安装NuGet包

```
右键项目→管理NuGet程序包

安装：
1. System.Data.SQLite（数据库）
2. Newtonsoft.Json（配置）
3. （可选）EPPlus 或 NPOI（Excel导出）
```

### 第三步：遵守代码规范

**虽然是单项目，但必须遵守分层规则：**

```csharp
// ✅ 正确：UI层调用Services层
// FormMain.cs
private RunoutMeasurementService _measurementService;
private void btnStart_Click(object sender, EventArgs e) 
{
    await _measurementService.StartMeasurementAsync(currentSpec);
}

// ✅ 正确：Services层调用Communication层
// RunoutMeasurementService.cs
private ISensorClient _sensorClient;
public async Task StartMeasurementAsync(ScrewBitSpec spec)
{
    var (peak, valley) = await _sensorClient.ReadPeakValleyAsync(1);
}

// ❌ 错误：UI层直接操作Socket
// FormMain.cs - 禁止这样做！
private TcpClient _tcpClient;  // ❌ UI不应直接持有通信对象
```

**依赖方向规则（即使在单项目中也要遵守）：**
```
Forms → Services → Core
               → Communication → Core
               → DataAccess → Core
               → Utils
```

### 第四步：使用命名空间隔离

```csharp
// Core/Entities/ScrewBitSpec.cs
namespace RunoutInspection.Core.Entities
{
    public class ScrewBitSpec { }
}

// Communication/Modbus/ModbusTcpClient.cs
namespace RunoutInspection.Communication.Modbus
{
    public class ModbusTcpClient { }
}

// Services/Measurement/RunoutMeasurementService.cs
namespace RunoutInspection.Services.Measurement
{
    using RunoutInspection.Core.Entities;
    using RunoutInspection.Core.Interfaces;
    
    public class RunoutMeasurementService { }
}
```

---

## 🎯 最终建议

### 立即行动：

**选择方案A（单项目），按以下步骤操作：**

1. **保留当前项目**（不要删除重建）
2. **按照上面的文件夹结构组织代码**
3. **严格遵守分层规则**（用命名空间和文件夹隔离）
4. **从Core层开始实施**（实体→接口→实现）

### 如果将来需要拆分：

当项目满足以下条件时再考虑拆分成多项目：
- 代码量超过1万行
- 需要复用Communication层到其他项目
- 团队扩大到3人以上
- 需要模块独立测试

**拆分成本不高：**
- 代码已经按文件夹组织好了
- 只需创建新项目，移动文件
- 调整命名空间和引用即可

---

## ❓ 您的决策

请告诉我您的选择：

**A. 采用单项目方案**（我推荐）
- 我会帮您在当前项目基础上规划实施
- 给出详细的文件夹结构和编码规范
- 重点关注代码分层，而非物理分离

**B. 仍然采用多项目方案**
- 我会帮您创建完整的6项目结构
- 适合有长期规划的情况

**C. 混合方案**（折中）
- 保留当前WinForms项目作为UI
- 只拆分出Communication和DataAccess为独立类库
- 适合想要部分隔离但不想太复杂的情况

您倾向于哪种方案？或者有其他想法？

```plaintext
RunoutInspection/
├─ Core/                    // 文件夹（代替独立项目）
│  ├─ Entities/             // 实体类
│  ├─ Enums/                // 枚举
│  └─ Interfaces/           // 接口
├─ Communication/           // 通信模块
│  ├─ ModbusTcpClient.cs
│  ├─ OW_EN2_MT1_Client.cs
│  └─ DataConverter.cs
├─ DataAccess/              // 数据访问
│  ├─ Repositories/
│  └─ DbInitializer.cs
├─ Services/                // 业务服务
│  ├─ RunoutMeasurementService.cs
│  ├─ BitSpecService.cs
│  └─ SystemConfigService.cs
├─ Utils/                   // 工具类
│  ├─ Logger.cs
│  └─ ConfigManager.cs
└─ Forms/                   // 窗体
   ├─ FormMain.cs
   ├─ FormHistory.cs
   └─ FormSettings.cs
```

```plaintext
RunoutInspection/
├─ Core/                           [右键项目→添加→新建文件夹]
│  ├─ Entities/                    - 实体类
│  ├─ Enums/                       - 枚举
│  └─ Interfaces/                  - 接口
├─ Communication/                  
│  ├─ Modbus/                      - Modbus协议
│  ├─ Converters/                  - 数据转换
│  └─ Constants/                   - 数据编号常量
├─ DataAccess/
│  ├─ Repositories/                - Repository实现
│  └─ Initializers/                - 数据库初始化
├─ Services/
│  ├─ Measurement/                 - 测量服务
│  └─ Configuration/               - 配置服务
├─ Utils/
│  ├─ Logging/                     - 日志
│  └─ Config/                      - 配置管理
├─ Forms/                          - 窗体
└─ UserControls/                   - 用户控件（可选）
```

```plaintext
右键项目→管理NuGet程序包

安装：
1. System.Data.SQLite（数据库）
2. Newtonsoft.Json（配置）
3. （可选）EPPlus 或 NPOI（Excel导出）
```

```csharp
// ✅ 正确：UI层调用Services层
// FormMain.cs
private RunoutMeasurementService _measurementService;
private void btnStart_Click(object sender, EventArgs e) 
{
    await _measurementService.StartMeasurementAsync(currentSpec);
}

// ✅ 正确：Services层调用Communication层
// RunoutMeasurementService.cs
private ISensorClient _sensorClient;
public async Task StartMeasurementAsync(ScrewBitSpec spec)
{
    var (peak, valley) = await _sensorClient.ReadPeakValleyAsync(1);
}

// ❌ 错误：UI层直接操作Socket
// FormMain.cs - 禁止这样做！
private TcpClient _tcpClient;  // ❌ UI不应直接持有通信对象
```

```plaintext
Forms → Services → Core
               → Communication → Core
               → DataAccess → Core
               → Utils
```

```csharp
// Core/Entities/ScrewBitSpec.cs
namespace RunoutInspection.Core.Entities
{
    public class ScrewBitSpec { }
}

// Communication/Modbus/ModbusTcpClient.cs
namespace RunoutInspection.Communication.Modbus
{
    public class ModbusTcpClient { }
}

// Services/Measurement/RunoutMeasurementService.cs
namespace RunoutInspection.Services.Measurement
{
    using RunoutInspection.Core.Entities;
    using RunoutInspection.Core.Interfaces;
    
    public class RunoutMeasurementService { }
}
```

---

**User**

选择方案A，给出详细的实施方案，不输出代码

---

**Cursor**

[模式: 计划], [AI模型: 未知]

# 螺丝偏摆度检测系统 - 单项目实施方案（方案A）

---

## 📋 方案概述

**项目名称：** RunoutInspection（保持现有）  
**架构模式：** 单项目 + 文件夹分层 + 命名空间隔离  
**开发框架：** .NET Framework 4.8 WinForms  
**预计工期：** 15-20个工作日  
**团队规模：** 1-2人  

**核心理念：**
> 虽然是单项目，但必须严格遵守分层架构原则。  
> 通过文件夹结构、命名空间、编码规范来保证代码质量，  
> 而不是依赖物理项目隔离。

---

## 一、项目结构设计

### 1.1 完整文件夹层次结构

```
RunoutInspection/
│
├─ Core/                              【核心层：实体、接口、枚举】
│  ├─ Entities/                       - 实体类（业务对象）
│  │  ├─ ScrewBitSpec.cs             - 批头规格
│  │  ├─ RunoutMeasurement.cs        - 测量记录
│  │  ├─ DeviceConfig.cs             - 设备配置
│  │  ├─ SensorStatus.cs             - 传感器状态
│  │  └─ DiagnosticsReport.cs        - 诊断报告
│  │
│  ├─ Interfaces/                     - 接口定义
│  │  ├─ ISensorClient.cs            - 传感器通信接口
│  │  ├─ IMeasurementRepository.cs   - 测量记录仓储接口
│  │  ├─ IBitSpecRepository.cs       - 批头规格仓储接口
│  │  ├─ IConfigRepository.cs        - 配置仓储接口
│  │  └─ ILogger.cs                  - 日志接口
│  │
│  └─ Enums/                          - 枚举类型
│     ├─ MeasurementResult.cs        - 测量结果（OK/NG/Error）
│     ├─ MeasurementState.cs         - 测量状态（Idle/Preparing/Measuring/Completed/Aborted）
│     ├─ ControlOutputState.cs       - 控制输出状态（AllOff/HighOn/GoOn...）
│     ├─ DetectionMode.cs            - 检测模式（Standard/Peak/Valley/PeakToPeak）
│     ├─ ResponseTime.cs             - 响应时间
│     └─ ErrorFlag.cs                - 错误标志
│
├─ Communication/                     【通信层：ModbusTCP与设备通信】
│  ├─ Modbus/                         - Modbus协议实现
│  │  ├─ ModbusTcpClient.cs          - 底层TCP通信与协议封装
│  │  ├─ ModbusException.cs          - Modbus异常类
│  │  └─ MbapHeader.cs               - MBAP报文头封装（可选）
│  │
│  ├─ Devices/                        - 设备客户端实现
│  │  └─ OW_EN2_MT1_Client.cs        - OW-EN2/MT1设备客户端（实现ISensorClient）
│  │
│  ├─ Converters/                     - 数据转换器
│  │  ├─ DataConverter.cs            - 寄存器↔数值转换
│  │  └─ ErrorStatusParser.cs        - 错误状态解析
│  │
│  └─ Constants/                      - 常量定义
│     ├─ MT1DataNumbers.cs           - MT1数据编号常量
│     ├─ ModbusFunctionCodes.cs      - Modbus功能码
│     └─ RegisterAddresses.cs        - 寄存器地址计算辅助
│
├─ DataAccess/                        【数据访问层：SQLite持久化】
│  ├─ Repositories/                   - Repository实现
│  │  ├─ SqliteMeasurementRepository.cs  - 测量记录Repository
│  │  ├─ SqliteBitSpecRepository.cs      - 批头规格Repository
│  │  └─ SqliteConfigRepository.cs       - 配置Repository
│  │
│  ├─ Initializers/                   - 数据库初始化
│  │  ├─ DbInitializer.cs            - 数据库创建与初始化
│  │  └─ DbMigrator.cs               - 数据库版本迁移（可选）
│  │
│  └─ Sql/                            - SQL脚本文件
│     ├─ CreateTables.sql            - 建表脚本
│     └─ InitialData.sql             - 初始数据脚本
│
├─ Services/                          【业务服务层：业务逻辑封装】
│  ├─ Measurement/                    - 测量相关服务
│  │  ├─ RunoutMeasurementService.cs - 测量流程管理（状态机）
│  │  └─ MeasurementStateMachine.cs  - 状态机实现（可选独立）
│  │
│  ├─ Configuration/                  - 配置相关服务
│  │  ├─ BitSpecService.cs           - 批头规格服务
│  │  └─ SystemConfigService.cs      - 系统配置服务
│  │
│  └─ Diagnostics/                    - 诊断相关服务
│     └─ DeviceDiagnosticsService.cs - 设备诊断服务
│
├─ Utils/                             【工具类层：通用工具】
│  ├─ Logging/                        - 日志实现
│  │  ├─ FileLogger.cs               - 文件日志实现
│  │  └─ LogLevel.cs                 - 日志级别枚举
│  │
│  ├─ Configuration/                  - 配置管理
│  │  ├─ ConfigManager.cs            - JSON配置管理
│  │  └─ AppSettings.cs              - 配置类定义
│  │
│  ├─ Retry/                          - 重试机制
│  │  └─ RetryHelper.cs              - 异步重试辅助类
│  │
│  └─ Extensions/                     - 扩展方法
│     ├─ DateTimeExtensions.cs       - DateTime扩展
│     └─ StringExtensions.cs         - String扩展
│
├─ Forms/                             【UI层：窗体】
│  ├─ FormMain.cs                    - 主界面（实时测量）
│  ├─ FormMain.Designer.cs
│  ├─ FormMain.resx
│  │
│  ├─ FormHistory.cs                 - 历史查询界面
│  ├─ FormHistory.Designer.cs
│  ├─ FormHistory.resx
│  │
│  ├─ FormBitSpecManagement.cs      - 批头规格管理界面
│  ├─ FormBitSpecManagement.Designer.cs
│  ├─ FormBitSpecManagement.resx
│  │
│  ├─ FormSettings.cs                - 系统设置界面
│  ├─ FormSettings.Designer.cs
│  ├─ FormSettings.resx
│  │
│  ├─ FormDiagnostics.cs            - 设备诊断界面
│  ├─ FormDiagnostics.Designer.cs
│  └─ FormDiagnostics.resx
│
├─ UserControls/                      【可选：自定义用户控件】
│  ├─ RealTimeChart.cs               - 实时曲线图控件
│  └─ StatusIndicator.cs             - 状态指示灯控件
│
├─ Resources/                         【资源文件】
│  ├─ Icons/                          - 图标
│  ├─ Images/                         - 图片
│  └─ Fonts/                          - 字体（可选）
│
├─ App.config                         - 应用配置文件
├─ appsettings.json                   - JSON配置文件（需手动添加）
├─ Form1.cs                           - 【待删除：初始窗体】
├─ Form1.Designer.cs                  - 【待删除】
├─ Program.cs                         - 程序入口
└─ Properties/                        - 项目属性
   ├─ AssemblyInfo.cs
   ├─ Resources.resx
   ├─ Resources.Designer.cs
   ├─ Settings.settings
   └─ Settings.Designer.cs
```

### 1.2 命名空间规范

**命名空间必须与文件夹路径一致：**

| 文件路径 | 命名空间 |
|---------|---------|
| `Core/Entities/ScrewBitSpec.cs` | `RunoutInspection.Core.Entities` |
| `Communication/Modbus/ModbusTcpClient.cs` | `RunoutInspection.Communication.Modbus` |
| `DataAccess/Repositories/SqliteMeasurementRepository.cs` | `RunoutInspection.DataAccess.Repositories` |
| `Services/Measurement/RunoutMeasurementService.cs` | `RunoutInspection.Services.Measurement` |
| `Utils/Logging/FileLogger.cs` | `RunoutInspection.Utils.Logging` |
| `Forms/FormMain.cs` | `RunoutInspection.Forms` |

**命名空间使用规则：**
```
基础命名空间: RunoutInspection
层级命名空间: RunoutInspection.{Layer}.{SubFolder}

示例：
- RunoutInspection.Core.Entities
- RunoutInspection.Core.Interfaces
- RunoutInspection.Communication.Devices
- RunoutInspection.Services.Measurement
```

---

## 二、依赖关系规则（严格遵守）

### 2.1 分层依赖方向

**虽然在单项目中，但必须通过命名空间using语句控制依赖：**

```
Forms 层可以引用：
  ✓ Services.*
  ✓ Core.Entities
  ✓ Core.Enums
  ✓ Utils.*
  ✗ Communication.*（禁止）
  ✗ DataAccess.*（禁止）

Services 层可以引用：
  ✓ Core.*
  ✓ Communication.*（通过接口）
  ✓ DataAccess.*（通过接口）
  ✓ Utils.*
  ✗ Forms.*（禁止）

Communication 层可以引用：
  ✓ Core.Interfaces
  ✓ Core.Enums
  ✓ Core.Entities
  ✓ Utils.Logging
  ✗ Services.*（禁止）
  ✗ DataAccess.*（禁止）
  ✗ Forms.*（禁止）

DataAccess 层可以引用：
  ✓ Core.*
  ✓ Utils.Logging
  ✓ Utils.Configuration
  ✗ Services.*（禁止）
  ✗ Communication.*（禁止）
  ✗ Forms.*（禁止）

Core 层：
  ✗ 不引用任何其他层（只引用System.*）
```

### 2.2 依赖检查清单

**代码审查时必须检查的项：**

- [ ] Forms中没有直接new TcpClient、Socket等通信对象
- [ ] Forms中没有直接执行SQL语句
- [ ] Services中没有直接操作WinForms控件（Label、TextBox等）
- [ ] Communication中没有引用Services或Forms
- [ ] DataAccess中没有引用Communication或Services
- [ ] Core中没有引用任何业务层

---

## 三、NuGet包管理

### 3.1 必需的NuGet包

**立即安装（项目初期）：**

| 包名 | 版本 | 用途 | 安装命令 |
|------|------|------|----------|
| **System.Data.SQLite** | 1.0.118+ | SQLite数据库 | 右键项目→管理NuGet包→搜索安装 |
| **Newtonsoft.Json** | 13.0.3+ | JSON配置文件 | 同上 |

**可选安装（后期需要时）：**

| 包名 | 版本 | 用途 |
|------|------|------|
| EPPlus | 6.2+ | Excel导出（商业授权） |
| NPOI | 2.6+ | Excel导出（开源替代） |
| ZedGraph | 5.1.7 | 实时曲线图 |

### 3.2 包配置位置

安装后会生成：
- `packages.config`（旧版NuGet格式）
- 或直接写入`.csproj`（PackageReference格式）

验证安装成功：
- 引用节点下出现对应的dll
- 能够在代码中using相关命名空间

---

## 四、开发阶段划分（15-20天）

### 阶段0：项目准备与清理（半天）

**任务清单：**

1. **清理初始文件**
   - [ ] 删除Form1.cs、Form1.Designer.cs
   - [ ] 修改Program.cs中的启动窗体引用（先注释掉）
   
2. **创建文件夹结构**
   - [ ] 按照上面的结构创建所有文件夹
   - [ ] 验证文件夹层次正确
   
3. **安装NuGet包**
   - [ ] System.Data.SQLite
   - [ ] Newtonsoft.Json
   
4. **创建配置文件**
   - [ ] 添加appsettings.json到项目根目录
   - [ ] 设置"复制到输出目录"为"如果较新则复制"
   
5. **配置Git忽略**
   - [ ] 更新.gitignore（忽略bin/obj/packages等）
   - [ ] 提交初始结构

**验证标准：**
- 文件夹结构完整
- NuGet包安装成功
- 项目能编译（虽然是空的）

---

### 阶段1：Core层实现（1-1.5天）

**目标：** 定义所有实体、接口、枚举，为整个系统打好基础。

#### 1.1 创建枚举（0.5天）

**文件清单：**
- `Core/Enums/MeasurementResult.cs`
- `Core/Enums/MeasurementState.cs`
- `Core/Enums/ControlOutputState.cs`
- `Core/Enums/DetectionMode.cs`
- `Core/Enums/ResponseTime.cs`
- `Core/Enums/ErrorFlag.cs`

**设计要点：**
- 使用有意义的枚举值（不要依赖默认0/1/2）
- 添加Description特性便于UI显示
- 考虑与MT1设备数值的映射关系

**示例结构（不含代码）：**
```
MeasurementResult枚举：
- OK = 0
- NG = 1
- Error = 2

ControlOutputState枚举：
- AllOff = 0
- HighOn = 1
- GoOn = 2
- LowOn = 4
- ErrorOn = 5
- HhOn = 8
- LlOn = 16
（与MT1输出状态编码对应）
```

#### 1.2 创建实体类（0.5天）

**文件清单：**
- `Core/Entities/ScrewBitSpec.cs`
- `Core/Entities/RunoutMeasurement.cs`
- `Core/Entities/DeviceConfig.cs`
- `Core/Entities/SensorStatus.cs`
- `Core/Entities/DiagnosticsReport.cs`

**设计要点：**

**ScrewBitSpec（批头规格）：**
- 属性：Id, Name, RunoutMin, RunoutMax, Description, IsActive, CreatedTime, UpdatedTime
- 验证逻辑：RunoutMax > RunoutMin > 0
- 实现ICloneable（可选）

**RunoutMeasurement（测量记录）：**
- 属性：Id, MeasureTime, BitSpecId, BitSpecName, PeakValue, ValleyValue, RunoutValue, RunoutMin, RunoutMax, Result, Mt1OutputState, ErrorStatus, OperatorName, WorkstationId, Remark
- 记录快照原则：规格名称、允差也存储（防止规格被修改）

**DeviceConfig（设备配置）：**
- 网络配置：IP, Port, UnitId, DeviceAddress
- 通信配置：Timeout, RetryCount, RetryDelay
- 测量配置：MeasurementWindow, SamplingInterval

**SensorStatus（传感器状态）：**
- 连接状态、当前值、错误状态、输出状态
- 用于实时监控

**DiagnosticsReport（诊断报告）：**
- 诊断时间、诊断项目列表、错误列表、建议
- 用于设备诊断界面

#### 1.3 创建接口（0.5天）

**文件清单：**
- `Core/Interfaces/ISensorClient.cs`
- `Core/Interfaces/IMeasurementRepository.cs`
- `Core/Interfaces/IBitSpecRepository.cs`
- `Core/Interfaces/IConfigRepository.cs`
- `Core/Interfaces/ILogger.cs`

**ISensorClient关键方法：**
```
连接管理：
- ConnectAsync(ip, port, ct)
- DisconnectAsync()
- IsConnected属性

系统级读取：
- GetConnectedDeviceCountAsync()
- GetModuleErrorStatusAsync()

MT1测量值读取：
- ReadPVAsync(deviceAddr)
- ReadPeakValueAsync(deviceAddr)
- ReadValleyValueAsync(deviceAddr)
- ReadPeakValleyAsync(deviceAddr) - 一次读取峰谷值

MT1状态读取：
- ReadOutputStateAsync(deviceAddr)
- ReadErrorStatusAsync(deviceAddr)

MT1控制：
- SetDetectionModeAsync(deviceAddr, mode)
- ClearErrorAsync(deviceAddr)
- TriggerResetAsync(deviceAddr)
- TriggerZeroDriftAsync(deviceAddr)
```

**IMeasurementRepository关键方法：**
```
- AddAsync(measurement)
- QueryAsync(startTime, endTime, bitSpecId, result, pageIndex, pageSize)
- GetCountAsync(条件筛选)
- GetByIdAsync(id)
- GetLatestAsync(count)
```

**IBitSpecRepository关键方法：**
```
- AddAsync(spec)
- UpdateAsync(spec)
- DeleteAsync(id)
- GetByIdAsync(id)
- GetAllAsync()
- GetActiveAsync()
- IsNameExistsAsync(name, excludeId)
```

**验证标准：**
- 所有实体类编译通过
- 所有接口定义清晰
- 枚举值与业务需求匹配
- 添加了完整的XML文档注释

---

### 阶段2：Utils层实现（1天）

**目标：** 实现日志、配置、重试等通用工具，为其他层提供基础设施。

#### 2.1 日志实现（0.5天）

**文件：** `Utils/Logging/FileLogger.cs`

**功能要求：**
- 实现ILogger接口
- 日志分文件（按日期：Log_20250119.txt）
- 日志级别：Debug/Info/Warning/Error
- 线程安全写入（使用lock或SemaphoreSlim）
- 格式：`[2025-01-19 14:23:15.123] [INFO] 消息内容`
- 异常时包含堆栈跟踪
- 自动创建日志目录
- 可选：异步写入队列（提高性能）

**配置参数：**
- LogDirectory: 日志目录路径
- MinLevel: 最小日志级别
- MaxFileDays: 日志保留天数（自动清理）

#### 2.2 配置管理（0.3天）

**文件：** `Utils/Configuration/ConfigManager.cs`

**功能要求：**
- 读写appsettings.json
- 强类型配置对象（AppSettings类）
- 配置变更保存
- 默认值处理

**AppSettings类结构：**
```
AppSettings
├─ Device: DeviceSettings
│  ├─ IP
│  ├─ Port
│  ├─ UnitId
│  └─ ...
├─ Measurement: MeasurementSettings
│  ├─ Window
│  └─ SamplingInterval
├─ Database: DatabaseSettings
│  └─ Path
└─ Logging: LoggingSettings
   ├─ Level
   └─ Directory
```

#### 2.3 重试辅助（0.2天）

**文件：** `Utils/Retry/RetryHelper.cs`

**功能要求：**
- 异步重试方法：`ExecuteWithRetryAsync<T>`
- 参数：action, retryCount, delayMs
- 可选：shouldRetry委托（判断是否应该重试）
- 记录重试日志

**使用场景：**
- 网络连接重试
- Modbus读写重试
- 数据库操作重试

**验证标准：**
- 日志能正常写入文件
- 配置能正确读写JSON
- 重试逻辑按预期工作
- 单元测试通过

---

### 阶段3：DataAccess层实现（2天）

**目标：** 实现SQLite数据库操作，包含建表、初始化、CRUD。

#### 3.1 数据库设计（0.5天）

**SQL脚本文件：** `DataAccess/Sql/CreateTables.sql`

**表设计：**

**ScrewBitSpecs表：**
```
字段：
- Id: INTEGER PRIMARY KEY AUTOINCREMENT
- Name: TEXT NOT NULL UNIQUE
- RunoutMin: REAL NOT NULL
- RunoutMax: REAL NOT NULL
- Description: TEXT
- IsActive: INTEGER NOT NULL DEFAULT 1
- CreatedTime: TEXT NOT NULL
- UpdatedTime: TEXT NOT NULL

索引：
- idx_bitspecs_name ON Name
- idx_bitspecs_active ON IsActive
```

**RunoutMeasurements表：**
```
字段：
- Id: INTEGER PRIMARY KEY AUTOINCREMENT
- MeasureTime: TEXT NOT NULL（ISO 8601格式）
- BitSpecId: INTEGER NOT NULL
- BitSpecName: TEXT NOT NULL
- PeakValue: REAL NOT NULL
- ValleyValue: REAL NOT NULL
- RunoutValue: REAL NOT NULL
- RunoutMin: REAL NOT NULL
- RunoutMax: REAL NOT NULL
- Result: INTEGER NOT NULL（0=OK, 1=NG, 2=Error）
- Mt1OutputState: INTEGER
- ErrorStatus: INTEGER
- OperatorName: TEXT
- WorkstationId: TEXT
- Remark: TEXT
- FOREIGN KEY(BitSpecId) REFERENCES ScrewBitSpecs(Id)

索引：
- idx_measurements_time ON MeasureTime
- idx_measurements_spec ON BitSpecId
- idx_measurements_result ON Result
- 复合索引: (MeasureTime, BitSpecId)
```

**SystemConfig表：**
```
字段：
- Key: TEXT PRIMARY KEY
- Value: TEXT NOT NULL
- UpdatedTime: TEXT NOT NULL

用途：Key-Value存储系统配置
```

#### 3.2 数据库初始化（0.5天）

**文件：** `DataAccess/Initializers/DbInitializer.cs`

**功能要求：**
- `InitializeDatabaseAsync(dbPath)`方法
- 检查数据库文件是否存在
- 如不存在，创建并执行建表SQL
- 插入初始数据（默认规格、默认配置）
- 验证表结构
- 返回初始化结果

**初始数据：**
- 默认批头规格："默认规格", 0.0~0.5mm
- 系统配置：IP、端口、日志级别等

#### 3.3 Repository实现（1天）

**SqliteMeasurementRepository（0.4天）：**

**文件：** `DataAccess/Repositories/SqliteMeasurementRepository.cs`

**实现方法：**
- AddAsync: INSERT语句，返回LAST_INSERT_ROWID()
- QueryAsync: 动态WHERE子句构建，支持多条件
  - 时间范围过滤
  - 规格ID过滤
  - 结果（OK/NG）过滤
  - 分页：LIMIT + OFFSET
- GetCountAsync: COUNT(*)查询（同样条件过滤）
- GetByIdAsync: SELECT WHERE Id=?
- GetLatestAsync: ORDER BY MeasureTime DESC LIMIT ?

**关键技术点：**
- 使用参数化查询（防SQL注入）
- DateTime↔TEXT转换（ISO 8601格式）
- 枚举↔整数转换
- 连接字符串管理
- 异常处理与日志

**SqliteBitSpecRepository（0.3天）：**

**文件：** `DataAccess/Repositories/SqliteBitSpecRepository.cs`

**实现方法：**
- AddAsync: INSERT + 名称唯一性验证
- UpdateAsync: UPDATE + 版本检查
- DeleteAsync: 
  - 检查是否有测量记录引用
  - 如有，拒绝删除或软删除（设IsActive=0）
- GetByIdAsync, GetAllAsync, GetActiveAsync: SELECT查询
- IsNameExistsAsync: SELECT COUNT检查重名

**SqliteConfigRepository（0.3天）：**

**文件：** `DataAccess/Repositories/SqliteConfigRepository.cs`

**实现方法：**
- GetValueAsync(key): SELECT Value WHERE Key=?
- SetValueAsync(key, value): INSERT OR REPLACE
- GetDeviceConfigAsync: 读取多个Key组合为DeviceConfig对象
- SaveDeviceConfigAsync: 批量保存多个Key

**验证标准：**
- 数据库文件能正常创建
- 所有CRUD操作正常
- 查询结果正确
- 分页功能正常
- 集成测试通过（真实数据库操作）

---

### 阶段4：Communication层实现（3-4天）⭐核心难点

**目标：** 实现ModbusTCP通信，与OW-EN2/MT1设备交互。

#### 4.1 常量定义（0.5天）

**文件：** `Communication/Constants/MT1DataNumbers.cs`

**定义所有数据编号常量：**
```
公共常量类：MT1DataNumbers
- PV = 1（判断值）
- RV = 3（原始值）
- COMPUTED = 5（运算值）
- PEAK = 7（峰值）
- VALLEY = 9（谷值）
- OUTPUT_STATE = 11（输出状态）
- ERROR_STATUS = 12（错误状态）
- ZERO_DRIFT_EXEC = 28（零点漂移执行）
- CLEAR_ERROR = 32（错误清除）
- DETECTION_MODE = 140（检测模式）
- RESPONSE_TIME = 142（响应时间）
... 更多

OW-EN2模块常量：ModuleDataNumbers
- DEVICE_COUNT = 15
- ERROR_STATUS = 16
- PORT_NUMBER = 23
...

Modbus功能码：FunctionCodes
- READ_HOLDING_REGISTERS = 0x03
- WRITE_SINGLE_REGISTER = 0x06
- WRITE_MULTIPLE_REGISTERS = 0x10
```

**文件：** `Communication/Constants/RegisterAddresses.cs`

**寄存器地址计算辅助：**
```
静态方法：
- CalculateAddress(deviceAddr, dataNumber): 高字节+低字节组合
- ParseAddress(address): 分解为设备地址和数据编号
```

#### 4.2 数据转换器（0.5天）

**文件：** `Communication/Converters/DataConverter.cs`

**功能要求：**
- `RegistersToDouble(ushort reg1, ushort reg2)`: 2个寄存器→double
- `DoubleToRegisters(double value)`: double→(ushort, ushort)
- `SwapBytes(ushort value)`: 大小端转换
- `ParseInt32(ushort[] registers, int startIndex)`: 解析32位整数

**关键验证点：**
- 数据格式需要与真实设备验证
- 可能是32位整数+小数位
- 可能是IEEE 754浮点数
- 需要实测确认大小端

**文件：** `Communication/Converters/ErrorStatusParser.cs`

**功能要求：**
- `ParseErrorFlags(ushort errorBits)`: 解析错误位标志
- 返回List<ErrorFlag>或Dictionary<ErrorFlag, bool>
- 提供中文错误描述

#### 4.3 Modbus TCP客户端（1.5天）⭐核心

**文件：** `Communication/Modbus/ModbusTcpClient.cs`

**功能要求：**

**连接管理：**
- `ConnectAsync(ip, port, timeout)`: 建立TCP连接
- `DisconnectAsync()`: 关闭连接
- `IsConnected`属性
- 自动重连机制（可选）
- KeepAlive设置

**MBAP头构建：**
- 事务ID管理（线程安全自增）
- 协议ID固定0x0000
- 长度自动计算
- Unit ID可配置

**功能码实现：**

**ReadHoldingRegistersAsync(byte unitId, ushort startAddr, ushort count)：**
- 构建请求：[MBAP] [0x03] [startAddr高] [startAddr低] [count高] [count低]
- 发送TCP数据
- 接收响应：[MBAP] [0x03] [字节数] [数据...]
- 解析数据：字节数组→ushort[]
- 异常响应处理：功能码+0x80
- 超时处理：设置ReceiveTimeout
- 返回ushort[]寄存器数组

**WriteSingleRegisterAsync(byte unitId, ushort addr, ushort value)：**
- 构建请求：[MBAP] [0x06] [addr高] [addr低] [value高] [value低]
- 发送并接收响应
- 验证响应：功能码、地址、值必须匹配
- 异常响应处理

**WriteMultipleRegistersAsync（可选）：**
- 功能码0x10
- 注意文档警告：不推荐批量写入不同数据编号

**并发控制：**
- 使用SemaphoreSlim保护Socket操作
- 同一时刻只允许一个请求
- 事务ID与响应配对

**异常处理：**
- SocketException → 连接断开
- TimeoutException → 超时
- ModbusException → 协议错误（自定义异常类）
- 记录详细日志

#### 4.4 OW-EN2/MT1客户端（1-1.5天）⭐核心

**文件：** `Communication/Devices/OW_EN2_MT1_Client.cs`

**实现ISensorClient接口的所有方法：**

**核心实现逻辑：**

**ReadPVAsync(byte deviceAddr)：**
1. 计算寄存器地址：`RegisterAddresses.CalculateAddress(deviceAddr, MT1DataNumbers.PV)`
2. 调用：`ushort[] regs = await _modbusTcp.ReadHoldingRegistersAsync(unitId, addr, 2)`
3. 转换：`double pv = DataConverter.RegistersToDouble(regs[0], regs[1])`
4. 返回pv

**ReadPeakValleyAsync(byte deviceAddr)：**
1. 计算峰值地址：`addr = (deviceAddr << 8) | MT1DataNumbers.PEAK`
2. 一次读取4个寄存器（峰值2个+谷值2个，因为7和9连续）
3. 解析：前2个→峰值，后2个→谷值
4. 返回(peak, valley)元组

**ReadOutputStateAsync(byte deviceAddr)：**
1. 读取数据编号11（1个寄存器）
2. 根据值映射到ControlOutputState枚举
3. 返回枚举

**ReadErrorStatusAsync(byte deviceAddr)：**
1. 读取数据编号12（1个寄存器）
2. 返回ushort（位标志）
3. 调用者可用ErrorStatusParser解析

**ClearErrorAsync(byte deviceAddr)：**
1. 计算地址：数据编号32
2. 写入值1：`await _modbusTcp.WriteSingleRegisterAsync(unitId, addr, 1)`
3. 延迟100ms
4. 验证错误是否清除（可选）

**SetDetectionModeAsync(byte deviceAddr, DetectionMode mode)：**
1. 计算地址：数据编号140
2. 将枚举转为ushort
3. 写入寄存器

**GetConnectedDeviceCountAsync()：**
1. 读取OW-EN2模块数据编号15
2. 设备地址使用0x00（模块本身）
3. 返回设备数量

**验证标准：**
- 能成功连接OW-EN2（测试IP和端口）
- 读取设备数量返回1
- 读取P.V值能显示实时数据
- 读取峰谷值数据正确
- 数据格式转换正确（需实测验证）
- 大小端处理正确
- 异常处理健壮

**关键测试项：**
- [ ] 网络连接成功
- [ ] MBAP头构建正确
- [ ] 事务ID自增正常
- [ ] 功能码0x03能读取数据
- [ ] 数据转换输出合理数值（如0.123mm）
- [ ] 错误状态解析正确
- [ ] 超时重试正常
- [ ] 断线重连正常

---

### 阶段5：Services层实现（3天）⭐核心业务逻辑

**目标：** 实现测量流程、规格管理、配置管理、诊断服务。

#### 5.1 RunoutMeasurementService（1.5天）⭐最核心

**文件：** `Services/Measurement/RunoutMeasurementService.cs`

**状态机设计：**
```
状态枚举：MeasurementState
- Idle: 空闲
- Preparing: 准备中
- Measuring: 测量中
- Completed: 已完成
- Aborted: 已中止

状态转换：
Idle --[StartMeasurement]--> Preparing
Preparing --[准备完成]--> Measuring
Measuring --[测量完成]--> Completed
Completed --[延迟后]--> Idle
任意状态 --[错误/取消]--> Aborted
Aborted --[清理后]--> Idle
```

**属性：**
- CurrentState: MeasurementState
- CurrentBitSpec: ScrewBitSpec（当前使用的规格）
- LatestMeasurement: RunoutMeasurement（最新测量结果）
- IsRunning: bool
- ErrorMessage: string

**事件：**
- StateChanged: EventHandler<MeasurementState>
- MeasurementCompleted: EventHandler<RunoutMeasurement>
- ErrorOccurred: EventHandler<string>

**核心方法：StartMeasurementAsync**

**流程（详细步骤）：**

```
1. 前置检查
   - 当前状态必须是Idle
   - BitSpec不能为null
   - 设备必须已连接
   
2. 状态 → Preparing
   - 触发StateChanged事件
   - 记录日志："开始测量，规格：XXX"
   
3. 准备阶段
   - 读取MT1错误状态（数据编号12）
   - 如果有错误：
     - 尝试清除（写数据编号32=1）
     - 如果清除失败 → 抛出异常
   - （可选）读取当前P.V确认通信正常
   
4. 状态 → Measuring
   - 触发StateChanged事件
   - 记录日志："进入测量阶段"
   
5. 等待测量窗口
   - await Task.Delay(config.MeasurementWindow, cancellationToken)
   - 默认3000ms
   - 期间MT1内部持续更新峰谷值
   
6. 读取峰谷值
   - (peak, valley) = await _sensorClient.ReadPeakValleyAsync(deviceAddr)
   - 记录日志："峰值=X, 谷值=Y"
   - 验证数据合理性（不为NaN, peak > valley等）
   
7. 计算偏摆度
   - runout = Math.Abs(peak - valley)
   - 记录日志："偏摆度=X"
   
8. 判定OK/NG
   - if (runout < spec.RunoutMin || runout > spec.RunoutMax):
       result = NG
     else:
       result = OK
   - 记录日志："判定结果=X"
   
9. （可选）读取MT1输出状态验证
   - outputState = await _sensorClient.ReadOutputStateAsync(deviceAddr)
   - 与上位机判定结果对比
   - 如果不一致，记录Warning日志
   
10. 创建测量记录对象
    - measurement = new RunoutMeasurement { ... }
    - 填充所有字段
    - 规格名称、允差也快照保存
    
11. 保存到数据库
    - id = await _measurementRepo.AddAsync(measurement)
    - measurement.Id = id
    - 记录日志："测量记录已保存，ID=X"
    
12. 状态 → Completed
    - LatestMeasurement = measurement
    - 触发MeasurementCompleted事件
    - 记录日志："测量完成"
    
13. 延迟后返回Idle
    - await Task.Delay(500)
    - 状态 → Idle
    
异常处理：
- catch任何异常
- 记录Error日志
- 状态 → Aborted
- 触发ErrorOccurred事件
- 可选：保存错误记录到数据库
- 延迟后返回Idle
```

**其他方法：**

**AbortMeasurementAsync()：**
- 设置CancellationToken
- 状态转换到Aborted
- 清理资源

**GetDeviceStatusAsync()：**
- 读取设备数量、错误状态、当前P.V
- 返回SensorStatus对象

**CalculateRunout(peak, valley)：**
- 简单计算：Math.Abs(peak - valley)

**JudgeResult(runout, spec)：**
- 逻辑判定：与允差比较

#### 5.2 BitSpecService（0.5天）

**文件：** `Services/Configuration/BitSpecService.cs`

**方法实现：**

**GetAllSpecsAsync()：**
- 调用Repository.GetAllAsync()
- 返回所有规格列表

**CreateSpecAsync(spec)：**
- 验证：名称非空、不重复
- 验证：RunoutMax > RunoutMin > 0
- 设置CreatedTime, UpdatedTime
- 调用Repository.AddAsync(spec)
- 记录日志

**UpdateSpecAsync(spec)：**
- 验证名称、允差
- 检查是否有测量记录关联（给出警告）
- 更新UpdatedTime
- 调用Repository.UpdateAsync(spec)

**DeleteSpecAsync(id)：**
- 检查是否有测量记录引用
- 如有：拒绝删除或软删除
- 调用Repository.DeleteAsync(id)

**ValidateSpecAsync(spec)：**
- 业务规则验证
- 返回验证结果（bool + 错误消息列表）

#### 5.3 SystemConfigService（0.5天）

**文件：** `Services/Configuration/SystemConfigService.cs`

**方法实现：**

**GetDeviceConfigAsync()：**
- 从ConfigRepository读取多个Key
- 组合为DeviceConfig对象
- 提供默认值

**SaveDeviceConfigAsync(config)：**
- 将DeviceConfig拆分为多个Key-Value
- 批量保存到ConfigRepository

**GetConfigValueAsync<T>(key, defaultValue)：**
- 泛型方法，支持多种类型
- 类型转换

**SetConfigValueAsync<T>(key, value)：**
- 泛型方法，保存配置

#### 5.4 DeviceDiagnosticsService（0.5天）

**文件：** `Services/Diagnostics/DeviceDiagnosticsService.cs`

**RunFullDiagnosticsAsync()：**
```
诊断步骤：
1. 网络连通性（Ping）
2. Modbus连接状态
3. 读取OW-EN2设备数量
4. 读取MT1错误状态
5. 读取P.V值测试
6. 读取峰谷值测试
7. 写入测试（写后读回验证）
8. 生成诊断报告

返回：DiagnosticsReport对象
- 诊断时间
- 诊断项列表（每项：名称、结果、耗时、备注）
- 错误列表
- 建议操作
```

**GetCurrentErrorsAsync()：**
- 读取错误状态寄存器
- 解析位标志
- 返回List<ErrorInfo>（含中文描述）

**ClearAllErrorsAsync()：**
- 写入数据编号32=1
- 延迟100ms
- 读取验证

**验证标准：**
- 测量流程能完整跑通
- 偏摆度计算正确
- OK/NG判定准确
- 数据能保存到数据库
- 状态机转换正常
- 事件触发正常

---

### 阶段6：UI主界面实现（2-3天）

**目标：** 实现实时测量主界面，连接Services层。

#### 6.1 FormMain设计（2天）

**文件：** `Forms/FormMain.cs`

**布局设计（WinForms控件）：**

**顶部区域：**
- MenuStrip：文件、测量、数据、设置、帮助
- ToolStrip：开始测量、停止、清除错误按钮

**中间左侧（实时显示区）：**
- GroupBox: "实时测量"
  - Label大字体显示当前P.V值
  - ProgressBar显示当前值范围
  - Label显示峰值
  - Label显示谷值
  - Label显示偏摆度（加粗、大字体）
  - Panel显示判定结果（背景色：绿=OK，红=NG，黄=错误）
- Panel: 实时曲线图（可选）
  - 使用ZedGraph或自绘

**中间右侧（参数与结果区）：**
- GroupBox: "测量参数"
  - ComboBox: 批头规格选择
  - Label: 显示当前允差范围
  - Button: 更改规格
- GroupBox: "测量结果"
  - Label: 偏摆度数值
  - Label: 判定状态
  - Label: 今日测量数、合格率（统计）

**底部状态栏：**
- StatusStrip
  - 设备连接状态（图标+文字）
  - MT1状态（图标+文字）
  - 最后测量时间
  - 当前操作员

**定时器：**
- Timer: 刷新间隔500ms
  - 更新当前P.V值
  - 更新设备状态
  - 更新曲线图

**依赖注入（字段）：**
```
private RunoutMeasurementService _measurementService;
private BitSpecService _bitSpecService;
private ISensorClient _sensorClient;
private ILogger _logger;
private DeviceConfig _config;
```

**关键方法实现：**

**FormMain_Load()：**
```
1. 加载系统配置
2. 初始化日志
3. 创建Services实例
4. 加载批头规格列表到ComboBox
5. 订阅事件
6. 启动后台连接任务
7. 启动定时刷新Timer
```

**btnStartMeasure_Click()：**
```
async方法：
1. 禁用按钮
2. 获取当前选择的规格
3. 调用：await _measurementService.StartMeasurementAsync(spec)
4. （在事件中处理完成后的UI更新）
5. 异常处理：显示错误消息
6. finally: 启用按钮
```

**OnMeasurementCompleted事件处理：**
```
1. 检查InvokeRequired
2. 如果需要，BeginInvoke到UI线程
3. 更新UI控件：
   - 峰值Label = measurement.PeakValue
   - 谷值Label = measurement.ValleyValue
   - 偏摆度Label = measurement.RunoutValue
   - 判定Panel背景色（OK=绿，NG=红）
4. 更新曲线图（添加数据点）
5. 更新统计信息
6. （可选）触发蜂鸣器/报警灯
```

**OnStateChanged事件处理：**
```
1. BeginInvoke到UI线程
2. 根据状态更新UI：
   - Idle: 启用开始按钮
   - Preparing: 显示"准备中..."
   - Measuring: 显示进度条倒计时
   - Completed: 显示"完成"
   - Aborted: 显示"中止"
```

**Timer_Tick()：**
```
1. 读取_measurementService.LatestMeasurement
2. 更新实时显示（如果有新数据）
3. 读取设备状态（降低频率，如每5秒一次）
4. 更新状态栏
```

**菜单项处理：**
- 文件→退出：关闭程序
- 测量→开始：同开始按钮
- 测量→停止：AbortMeasurementAsync
- 数据→历史查询：打开FormHistory
- 设置→批头规格：打开FormBitSpecManagement
- 设置→系统设置：打开FormSettings
- 帮助→关于：显示关于对话框

**异步UI更新原则：**
```
所有从后台Task回到UI的操作必须使用：
- BeginInvoke()
- Invoke()
- 或使用Progress<T>

禁止直接在Task中操作控件！
```

#### 6.2 连接管理（1天）

**后台连接任务：**
```
FormMain_Load中启动：
Task.Run(async () => {
    while (!_closing) {
        try {
            if (!_sensorClient.IsConnected) {
                await _sensorClient.ConnectAsync(config.IP, config.Port);
                BeginInvoke(() => UpdateConnectionStatus(true));
            }
            await Task.Delay(5000); // 5秒检查一次
        } catch {
            BeginInvoke(() => UpdateConnectionStatus(false));
            await Task.Delay(10000); // 失败后10秒重试
        }
    }
});
```

**连接状态指示：**
- StatusStrip中的图标：绿点=已连接，红点=断开，黄点=连接中
- Tooltip显示详细信息（IP、端口、延迟）

**验证标准：**
- 界面布局美观、专业
- 数值显示清晰（大字体、单位）
- 判定结果一目了然（颜色）
- 按钮操作流畅（无卡顿）
- 异步操作不阻塞UI
- 异常提示友好
- 连接状态实时更新

---

### 阶段7：其他UI界面实现（2天）

#### 7.1 FormHistory（历史查询）（0.5天）

**布局：**
- 顶部：查询条件Panel
  - DateTimePicker: 开始日期、结束日期
  - ComboBox: 批头规格（含"全部"）
  - ComboBox: 结果（OK/NG/全部）
  - Button: 查询、导出、清除条件
- 中间：DataGridView（记录列表）
  - 列：ID、时间、规格、峰值、谷值、偏摆度、允差、结果
  - 双击行查看详情
- 底部：分页控件
  - Button: 首页、上一页、下一页、末页
  - Label: 页码信息

**查询逻辑：**
```
btnQuery_Click():
1. 构建查询条件
2. 调用：(records, totalCount) = await _measurementRepo.QueryAsync(...)
3. 绑定DataGridView.DataSource = records
4. 更新分页信息
```

**导出Excel：**
```
btnExport_Click():
1. SaveFileDialog选择路径
2. 调用EPPlus/NPOI导出
3. 显示成功提示
```

#### 7.2 FormBitSpecManagement（规格管理）（0.5天）

**布局：**
- 顶部：按钮栏（新建、编辑、删除）
- 中间左侧：ListView或DataGridView（规格列表）
- 中间右侧：详情Panel
  - TextBox: 规格名称
  - NumericUpDown: 允差下限
  - NumericUpDown: 允差上限
  - TextBox多行: 备注
  - CheckBox: 是否启用
  - Button: 保存、取消

**逻辑：**
```
btnNew_Click():
1. 清空右侧Panel
2. 进入新建模式

btnSave_Click():
1. 验证输入（名称非空、允差合理）
2. 创建ScrewBitSpec对象
3. 调用：await _bitSpecService.CreateAsync(spec)
4. 刷新列表
5. 显示成功提示
```

#### 7.3 FormSettings（系统设置）（0.5天）

**TabControl标签页：**

**设备连接页：**
- TextBox: IP地址
- NumericUpDown: 端口
- NumericUpDown: 模块ID、设备地址
- NumericUpDown: 超时、重试次数
- Button: 测试连接、保存

**测量参数页：**
- NumericUpDown: 测量窗口（ms）
- NumericUpDown: 采样间隔（ms）
- ComboBox: 检测模式
- ComboBox: 响应时间
- Button: 保存

**系统配置页：**
- TextBox: 数据库路径（+浏览按钮）
- TextBox: 日志目录（+浏览按钮）
- ComboBox: 默认规格
- TextBox: 操作员姓名、工位编号
- Button: 保存

**日志设置页：**
- ComboBox: 日志级别
- NumericUpDown: 保留天数
- Button: 清理旧日志、打开日志目录

**保存逻辑：**
```
btnSave_Click():
1. 读取所有控件值
2. 构建DeviceConfig对象
3. 调用：await _configService.SaveDeviceConfigAsync(config)
4. 显示成功提示
5. （可选）重启通信连接以应用新配置
```

#### 7.4 FormDiagnostics（设备诊断）（0.5天）

**布局：**
- 顶部：按钮（运行诊断、清除所有错误、导出报告）
- 中间上部：GroupBox（连接状态、MT1错误状态、数据测试）
  - 每项显示图标+文字（✓/✗）
- 中间下部：TextBox多行（诊断日志）
  - ReadOnly, Multiline, ScrollBars

**逻辑：**
```
btnRunDiagnostics_Click():
1. 清空日志TextBox
2. 禁用按钮
3. 调用：report = await _diagnosticsService.RunFullDiagnosticsAsync()
4. 逐条显示诊断结果
5. 更新UI状态指示
6. 显示汇总信息
7. 启用按钮
```

**验证标准：**
- 所有界面能正常打开
- 查询功能正常
- 分页翻页正常
- 导出Excel成功
- 规格CRUD操作正常
- 配置保存生效
- 诊断报告准确

---

### 阶段8：集成测试与调优（2-3天）

**目标：** 端到端测试，发现并修复问题，优化性能和用户体验。

#### 8.1 功能测试（1天）

**测试用例清单：**

**基础连接测试：**
- [ ] 启动程序，自动连接OW-EN2
- [ ] 显示"已连接"状态
- [ ] 读取设备数量=1
- [ ] 断开网络，显示"连接断开"
- [ ] 恢复网络，自动重连

**测量流程测试：**
- [ ] 选择批头规格
- [ ] 点击"开始测量"
- [ ] 状态显示"准备中"→"测量中"→"完成"
- [ ] 显示峰值、谷值、偏摆度
- [ ] 判定结果显示（OK/NG）
- [ ] 记录保存到数据库
- [ ] 连续测量100次，无异常

**OK/NG判定测试：**
- [ ] 设置规格允差为0.1~0.5mm
- [ ] 测量值0.3mm → 显示OK（绿色）
- [ ] 测量值0.05mm → 显示NG（红色）
- [ ] 测量值0.6mm → 显示NG（红色）
- [ ] 与MT1输出状态对比，一致性≥95%

**历史查询测试：**
- [ ] 按时间范围查询
- [ ] 按规格查询
- [ ] 按结果（OK/NG）查询
- [ ] 分页翻页正常
- [ ] 导出Excel文件正确
- [ ] 查询1000条记录，响应时间<2秒

**规格管理测试：**
- [ ] 新建规格成功
- [ ] 名称重复时提示错误
- [ ] 允差不合理时提示错误
- [ ] 编辑规格成功
- [ ] 删除无测量记录的规格成功
- [ ] 删除有测量记录的规格被拒绝

**配置管理测试：**
- [ ] 修改IP地址，重启后生效
- [ ] 修改端口，重连后生效
- [ ] 修改测量窗口，下次测量生效
- [ ] 配置保存到JSON文件

**诊断功能测试：**
- [ ] 运行完整诊断，所有项通过
- [ ] 模拟设备错误，诊断检测到
- [ ] 清除错误成功
- [ ] 导出诊断报告

#### 8.2 异常场景测试（0.5天）

**网络异常：**
- [ ] 测量中断网，程序不崩溃，显示错误
- [ ] 重连后继续正常使用
- [ ] 网络延迟高（>1秒），超时重试正常

**设备异常：**
- [ ] MT1报错误（模拟），上位机检测到并显示
- [ ] 清除错误后恢复正常
- [ ] 读取数据异常（NaN/Infinity），程序不崩溃

**数据库异常：**
- [ ] 数据库文件损坏，程序提示错误
- [ ] 磁盘空间不足，保存失败提示
- [ ] 并发写入测试（如果有多线程）

**UI异常：**
- [ ] 快速连续点击按钮，不重复执行
- [ ] 窗体关闭中测量未完成，能安全退出
- [ ] 长时间运行（8小时），内存不泄漏

#### 8.3 性能测试与优化（0.5天）

**性能指标：**
- [ ] 测量周期：≤5秒（含3秒测量窗口）
- [ ] UI响应：按钮点击响应<200ms
- [ ] 数据库查询：1000条记录<2秒
- [ ] 程序启动：<5秒
- [ ] 内存占用：<100MB

**优化项：**
- 数据库查询添加索引
- UI刷新降低频率（避免过度刷新）
- 日志异步写入（避免阻塞）
- 曲线图数据点限制（如最多显示1000点）
- 大查询结果集分页加载

#### 8.4 用户体验优化（0.5天）

**交互优化：**
- [ ] 长时间操作显示进度条或"加载中"提示
- [ ] 按钮禁用/启用状态清晰
- [ ] 错误提示友好（中文、具体、有建议）
- [ ] 成功操作给予反馈（如Toast提示）
- [ ] 危险操作（删除、复位）二次确认

**界面优化：**
- [ ] 字体大小合适（工控机可能是触摸屏）
- [ ] 按钮足够大（便于点击）
- [ ] 颜色对比度高（便于识别）
- [ ] 重要信息突出显示（加粗、大字号）
- [ ] 状态变化有视觉反馈（颜色、图标）

**日志与调试：**
- [ ] 关键操作记录日志
- [ ] 错误发生时日志详细
- [ ] 日志文件不超过10MB/天
- [ ] 提供日志打开功能（便于远程支持）

**验证标准：**
- 所有测试用例通过
- 无未处理异常
- 性能指标达标
- 用户体验流畅

---

### 阶段9：文档与部署（1-2天）

#### 9.1 用户手册编写（0.5天）

**文档结构：**
```markdown
# 螺丝偏摆度检测系统用户手册

## 1. 系统简介
- 功能概述
- 系统要求

## 2. 安装指南
- 软件安装步骤
- 设备连接配置
- 首次运行设置

## 3. 操作指南
- 主界面介绍
- 测量操作步骤
- 规格管理
- 历史查询
- 系统设置

## 4. 常见问题
- 连接失败怎么办
- 测量结果异常
- 数据库错误
- 设备报错处理

## 5. 维护保养
- 日常维护
- 数据备份
- 日志清理

## 6. 联系方式
```

#### 9.2 技术文档编写（0.5天）

**技术文档内容：**
- 系统架构图
- 数据库设计
- ModbusTCP通信协议
- 接口说明
- 配置文件说明
- 部署指南
- 故障排查

#### 9.3 制作安装程序（0.5天）

**使用Inno Setup：**
```
安装包功能：
1. 检测.NET Framework 4.8
   - 如无则提示下载链接
2. 安装主程序到C:\ScrewRunoutApp
3. 创建数据目录D:\ScrewRunoutData
4. 复制appsettings.json（含默认配置）
5. 创建桌面快捷方式
6. 创建开始菜单项
7. 注册卸载程序
```

#### 9.4 现场部署与培训（0.5天）

**部署清单：**
- [ ] 安装软件
- [ ] 配置OW-EN2 IP地址（物理设置）
- [ ] 配置上位机IP和端口
- [ ] 测试连接
- [ ] 创建默认批头规格
- [ ] 执行测量测试（至少10次）
- [ ] 验证数据保存
- [ ] 验证历史查询
- [ ] 培训操作员
- [ ] 交付文档

**培训内容：**
- 软件启动与关闭
- 规格选择与测量操作
- 结果判读
- 规格管理
- 历史查询与导出
- 简单故障处理

---

## 五、代码规范与质量保证

### 5.1 编码规范

**命名规范：**
- 类名：PascalCase（如RunoutMeasurementService）
- 方法名：PascalCase（如StartMeasurementAsync）
- 属性：PascalCase（如IsConnected）
- 私有字段：_camelCase（如_sensorClient）
- 局部变量：camelCase（如measurement）
- 常量：UPPER_CASE或PascalCase（如MAX_RETRY_COUNT）

**异步规范：**
- 异步方法必须加Async后缀
- 返回Task或Task<T>
- 接受CancellationToken参数
- 禁止使用.Result或.Wait()阻塞

**异常处理：**
- 所有公共方法必须try-catch
- 记录日志（Error级别）
- 向上抛出或转换为友好错误消息
- 数据库操作必须处理异常
- 网络操作必须处理超时

**注释规范：**
- 所有公共类、方法添加XML文档注释
- 复杂逻辑添加行内注释
- 避免无意义注释
- 保持注释与代码同步

### 5.2 单元测试（可选，时间充裕时）

**测试项目：**
- 创建RunoutInspection.Tests项目
- 使用NUnit或MSTest框架
- Mock依赖（使用Moq库）

**测试覆盖重点：**
- Core层：实体验证逻辑
- Utils层：日志、配置工具
- Communication层：数据转换器
- Services层：业务逻辑（Mock ISensorClient）

### 5.3 代码审查清单

**每个阶段完成后自查：**
- [ ] 命名规范正确
- [ ] 异步方法正确使用async/await
- [ ] 异常处理完整
- [ ] 日志记录充分
- [ ] UI操作使用Invoke
- [ ] 资源正确释放（Dispose）
- [ ] 依赖方向正确（无反向依赖）
- [ ] XML文档注释完整

---

## 六、风险管理与应对

### 6.1 技术风险

| 风险 | 应对措施 | 验证时机 |
|------|----------|----------|
| **数据格式不明确** | 阶段4实测多套方案，记录结果 | Communication层实现时 |
| **峰谷清除机制不明** | 联系厂家、测试复位功能 | 阶段4-5 |
| **网络不稳定** | 实现重连、增加超时容限 | 阶段8异常测试 |
| **并发问题** | 使用SemaphoreSlim保护 | 阶段4-5 |
| **内存泄漏** | 长时间运行测试 | 阶段8 |

### 6.2 进度风险

**缓冲策略：**
- 阶段4（Communication）预留1天缓冲
- 阶段5（Services）预留1天缓冲
- 总工期15-20天，实际按20天计划

**优先级：**
- P0（必须）：连接→测量→保存→查询
- P1（重要）：规格管理、配置管理
- P2（可选）：诊断、曲线图、导出

---

## 七、总结

### 7.1 项目特点

**单项目优势：**
- ✅ 开发速度快（无项目间依赖管理）
- ✅ 编译快速（一次编译）
- ✅ 部署简单（单exe）
- ✅ 适合小团队

**通过规范保证质量：**
- ✅ 文件夹结构清晰
- ✅ 命名空间隔离
- ✅ 依赖方向严格控制
- ✅ 代码审查清单

### 7.2 关键成功因素

1. **Communication层验证**：数据格式必须与真实设备一致
2. **测量流程完整性**：状态机转换清晰、异常处理健壮
3. **UI异步操作**：严格遵守UI线程规则
4. **现场测试**：必须在真实环境连续运行验证

### 7.3 预计交付

**时间：15-20个工作日**

**交付物：**
1. 可执行程序（exe + dll）
2. SQLite数据库模板
3. 配置文件模板
4. 用户手册
5. 技术文档
6. 安装程序

### 7.4 后续支持

- 现场部署与培训（1-2天）
- 试运行期技术支持（1个月）
- 软件维护与小bug修复（3个月）
- 功能扩展（按需求）

---

**准备好开始了吗？从阶段0开始，我会逐步指导您完成整个项目！** 🚀

```plaintext
RunoutInspection/
│
├─ Core/                              【核心层：实体、接口、枚举】
│  ├─ Entities/                       - 实体类（业务对象）
│  │  ├─ ScrewBitSpec.cs             - 批头规格
│  │  ├─ RunoutMeasurement.cs        - 测量记录
│  │  ├─ DeviceConfig.cs             - 设备配置
│  │  ├─ SensorStatus.cs             - 传感器状态
│  │  └─ DiagnosticsReport.cs        - 诊断报告
│  │
│  ├─ Interfaces/                     - 接口定义
│  │  ├─ ISensorClient.cs            - 传感器通信接口
│  │  ├─ IMeasurementRepository.cs   - 测量记录仓储接口
│  │  ├─ IBitSpecRepository.cs       - 批头规格仓储接口
│  │  ├─ IConfigRepository.cs        - 配置仓储接口
│  │  └─ ILogger.cs                  - 日志接口
│  │
│  └─ Enums/                          - 枚举类型
│     ├─ MeasurementResult.cs        - 测量结果（OK/NG/Error）
│     ├─ MeasurementState.cs         - 测量状态（Idle/Preparing/Measuring/Completed/Aborted）
│     ├─ ControlOutputState.cs       - 控制输出状态（AllOff/HighOn/GoOn...）
│     ├─ DetectionMode.cs            - 检测模式（Standard/Peak/Valley/PeakToPeak）
│     ├─ ResponseTime.cs             - 响应时间
│     └─ ErrorFlag.cs                - 错误标志
│
├─ Communication/                     【通信层：ModbusTCP与设备通信】
│  ├─ Modbus/                         - Modbus协议实现
│  │  ├─ ModbusTcpClient.cs          - 底层TCP通信与协议封装
│  │  ├─ ModbusException.cs          - Modbus异常类
│  │  └─ MbapHeader.cs               - MBAP报文头封装（可选）
│  │
│  ├─ Devices/                        - 设备客户端实现
│  │  └─ OW_EN2_MT1_Client.cs        - OW-EN2/MT1设备客户端（实现ISensorClient）
│  │
│  ├─ Converters/                     - 数据转换器
│  │  ├─ DataConverter.cs            - 寄存器↔数值转换
│  │  └─ ErrorStatusParser.cs        - 错误状态解析
│  │
│  └─ Constants/                      - 常量定义
│     ├─ MT1DataNumbers.cs           - MT1数据编号常量
│     ├─ ModbusFunctionCodes.cs      - Modbus功能码
│     └─ RegisterAddresses.cs        - 寄存器地址计算辅助
│
├─ DataAccess/                        【数据访问层：SQLite持久化】
│  ├─ Repositories/                   - Repository实现
│  │  ├─ SqliteMeasurementRepository.cs  - 测量记录Repository
│  │  ├─ SqliteBitSpecRepository.cs      - 批头规格Repository
│  │  └─ SqliteConfigRepository.cs       - 配置Repository
│  │
│  ├─ Initializers/                   - 数据库初始化
│  │  ├─ DbInitializer.cs            - 数据库创建与初始化
│  │  └─ DbMigrator.cs               - 数据库版本迁移（可选）
│  │
│  └─ Sql/                            - SQL脚本文件
│     ├─ CreateTables.sql            - 建表脚本
│     └─ InitialData.sql             - 初始数据脚本
│
├─ Services/                          【业务服务层：业务逻辑封装】
│  ├─ Measurement/                    - 测量相关服务
│  │  ├─ RunoutMeasurementService.cs - 测量流程管理（状态机）
│  │  └─ MeasurementStateMachine.cs  - 状态机实现（可选独立）
│  │
│  ├─ Configuration/                  - 配置相关服务
│  │  ├─ BitSpecService.cs           - 批头规格服务
│  │  └─ SystemConfigService.cs      - 系统配置服务
│  │
│  └─ Diagnostics/                    - 诊断相关服务
│     └─ DeviceDiagnosticsService.cs - 设备诊断服务
│
├─ Utils/                             【工具类层：通用工具】
│  ├─ Logging/                        - 日志实现
│  │  ├─ FileLogger.cs               - 文件日志实现
│  │  └─ LogLevel.cs                 - 日志级别枚举
│  │
│  ├─ Configuration/                  - 配置管理
│  │  ├─ ConfigManager.cs            - JSON配置管理
│  │  └─ AppSettings.cs              - 配置类定义
│  │
│  ├─ Retry/                          - 重试机制
│  │  └─ RetryHelper.cs              - 异步重试辅助类
│  │
│  └─ Extensions/                     - 扩展方法
│     ├─ DateTimeExtensions.cs       - DateTime扩展
│     └─ StringExtensions.cs         - String扩展
│
├─ Forms/                             【UI层：窗体】
│  ├─ FormMain.cs                    - 主界面（实时测量）
│  ├─ FormMain.Designer.cs
│  ├─ FormMain.resx
│  │
│  ├─ FormHistory.cs                 - 历史查询界面
│  ├─ FormHistory.Designer.cs
│  ├─ FormHistory.resx
│  │
│  ├─ FormBitSpecManagement.cs      - 批头规格管理界面
│  ├─ FormBitSpecManagement.Designer.cs
│  ├─ FormBitSpecManagement.resx
│  │
│  ├─ FormSettings.cs                - 系统设置界面
│  ├─ FormSettings.Designer.cs
│  ├─ FormSettings.resx
│  │
│  ├─ FormDiagnostics.cs            - 设备诊断界面
│  ├─ FormDiagnostics.Designer.cs
│  └─ FormDiagnostics.resx
│
├─ UserControls/                      【可选：自定义用户控件】
│  ├─ RealTimeChart.cs               - 实时曲线图控件
│  └─ StatusIndicator.cs             - 状态指示灯控件
│
├─ Resources/                         【资源文件】
│  ├─ Icons/                          - 图标
│  ├─ Images/                         - 图片
│  └─ Fonts/                          - 字体（可选）
│
├─ App.config                         - 应用配置文件
├─ appsettings.json                   - JSON配置文件（需手动添加）
├─ Form1.cs                           - 【待删除：初始窗体】
├─ Form1.Designer.cs                  - 【待删除】
├─ Program.cs                         - 程序入口
└─ Properties/                        - 项目属性
   ├─ AssemblyInfo.cs
   ├─ Resources.resx
   ├─ Resources.Designer.cs
   ├─ Settings.settings
   └─ Settings.Designer.cs
```

```plaintext
基础命名空间: RunoutInspection
层级命名空间: RunoutInspection.{Layer}.{SubFolder}

示例：
- RunoutInspection.Core.Entities
- RunoutInspection.Core.Interfaces
- RunoutInspection.Communication.Devices
- RunoutInspection.Services.Measurement
```

```plaintext
Forms 层可以引用：
  ✓ Services.*
  ✓ Core.Entities
  ✓ Core.Enums
  ✓ Utils.*
  ✗ Communication.*（禁止）
  ✗ DataAccess.*（禁止）

Services 层可以引用：
  ✓ Core.*
  ✓ Communication.*（通过接口）
  ✓ DataAccess.*（通过接口）
  ✓ Utils.*
  ✗ Forms.*（禁止）

Communication 层可以引用：
  ✓ Core.Interfaces
  ✓ Core.Enums
  ✓ Core.Entities
  ✓ Utils.Logging
  ✗ Services.*（禁止）
  ✗ DataAccess.*（禁止）
  ✗ Forms.*（禁止）

DataAccess 层可以引用：
  ✓ Core.*
  ✓ Utils.Logging
  ✓ Utils.Configuration
  ✗ Services.*（禁止）
  ✗ Communication.*（禁止）
  ✗ Forms.*（禁止）

Core 层：
  ✗ 不引用任何其他层（只引用System.*）
```

```plaintext
MeasurementResult枚举：
- OK = 0
- NG = 1
- Error = 2

ControlOutputState枚举：
- AllOff = 0
- HighOn = 1
- GoOn = 2
- LowOn = 4
- ErrorOn = 5
- HhOn = 8
- LlOn = 16
（与MT1输出状态编码对应）
```

```plaintext
连接管理：
- ConnectAsync(ip, port, ct)
- DisconnectAsync()
- IsConnected属性

系统级读取：
- GetConnectedDeviceCountAsync()
- GetModuleErrorStatusAsync()

MT1测量值读取：
- ReadPVAsync(deviceAddr)
- ReadPeakValueAsync(deviceAddr)
- ReadValleyValueAsync(deviceAddr)
- ReadPeakValleyAsync(deviceAddr) - 一次读取峰谷值

MT1状态读取：
- ReadOutputStateAsync(deviceAddr)
- ReadErrorStatusAsync(deviceAddr)

MT1控制：
- SetDetectionModeAsync(deviceAddr, mode)
- ClearErrorAsync(deviceAddr)
- TriggerResetAsync(deviceAddr)
- TriggerZeroDriftAsync(deviceAddr)
```

```plaintext
- AddAsync(measurement)
- QueryAsync(startTime, endTime, bitSpecId, result, pageIndex, pageSize)
- GetCountAsync(条件筛选)
- GetByIdAsync(id)
- GetLatestAsync(count)
```

```plaintext
- AddAsync(spec)
- UpdateAsync(spec)
- DeleteAsync(id)
- GetByIdAsync(id)
- GetAllAsync()
- GetActiveAsync()
- IsNameExistsAsync(name, excludeId)
```

```plaintext
AppSettings
├─ Device: DeviceSettings
│  ├─ IP
│  ├─ Port
│  ├─ UnitId
│  └─ ...
├─ Measurement: MeasurementSettings
│  ├─ Window
│  └─ SamplingInterval
├─ Database: DatabaseSettings
│  └─ Path
└─ Logging: LoggingSettings
   ├─ Level
   └─ Directory
```

```plaintext
字段：
- Id: INTEGER PRIMARY KEY AUTOINCREMENT
- Name: TEXT NOT NULL UNIQUE
- RunoutMin: REAL NOT NULL
- RunoutMax: REAL NOT NULL
- Description: TEXT
- IsActive: INTEGER NOT NULL DEFAULT 1
- CreatedTime: TEXT NOT NULL
- UpdatedTime: TEXT NOT NULL

索引：
- idx_bitspecs_name ON Name
- idx_bitspecs_active ON IsActive
```

```plaintext
字段：
- Id: INTEGER PRIMARY KEY AUTOINCREMENT
- MeasureTime: TEXT NOT NULL（ISO 8601格式）
- BitSpecId: INTEGER NOT NULL
- BitSpecName: TEXT NOT NULL
- PeakValue: REAL NOT NULL
- ValleyValue: REAL NOT NULL
- RunoutValue: REAL NOT NULL
- RunoutMin: REAL NOT NULL
- RunoutMax: REAL NOT NULL
- Result: INTEGER NOT NULL（0=OK, 1=NG, 2=Error）
- Mt1OutputState: INTEGER
- ErrorStatus: INTEGER
- OperatorName: TEXT
- WorkstationId: TEXT
- Remark: TEXT
- FOREIGN KEY(BitSpecId) REFERENCES ScrewBitSpecs(Id)

索引：
- idx_measurements_time ON MeasureTime
- idx_measurements_spec ON BitSpecId
- idx_measurements_result ON Result
- 复合索引: (MeasureTime, BitSpecId)
```

```plaintext
字段：
- Key: TEXT PRIMARY KEY
- Value: TEXT NOT NULL
- UpdatedTime: TEXT NOT NULL

用途：Key-Value存储系统配置
```

```plaintext
公共常量类：MT1DataNumbers
- PV = 1（判断值）
- RV = 3（原始值）
- COMPUTED = 5（运算值）
- PEAK = 7（峰值）
- VALLEY = 9（谷值）
- OUTPUT_STATE = 11（输出状态）
- ERROR_STATUS = 12（错误状态）
- ZERO_DRIFT_EXEC = 28（零点漂移执行）
- CLEAR_ERROR = 32（错误清除）
- DETECTION_MODE = 140（检测模式）
- RESPONSE_TIME = 142（响应时间）
... 更多

OW-EN2模块常量：ModuleDataNumbers
- DEVICE_COUNT = 15
- ERROR_STATUS = 16
- PORT_NUMBER = 23
...

Modbus功能码：FunctionCodes
- READ_HOLDING_REGISTERS = 0x03
- WRITE_SINGLE_REGISTER = 0x06
- WRITE_MULTIPLE_REGISTERS = 0x10
```

```plaintext
静态方法：
- CalculateAddress(deviceAddr, dataNumber): 高字节+低字节组合
- ParseAddress(address): 分解为设备地址和数据编号
```

```plaintext
状态枚举：MeasurementState
- Idle: 空闲
- Preparing: 准备中
- Measuring: 测量中
- Completed: 已完成
- Aborted: 已中止

状态转换：
Idle --[StartMeasurement]--> Preparing
Preparing --[准备完成]--> Measuring
Measuring --[测量完成]--> Completed
Completed --[延迟后]--> Idle
任意状态 --[错误/取消]--> Aborted
Aborted --[清理后]--> Idle
```

```plaintext
1. 前置检查
   - 当前状态必须是Idle
   - BitSpec不能为null
   - 设备必须已连接
   
2. 状态 → Preparing
   - 触发StateChanged事件
   - 记录日志："开始测量，规格：XXX"
   
3. 准备阶段
   - 读取MT1错误状态（数据编号12）
   - 如果有错误：
     - 尝试清除（写数据编号32=1）
     - 如果清除失败 → 抛出异常
   - （可选）读取当前P.V确认通信正常
   
4. 状态 → Measuring
   - 触发StateChanged事件
   - 记录日志："进入测量阶段"
   
5. 等待测量窗口
   - await Task.Delay(config.MeasurementWindow, cancellationToken)
   - 默认3000ms
   - 期间MT1内部持续更新峰谷值
   
6. 读取峰谷值
   - (peak, valley) = await _sensorClient.ReadPeakValleyAsync(deviceAddr)
   - 记录日志："峰值=X, 谷值=Y"
   - 验证数据合理性（不为NaN, peak > valley等）
   
7. 计算偏摆度
   - runout = Math.Abs(peak - valley)
   - 记录日志："偏摆度=X"
   
8. 判定OK/NG
   - if (runout < spec.RunoutMin || runout > spec.RunoutMax):
       result = NG
     else:
       result = OK
   - 记录日志："判定结果=X"
   
9. （可选）读取MT1输出状态验证
   - outputState = await _sensorClient.ReadOutputStateAsync(deviceAddr)
   - 与上位机判定结果对比
   - 如果不一致，记录Warning日志
   
10. 创建测量记录对象
    - measurement = new RunoutMeasurement { ... }
    - 填充所有字段
    - 规格名称、允差也快照保存
    
11. 保存到数据库
    - id = await _measurementRepo.AddAsync(measurement)
    - measurement.Id = id
    - 记录日志："测量记录已保存，ID=X"
    
12. 状态 → Completed
    - LatestMeasurement = measurement
    - 触发MeasurementCompleted事件
    - 记录日志："测量完成"
    
13. 延迟后返回Idle
    - await Task.Delay(500)
    - 状态 → Idle
    
异常处理：
- catch任何异常
- 记录Error日志
- 状态 → Aborted
- 触发ErrorOccurred事件
- 可选：保存错误记录到数据库
- 延迟后返回Idle
```

```plaintext
诊断步骤：
1. 网络连通性（Ping）
2. Modbus连接状态
3. 读取OW-EN2设备数量
4. 读取MT1错误状态
5. 读取P.V值测试
6. 读取峰谷值测试
7. 写入测试（写后读回验证）
8. 生成诊断报告

返回：DiagnosticsReport对象
- 诊断时间
- 诊断项列表（每项：名称、结果、耗时、备注）
- 错误列表
- 建议操作
```

```plaintext
private RunoutMeasurementService _measurementService;
private BitSpecService _bitSpecService;
private ISensorClient _sensorClient;
private ILogger _logger;
private DeviceConfig _config;
```

```plaintext
1. 加载系统配置
2. 初始化日志
3. 创建Services实例
4. 加载批头规格列表到ComboBox
5. 订阅事件
6. 启动后台连接任务
7. 启动定时刷新Timer
```

```plaintext
async方法：
1. 禁用按钮
2. 获取当前选择的规格
3. 调用：await _measurementService.StartMeasurementAsync(spec)
4. （在事件中处理完成后的UI更新）
5. 异常处理：显示错误消息
6. finally: 启用按钮
```

```plaintext
1. 检查InvokeRequired
2. 如果需要，BeginInvoke到UI线程
3. 更新UI控件：
   - 峰值Label = measurement.PeakValue
   - 谷值Label = measurement.ValleyValue
   - 偏摆度Label = measurement.RunoutValue
   - 判定Panel背景色（OK=绿，NG=红）
4. 更新曲线图（添加数据点）
5. 更新统计信息
6. （可选）触发蜂鸣器/报警灯
```

```plaintext
1. BeginInvoke到UI线程
2. 根据状态更新UI：
   - Idle: 启用开始按钮
   - Preparing: 显示"准备中..."
   - Measuring: 显示进度条倒计时
   - Completed: 显示"完成"
   - Aborted: 显示"中止"
```

```plaintext
1. 读取_measurementService.LatestMeasurement
2. 更新实时显示（如果有新数据）
3. 读取设备状态（降低频率，如每5秒一次）
4. 更新状态栏
```

```plaintext
所有从后台Task回到UI的操作必须使用：
- BeginInvoke()
- Invoke()
- 或使用Progress<T>

禁止直接在Task中操作控件！
```

```plaintext
FormMain_Load中启动：
Task.Run(async () => {
    while (!_closing) {
        try {
            if (!_sensorClient.IsConnected) {
                await _sensorClient.ConnectAsync(config.IP, config.Port);
                BeginInvoke(() => UpdateConnectionStatus(true));
            }
            await Task.Delay(5000); // 5秒检查一次
        } catch {
            BeginInvoke(() => UpdateConnectionStatus(false));
            await Task.Delay(10000); // 失败后10秒重试
        }
    }
});
```

```plaintext
btnQuery_Click():
1. 构建查询条件
2. 调用：(records, totalCount) = await _measurementRepo.QueryAsync(...)
3. 绑定DataGridView.DataSource = records
4. 更新分页信息
```

```plaintext
btnExport_Click():
1. SaveFileDialog选择路径
2. 调用EPPlus/NPOI导出
3. 显示成功提示
```

```plaintext
btnNew_Click():
1. 清空右侧Panel
2. 进入新建模式

btnSave_Click():
1. 验证输入（名称非空、允差合理）
2. 创建ScrewBitSpec对象
3. 调用：await _bitSpecService.CreateAsync(spec)
4. 刷新列表
5. 显示成功提示
```

```plaintext
btnSave_Click():
1. 读取所有控件值
2. 构建DeviceConfig对象
3. 调用：await _configService.SaveDeviceConfigAsync(config)
4. 显示成功提示
5. （可选）重启通信连接以应用新配置
```

```plaintext
btnRunDiagnostics_Click():
1. 清空日志TextBox
2. 禁用按钮
3. 调用：report = await _diagnosticsService.RunFullDiagnosticsAsync()
4. 逐条显示诊断结果
5. 更新UI状态指示
6. 显示汇总信息
7. 启用按钮
```

```markdown
# 螺丝偏摆度检测系统用户手册

## 1. 系统简介
- 功能概述
- 系统要求

## 2. 安装指南
- 软件安装步骤
- 设备连接配置
- 首次运行设置

## 3. 操作指南
- 主界面介绍
- 测量操作步骤
- 规格管理
- 历史查询
- 系统设置

## 4. 常见问题
- 连接失败怎么办
- 测量结果异常
- 数据库错误
- 设备报错处理

## 5. 维护保养
- 日常维护
- 数据备份
- 日志清理

## 6. 联系方式
```

```plaintext
安装包功能：
1. 检测.NET Framework 4.8
   - 如无则提示下载链接
2. 安装主程序到C:\ScrewRunoutApp
3. 创建数据目录D:\ScrewRunoutData
4. 复制appsettings.json（含默认配置）
5. 创建桌面快捷方式
6. 创建开始菜单项
7. 注册卸载程序
```

