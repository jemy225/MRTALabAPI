# SLB-CMR 核磁测井数据处理解释系统说明

- 版本：V0.1
- 日期：2026.12.13
- 作者：MRT\&A Lab 磁共振技术与应用实验室
- 适用范围：MRTALabAPI 主工作区（`F:/AIWorkspace/MRTALabAPI`），闭源部分
- 文档性质：系统专题说明。本文放在 `BasePar/Log/SLB/`，不替代项目级说明 `BasePar/Readme-Mrta.BasePar-2026.12.05.md`。

## 章节导航

1. 文档范围与实现状态
2. 总体架构与数据流
3. **数据解析（SLB 原始数据解析）**
4. **回波处理（CMR Echo For**m）
5. T2 谱反演（一维）
6. T2 谱分析（孔隙度 / 束缚水 / 渗透率）
7. 多维回波组合【预留位置】
8. T2-T1 二维谱反演【预留位置】
9. T2-T1 二维谱分析【预留位置】
10. 参数流（Flow）与曲线命名契约
11. 数据约定、错误处理和兼容性
12. 代码位置索引
13. 更新日志

---

## 1. 文档范围与实现状态

本系统面向斯伦贝谢（SLB）CMR 系列核磁测井数据，目标是从 DLIS 原始数据开始，经数据解析、回波生成与编组、一维 T2 谱反演、T2 谱参数计算，最终形成孔隙度、束缚水饱和度、T2 对数均值与渗透率等解释曲线。后续二维谱相关模块按用户要求保留位置，尚未实现的部分在本文第 7–9 章明确标注，不把规划写成现状。

### 1.1 模块清单

| 序号 | 模块          | 状态        | 主要代码产物                                                                                       | 配置 Flow          |
| -- | ----------- | --------- | -------------------------------------------------------------------------------------------- | ---------------- |
| 1  | 数据解析        | 已实现       | `SLB_DlisParse`、`SLB_DlisParseMode`、`SLB_DlisParseWindow`                                    | `SLB_DlisParse`  |
| 2  | 回波处理        | 已实现       | `SLB_EchoPro`、`SLB_EchoProAlgorithm`、`SLB_EchoProWindow`                                     | `SLB_EchoPro`    |
| 3  | T2 谱反演      | 已实现       | `T2InversionPro`、`FastSpectSolver1D`、`T2InversionWindow`                                     | `T2InversionPro` |
| 4  | T2 谱分析      | 已实现       | `T2AnalysisPro`、`T2AnalysisPars`、`T2AnalysisAlgorithm`、`T2AnalysisResult`、`T2AnalysisWindow` | `T2AnalysisPro`  |
| 5  | 多维回波组合      | 未实现【预留位置】 | 仓库内无参数类 / 算法类 / UI 入口【待确认】                                                                   | 无【待确认】           |
| 6  | T2-T1 二维谱反演 | 未实现【预留位置】 | 仓库内无二维求解器 / 参数类 / UI 入口【待确认】                                                                 | 无【待确认】           |
| 7  | T2-T1 二维谱分析 | 未实现【预留位置】 | 仓库内无二维谱解释算法 / UI 入口【待确认】                                                                     | 无【待确认】           |

依据：`BasePar/项目设计说明.md:87-91` 明确「二维谱反演参数类尚未实现【待确认】」；`BaseAL/项目设计说明.md:15` 明确「二维谱反演尚未实现」；`Mrta.NMRStudio/项目设计说明.md:128` 明确「二维谱反演与饱和度计算待补充【待确认】」。

### 1.2 已实现模块的界面入口

`Mrta.NMRStudio/MainWindow.xaml`「应用模块」Tab 中已有四张卡片：

| 界面标题              | 卡片位置                  | 对应窗口                  |
| ----------------- | --------------------- | --------------------- |
| SLB-原始数据解析        | `MainWindow.xaml:190` | `SLB_DlisParseWindow` |
| SLB-回波预处理         | `MainWindow.xaml:193` | `SLB_EchoProWindow`   |
| 核磁测井一维 T2 谱反演     | `MainWindow.xaml:196` | `T2InversionWindow`   |
| T2 谱分析（孔隙度 / 渗透率） | `MainWindow.xaml:199` | `T2AnalysisWindow`    |

第 7–9 章模块没有主界面入口。

---

## 2. 总体架构与数据流

### 2.1 总体处理链

```mermaid
graph LR
    A[DLIS / CMR 原始数据] --> B[数据解析 SLB_DlisParse]
    B -->|MRTA 曲线 + 原始参数 Flow| C[回波处理 SLB_EchoPro]
    C -->|ECHOA/B/C/D/P/F + PHAD + SLB_EchoPro 流| D[一维 T2 反演 T2InversionPro]
    D -->|DIST* / FECHO* + T2InversionPro 流| E[T2 谱分析 T2AnalysisPro]
    E -->|孔隙度 / 饱和度 / T2LM / 渗透率 / 多区间孔隙度| F[解释成果曲线]
    C -.预留.-> G[多维回波组合]
    G -.预留.-> H[T2-T1 二维谱反演]
    H -.预留.-> I[T2-T1 二维谱分析]
```

实线箭头表示当前代码已打通；虚线箭头表示用户要求的预留位置，仓库内尚无实现。

### 2.2 每层产物

| 阶段    | 输入                                       | 主要处理                     | 输出曲线                                   | 输出配置流            |
| ----- | ---------------------------------------- | ------------------------ | -------------------------------------- | ---------------- |
| 数据解析  | DLIS                                     | 扫描曲线 / 参数、模式识别、勾选转储      | 原曲线（Curve / Wave / Array）              | `SLB_DlisParse`  |
| 回波处理  | `ECHO_AMP_R`、`ECHO_AMP_X`、`CMR_PHI_CONV` | 采集参数解析、相位角、叠加旋转、孔隙度刻度、编组 | `ECHO01..nn`、`ECHOA/B/C/D/P/F`、`PHAD*` | `SLB_EchoPro`    |
| T2 反演 | `ECHOA/B/C/D/P/F`                        | FastSpect 非负反演           | `DIST*`（谱）、`FECHO*`（拟合回波）              | `T2InversionPro` |
| T2 分析 | `DIST*`                                  | 孔隙度分量、T2C、T2LM、渗透率、多截止值  | 默认 29 条解释曲线                            | `T2AnalysisPro`  |

### 2.3 关键下游读取关系

| 下游模块  | 读取的 Flow              | 读取内容                                   | 代码依据                                                                                                   |
| ----- | --------------------- | -------------------------------------- | ------------------------------------------------------------------------------------------------------ |
| 回波处理  | `SLB_DlisParse`（工区判定） | 确认是正常 SLB 工区                           | `SLB_EchoProWindow.xaml.cs:323-328`                                                                    |
| T2 反演 | `SLB_EchoPro`         | 各组 TE / TW / NoE、角色，派生 F 的 TE/TW/NoE   | `T2InversionWindow.xaml.cs:188-239`                                                                    |
| T2 分析 | `T2InversionPro`      | `DistName`、`WaveNames`、NoC、T2Min、T2Max | `T2AnalysisWindow.xaml.cs:129-134`                                                                     |
| 所有模块  | 自身 Flow               | 恢复界面配置                                 | `SLB_DlisParse.cs:145-160`、`SLB_EchoPro.cs:233-237`、`T2InversionPro.cs:52-65`、`T2AnalysisPro.cs:46-59` |

T2 反演窗口还会强制检查 `SLB_DlisParse` 流，缺少时拒绝加载（`T2InversionWindow.xaml.cs:112-118`），因此四步链路具有明确的工区前置条件。

### 2.4 空值与数组约定

