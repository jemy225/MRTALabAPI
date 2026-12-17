<!-- 封面：不显示"封面"字样，仅呈现标题、版本、日期、作者。Cover: no "封面" caption; title/version/date/author only. -->

## BasePar 参数与模型程序集

文档版本：2026.12.05

日期：2026-12-05

作者：MRT&A Lab 磁共振技术与应用实验室

| 项目 | 内容 |
| :--- | :--- |
| 版权 | MRT&A Lab 磁共振技术与应用实验室 |
| 文档对应工程 | `BasePar.csproj` |
| 根命名空间 | `Mrta.BasePar` |
| 目标框架 | `net10.0` |
| 文档性质 | 项目说明 |
| 源码范围 | 34 个源文件 / 7 个命名空间 / 48 个类型 |

本文档只描述 `BasePar` 工程源码中可确认的类型与成员。工程承载回波采集参数（含二维 T2-T1 原始数据 `EchoSR2D`）、一维反演参数、二维反演参数（`Inversion.NMR2D`）、T2 谱分析参数，以及 SLB / COSL 模块可序列化配置模型，全部类型按命名空间分节说明。

<div style="page-break-after: always;"></div>

# 目录

<!-- TOC_START -->
<table class="doc-toc" style="width: 100%; border-collapse: collapse; font-size: 10pt;">
<tr><td style="font-weight: bold;padding-top: 2pt; padding-bottom: 2pt; white-space: nowrap;"><a href="#1-项目结构与依赖关系" style="color: inherit; text-decoration: none;">1. 项目结构与依赖关系</a></td><td style="width: 100%; border-bottom: 1px dotted #999; padding: 0 6pt 3pt 6pt;"></td><td style="text-align: right; padding-top: 2pt; padding-bottom: 2pt; white-space: nowrap;">3</td></tr>
<tr><td style="padding-left: 14pt;padding-top: 2pt; padding-bottom: 2pt; white-space: nowrap;"><a href="#11-项目清单" style="color: inherit; text-decoration: none;">1.1 项目清单</a></td><td style="width: 100%; border-bottom: 1px dotted #999; padding: 0 6pt 3pt 6pt;"></td><td style="text-align: right; padding-top: 2pt; padding-bottom: 2pt; white-space: nowrap;">3</td></tr>
<tr><td style="padding-left: 14pt;padding-top: 2pt; padding-bottom: 2pt; white-space: nowrap;"><a href="#12-调用关系图" style="color: inherit; text-decoration: none;">1.2 调用关系图</a></td><td style="width: 100%; border-bottom: 1px dotted #999; padding: 0 6pt 3pt 6pt;"></td><td style="text-align: right; padding-top: 2pt; padding-bottom: 2pt; white-space: nowrap;">3</td></tr>
<tr><td style="padding-left: 14pt;padding-top: 2pt; padding-bottom: 2pt; white-space: nowrap;"><a href="#13-内部调用链" style="color: inherit; text-decoration: none;">1.3 内部调用链</a></td><td style="width: 100%; border-bottom: 1px dotted #999; padding: 0 6pt 3pt 6pt;"></td><td style="text-align: right; padding-top: 2pt; padding-bottom: 2pt; white-space: nowrap;">4</td></tr>
<tr><td style="padding-left: 14pt;padding-top: 2pt; padding-bottom: 2pt; white-space: nowrap;"><a href="#14-尚未实现的功能" style="color: inherit; text-decoration: none;">1.4 尚未实现的功能</a></td><td style="width: 100%; border-bottom: 1px dotted #999; padding: 0 6pt 3pt 6pt;"></td><td style="text-align: right; padding-top: 2pt; padding-bottom: 2pt; white-space: nowrap;">4</td></tr>
<tr><td style="font-weight: bold;padding-top: 2pt; padding-bottom: 2pt; white-space: nowrap;"><a href="#2-详细内容" style="color: inherit; text-decoration: none;">2. 详细内容</a></td><td style="width: 100%; border-bottom: 1px dotted #999; padding: 0 6pt 3pt 6pt;"></td><td style="text-align: right; padding-top: 2pt; padding-bottom: 2pt; white-space: nowrap;">5</td></tr>
<tr><td style="padding-left: 14pt;padding-top: 2pt; padding-bottom: 2pt; white-space: nowrap;"><a href="#21-mrtabaseparecho" style="color: inherit; text-decoration: none;">2.1 Mrta.BasePar.Echo</a></td><td style="width: 100%; border-bottom: 1px dotted #999; padding: 0 6pt 3pt 6pt;"></td><td style="text-align: right; padding-top: 2pt; padding-bottom: 2pt; white-space: nowrap;">5</td></tr>
<tr><td style="padding-left: 14pt;padding-top: 2pt; padding-bottom: 2pt; white-space: nowrap;"><a href="#22-mrtabaseparinversion" style="color: inherit; text-decoration: none;">2.2 Mrta.BasePar.Inversion</a></td><td style="width: 100%; border-bottom: 1px dotted #999; padding: 0 6pt 3pt 6pt;"></td><td style="text-align: right; padding-top: 2pt; padding-bottom: 2pt; white-space: nowrap;">11</td></tr>
<tr><td style="padding-left: 14pt;padding-top: 2pt; padding-bottom: 2pt; white-space: nowrap;"><a href="#23-mrtabaseparlogslb" style="color: inherit; text-decoration: none;">2.3 Mrta.BasePar.Log.SLB</a></td><td style="width: 100%; border-bottom: 1px dotted #999; padding: 0 6pt 3pt 6pt;"></td><td style="text-align: right; padding-top: 2pt; padding-bottom: 2pt; white-space: nowrap;">17</td></tr>
<tr><td style="padding-left: 14pt;padding-top: 2pt; padding-bottom: 2pt; white-space: nowrap;"><a href="#24-mrtabaseparanalysis" style="color: inherit; text-decoration: none;">2.4 Mrta.BasePar.Analysis</a></td><td style="width: 100%; border-bottom: 1px dotted #999; padding: 0 6pt 3pt 6pt;"></td><td style="text-align: right; padding-top: 2pt; padding-bottom: 2pt; white-space: nowrap;">23</td></tr>
<tr><td style="padding-left: 14pt;padding-top: 2pt; padding-bottom: 2pt; white-space: nowrap;"><a href="#25-mrtabaseparlog" style="color: inherit; text-decoration: none;">2.5 Mrta.BasePar.Log</a></td><td style="width: 100%; border-bottom: 1px dotted #999; padding: 0 6pt 3pt 6pt;"></td><td style="text-align: right; padding-top: 2pt; padding-bottom: 2pt; white-space: nowrap;">25</td></tr>
<tr><td style="padding-left: 14pt;padding-top: 2pt; padding-bottom: 2pt; white-space: nowrap;"><a href="#26-mrtabaseparlogcosl" style="color: inherit; text-decoration: none;">2.6 Mrta.BasePar.Log.COSL</a></td><td style="width: 100%; border-bottom: 1px dotted #999; padding: 0 6pt 3pt 6pt;"></td><td style="text-align: right; padding-top: 2pt; padding-bottom: 2pt; white-space: nowrap;">26</td></tr>
<tr><td style="padding-left: 14pt;padding-top: 2pt; padding-bottom: 2pt; white-space: nowrap;"><a href="#27-mrtabaseparinversionnmr2d" style="color: inherit; text-decoration: none;">2.7 Mrta.BasePar.Inversion.NMR2D</a></td><td style="width: 100%; border-bottom: 1px dotted #999; padding: 0 6pt 3pt 6pt;"></td><td style="text-align: right; padding-top: 2pt; padding-bottom: 2pt; white-space: nowrap;">30</td></tr>
<tr><td style="font-weight: bold;padding-top: 2pt; padding-bottom: 2pt; white-space: nowrap;"><a href="#3-使用规范和示例" style="color: inherit; text-decoration: none;">3. 使用规范和示例</a></td><td style="width: 100%; border-bottom: 1px dotted #999; padding: 0 6pt 3pt 6pt;"></td><td style="text-align: right; padding-top: 2pt; padding-bottom: 2pt; white-space: nowrap;">23</td></tr>
<tr><td style="padding-left: 14pt;padding-top: 2pt; padding-bottom: 2pt; white-space: nowrap;"><a href="#31-安装与引用" style="color: inherit; text-decoration: none;">3.1 安装与引用</a></td><td style="width: 100%; border-bottom: 1px dotted #999; padding: 0 6pt 3pt 6pt;"></td><td style="text-align: right; padding-top: 2pt; padding-bottom: 2pt; white-space: nowrap;">23</td></tr>
<tr><td style="padding-left: 14pt;padding-top: 2pt; padding-bottom: 2pt; white-space: nowrap;"><a href="#32-典型工作流" style="color: inherit; text-decoration: none;">3.2 典型工作流</a></td><td style="width: 100%; border-bottom: 1px dotted #999; padding: 0 6pt 3pt 6pt;"></td><td style="text-align: right; padding-top: 2pt; padding-bottom: 2pt; white-space: nowrap;">23</td></tr>
<tr><td style="padding-left: 14pt;padding-top: 2pt; padding-bottom: 2pt; white-space: nowrap;"><a href="#33-注意事项" style="color: inherit; text-decoration: none;">3.3 注意事项</a></td><td style="width: 100%; border-bottom: 1px dotted #999; padding: 0 6pt 3pt 6pt;"></td><td style="text-align: right; padding-top: 2pt; padding-bottom: 2pt; white-space: nowrap;">24</td></tr>
<tr><td style="font-weight: bold;padding-top: 2pt; padding-bottom: 2pt; white-space: nowrap;"><a href="#4-测试记录" style="color: inherit; text-decoration: none;">4. 测试记录</a></td><td style="width: 100%; border-bottom: 1px dotted #999; padding: 0 6pt 3pt 6pt;"></td><td style="text-align: right; padding-top: 2pt; padding-bottom: 2pt; white-space: nowrap;">24</td></tr>
<tr><td style="font-weight: bold;padding-top: 2pt; padding-bottom: 2pt; white-space: nowrap;"><a href="#更新日志" style="color: inherit; text-decoration: none;">更新日志</a></td><td style="width: 100%; border-bottom: 1px dotted #999; padding: 0 6pt 3pt 6pt;"></td><td style="text-align: right; padding-top: 2pt; padding-bottom: 2pt; white-space: nowrap;">25</td></tr>
</table>
<!-- TOC_END -->

<div style="page-break-after: always;"></div>

# 1. 项目结构与依赖关系

## 1.1 项目清单

下表列出解决方案中的非测试工程。测试工程不列入。

| 工程 | 目标框架 | 角色 |
| :--- | :--- | :--- |
| `BaseCommon` | `net10.0` | 通用 `INotifyPropertyChanged` 基类 |
| `BaseIO` | `net10.0` | 测井数据契约、工具与 DLIS / WIS / LAS / ADI / MRTA / CFF / CIFP 格式读写及纽迈实验数据解析 |
| `BaseAL` | `net10.0` | 通用算法工具、实验一维 / 二维反演、测井 T2 谱分析与 SLB / COSL 回波处理算法 |
| `BasePar` | `net10.0` | 回波 / 一维与二维反演 / T2 谱分析参数模型与 SLB / COSL 模块可序列化配置模型 |

`BasePar.csproj` 通过 `ProjectReference` 引用 `BaseCommon`（参数类继承 `ObservableObject`），并通过 `PackageReference` 引用 `Newtonsoft.Json` 13.0.3（配置类序列化）。本工程不引用 `BaseIO`、`BaseAL`。

## 1.2 调用关系图

