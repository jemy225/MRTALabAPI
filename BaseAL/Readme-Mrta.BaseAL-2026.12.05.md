<!-- 封面：不显示"封面"字样，仅呈现标题、版本、日期、作者。Cover: no "封面" caption; title/version/date/author only. -->

## BaseAL 算法程序集

文档版本：2026.12.05

日期：2026-12-05

作者：MRT&A Lab 磁共振技术与应用实验室

| 项目 | 内容 |
| :--- | :--- |
| 版权 | MRT&A Lab 磁共振技术与应用实验室 |
| 文档对应工程 | `BaseAL.csproj` |
| 根命名空间 | `Mrta.BaseAL` |
| 目标框架 | `net10.0` |
| 文档性质 | 项目说明 |
| 源码范围 | 14 个源文件 / 4 个命名空间 / 27 个类型 |

本文档只描述 `BaseAL` 工程源码中可确认的类型与成员。工程包含一维谱反演求解链路、SLB 回波预处理算法、T2 谱分析算法与 COSL EMRT 观测模式识别、回波成形与时深转换、新仪器 P/N 相位预处理，全部算法以 `BasePar` 参数类为输入输出契约。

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
<tr><td style="padding-left: 14pt;padding-top: 2pt; padding-bottom: 2pt; white-space: nowrap;"><a href="#21-mrtabasealcommoninversion" style="color: inherit; text-decoration: none;">2.1 Mrta.BaseAL.Common.Inversion</a></td><td style="width: 100%; border-bottom: 1px dotted #999; padding: 0 6pt 3pt 6pt;"></td><td style="text-align: right; padding-top: 2pt; padding-bottom: 2pt; white-space: nowrap;">5</td></tr>
<tr><td style="padding-left: 14pt;padding-top: 2pt; padding-bottom: 2pt; white-space: nowrap;"><a href="#22-mrtabasealloggingslb" style="color: inherit; text-decoration: none;">2.2 Mrta.BaseAL.Logging.SLB</a></td><td style="width: 100%; border-bottom: 1px dotted #999; padding: 0 6pt 3pt 6pt;"></td><td style="text-align: right; padding-top: 2pt; padding-bottom: 2pt; white-space: nowrap;">9</td></tr>
<tr><td style="padding-left: 14pt;padding-top: 2pt; padding-bottom: 2pt; white-space: nowrap;"><a href="#23-mrtabaseallogging" style="color: inherit; text-decoration: none;">2.3 Mrta.BaseAL.Logging</a></td><td style="width: 100%; border-bottom: 1px dotted #999; padding: 0 6pt 3pt 6pt;"></td><td style="text-align: right; padding-top: 2pt; padding-bottom: 2pt; white-space: nowrap;">15</td></tr>
<tr><td style="padding-left: 14pt;padding-top: 2pt; padding-bottom: 2pt; white-space: nowrap;"><a href="#24-mrtabasealloggingcosl" style="color: inherit; text-decoration: none;">2.4 Mrta.BaseAL.Logging.COSL</a></td><td style="width: 100%; border-bottom: 1px dotted #999; padding: 0 6pt 3pt 6pt;"></td><td style="text-align: right; padding-top: 2pt; padding-bottom: 2pt; white-space: nowrap;">16</td></tr>
<tr><td style="font-weight: bold;padding-top: 2pt; padding-bottom: 2pt; white-space: nowrap;"><a href="#3-使用规范和示例" style="color: inherit; text-decoration: none;">3. 使用规范和示例</a></td><td style="width: 100%; border-bottom: 1px dotted #999; padding: 0 6pt 3pt 6pt;"></td><td style="text-align: right; padding-top: 2pt; padding-bottom: 2pt; white-space: nowrap;">15</td></tr>
<tr><td style="padding-left: 14pt;padding-top: 2pt; padding-bottom: 2pt; white-space: nowrap;"><a href="#31-安装与引用" style="color: inherit; text-decoration: none;">3.1 安装与引用</a></td><td style="width: 100%; border-bottom: 1px dotted #999; padding: 0 6pt 3pt 6pt;"></td><td style="text-align: right; padding-top: 2pt; padding-bottom: 2pt; white-space: nowrap;">15</td></tr>
<tr><td style="padding-left: 14pt;padding-top: 2pt; padding-bottom: 2pt; white-space: nowrap;"><a href="#32-典型工作流" style="color: inherit; text-decoration: none;">3.2 典型工作流</a></td><td style="width: 100%; border-bottom: 1px dotted #999; padding: 0 6pt 3pt 6pt;"></td><td style="text-align: right; padding-top: 2pt; padding-bottom: 2pt; white-space: nowrap;">15</td></tr>
<tr><td style="padding-left: 14pt;padding-top: 2pt; padding-bottom: 2pt; white-space: nowrap;"><a href="#33-注意事项" style="color: inherit; text-decoration: none;">3.3 注意事项</a></td><td style="width: 100%; border-bottom: 1px dotted #999; padding: 0 6pt 3pt 6pt;"></td><td style="text-align: right; padding-top: 2pt; padding-bottom: 2pt; white-space: nowrap;">16</td></tr>
<tr><td style="font-weight: bold;padding-top: 2pt; padding-bottom: 2pt; white-space: nowrap;"><a href="#4-测试记录" style="color: inherit; text-decoration: none;">4. 测试记录</a></td><td style="width: 100%; border-bottom: 1px dotted #999; padding: 0 6pt 3pt 6pt;"></td><td style="text-align: right; padding-top: 2pt; padding-bottom: 2pt; white-space: nowrap;">16</td></tr>
<tr><td style="font-weight: bold;padding-top: 2pt; padding-bottom: 2pt; white-space: nowrap;"><a href="#更新日志" style="color: inherit; text-decoration: none;">更新日志</a></td><td style="width: 100%; border-bottom: 1px dotted #999; padding: 0 6pt 3pt 6pt;"></td><td style="text-align: right; padding-top: 2pt; padding-bottom: 2pt; white-space: nowrap;">17</td></tr>
</table>
<!-- TOC_END -->

<div style="page-break-after: always;"></div>

# 1. 项目结构与依赖关系

## 1.1 项目清单

下表列出解决方案中的非测试工程。测试工程不列入。

| 工程 | 目标框架 | 角色 |
| :--- | :--- | :--- |
| `BaseCommon` | `net10.0` | 通用 `INotifyPropertyChanged` 基类 |
| `BaseIO` | `net10.0` | 测井数据契约、工具与 DLIS / WIS / LAS / ADI / MRTA / CFF 格式读写 |
| `BaseAL` | `net10.0` | 一维谱反演求解器、SLB 回波处理 / 模式识别、T2 谱分析与 COSL EMRT 观测模式识别、回波成形 / 时深转换 / 新仪器 P/N 预处理算法 |
| `BasePar` | `net10.0` | 回波 / 反演 / T2 谱分析参数模型与 SLB / COSL 模块可序列化配置模型 |

`BaseAL.csproj` 通过 `ProjectReference` 引用 `BaseCommon` 与 `BasePar`。算法直接消费 `EchoBase` 与 `UserPars_NMR1D_Invresion`，不定义独立结果类，也不接收独立噪声回波。

## 1.2 调用关系图

```mermaid
graph LR
    subgraph INV["Mrta.BaseAL.Common.Inversion"]
        IF["IInversionSolver1D"]
        FS["FastSpectSolver1D"]
        SN["EchoSnrCalculator"]
    end

    subgraph SLB["Mrta.BaseAL.Logging.SLB"]
        EA["SLB_EchoProAlgorithm"]
        MD["SLB_DlisParseMode"]
        GS["EchoGroupSpec / EchoGroupResult"]
        PR["EchoProcessResult / EchoDifferenceResult"]
        FP["FaceParams / AcquisitionParams 等"]
    end

    subgraph LOG["Mrta.BaseAL.Logging"]
        TAA["T2AnalysisAlgorithm"]
        TAR["T2AnalysisResult"]
        TCF["T2CutoffFinder (internal)"]
    end

    subgraph COSL["Mrta.BaseAL.Logging.COSL"]
        CPM["COSL_ParseMode"]
        CEG["EchoGroupPars / DetectResult"]
        CEA["COSL_EchoProAlgorithm"]
        CED["COSL_EchoDepthBuilder"]
        CNP["COSL_NewToolPrePro"]
    end

    subgraph PAR["Mrta.BasePar"]
        EP["EchoBase / EchoDE"]
        UP["UserPars_NMR1D_Invresion"]
        CFG["SLB_EchoPro 配置"]
        TAP["T2AnalysisPars"]
    end

    IF --> FS
    FS --> SN
    FS --> EP
    FS --> UP
    EA --> FP
    EA --> GS
    EA --> PR
    EA --> CFG
    MD --> CFG
    PR --> GS
    TAA --> TAR
    TAA --> TCF
    TAA --> TAP
    TAR --> TAP
    CPM --> CEG
    CNP --> CEA
    CEA --> CED
    CED --> EHC["EchoDepthPlan / EchoDepthCurve"]
```

