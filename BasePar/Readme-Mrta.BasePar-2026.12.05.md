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
| 源码范围 | 13 个源文件 / 3 个命名空间 / 18 个类型 |

本文档只描述 `BasePar` 工程源码中可确认的类型与成员。工程承载回波采集参数、一维反演参数与 SLB 模块可序列化配置模型，全部类型按命名空间分节说明。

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
| `BaseIO` | `net10.0` | 测井数据契约、工具与 DLIS / WIS / LAS / ADI / MRTA 格式读写 |
| `BaseAL` | `net10.0` | 一维谱反演求解器与 SLB 回波处理 / 模式识别算法 |
| `BasePar` | `net10.0` | 回波 / 反演参数模型与 SLB 模块可序列化配置模型 |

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
    end

    subgraph INV["Mrta.BasePar.Inversion"]
        PM["ParsSetMethod"]
        IM["NMR1DInversionMethod"]
        UP["UserPars"]
        UP1D["UserPars_NMR1D_Invresion"]
        UPLOG["UserPars_NMR1D_Invresion_log"]
        UPLAB["UserPars_NMR1D_Invresion_lab"]
    end

    subgraph SLB["Mrta.BasePar.Log.SLB"]
        EP["SLB_EchoPro"]
        PHM["PhaseMode"]
        ER["EchoRole"]
        EAI["EchoAcquisitionInfo"]
        EGI["EchoGroupInfo"]
        DP["SLB_DlisParse"]
    end

    OC --> EB
    OC --> UP
    OC --> EP
    OC --> DP
    ET --> EB
    EB --> EFID
    EB --> ECPMG
    EB --> EIR
    EB --> EDE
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
```

图 1：BasePar 内部组成与继承关系图

图中只绘制 `BasePar` 工程内的类型及其对 `BaseCommon.ObservableObject` 的继承边。全部参数类通过继承间接获得属性变更通知。

## 1.3 内部调用链

- `UserPars_NMR1D_Invresion_log` → `UserPars_NMR1D_Invresion` → `UserPars` → `ObservableObject.SetField<T>` → `PropertyChanged`。
- `SLB_EchoPro.ApplyAcquisition` → `EchoAcquisitionInfo.Groups` → `EchoGroupInfo`（`NoE` / `Tw` / `Te` / `SplitOffset` / `Role`）→ 回波拆分与反演。
- `SLB_EchoPro.Save` / `LoadFromJson` → `Newtonsoft.Json` ↔ MRTA Flow 文本。
- `SLB_DlisParse.Save` / `Load` → `Newtonsoft.Json` ↔ JSON 文件 / 流。
- `EchoFID` / `EchoCPMG` / `EchoIR` / `EchoDE` → `EchoBase` → `ObservableObject`。

## 1.4 尚未实现的功能

| 位置 | 功能 | 源码依据 |
| :--- | :--- | :--- |
| `Mrta.BasePar` | 岩心标定、渗透率 / 流体划分解释模型类 | 源码未声明【待确认：具体类型与发布时间】 |
| `Mrta.BasePar` | 二维谱反演参数类 | 源码未声明【待确认】 |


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

### 2.1.2 类之间的调用关系

```mermaid
graph LR
    OC["BaseCommon.ObservableObject"] --> EB["EchoBase"]
    ET["EchoType"] --> EB
    EB --> EFID["EchoFID"]
    EB --> ECPMG["EchoCPMG"]
    EB --> EIR["EchoIR"]
    EB --> EDE["EchoDE"]
```

图 2：Echo 命名空间类型关系图

`EchoBase` 是唯一的直接基类；四个派生类只固定 `EchoType`，`EchoDE` 另补充长 TE 组专有字段。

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

## 2.2 Mrta.BasePar.Inversion

### 2.2.1 类列表

| 类名 | 职责 | 公开成员数 |
| :--- | :--- | :--- |
| `ParsSetMethod` | 参数取值方式枚举（属性列表 / 可视化界面） | 2 |
| `NMR1DInversionMethod` | 一维反演方法枚举（T2 / T1 / FID） | 3 |
| `UserPars` | 反演参数基类：处理范围、信噪比档位与正则化因子 | 11 |
| `UserPars_NMR1D_Invresion` | 单点一维谱反演参数：回波引用、校正、布点与结果 | 31 |
| `UserPars_NMR1D_Invresion_log` | 测井场景一维反演参数：多组输入、输出名基与默认布点 | 8 |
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

职责：测井场景一维反演参数。构造函数设 `XMin=0.3`、`XMax=3000`、`XNoCount=30`、`Alfa=0.5`、边界约束、起始回波 1。配置以 JSON 作为 Flow 写入 MRTA 文件。

| 成员 | 签名 | 可见性 | 功能 | 参数 | 返回值 | 异常 |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| 构造函数 | `UserPars_NMR1D_Invresion_log()` | public | 设置测井默认布点与约束 | 无 | 实例 | 无 |
| `WaveName` | `string` get/set | public | 历史单回波曲线名 | 无 | `string` | 无 |
| `WaveNames` | `List<string>` get/set | public | 参与反演的回波曲线名集合 | 无 | 列表 | 无 |
| `DistName` | `string` get/set | public | 输出谱曲线名基，默认 `DIST` | 无 | `string` | 无 |
| `FitName` | `string` get/set | public | 输出拟合曲线名基，默认 `FECHO` | 无 | `string` | 无 |
| `PorosityCutoff` | `float` get/set | public | 孔隙度截止值，空值 -9999 | 无 | `float` | 无 |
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

<div style="page-break-after: always;"></div>

# 3. 使用规范和示例

## 3.1 安装与引用

在消费工程中引用 `BasePar.csproj`，或通过 NuGet 聚合包 `MRTALabAPI` 引用。本工程依赖 `BaseCommon` 与 `Newtonsoft.Json` 13.0.3，包内已包含相应依赖。

```xml
<PackageReference Include="MRTALabAPI" Version="1.1.6" />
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

测试记录来自本轮开发中的临时测试程序与可视化窗口，临时测试代码未纳入工程。

<div style="page-break-after: always;"></div>

# 更新日志

| 日期 | 变更章节 | 内容摘要 | 对应代码文件 |
| :--- | :--- | :--- | :--- |
| 2026-12-05 | 全文 | 公开副本首次生成，依据 `Class1.cs` | `Class1.cs` |
| 2026-12-13 | 封面 / 1.1 / 1.2 / 1.3 / 2.1 / 3 / 4 | 工程由占位改为实际实现：新增 Echo / Inversion / Log.SLB 三个命名空间的全部类型与成员说明；目标框架更正为 `net10.0`；依赖更新为引用 `BaseCommon` + `Newtonsoft.Json`；测试记录追加反演探针项 | `Echo/*.cs`、`Inversion/*.cs`、`Log/SLB/*.cs`、`BasePar.csproj` |
| 2026-12-13 | 目录 / 2.1 / 2.2 / 2.3 / 3 / 4 | 参照 `Readme-Mrta.BaseIO-2026.12.05.md` 结构重写：目录改为带页码点线的自动表格；2 章按三个命名空间分节，每节含类列表 / 调用关系图 / 使用说明；成员表统一为七列并逐类型配可独立运行示例 | `Readme-Mrta.BasePar-2026.12.05.md` |