```mermaid
graph LR
    subgraph COMMON["Mrta.BaseCommon"]
        OC["ObservableObject"]
    end

    subgraph ECHO["Mrta.BasePar.Echo"]
        ET["EchoType"]
        EB["EchoBase"]
        EFID["EchoFID"]
        ECPMG["EchoCPMG"]
        EIR["EchoIR"]
        EDE["EchoDE"]
        ESR["EchoSR2D"]
    end

    subgraph INV["Mrta.BasePar.Inversion"]
        PM["ParsSetMethod"]
        IM["NMR1DInversionMethod"]
        UP["UserPars"]
        UP1D["UserPars_NMR1D_Invresion"]
        UPLOG["UserPars_NMR1D_Invresion_log"]
        UPLAB["UserPars_NMR1D_Invresion_lab"]
    end

    subgraph NMR2D["Mrta.BasePar.Inversion.NMR2D"]
        NEP["EchoPars"]
        NEPDE["EchoPars_DE"]
        NUP["UserPars"]
        NUP1D["UserPars_NMR1D_Invresion"]
        NUP2D["UserPars_NMR2D_Invresion"]
        NUP2DT2D["UserPars_NMR2D_Invresion_T2D"]
        NUP2DMTE["UserPars_NMR2D_Invresion_T2D_MTE"]
        NUP2DT2T1["UserPars_NMR2D_Invresion_T2T1"]
        NUP2DSR["UserPars_NMR2D_Invresion_T2T1_SR"]
        NUP2DIR["UserPars_NMR2D_Invresion_T2T1_IR"]
    end

    subgraph SLB["Mrta.BasePar.Log.SLB"]
        EP["SLB_EchoPro"]
        PHM["PhaseMode"]
        ER["EchoRole"]
        EAI["EchoAcquisitionInfo"]
        EGI["EchoGroupInfo"]
        DP["SLB_DlisParse"]
    end

    subgraph ANA["Mrta.BasePar.Analysis"]
        TAP["T2AnalysisPars"]
        TSSI["T2SpectrumSegItem"]
        TCM["T2CutoffMethod"]
        HCM["HydrogenCorrectionMode"]
        PPM["PermeabilityPorosityMode"]
    end

    subgraph LOG["Mrta.BasePar.Log"]
        TIP["T2InversionPro"]
        T2AP["T2AnalysisPro"]
        TPF["T2AnalysisParsFactory"]
    end

    subgraph COSL["Mrta.BasePar.Log.COSL"]
        CP["COSL_CFFParse"]
        CPEG["COSL_CFFParseEchoGroup"]
    end

    OC --> EB
    OC --> ESR
    OC --> UP
    OC --> EP
    OC --> DP
    ET --> EB
    EB --> EFID
    EB --> ECPMG
    EB --> EIR
    EB --> EDE
    NEPDE --> NEP
    NUP --> NUP1D
    NUP1D --> NEP
    NUP1D --> NEPDE
    NUP1D --> NUP2D
    NUP2D --> NUP2DT2D
    NUP2D --> NUP2DT2T1
    NUP2DT2D --> NUP2DMTE
    NUP2DT2T1 --> NUP2DSR
    NUP2DT2T1 --> NUP2DIR
    PM --> UP
    UP --> UP1D
    UP1D --> UPLOG
    UP1D --> UPLAB
    UP1D --> EB
    UP1D --> EDE
    EP --> EAI
    EAI --> EGI
    EGI --> ER
    EP --> PHM
    OC --> TAP
    OC --> TSSI
    OC --> TIP
    OC --> T2AP
    OC --> CP
    OC --> CPEG
    TAP --> TCM
    TAP --> HCM
    TAP --> PPM
    TAP --> TSSI
    TIP --> UPLOG
    T2AP --> TAP
    T2AP --> TPF
    TPF --> TSSI
    CP --> CPEG
```

图 1：BasePar 内部组成与继承关系图

图中只绘制 `BasePar` 工程内的类型及其对 `BaseCommon.ObservableObject` 的继承边。`Echo`、`Inversion`、`Log` 系列参数类通过继承 `ObservableObject` 获得属性变更通知；`Inversion.NMR2D`（自旧工程移植）的类直接实现 `INotifyPropertyChanged`，未继承 `ObservableObject`。

## 1.3 内部调用链

- `UserPars_NMR1D_Invresion_log` → `UserPars_NMR1D_Invresion` → `UserPars` → `ObservableObject.SetField<T>` → `PropertyChanged`。
- `SLB_EchoPro.ApplyAcquisition` → `EchoAcquisitionInfo.Groups` → `EchoGroupInfo`（`NoE` / `Tw` / `Te` / `SplitOffset` / `Role`）→ 回波拆分与反演。
- `SLB_EchoPro.Save` / `LoadFromJson` → `Newtonsoft.Json` ↔ MRTA Flow 文本。
- `SLB_DlisParse.Save` / `Load` → `Newtonsoft.Json` ↔ JSON 文件 / 流。
- `EchoFID` / `EchoCPMG` / `EchoIR` / `EchoDE` → `EchoBase` → `ObservableObject`。
- `T2InversionPro.LoadFromJson` → `Newtonsoft.Json` ↔ MRTA Flow（`T2InversionPro`，兼容旧版顶层 `UserPars_NMR1D_Invresion_log` 格式）。
- `T2AnalysisPro.LoadFromJson` → `Newtonsoft.Json` ↔ MRTA Flow（`T2AnalysisPro`，兼容旧版顶层 `T2AnalysisPars` 格式）。
- `COSL_CFFParse.LoadFromJson` / `Save` → `Newtonsoft.Json` ↔ MRTA Flow（`COSL_CFFParse`，保存源文件、输出格式、曲线 / 参数选择与回波分组）。
- `NiumagT2T1IO.ReadAsSr2D`（BaseIO）→ `UserPars_NMR2D_Invresion_T2T1_SR` → `EchoList`（每组 TI 一个 `EchoPars`）/ `T1List` / `T2List`。
- `MrtaT2DResultStore.Save`（BaseIO）→ `UserPars_NMR2D_Invresion_T2T1`（SR / IR）逐字段读取 → `MrtaExperimentData.EchoParameters.Extras`（`T2D.*`）。

## 1.4 尚未实现的功能

| 位置 | 功能 | 源码依据 |
| :--- | :--- | :--- |
| `Mrta.BasePar` | 岩心标定、渗透率 / 流体划分解释模型类 | 源码未声明【待确认：具体类型与发布时间】 |
| `Mrta.BasePar.Inversion.NMR2D` | T2-G / T2-R / T2-Pc 等专用参数子类 | 枚举 `Enum_NMR2D_InversionMethod` 已列取值，参数子类源码尚未声明【待确认】 |


<div style="page-break-after: always;"></div>

# 2. 详细内容

## 2.1 Mrta.BasePar.Echo

### 2.1.1 类列表

| 类名 | 职责 | 公开成员数 |
| :--- | :--- | :--- |
| `EchoType` | 回波类型枚举（FID / CPMG / IR / DE） | 4 |
| `EchoBase` | 各场景通用的回波采集参数与回波数据容器 | 36 |
| `EchoFID` | FID 回波参数类，固定 `EchoType.FID` | 1 |
| `EchoCPMG` | CPMG 自旋回波串参数类，固定 `EchoType.CPMG` | 1 |
| `EchoIR` | IR 反转恢复回波参数类，固定 `EchoType.IR` | 1 |
| `EchoDE` | DE 双回波间隔参数类，补充长 TE 组采集参数 | 11 |
| `EchoSR2D` | SR-CPMG 二维实验原始数据：T2 回波时间 × TI 幅度矩阵（sealed，继承 ObservableObject） | 14 |

### 2.1.2 类之间的调用关系

```mermaid
graph LR
    OC["BaseCommon.ObservableObject"] --> EB["EchoBase"]
    ET["EchoType"] --> EB
    EB --> EFID["EchoFID"]
    EB --> ECPMG["EchoCPMG"]
    EB --> EIR["EchoIR"]
    EB --> EDE["EchoDE"]
    OCS["BaseCommon.ObservableObject"] --> ESR["EchoSR2D"]
```

图 2：Echo 命名空间类型关系图

`EchoBase` 是 FID / CPMG / IR / DE 四类回波参数的直接基类；四个派生类只固定 `EchoType`，`EchoDE` 另补充长 TE 组专有字段。`EchoSR2D` 不参与该继承链，独立继承 `ObservableObject`，用于承载纽迈 srcp 二维 T2-T1 原始矩阵。

### 2.1.3 各类使用说明

各成员表格的「可见性」列按源码标注，覆盖 public；私有后备字段统一采用 `_PascalCase` 命名，除下表特别列出者外不逐行展开。

**`EchoType`（枚举，public）**

`public enum EchoType`，命名空间 `Mrta.BasePar.Echo`，源码 `Echo/EchoType.cs`。

职责：标识回波参数类的采集 / 脉冲序列类别。成员：`FID = 0`（自由感应衰减）、`CPMG = 1`（T2 自旋回波串）、`IR = 2`（T1 反转恢复）、`DE = 3`（双回波间隔）。

| 成员 | 签名 | 可见性 | 功能 | 参数 | 返回值 | 异常 |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `FID` | `EchoType.FID = 0` | public | FID 回波 | 无 | 枚举值 | 无 |
| `CPMG` | `EchoType.CPMG = 1` | public | CPMG 自旋回波串 | 无 | 枚举值 | 无 |
| `IR` | `EchoType.IR = 2` | public | IR 反转恢复 | 无 | 枚举值 | 无 |
| `DE` | `EchoType.DE = 3` | public | 双回波间隔 | 无 | 枚举值 | 无 |

```csharp
using Mrta.BasePar.Echo;

EchoType t = EchoType.CPMG; // 当前回波为 CPMG
```

**`EchoBase`（类，public）**

`public class EchoBase : ObservableObject`，源码 `Echo/EchoBase.cs`。

职责：测井、岩心实验、井场扫描各场景通用的回波采集参数与回波数据容器。属性 setter 统一用 `SetField<T>`；数组默认为空数组；空值用 `-9999` / `-9999.9`。

| 成员 | 签名 | 可见性 | 功能 | 参数 | 返回值 | 异常 |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `EchoType` | `EchoType` get/set | public | 回波分类，默认 CPMG | 无 | 枚举 | 无 |
| `Name` / `FileName` | `string` get/set | public | 回波名 / 所在文件 | 无 | `string` | 无 |
| `Checked` | `bool` get/set | public | 是否有效，默认 true | 无 | `bool` | 无 |
| `NoE` / `ReSampleNo` | `int` get/set | public | 采集点数 500 / 抽样点数 100 | 无 | `int` | 无 |
| `G` / `Fre` | `float` get/set | public | 梯度 25 Gs/cm / 频率 800 KHz | 无 | `float` | 无 |
| `SCAN` / `GAIN` | `int` get/set | public | 叠加次数 / 总增益，默认 1 | 无 | `int` | 无 |
| `ToolName` / `Owner` | `string` get/set | public | 仪器型号 / 数据拥有者 | 无 | `string` | 无 |
| `TW` / `TE` | `float` get/set | public | 等待时间 10000 / 间隔 0.2 ms | 无 | `float` | 无 |
| `EchoStartNo` | `int` get/set | public | 参与反演的起始回波号 | 无 | `int` | 无 |
| `EchoStartTime` | `float` get/set | public | 起始回波时间，默认 0.01 ms | 无 | `float` | 无 |
| `EchoTime` / `EchoAmp` | `float[]` get/set | public | 采集时间序列 / 幅度序列 | 无 | `float[]` | 无 |
| `EchoFit` | `float[]` get/set | public | 拟合幅度序列（反演写回） | 无 | `float[]` | 无 |
| `EchoTimeCal` / `EchoAmpCal` | `float[]` get/set | public | 用于反演的时间 / 幅度序列 | 无 | `float[]` | 无 |
| `DRG` / `PRG` / `RG` | `int` get/set | public | 数字 / 前置 / 模拟增益分量 | 无 | `int` | 无 |
| `SNR` | `float` get/set | public | 信噪比，默认 1 | 无 | `float` | 无 |
| `RealAmp` / `ImageAmp` | `float[]` get/set | public | 原始回波实部 / 虚部 | 无 | `float[]` | 无 |
| `Depth` | `float` get/set | public | 测量点深度，默认 1000 m | 无 | `float` | 无 |
| `OtherInfo` | `object?` get/set | public | 备用扩展槽 | 无 | `object?` | 无 |
| `No` | `int` get/set | public | 编号 | 无 | `int` | 无 |
| `Pc` | `float` get/set | public | 孔隙度截止参数，默认 0.001 | 无 | `float` | 无 |
| `Vol` / `Weight` | `double` get/set | public | 样品体积 / 重量，空值 -9999 | 无 | `double` | 无 |
| `Signal` / `Factor` | `double` get/set | public | 信号 / 刻度系数，空值 -9999 | 无 | `double` | 无 |
| `ToString()` | `string ToString()` | public override | 返回回波名称 `Name` | 无 | `string` | 无 |

数组属性 setter 对 `null` 做空数组回退，避免调用方遇到 `null`。`EchoFit` 由 `BaseAL` 求解器写回；`EchoAmpCal` 优先于 `EchoAmp` 参与反演。

```csharp
using Mrta.BasePar.Echo;

var echo = new EchoCPMG
{
    Name = "ECHOA",
    TE = 0.2f,
    TW = 10000f,
    NoE = 500,
    EchoAmp = new float[] { 100f, 80f, 64f, 51f }
};
echo.EchoFit = new float[] { 99f, 81f, 63f, 50f }; // 反演结果写回
string label = echo.ToString(); // "ECHOA"
```

**`EchoFID` / `EchoCPMG` / `EchoIR`（类，public）**

签名均为 `public class Xxx : EchoBase`，源码分别为 `EchoFID.cs` / `EchoCPMG.cs` / `EchoIR.cs`。