- 测井数据空值统一 `-9999`，不使用 `float.NaN`（`T2AnalysisAlgorithm.cs:19`、`EchoSnrCalculator.cs:19`）。
- T2 反演失败深度的谱与拟合回波整段填 `-9999`（`T2InversionWindow.xaml.cs:819-820`）。
- T2 谱、回波串等二维数据用 Wave 类型写入：时间维（Slice）= 布点数/回波数，深度维 = 测井深度点数。
- T2 分析结果曲线用一维 Curve 写入：每条曲线长度 = 深度点数（`T2AnalysisWindow.xaml.cs:665-669`）。

---

## 3. 数据解析（SLB 原始数据解析）

### 3.1 功能定位

把 SLB CMR 系列 DLIS 原始数据中的指定曲线与参数转储为工区文件，并自动识别仪器代际（CMR / CMR-Plus / CMR-NG / CMR-NG2）。参数类 `SLB_DlisParse` 同时承载界面状态与勾选白名单，以 JSON Flow 写回工区。

代码位置：

- 参数类：`BasePar/Log/SLB/SLB_DlisParse.cs`
- 模式识别：`BaseAL/Logging/SLB/SLB_DlisParseMode.cs`
- 界面：`Mrta.NMRStudio/ApplyModules/SLB/SLB_DlisParseWindow.xaml` / `.cs`

### 3.2 参数模型 `SLB_DlisParse`

Flow 名：`SLB_DlisParse`（`SLB_DlisParse.cs:24`）。

| 属性                      | 类型 / 默认值                       | 可见性           | 说明                                | 代码行      |
| ----------------------- | ------------------------------ | ------------- | --------------------------------- | -------- |
| `FlowName`              | 常量 `SLB_DlisParse`             | public        | 写入 MRTA 的 Flow 名                  | `:24`    |
| `DefaultCurveNames`     | 32 个曲线名                        | public static | 扫描到同名曲线时自动勾选的白名单                  | `:27-33` |
| `DefaultParameterNames` | 30 个参数名                        | public static | 扫描到同名参数时自动勾选的白名单                  | `:36-42` |
| `Curves`                | `ObservableCollection<string>` | public        | 需保留的 DLIS 通道名                     | `:53-57` |
| `Parameters`            | `ObservableCollection<string>` | public        | 需提取的参数名，可来自曲线或参数对象                | `:60-64` |
| `SourceFile`            | `string`，空                     | public        | 原始 DLIS / CLS 路径                  | `:67-71` |
| `WorkspaceFile`         | `string`，空                     | public        | 另存目标；扩展名决定输出格式                    | `:74-78` |
| `InstrumentMode`        | `CMR`                          | public        | CMR / CMR-Plus / CMR-NG / CMR-NG2 | `:81-85` |
| `OutputFormat`          | `mrta`                         | public        | mrta / dlis / wis / las           | `:88-92` |

默认曲线白名单包含 `GR`、`CMFF`、`BFV`、`CMRP_3MS`、`CMR_PHI_CONV`、`ECHO_AMP_R`、`ECHO_AMP_X`、`SPHASE`、`KSDR`、`KTIM`、`T2LM`、`T12R`、`T1LM`、`TCMR`、`T2CUTOFF`、`T2_DIST`、`T2_DIST0`、`CMR_RAW_PHI`、`DEPT` 及张力/自然伽马等辅助通道。默认参数白名单包含 `CMR_TYPE`、`NMR_FLUID_MODEL`、`NWT`、`PT_V`、`WT_V`、`TCP_V`、`TCP`、`NECH_V`、`NCOMP`、`T2_MIN`、`T2_MAX`、多组含氢指数 `HI_*`、粘度/流体参数及井温、矿化度等。完整名单以 `SLB_DlisParse.cs:27-42` 为准。

白名单是「扫描到即勾选」：原始数据里没有同名曲线/参数时不产生行（`SLB_DlisParse.cs:96-106`）。

序列化统一使用 Newtonsoft.Json（`SLB_DlisParse.cs:19`、`SLB_DlisParse.cs:145-195`），与项目约定一致。

### 3.3 仪器模式识别原理

关键事实：四类样例文件的 `CMR_TYPE` 值全部是 `CMR-PLUS`，因此它不能作为首要判据，只能兜底；否则会把四类全部误判为 CMR-Plus（`SLB_DlisParseMode.cs:14-22`）。

`SLB_DlisParseMode.Detect(curveNames, parameters)`（`SLB_DlisParseMode.cs:47-132`）按以下优先级判定：

1. **`ARMTYPE_PPC2` 存在且非空** → `CMR-NG2`。这是 NG2 独有的双 PPC 标定标记（`:51-52`）。
2. **固件版本 `DSP_VERS` / `DHC_VERS`**：`DSP_VERS` 含 12 且含 100 → NG2；含 100 → NG；含 13 → CMR；含 14 → CMR-Plus。`DHC_VERS` 中 16+103 → NG2；103 → NG；17 → Plus；16 → CMR（`:138-161`）。数字按逗号/分号/空格/斜杠切分后精确匹配，避免 `12` 误命中 `121`（`:184-195`）。
3. **`TOOL_MAP*` 型号**：含 `NEXT-C` → NG2；`CMRT-F` → NG；`CMRT-B` → Plus（`:59-65`）。
4. **老 CMR 特征**：`KIT_VERS` 或 `HMCA_BOARD_TYPE` 存在、`PVER` 含 `14C0`、或 `TCP` 为标量且无 `ARMTYPE_PPC` → CMR（`:67-73`）。
5. **曲线特征**：存在 `T1_DIST` → NG；名称含 `PPC` 的曲线数 ≥ 40 → NG2（`:76-91`）。注意：`T1_DIST` 在这里只作为模式识别特征，不代表已实现 T2-T1 二维谱。
6. **类型参数兜底**：`CMR_TYPE` / `TOOL_TYPE` / `TOOLTYPE` / `INSTRUMENT_TYPE` / `ACQ_TYPE` 经 `NormalizeMode()` 规范化后匹配（`:93-109`、`:226-236`）。
7. **曲线组合兜底**：`ECHO_AMP_* + T2_DIST* + CMR_RAW_PHI + PPC` → Plus；`ECHO_AMP_* + T2_DIST*` → Plus；仅有 `CMR_RAW_PHI` → CMR（`:111-130`）。

返回值是四个模式常量之一，无法判定时返回空字符串（`SLB_DlisParseMode.cs:26-33`、`:131`）。

### 3.4 处理步骤（实际代码流程）

1. 用户在界面选择原始 DLIS 文件；`OutputFormatComboBox_SelectionChanged` 同步输出格式，并自动把工区扩展名改为对应后缀（`SLB_DlisParseWindow.xaml.cs:98-112`）。
2. 扫描 DLIS，填充曲线表与参数表；参数值以 Flow 文本形式保存在 `ParameterValues`（`SLB_DlisParseWindow.xaml.cs:166-169`）。
3. 调用 `SLB_DlisParseMode.Detect()` 自动识别仪器类型并写入 `InstrumentMode`（`:189-196`）。用户仍可在界面确认/修改。
4. 用户勾选需要保留的曲线/参数，可改输出名。
5. 执行转储：Wave 用 `WriteWaveValue`，Array 用 `WriteArrayValue`，普通曲线用 `WriteCurveValue`（`:346-353`）；参数按原 Flow 名写出（`:360-362`）。
6. 写本模块配置流 `SLB_DlisParse`（`:365`）。
7. 再次加载工区时，若缺少 `SLB_DlisParse` 流则拒绝（`SLB_DlisParseWindow.xaml.cs:239-247`）。

### 3.5 本模块产物

- 曲线：原始 DLIS 通道，类型保持 Curve / Wave / Array。
- Flow：`SLB_DlisParse`（配置） + 各原始参数同名 Flow（如 `NWT`、`NECH_V`、`PT_V`、`TCP_V`、`TCP`）。
- 下游：回波处理与 T2 反演都以 `SLB_DlisParse` 流作为「正常工区」判据。

---

## 4. 回波处理（CMR Echo Form）

### 4.1 功能定位