图 1：BaseAL 内部组成与对 BasePar 的依赖图

图中 `Mrta.BasePar` 节点仅用于说明算法的输入输出契约，不属于本工程。`SLB_EchoProAlgorithm` 的四个嵌套结果类型（`EchoFormResult`、`AcquisitionParams`、`SubMeasurement`、`FaceParams`）在 2.2 节说明。COSL 链中 `COSL_NewToolPrePro` 做新仪器 P/N 相位预处理，`COSL_EchoProAlgorithm` 做回波成形，`COSL_EchoDepthBuilder` 做时深转换，详见 2.4 节。

## 1.3 内部调用链

- 一维反演：`IInversionSolver1D.Solve` → `FastSpectSolver1D.Solve` → `EchoSnrCalculator.EstimateSnr` → 结果写回 `UserPars_NMR1D_Invresion` / `Echo.EchoFit`。
- 采集参数解析：`SLB_EchoProAlgorithm.TryResolveAcquisitionParameters` → `AcquisitionParams`（`NoG` / `NoE[]` / `Tw[]` / `Te[]`）。
- 多组回波处理：`SLB_EchoProAlgorithm.ProcessGroups` → `EchoProcessResult` → `EchoGroupResult[]` → `EchoDifferenceResult`（F = A − B）。
- 仪器模式识别：`SLB_DlisParseMode.Detect` → 测量模式标识（CMR / CMR-Plus / CMR-NG / CMR-NG2）。
- COSL 观测模式识别：`COSL_ParseMode.Detect`（按频率数 / TE 集合 / TW 下限匹配内置模式表，贴合度打分排序）→ 模式标识 + 候选列表 `DetectResult`。
- T2 谱分析：`T2AnalysisAlgorithm.Process` → 按深度段解析 `T2AnalysisPars.Segments` → `T2CutoffFinder.Compute`（波谷方式）→ 孔隙度 / 饱和度 / T2LM / 三渗透率计算 → `T2AnalysisResult` → `BuildNamedOutputs`。
- COSL 回波成形：`COSL_NewToolPrePro.Build`（新仪器 P/N 交错合并）→ `COSL_EchoProAlgorithm.Process`（相位 / 刻度 / PAPS 叠加）→ `EchoFormResult.Es`（时间域标准回波）。
- COSL 时深转换：`COSL_EchoDepthBuilder.Build` → `PrepareDepthCurve` → `BuildEqualSpaceIndex`（按原始深度点数取层）→ `ConvertEchoToDepth` → `EchoDepthPlan.Curves`（深度域 ECHO01.. + 编组）。

## 1.4 尚未实现的功能

| 位置 | 功能 | 源码依据 |
| :--- | :--- | :--- |
| `Common.Inversion` | SVD / NNLS / SIRT 等其他 `IInversionSolver1D` 实现 | 源码未声明【待确认】 |
| `Mrta.BaseAL` | 岩心实验 / 井场扫描场景处理器与二维谱反演内核 | 源码未声明【待确认】 |


<div style="page-break-after: always;"></div>

# 2. 详细内容

## 2.1 Mrta.BaseAL.Common.Inversion

### 2.1.1 类列表

| 类名 | 职责 | 公开成员数 |
| :--- | :--- | :--- |
| `IInversionSolver1D` | 一维反演求解器策略接口 | 1 |
| `FastSpectSolver1D` | 非负 + Tikhonov 正则（BRD）一维谱快速求解器 | 1 |
| `EchoSnrCalculator` | 从回波幅度稳健估计信噪比 | 2 |

### 2.1.2 类之间的调用关系

```mermaid
graph LR
    IF["IInversionSolver1D"] --> FS["FastSpectSolver1D"]
    FS --> SN["EchoSnrCalculator"]
    FS --> EP["BasePar.EchoBase"]
    FS --> UP["BasePar.UserPars_NMR1D_Invresion"]
```

图 2：Common.Inversion 命名空间类型关系图

`FastSpectSolver1D` 是接口当前唯一实现，求解时调用 `EchoSnrCalculator` 估计信噪比，并把谱与拟合回波写回传入的参数对象。

### 2.1.3 各类使用说明

各成员表格的「可见性」列按源码标注，覆盖 public / protected / private；私有方法不逐行展开，仅在说明段中指出。

**`IInversionSolver1D`（接口，public）**

`public interface IInversionSolver1D`，命名空间 `Mrta.BaseAL.Common.Inversion`，源码 `Common/Inversion/IInversionSolver1D.cs`。

职责：一维反演求解器策略接口，便于后续增加 SVD / NNLS / SIRT 等实现。求解结果直接写回传入的参数对象与回波，不依赖独立噪声回波。

| 成员 | 签名 | 可见性 | 功能 | 参数 | 返回值 | 异常 |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `Solve` | `bool Solve(EchoBase echo, UserPars_NMR1D_Invresion pars)` | public | 对单点 / 单深度回波做一维谱反演 | `echo` 为回波数据与参数，`pars` 同时作参数与结果容器 | 是否成功 | 无 |

失败原因见 `pars.Message`。接口本身不声明抛出异常。

```csharp
using Mrta.BaseAL.Common.Inversion;
using Mrta.BasePar.Echo;
using Mrta.BasePar.Inversion;

IInversionSolver1D solver = new FastSpectSolver1D();
bool ok = solver.Solve(new EchoCPMG(), new UserPars_NMR1D_Invresion());
```

**`FastSpectSolver1D`（类，public）**

`public class FastSpectSolver1D : IInversionSolver1D`，源码 `Common/Inversion/FastSpectSolver1D.cs`。

职责：移植自 HERS2.5 的 `SpectAL.FastSpect`（非负约束 + Tikhonov 正则的 BRD 求解）。私有方法 `SWP`（Gauss-Jordan 选主元消去）与 `REVMAX`（非负最小二乘）一并移植。相对原版做了四点稳健性修正：矩阵按 `NoE` / `NoC` 动态分配；CHI 只累计参与反演的有效回波；`SWP` 增加主元接近零保护；不再需要独立噪声回波。当 `pars.IsLimitAlfa = true` 时执行旧版二次自适应反演：首次求解后用 `GetSNRFromSpect`（私有，`CHI` / 拟合回波 / 有效点数）估计 SNR，再经 `GetLimitAlfa`（私有，截断 `[0.01, 50]`）重算正则因子并二次 `FastSpect`，覆盖谱与拟合回波，对齐旧版 SpectAL 口径。

| 成员 | 签名 | 可见性 | 功能 | 参数 | 返回值 | 异常 |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `Solve` | `bool Solve(EchoBase echo, UserPars_NMR1D_Invresion pars)` | public | 执行一维谱反演并写回结果 | `echo` 提供回波幅度，`pars` 提供布点 / 正则化参数 | `true` 成功 | 内部捕获并写入 `pars.Message` |

回波幅度优先取 `EchoAmpCal`，否则取 `EchoAmp`；`pars` 提供 `XNoCount` / `XMin` / `XMax` / `StartEchoNo_ALL` / `Alfa` / `TE` / `IsBoundaryConstraint` / `IsLimitAlfa`。`Alfa` 由上层按组写入：测井场景默认由 `UserPars_NMR1D_Invresion_log` 的按组手动值（A/F=0.6、P=0.5）提供；`IsLimitAlfa=true` 时忽略该初值、改由二次自适应重算。写回字段为 `XScaleResult` / `XAmpResult` / `CHI` / `SNR` / `Success` / `Message` 与 `echo.EchoFit`。失败情形包括回波不足 3 点、参数为空或计算异常。

```csharp
using Mrta.BaseAL.Common.Inversion;
using Mrta.BasePar.Echo;
using Mrta.BasePar.Inversion;

var echo = new EchoCPMG
{
    TE = 0.2f, NoE = 4, EchoAmp = new float[] { 100, 80, 64, 51 }
};
var pars = new UserPars_NMR1D_Invresion
{
    XNoCount = 30, XMin = 0.3f, XMax = 3000f, IsBoundaryConstraint = true
};
var solver = new FastSpectSolver1D();
if (solver.Solve(echo, pars))
{
    double[] spectrum = pars.XAmpResult; // T2 谱
    float[] fit = echo.EchoFit;          // 拟合回波
}
```