职责：在 `EchoBase` 基础上由构造函数固定 `EchoType`，无专有字段，全部沿用基类。

| 成员 | 签名 | 可见性 | 功能 | 参数 | 返回值 | 异常 |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `EchoFID()` | 构造函数 | public | 固定 `EchoType = FID` | 无 | 实例 | 无 |
| `EchoCPMG()` | 构造函数 | public | 固定 `EchoType = CPMG` | 无 | 实例 | 无 |
| `EchoIR()` | 构造函数 | public | 固定 `EchoType = IR` | 无 | 实例 | 无 |

```csharp
using Mrta.BasePar.Echo;

EchoBase fid = new EchoFID();   // EchoType.FID
EchoBase cpmg = new EchoCPMG(); // EchoType.CPMG
EchoBase ir = new EchoIR();     // EchoType.IR
```

**`EchoDE`（类，public）**

`public class EchoDE : EchoBase`，源码 `Echo/EchoDE.cs`。

职责：固定 `EchoType.DE`，在通用回波参数上补充长 TE 组采集参数，供双回波间隔反演使用。

| 成员 | 签名 | 可见性 | 功能 | 参数 | 返回值 | 异常 |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `TE_L` / `NoEL` | `float` / `int` get/set | public | 长回波间隔 0.6 ms / 点数 2 | 无 | 对应类型 | 无 |
| `EchoAmpCal_TEL` | `float[]` get/set | public | 长 TE 组反演幅度序列 | 无 | `float[]` | 无 |
| `EchoAmpCal_TES` | `float[]` get/set | public | 短 TE 组反演幅度序列 | 无 | `float[]` | 无 |
| `EchoTimeCal_TEL` | `float[]` get/set | public | 长 TE 组反演时间序列 | 无 | `float[]` | 无 |
| `EchoTimeCal_TES` | `float[]` get/set | public | 短 TE 组反演时间序列 | 无 | `float[]` | 无 |
| `EchoStart_TEL` | `int` get/set | public | 长 TE 组起始回波号 | 无 | `int` | 无 |
| `EchoStart_TES` | `int` get/set | public | 短 TE 组起始回波号 | 无 | `int` | 无 |
| `ResampleNo_TEL` | `int` get/set | public | 长 TE 组抽样点数 50 | 无 | `int` | 无 |
| `ResampleNo_TES` | `int` get/set | public | 短 TE 组抽样点数 100 | 无 | `int` | 无 |
| `EchoDE()` | 构造函数 | public | 固定 `EchoType = DE` | 无 | 实例 | 无 |

```csharp
using Mrta.BasePar.Echo;

var de = new EchoDE { TE_L = 0.6f, NoEL = 2 };
de.EchoAmpCal_TES = new float[] { 100f, 80f };
de.EchoAmpCal_TEL = new float[] { 90f, 72f };
```

**`EchoSR2D`（类，public sealed）**

`public sealed class EchoSR2D : ObservableObject`，源码 `Echo/EchoSR2D.cs`。

职责：承载饱和恢复法（SR-CPMG）二维核磁实验原始数据——T2 回波时间维 × T1 恢复时间（TI）维的幅度矩阵，对应纽迈 `.srcp` 文件（`Seq = SR-CPMG`，或旧谱仪 `T2T1`）。数据排布 `Amplitudes[i * TiCount + j]` 为第 i 个回波时间、第 j 个 TI 的幅度；空值统一 `-9999` / `-9999.9`。属性 setter 均用 `SetField` 触发通知。

| 成员 | 签名 | 可见性 | 功能 | 参数 | 返回值 | 异常 |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `SampleName` | `string` get/set | public | 样品名（源文件主干名） | 无 | `string` | 无 |
| `SourceFile` / `ParFile` | `string` get/set | public | 源数据文件（.srcp） / 参数文件（.par）完整路径 | 无 | `string` | 无 |
| `EchoCount` / `TiCount` | `int` get/set | public | T2 回波点数（N1 = NECH） / TI 点数（N2 = NTI） | 无 | `int` | 无 |
| `Te` / `Tw` | `float` get/set | public | 回波间隔 / 等待时间（ms），缺省 `-9999` | 无 | `float` | 无 |
| `Frequency` | `float` get/set | public | 仪器频率（MHz），缺省 `-9999` | 无 | `float` | 无 |
| `Scan` | `int` get/set | public | 扫描叠加次数 NS，缺省 `-9999` | 无 | `int` | 无 |
| `EchoTime` | `float[]` get/set | public | 回波时间轴（ms），长度 `EchoCount` | 无 | `float[]` | 无 |
| `TiList` | `float[]` get/set | public | TI 列表（ms），长度 `TiCount` | 无 | `float[]` | 无 |
| `Amplitudes` | `float[]` get/set | public | 二维幅度矩阵，长度 `EchoCount × TiCount` | 无 | `float[]` | 无 |
| `Generator` | `string` get/set | public | 谱仪代际标识（新谱仪 / 旧谱仪 / 未知） | 无 | `string` | 无 |
| `SequenceType` | `string` get/set | public | 序列类型：`SR-CPMG` / `IR-CPMG` / 未知，缺省 `"未知"` | 无 | `string` | 无 |

```csharp
using Mrta.BasePar.Echo;

var sr = new EchoSR2D
{
    SampleName = "T2T1_sample",
    EchoCount = 2,
    TiCount = 3,
    Te = 0.1f,
    EchoTime = new float[] { 0.1f, 0.2f },
    TiList = new float[] { 10f, 100f, 1000f },
    Amplitudes = new float[] { 100f, 90f, 80f, 60f, 55f, 50f } // 2 行 × 3 列
};
Console.WriteLine($"{sr.EchoCount}×{sr.TiCount}, {sr.SequenceType}");
```

## 2.2 Mrta.BasePar.Inversion

### 2.2.1 类列表

| 类名 | 职责 | 公开成员数 |
| :--- | :--- | :--- |
| `ParsSetMethod` | 参数取值方式枚举（属性列表 / 可视化界面） | 2 |
| `NMR1DInversionMethod` | 一维反演方法枚举（T2 / T1 / FID） | 3 |
| `UserPars` | 反演参数基类：处理范围、信噪比档位与正则化因子 | 11 |
| `UserPars_NMR1D_Invresion` | 单点一维谱反演参数：回波引用、校正、布点与结果 | 31 |
| `UserPars_NMR1D_Invresion_log` | 测井场景一维反演参数：多组输入、输出名基、按组 Alfa 与默认布点 | 12 |
| `UserPars_NMR1D_Invresion_lab` | 实验场景一维反演参数：归一化与 T2cutoff | 4 |

### 2.2.2 类之间的调用关系

```mermaid
graph LR
    OC["BaseCommon.ObservableObject"] --> UP["UserPars"]
    PM["ParsSetMethod"] --> UP
    IM["NMR1DInversionMethod"] --> UP1D
    UP --> UP1D["UserPars_NMR1D_Invresion"]
    UP1D --> UPLOG["UserPars_NMR1D_Invresion_log"]
    UP1D --> UPLAB["UserPars_NMR1D_Invresion_lab"]
    UP1D --> EB["Echo.EchoBase"]
    UP1D --> EDE["Echo.EchoDE"]
```

图 3：Inversion 命名空间类型关系图

`UserPars_NMR1D_Invresion` 同时作为求解器的参数输入与结果容器，持有一个主回波引用与一个可选的 DE 回波引用。

### 2.2.3 各类使用说明

**`ParsSetMethod` / `NMR1DInversionMethod`（枚举，public）**

均位于命名空间 `Mrta.BasePar.Inversion`，源码 `InversionEnums.cs`。

| 成员 | 签名 | 可见性 | 功能 | 参数 | 返回值 | 异常 |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `ParsSetMethod.PropertyList` | `= 0` | public | 属性列表方式设置参数 | 无 | 枚举值 | 无 |
| `ParsSetMethod.VisualInterface` | `= 1` | public | 可视化界面方式设置参数 | 无 | 枚举值 | 无 |
| `NMR1DInversionMethod.T2` | `= 0` | public | T2 谱反演 | 无 | 枚举值 | 无 |
| `NMR1DInversionMethod.T1` | `= 1` | public | T1 谱反演 | 无 | 枚举值 | 无 |
| `NMR1DInversionMethod.FID` | `= 2` | public | FID 反演 | 无 | 枚举值 | 无 |

```csharp
using Mrta.BasePar.Inversion;

NMR1DInversionMethod method = NMR1DInversionMethod.T2;
ParsSetMethod setMethod = ParsSetMethod.PropertyList;
```

**`UserPars`（类，public）**

`public class UserPars : ObservableObject`，源码 `Inversion/UserPars.cs`。

职责：各场景通用的处理范围、信噪比档位与正则化因子基类。`SNRSelectNo` 变更时按档位联动 `Alfa`。

| 成员 | 签名 | 可见性 | 功能 | 参数 | 返回值 | 异常 |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `WorkFile` | `string` get/set | public | 工作文件路径 | 无 | `string` | 无 |
| `WorkFileNameShort` | `string` get | public | 短文件名（只读派生） | 无 | `string` | 无 |
| `ParameterSetMethod` | `ParsSetMethod` get/set | public | 参数设置方法 | 无 | 枚举 | 无 |
| `TopDep` / `BotDep` | `float` get/set | public | 处理起始 / 终止深度（米） | 无 | `float` | 无 |
| `SNRType` | `List<string>` get | public | 七级信噪比文本（只读派生） | 无 | 列表 | 无 |
| `SNRSelectNo` | `int` get/set | public | 档位 0–6，联动 `Alfa` | 无 | `int` | 无 |
| `Alfa` | `float` get/set | public | 正则化 / 平滑因子，默认 0.5 | 无 | `float` | 无 |
| `IsLimitAlfa` | `bool` get/set | public | 是否限制平滑因子，默认 true | 无 | `bool` | 无 |
| `Checked` | `bool` get/set | public | 本组参数是否启用 | 无 | `bool` | 无 |
| `CHI` | `float` get/set | public | 反演偏差 | 无 | `float` | 无 |

档位映射：`0→0.04`、`1→0.1`、`2→0.3`、`3→0.5`、`4→0.7`、`5→0.9`、`6→2.0`。`WorkFileNameShort` 对非法路径返回 `"null"`。

```csharp
using Mrta.BasePar.Inversion;

var p = new UserPars { SNRSelectNo = 6 }; // Alfa 自动变为 2f
System.Console.WriteLine(p.SNRType.Count); // 7
```

**`UserPars_NMR1D_Invresion`（类，public）**

`public class UserPars_NMR1D_Invresion : UserPars`，源码 `Inversion/UserPars_NMR1D_Invresion.cs`。

职责：单点一维谱反演参数。在基类上加入回波引用、回波校正、布点与结果容器；求解器不另建结果类，直接写回本类。沿用历史拼写 `Invresion`。

| 成员 | 签名 | 可见性 | 功能 | 参数 | 返回值 | 异常 |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `InversionMethodSelect` | `NMR1DInversionMethod` get/set | public | 反演方法，默认 T2 | 无 | 枚举 | 无 |
| `MagneticFieldGradient` | `float` get/set | public | 磁场梯度 25 Gs/cm | 无 | `float` | 无 |
| `Factor` | `float` get/set | public | 衰减调节因子，默认 1 | 无 | `float` | 无 |
| `IsFitEcho` / `IsEchoRecorve` | `bool` get/set | public | 是否滤波 / 回波校正 | 无 | `bool` | 无 |
| `EchoStandardID` | `int` get/set | public | 回波校正基准编号，默认 2 | 无 | `int` | 无 |
| `IsBoundaryConstraint` | `bool` get/set | public | 是否启用边界约束 | 无 | `bool` | 无 |
| `IsPolarizationCor` | `bool` get/set | public | 极化校正开关 | 无 | `bool` | 无 |
| `TWFactor` | `double` get/set | public | 极化校正因子 | 无 | `double` | 无 |
| `StartEchoNo_ALL` / `StartEchoTime_ALL` | `int` / `double` get/set | public | 统一起始回波号 / 时间 | 无 | 对应类型 | 无 |
| `IsReSample_ALL` | `bool` get/set | public | 是否抽样 | 无 | `bool` | 无 |
| `ReSampleNo_ALL` | `int` get/set | public | 抽样点数，默认 200 | 无 | `int` | 无 |
| `IsBaselineCorrection` / `Baseline` | `bool` / `float` get/set | public | 基线校正开关 / 基线值 | 无 | 对应类型 | 无 |
| `StartTime` / `EndTime` | `float` get/set | public | 反演起止时间（毫秒） | 无 | `float` | 无 |
| `XMin` / `XMax` | `float` get/set | public | 布点最小 / 最大值（毫秒） | 无 | `float` | 无 |
| `XNoC` | `int` get/set | public | 兼容属性，读写 `XNoCount / 4` | 无 | `int` | 无 |
| `XNoCount` | `int` get/set | public | 实际布点数，默认 64 | 无 | `int` | 无 |
| `XScaleRaw` / `XAmpRaw` | `float[]` get/set | public | X 方向原始布点 / 幅度 | 无 | `float[]` | 无 |
| `XScaleResult` / `XAmpResult` | `double[]` get/set | public | 结果布点 / 谱幅度（写回） | 无 | `double[]` | 无 |
| `Success` / `Message` | `bool` / `string` get/set | public | 最近一次求解状态 / 说明 | 无 | 对应类型 | 无 |
| `SNR` | `float` get/set | public | 反演信噪比，空值 -9999 | 无 | `float` | 无 |
| `Echo` / `DEEcho` | `EchoBase?` / `EchoDE?` get/set | public | 主回波 / DE 回波引用 | 无 | 对应类型 | 无 |
| `IsEchoExist` | `bool` get | public | 主回波是否有可用幅度（只读派生） | 无 | `bool` | 无 |