从原始回波正交分量 `ECHO_AMP_R` / `ECHO_AMP_X` 与孔隙度刻度曲线 `CMR_PHI_CONV` 生成标准回波串、相位角曲线，并按采集参数把回波拆分成多组、映射到 A/B/C/D/P 角色、派生 F=A−B。

代码位置：

- 参数类：`BasePar/Log/SLB/SLB_EchoPro.cs`
- 算法：`BaseAL/Logging/SLB/SLB_EchoProAlgorithm.cs`
- 界面：`Mrta.NMRStudio/ApplyModules/SLB/SLB_EchoProWindow.xaml` / `.cs`

### 4.2 采集参数解析规则

`TryResolveAcquisitionParameters()`（`SLB_EchoProAlgorithm.cs:101-186`）从工区 Flow 文本解析采集信息。规则由用户按真实 CMR-Plus DLIS 与 HERS2.5 源码最终确认（`SLB_EchoProAlgorithm.cs:15-20`）：

| Flow 参数  | 原始含义            | 解析规则                                         | 结果                       |
| -------- | --------------- | -------------------------------------------- | ------------------------ |
| `NWT`    | 每个子测量的回波组数      | 向量，每个元素就是组数，**不再 +1**                        | `NoG = Σ NWT[i]`         |
| `NECH_V` | 子测量 × 最大槽位数的回波数 | 行优先，第 `i` 行起点 `i × maxSlots`，每行取前 `NWT[i]` 个 | 各组 `NoE`                 |
| `PT_V`   | 等待时间，秒          | 同上切块后 ×1000                                  | 各组 `Tw`（ms）              |
| `TCP_V`  | 半回波间隔，微秒，槽位共享   | 子测量内第 `j` 组取 `TCP_V[j]`；缺失或 0 时用 `TCP` 标量兜底  | `Te = 原值 × 2 ÷ 1000`（ms） |
| `TCP`    | 标量半回波间隔，微秒      | 无 `TCP_V` 或槽位为 0 时兜底                         | `Te = 原值 × 2 ÷ 1000`（ms） |

真实样例：`NWT=[1,6,1,6]`（4 个子测量），`NECH_V` / `PT_V` 各 24 值，`TCP_V` 6 值，展开共 14 组（`SLB_EchoProAlgorithm.cs:20`、`:109-113`、`:141-175`）。`maxSlots = max(NWT)`，因此行起点是 0/6/12/18，不能连续按 `NWT[i]` 推进（`:141-143`）。

解析失败条件：缺少 `NWT` / `NECH_V` / `PT_V`、NWT 含非正数、无有效 `TCP_V` 且无 `TCP` 标量（`:110-134`）。

### 4.3 参数模型 `SLB_EchoPro`

Flow 名：`SLB_EchoPro`（`SLB_EchoPro.cs:22`）。

| 属性                | 默认值                                    | 可见性    | 说明                                         | 代码行              |
| ----------------- | -------------------------------------- | ------ | ------------------------------------------ | ---------------- |
| `InputCurves`     | `ECHO_AMP_R, ECHO_AMP_X, CMR_PHI_CONV` | public | 回波生成所需原始曲线                                 | `:30`、`:39-43`   |
| `OutputCurves`    | `ECHO_FORM`                            | public | 输出曲线名或前缀                                   | `:31`、`:46-50`   |
| `PhaseMode`       | `Shared`                               | public | Shared 输出 `PHAD`；Independent 输出 `PHAD01..` | `:32`、`:55-59`   |
| `InputEchoR`      | `ECHO_AMP_R`                           | public | 同相分量曲线，可重定向                                | `:33`、`:62-66`   |
| `InputEchoX`      | `ECHO_AMP_X`                           | public | 正交分量曲线，可重定向                                | `:34`、`:68-72`   |
| `InputPhiConv`    | `CMR_PHI_CONV`                         | public | 孔隙度刻度曲线，可重定向                               | `:35`、`:75-79`   |
| `EchoAcquisition` | 空 `EchoAcquisitionInfo`                | public | 从采集参数解析出的组信息，随 Flow 序列化                    | `:36`、`:86-90`   |
| `WorkspaceFile`   | 空                                      | public | 上游工区路径                                     | `:24`、`:93-97`   |
| `EchoFactor`      | `100f`                                 | public | 孔隙度刻度因子，小数转百分数取 100                        | `:25`、`:100-104` |
| `StartEcho`       | `2`                                    | public | 计算相位角起始回波号（从 1 起）                          | `:26`、`:107-111` |
| `EndEcho`         | `20`                                   | public | 计算相位角终止回波号                                 | `:27`、`:114-118` |
| `PhaseLevel`      | `2`                                    | public | 相位角深度叠加级别 1/2/3/4                          | `:28`、`:121-125` |
| `EchoLevel`       | `1`                                    | public | 回波深度叠加级别 1/2/3/4                           | `:29`、`:128-132` |

`ApplyAcquisition()`（`SLB_EchoPro.cs:145-216`）把解析结果写入 `EchoAcquisition`：

- 逐组计算 `GroupNo`、`NoE`、`Tw`、`Te`、`EchoOffset`（在全部展开序列中的起始采样点）。
- 子测量数 `SubMeasurementCount = max(subIndexes)+1`。
- 主采集选择：当 `echoTimeSampleCount > 0` 且存在多子测量时，取 `ΣNoE` 与该采样点数最接近的子测量为 `MainSubIndex`；否则全部视为主采集（`:173-193`）。
- 按主采集重算 `SplitOffset`（主采集内部从 0 开始累加）。NG2 必须用 `SplitOffset` 拆分，不能直接用 `EchoOffset`（`:195-215`、`:504-512`）。


### 4.4 编组角色

`EchoRole`（`SLB_EchoPro.cs:350-366`）：

| 数值 | 角色 | 曲线别名 | 判据 / 说明 |
|---|---|---|---|
| 0 | `None` | 无 | 不参与编组 |
| 1 | `A` | `ECHOA` | 标准组：Tw 最长、并列时 Te 最短；必需 |
| 2 | `B` | `ECHOB` | 短 Tw 组：Tw 最短、并列 Te 最短 |
| 3 | `C` | `ECHOC` | 长 Te 组：Te 最长、并列 Tw 最长 |
| 4 | `D` | `ECHOD` | 中间组：Tw 小于 A 且 Te 大于 A，取 Te 最大 |
| 5 | `P` | `ECHOP` | 粘土组：Te 最短 → Tw 最短 → NoE 最多 |
| 6 | `F` | `ECHOF` | 由 A−B 派生，不占物理采集组 |

最终角色由用户在界面确定；算法 `SuggestRoles()` 只给建议（`SLB_EchoProAlgorithm.cs:619-694`、`:532-544`）。用户 2026-12-13 明确：编组由 UI 定稿，算法不得覆盖（`EchoGroupInfo.Role` 注释 `SLB_EchoPro.cs:514-522`）。

### 4.5 相位角与回波生成算法

核心入口 `ProcessGroups()`（`SLB_EchoProAlgorithm.cs:416-567`）：

1. **拆分**：按每组 `SplitOffset` / `NoE` 从完整波形中切出该组 R/X，展平为「深度点 × 本组回波数」（`ExtractGroup()`，`:735-752`）。
2. **相位角 `NoPha`**：`NoPha = 4 × 2^(LevPha−1)`，上限 32，下限 1（`:444-450`）。
   - 共享模式：选回波数最多的组作参考（SNR 最高，`SelectPhaseReferenceGroup()` `:569-576`），算一套相位。
   - 独立模式：每组用自己的 R/X 各算一套。
3. **相位角公式**（`GetPhaD()`，`:325-361`）：
   - 相邻深度叠加点数 `noPha`，边界钳位到 0 与 `numLev−1`。
   - 在 `[NoEsta, NoEend]` 回波号内求 `sumR = ΣAVR`、`sumI = ΣAVI`。
   - `pha = atan2(sumI, sumR) × 180 / π`，负值加 360，得到 0–360°。