**`EchoSnrCalculator`（静态类，public）**

`public static class EchoSnrCalculator`，源码 `Common/Inversion/EchoSnrCalculator.cs`。

职责：从单条回波幅度序列稳健估计噪声水平并计算 SNR。对相邻回波做一阶差分消除衰减趋势，用差分序列的中位数绝对偏差（MAD）估计噪声标准差，信号幅度取回波串最大有效值。

| 成员 | 签名 | 可见性 | 功能 | 参数 | 返回值 | 异常 |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `NullValue` | `const float = -9999f` | public | 空值标记 | 无 | `float` | 无 |
| `EstimateSnr` | `static float EstimateSnr(float[]? echoAmp)` | public | 估计信噪比 = 信号峰值 / 噪声标准差 | `echoAmp` 为单深度回波幅度序列 | `float` | 无 |
| `EstimateSnrCurve` | `static float[] EstimateSnrCurve(float[]? echoValues, int noE)` | public | 逐深度估计信噪比，生成 SNR 曲线 | `echoValues` 为按深度优先展平的波形，`noE` 为每深度回波数 | `float[]`，每深度一个值 | 无 |

过滤 `NaN` / `Infinity` / `≤ -9000` 的无效值；有效数据不足 4 点或噪声估计为零时返回 `-9999`。不需要额外噪声回波。`EstimateSnrCurve` 内部逐深度调用 `EstimateSnr`，供回波处理模块输出 SNR* 曲线使用。

```csharp
using Mrta.BaseAL.Common.Inversion;

float snr = EchoSnrCalculator.EstimateSnr(
    new float[] { 100, 80, 64, 51, 41 });
float[] snrCurve = EchoSnrCalculator.EstimateSnrCurve(
    new float[] { 100, 80, 64, 51, 41, 95, 76, 61 }, 4);
```

## 2.2 Mrta.BaseAL.Logging.SLB

### 2.2.1 类列表

| 类名 | 职责 | 公开成员数 |
| :--- | :--- | :--- |
| `SLB_EchoProAlgorithm` | 回波预处理算法与采集参数解析（含 4 个嵌套结果类型） | 6 |
| `SLB_DlisParseMode` | SLB DLIS 测量模式识别 | 5 |
| `EchoGroupSpec` | 单组回波规格 | 6 |
| `EchoGroupResult` | 单组回波处理结果 | 3 |
| `EchoProcessResult` | 多组回波处理整体结果与编组映射 | 9 |
| `EchoDifferenceResult` | 差分组 F = A − B 派生结果 | 6 |

### 2.2.2 类之间的调用关系

```mermaid
graph LR
    EA["SLB_EchoProAlgorithm"] --> FR["EchoFormResult"]
    EA --> AP["AcquisitionParams"]
    AP --> SM["SubMeasurement"]
    EA --> FP["FaceParams"]
    EA --> GS["EchoGroupSpec"]
    GS --> GR["EchoGroupResult"]
    GR --> PR["EchoProcessResult"]
    PR --> DR["EchoDifferenceResult"]
    MD["SLB_DlisParseMode"] --> CFG["BasePar.SLB_EchoPro"]
    EA --> CFG
```

图 3：Logging.SLB 命名空间类型关系图

`SLB_EchoProAlgorithm` 的四个嵌套类型以虚线框语义归入算法类；`EchoProcessResult` 在 A、B 均编组时派生 `EchoDifferenceResult`。

### 2.2.3 各类使用说明

**`SLB_EchoProAlgorithm`（静态类，public）**

`public static class SLB_EchoProAlgorithm`，源码 `Logging/SLB/SLB_EchoProAlgorithm.cs`。

职责：SLB 回波预处理算法（CMR Echo Form）——相位角计算、回波深度叠加与旋转、孔隙度刻度，以及从工区采集参数解析 NoG / NoE / Tw / Te、编组建议与差分组派生。纯算法，不依赖文件 IO，输入输出均为内存数组。

采集参数映射规则：`NWT` 为向量（每元素为一个子测量的回波组数，不 +1）；`NECH_V` / `PT_V` 为「子测量数 × 最大组数」二维向量按行优先切块；`NECH_V → NoE[]`；`PT_V`（秒）→ `Tw[] = 原值 × 1000`；`TCP_V`（微秒，半回波间隔）→ `Te[] = 原值 × 2 ÷ 1000`，槽位缺失或为 0 时用 `TCP` 标量兜底。

| 成员 | 签名 | 可见性 | 功能 | 参数 | 返回值 | 异常 |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `Pai` | `const double = 3.1415926` | public | 圆周率常量，与历史算法一致 | 无 | `double` | 无 |
| `TryResolveAcquisitionParameters` | `static bool TryResolveAcquisitionParameters(IReadOnlyDictionary<string,string>, out AcquisitionParams?)` | public | 从工区参数流解析采集参数 | 参数名到 Flow 文本的映射（大小写不敏感）、输出参数 | 成功返回 true | 无 |
| `Process` | `static EchoFormResult Process(float[], float[], float[], int, int, FaceParams)` | public | 单组回波相位计算、叠加旋转与刻度 | 同相 / 正交 / 刻度曲线，深度点数，采样点数，界面参数 | 结果对象 | 无 |
| `ProcessGroups` | `static EchoProcessResult ProcessGroups(float[], float[], float[], int, int, EchoGroupSpec[], bool, FaceParams)` | public | 多组回波处理并按角色编组 | 同上，另加组规格数组与共用相位开关 | 结果对象 | 无 |
| `SuggestRoles` | `static int[] SuggestRoles(EchoGroupSpec[])` | public | 按 Tw / Te 判据给编组角色建议 | 组规格数组 | 角色数值数组 | 无 |
| `DeriveDifference` | `static EchoDifferenceResult DeriveDifference(float[], int, float, float, float[], int, float, int)` | public | 派生差分组 F = A − B | A / B 回波、回波数、Tw、Te、深度点数 | 派生结果 | 无 |

`ProcessGroups` 的 `groups` 顺序为采集顺序；`sharedPhase = true` 表示全组共用一套相位角，否则各组独立。输入非法时结果对象的 `Success = false`，原因写入 `ErrorMessage`。A / B 任一深度首回波为空值（`NaN` 或 `≤ -9999`）时，该深度的 F 整条写 `-9999`。

```csharp
using System.Collections.Generic;
using Mrta.BaseAL.Logging.SLB;

var flow = new Dictionary<string, string>
{
    ["NWT"] = "1, 6, 1, 6",
    ["NECH_V"] = "500, 500, 500, 500, 500, 500",
    ["PT_V"] = "10, 10, 10, 10, 10, 10",
    ["TCP_V"] = "100, 100, 100, 100, 100, 100"
};
if (SLB_EchoProAlgorithm.TryResolveAcquisitionParameters(flow, out var acq))
{
    int noG = acq!.NoG; // 展开后的总组数
}
```

**`SLB_EchoProAlgorithm` 嵌套结果类型**

源码同 `Logging/SLB/SLB_EchoProAlgorithm.cs`，均为 `SLB_EchoProAlgorithm` 的 `public sealed class` 嵌套类型。

| 类型 | 成员 | 签名 | 可见性 | 功能 | 参数 | 返回值 | 异常 |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `EchoFormResult` | `PhaDa` / `PhaDp` | `float[]` | public | 第一 / 第二组相位角 | 无 | 数组 | 无 |
| | `EchoA` / `EchoP` | `float[]` | public | 第一 / 第二组回波串（展平） | 无 | 数组 | 无 |
| `AcquisitionParams` | `NoG` | `int` | public | 展开后总组数 = Σ NWT[i] | 无 | `int` | 无 |
| | `NoE` / `Tw` / `Te` | `int[]` / `float[]` | public | 各组回波数 / 等待时间 / 间隔 | 无 | 数组 | 无 |
| | `SubMeasurements` | `SubMeasurement[]` | public | 按子测量分组的参数 | 无 | 数组 | 无 |
| `SubMeasurement` | `Index` / `GroupCount` | `int` | public | 子测量序号 / 组数 | 无 | `int` | 无 |
| | `NoE` / `Tw` / `Te` | `int[]` / `float[]` | public | 该子测量各组参数 | 无 | 数组 | 无 |
| `FaceParams` | `NoEsta` / `NoEend` | `int` | public | 相位角起止回波号，默认 2 / 20 | 无 | `int` | 无 |
| | `LevPha` / `LevStk` | `int` | public | 相位 / 回波叠加级别，默认 2 / 1 | 无 | `int` | 无 |
| | `Conv` | `float` | public | 刻度因子，默认 100 | 无 | `float` | 无 |