`XNoCount` 的 setter 把非正值改为 1；`XNoC` 的 setter 写入 `XNoCount = value × 4`，用于兼容历史配置项。`StartTime` 变更时同步 `StartEchoTime_ALL`。求解器写回 `Success` / `Message` / `SNR` / `XScaleResult` / `XAmpResult` 与 `Echo.EchoFit`。

```csharp
using Mrta.BasePar.Echo;
using Mrta.BasePar.Inversion;

var p = new UserPars_NMR1D_Invresion
{
    Echo = new EchoCPMG { EchoAmp = new float[] { 100, 80, 64, 51 } },
    XMin = 0.3f, XMax = 3000f, XNoCount = 30, IsBoundaryConstraint = true
};
// 求解器求解后：p.Success / p.XScaleResult / p.XAmpResult / p.Echo.EchoFit
```

**`UserPars_NMR1D_Invresion_log`（类，public）**

`public class UserPars_NMR1D_Invresion_log : UserPars_NMR1D_Invresion`，源码 `Inversion/UserPars_NMR1D_Invresion_log.cs`。

职责：测井场景一维反演参数。构造函数设 `XMin=0.3`、`XMax=3000`、`XNoCount=30`、`Alfa=0.6`、按组基准 `AlfaA/F=0.6`、`AlfaP=0.5`、`AlfaManualMode=true`（按组手动输入）、`IsBoundaryConstraint=false`（自由边界，对齐旧版 SpectAL）、起始回波 1。配置以 JSON 作为 Flow 写入 MRTA 文件。

| 成员 | 签名 | 可见性 | 功能 | 参数 | 返回值 | 异常 |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| 构造函数 | `UserPars_NMR1D_Invresion_log()` | public | 设置测井默认布点与约束 | 无 | 实例 | 无 |
| `WaveName` | `string` get/set | public | 历史单回波曲线名 | 无 | `string` | 无 |
| `WaveNames` | `List<string>` get/set | public | 参与反演的回波曲线名集合 | 无 | 列表 | 无 |
| `DistName` | `string` get/set | public | 输出谱曲线名基，默认 `DIST` | 无 | `string` | 无 |
| `FitName` | `string` get/set | public | 输出拟合曲线名基，默认 `FECHO` | 无 | `string` | 无 |
| `PorosityCutoff` | `float` get/set | public | 孔隙度截止值，空值 -9999 | 无 | `float` | 无 |
| `AlfaA` | `float` get/set | public | A 组基准 Alfa（B/C/D 跟随），默认 0.6 | 无 | `float` | 无 |
| `AlfaP` | `float` get/set | public | P 组（粘土组）基准 Alfa，默认 0.5 | 无 | `float` | 无 |
| `AlfaF` | `float` get/set | public | F 组（扩散组）基准 Alfa，默认 0.6 | 无 | `float` | 无 |
| `AlfaManualMode` | `bool` get/set | public | true=按组手动 Alfa；false=下拉档位统一值，默认 true | 无 | `bool` | 无 |
| `LoadFromJson(string)` | `static UserPars_NMR1D_Invresion_log` | public | 从 Flow 文本恢复配置 | JSON 文本 | 实例 | Newtonsoft.Json 异常 |
| `Save()` | `string` | public | 序列化为缩进 JSON | 无 | `string` | 无 |

输出曲线名为名基加组后缀（如 `DISTA`、`FECHO01`）。空 JSON 返回默认实例。

```csharp
using Mrta.BasePar.Inversion;

var cfg = new UserPars_NMR1D_Invresion_log();
cfg.WaveNames.AddRange(new[] { "ECHOA", "ECHOB" });
string flow = cfg.Save();
UserPars_NMR1D_Invresion_log restored =
    UserPars_NMR1D_Invresion_log.LoadFromJson(flow);
```

**`UserPars_NMR1D_Invresion_lab`（类，public）**

`public class UserPars_NMR1D_Invresion_lab : UserPars_NMR1D_Invresion`，源码 `Inversion/UserPars_NMR1D_Invresion_lab.cs`。

职责：实验（岩心）场景一维反演参数，加入归一化与 T2 截止值设置。样品体积 / 重量 / 信号 / 刻度系数沿用 `EchoBase`，本类不重复定义。

| 成员 | 签名 | 可见性 | 功能 | 参数 | 返回值 | 异常 |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `NormalizeByMass` | `bool` get/set | public | 谱幅度按样品质量归一化 | 无 | `bool` | 无 |
| `IsT2Cutoff` | `bool` get/set | public | 是否计算 T2 截止值 | 无 | `bool` | 无 |
| `T2Cutoff` | `float` get/set | public | T2 截止值，空值 -9999 | 无 | `float` | 无 |
| `SampleName` | `string` get/set | public | 样品名称 | 无 | `string` | 无 |

```csharp
using Mrta.BasePar.Inversion;

var lab = new UserPars_NMR1D_Invresion_lab
{
    NormalizeByMass = true, IsT2Cutoff = true, SampleName = "Core-01"
};
```

## 2.3 Mrta.BasePar.Log.SLB

### 2.3.1 类列表

| 类名 | 职责 | 公开成员数 |
| :--- | :--- | :--- |
| `SLB_EchoPro` | SLB 回波预处理可序列化参数模型 | 30 |
| `PhaseMode` | 相位角计算模式枚举（Shared / Independent） | 2 |
| `EchoRole` | 回波编组角色枚举（A / B / C / D / P / F） | 7 |
| `EchoAcquisitionInfo` | 回波采集信息（组数、各组参数、主采集标记） | 6 |
| `EchoGroupInfo` | 单个回波组：组号、子测量归属、回波数、Tw、Te 与偏移 | 10 |
| `SLB_DlisParse` | SLB 数据解析模块界面参数与配置合并模型 | 17 |

### 2.3.2 类之间的调用关系

```mermaid
graph LR
    OC["BaseCommon.ObservableObject"] --> EP["SLB_EchoPro"]
    OC --> DP["SLB_DlisParse"]
    OC --> EAI["EchoAcquisitionInfo"]
    OC --> EGI["EchoGroupInfo"]
    EP --> EAI
    EAI --> EGI
    EGI --> ER["EchoRole"]
    EP --> PHM["PhaseMode"]
```

图 4：Log.SLB 命名空间类型关系图

`SLB_EchoPro` 持有 `EchoAcquisitionInfo`，后者以 `ObservableCollection<EchoGroupInfo>` 逐组描述回波；`EchoRole` 由界面定稿后写入 `EchoGroupInfo.Role`。

### 2.3.3 各类使用说明

**`SLB_EchoPro`（类，public）**

`public class SLB_EchoPro : ObservableObject`，源码 `Log/SLB/SLB_EchoPro.cs`。

职责：SLB 回波预处理（CMR Echo Form）模块的可序列化参数模型。界面参数以 JSON 作为 Flow 写入工区 MRTA 文件；常量 `FlowName = nameof(SLB_EchoPro)`。

| 成员 | 签名 | 可见性 | 功能 | 参数 | 返回值 | 异常 |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `FlowName` | `const string` | public | 参数 Flow 名称 | 无 | `string` | 无 |
| `InputCurves` / `OutputCurves` | `string` get/set | public | 输入 / 输出曲线名列表 | 无 | `string` | 无 |
| `PhaseMode` | `PhaseMode` get/set | public | 相位角模式，默认 Shared | 无 | 枚举 | 无 |
| `InputEchoR` / `InputEchoX` | `string` get/set | public | 同相 / 正交分量曲线名 | 无 | `string` | 无 |
| `InputPhiConv` | `string` get/set | public | 孔隙度刻度曲线名 | 无 | `string` | 无 |
| `EchoAcquisition` | `EchoAcquisitionInfo` get/set | public | 从工区解析出的采集信息 | 无 | 实例 | 无 |
| `WorkspaceFile` | `string` get/set | public | 上游工区文件路径 | 无 | `string` | 无 |
| `EchoFactor` | `float` get/set | public | 刻度因子，默认 100 | 无 | `float` | 无 |
| `StartEcho` / `EndEcho` | `int` get/set | public | 相位角起止回波号 2 / 20 | 无 | `int` | 无 |
| `PhaseLevel` / `EchoLevel` | `int` get/set | public | 相位 / 回波深度叠加级别 | 无 | `int` | 无 |
| `ApplyAcquisition(...)` | `void` | public | 填充采集信息并重算主采集偏移 | `noG` / `noE` / `tw` / `te` 及可选下标与采样点数 | 无 | 无 |
| `CreateDefault()` | `static SLB_EchoPro` | public | 创建默认配置 | 无 | 实例 | 无 |
| `LoadFromJson(string)` | `static SLB_EchoPro` | public | 从 Flow 文本恢复 | JSON 文本 | 实例 | Newtonsoft.Json 异常 |
| `Save()` | `string` | public | 序列化为缩进 JSON | 无 | `string` | 无 |
| `EchoCurveName(int)` | `static string` | public | 第 n 组回波输出名 | 组序号 | `string` | 无 |
| `PhaseCurveName(int)` | `static string` | public | 第 n 组相位角输出名 | 组序号 | `string` | 无 |
| `GetPhaseOutputNames(int)` | `List<string>` | public | 相位角输出名列表 | 组数 | 列表 | 无 |
| `GetEchoOutputNames(int)` | `List<string>` | public | 回波输出名列表 | 组数 | 列表 | 无 |
| `EchoNameOfRole(EchoRole)` | `static string` | public | 编组角色对应别名曲线名 | 角色 | `string` | 无 |
| 7 个别名常量 | `const string` | public | `ECHOA` / `ECHOB` / `ECHOC` / `ECHOD` / `ECHOP` / `ECHOF` / `PHAD` | 无 | `string` | 无 |

`ApplyAcquisition` 按 `noG` 建立 `EchoGroupInfo` 列表并累加 `EchoOffset`；`echoTimeSampleCount > 0` 且存在多子测量时，按 `ΣNoE` 最接近者选主采集，再重算主采集内部 `SplitOffset`；未提供采样点数时全部组视为主采集。

```csharp
using Mrta.BasePar.Log.SLB;

var cfg = SLB_EchoPro.CreateDefault();
cfg.ApplyAcquisition(2, new[] { 4, 4 }, new[] { 10000f, 2000f },
    new[] { 0.2f, 0.2f });
System.Collections.Generic.List<string> echoes = cfg.GetEchoOutputNames(2);
string flow = cfg.Save();
```

**`PhaseMode` / `EchoRole`（枚举，public）**

命名空间 `Mrta.BasePar.Log.SLB`，源码 `Log/SLB/SLB_EchoPro.cs`。

| 成员 | 签名 | 可见性 | 功能 | 参数 | 返回值 | 异常 |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `PhaseMode.Shared` | `= 0` | public | 全组共用相位角，输出 `PHAD` | 无 | 枚举值 | 无 |
| `PhaseMode.Independent` | `= 1` | public | 各组独立，输出 `PHAD01`… | 无 | 枚举值 | 无 |
| `EchoRole.None` | `= 0` | public | 未编组 | 无 | 枚举值 | 无 |
| `EchoRole.A` | `= 1` | public | 标准组 `ECHOA`，必需 | 无 | 枚举值 | 无 |
| `EchoRole.B` | `= 2` | public | 短 Tw 组 `ECHOB` | 无 | 枚举值 | 无 |
| `EchoRole.C` | `= 3` | public | 长 Te 组 `ECHOC` | 无 | 枚举值 | 无 |
| `EchoRole.D` | `= 4` | public | 中间组 `ECHOD` | 无 | 枚举值 | 无 |
| `EchoRole.P` | `= 5` | public | 粘土组 `ECHOP` | 无 | 枚举值 | 无 |
| `EchoRole.F` | `= 6` | public | 派生组 `ECHOF` = A − B | 无 | 枚举值 | 无 |