4. **回波深度叠加点数 `NoStk`**：`NoStk = 2 × 2^(LevStk−1)`，上限 8，下限 1（`:444-450`）。
5. **相位旋转**（`StretchAndRotate()`，`:366-399`）：相邻深度叠加平均后，按相位角旋转：
   - `ES = AVR × cos(pha) + AVI × sin(pha)`，虚部 `EN` 不写入标准回波。
6. **孔隙度刻度**（`:510-516`）：每个回波乘以 `CMR_PHI_CONV[深度] × EchoFactor`。
7. **派生 F=A−B**（`DeriveDifference()`，`:702-732`）：当 A、B 都已编组时：
   - `NoE_F = min(NoE_A, NoE_B)`；
   - `Tw_F = TwA − TwB`；
   - `Te_F = TeA`；
   - 同深度逐回波相减；A 或 B 首回波为空值（NaN 或 ≤ −9999）时该深度 F 整条写 `-9999`；
   - 主采集各组来自同一条 `ECHO_AMP` 波形、深度网格一致，因此不需要历史 MRIL 的深度起点偏移（`:697-700`）。

单组入口 `Process()`（`:269-319`）保留历史 `CMREchoFormProcess` 口径，供单点/单组复用；整井多组走 `ProcessGroups()`。

### 4.6 本模块产物

| 类型 | 名称 | 说明 | 代码依据 |
|---|---|---|---|
| Wave | `ECHO01`、`ECHO02`… | 每组一条刻度后标准回波串 | `SLB_EchoPro.cs:245-249`、`SLB_EchoProWindow.xaml.cs:606-608` |
| Wave | `ECHOA` / `ECHOB` / `ECHOC` / `ECHOD` / `ECHOP` | 按角色追加的别名曲线 | `SLB_EchoPro.cs:257-273`、`:297-315` |
| Wave | `ECHOF` | A、B 均编组时派生 | `SLB_EchoProWindow.xaml.cs:620-623` |
| Curve | `PHAD` 或 `PHAD01..nn` | 共享一套或组间独立相位角 | `SLB_EchoPro.cs:275-295`、`SLB_EchoProWindow.xaml.cs:633-636` |
| Flow | `SLB_EchoPro` | 完整配置 + `EchoAcquisition` + 用户编组 | `SLB_EchoProWindow.xaml.cs:647` |

`GetEchoOutputNames()` 在每组 `ECHO01..nn` 之后追加角色别名，A/B 同时存在才追加 `ECHOF`（`SLB_EchoPro.cs:297-315`）。

---

## 5. T2 谱反演（一维）

### 5.1 输入契约与模块参数

算法契约：`bool Solve(EchoBase echo, UserPars_NMR1D_Invresion pars)`（`IInversionSolver1D.cs:23`）。结果直接写回 `pars.XScaleResult`、`pars.XAmpResult`、`pars.CHI`、`pars.SNR`、`pars.Success`、`pars.Message`，拟合回波写入 `echo.EchoFit`；不再单独定义 `Inversion1DResult`（`FastSpectSolver1D.cs:19-20`）。

测井模块参数类 `T2InversionPro`（`BasePar/Log/T2InversionPro.cs`）：
- Flow 名 `T2InversionPro`（`:21`）。
- 薄封装内嵌 `UserPars_NMR1D_Invresion_log Parameters`（`:29-33`），界面仍绑定内嵌对象。
- `LoadFromJson()` 兼容旧格式：旧 Flow 顶层直接是算法参数、无 `Parameters` 节点时反序列化后包装（`:52-65`）。

测井参数关键点（`UserPars_NMR1D_Invresion_log.cs`）：

| 属性 | 默认值 | 可见性 | 说明 | 代码行 |
|---|---|---|---|---|
| `WaveNames` | 空列表 | public | 参与反演的回波曲线名集合，界面默认选工区中存在的 A/B/C/D/P/F | `:40-48` |
| `WaveName` | 空 | public | 历史单回波名，兼容旧 Flow | `:30-38` |
| `DistName` | `DIST` | public | T2 谱输出名基 | `:50-56` |
| `FitName` | `FECHO` | public | 拟合回波输出名基 | `:58-64` |
| `PorosityCutoff` | `-9999` | public | 孔隙度截止值，空值用 -9999 | `:66-72` |

通用布点与正则化（`UserPars_NMR1D_Invresion.cs` / `UserPars.cs`）：

| 属性 | 默认值 | 可见性 | 说明 | 代码行 |
|---|---|---|---|---|
| `XMin` | `0.3f`（测井） | public | T2 布点最小值，ms | `UserPars_NMR1D_Invresion_log.cs:20-28`、`UserPars_NMR1D_Invresion.cs:158-164` |
| `XMax` | `3000f`（测井） | public | T2 布点最大值，ms | 同上 `:166-172` |
| `XNoCount` | `30`（测井） | public | 实际布点数 | `UserPars_NMR1D_Invresion.cs:184-189` |
| `Alfa` | `0.5f` | public | 正则化 / 平滑因子，越大越平滑 | `UserPars.cs:98-104` |
| `SNRSelectNo` | `3`（Normal） | public | 七级档位，setter 联动 Alfa | `UserPars.cs:61-96` |
| `IsBoundaryConstraint` | `true`（测井） | public | true 对应原版 `DistLimit=1`，谱两端强制为 0 | `UserPars_NMR1D_Invresion.cs:67-73` |
| `StartEchoNo_ALL` | `1`（测井） | public | 参与反演的起始回波号 | `UserPars_NMR1D_Invresion.cs:91-97` |

七级 Alfa 对应关系（`UserPars.cs:75-93`）：

| 档位 | 文本 | Alfa |
|---|---|---|
| 0 | Very Very High | 0.04 |
| 1 | Very High | 0.1 |
| 2 | High | 0.3 |
| 3 | Normal | 0.5 |
| 4 | Low | 0.7 |
| 5 | Very Low | 0.9 |
| 6 | Very Very Low | 2.0 |

### 5.2 上游元数据的唯一来源

反演窗口的 TE / TW / NoE **只读 `SLB_EchoPro` 流**，不再解析 NWT 等原始采集参数（`T2InversionWindow.xaml.cs:187-239`）。原因：回波生成时已经把用户定稿的编组、角色及 TE/TW/NoE 写入该流；用户 2026-12-13 明确要求去掉从原始采集参数二次推断的逻辑。

F=A−B 的元数据按 A/B 派生（`T2InversionWindow.xaml.cs:222-235`）：`Te=TeA`、`Tw=TwA−TwB`、`NoE=min(NoEA,NoEB)`，与回波算法口径一致。

### 5.3 反演算法原理（FastSpect）

`FastSpectSolver1D`（`BaseAL/Common/Inversion/FastSpectSolver1D.cs`）移植自 HERS2.5 `SpectAL.FastSpect`，采用非负约束 + Tikhonov 正则的 BRD 求解，流程：

1. **取回波**：优先 `EchoAmpCal`，否则 `EchoAmp`；`NoE = min(echo.NoE, amp.Length)`，少于 3 点失败（`:37-46`）。
2. **SNR 估计**：`EchoSnrCalculator.EstimateSnr()` 对相邻回波一阶差分消趋势，用 MAD 稳健估计噪声，`noiseSigma = 1.4826 × MAD / √2`，`SNR = max(valid) / noiseSigma`；无效应返回 `-9999`（`EchoSnrCalculator.cs:26-44`）。不再使用独立噪声回波，也不做 SNR→Alfa 换算（`FastSpectSolver1D.cs:16-18`）。
3. **对数布点**（`:111-114`）：`Δ = log10(T2Max/T2Min)/(NoC−1)`，`T2[i] = T2Min × 10^(iΔ)`。
4. **核矩阵**（`:116-151`）：`C[k,i] = exp(−t_k/T2_i)`，`bata < −20` 时置 0 防下溢；`A = CᵀC`。`t_k = TE × (NoEStart + k)`。
|  |  |  |
| --- | --- | --- |
5. **增广矩阵**（`:162-183`）：`AA = [A + Alfa·I | CᵀY ; YᵀC | YᵀY]`，`Y` 为参与反演的回波幅度。
6. **非负求解**（`:185-193`）：`REVMAX()` 用 Gauss-Jordan 选主元 `SWP()` 求解，`DistLimit=1` 时谱两端强制为 0，解向量负值截断为 0。
7. **正演与偏差**（`:195-206`）：`FECHO[i] = Σ DIST[j]·CR[i,j]`；`CHI = sqrt(Σ(Y−FECHO)² / (L−1))`，`L = NoE − IOff` 为参与反演的有效回波数。
8. **结果写回**（`:79-97`）：`XScaleResult`、`XAmpResult`、`CHI`、`SNR`、`Success`、`Message`、`echo.EchoFit`、`echo.SNR`。