四类字段均为可写字段而非属性，构造后由算法或调用方直接赋值。

```csharp
using Mrta.BaseAL.Logging.SLB;

var face = new SLB_EchoProAlgorithm.FaceParams
{
    NoEsta = 2, NoEend = 20, Conv = 100f
};
var acq = new SLB_EchoProAlgorithm.AcquisitionParams { NoG = 14 };
```

**`SLB_DlisParseMode`（静态类，public）**

`public static class SLB_DlisParseMode`，源码 `Logging/SLB/SLB_DlisParseMode.cs`。

职责：根据扫描到的全部曲线与参数判定仪器测量模式（CMR / CMR-Plus / CMR-NG / CMR-NG2）。关键陷阱：四类文件的 `CMR_TYPE` 值全部为 `CMR-PLUS`，不可作首要判据，故降级为兜底。

判定优先级：① `ARMTYPE_PPC2`（NG2 独有）；② 固件版本 `DSP_VERS` / `DHC_VERS`；③ `TOOL_MAP` 仪器型号；④ 最老 CMR 板卡 / 固件特征；⑤ 曲线特征（`T1_DIST`、PPC 通道数）；⑥ `CMR_TYPE` 等类型参数兜底；⑦ 曲线组合兜底。

| 成员 | 签名 | 可见性 | 功能 | 参数 | 返回值 | 异常 |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `ModeCmr` | `const string = "CMR"` | public | CMR 模式标识 | 无 | `string` | 无 |
| `ModeCmrPlus` | `const string = "CMR-Plus"` | public | CMR-Plus 模式标识 | 无 | `string` | 无 |
| `ModeCmrNg` | `const string = "CMR-NG"` | public | CMR-NG 模式标识 | 无 | `string` | 无 |
| `ModeCmrNg2` | `const string = "CMR-NG2"` | public | CMR-NG2 模式标识 | 无 | `string` | 无 |
| `Detect` | `static string Detect(IReadOnlyList<string>, IReadOnlyDictionary<string,string>)` | public | 识别测量模式 | 曲线名集合、参数名到值的映射 | 模式标识，无法判定为空串 | 无 |

```csharp
using System.Collections.Generic;
using Mrta.BaseAL.Logging.SLB;

string mode = SLB_DlisParseMode.Detect(
    new List<string> { "T1_DIST" },
    new Dictionary<string, string> { ["DSP_VERS"] = "16,103" });
```

**多组回波处理数据类型**

命名空间 `Mrta.BaseAL.Logging.SLB`，源码 `Logging/SLB/SLB_EchoProAlgorithm.cs`，四类 `public sealed class`。

职责：`EchoGroupSpec` 描述输入组规格，`EchoGroupResult` 保存单组输出，`EchoProcessResult` 汇总全部组与编组下标，`EchoDifferenceResult` 保存 F = A − B 派生结果。

| 类型 | 成员 | 签名 | 可见性 | 功能 | 参数 | 返回值 | 异常 |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `EchoGroupSpec` | `GroupNo` / `NoE` / `SplitOffset` | `int` | public | 组号 / 回波数 / 起始偏移 | 无 | `int` | 无 |
| | `Tw` / `Te` / `Role` | `float` / `float` / `int` | public | 等待时间 / 间隔 / 编组角色 | 无 | 对应类型 | 无 |
| `EchoGroupResult` | `GroupSpec` | `EchoGroupSpec` | public | 本组规格 | 无 | 实例 | 无 |
| | `Phase` / `Echo` | `float[]` | public | 相位角 / 刻度后标准回波串 | 无 | 数组 | 无 |
| `EchoProcessResult` | `Success` / `ErrorMessage` | `bool` / `string` | public | 处理状态 / 失败原因 | 无 | 对应类型 | 无 |
| | `Groups` | `List<EchoGroupResult>` | public | 各组结果 | 无 | 列表 | 无 |
| | `SharedPhase` | `float[]` | public | 共用相位角，独立模式为空 | 无 | 数组 | 无 |
| | `StandardGroupIndex` / `ClayGroupIndex` | `int` | public | A / P 组下标，无则 -1 | 无 | `int` | 无 |
| | `RoleGroupIndex` | `Dictionary<int,int>` | public | 角色 → 组下标映射 | 无 | 字典 | 无 |
| | `DiffEcho` | `EchoDifferenceResult?` | public | 派生的差分组 | 无 | 实例或 null | 无 |
| | `IndexOfRole(int)` | `int` | public | 取指定角色的组下标 | `role` 为角色数值 | 下标或 -1 | 无 |
| `EchoDifferenceResult` | `Success` / `ErrorMessage` | `bool` / `string` | public | 派生状态 / 失败原因 | 无 | 对应类型 | 无 |
| | `Echo` | `float[]` | public | 差回波串（展平） | 无 | 数组 | 无 |
| | `NoE` / `Tw` / `Te` | `int` / `float` / `float` | public | 回波数 / 等待时间 / 间隔 | 无 | 对应类型 | 无 |

`IndexOfRole(int)` 的 `role` 取值与 `Mrta.BasePar.Log.SLB.EchoRole` 一致（1 = A、2 = B、3 = C、4 = D、5 = P），未编组返回 -1。差分组 `NoE = min(NoEA, NoEB)`、`Tw = TwA − TwB`、`Te = TeA`。

```csharp
using Mrta.BaseAL.Logging.SLB;

var spec = new EchoGroupSpec
{
    GroupNo = 1, NoE = 500, SplitOffset = 0,
    Tw = 10000, Te = 0.2f, Role = 1
};
int aIndex = new EchoProcessResult().IndexOfRole(1); // -1（空结果）
```

## 2.3 Mrta.BaseAL.Logging

本命名空间实现 T2 谱分析算法（孔隙度 / 渗透率 / 束缚水饱和度），把上游一维反演输出的 T2 谱（DIST*）逐深度换算为解释曲线。算法参考历史 `ParanAL.cs`，输入为展平谱数组与 `BasePar.Analysis.T2AnalysisPars`，结果为纯内存对象 `T2AnalysisResult`，不直接落盘。

### 2.3.1 类列表

| 类名 | 职责 | 公开成员数 |
| :--- | :--- | :--- |
| `T2AnalysisAlgorithm` | T2 谱分析主算法，逐深度输出孔隙度 / 渗透率等曲线 | 1 |
| `T2AnalysisResult` | 分析结果，含全部输出曲线与命名输出方法 | 19 |
| `T2CutoffFinder` | internal，波谷搜索法求 T2 截止值 | 1 |
| `EchoProcessingHelper` | 回波成形通用工具：空值修补 / 因子展开 / 相位配对 / 增益曲线匹配 | 12 |
| `EchoGroupMeta` | 单组元数据（名称 / NoE / TE / TW），metadata provider 的通用载体 | 4 |
| `IEchoGroupMetaProvider` | 编组元数据提供者接口（SLB / COSL / EchoPara 三种实现） | 2 |
| `SlbEchoGroupMetaProvider` | 从 `SLB_EchoPro` Flow 解析 SLB 编组元数据 | 2 |
| `CoslEchoGroupMetaProvider` | 从 `COSL_EchoPro` Flow 解析 COSL 编组元数据 | 2 |
| `EchoParaMetaProvider` | 从 COSL `EchoPara` Flow 解析编组元数据 | 2 |
| `EchoGroupMetaFactory` | 编组元数据工厂，含派生差分组 F 的 `AddDerivedF` | 1 |

### 2.3.2 类之间的调用关系

```mermaid
graph LR
    AA["T2AnalysisAlgorithm"] --> AR["T2AnalysisResult"]
    AA --> ACF["T2CutoffFinder (internal)"]
    AA --> TAP["Mrta.BasePar.Analysis.T2AnalysisPars"]
    AR --> TAP
```

图：Logging 命名空间类型关系图

`T2CutoffFinder` 为 internal 实现细节，仅在 `T2AnalysisAlgorithm` 的波谷搜索截止方式（方式 1）中调用。

### 2.3.3 各类使用说明

**`T2AnalysisAlgorithm`（类，public sealed）**