F 不占物理组，由 `BaseAL` 的 `SLB_EchoProAlgorithm.DeriveDifference` 派生。

```csharp
using Mrta.BasePar.Log.SLB;

EchoRole role = EchoRole.A; // 标准组，输出 ECHOA
```

**`EchoAcquisitionInfo` / `EchoGroupInfo`（类，public）**

命名空间 `Mrta.BasePar.Log.SLB`，源码 `Log/SLB/SLB_EchoPro.cs`。

职责：`EchoAcquisitionInfo` 保存从工区解析出的组数与各组参数；`EchoGroupInfo` 描述单个回波组，供回波拆分按偏移定位 `ECHO_AMP` 时间维数据。

| 成员 | 签名 | 可见性 | 功能 | 参数 | 返回值 | 异常 |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `EchoAcquisitionInfo.NoG` | `int` get/set | public | 展开后的总组数 | 无 | `int` | 无 |
| `TotalEchoCount` | `int` get/set | public | 各组回波数之和 | 无 | `int` | 无 |
| `SubMeasurementCount` | `int` get/set | public | 子测量个数 | 无 | `int` | 无 |
| `MainSubIndex` / `MainTotalEcho` | `int` get/set | public | 主采集序号 / 回波数之和 | 无 | `int` | 无 |
| `Groups` | `ObservableCollection<EchoGroupInfo>` get/set | public | 逐组回波信息 | 无 | 集合 | 无 |
| `EchoGroupInfo.GroupNo` | `int` get/set | public | 全局组号，从 1 起 | 无 | `int` | 无 |
| `SubMeasurementIndex` / `SubGroupIndex` | `int` get/set | public | 子测量序号 / 子组内序号 | 无 | `int` | 无 |
| `NoE` | `int` get/set | public | 该组回波个数 | 无 | `int` | 无 |
| `Tw` / `Te` | `float` get/set | public | 等待时间 / 回波间隔（毫秒） | 无 | `float` | 无 |
| `EchoOffset` | `int` get/set | public | 全部展开序列中的起始偏移 | 无 | `int` | 无 |
| `SplitOffset` | `int` get/set | public | 主采集内部的起始偏移 | 无 | `int` | 无 |
| `IsMainAcquisition` | `bool` get/set | public | 是否属于主采集 | 无 | `bool` | 无 |
| `Role` | `EchoRole` get/set | public | 编组角色（界面指定） | 无 | 枚举 | 无 |

`EchoOffset` 在完整展开序列中累加，`SplitOffset` 只在主采集内部累加；NG2 等多子测量数据据此定位每组的采样窗口。

```csharp
using Mrta.BasePar.Log.SLB;

var info = new EchoAcquisitionInfo { NoG = 1 };
info.Groups.Add(new EchoGroupInfo
{
    GroupNo = 1, NoE = 500, Tw = 10000,
    Te = 0.2f, Role = EchoRole.A
});
```

**`SLB_DlisParse`（类，public）**

`public class SLB_DlisParse : ObservableObject`，源码 `Log/SLB/SLB_DlisParse.cs`。

职责：SLB 数据解析模块的界面参数与配置文件合并模型。同一份 JSON 同时保存界面状态、曲线 / 参数白名单与模式识别规则。

| 成员 | 签名 | 可见性 | 功能 | 参数 | 返回值 | 异常 |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `FlowName` | `const string` | public | 参数 Flow 名称 | 无 | `string` | 无 |
| `DefaultCurveNames` | `static readonly string[]` | public | 默认勾选曲线白名单 | 无 | 数组 | 无 |
| `DefaultParameterNames` | `static readonly string[]` | public | 默认勾选参数白名单 | 无 | 数组 | 无 |
| `Curves` / `Parameters` | `ObservableCollection<string>` get/set | public | 需保留的曲线 / 参数名 | 无 | 集合 | 无 |
| `SourceFile` / `WorkspaceFile` | `string` get/set | public | 原始数据 / 另存工区路径 | 无 | `string` | 无 |
| `InstrumentMode` | `string` get/set | public | 仪器类型，默认 `CMR` | 无 | `string` | 无 |
| `OutputFormat` | `string` get/set | public | 另存格式，默认 `mrta` | 无 | `string` | 无 |
| `CreateDefault()` | `static SLB_DlisParse` | public | 创建含默认白名单的配置 | 无 | 实例 | 无 |
| `IsDefaultCurve(string)` | `static bool` | public | 名称是否在曲线白名单 | 名称 | `bool` | 无 |
| `IsDefaultParameter(string)` | `static bool` | public | 名称是否在参数白名单 | 名称 | `bool` | 无 |
| `Load(Stream)` | `static SLB_DlisParse` | public | 从流恢复，失败回退默认 | 流 | 实例 | 无 |
| `LoadFromJson(string)` | `static SLB_DlisParse` | public | 从 JSON 恢复，失败回退默认 | JSON 文本 | 实例 | 无 |
| `Save()` | `string` | public | 序列化为 JSON 字符串 | 无 | `string` | 无 |
| `Save(string)` | `void` | public | 写入文件，自动创建目录 | 文件路径 | 无 | IO 异常 |
| `Save(Stream)` | `void` | public | 写入流，不关闭调用方流 | 流 | 无 | IO 异常 |

`Load` / `Save` 捕获异常并回退默认配置或静默失败，不向调用方抛出反序列化异常。

```csharp
using Mrta.BasePar.Log.SLB;

var cfg = SLB_DlisParse.CreateDefault();
cfg.SourceFile = @"D:\data\raw.dlis";
cfg.InstrumentMode = "CMR-NG2";
cfg.Save(@"D:\data\config.json");
```

## 2.4 Mrta.BasePar.Analysis

本命名空间定义 T2 谱分析模块的计算参数与三个枚举，测井与实验场景共用。参数类按深度段匹配标定系数，支持四种 T2 截止值取值方式、含氢指数校正、三套渗透率模型与自定义输出曲线名；空值统一 `-9999`。本命名空间不引用 `BaseIO`、`BaseAL`。

### 2.4.1 类列表

| 类名 | 职责 | 公开成员数 |
| :--- | :--- | :--- |
| `T2AnalysisPars` | T2 谱分析计算参数：分段表、截止方式、渗透率模型、输出名 | 35 |
| `T2SpectrumSegItem` | 单个深度段的含氢指数、T2C 与三套渗透率模型系数 | 20 |
| `T2CutoffMethod` | T2 截止值取值方式枚举（常数 / 波谷 / 经验式 / 输入曲线） | 4 |
| `HydrogenCorrectionMode` | 含氢指数校正范围枚举 | 3 |
| `PermeabilityPorosityMode` | 渗透率孔隙度口径枚举（有效 / 总） | 2 |

### 2.4.2 类之间的调用关系

```mermaid
graph LR
    TAP["T2AnalysisPars"] --> TSSI["T2SpectrumSegItem"]
    TAP --> TCM["T2CutoffMethod"]
    TAP --> HCM["HydrogenCorrectionMode"]
    TAP --> PPM["PermeabilityPorosityMode"]
    TAP --> OC["Mrta.BaseCommon.ObservableObject"]
    TSSI --> OC
```

图：Analysis 命名空间类型关系图

### 2.4.3 各类使用说明

**`T2AnalysisPars`（类，public）**

T2 谱分析参数对象，由 `T2AnalysisPro` 内嵌承载并序列化到 Flow，界面直接绑定到本对象。

| 成员 | 签名 | 可见性 | 功能 | 参数 | 返回值 | 异常 |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `WorkFile` | `string` get/set | public | 工区 MRTA 文件路径 | 无 | `string` | 无 |
| `SpectrumCurve` | `string` get/set | public | 输入 T2 谱曲线名，默认 `DISTA` | 无 | `string` | 无 |
| `TopDepth` / `BottomDepth` / `DepthSpacing` | `float` get/set | public | 处理起止深度与采样间距 | 无 | `float` | 无 |
| `NoC` | `int` get/set | public | T2 谱布点数，默认 30 | 无 | `int` | 无 |
| `T2Min` / `T2Max` | `float` get/set | public | T2 布点最小 / 最大值（毫秒） | 无 | `float` | 无 |
| `CutoffMethod` | `T2CutoffMethod` get/set | public | T2 截止值取值方式 | 无 | 枚举 | 无 |
| `CutoffInputCurve` | `string` get/set | public | 方式 3 读取的 T2C 曲线名 | 无 | `string` | 无 |
| `HydrogenCorrection` | `HydrogenCorrectionMode` get/set | public | 含氢指数校正范围 | 无 | 枚举 | 无 |
| `PermeabilityPorosity` | `PermeabilityPorosityMode` get/set | public | 渗透率采用的孔隙度口径 | 无 | 枚举 | 无 |
| `BFVMN` / `PorT2LMn` | `float` get/set | public | 孔隙度下限 / T2LM 阈值 | 无 | `float` | 无 |
| `LevSmooth` | `int` get/set | public | 输出曲线深度平滑点数（1~15） | 无 | `int` | 无 |
| `CutoffBins` | `List<float>` get/set | public | 多截止值 PMB1~7 / PMF1~7 的截止值 | 无 | 列表 | 无 |
| `OutT2CV` / `OutPMT` / `OutPME` / `OutPMF` / `OutPMB` | `string` get/set | public | 截止值 / 总 / 有效 / 可动 / 束缚孔隙度输出名 | 无 | `string` | 无 |
| `OutPMCL` / `OutPMCC` / `OutSWB` / `OutSWBF` | `string` get/set | public | 粘土 / 毛管束缚孔隙度、束缚水饱和度输出名 | 无 | `string` | 无 |
| `OutT2LM` / `OutT2LMF` / `OutT2LMB` | `string` get/set | public | 全谱 / 可动 / 束缚 T2 对数均值输出名 | 无 | `string` | 无 |
| `OutKSDR` / `OutKTIM` / `OutKSTC` | `string` get/set | public | 三套渗透率输出名 | 无 | `string` | 无 |
| `OutPMBPrefix` / `OutPMFPrefix` | `string` get/set | public | 多截止值孔隙度输出名前缀 | 无 | `string` | 无 |
| `Segments` | `List<T2SpectrumSegItem>` get/set | public | 分段标定表，按 `[TopDepth, BotDepth)` 匹配 | 无 | 列表 | 无 |

**`T2SpectrumSegItem`（类，public）**

单个深度段的标定参数。`HIndex` 赋值非正数时回退为 1。

| 成员 | 签名 | 可见性 | 功能 | 参数 | 返回值 | 异常 |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `TopDepth` / `BotDepth` | `float` get/set | public | 段起止深度（左闭右开） | 无 | `float` | 无 |
| `HIndex` | `float` get/set | public | 含氢指数（`CONV = 1 / HI`） | 无 | `float` | 无 |
| `T2C` / `T2CC` | `float` get/set | public | 常数 T2 截止值 / 粘土束缚截止值 | 无 | `float` | 无 |
| `T2CMin` / `T2CMax` | `float` get/set | public | T2 截止值下限 / 上限 | 无 | `float` | 无 |
| `SBVIFA` | `float` get/set | public | 频谱法束缚水权重系数 | 无 | `float` | 无 |
| `SDRA` / `SDRB` / `SDRC` | `float` get/set | public | SDR 渗透率模型系数 | 无 | `float` | 无 |
| `TIMA` / `TIMB` / `TIMC` | `float` get/set | public | TIM 渗透率模型系数 | 无 | `float` | 无 |
| `STCA` / `STCB` / `STCC` / `STCD` | `float` get/set | public | STC(Coates) 渗透率模型系数 | 无 | `float` | 无 |

**三个枚举（public）**

| 枚举 | 成员 | 说明 |
| :--- | :--- | :--- |
| `T2CutoffMethod` | `Constant` / `ValleySearch` / `T2LMEmpirical` / `InputCurve` | 常数 / 波谷搜索 / T2LM 经验式 / 输入曲线 |
| `HydrogenCorrectionMode` | `AllPorosity` / `EffectivePorosity` / `MovableOnly` | 全孔隙度 / 有效孔隙度 / 仅可动 |
| `PermeabilityPorosityMode` | `Effective` / `Total` | 有效孔隙度 / 总孔隙度口径 |

```csharp
// 创建 T2 谱分析参数并加入一个深度段 / Create analysis params and add a depth segment
using Mrta.BasePar.Analysis;

var p = new T2AnalysisPars { CutoffMethod = T2CutoffMethod.Constant };
p.Segments.Add(new T2SpectrumSegItem { TopDepth = 0f, BotDepth = 10000f, T2C = 33f });
Console.WriteLine(p.Segments.Count); // 1
```

## 2.5 Mrta.BasePar.Log