与原版的稳健性差异（`FastSpectSolver1D.cs:13-21`）：
- 矩阵按 `NoE / NoC` 动态分配，不受原版 3000×100 上限约束；
- `CHI` 只对 `L` 个有效回波累计；
|  |  |  |
| --- | --- | --- |
- `SWP()` 在主元 |c| < 1e-12 时直接返回，避免除零 NaN；
- 空值规则遵守项目约定，不使用 NaN。

### 5.4 界面处理流程

`T2InversionWindow` 支持单点测试与多组整井反演：

- 加载工区时检查 `SLB_DlisParse` 流（`T2InversionWindow.xaml.cs:112-118`），读取自身 Flow（`:120`），从 `SLB_EchoPro` 流补元数据（`:188-239`）。
- 输入回波限定 `ECHOA/B/C/D/P/F` 六个复选框，工区不存在者禁用，ECHOA 强制选（`:41-44`、`:132-143`、`:394-400`）。
- 输出名基 `DIST` / `FECHO` 只读：实际名称 = 名基 + 组后缀。`SuffixOf()` 对 `ECHOA/B/C/D/P/F` 取 `A/B/C/D/P/F`，其余用 `01/02…`（`:493-503`）。
- 整井多组：`RunBatch()` 逐组逐深度切片（`:771-886`），每组每条深度构造 `EchoCPMG` 并调用求解器（`:824-843`）；写出 `DIST*` / `FECHO*` Wave（`:868-873`）和 `T2InversionPro` Flow（`:874`）。
- 全部深度失败时不写任何曲线（`:861-864`）。

### 5.5 本模块产物

| 类型 | 名称 | 时间维 | 说明 |
|---|---|---|---|
| Wave | `DISTA` / `DISTB` / `DISTC` / `DISTD` / `DISTP` / `DISTF` | `NoC` | 每组逐深度 T2 谱，失败深度 -9999 |
| Wave | `FECHOA` / `FECHOB` / … | `NoE` | 每组逐深度拟合回波，失败深度 -9999 |
| Flow | `T2InversionPro` | — | 模块配置，供 T2 谱分析读取名基与布点 |

---

## 6. T2 谱分析（孔隙度 / 束缚水 / 渗透率）

### 6.1 功能定位

由上游一维反演输出的 T2 谱逐深度计算总/有效/可动/束缚孔隙度、粘土束缚与毛管束缚孔隙度、束缚水饱和度、T2 对数均值、三种渗透率以及 7 个多截止值下的区间孔隙度。

代码位置：
- 参数类：`BasePar/Log/T2AnalysisPro.cs`、`BasePar/Analysis/T2AnalysisPars.cs`（命名空间 `Mrta.BasePar.Analysis`，测井/实验共用）
- 算法：`BaseAL/Logging/T2AnalysisAlgorithm.cs`、`T2AnalysisResult.cs`、`T2CutoffFinder.cs`
- 界面：`Mrta.NMRStudio/ApplyModules/LogCommon/T2AnalysisWindow.xaml` / `.cs`

历史算法参考：`F:/AIWorkspace/MRTALabAPI-Temp/NMROS/Common/NMRAL/AL_Log/ParanAL.cs`（`ParanProacess` 等，`T2AnalysisAlgorithm.cs:12`）。参考代码属于历史工程，本文只记录已移植进本仓库的口径。

### 6.2 输入契约

- 谱曲线：上游 `DIST*` Wave，读取方式 `op.ReadWave()` + `curve.Values`，不能按一维 Curve 读（`T2AnalysisWindow.xaml.cs:447`、`:631`）。
- 布点：NoC / T2Min / T2Max 自动从 `T2InversionPro` Flow 取，界面只读（`T2AnalysisWindow.xaml.cs:241-247`；XAML `:43-53`）。
- 谱下拉：优先由上游 Flow 的 `DistName` + `WaveNames` 还原实际谱名（`DISTA` / `DISTB` / `DISTF`），只列工区中存在的 Wave；无上游流时回退名基前缀扫描（`T2AnalysisWindow.xaml.cs:148-213`）。
- 单点测试深度默认 = 所选谱曲线顶深与底深的中心值（`T2AnalysisWindow.xaml.cs:229-238`）。
- T2C 输入曲线：仅方式 3 使用，一维 Curve 列表（`T2AnalysisWindow.xaml.cs:199`、`:209-212`）。

### 6.3 参数模型

`T2AnalysisPro`（`T2AnalysisPro.cs`）：
- Flow 名 `T2AnalysisPro`（`:19`）。
- 内嵌 `T2AnalysisPars Parameters`（`:21-28`），与 `T2InversionPro` 同构的薄封装。
- `LoadFromJson()` 兼容顶层直接是 `T2AnalysisPars` 字段的旧 JSON（`:46-59`）。
- 工厂 `T2AnalysisParsFactory.CreateDefault()` 生成一条 `[-9999, 10000)` 的全井默认分段（`:72-84`）。

全局参数（`T2AnalysisPars.cs`）：

| 属性 | 默认值 | 可见性 | 说明 | 代码行 |
|---|---|---|---|---|
| `SpectrumCurve` | `DISTA` | public | 输入 T2 谱曲线名 | `:29-35` |
| `NoC` | 30 | public | T2 谱布点数，与上游一致 | `:61-67` |
| `T2Min` / `T2Max` | 0.3 / 3000 ms | public | T2 布点范围 | `:69-83` |
| `CutoffMethod` | `Constant` | public | T2C 方式：0 常数 / 1 波谷 / 2 T2LM 经验式 / 3 输入曲线 | `:87-93`、`:293-303` |
| `CutoffInputCurve` | `T2C` | public | 方式 3 的曲线名 | `:95-101` |
| `HydrogenCorrection` | `AllPorosity` | public | 含氢校正范围：全孔隙度 / 有效孔隙度 / 仅可动 | `:103-109`、`:305-314` |
| `PermeabilityPorosity` | `Effective` | public | 渗透率用有效孔隙度或总孔隙度 | `:111-117`、`:316-323` |
| `BFVMN` | 2 | public | 孔隙度下限，低于此值不做分母 | `:119-125` |
| `PorT2LMn` | 0.1 | public | T2LM 计算孔隙度阈值 | `:127-133` |
| `LevSmooth` | 3 | public | 深度平滑点数，钳位 1–15 | `:135-141` |
| `CutoffBins` | 1,3,10,33,100,300,1000 | public | 7 个多截止值，把谱切成 8 个区间 | `:143-149` |

分段表 `T2SpectrumSegItem`（`T2AnalysisPars.cs:225-290`），按 `[TopDepth, BotDepth)` 匹配：