| 成员 | 签名 | 可见性 | 功能 | 参数 | 返回值 | 异常 |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `Process` | `(float[], int, T2AnalysisPars, float[]?)` | public | 执行整井 T2 谱分析 | 展平谱（depthCount × noC）、深度点数、参数、可选 T2C 输入曲线 | `T2AnalysisResult` | 无 |

`Process` 的四项参数：`dist` 为行主序展平谱，无效谱填 `-9999`；`depthCount` 为深度点数；`pars` 提供分段表、T2C 方式、含氢校正、渗透率模型与输出名；`cutoffInput` 仅在 `T2CutoffMethod.InputCurve` 方式下必填（长度 ≥ depthCount），其它方式可传 `null`。结果中每个数组长度为 depthCount，失败深度统一 `-9999`。

**`T2AnalysisResult`（类，public sealed）**

| 成员 | 签名 | 可见性 | 功能 | 参数 | 返回值 | 异常 |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `Success` / `Message` / `DepthCount` | `bool` / `string` / `int` 字段 | public | 是否成功、说明、深度点数 | 无 | — | 无 |
| `T2CV` | `float[]` 字段 | public | T2 截止值 | 无 | — | 无 |
| `PMT` / `PME` / `PMF` / `PMB` | `float[]` 字段 | public | 总 / 有效 / 可动 / 束缚孔隙度 | 无 | — | 无 |
| `PMCL` / `PMCC` | `float[]` 字段 | public | 粘土束缚 / 毛管束缚孔隙度 | 无 | — | 无 |
| `SWB` / `SWBF` | `float[]` 字段 | public | 束缚水饱和度 / 频谱法束缚水饱和度 | 无 | — | 无 |
| `T2LM` / `T2LMF` / `T2LMB` | `float[]` 字段 | public | 全谱 / 可动 / 束缚 T2 对数均值 | 无 | — | 无 |
| `KSDR` / `KTIM` / `KSTC` | `float[]` 字段 | public | SDR / TIM / STC(Coates) 渗透率 | 无 | — | 无 |
| `PMBn` / `PMFn` | `List<float[]>` 字段 | public | 多截止值束缚 / 可动孔隙度 PMB1~7 / PMF1~7 | 无 | — | 无 |
| `BuildNamedOutputs` | `(T2AnalysisPars)` | public | 按自定义输出名生成「曲线名 → 值数组」列表 | 分析参数 | `List<KeyValuePair<string, float[]>>` | 无 |

空名称或空数组的输出曲线会被 `BuildNamedOutputs` 跳过；多截止值曲线名由前缀加序号（从 1 起）生成。

**`T2CutoffFinder`（类，internal sealed）**

| 成员 | 签名 | 可见性 | 功能 | 参数 | 返回值 | 异常 |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `Compute` | `(float[], float[], int)` | public | 波谷搜索法求单个谱的 T2 截止值 | 谱、T2 轴、布点数 | `float` | 无 |

```csharp
// 对 2 个深度点、每点 30 布点的 T2 谱做分析 / Analyze a 2-depth, 30-bin T2 spectrum
using Mrta.BaseAL.Logging;
using Mrta.BasePar.Analysis;

int noC = 30, depthCount = 2;
float[] dist = new float[depthCount * noC];
for (int i = 0; i < dist.Length; i++) dist[i] = 1f; // 示例数据
var pars = new T2AnalysisPars { CutoffMethod = T2CutoffMethod.Constant };
pars.Segments.Add(new T2SpectrumSegItem { TopDepth = -9999f, BotDepth = 10000f, T2C = 33f });
T2AnalysisResult result = new T2AnalysisAlgorithm().Process(dist, depthCount, pars);
Console.WriteLine(result.Success); // True
```

**`EchoProcessingHelper`（类，public static）**

回波成形通用工具，供 SLB / COSL 两条链路复用。

| 成员 | 签名 | 可见性 | 功能 | 参数 | 返回值 | 异常 |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `RawCurveDataCorrect` | `(float[], int, int, int)` | public | 空值修补与首点修正 | 采样值、深度点数、每点采样数、首有效层起点 | `void` | 无 |
| `ExpandGroupValue` | `(float[]?, int, int, float)` | public | 按组标量展开为逐层因子 | 组值、组序号、层数、回退值 | `float[]` | 无 |
| `PadFactor` | `(float[]?, int, float, float)` | public | 因子补齐到指定长度 | 源数组、目标长度、填充值、无效阈值 | `float[]` | 无 |
| `RepeatValue` | `(float, int)` | public | 标量重复成数组 | 值、长度 | `float[]` | 无 |
| `BuildTempFactorForLength` | `(float[], int, float)` | public | 温度因子按层数构建 | 原始温度、层数、温校基准 | `float[]` | 无 |
| `PairedEchoName` | `(string, string, Func<string, bool>)` | public | 由组名拼相位配对波形名 | 组名、目标前缀、存在性回调 | `string` | 无 |
| `MatchGainCurveName` | `(float, float, int, int)` | public | 按频率匹配增益曲线名 | 组频率、容差、最大频号、参数 | `string` | 无 |
| `ForwardFill` | `(float[], float)` | public | 一维前向填充 | 数组、阈值 | `float[]` | 无 |
| `BuildRloopFromWave` / `BuildRloopFromCurve` | `(float[], int, int)` / `(float[])` | public | 由波形 / 曲线构建增益 rloop | 采样值及维度 | `float[]?` | 无 |

**编组元数据提供者**（`EchoGroupMeta`、`IEchoGroupMetaProvider` 及三个实现、`EchoGroupMetaFactory`）

由各上游回波模块配置流解析出「曲线名 → 回波元数据（NoE / TE / TW）」，供 T2 谱反演等下游统一取参；新增仪器只需增加 `IEchoGroupMetaProvider` 实现，下游无需改动。三个实现分别读 `SLB_EchoPro`、`COSL_EchoPro`、COSL `EchoPara` 三种 Flow；`EchoGroupMetaFactory.AddDerivedF` 在 A / B 均存在时补出派生差分组 F。

```csharp
using Mrta.BaseAL.Logging;
using System.Collections.Generic;

IEchoGroupMetaProvider provider = new CoslEchoGroupMetaProvider();
// json 为工区中 COSL_EchoPro 配置流文本
if (provider.TryParse(json, out IReadOnlyDictionary<string, EchoGroupMeta> metas))
{
    EchoGroupMetaFactory.AddDerivedF((IDictionary<string, EchoGroupMeta>)metas);
    EchoGroupMeta a = metas["ECHOA"];
    int noe = a.NoE; // 该组回波个数
}
```

## 2.4 Mrta.BaseAL.Logging.COSL

本命名空间实现 COSL EMRT 观测模式识别与回波处理链路。观测模式识别依据采集到的回波组数、采集频率数、各组 TE / TW 参数，判定所用观测模式（PPOil / PPGas 等十三种），模式表内置于代码，来源为《磁共振测井数据精细处理软件模块开发_综合研究报告_2025.08.26》表 3.2-1 与表 3.2-2。回波处理链路包括新仪器 P/N 相位预处理（`COSL_NewToolPrePro`）、回波成形（`COSL_EchoProAlgorithm`）与时深转换（`COSL_EchoDepthBuilder`）。全部算法不依赖文件 IO，也不引用 BaseIO，组参数以 `BasePar` 类型承载，其余输入输出均为内存对象。

### 2.4.1 类列表

| 类名 | 职责 | 公开成员数 |
| :--- | :--- | :--- |
| `COSL_ParseMode` | 观测模式识别静态类，含内置模式表与两级判定 | 20 |
| `EchoGroupPars` | 判定用单组回波参数（嵌套 struct） | 5 |
| `DetectResult` | 识别结果（命中模式 + 候选 + 判定摘要，嵌套类） | 7 |
| `COSL_NewToolPrePro` | 新仪器 P/N 相位预处理（交错合并 + 深度轴还原） | 5 |
| `COSL_EchoProAlgorithm` | 回波成形算法（相位 / 刻度 / PAPS 叠加 / 时深） | 30+ |
| `COSL_EchoDepthBuilder` | 时深转换编组编排（时间域回波 → 深度域 ECHO） | 1 |
| `EchoTimeInput` | 成形输出的时间域回波组（组号 / NoE / TE / TW / 角色 / Es） | 9 |
| `EchoDepthCurve` | 单个深度域 ECHO 曲线（名称 + 值 + NoE） | 3 |
| `EchoDepthPlan` | 时深转换结果（顶底深 + 曲线列表 + EchoPara） | 4 |
| `EchoGroupSpec` | COSL 成形组规格（组号 / NoE / TE / TW / 是否参与） | 5 |
| `EchoWeightItem` | PAPS 叠加权重项 | 2 |