本命名空间定义核磁测井一维 T2 谱反演模块与 T2 谱分析模块的**模块参数包装类**，采用"薄封装 + 内嵌原对象"方式：本类只负责 Flow 标识与持久化，具体参数内嵌在 `Parameters` 中，界面与算法均绑定到内嵌对象。

### 2.5.1 类列表

| 类名 | 职责 | 公开成员数 |
| :--- | :--- | :--- |
| `T2InversionPro` | 一维 T2 谱反演模块参数包装类（Flow `T2InversionPro`） | 5 |
| `T2AnalysisPro` | T2 谱分析模块参数包装类（Flow `T2AnalysisPro`） | 5 |
| `T2AnalysisParsFactory` | 生成含全井默认分段的 `T2AnalysisPars` | 1 |

### 2.5.2 类之间的调用关系

```mermaid
graph LR
    TIP["T2InversionPro"] --> UPLOG["Mrta.BasePar.Inversion.UserPars_NMR1D_Invresion_log"]
    T2AP["T2AnalysisPro"] --> TAP["Mrta.BasePar.Analysis.T2AnalysisPars"]
    T2AP --> TPF["T2AnalysisParsFactory"]
    TPF --> TAP
    TIP --> OC["Mrta.BaseCommon.ObservableObject"]
    T2AP --> OC
```

图：Log 命名空间类型关系图

### 2.5.3 各类使用说明

**`T2InversionPro`（类，public）**

一维 T2 谱反演模块参数包装类，Flow 名固定为 `T2InversionPro`。

| 成员 | 签名 | 可见性 | 功能 | 参数 | 返回值 | 异常 |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `FlowName` | `const string` | public | Flow 名 `T2InversionPro` | 无 | `string` | 无 |
| `Parameters` | `UserPars_NMR1D_Invresion_log` get/set | public | 内嵌反演算法参数 | 无 | 参数对象 | 无 |
| `CreateDefault` | `static ()` | public | 创建默认配置 | 无 | `T2InversionPro` | 无 |
| `FromParameters` | `static (UserPars_NMR1D_Invresion_log)` | public | 由算法参数包装 | 算法参数 | `T2InversionPro` | 无 |
| `LoadFromJson` | `static (string)` | public | 从 Flow JSON 恢复，兼容旧版顶层格式 | JSON 文本 | `T2InversionPro` | 无 |
| `Save` | `()` | public | 序列化为 Flow JSON | 无 | `string` | 无 |

**`T2AnalysisPro`（类，public）**

T2 谱分析模块参数包装类，Flow 名固定为 `T2AnalysisPro`。

| 成员 | 签名 | 可见性 | 功能 | 参数 | 返回值 | 异常 |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `FlowName` | `const string` | public | Flow 名 `T2AnalysisPro` | 无 | `string` | 无 |
| `Parameters` | `T2AnalysisPars` get/set | public | 内嵌分析计算参数 | 无 | 参数对象 | 无 |
| `CreateDefault` | `static ()` | public | 创建默认配置（含全井分段） | 无 | `T2AnalysisPro` | 无 |
| `FromParameters` | `static (T2AnalysisPars)` | public | 由分析参数包装 | 分析参数 | `T2AnalysisPro` | 无 |
| `LoadFromJson` | `static (string)` | public | 从 Flow JSON 恢复，兼容旧版顶层格式 | JSON 文本 | `T2AnalysisPro` | 无 |
| `Save` | `()` | public | 序列化为 Flow JSON | 无 | `string` | 无 |

**`T2AnalysisParsFactory`（静态类，public）**

| 成员 | 签名 | 可见性 | 功能 | 参数 | 返回值 | 异常 |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `CreateDefault` | `static ()` | public | 创建含一条 `[-9999, 10000)` 默认分段的参数对象 | 无 | `T2AnalysisPars` | 无 |

```csharp
// 包装模块参数并写入 Flow / Wrap module params and write to a Flow
using Mrta.BasePar.Log;

var pro = T2AnalysisPro.CreateDefault();
string json = pro.Save();
var restored = T2AnalysisPro.LoadFromJson(json);
Console.WriteLine(T2AnalysisPro.FlowName); // T2AnalysisPro
```

## 2.6 Mrta.BasePar.Log.COSL

本命名空间定义中海油服（COSL）的模块参数与配置模型：`COSL_CFFParse` 为 CFF 数据解析模块配置（源文件、输出格式、工区文件、曲线 / 参数选择与回波分组），`COSL_EchoPro` 为回波生成模块配置（输入输出曲线前缀、TE / TW、相位 / 叠加 / 刻度 / 温校 / 增益校正、时深参数），均继承 `ObservableObject`、用 `Newtonsoft.Json` 序列化为 Flow 写入工区。本命名空间不引用 `BaseIO`，避免跨层依赖。

### 2.6.1 类列表

| 类名 | 职责 | 公开成员数 |
| :--- | :--- | :--- |
| `COSL_CFFParse` | CFF 数据解析模块配置（Flow `COSL_CFFParse`） | 14 |
| `COSL_CFFParseEchoGroup` | 回波分组信息，字段口径与 `CffEchoInfo` 一致 | 8 |
| `COSL_EchoPro` | COSL 回波生成模块配置（Flow `COSL_EchoPro`，40+ 属性与常量） | 40+ |
| `EchoParaGroup` | 编组参数项（组名 / NoE / TE / TW / 角色 / 因子） | 6 |
| `EchoRoleCOSL` | 编组角色枚举（None / A / B / C / D / P / F） | 7 |
| `EchoGroupSetting` | 单个物理回波组的编组设置（ObservableObject） | 12 |

### 2.6.2 类之间的调用关系

```mermaid
graph LR
    CP["COSL_CFFParse"] --> CPEG["COSL_CFFParseEchoGroup"]
    CP --> OC["Mrta.BaseCommon.ObservableObject"]
    CPEG --> OC
    CEP["COSL_EchoPro"] --> OC
    CEP --> OCAL["Mrta.BaseAL.Logging.COSL（成形算法消费）"]
```

图：Log.COSL 命名空间类型关系图

### 2.6.3 各类使用说明

**`COSL_CFFParse`（类，public）**

| 成员 | 签名 | 可见性 | 功能 | 参数 | 返回值 | 异常 |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `FlowName` | `const string` | public | Flow 名 `COSL_CFFParse` | 无 | `string` | 无 |
| `DefaultOutputFormat` | `const string` | public | 默认输出格式 `mrta` | 无 | `string` | 无 |
| `SourceFile` | `string` get/set | public | 原始数据 CFF 文件路径 | 无 | `string` | 无 |
| `WorkspaceFile` | `string` get/set | public | 另存工区目标文件 | 无 | `string` | 无 |
| `OutputFormat` | `string` get/set | public | 另存格式（mrta / dlis / wis） | 无 | `string` | 无 |
| `Curves` / `Parameters` | `ObservableCollection<string>` get/set | public | 已勾选写入的曲线 / 参数名 | 无 | 集合 | 无 |
| `EchoGroups` | `ObservableCollection<COSL_CFFParseEchoGroup>` get/set | public | 扫描得到的回波分组 | 无 | 集合 | 无 |
| `CreateDefault` | `static ()` | public | 创建默认配置 | 无 | `COSL_CFFParse` | 无 |
| `Load` | `static (Stream)` | public | 从流读取 JSON | 流 | `COSL_CFFParse` | 无 |
| `LoadFromJson` | `static (string)` | public | 从 JSON 恢复配置 | JSON 文本 | `COSL_CFFParse` | 无 |
| `Save` | `()` / `(string)` / `(Stream)` | public | 序列化为字符串 / 文件 / 流 | 目标 | `string` / `void` | 无 |

**`COSL_CFFParseEchoGroup`（类，public）**

| 成员 | 签名 | 可见性 | 功能 | 参数 | 返回值 | 异常 |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `GroupNo` | `int` get/set | public | 组号（从 1 开始） | 无 | `int` | 无 |
| `NameNo` | `string` get/set | public | 两位组号文本 | 无 | `string` | 无 |
| `Name` | `string` get/set | public | 回波曲线名，如 `ECHOS01` | 无 | `string` | 无 |
| `NoE` | `int` get/set | public | 回波个数 | 无 | `int` | 无 |
| `Te` / `Tw` / `Frequency` | `float` get/set | public | TE / TW / 频率 | 无 | `float` | 无 |
| `EchoCurveIndex` | `int` get/set | public | 原始回波曲线下标 | 无 | `int` | 无 |

```csharp
// 保存 CFF 解析配置到工区 Flow / Save CFF parse config to a workspace Flow
using Mrta.BasePar.Log.COSL;

var cfg = COSL_CFFParse.CreateDefault();
cfg.SourceFile = @"D:\data\raw.cff";
cfg.EchoGroups.Add(new COSL_CFFParseEchoGroup { GroupNo = 1, Name = "ECHOS01", NoE = 700 });
string json = cfg.Save();
var restored = COSL_CFFParse.LoadFromJson(json);
Console.WriteLine(restored.EchoGroups.Count); // 1
```

**`COSL_EchoPro`（类，public）**

`public class COSL_EchoPro : ObservableObject`，源码 `Log/COSL/COSL_EchoPro.cs`。承载 COSL EMRT 回波生成模块的全部界面参数，属性 setter 用 `SetField<T>` 通知，序列化为 Flow `COSL_EchoPro` 写入工区，供 `BaseAL` 成形算法消费。

| 成员 | 签名 | 可见性 | 功能 | 参数 | 返回值 | 异常 |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `FlowName` 等 8 个常量 | `const string` | public | Flow 名 `COSL_EchoPro`、`SpectEchoTime`、`EchoPara` 及 ES / EN / PHAS / ECHOX / ECHOY 前缀 | 无 | `string` | 无 |
| 输入 / 输出曲线 | `WorkspaceFile` / `InputEchoPrefix` / `OutputEchoPrefix` / `InputPhaseCurve` / `InputDepthCurve` / `InputTempCurve` / `InputRloopCurve` / `InputRloopCurve` | public | 工区文件、回波前缀、相位 / 深度 / 温度 / 增益曲线名 | 无 | `string` | 无 |
| 采集参数 | `ObservedMode` / `StartEcho` / `EndEcho` / `FreqMatchTolerance` | public | 观测模式、起止回波序号、频率匹配容差 | 无 | `string` / `int` / `float` | 无 |
| 校正开关 | `CalCorrect` / `TempCorrect` / `RloopCorrect` / `PowerRevise` / `IsReviseFirstEcho` | public | 刻度 / 温度 / 增益 / 功率 / 首回波修正开关 | 无 | `bool` | 无 |
| 成形参数 | `PhaseLevel` / `EchoLevel` / `PhaseStackCountIn` / `EchoStackCountIn` / `PhaseCorrectMode` / `AbnormalLevelMax` / `NoEchoSmoothLevel` | public | 相位 / 回波分级与叠加、校正模式、异常层数、平滑级别 | 无 | `int` | 无 |
| 时深参数 | `TimeDepthMode` / `TopDepth` / `BottomDepth` / `DepthSpacing` / `DepthOffset` / `DepthScaleFactor` | public | 时深方式、目标深度范围 / 间距 / 偏移 / 比例 | 无 | `int` / `float` | 无 |
| 刻度 / 温校 | `TempSourceMode` / `TempCal` / `ScaleInterpMethod` / `CalibrationFile` / `AutoMatchGainCurve` | public | 温度源、温校基准、刻度插值、刻度文件、增益自动匹配 | 无 | `int` / `float` / `string` / `bool` | 无 |
| 工厂 | `CreateDefault` | `static` public | 创建默认配置 | 无 | `COSL_EchoPro` | 无 |

```csharp
// 创建 COSL 回波生成默认配置并写入工区 Flow / Create default COSL echo config
using Mrta.BasePar.Log.COSL;

var cfg = COSL_EchoPro.CreateDefault();
cfg.ObservedMode = "PPOIL";
cfg.TempCorrect = true;
cfg.RloopCorrect = true;
string json = cfg.Save(); // 继承 ObservableObject 的序列化入口
COSL_EchoPro restored = COSL_EchoPro.LoadFromJson(json);
Console.WriteLine(restored.FlowName); // COSL_EchoPro
```

`EchoGroupSetting` 描述单个物理回波组的标准组号、名称、NoE、TE / TW / 频率、编组角色（`EchoRoleCOSL`）与乘法因子；同角色多组按各自因子加权合成一条标准回波，F 组由 A − B 派生。`EchoParaGroup` 是写入 `EchoPara` Flow 的编组参数项，供下游反演取组参数。

## 2.7 Mrta.BasePar.Inversion.NMR2D