| 属性 | 默认值 | 可见性 | 说明 | 代码行 |
|---|---|---|---|---|
| `TopDepth` / `BotDepth` | 0 / 10000 | public | 段深度范围，左闭右开 | `:227-232` |
| `HIndex` | 1 | public | 含氢指数 HI，`Conv = 1 / HI` | `:234-236` |
| `T2C` | 33 ms | public | 常数方式 T2 截止值 | `:238-240` |
| `T2CC` | 3 ms | public | 粘土束缚 T2 截止值 | `:242-244` |
| `T2CMin` / `T2CMax` | 0.3 / 1000 ms | public | 波谷/经验式结果钳位范围 | `:246-252` |
| `SBVIFA` | 0.04 | public | 频谱法束缚水权重：`1/(SBVIA×T2+1)` | `:254-256` |
| `SDRA/B/C` | 40 / 4 / 2 | public | SDR 系数 | `:258-266` |
| `TIMA/B/C` | 2 / 4 / 2 | public | TIM 系数 | `:268-276` |
| `STCA/B/C/D` | 2 / 4 / 2 / 2 | public | STC(Coates) 系数 | `:278-289` |

输出名可自定义，留空表示不输出（`T2AnalysisPars.cs:152-206`）。默认名与含义见 `T2AnalysisResult.cs:52-70` 和本文 6.7 节。


### 6.4 两遍处理流程

`T2AnalysisAlgorithm.Process(float[] dist, int depthCount, T2AnalysisPars pars, float[]? cutoffInput)`（`T2AnalysisAlgorithm.cs:47-48`）：

1. 输入校验：`dist.Length ≥ depthCount × noC`，否则失败（`:56-62`）。
2. 生成对数 T2 轴：`T2[i] = T2Min × 10^(i×log10(T2Max/T2Min)/(noC−1))`（`:239-246`）。
3. **第一遍：定 T2C 与全谱 T2LM**（`:79-121`）：
   - `TPOR = Σ DIST[i]`（`:249-254`）；
   - `T2LM = exp(Σ DIST[i]·ln(T2[i]) / Σ DIST[i])`，只在 `[T2CMn,T2CMx]` 内累加，区间孔隙度 ≤ `PorT2LMn` 时回退下界或上一深度（`:260-273`、`:88`）；
   - 四种 T2C：
     - `Constant`：取分段表 `T2C`；
     - `ValleySearch`：`T2CutoffFinder.Compute()` 从波峰/波谷求截止值，NaN 时回退 `T2C`；之后按 `LevSmooth`、`LevSmooth+2`、`LevSmooth+2` 三轮平滑；
     - `T2LMEmpirical`：`0.2398·lg³ + 2.9776·lg² + 9.0339·lg − 0.5217`，其中 `lg=log10(T2LM)`，下限 0.3，之后 `LevSmooth` 一轮平滑；
     - `InputCurve`：直接取 `cutoffInput[n]`，缺失时回退 `T2C`；
   - 波谷/经验式结果都钳位到 `[T2CMin,T2CMax]`（`:90-121`）。
4. **第二遍：算分量、饱和度、渗透率、多截止值**（`:123-208`）：
   - `PMT = TPOR`；
   - 束缚权重 `GetBviWeight()`：`T2 < T2C` 的 bin 权重 1，跨截止值 bin 按对数距离插值 `log(cut/T2[i]) / log(T2[i+1]/T2[i])`；截止值超出布点范围时全 0 或全 1（`:279-296`）；
   - `PMB = Σ weight·DIST`，`PMF = PMT − PMB`；
   - 用 `T2CC` 求 `PMCL`，`PMCC = PMB − PMCL`，`PME = PMT − PMCL`（`:136-145`）；
   - 含氢校正三档（`:147-169`）：
     - `AllPorosity`：PMF/PME/PMCC/PMCL/PMT 全部 `× Conv`；
     - `EffectivePorosity`：PMF/PMCC/PME `× Conv`，`PMB = PMCC + PMCL`，`PME` 不再二次乘；
     - `MovableOnly`：仅 PMF `× Conv`，`PME = PMF + PMCC`，`PMT = PME + PMCL`；
   - `SWB = PMB/PMT×100`（`PMT > BFVMN` 否则 100）；频谱法权重 `1/(SBVIFA×T2+1)` 得 `SWBF`（`:171-175`）；
   - `T2LMF` 在 `[cut, T2Max]` 求，`T2LMB` 在 `[T2Min, cut]` 求，孔隙度低于阈值时沿用上一深度（`:177-181`）；
   - 渗透率：`por/porb` 按 `PermeabilityPorosity` 选有效或总孔隙度口径（`:183-194`），然后调用三个模型（`:306-329`）：
     - `KSDR = A1 × (POR/100)^A2 × T2LM^A3`
     - `KTIM = A1 × 10000 × (POR/100)^B2 × (PORF/PORB)^B3`
     - `KSTC = A1 × 10000 × (POR/100)^B2 × T2LM^B3 × (PORF/PORB)^B4`
     - `POR < Epi(0.05)` 时返回 `PermMin=0.001`；结果钳位 `[0.001, 100000]`；
   - 7 个 `CutoffBins` 各求一组 `PMBn` / `PMFn`（`:200-206`）。
5. 末尾对 14 条主曲线及所有 `PMBn/PMFn` 做滑动平均深度平滑，边界钳位（`:210-220`、`:390-411`）。
6. `Success = validCount > 0`；全无效谱返回 `Success=false`（`:230-234`）。

波谷搜索器 `T2CutoffFinder` 为 internal 类，移植自 `ParanAL.cs` 的 `peaksandtroughs / T2cutoff / T2CUT_bin`，保留原判据与阈值，数组下标从 1 起的约定在内部维持；无波峰返回 NaN 由调用方回退常数（`T2CutoffFinder.cs:5-13`、`:25-33`）。

### 6.5 单点测试与整井执行

- 单点测试：按所选深度从谱 Wave 中切一个深度的 `noC` 点，调用同一 `Process()`（单点 pars 由 `CloneForSingle()` 调整分段深度基准），左图显示对数横坐标 T2 谱，右侧列出全部输出曲线在该深度的值（`T2AnalysisWindow.xaml.cs:447-496`、`:512-550`）。
- 整井执行：`RunBatch()` 读取所选谱 Wave，按曲线真实顶深/间距覆盖 `pars.TopDepth/DepthSpacing/BottomDepth`，使分段深度与曲线对齐（`:631-648`）；计算后逐条 `WriteCurveValue()` 写一维曲线，并写 `T2AnalysisPro` Flow（`:665-673`）。

### 6.6 输出曲线清单

`T2AnalysisResult.BuildNamedOutputs()`（`T2AnalysisResult.cs:49-72`）生成的默认曲线：

| 默认名 | 含义 | 默认名 | 含义 |
|---|---|---|---|
| `T2CV` | T2 截止值 | `T2LM` | 全谱 T2 对数均值 |
| `PMT` | 总孔隙度 | `T2LMF` | 可动部分 T2 对数均值 |
| `PME` | 有效孔隙度 | `T2LMB` | 束缚部分 T2 对数均值 |
| `PMF` | 可动流体孔隙度 | `KSDR` | SDR 渗透率 |
| `PMB` | 束缚流体孔隙度 | `KTIM` | TIM 渗透率 |
| `PMCL` | 粘土束缚孔隙度 | `KSTC` | STC(Coates) 渗透率 |
| `PMCC` | 毛管束缚孔隙度 | `PMB1..PMB7` | 7 个截止值下的束缚孔隙度 |
| `SWB` | 束缚水饱和度 | `PMF1..PMF7` | 7 个截止值下的可动孔隙度 |
| `SWBF` | 频谱法束缚水饱和度 | — | — |

合计 15 条主曲线 + 7 条 `PMB*` + 7 条 `PMF*` = 29 条（名称留空则相应减少）。单据输出按 `KeyValuePair<string, float[]>` 返回，写工区时再逐条落盘。

---

## 7. 多维回波组合【预留位置】

### 7.1 当前状态

仓库内没有该模块的参数类、算法类、窗口类或主界面入口；没有独立 Flow 名。已检索到的 `T2-T1` / `二维谱` 字样只出现在说明文档的「尚未实现」条目中（见第 1.1 节依据）。因此本章只保留位置，不把任何规划内容写成已实现能力。

### 7.2 可复用的已实现数据基础