### 2.4.2 类之间的调用关系

```mermaid
graph LR
    CPM["COSL_ParseMode.Detect"] --> EGP["EchoGroupPars[]"]
    CPM --> DR["DetectResult"]
    DR --> CD["Candidates / Mode / Detail"]
    CNP["COSL_NewToolPrePro.Build"] --> PPR["PreProResult"]
    CNP --> PA["PhasePair"]
    CEA["COSL_EchoProAlgorithm.Process"] --> EFR["EchoFormResult"]
    CEA --> FP["FaceParams"]
    CED["COSL_EchoDepthBuilder.Build"] --> EDP["EchoDepthPlan"]
    EDP --> EDC["EchoDepthCurve[]"]
    CEA --> CED
```

图：Logging.COSL 命名空间类型关系图

`Detect` 接收 `EchoGroupPars` 数组，返回 `DetectResult`；`EchoGroupPars` 只承载 TE / TW / FREQ / NoE 四个标量，便于从 CFF 回波组直接构造，不产生跨层依赖。回波处理链中，`COSL_NewToolPrePro.Build` 结果供成形消费，`COSL_EchoProAlgorithm.Process` 输出的时间域 `Es` 交给 `COSL_EchoDepthBuilder.Build` 做时深转换。

### 2.4.3 各类使用说明

各成员表格的「可见性」列按源码标注，覆盖 public / internal / private。

**`COSL_ParseMode`（静态类，public）**

`public static class COSL_ParseMode`，源码 `Logging/COSL/COSL_ParseMode.cs`。

职责：按频率数、TE 集合、TW 下限三项硬判据筛选内置模式表，识别 COSL EMRT 观测模式。通过硬判据的模式按贴合度打分排序：模式 TE 集合中未被实测覆盖的越少越贴合（每项扣 10 分）、TW 落在报告示例上界内加分（20 分）、频率数精确匹配优先于通配模式（5 分）；得分最高者命中，其余列候选。TW 上限不作为硬判据（报告表 TW 为某次采集示例值，仪器会自适应），超界仅扣分并在摘要中提示人工确认采集变体（如 PPGAS6F_2 / PPHOLI6F_2）。空值 `-9999.9` 的组不参与判定。

| 成员 | 签名 | 可见性 | 功能 | 参数 | 返回值 | 异常 |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `ModeStwte` ~ `ModeDtw` | `const string`（13 个模式标识） | public | 模式名常量：STWTE / PP / PPOIL / PPGAS / PPLO / PPHO / HRT1T2 / FBW / T2D / T2T1 / T2T1D / 3D / DTW | 无 | `string` | 无 |
| `Detect` | `static DetectResult Detect(IReadOnlyList<EchoGroupPars>)` | public | 执行观测模式识别 | 从 CFF 解析出的回波组参数集合 | 识别结果 | 无 |
| `GetTitle` | `static string GetTitle(string)` | public | 取模式中文名，未收录返回原缩写 | 模式标识 | 中文名 | 无 |
| `GetAllModes` | `static IReadOnlyList<string> GetAllModes()` | public | 列出全部内置模式名（按报告表顺序） | 无 | 模式名列表 | 无 |

TE 比较容差 0.05 ms、频率比较容差 1.5 kHz、TW 示例上界放宽 2%（仅用于加分判定，非硬判据）。单位口径：TE / TW 均为 ms，与 CFF 曲线头 `Unit` 字段一致。

验证样例：`PPOIL_rpt.cff`（13 组 / 3 频 / TE 0.4,0.6,1.5,2.1 / TW 20~5247.7）命中 PPOIL；`CFF测试文件.cff`（24 组 / 6 频 / TE 0.4,0.6 / TW 20~15095.5，TW 超报告示例上界）命中 PPGAS，候选 PP / PPOIL。

```csharp
using Mrta.BaseAL.Logging.COSL;

// 由 CFF 回波组构造判定参数：TE/TW 为 ms，FREQ 为 kHz
var groups = new System.Collections.Generic.List<COSL_ParseMode.EchoGroupPars>
{
    new COSL_ParseMode.EchoGroupPars(2.1f, 5247.7f, 772f, 238),
    new COSL_ParseMode.EchoGroupPars(0.4f, 20f, 772f, 25),
    new COSL_ParseMode.EchoGroupPars(0.6f, 5247.7f, 863f, 833)
};
COSL_ParseMode.DetectResult result = COSL_ParseMode.Detect(groups);
string mode = result.Mode;                    // PPOIL
string title = COSL_ParseMode.GetTitle(mode); // PP+Oil模式
```

**`EchoGroupPars`（嵌套 struct，public）**

`public struct EchoGroupPars`，源码同 `COSL_ParseMode.cs`。

职责：判定用单组回波参数，只含四个可写字段，便于由 CFF 回波组直接构造。

| 成员 | 签名 | 可见性 | 功能 | 参数 | 返回值 | 异常 |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `Te` | `float` 字段 | public | 回波间隔（ms） | 无 | — | 无 |
| `Tw` | `float` 字段 | public | 等待时间（ms） | 无 | — | 无 |
| `Frequency` | `float` 字段 | public | 采集频率（kHz） | 无 | — | 无 |
| `NoE` | `int` 字段 | public | 回波个数 | 无 | — | 无 |
| 构造函数 | `EchoGroupPars(float, float, float, int)` | public | 一次性赋值四字段 | TE / TW / FREQ / NoE | 实例 | 无 |

**`DetectResult`（嵌套类，public sealed）**

`public sealed class DetectResult`，源码同 `COSL_ParseMode.cs`。

职责：保存识别结果。贴合度得分最高的模式写入 `Mode`，其余通过硬判据的模式按得分降序写入 `Candidates` 供人工确认；TW 超报告示例上界时在 `Detail` 摘要中提示。

| 成员 | 签名 | 可见性 | 功能 | 参数 | 返回值 | 异常 |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `Mode` | `string` 属性 | public（set internal） | 严格命中的模式名，未命中为空串 | 无 | `string` | 无 |
| `Candidates` | `List<string>` 属性 | public | 候选模式列表 | 无 | 列表 | 无 |
| `ValidGroupCount` | `int` 属性 | public（set internal） | 有效回波组数 | 无 | `int` | 无 |
| `FrequencyCount` | `int` 属性 | public（set internal） | 不同采集频率个数 | 无 | `int` | 无 |
| `Detail` | `string` 属性 | public（set internal） | 判定摘要（组数 / 频率数 / TE / TW / 命中） | 无 | `string` | 无 |
| `IsMatched` | `bool` 属性 | public | 是否严格命中 | 无 | `bool` | 无 |

**`COSL_NewToolPrePro`（静态类，public）**

`public static class COSL_NewToolPrePro`，源码 `Logging/COSL/COSL_NewToolPrePro.cs`。

职责：新仪器（T2D 等二维仪器）P/N 相位预处理。把 `ECHOXAnP/N`、`ECHOYAnP/N` 四路原始波形按 N→P 交错合并为标准 `ECHOX01/ECHOY01`，深度点数翻倍、NoE 不变；同时记录每组的原始深度轴供标准化波形还原虚拟深度。移植自旧版 `EMRT2DNewToolCurveSet.PrePro()`（默认 `MergeEchoNP` 交错合并）。纯内存计算，波形 IO 由调用方以委托注入。

关键口径：P/N 是同一深度点的正负相位两次采集（PAPS 相位交替对），并非两个深度点；合并后 26 层是 13 个深度点各采两次，虚拟深度轴间距保持不变（老版本 spacing=1.0），不是间距减半。成形算法按层号奇偶定相位极性（偶层 −1 / 奇层 +1），故输入必须为 N/P 交错结构。

| 成员 | 签名 | 可见性 | 功能 | 参数 | 返回值 | 异常 |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `IsNewTool` | `static bool IsNewTool(IReadOnlyCollection<string>)` | public | 检测工区是否为新仪器 P/N 命名（四路齐全） | 曲线名集合 | 是否命中 | 无 |
| `Build` | `static PreProResult Build(IReadOnlyList<EchoGroupSetting>, WaveReader)` | public | 执行交错合并并回填 TE / TW / FREQ / 编组角色 | 原始组配置、读波形委托 | 预处理结果 | 无 |
| `FirstPhaseName` | `static string FirstPhaseName(string, string)` | public | 由标准组名拼原始 P 相波形名 | 组名、前缀 | 波形名 | 无 |
| `DoubleDepth` | `static float[] DoubleDepth(float[])` | public | 一维因子每点重复两次翻到翻倍深度（间距不变） | 原数组 | 翻倍数组 | 无 |
| `ResampleToOneDimensional` | `static float[] ResampleToOneDimensional(float[], float, float, int, int)` | public | 一维曲线按等间距线性插值到目标点数 | 值、顶底、源/目标点数 | 重采样数组 | 无 |
| `WaveReader` | `delegate bool WaveReader(string, out float[], out int, out int, out float, out float, out float)` | public | 波形读入委托（值 / 深度点数 / 时间采样 / 顶底 / 间距） | 波形名与输出参数 | 是否成功 | 无 |