本命名空间为自旧工程移植的**二维核磁实验反演参数模型**：回波组合参数类（`EchoPars` / `EchoPars_DE`）、参数基类（`UserPars`）、一维实验参数（`UserPars_NMR1D_Invresion`）、二维参数（`UserPars_NMR2D_Invresion`）及 T2-D / T2-T1 专用子类，另有 4 个枚举与流体线模型 `FluidLines`。类名带 `NMR2D` 后缀，部分旧命名成员保留源码原名。本命名空间类直接实现 `INotifyPropertyChanged`（不走 `BaseCommon.ObservableObject`），私有字段保持 `_PascalCase`，空值约定仍为 `-9999`。

### 2.7.1 类列表

| 类名 | 职责 | 公开成员数 |
| :--- | :--- | :--- |
| `Enum_EchoType` | 回波类型枚举（FID / T2_SR / T2_IR / T1_SR / T1_IR / T2_DE / T2T1_IR / T2T1_SR / T2T1_MTW / T2D_MTE / T2D_DE / T2G_MTE / Multi） | 13 |
| `Enum_NMR1D_InversionMethod` | 一维反演方法枚举（T2 / T1 / FID） | 3 |
| `Enum_NMR2D_InversionMethod` | 二维反演方法枚举（T2D_MTE / T2D_DE / T2T1_SR / T2T1_IR / T2G_MTE / T2R_SR / T2R_IR / T2Pc_MPc） | 8 |
| `Enum_ParsSetMethod` | 参数设置方式枚举（PropertyList / VisualInterface） | 2 |
| `EchoPars` | 回波组合参数：回波标识、采集参数、原始/拟合/反演数组 | 38 |
| `EchoPars_DE` | 双回波间隔回波参数：长短 TE 两组反演数组与抽样参数（继承 `EchoPars`） | 11 |
| `FluidLines` | 油 / 气 / 水 / 其他四条流体线的起止点（`PointF` 字段） | 8 |
| `UserPars` | 二维参数基类：工作文件、处理深度段、SNR 档位与 Alfa、CHI | 13 |
| `UserPars_NMR1D_Invresion` | 一维反演参数：回波引用、校正 / 抽样开关、X 轴布点与结果 | 32 |
| `UserPars_NMR2D_Invresion` | 二维反演参数：反演类型、Y 轴布点、约束区域、二维谱与回波组列表 | 37 |
| `UserPars_NMR2D_Invresion_T2D` | T2-D 参数：T2 轴（复用 X）与 D 轴布点与结果 | 16 |
| `UserPars_NMR2D_Invresion_T2D_MTE` | 多 TE T2-D 参数（构造时写入回波列表） | 2 |
| `UserPars_NMR2D_Invresion_T2T1` | T2-T1 参数：T2 轴（复用 X）与 T1 轴（复用 Y）、R 限制范围 | 19 |
| `UserPars_NMR2D_Invresion_T2T1_SR` | 饱和恢复 T2-T1 参数（构造 + 参数复制 `CopyPars`） | 3 |
| `UserPars_NMR2D_Invresion_T2T1_IR` | 反转恢复 T2-T1 参数（构造） | 2 |

成员数按源码 `public` 声明统计，含事件与常量。

### 2.7.2 类之间的调用关系

```mermaid
graph LR
    EP["EchoPars"] --> EET["Enum_EchoType"]
    EPDE["EchoPars_DE"] --> EP
    NUP["UserPars"] --> EET
    UP1D["UserPars_NMR1D_Invresion"] --> NUP
    UP1D --> EP
    UP1D --> EPDE
    UP2D["UserPars_NMR2D_Invresion"] --> UP1D
    UP2D --> FL["FluidLines"]
    UP2D --> EP
    UP2D --> EPDE
    UP2D --> U2D["Enum_NMR2D_InversionMethod"]
    UP2DT2D["..._T2D"] --> UP2D
    UP2DMTE["..._T2D_MTE"] --> UP2DT2D
    UP2DT2T1["..._T2T1"] --> UP2D
    UP2DSR["..._T2T1_SR"] --> UP2DT2T1
    UP2DIR["..._T2T1_IR"] --> UP2DT2T1
```

图：Inversion.NMR2D 类型继承与引用关系图

继承链：`UserPars ← UserPars_NMR1D_Invresion ← UserPars_NMR2D_Invresion ← {_T2D ← _T2D_MTE, _T2T1 ← {_T2T1_SR, _T2T1_IR}}`；`EchoPars ← EchoPars_DE`。所有参数类实现 `INotifyPropertyChanged`，各子类构造时固定对应的 `InversionMethodSelect`。

### 2.7.3 各类使用说明

**`EchoPars` / `EchoPars_DE`（类，public）**

`EchoPars` 是回波组合阶段的数据容器（默认 `EchoType = T2_SR`），`EchoPars_DE` 继承并额外承载长短 TE 两组反演数组（构造时 `EchoType = T2_DE`）。

| 成员（EchoPars） | 类型 / 签名 | 可见性 | 功能（默认值） |
| :--- | :--- | :--- | :--- |
| `EchoType` | `Enum_EchoType` | public | 回波类型（`T2_SR`） |
| `Name` / `FileName` | `string` | public | 回波名称 / 所在文件路径 |
| `Checked` | `bool` | public | 是否有效（`true`，公共字段 `_Checked`） |
| `NoE` / `TE` / `TW` / `G` / `Fre` / `SCAN` / `GAIN` | `int` / `float` | public | 点数 500 / 回波间隔 0.2 ms / 等待时间 10000 ms / 梯度 25 G/cm / 频率 800 KHz / 叠加 1 / 总增益 1 |
| `ToolName` / `Owner` | `string` | public | 设备名称 `"Default"` / 拥有者 `"MRT&A Lab"` |
| `ReSampleNo` / `EchoStartNo` / `EchoStartTime` | `int` / `int` / `float` | public | 反演抽样点数 100 / 起始回波号 1 / 起始时间 0.01 ms |
| `EchoTime` / `EchoAmp` / `EchoFit` / `EchoTimeCal` / `EchoAmpCal` | `float[]` | public | 采集时间序列 / 幅度 / 拟合幅度 / 反演时间 / 反演幅度 |
| `RealAmp` / `ImageAmp` | `float[]` | public | 原始回波实部 / 虚部 |
| `DRG` / `PRG` / `RG` | `int` | public | 增益分量：数字增益 3 / 前置放大 3 / 模拟增益 10 |
| `SNR` | `float` | public | 信噪比（1） |
| `Depth` / `No` | `float` / `int` | public | 测量深度 1000 m / 编号 0 |
| `OtherInfo` | `object` | public | 备用参数 |
| `Pc` | `float` | public | 0.001 |
| `Vol` / `Weight` / `Signal` / `Factor` | `double` | public | 样品体积 / 重量 / 信号幅度 / 刻度系数（缺省 `-9999`；`Factor` 仅接受 > 1e-10 的值生效） |
| `ToString()` | 重写 | public | 返回 `Name` |

| 成员（EchoPars_DE） | 类型 | 可见性 | 功能（默认值） |
| :--- | :--- | :--- | :--- |
| `TE_L` / `NoEL` | `float` / `int` | public | 长回波间隔 0.6 ms / 长回波点数 2 |
| `EchoAmpCal_TEL` / `EchoAmpCal_TES` | `float[]` | public | 长 / 短 TE 组反演幅度 |
| `EchoTimeCal_TEL` / `EchoTimeCal_TES` | `float[]` | public | 长 / 短 TE 组反演时间 |
| `EchoStart_TEL` / `EchoStart_TES` | `int` 字段 | public | 长 / 短 TE 组起始回波号（1） |
| `ResampleNo_TEL` / `ResampleNo_TES` | `int` 字段 | public | 长 / 短 TE 组抽样点数（50 / 100） |

```csharp
using Mrta.BasePar.Inversion.NMR2D;

var e = new EchoPars { Name = "TI_100", TE = 0.2f, TW = 100f, NoE = 500 };
e.EchoTime = new float[] { 0.2f, 0.4f };
e.EchoAmp = new float[] { 100f, 80f };
var de = new EchoPars_DE { TE_L = 0.6f, NoEL = 2 }; // EchoType 自动为 T2_DE
```

**`UserPars`（类，public）**

二维参数基类（`Mrta.BasePar.Inversion.NMR2D.UserPars`，注意与 `Mrta.BasePar.Inversion.UserPars` 同名不同命名空间）。

| 成员 | 类型 | 可见性 | 功能（默认值） |
| :--- | :--- | :--- | :--- |
| `PropertyChanged` | `event PropertyChangedEventHandler` | public | 属性变更通知 |
| `WorkFile` / `WorkFileNameShort` | `string` | public | 工作文件路径 / 文件名（只读 getter，异常返回 `"null"`） |
| `ParameterSetMethod` | `Enum_ParsSetMethod` | public | 参数设置方式（`PropertyList`） |
| `TopDep` / `BotDep` | `float` | public | 处理起始 / 终止深度（0） |
| `SNRType` | `List<string>` | public | 七级 SNR 档位名称 |
| `_SNRSelectNo` / `SNRSelectNo` | `int` | public | 档位序号 3；setter 联动 `Alfa`：0→0.04、1→0.1、2→0.3、3→0.5、4→0.7、5→0.9、6→2.0 |
| `Alfa` | `float` | public | 正则化因子（0.5） |
| `IsLimitAlfa` / `Checked` | `bool` | public | 是否限制平滑因子（`true`）/ 是否有效（`true`） |
| `CHI` | `float` | public | 反演偏差（1） |

**`UserPars_NMR1D_Invresion`（类，public）**

| 成员 | 类型 | 可见性 | 功能（默认值） |
| :--- | :--- | :--- | :--- |
| `InversionMethodSelect` | `Enum_NMR1D_InversionMethod` | public | 一维反演类型（`T2`） |
| `MagneticFieldGradient` / `Factor` | `float` | public | 磁场梯度 25 Gs/cm / 衰减调节因子 1 |
| `IsFitEcho` / `IsEchoRecorve` / `EchoStandardID` | `bool` / `bool` / `int` | public | 是否滤波 / 是否校正 / 校正基准回波（2） |
| `IsBoundaryConstraint` | `bool` | public | 边界约束（`false`） |
| `IsPolarizationCor` / `TWFactor` | `bool` / `double` | public | 极化校正 / 极化校正因子（1） |
| `StartEchoNo_ALL` / `StartEchoTime_ALL` | `int` / `double` | public | 统一起始回波号（1）/ 起始回波时间（0.01 ms） |
| `IsReSample_ALL` / `ReSampleNo_ALL` | `bool` / `int` | public | 回波抽样（`true`）/ 抽样点数（200） |
| `IsBaselineCorrection` / `Baseline` / `StartTime` / `EndTime` | `bool` / `float` / `float` / `float` | public | 基线校正 / 基线 10000 / 起止时间 0.01 ~ 10000 ms（`StartTime` 同步 `StartEchoTime_ALL`） |
| `XMin` / `XMax` / `XNoCount` / `XNoC` | `float` / `float` / `int` / `int` | public | X 轴（T2）布点范围 0.01 ~ 10000 ms、布点数 64（`XNoC = 布点数 / 4`，兼容属性） |
| `XScaleRaw` / `XAmpRaw` / `XScaleResult` / `XAmpResult` | 数组 | public | X 原始布点 / 原始幅度 / 结果布点 / 结果幅度 |
| `Echo` / `_Echo` | `EchoPars` | public | 一维回波参数（`_Echo` 为公共字段） |
| `DEEcho` / `_DEEcho` | `EchoPars_DE` | public | 双 TE 回波参数 |
| `EchoTime替换` / `EchoAmp替换` | `List<double>` | public | 替换用回波时间 / 幅度（源码原名） |
| `IsEchoExist` | `bool` | public | setter 依赖 `Echo.EchoAmp` 长度判断回波是否存在 |

**`UserPars_NMR2D_Invresion`（类，public）**