| 已有产物 | 来源 | 可作为本模块输入的理由 | 状态 |
|---|---|---|---|
| `ECHOA` / `ECHOB` / `ECHOC` / `ECHOD` / `ECHOP` / `ECHOF` Wave | 回波处理模块 | 已按角色拆分、相位旋转、孔隙度刻度，深度网格一致 | 已实现 |
| `SLB_EchoPro` Flow | 回波处理模块 | 含各组 NoE / Tw / Te / Role / SplitOffset | 已实现 |
| `ECHO01..nn` Wave | 回波处理模块 | 原始采集顺序的每组回波，可用 `SplitOffset` 对齐 | 已实现 |

### 7.3 占位契约【待确认】

| 项目 | 当前状态 | 说明 |
|---|---|---|
| 参数类 | 未实现 | 是否放 `Mrta.BasePar.Log.SLB`、是否继承 `ObservableObject`【待确认】 |
| Flow 名 | 未实现 | 建议沿用类型名，但尚未创建【待确认】 |
| 算法类 | 未实现 | 组合策略（按角色 / 按 Tw-Te 分组 / 按子测量）【待确认】 |
| 输入曲线 | 未实现 | 预计来自 `ECHO*` Wave，具体组合规则【待确认】 |
| 输出 | 未实现 | 输出波形维度、命名、是否写 Flow【待确认】 |
| UI 入口 | 未实现 | 是否单独卡片、是否复用 `SlbCurveParamView`【待确认】 |
| 动画区 / 二维码位 | 未实现 | 按 SLB 模块约定，后续 UI 必须预留（用户 2026-12-12 明确） |

实现本模块前须先由用户确认输入输出与 UI 参考，遵守「一次只做一个模块、先给 UI 和参数类参考、多沟通再动手」的约定。

---

## 8. T2-T1 二维谱反演【预留位置】

### 8.1 当前状态

仓库内没有二维谱求解器、二维参数类、二维反演窗口或 Flow。唯一与 T1 相关的已实现点是模式识别：`SLB_DlisParseMode.Detect()` 把 `T1_DIST` 曲线当作 CMR-NG 的特征（`SLB_DlisParseMode.cs:84`），这只是代际识别，不构成 T1 谱或二维谱数据。

`BasePar/项目设计说明.md:90`、`BaseAL/项目设计说明.md:15`、`Mrta.NMRStudio/项目设计说明.md:128` 均标注二维谱反演尚未实现。

### 8.2 规划原理【待确认，非现状】

以下是二维反演的一般原理，仅作为后续实现时的参考框架，不代表本仓库已有代码：

- 一维 T2 核：`exp(−t/T2)`（见 `FastSpectSolver1D.cs:138-149`）。
- 二维 T1-T2 核通常是两维张量积：`K(t,τ;T2,T1) = exp(−t/T2) × [1 − exp(−τ/T1)]`（具体极化模型【待确认】）。
- 未知量是二维谱 `F(T2,T1)`，求解是非负二维反演（NNLS / BRD 扩展），正则化方式与一维 `Alfa` 是否复用【待确认】。
- 输入应来自第 7 章多维回波组合产物；输出二维谱的存储方式（Wave 时间维展平 / Array / 自定义二进制）【待确认】。

### 8.3 占位契约【待确认】

| 项目 | 当前状态 | 说明 |
|---|---|---|
| 参数类 | 未实现 | T2 布点可复用一维上游；T1 布点范围/点数【待确认】 |
| 求解器 | 未实现 | 是否扩展 `IInversionSolver1D` 或新建二维接口【待确认】 |
| Flow 名 | 未实现 | 【待确认】 |
| 输入 | 未实现 | 来自多维回波组合的波形与元数据【待确认】 |
| 输出 | 未实现 | 二维谱矩阵命名、维度、单位【待确认】 |
| 单点测试 | 未实现 | 是否显示二维谱热力图；若绘制须显式设 `HeatMapSeries.Interpolate = true`（用户 2026-12-11 约定）【待确认】 |
| UI 入口 | 未实现 | 【待确认】 |

---

## 9. T2-T1 二维谱分析【预留位置】

### 9.1 当前状态

仓库内没有二维谱解释算法、参数类或窗口。现有 T2 谱分析只处理一维谱（`T2AnalysisAlgorithm.Process(float[] dist, …)`，`T2AnalysisAlgorithm.cs:47-48`），不能直接套用到二维谱。

### 9.2 规划范围【待确认，非现状】

有待用户确认后再定：

| 项目 | 当前状态 | 说明 |
|---|---|---|
| 输入 | 未实现 | 第 8 章二维谱产物【待确认】 |
| 参数类 | 未实现 | 二维截止值、T1/T2 分区、含氢校正、渗透率模型是否复用一维参数【待确认】 |
| 输出 | 未实现 | 孔隙度分量、T1/T2 均值、流体识别、渗透率等二维解释曲线清单【待确认】 |
| 算法 | 未实现 | 二维谱积分区域与权重公式【待确认】 |
| Flow / UI | 未实现 | 【待确认】 |

实现时仍须遵守：空值 `-9999`、曲线名可自定义、参数类放 `Mrta.BasePar.Log` 或 `Mrta.BasePar.Log.SLB`（具体位置【待确认】）、UI 预留动画区与二维码位。

---

## 10. 参数流（Flow）与曲线命名契约

### 10.1 Flow 一览

| Flow 名 | 写入方 | 内容 | 读取方 |
|---|---|---|---|
| `SLB_DlisParse` | 数据解析窗口 `SLB_DlisParseWindow.xaml.cs:365` | 源文件/工区/仪器模式/输出格式/勾选清单 | 回波处理、T2 反演的工区判定 |
| `SLB_EchoPro` | 回波处理窗口 `SLB_EchoProWindow.xaml.cs:647` | 相位/叠加/刻度参数 + `EchoAcquisition`（含角色） | T2 反演读取 TE/TW/NoE |
| `T2InversionPro` | T2 反演窗口 `T2InversionWindow.xaml.cs:874` | `UserPars_NMR1D_Invresion_log`（名基、布点、Alfa 等） | T2 谱分析读取谱名与布点 |
| `T2AnalysisPro` | T2 分析窗口 `T2AnalysisWindow.xaml.cs:672` | `T2AnalysisPars`（分段表、T2C 方式、输出名等） | 后续模块【待确认】 |

原始 DLIS 参数（如 `NWT`、`NECH_V`、`PT_V`、`TCP_V`、`TCP`）由数据解析模块按原名写成 Flow（`SLB_DlisParseWindow.xaml.cs:360-362`），供回波处理模块解析采集信息（`SLB_EchoProWindow.xaml.cs:428-460`）。

### 10.2 曲线命名规则

| 前缀 / 名称 | 产生模块 | 规则 | 代码依据 |
|---|---|---|---|
| `ECHO01..nn` | 回波处理 | 按采集顺序，从 1 起两位编号 | `SLB_EchoPro.cs:245-249` |
| `ECHOA/B/C/D/P` | 回波处理 | 按用户定稿角色追加别名 | `SLB_EchoPro.cs:297-315`、`:318-330` |
| `ECHOF` | 回波处理 | A、B 均编组时派生 | `SLB_EchoPro.cs:272-273`、`:314` |
| `PHAD` / `PHAD01..` | 回波处理 | Shared 一套 / Independent 每组一套 | `SLB_EchoPro.cs:275-295` |
| `DIST*` | T2 反演 | `DistName` + 组后缀（A/B/C/D/P/F 或 01/02…） | `T2InversionWindow.xaml.cs:500-503`、`:854` |
| `FECHO*` | T2 反演 | `FitName` + 组后缀 | 同上 `:855` |
| T2 分析输出 | T2 分析 | 参数类自定义名，留空不输出；多截止值 = 前缀 + 序号 | `T2AnalysisPars.cs:152-206`、`T2AnalysisResult.cs:49-72` |

### 10.3 兼容性