`PreProResult` 含 `Groups`（标准化组）、`EchoX` / `EchoY`（合并采样）、`Detected`、`Message`，以及 `DepthAxisOfGroup`（标准组名 → 原始 P 相深度起点 / 间距）。时间域波形（ES / EN / PHAS）须按 `DepthAxisOfGroup` 还原虚拟深度：`top = 原 top`，`bottom = top + (numLev - 1) × 原间距`，避免把时间采样数 NoE 误当深度上限。

```csharp
using Mrta.BaseAL.Logging.COSL;

// 由调用方绑定工区波形 IO；groups 为 CFF 解析得到的原始组配置
var pre = COSL_NewToolPrePro.Build(groups, ReadWave);
if (pre.Detected)
{
    float[] echoX01 = pre.EchoX["ECHOX01"]; // N/P 交错合并采样
    var axis = pre.DepthAxisOfGroup[pre.Groups[0].Name];
    float bottom = axis.Top + (numLev - 1) * axis.Spacing; // 虚拟深度下限
}
```

**`COSL_EchoProAlgorithm`（静态类，public）**

`public static class COSL_EchoProAlgorithm`，源码 `Logging/COSL/COSL_EchoProAlgorithm.cs`。

职责：COSL 回波成形主算法。依次完成相位角计算、奇偶层相位极性校正（`Calibrate`：偶层 ×−1 / 奇层 ×+1）、PAPS 叠加（`PapsStack`，`NumPaps=2` 把相邻 N/P 合成有效回波）、孔隙度 / 温度 / 增益刻度、深度平滑与首回波修正。嵌套 `FaceParams` 承载界面参数，`EchoFormResult` 返回结果。另有刻度表解析、一维因子构建、时深插值等工具方法。

| 成员（摘） | 签名 | 可见性 | 功能 | 参数 | 返回值 | 异常 |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `Process` | `static EchoFormResult Process(float[], float[], int, int, float[]?, FaceParams)` | public | 单组成形（相位 / 刻度 / PAPS 叠加） | 实部 / 虚部回波、深度点数、NoE、附加相位曲线、界面参数 | 成形结果 | 内部捕获写入结果 |
| `BuildGainFactor` | `static float[] BuildGainFactor(float[], float)` | public | 由增益回路与刻度值构建增益因子 | 回路采样、刻度值 | 因子数组 | 无 |
| `BuildTempFactor` | `static float[] BuildTempFactor(float[], float)` | public | 由温度曲线与基准温度构建温度因子 | 温度采样、基准 | 因子数组 | 无 |
| `PrepareDepthCurve` | `static DepthCurve? PrepareDepthCurve(float[], float)` | public | 修补空值、乘比例因子、统一为递增深度 | 原始深度、比例因子 | 深度曲线或 null | 无 |
| `BuildEqualSpaceIndex` | `static int[] BuildEqualSpaceIndex(DepthCurve, float, float, int)` | public | 等间距目标深度在曲线上的采样序号 | 深度曲线、顶深、间距、层数 | 索引数组 | 无 |
| `ConvertEchoToDepth` | `static float[] ConvertEchoToDepth(float[], int, int, int[], int, bool)` | public | 时间域回波按索引重采样到深度域并平滑 | 时间回波、NoE、层数、索引、平滑级别、首点修正 | 深度域回波 | 无 |

`FaceParams` 的 `NumPaps` 默认 2，`NoEsta` / `NoEend` 默认 1 / 20。成形后的时间域 `Es` 供时深转换消费；空值修补按二维曲线从第 3 层（索引 2）起。

**`COSL_EchoDepthBuilder`（静态类，public）**

`public static class COSL_EchoDepthBuilder`，源码 `Logging/COSL/COSL_EchoDepthBuilder.cs`。

职责：把时间域标准回波按深度曲线重采样到深度域，并按编组角色派生 ECHO01.. 与 ECHOA/B/C/D/P/F。用原始深度点数定位 ES 层（新仪器 P/N 合并后不翻倍深度点数），避免取层位置偏移。输入 `EchoTimeInput` 列表，输出 `EchoDepthPlan`（曲线列表 + EchoPara 参数）。

| 成员 | 签名 | 可见性 | 功能 | 参数 | 返回值 | 异常 |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `Build` | `static EchoDepthPlan Build(IReadOnlyList<EchoTimeInput>, float[], float, float, int, bool, string)` | public | 执行时深转换与编组 | 时间域回波组、原始深度、比例因子、间距、平滑级别、首点修正、输出前缀 | 时深计划 | 无 |

`EchoTimeInput` 含 `GroupNo` / `NoE` / `Tw` / `Te` / `Frequency` / `Role` / `Multiplier` / `Es` / `NumLevTime`；`EchoDepthPlan` 含只读的 `Curves`（`EchoDepthCurve[]`）与 `EchoPara`。编组角色取自标准化组的 `Role`（P/N 合并时从原始组继承），F 组元数据取 A 组基准。

```csharp
using Mrta.BaseAL.Logging.COSL;

var plan = COSL_EchoDepthBuilder.Build(
    timeEchoes, depthRaw, depthScale, depthSpacing, smoothLevel, reviseFirstEcho, "ECHO");
foreach (var curve in plan.Curves)
    Console.WriteLine($"{curve.Name}: {curve.Values.Length}"); // ECHO01.. + ECHOA/B/P/F
```

<div style="page-break-after: always;"></div>

# 3. 使用规范和示例

## 3.1 安装与引用

在消费工程中引用 `BaseAL.csproj`，或通过 NuGet 聚合包 `MRTALabAPI` 引用。本工程依赖 `BaseCommon` 与 `BasePar`，包内已包含相应依赖。

```xml
<PackageReference Include="MRTALabAPI" Version="1.1.8" />
```

## 3.2 典型工作流

1. 用 `EchoCPMG` / `EchoDE` 承载回波数据，用 `UserPars_NMR1D_Invresion_log` 设置反演参数。
2. 用 `FastSpectSolver1D.Solve(echo, pars)` 执行反演，结果写回参数对象与 `echo.EchoFit`。
3. SLB 场景：先用 `SLB_DlisParseMode.Detect` 判定仪器模式，再用 `SLB_EchoProAlgorithm.TryResolveAcquisitionParameters` 解析采集参数。
4. 用 `ProcessGroups` 做多组回波处理与编组，A / B 均编组时派生差分组 F = A − B。

## 3.3 注意事项

- 反演内核只用 `double` 与 `float`；本方案禁止 `float.NaN`，空值统一 `-9999` / `-9999.9`。
- 求解器不接收独立噪声回波：SNR 由 `EchoSnrCalculator` 从信号回波本身稳健估计；`Alfa` 取上层按组写入的值（测井默认 A/F=0.6、P=0.5，B/C/D 跟随 A），`IsLimitAlfa=true` 时改由二次自适应 `GetLimitAlfa` 重算，不直接用档位值。
- 边界约束：`IsBoundaryConstraint = true` 对应谱两端强制为 0，否则为自由解；测井场景默认 `false`（旧版 SpectAL 口径）。
- 反演结果不单独定义结果类，直接写回参数对象；求解器为策略接口，便于后续扩展 SVD / NNLS / SIRT。
- 每组的 TE / TW / NoE 以回波生成阶段写入的 `SLB_EchoPro` Flow 为准，不从 NWT 重复解析。
- COSL 新仪器：P/N 是同一深度点的正负相位对，必须按 N→P 交错合并后再成形；合并后深度点数翻倍但虚拟深度轴间距不变（spacing 保持 1.0），时间域波形深度须按 `DepthAxisOfGroup` 还原，不得用 NoE 当深度上限。
- COSL 时深：即便新仪器回波合并为 26 层，取层仍用原始 13 点深度的索引（不做 DoubleDepth），否则深度域 ECHO 逐层错位。
- 类的注释第一行保留版权信息「MRT&A Lab 磁共振技术与应用实验室」。