| 成员 | 类型 | 可见性 | 功能（默认值） |
| :--- | :--- | :--- | :--- |
| `InversionMethodSelect` | `Enum_NMR2D_InversionMethod` | public | 二维反演类型（缺省 `T2T1_IR`） |
| `YMin` / `YMax` / `YNoCount` / `YNoC` | `float` / `float` / `int` / `int` | public | Y 轴布点范围 0.01 ~ 10000 ms、布点数 64（`YNoC = 16`） |
| `YScaleRaw` / `YAmpRaw` / `YScaleResult` / `YAmpResult` | 数组 | public | Y 原始布点 / 原始幅度 / 结果布点 / 结果幅度（16 / 64 长度） |
| `ConstraintAreaPointList` | `List<PointF>` | public | 约束区域多边形顶点 |
| `Map2D_Data` / `Map2D_Raw` | `double[]` | public | 反演二维谱结果（第二维恒为 T2） / 原始矩阵 |
| `EchoTimeList` / `EchoAmpList` / `TWList` / `TEList` | `List<double>` | public | 回波时间 / 幅度 / TW / TE 汇总列表 |
| `T2List` / `T1List` / `DList` / `GList` / `RList` / `PcList` / `PList` / `TemList` | `List<double>` | public | 各维（T2 / T1 / D / G / R / Pc / P / Tem）轴列表 |
| `EchoList` / `DEEchoList` | `List<EchoPars>` / `List<EchoPars_DE>` | public | 回波组列表（setter 触发通知） |
| `limitlist` / `AMatrix` | `bool[]` / `double[]` | public | 限制标记 / 正演矩阵 |
| `AeraList` / `AeralistName` | `List<List<PointF>>` / `List<string>` | public | 区域列表 / 区域名称（源码拼写 `Aera`） |
| `FLine不该有` / `T2Curve不该有` | `FluidLines` / `string` | public | 流体线模型 / 一维谱检测曲线名（`"DISTA"`）；源码原名保留"不该有"后缀 |
| `T2DIST不该有` / `T1DIST不该有` / `RDIST不该有` / `GDIST不该有` / `DDIST不该有` | `double[]` | public | 各维分布数组；源码原名 |

**`UserPars_NMR2D_Invresion_T2D` / `_T2D_MTE`（类，public）**

| 成员 | 类型 | 可见性 | 功能 |
| :--- | :--- | :--- | :--- |
| `T2Min` / `T2Max` / `T2NoCount` / `T2NoC` | `float` / `float` / `int` / `int` | public | T2 轴布点范围与点数（setter 转发到 `XMin` / `XMax` / `XNoCount` / `XNoC`） |
| `T2ScaleRaw` / `T2AmpRaw` / `T2ScaleResult` / `T2AmpResult` | 数组 | public | T2 轴原始 / 结果布点与幅度（转发 X 组） |
| `DMin` / `DMax` / `DNoCount` / `DNoC` | `float` / `float` / `int` / `int` | public | D 轴布点范围与点数（转发 Y 组） |
| `DScaleRaw` / `DAmpRaw` / `DScaleResult` / `DAmpResult` | 数组 | public | D 轴原始 / 结果布点与幅度（转发 Y 组） |
| `_T2D_MTE()` / `_T2D_MTE(EchoPars[])` | 构造 | public | 构造时写 `EchoList`；`InversionMethodSelect` 当前源码设为 `T2D_DE`（调用方如 `NiumagT2DIO` 读出后改为 `T2D_MTE`） |

**`UserPars_NMR2D_Invresion_T2T1` / `_T2T1_SR` / `_T2T1_IR`（类，public）**

| 成员 | 类型 | 可见性 | 功能（默认值） |
| :--- | :--- | :--- | :--- |
| `T2Min` / `T2Max` / `T2NoCount` / `T2NoC` | `float` / `float` / `int` / `int` | public | T2 轴布点（转发 X 组） |
| `T2ScaleRaw` / `T2AmpRaw` / `T2ScaleResult` / `T2AmpResult` | 数组 | public | T2 轴原始 / 结果布点与幅度（转发 X 组） |
| `T1Min` / `T1Max` / `T1NoCount` / `T1NoC` | `float` / `float` / `int` / `int` | public | T1 轴布点（转发 Y 组） |
| `T1ScaleRaw` / `T1AmpRaw` / `T1ScaleResult` / `T1AmpResult` | 数组 | public | T1 轴原始 / 结果布点与幅度（转发 Y 组） |
| `LimitRMin` / `LimitRMax` / `isRLimit` | `float` / `float` / `bool` | public | R 比值限制范围 0.0001 ~ 10000 / 是否启用限制（`false`） |
| `_T2T1_SR()` / `_T2T1_SR(List<EchoPars>)` | 构造 | public | 设置 `InversionMethodSelect = T2T1_SR`，可同时写 `EchoList` |
| `CopyPars(RawPars, NowPars)` | `static void` | public | 把 `NowPars` 的 25 项参数（Alfa、约束、校正开关、抽样、T1/T2 布点、R 限制等）复制到 `RawPars` |
| `_T2T1_IR()` / `_T2T1_IR(List<EchoPars>)` | 构造 | public | 设置 `InversionMethodSelect = T2T1_IR`，可同时写 `EchoList` |

```csharp
using Mrta.BasePar.Inversion.NMR2D;

var list = new List<EchoPars>
{
    new EchoPars { Name = "TI_10",  TW = 10f,  TE = 0.1f, NoE = 2, EchoTime = new float[] { 0.1f, 0.2f }, EchoAmp = new float[] { 100f, 90f } },
    new EchoPars { Name = "TI_100", TW = 100f, TE = 0.1f, NoE = 2, EchoTime = new float[] { 0.1f, 0.2f }, EchoAmp = new float[] { 90f, 80f } }
};
var pars = new UserPars_NMR2D_Invresion_T2T1_SR(list);
pars.T2Min = 0.1f; pars.T2Max = 1000f; pars.T2NoCount = 32;
pars.T1Min = 1f;   pars.T1Max = 5000f; pars.T1NoCount = 32;
pars.Alfa = 0.5f;
// 把调参结果复制给旧参数对象
UserPars_NMR2D_Invresion_T2T1_SR.CopyPars(oldPars, pars);
```

<div style="page-break-after: always;"></div>

# 3. 使用规范和示例

## 3.1 安装与引用

在消费工程中引用 `BasePar.csproj`，或通过 NuGet 聚合包 `MRTALabAPI` 引用。本工程依赖 `BaseCommon` 与 `Newtonsoft.Json` 13.0.3，包内已包含相应依赖。

```xml
<PackageReference Include="MRTALabAPI" Version="1.1.8" />
```

## 3.2 典型工作流

1. 用 `EchoCPMG` / `EchoDE` 等类承载单条回波采集数据。
2. 用 `UserPars_NMR1D_Invresion_log` 设置布点、正则化与输入 / 输出曲线名。
3. 用 `SLB_EchoPro.ApplyAcquisition` 填入从工区解析出的组参数，生成 A / B / C / D / P / F 编组别名。
4. 用各类的 `Save()` / `LoadFromJson()` 把配置作为 Flow 写入 / 读回工区 MRTA 文件。
5. 反演结果由 `BaseAL` 求解器直接写回参数类的 `Success` / `XScaleResult` / `XAmpResult` 与 `Echo.EchoFit`。

## 3.3 注意事项

- 所有参数类继承 `ObservableObject`，属性 setter 用 `SetField<T>` 触发通知；私有字段保持 `_PascalCase` 风格。
- SLB 配置序列化统一用 `Newtonsoft.Json`；`System.Text.Json` 因速度不满足要求不再使用。
- 测井数据空值统一用 `-9999` / `-9999.9`，不使用 `float.NaN`；数组默认为空数组，避免 `null`。
- 为兼容历史工程，`UserPars_NMR1D_Invresion` 类名保留 `Invresion` 拼写；`XNoC` 为兼容属性，实际布点用 `XNoCount`。
- 每组的 TE / TW / NoE 以回波生成阶段写入的 `SLB_EchoPro` Flow 为准，不从 NWT 重复解析。
- `Inversion.NMR2D` 参数类自旧工程移植，直接实现 `INotifyPropertyChanged`（不继承 `ObservableObject`），类名带 `NMR2D` 后缀且部分成员保留源码原名（如 `FLine不该有`、`T2Curve不该有`、`EchoTime替换`），调用方按原名访问。
- 二维回波组统一放入 `UserPars_NMR2D_Invresion.EchoList`（每组 TI / TE 一个 `EchoPars`）；T2-T1 的 T2 轴复用 X 字段、T1 轴复用 Y 字段，T2-D 的 T2 轴复用 X 字段、D 轴复用 Y 字段。
- 类的注释第一行保留版权信息「MRT&A Lab 磁共振技术与应用实验室」。

<div style="page-break-after: always;"></div>

# 4. 测试记录

| 日期 | 测试项 | 结果 | 备注 |
| :--- | :--- | :--- | :--- |
| 2026-12-05 | 公开副本文档与源码一致性核对 | 通过 | 依据 `Class1.cs` 逐成员核对（历史占位状态） |
| 2026-12-05 | 主工作区 Release 重新生成 | 通过 | 0 错误 / 43 个既有警告（全解决方案） |
| 2026-12-13 | 反演参数类与回波类编译及运行探针 | 通过 | 七级 Alfa 映射、SNR、无噪声输入、结果写回均通过 |
| 2026-12-13 | 依据当前代码复核说明文档 | 通过 | 按 13 个源文件 / 18 个类型重建 2.1 章节，框架与依赖按 csproj 更新 |
| 2026-12-13 | 按 BaseIO 文档结构重写 | 通过 | 2 章按 Echo / Inversion / Log.SLB 三命名空间分组；成员表补齐参数 / 返回值 / 异常列 |
| 2026-12-13 | CFF 参数类与配置流 | 通过 | `COSL_CFFParse` JSON 往返 24 组回波完整恢复，首尾组号 1 / 24；MRTA / DLIS / WIS 三格式写配置流并回读成功 |
| 2026-12-16 | 依据当前代码复核说明文档 | 通过 | 源码范围 18 → 34 文件 / 6 → 7 命名空间 / 32 → 48 类型；补 2.1 `EchoSR2D` 与 2.7 `Inversion.NMR2D`（15 类型）章节；调用图、调用链、注意事项同步更新 |

测试记录来自本轮开发中的临时测试程序与可视化窗口，临时测试代码未纳入工程。

<div style="page-break-after: always;"></div>

# 更新日志

| 日期 | 变更章节 | 内容摘要 | 对应代码文件 |
| :--- | :--- | :--- | :--- |
| 2026-12-05 | 全文 | 公开副本首次生成，依据 `Class1.cs` | `Class1.cs` |
| 2026-12-13 | 封面 / 1.1 / 1.2 / 1.3 / 2.1 / 3 / 4 | 工程由占位改为实际实现：新增 Echo / Inversion / Log.SLB 三个命名空间的全部类型与成员说明；目标框架更正为 `net10.0`；依赖更新为引用 `BaseCommon` + `Newtonsoft.Json`；测试记录追加反演探针项 | `Echo/*.cs`、`Inversion/*.cs`、`Log/SLB/*.cs`、`BasePar.csproj` |
| 2026-12-13 | 目录 / 2.1 / 2.2 / 2.3 / 3 / 4 | 参照 `Readme-Mrta.BaseIO-2026.12.05.md` 结构重写：目录改为带页码点线的自动表格；2 章按三个命名空间分节，每节含类列表 / 调用关系图 / 使用说明；成员表统一为七列并逐类型配可独立运行示例 | `Readme-Mrta.BasePar-2026.12.05.md` |
| 2026-12-13 | 封面 / 1.1 / 1.2 / 1.3 / 2.4 / 2.5 / 2.6 / 4 | 新增 Analysis / Log / Log.COSL 三命名空间说明：封面源码数更新为 17 文件 / 6 命名空间 / 27 类型；项目清单、调用图、调用链补对应节点；新增 2.4（T2 分析参数 + 3 枚举）、2.5（T2InversionPro / T2AnalysisPro / 工厂）、2.6（COSL_CFFParse 配置类）三章；测试记录补 CFF 参数类项 | `Analysis/T2AnalysisPars.cs`、`Log/T2InversionPro.cs`、`Log/T2AnalysisPro.cs`、`Log/COSL/COSL_CFFParse.cs` |
| 2026-12-15 | 封面 / 2.2 / 2.6 | 全量核对 md 与源码：封面源码数更正为 18 文件 / 6 命名空间 / 32 类型；2.2 更新 `UserPars_NMR1D_Invresion_log` 默认口径（Alfa=0.6、按组 AlfaA/P/F、AlfaManualMode=true、自由边界）并补 4 个属性成员；2.6 新增 `COSL_EchoPro` 回波生成参数类及 `EchoParaGroup` / `EchoRoleCOSL` / `EchoGroupSetting` 三个辅助类型说明，命名空间概述与调用图同步更新 | `Inversion/UserPars_NMR1D_Invresion_log.cs`、`Log/COSL/COSL_EchoPro.cs` |
| 2026-12-16 | 封面 / 目录 / 1.1 / 1.2 / 1.3 / 1.4 / 2.1 / 2.7 / 3.3 / 4 | 源码范围更新为 34 个源文件 / 7 个命名空间 / 48 个类型；2.1 新增 `EchoSR2D`（二维 T2-T1 原始数据）；新增 2.7 `Mrta.BasePar.Inversion.NMR2D` 章节（4 枚举 + 11 类，成员表与示例）；调用图补 EchoSR2D 与 NMR2D 继承链；1.4 二维参数已实现、改列专用子类缺口 | `Echo/EchoSR2D.cs`、`Inversion/NMR2D/*.cs` |