- `T2InversionPro.LoadFromJson()` 兼容旧 Flow（顶层无 `Parameters` 节点）：`T2InversionPro.cs:52-65`。
- `T2AnalysisPro.LoadFromJson()` 同样兼容旧顶层参数格式：`T2AnalysisPro.cs:46-59`。
- `UserPars_NMR1D_Invresion_log.WaveName` 保留历史单回波名，新配置以 `WaveNames` 为准：`UserPars_NMR1D_Invresion_log.cs:30-48`。
- T2 谱下拉读取上游 Flow 时，若 `WaveNames` 为空则回退 `WaveName`，再回退 `DISTA`；名字对不上工区 Wave 时回退名基前缀扫描：`T2AnalysisWindow.xaml.cs:148-213`。

---

## 11. 数据约定、错误处理和兼容性

| 场景 | 约定 | 代码依据 |
|---|---|---|
| 空值 | 测井数据统一 `-9999`，不用 NaN | `T2AnalysisAlgorithm.cs:19`、`EchoSnrCalculator.cs:19` |
| 反演失败深度 | 谱与拟合回波整段填 `-9999`，不写部分结果 | `T2InversionWindow.xaml.cs:819-820`、`:861-864` |
| T2 分析失败谱 | 跳过该深度；全部无效时 `Success=false` 且不写曲线 | `T2AnalysisAlgorithm.cs:84`、`:129`、`:230-234` |
| 工区前置条件 | 回波处理 / T2 反演要求 `SLB_DlisParse` 流存在 | `SLB_EchoProWindow.xaml.cs:323-328`、`T2InversionWindow.xaml.cs:112-118` |
| 元数据来源 | T2 反演 TE/TW/NoE 只读 `SLB_EchoPro` 流，不再解析原始采集参数 | `T2InversionWindow.xaml.cs:187-239` |
| 主采集选择 | NG2 多子测量按 `SplitOffset` 拆分，不直接用 `EchoOffset` | `SLB_EchoPro.cs:173-215`、`:504-512` |
| 深度对齐 | T2 分析整井执行以谱曲线真实 TopDepth/DepthSpacing 覆盖参数 | `T2AnalysisWindow.xaml.cs:645-648` |
| 属性通知 | 参数类继承 `ObservableObject`，setter 用 `SetField` | `SLB_DlisParse.cs:21`、`SLB_EchoPro.cs:19`、`T2AnalysisPars.cs:18` |
| 序列化 | 统一 Newtonsoft.Json，不使用 System.Text.Json | `SLB_DlisParse.cs:19`、`T2InversionPro.cs:3`、`T2AnalysisPro.cs:3` |
| 数组 / 集合默认 | 数组默认 `Array.Empty<T>()`，集合默认空集合，避免 null | `UserPars_NMR1D_Invresion.cs:191-221` 等 |

文件写入冲突：回波处理窗口注释明确指出，同一 MRTA 文件被当前 `MRTAOperator` 占用时另开实例会因 `FileShare.Read` 冲突失败，因此配置 Flow 必须复用已打开的 operator 写入（`SLB_EchoProWindow.xaml.cs:645-647`）。

---


## 12. 代码位置索引

| 层次 | 文件 | 命名空间 / 类型 | 主要职责 |
|---|---|---|---|
| BasePar | `BasePar/Log/SLB/SLB_DlisParse.cs` | `Mrta.BasePar.Log.SLB.SLB_DlisParse` | 数据解析配置、默认白名单、JSON 持久化 |
| BasePar | `BasePar/Log/SLB/SLB_EchoPro.cs` | `Mrta.BasePar.Log.SLB.SLB_EchoPro`、`EchoRole`、`EchoAcquisitionInfo`、`EchoGroupInfo` | 回波处理配置、采集信息、角色与输出命名 |
| BaseAL | `BaseAL/Logging/SLB/SLB_DlisParseMode.cs` | `Mrta.BaseAL.Logging.SLB.SLB_DlisParseMode` | CMR 代际识别 |
| BaseAL | `BaseAL/Logging/SLB/SLB_EchoProAlgorithm.cs` | `Mrta.BaseAL.Logging.SLB.SLB_EchoProAlgorithm` 及结果类型 | 采集解析、相位角、叠加旋转、刻度、编组建议、F=A−B |
| BasePar | `BasePar/Log/T2InversionPro.cs` | `Mrta.BasePar.Log.T2InversionPro` | T2 反演模块 Flow 与参数包装 |
| BasePar | `BasePar/Inversion/UserPars.cs` | `Mrta.BasePar.Inversion.UserPars` | Alfa / SNRSelectNo / CHI 等通用反演参数 |
| BasePar | `BasePar/Inversion/UserPars_NMR1D_Invresion.cs` | 同名类型 | 一维反演通用参数与结果写回字段 |
| BasePar | `BasePar/Inversion/UserPars_NMR1D_Invresion_log.cs` | 同名类型 | 测井场景名基、回波集合、布点默认值 |
| BaseAL | `BaseAL/Common/Inversion/FastSpectSolver1D.cs` | `Mrta.BaseAL.Common.Inversion.FastSpectSolver1D` | BRD/Tikhonov 非负一维反演 |
| BaseAL | `BaseAL/Common/Inversion/EchoSnrCalculator.cs` | `Mrta.BaseAL.Common.Inversion.EchoSnrCalculator` | 回波 SNR 稳健估计 |
| BasePar | `BasePar/Log/T2AnalysisPro.cs` | `Mrta.BasePar.Log.T2AnalysisPro`、`T2AnalysisParsFactory` | T2 分析模块 Flow 与默认分段 |
| BasePar | `BasePar/Analysis/T2AnalysisPars.cs` | `Mrta.BasePar.Analysis.T2AnalysisPars`、`T2SpectrumSegItem`、三个枚举 | T2 分析参数、分段表、枚举（测井/实验共用） |
| BaseAL | `BaseAL/Logging/T2AnalysisAlgorithm.cs` | `Mrta.BaseAL.Logging.T2AnalysisAlgorithm` | 两遍 T2 谱解释算法 |
| BaseAL | `BaseAL/Logging/T2AnalysisResult.cs` | `Mrta.BaseAL.Logging.T2AnalysisResult` | 29 条结果与命名输出 |
| BaseAL | `BaseAL/Logging/T2CutoffFinder.cs` | `Mrta.BaseAL.Logging.T2CutoffFinder` | 波谷搜索 T2C |
| UI | `Mrta.NMRStudio/ApplyModules/SLB/SLB_DlisParseWindow.xaml(.cs)` | `Mrta.NMRStudio.ApplyModules.SLB` | 数据解析界面 |
| UI | `Mrta.NMRStudio/ApplyModules/SLB/SLB_EchoProWindow.xaml(.cs)` | 同上 | 回波处理界面 |
| UI | `Mrta.NMRStudio/ApplyModules/LogCommon/T2InversionWindow.xaml(.cs)` | `Mrta.NMRStudio.ApplyModules.LogCommon` | 一维反演界面 |
| UI | `Mrta.NMRStudio/ApplyModules/LogCommon/T2AnalysisWindow.xaml(.cs)` | 同上 | T2 谱分析界面 |
| UI | `Mrta.NMRStudio/MainWindow.xaml:190-199` | 主窗口 | 四个已实现模块入口 |

---

## 13. 更新日志

| 日期 | 变更章节 | 内容摘要 | 对应代码文件 |
|---|---|---|---|
| 2026.12.13 | 全文 | 新建系统专题文档，覆盖数据解析、回波处理、T2 反演、T2 分析四个已实现模块，并按用户要求为多维回波组合、T2-T1 二维谱反演、T2-T1 二维谱分析保留位置 | 本文；`BaseAL/Logging/T2AnalysisAlgorithm.cs`、`BaseAL/Logging/T2AnalysisResult.cs`（本轮由 `SpectrumAnalysisAlgorithm` / `SpectrumAnalysisResult` 改名） |