<div style="page-break-after: always;"></div>

# 4. 测试记录

| 日期 | 测试项 | 结果 | 备注 |
| :--- | :--- | :--- | :--- |
| 2026-12-05 | 公开副本文档与源码一致性核对 | 通过 | 依据 `Class1.cs` 逐成员核对（历史占位状态） |
| 2026-12-05 | 主工作区 Release 重新生成 | 通过 | 0 错误 / 43 个既有警告（全解决方案） |
| 2026-12-13 | FastSpect 合成谱反演探针 | 通过 | 合成 T2 谱峰约 9.87 ms；多组写回 DISTA / DISTB / FECHOA / FECHOB |
| 2026-12-13 | 依据当前代码复核说明文档 | 通过 | 按 5 个源文件 / 13 个类型重建 2.1 章节；框架与依赖按 csproj 更新 |
| 2026-12-13 | 按 BaseIO 文档结构重写 | 通过 | 2 章按 Common.Inversion / Logging.SLB 两命名空间分组；成员表补齐参数 / 返回值 / 异常列 |
| 2026-12-13 | T2 谱分析算法探针 | 通过 | 四方式全通过：PMT=PMB+PMF 守恒、三渗透率、7 组多截止值、29 条输出；全无效谱 Success=false |
| 2026-12-14 | COSL 观测模式识别探针 | 通过 | PPOIL_rpt.cff 命中 PPOIL（13 组 / 3 频 / TE 0.4,0.6,1.5,2.1 / TW 20~5247.7）；CFF测试文件.cff 因 TW 上限 15095.5 超表列上界列候选；新仪器 T2D1F 样例参数曲线命名不同、全空值无法识别 |

| 2026-12-14 | COSL 观测模式判据修正后复验 | 通过 | TW 上限改作加分项后：PPOIL_rpt.cff 仍命中 PPOIL；CFF测试文件.cff（TW 上限 15095.5 超报告示例上界）命中 PPGAS，候选 PP / PPOIL，摘要标注 TW 超界；新仪器 T2D1F 样例仍无法识别（参数曲线命名不同） |

| 2026-12-15 | COSL 新仪器 P/N 相位原理核对 | 通过 | 实测 A1 组 P 均值 +23.36 / N 均值 −88.57、相关 −0.92（相位翻转 180°）；交错合并 vs 旧版 ECHOX01 逐点 26052/26052 全同（corr=1.000000），相邻平均 corr=0.944786 且提前抵消信号 |
| 2026-12-15 | COSL 回波新旧一致性终检（T2D） | 通过 | 时间域 ES01-08 corr 0.9987–0.99998；深度域 ECHO01-08 corr 0.9959–0.99998（修复时深 13 点取层前为 0.03）；编组 ECHOA/B/P/F corr 0.9945–0.9999；T2 谱 DISTA/B/P/F corr 0.99983–0.99998 |
| 2026-12-15 | COSL 深度采样间隔核对 | 通过 | ES01 spacing 由错误 40.08 恢复为 1.0（top=0.01141 / bot=25.01141），与老版本 WIS 一致；8 组虚拟深度轴全部对齐 |
| 2026-12-15 | Three-mode 回归（PPGAS / PPOIL / T2D） | 通过 | PPGAS / PPOIL 非新仪器走 depthRaw0 分支、改动零影响，重算 vs 旧 MRTA corr=1.00000；T2D 深度域 ECHO 修复后对齐 WIS |

测试记录来自本轮开发中的临时测试程序与可视化窗口，临时测试代码未纳入工程。

<div style="page-break-after: always;"></div>

# 更新日志

| 日期 | 变更章节 | 内容摘要 | 对应代码文件 |
| :--- | :--- | :--- | :--- |
| 2026-12-05 | 全文 | 公开副本首次生成，依据 `Class1.cs` | `Class1.cs` |
| 2026-12-13 | 封面 / 1.1 / 1.2 / 1.3 / 2.1 / 3 / 4 | 工程由占位改为实际实现：新增 Common.Inversion 与 Logging.SLB 两个命名空间的全部类型与成员说明；目标框架更正为 `net10.0`；依赖更新为引用 `BaseCommon` + `BasePar`；测试记录追加反演探针项 | `Common/Inversion/*.cs`、`Logging/SLB/*.cs`、`BaseAL.csproj` |
| 2026-12-13 | 目录 / 2.1 / 2.2 / 3 / 4 | 参照 `Readme-Mrta.BaseIO-2026.12.05.md` 结构重写：目录改为带页码点线的自动表格；2 章按两个命名空间分节，每节含类列表 / 调用关系图 / 使用说明；成员表统一为七列并逐类型配可独立运行示例 | `Readme-Mrta.BaseAL-2026.12.05.md` |
| 2026-12-13 | 封面 / 1.1 / 1.2 / 1.3 / 2.3 / 4 | 新增 Logging 命名空间的 T2 谱分析算法说明：封面源码数更新为 8 文件 / 3 命名空间 / 16 类型；项目清单、调用图、调用链补 T2 分析节点；新增 2.3 章（T2AnalysisAlgorithm / T2AnalysisResult / T2CutoffFinder）；测试记录补 T2 分析探针项 | `Logging/T2AnalysisAlgorithm.cs`、`Logging/T2AnalysisResult.cs`、`Logging/T2CutoffFinder.cs` |
| 2026-12-14 | 封面 / 目录 / 1.1 / 1.2 / 1.3 / 2.4 / 4 / 更新日志 | 新增 Logging.COSL 命名空间的观测模式识别说明：封面源码数更新为 9 文件 / 4 命名空间 / 19 类型；目录加 2.4 条目；项目清单、调用图、调用链补 COSL 节点；新增 2.4 章（COSL_ParseMode / EchoGroupPars / DetectResult，含 13 模式表与两级判定口径）；测试记录补模式识别探针项 | `Logging/COSL/COSL_ParseMode.cs` |
| 2026-12-14 | 1.3 / 2.4 / 4 | 观测模式判据修正：TW 上限由硬判据改为加分项（报告表 TW 为采集示例值，仪器自适应），硬判据保留频率数 + TE 集合 + TW 下限；通过者按贴合度打分（TE 覆盖 / TW 范围 / 频率精确匹配）排序，最高分命中；同步修订调用链、类职责、验证样例与测试记录 | `Logging/COSL/COSL_ParseMode.cs` |
| 2026-12-15 | 封面 / 1.1 / 1.2 / 1.3 / 2.4 / 3.3 / 4 | 补充 COSL 回波处理链路信息：2.4 节新增 `COSL_NewToolPrePro`（P/N 交错合并 + `DepthAxisOfGroup` 深度轴还原）、`COSL_EchoProAlgorithm`（相位 / PAPS / 刻度 / 时深）、`COSL_EchoDepthBuilder`（时深编组）三类说明；封面源码数更新为 11 文件 / 4 命名空间 / 22 类型；调用图与调用链补回波成形 / 时深链；注意事项补 P/N 交错、间距不变、时深 13 点取层口径；测试记录补原理核对、新旧终检、间隔核对与三模式回归 | `Logging/COSL/COSL_NewToolPrePro.cs`、`Logging/COSL/COSL_EchoProAlgorithm.cs`、`Logging/COSL/COSL_EchoDepthBuilder.cs` |
| 2026-12-15 | 封面 / 2.1 / 2.3 / 2.4 / 3.3 | 全量核对 md 与源码：封面源码数更正为 14 文件 / 4 命名空间 / 27 类型；2.1 补 `FastSpectSolver1D` 二次自适应反演（`GetSNRFromSpect` / `GetLimitAlfa`）口径；2.3 新增 `EchoProcessingHelper` 与编组元数据提供者系列共 7 类说明；2.4 类列表补 `EchoTimeInput` / `EchoDepthCurve` / `EchoDepthPlan` / COSL `EchoGroupSpec` / `EchoWeightItem` 五个辅助类型；3.3 更正 Alfa 按组手动值与 `IsLimitAlfa` 二次重算、测井默认自由边界口径 | `Common/Inversion/FastSpectSolver1D.cs`、`Logging/EchoProcessingHelper.cs`、`Logging/EchoGroupMetaProvider.cs`、`Logging/COSL/*.cs` |
| 2026-12-16 | 2.1 | `EchoSnrCalculator` 方法表补 `EstimateSnrCurve`（逐深度 SNR 曲线，供回波处理输出 SNR* 曲线），并补可独立运行示例 | `Common/Inversion/EchoSnrCalculator.cs` |
