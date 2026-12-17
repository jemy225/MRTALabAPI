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
| 源码范围 | 28 个源文件 / 5 个命名空间 / 54 个类型 |

本文档只描述 `BaseAL` 工程源码中可确认的类型与成员。工程按目录分三组职责：`Common`（通用算法工具：数组转换、曲线匹配、回波 / T2 工具、插值、二维谱重采样、多边形约束）、`CoreLab`（核磁实验一维 / 二维反演内核：T2 / T1 反演、二维 T2-T1 反演、核函数与线性方程组求解）、`Logging`（测井场景算法：一维反演求解器、T2 谱分析、SLB / COSL 回波处理、观测模式识别、时深转换）。全部算法以 `BasePar` 参数类为输入输出契约。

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
<tr><td style="padding-left: 14pt;padding-top: 2pt; padding-bottom: 2pt; white-space: nowrap;"><a href="#21-mrtabasealcommon" style="color: inherit; text-decoration: none;">2.1 Mrta.BaseAL.Common</a></td><td style="width: 100%; border-bottom: 1px dotted #999; padding: 0 6pt 3pt 6pt;"></td><td style="text-align: right; padding-top: 2pt; padding-bottom: 2pt; white-space: nowrap;">5</td></tr>
<tr><td style="padding-left: 14pt;padding-top: 2pt; padding-bottom: 2pt; white-space: nowrap;"><a href="#22-mrtabasealcorelab" style="color: inherit; text-decoration: none;">2.2 Mrta.BaseAL.CoreLab</a></td><td style="width: 100%; border-bottom: 1px dotted #999; padding: 0 6pt 3pt 6pt;"></td><td style="text-align: right; padding-top: 2pt; padding-bottom: 2pt; white-space: nowrap;">9</td></tr>
<tr><td style="padding-left: 14pt;padding-top: 2pt; padding-bottom: 2pt; white-space: nowrap;"><a href="#23-mrtabaseallogging" style="color: inherit; text-decoration: none;">2.3 Mrta.BaseAL.Logging</a></td><td style="width: 100%; border-bottom: 1px dotted #999; padding: 0 6pt 3pt 6pt;"></td><td style="text-align: right; padding-top: 2pt; padding-bottom: 2pt; white-space: nowrap;">13</td></tr>
<tr><td style="padding-left: 14pt;padding-top: 2pt; padding-bottom: 2pt; white-space: nowrap;"><a href="#24-mrtabasealloggingslb" style="color: inherit; text-decoration: none;">2.4 Mrta.BaseAL.Logging.SLB</a></td><td style="width: 100%; border-bottom: 1px dotted #999; padding: 0 6pt 3pt 6pt;"></td><td style="text-align: right; padding-top: 2pt; padding-bottom: 2pt; white-space: nowrap;">19</td></tr>
<tr><td style="padding-left: 14pt;padding-top: 2pt; padding-bottom: 2pt; white-space: nowrap;"><a href="#25-mrtabasealloggingcosl" style="color: inherit; text-decoration: none;">2.5 Mrta.BaseAL.Logging.COSL</a></td><td style="width: 100%; border-bottom: 1px dotted #999; padding: 0 6pt 3pt 6pt;"></td><td style="text-align: right; padding-top: 2pt; padding-bottom: 2pt; white-space: nowrap;">25</td></tr>
<tr><td style="font-weight: bold;padding-top: 2pt; padding-bottom: 2pt; white-space: nowrap;"><a href="#3-使用规范和示例" style="color: inherit; text-decoration: none;">3. 使用规范和示例</a></td><td style="width: 100%; border-bottom: 1px dotted #999; padding: 0 6pt 3pt 6pt;"></td><td style="text-align: right; padding-top: 2pt; padding-bottom: 2pt; white-space: nowrap;">26</td></tr>
<tr><td style="padding-left: 14pt;padding-top: 2pt; padding-bottom: 2pt; white-space: nowrap;"><a href="#31-安装与引用" style="color: inherit; text-decoration: none;">3.1 安装与引用</a></td><td style="width: 100%; border-bottom: 1px dotted #999; padding: 0 6pt 3pt 6pt;"></td><td style="text-align: right; padding-top: 2pt; padding-bottom: 2pt; white-space: nowrap;">26</td></tr>
<tr><td style="padding-left: 14pt;padding-top: 2pt; padding-bottom: 2pt; white-space: nowrap;"><a href="#32-典型工作流" style="color: inherit; text-decoration: none;">3.2 典型工作流</a></td><td style="width: 100%; border-bottom: 1px dotted #999; padding: 0 6pt 3pt 6pt;"></td><td style="text-align: right; padding-top: 2pt; padding-bottom: 2pt; white-space: nowrap;">26</td></tr>
<tr><td style="padding-left: 14pt;padding-top: 2pt; padding-bottom: 2pt; white-space: nowrap;"><a href="#33-注意事项" style="color: inherit; text-decoration: none;">3.3 注意事项</a></td><td style="width: 100%; border-bottom: 1px dotted #999; padding: 0 6pt 3pt 6pt;"></td><td style="text-align: right; padding-top: 2pt; padding-bottom: 2pt; white-space: nowrap;">27</td></tr>
<tr><td style="font-weight: bold;padding-top: 2pt; padding-bottom: 2pt; white-space: nowrap;"><a href="#4-测试记录" style="color: inherit; text-decoration: none;">4. 测试记录</a></td><td style="width: 100%; border-bottom: 1px dotted #999; padding: 0 6pt 3pt 6pt;"></td><td style="text-align: right; padding-top: 2pt; padding-bottom: 2pt; white-space: nowrap;">28</td></tr>
<tr><td style="font-weight: bold;padding-top: 2pt; padding-bottom: 2pt; white-space: nowrap;"><a href="#更新日志" style="color: inherit; text-decoration: none;">更新日志</a></td><td style="width: 100%; border-bottom: 1px dotted #999; padding: 0 6pt 3pt 6pt;"></td><td style="text-align: right; padding-top: 2pt; padding-bottom: 2pt; white-space: nowrap;">29</td></tr>
</table>
<!-- TOC_END -->

<div style="page-break-after: always;"></div>

# 1. 项目结构与依赖关系

## 1.1 项目清单

下表列出解决方案中的非测试工程。测试工程不列入。

| 工程 | 目标框架 | 角色 |
| :--- | :--- | :--- |
| `BaseCommon` | `net10.0` | 通用 `INotifyPropertyChanged` 基类 |
| `BaseIO` | `net10.0` | 测井数据契约、工具与 DLIS / WIS / LAS / ADI / MRTA / CFF / CIFP 格式读写，纽迈 pea 一维实验数据读取 |
| `BaseAL` | `net10.0` | 算法内核与工具：Common 通用工具、CoreLab 一维 / 二维反演内核、Logging 一维反演求解器 / T2 谱分析 / SLB 与 COSL 回波处理与模式识别 |
| `BasePar` | `net10.0` | 回波 / 反演 / 二维 NMR 参数模型与 SLB / COSL 模块可序列化配置模型 |

`BaseAL.csproj` 通过 `ProjectReference` 引用 `BaseCommon` 与 `BasePar`，并通过 `PackageReference` 引用 `MathNet.Numerics 5.0.0`（`Common` 的插值方法使用）。算法直接消费 `EchoBase` 与 `UserPars_NMR1D_Invresion`，不定义独立结果类，也不接收独立噪声回波。`CoreLab` 目录为旧工程移植代码，按移植约定关闭可空检查（`Nullable=disable`）。

## 1.2 调用关系图

```mermaid
graph LR
    subgraph CMM["Mrta.BaseAL.Common"]
        AC["ArrayConvertor"]
        CM["CurveMatching"]
        EU["EchoUtil"]
        IP["Interpolater"]
        MR["Map2DResample"]
        PA["PolygonArea"]
        TU["T2Util"]
    end

    subgraph CL["Mrta.BaseAL.CoreLab"]
        ES["EquationsSolver"]
        K1["NMR1DKernels"]
        WD["WeightDistributor"]
        T1["T1Inversion"]
        T2["T2Inversion"]
        T21["T2T1Inversion"]
        LM["LabMatrixSolver1D"]
    end

    subgraph LOG["Mrta.BaseAL.Logging"]
        IF["IInversionSolver1D"]
        FS["FastSpectSolver1D"]
        SN["EchoSnrCalculator"]
        TAA["T2AnalysisAlgorithm"]
        TAR["T2AnalysisResult"]
        TCF["T2CutoffFinder"]
        EPH["EchoProcessingHelper"]
        META["EchoGroupMeta / IEchoGroupMetaProvider"]
        FAC["EchoGroupMetaFactory"]
    end

    subgraph SLB["Mrta.BaseAL.Logging.SLB"]
        EA["SLB_EchoProAlgorithm"]
        MD["SLB_DlisParseMode"]
        GS["EchoGroupSpec / EchoGroupResult"]
        PR["EchoProcessResult / EchoDifferenceResult"]
        FP["FaceParams / AcquisitionParams 等"]
    end

    subgraph COSL["Mrta.BaseAL.Logging.COSL"]
        CPM["COSL_ParseMode"]
        CEG["EchoGroupPars / DetectResult"]
        CEA["COSL_EchoProAlgorithm"]
        CED["COSL_EchoDepthBuilder"]
        CNP["COSL_NewToolPrePro"]
    end

    subgraph PAR["Mrta.BasePar"]
        EP["EchoBase / EchoDE / EchoSR2D"]
        UP["UserPars_NMR1D_Invresion"]
        UP2["UserPars_NMR2D_Invresion_T2T1_*"]
        CFG["SLB_EchoPro 配置"]
        TAP["T2AnalysisPars"]
    end

    IF --> FS
    IF --> LM
    FS --> SN
    FS --> EP
    FS --> UP
    LM --> T2
    LM --> UP
    T2 --> K1
    T2 --> ES
    T2 --> TU
    T2 --> EU
    T2 --> IP
    T1 --> K1
    T1 --> ES
    T1 --> AC
    T21 --> ES
    T21 --> TU
    T21 --> EU
    T21 --> MR
    T21 --> PA
    T21 --> UP2
    ES --> WD
    ES --> AC
    K1 --> AC
    T2 --> AC
    T21 --> AC
    EU --> T2
    EU --> K1
    TU --> T2
    TU --> EU
    TU --> IP
    TU --> CM
    TAA --> TAR
    TAA --> TCF
    TAA --> TAP
    TAR --> TAP
    META --> FAC
    EA --> FP
    EA --> GS
    EA --> PR
    EA --> CFG
    MD --> CFG
    PR --> GS
    CPM --> CEG
    CNP --> CEA
    CEA --> CED
    CEA --> SN
    CED --> EHC["EchoDepthPlan / EchoDepthCurve"]
```

图 1：BaseAL 内部组成与对 BasePar 的依赖图

图中 `Mrta.BasePar` 节点仅用于说明算法的输入输出契约，不属于本工程。`Common` 与 `CoreLab` 同属一个程序集，二者存在相互引用（`Common.EchoUtil` / `Common.T2Util` 调用 `CoreLab.T2Inversion` / `CoreLab.NMR1DKernels`，`CoreLab` 各反演类调用 `Common.ArrayConvertor` 等），属于程序集内命名空间互调，不构成项目引用环。`SLB_EchoProAlgorithm` 的四个嵌套结果类型（`EchoFormResult`、`AcquisitionParams`、`SubMeasurement`、`FaceParams`）在 2.4 节说明。COSL 链中 `COSL_NewToolPrePro` 做新仪器 P/N 相位预处理，`COSL_EchoProAlgorithm` 做回波成形，`COSL_EchoDepthBuilder` 做时深转换，详见 2.5 节。

## 1.3 内部调用链

- 一维反演（测井 · FastSpect）：`IInversionSolver1D.Solve` → `FastSpectSolver1D.Solve` → `EchoSnrCalculator.EstimateSnr` → 结果写回 `UserPars_NMR1D_Invresion` / `Echo.EchoFit`。
- 一维反演（实验 · 矩阵求解）：`LabMatrixSolver1D.Solve` → `T2Inversion.Inversion(UserPars_NMR1D_Invresion)` → `T2Util.GetT2TimeList` / `EchoUtil.EchoSampling`（可选重采样）→ `T2Inversion.Inversion(echo, time, ...)` → `NMR1DKernels.CPMG` 构造 A 矩阵 → `EquationsSolver.SolveA`（内部 `WeightDistributor`）→ `Interpolater.SplineInterpolation` 插值到 `XNoCount` 布点。
- 二维 T2-T1 反演：`T2T1Inversion.Inversion(UserPars_NMR2D_Invresion_T2T1_SR / _IR)` → `MultipleTWEchoArrange`（按 TW 组织回波）→ `AMatrixCal`（`CPMGTWFactor` 构 A 矩阵）→ `EquationsSolver.SolveA` → `CalandFitEcho` → `ArrangeResult`（`Map2DResample` 重采样、`PolygonArea` 约束区）。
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
| `Logging.IInversionSolver1D` | SVD / NNLS / SIRT 等其他 `IInversionSolver1D` 实现 | 源码未声明【待确认】 |
| `CoreLab` | 二维 T2-D（多 TE 联合）反演内核与 `T2G` / `T2R` / `T2P` 等其余二维反演路径 | 当前仅实现 `T2T1Inversion`（SR / IR）【待确认】 |
| `Mrta.BaseAL` | 井场扫描（WellSite）场景处理器 | 源码目录 `WellSite/` 为空（仅 csproj 占位） |
| `CoreLab` | 一维 T1 / T2 反演结果的统一结果类 | 结果仍写回 `BasePar.Inversion` 参数对象 |

<div style="page-break-after: always;"></div>

# 2. 详细内容

## 2.1 Mrta.BaseAL.Common

本命名空间是算法通用工具层，移植自 NMROS/Common（AL_Lab + MathAL），全部为无状态静态工具方法（`CurveMatching` 需注入空值标记）。供 `CoreLab` 反演内核与本工程其余模块复用。

### 2.1.1 类列表

| 类名 | 职责 | 公开成员数 |
| :--- | :--- | :--- |
| `ArrayConvertor` | 单精度 / 双精度数组、一维 / 二维矩阵互转与深拷贝 | 14 |
| `CurveMatching` | 一维 / 二维曲线深度匹配与采样间隔匹配 | 9 |
| `EchoUtil` | 回波重采样、回波时间生成、谱域回波拆分、相位旋转、SNR / CHI 计算 | 22 |
| `Interpolater` | 指数插值、线性插值与三次样条插值 | 8 |
| `Map2DResample` | 二维谱矩阵双线性重采样（纯计算，不依赖绘图库） | 7 |
| `PolygonArea` | 多边形约束区域判定（二维谱约束区置零） | 2 |
| `T2Util` | T2 布点序列、谱重采样、T2 几何均值、孔隙度 / 渗透率 / 谱拆分与 T2C 计算 | 35 |

### 2.1.2 类之间的调用关系

```mermaid
graph LR
    EU["EchoUtil"] --> T2["CoreLab.T2Inversion"]
    EU --> K1["CoreLab.NMR1DKernels"]
    TU["T2Util"] --> T2
    TU --> EU
    TU --> IP["Interpolater"]
    TU --> CM["CurveMatching"]
    T2 --> AC["ArrayConvertor"]
    K1 --> AC
    AC --> AC
```

图 2：Common 命名空间类型关系图

`Common` 内的工具方法被 `CoreLab` 反演内核调用（`ArrayConvertor` 被所有反演类使用），`EchoUtil` / `T2Util` 反向调用 `CoreLab.T2Inversion` 与 `CoreLab.NMR1DKernels`（同程序集互调）。`Map2DResample` 与 `PolygonArea` 仅在 `CoreLab.T2T1Inversion` 中使用。

### 2.1.3 各类使用说明

各成员表格的「可见性」列按源码标注，覆盖 public / internal / private；私有方法不逐行展开，仅在说明段中指出。

**`ArrayConvertor`（类，public，方法均为 static）**

`public class ArrayConvertor`，命名空间 `Mrta.BaseAL.Common`，源码 `Common/ArrayConvertor.cs`。

职责：单精度 / 双精度数组互转、一维数组与二维矩阵互转、交错数组与二维矩阵互转及深拷贝。移植自 NMROS/Common。

| 成员 | 签名 | 可见性 | 功能 | 参数 | 返回值 | 异常 |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `ConvertD2F` | `static float[] ConvertD2F(double[])`；`static float[,] ConvertD2F(double[,])` | public | double → float | 原数组 / 矩阵 | 新数组 / 矩阵 | 无 |
| `ConvertF2D` | `static double[] ConvertF2D(float[])`；`static double[,] ConvertF2D(float[,])`；`static double[][] ConvertF2D(float[][])` | public | float → double | 原数组 / 矩阵 / 交错数组 | 新数组 / 矩阵 / 交错数组 | 无 |
| `ConvertA2M` | `static double[,] ConvertA2M(double[], int row, int col)`；`static float[,] ConvertA2M(float[], int row, int col)` | public | 一维数组按行列转为二维矩阵 | 原数组、行数、列数 | 二维矩阵 | 无 |
| `ConvertM2A` | `static double[] ConvertM2A(double[,])` | public | 二维矩阵展平为一维数组（列优先） | 二维矩阵 | 一维数组 | 无 |
| `Convert2D2D` | `static double[,] Convert2D2D(double[][])`；`static double[][] Convert2D2D(double[,])` | public | 交错数组 ↔ 二维矩阵 | 原结构 | 新结构 | 无 |
| `Clone` | `static double[] Clone(double[])`；`static float[] Clone(float[])`；`static double[,] Clone(double[,])`；`static float[,] Clone(float[,])` | public | 数组深拷贝 | 原数组 / 矩阵 | 副本 | 无 |

```csharp
using Mrta.BaseAL.Common;

float[] input = { 1.5f, 2.5f, 3.5f };
double[] d = ArrayConvertor.ConvertF2D(input);     // double[3]
float[] back = ArrayConvertor.ConvertD2F(d);       // 还原为 float[3]
double[,] m = ArrayConvertor.ConvertA2M(new double[] { 1, 2, 3, 4 }, 2, 2);
```

**`CurveMatching`（类，public）**

`public class CurveMatching`，源码 `Common/CurveMatching.cs`。构造函数 `CurveMatching(float nullvalue)` 注入空值标记（缺省 -9999）。

职责：一维 / 二维曲线按深度轴重采样（匹配到标准曲线深度轴），以及按深度区间截取子曲线 / 子波形。

| 成员 | 签名 | 可见性 | 功能 | 参数 | 返回值 | 异常 |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| 构造函数 | `CurveMatching(float nullvalue)` | public | 指定空值标记 | 空值标记 | 实例 | 无 |
| `DepthMatching` | `float[] DepthMatching(float[], float, float, float[], float, float)` | public | 把曲线按深度匹配到标准曲线深度轴 | 标准曲线值 / 顶深 / 底深、待匹配曲线值 / 顶深 / 底深 | 匹配后数组 | 无 |
| `DepthMathing2D` | `float[] DepthMathing2D(float, float, int, float[], float, float, int)` | public | 二维波形曲线按深度匹配（每深度 `samples` 个采样） | 标准顶底深 / 点数、曲线值 / 顶底深、采样数 | 匹配后数组 | 无 |
| `GetDepthIndex` | `int GetDepthIndex(float dep, float topdep, float botdep, int depnum)` | public | 深度值换算为采样序号 | 深度、顶底深、点数 | 序号 | 无 |
| `GetSubCurve` | `float[] GetSubCurve(float[], float, float, float, float, float, float)` | public | 截取指定深度段的子曲线 | 原值、原顶底深与间距、新顶底深与间距 | 子曲线数组 | 无 |
| `GetSubWave` | `float[] GetSubWave(float[], int, float, float, float, float, float, float)` | public | 截取指定深度段的二维波形 | 同上，另加每深度采样数 | 子波形数组 | 无 |
| `ReSpacing` | `float[] ReSpacing(float[], float[], float[])`；`float[] ReSpacing(float[], float, float, float, float)`；`float[] ReSpacing(float[], int)` | public | 按深度轴 / 顶底深与间距 / 目标点数重采样 | 数据与对应深度参数 | 重采样数组 | 无 |

```csharp
using Mrta.BaseAL.Common;

var cm = new CurveMatching(-9999f);
float[] standard = cm.ReSpacing(new float[] { 10, 20, 30, 40 }, 1000f, 1003f, 1f, 0.5f);
```

**`EchoUtil`（类，public，方法均为 static）**

`public class EchoUtil`，源码 `Common/EchoUtil.cs`。

职责：回波串对数重采样、回波时间序列生成、T2 谱域回波拆分、相位旋转与 SNR / CHI 计算。

| 成员 | 签名 | 可见性 | 功能 | 参数 | 返回值 | 异常 |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `EchoSampling` | `static void EchoSampling(float[]/double[] EchoAmp, EchoTime, int Num, out Time, out Amp)`（含起始索引 / 起始时间 / 起止时间等 7 个重载） | public | 回波串对数重采样 | 原回波幅度 / 时间、点数（或起点） | 重采样后的时间与幅度（out） | 无 |
| `EchoRawSampling` | `static void EchoRawSampling(float[]/double[] EchoAmp, EchoTime, int Num, out Time, out Amp)` | public | 原始前段 + 对数补采样的重采样 | 同上 | 重采样后的时间与幅度（out） | 无 |
| `CalCHI` | `static double CalCHI(double[] fecho, double[] rawecho)`；`static float CalCHI(float[], float[])` | public | 拟合残差（`sqrt(Σ(f-r)²/(N-1))`） | 拟合回波、原始回波 | 误差值 | 无 |
| `GetEchoTimeFromTE` | `static double[]/float[] GetEchoTimeFromTE(int noe, te, starttime)` | public | 由回波间隔与起始时间生成回波时间 | 点数、TE、起始时间 | 时间数组 | 无 |
| `GetEchoTimeDE` | `static double[] GetEchoTimeDE(int noe, double te, double starttime, double longte, double longtene)` | public | 双 TE（DE）回波时间序列 | 点数、短 / 长 TE、起始时间、长 TE 点数 | 时间数组 | 无 |
| `GetEchoTimeFromRechordTime` | `static double[] GetEchoTimeFromRechordTime(int noe, double timemin, double timemax)` | public | 起止时间等分生成时间序列 | 点数、起止时间 | 时间数组 | 无 |
| `CPMGEchoSplit` | `static double[]/float[] CPMGEchoSplit(Echo, EchoTime, T2min, T2max)` | public | 在 T2 谱域拆分回波，将指定组分外的分布置零后正演合成新回波 | 回波、时间、T2 区间 | 拆分后的回波 | 无 |
| `Phase_rotating` | `static double Phase_rotating(float[] Data_Real, float[] Data_Image, int start_point, int end_point, out double[] signal, out double[] noise)` | public | 由起止点实 / 虚部求相位角并旋转分离信号 / 噪声 | 实部、虚部、起止点 | 相位角（弧度） | 无 |
| `Phase_rotatingH` | `static double Phase_rotatingH(float[] Data_Real, float[] Data_Image, int start_point, int end_point, out double[] signal, out double[] noise)` | public | 同上，相位角以 0–360 度返回 | 同上 | 相位角（度） | 无 |
| `EchoCut` | `static bool EchoCut(float[] echotimeraw, float[] echoampraw, out float[] echotimenow, out float[] echoampnow, int startno, int stopno)` | public | 按回波序号（从 1 起）截取回波子集 | 原时间 / 幅度、起止序号 | 是否成功，子集（out） | 无 |
| `FitEchoCal` | `static float[] FitEchoCal(float[] t2time, float[] t2dist, float[] echotime)` | public | 由 T2 谱正演 CPMG 回波 | T2 时间轴、谱幅度、回波时间 | 拟合回波 | 无 |
| `CalSNR` | `static float CalSNR(float[] echoraw, float[] echofit, float signal, int echostart, int echoend)` | public | 由原始回波与拟合回波计算 SNR | 原始 / 拟合回波、信号强度、起止回波号 | SNR | 无 |

`CPMGEchoSplit` 内部调用 `T2Util.GetT2TimeList` 构造 51 点布点、`T2Inversion.Inversion` 求谱、`NMR1DKernels.CPMG` 正演；`EchoCut` 校验起止序号合法性与长度一致性。

```csharp
using Mrta.BaseAL.Common;

float[] time = EchoUtil.GetEchoTimeFromTE(4, 0.2f, 0.2f);      // {0.2, 0.4, 0.6, 0.8}
float[] amp = { 100, 80, 64, 51 };
EchoUtil.EchoSampling(amp, time, 8, out float[] tNew, out float[] aNew);
float[] fit = EchoUtil.FitEchoCal(new float[] { 1, 10, 100 }, new float[] { 10, 5, 1 }, time);
```

**`Interpolater`（类，public，方法均为 static）**

`public class Interpolater`，源码 `Common/Interpolater.cs`。

职责：指数插值（两值之间按位置插值，可带容差 `esp`）与三次样条插值 / 重采样。

| 成员 | 签名 | 可见性 | 功能 | 参数 | 返回值 | 异常 |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `getFEMiddleData` | `static float getFEMiddleData(float y1, float y2, float x[, float esp])`；`static float getFEMiddleData(float x1, float y1, float x2, float y2, float x, float esp)`；double 版同型 | public | 两点之间按位置 x 做指数插值 | 两端点值 / 坐标、插值位置、容差 | 插值结果 | 无 |
| `getDEMiddleData` | `static double getDEMiddleData(double y1, double y2, double x[, double esp])`；`static double getDEMiddleData(double x1, double y1, double x2, double y2, double x, double esp)` | public | double 版指数插值 | 同上 | 插值结果 | 无 |
| `SplineInterpolation` | `static void SplineInterpolation(double[] rawdata, int newcount, out double[] newdata)` | public | 把数组按点数做三次样条插值 | 原数组、目标点数 | 插值后数组（out） | 无 |
| `CubicSplineInterpolation` | `static void CubicSplineInterpolation(double[] xRaw, double[] yRaw, out double[] xNow, out double[] yNow, int NoCount)` | public | 按目标点数生成等间距 x 并三次样条重采样 y | 原 x / y、目标点数 | 新 x / y（out） | 无 |

```csharp
using Mrta.BaseAL.Common;

Interpolater.SplineInterpolation(new double[] { 1, 4, 9, 16 }, 7, out double[] smooth);
double v = Interpolater.getDEMiddleData(1.0, 2.0, 0.5, 1e-6);
```

**`Map2DResample`（静态类，public）**

`public static class Map2DResample`，源码 `Common/Map2DResample.cs`。

职责：把二维谱数据矩阵从 (ylength × xlength) 双线性插值到 (ynew × xnew)。复刻 NMROS `Map2DAL.ReSampleDIST2D` 的数值效果，纯计算替代原 GDI+ Bitmap 实现（去绘图依赖）。数据排布为扁平数组行优先 `[i * width + j]`。

| 成员 | 签名 | 可见性 | 功能 | 参数 | 返回值 | 异常 |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `ReSampleDIST2D` | `static double[]/float[] ReSampleDIST2D(rawData, int ylength, int xlength, int ynew, int xnew[, bool isampreal])`；`static double[] ReSampleDIST2D(double[,] rawData, int ynew, int xnew[, bool isampreal])`；`static double[] ReSampleDIST2D(double[][] rawData, int ylength, int xlength, int ynew, int xnew)` | public | 双线性重采样二维矩阵 | 原数据及原 / 目标行列数 | 重采样后的扁平数组 | 无 |

带 `isampreal` 的重载为兼容旧接口保留，当前实现忽略该标志。

```csharp
using Mrta.BaseAL.Common;

double[] src = new double[] { 1, 2, 3, 4 };
double[] dst = Map2DResample.ReSampleDIST2D(src, 2, 2, 4, 4); // 4×4 重采样
```

**`PolygonArea`（类，public，方法均为 static）**

`public class PolygonArea`，源码 `Common/PolygonArea.cs`。

职责：二维谱反演约束区判定——判断网格点是否落在用户绘制的多边形内，输出按网格展平的布尔数组，供 `T2T1Inversion` 将约束区外谱值置零。

| 成员 | 签名 | 可见性 | 功能 | 参数 | 返回值 | 异常 |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `SetZeroArea` | `static bool[] SetZeroArea(double[] xscale, double[] yscale, PointF[] limitarea)` | public | 生成整幅网格的约束区标记 | X / Y 刻度、多边形顶点 | 扁平 bool 数组（true = 多边形内） | 无 |
| `IsInPolygon` | `static bool IsInPolygon(PointF checkPoint, PointF[] polygonPoints)` | public | 射线法判断点是否在多边形内 | 待判定点、多边形顶点 | 是否在内部 | 无 |

```csharp
using System.Drawing;
using Mrta.BaseAL.Common;

var poly = new[] { new PointF(1, 1), new PointF(1, 100), new PointF(100, 100) };
bool inside = PolygonArea.IsInPolygon(new PointF(2, 2), poly);
bool[] grid = PolygonArea.SetZeroArea(new double[] { 1, 2 }, new double[] { 1, 2 }, poly); // 4 点
```

**`T2Util`（类，public，方法均为 static）**

`public class T2Util`，源码 `Common/T2Util.cs`。

职责：T2 布点序列生成、T2 谱重采样 / 插值、T2 谱统计（中心值 / 几何均值）、孔隙度（总 / 有效 / 可动 / 束缚水 / 区间）、渗透率（SDR / TIM-Coates）、T2 谱区间拆分与 T2C 计算。

| 成员 | 签名 | 可见性 | 功能 | 参数 | 返回值 | 异常 |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `GetT2TimeList` | `static double[]/float[] GetT2TimeList(T2min, T2max, T2num[, bool islinear])` | public | 生成对数（或线性）均分 T2 布点序列，末点归整 | 下限、上限、点数、是否线性 | 布点数组 | 无 |
| `T2ReSample` | `static float[] T2ReSample(t2rawscale, t2raw, t2newscale[, te, noe, alfa])`；`static float[] T2ReSample(t2rawdata, int newcount)`；`static void T2ReSample(UserPars_NMR1D_Invresion up, bool issimple)` | public | T2 谱正反演插值 / 线性抽样 / 按点数重采样 | 原 / 新时间轴、谱、点数或参数对象 | 新谱（或写回参数对象） | 无 |
| `CaculateT2Middle` | `static float/double CaculateT2Middle(T2Time, T2Amp)` | public | T2 谱中心值（幅度中位对应 T2） | T2 时间轴、谱幅度 | 中心值 | 无 |
| `CaculateT2S` | `static float CaculateT2S(float[] T2Time, float[] T2Amp)` | public | T2 谱加权平均（Σ(T2·A)/ΣA） | T2 时间轴、谱幅度 | 平均值 | 无 |
| `CaculatefT2G` | `static float CaculatefT2G(float[] T2Time, float[] T2Amp)` | public | T2 谱几何均值（指数加权） | T2 时间轴、谱幅度 | 几何均值 | 无 |
| `CaculateT2GM` | `static float/double CaculateT2GM(T2Time, T2Amp)` | public | T2 谱几何均值（对数加权） | T2 时间轴、谱幅度 | 几何均值（无效 -9999） | 无 |
| `CaculatePORT` / `CaculatePORE` / `CaculatePORF` / `CaculatePORB` | `static float CaculatePORT/PORE/PORF/PORB(T2Time, T2Amp, T2Min/T2CC/T2C)` | public | 总 / 有效 / 可动 / 束缚水孔隙度 | T2 时间轴、谱幅度、界限值 | 孔隙度 | 无 |
| `CaculatePORBin` | `static float[] CaculatePORBin(T2Time, T2Amp, T2CBin)` | public | 区间孔隙度（比截止值序列多一组） | 同上 + 截止值序列 | 孔隙度序列 | 无 |
| `CaculatePORBin_MinAdd` / `CaculatePORBin_MaxAdd` | `static float[] CaculatePORBin_MinAdd/MaxAdd(T2Time, T2Amp, T2CBin)` | public | 区间孔隙度累加（从束缚 / 可动端开始） | 同上 | 累加序列 | 无 |
| `GetT2SubCount` / `GetT2SubCount_Area` | `static float GetT2SubCount(T2TimeR, T2Amp, T2MinR, T2MaxR)`；`static float GetT2SubCount_Area(T2Time, T2Amp, T2Min, T2Max)` | public | T2 谱区间部分积分（累加） | T2 轴、谱、积分上下限 | 积分值 | 无 |
| `CaculatePermSDR` | `static float CaculatePermSDR(T2Time, T2Amp, T2CC, A, B, C)`；`static float CaculatePermSDR(PORE, T2GM, A, B, C)` | public | SDR 渗透率 `A·PORE^B·T2GM^C` | 谱 / 孔隙度、T2CC 或 T2GM、系数 | 渗透率 | 无 |
| `CaculatePermTimCoa_CUT` | `static float CaculatePermTimCoa_CUT(T2Time, T2Amp, T2CC, T2C, A, B, C)`；`static float CaculatePermTimCoa_CUT(PORE, PORF, PORB, A, B, C)` | public | TIM / Coates 渗透率 | 谱或孔隙度、截止值、系数 | 渗透率 | 无 |
| `T2SpectrumSplit` | `static float[] T2SpectrumSplit(T2Time, T2Amp, T2min, T2max[, int BoundarySelect])` | public | T2 谱区间拆分 | 谱、区间 | 拆分后谱 | 无 |
| `GetIndexofT2` | `static int GetIndexofT2(float[] T2Time, float x)` | public | 查找最接近 x 的布点索引 | T2 轴、值 | 索引 | 无 |
| `CalT2C` | `static double CalT2C(UserPars_NMR1D_Invresion up1, UserPars_NMR1D_Invresion up2)`；`static double CalT2C(xScaleResult1, xAmpResult1, xAmpResult2)`；`static double CalT2C(t2time1, dist1, t2time2, dist2)`；`static double CalT2C(t2time, dist, pmb)` | public | 计算 T2 截止值 | 谱 / 参数对象、束缚水孔隙度 | T2 截止值 | 无 |

```csharp
using Mrta.BaseAL.Common;

float[] t2 = T2Util.GetT2TimeList(0.3f, 3000f, 30);
float[] dist = new float[30];
for (int i = 0; i < dist.Length; i++) dist[i] = 1f;
float t2gm = T2Util.CaculateT2GM(t2, dist);
float pore = T2Util.CaculatePORT(t2, dist, 0.3f);
float perm = T2Util.CaculatePermSDR(pore, t2gm, 4f, 4f, 2f);
```

## 2.2 Mrta.BaseAL.CoreLab

本命名空间是核磁实验（CoreLab）一维 / 二维反演内核，移植自 NMROS/Common 的 `AL_Lab`（T2 / T1 反演、核函数、方程组求解与权重分配），并新增二维 T2-T1 反演。均为 `double` 为主、附带单精度重载（单精度走双精度转换）。移植代码按原样保留（`Nullable` 关闭），参数类统一使用 `Mrta.BasePar.Inversion` / `Mrta.BasePar.Inversion.NMR2D`。

### 2.2.1 类列表

| 类名 | 职责 | 公开成员数 |
| :--- | :--- | :--- |
| `EquationsSolver` | 带非负约束的线性方程组求解（`SolveA` / `SolveA2D`） | 4 |
| `LabMatrixSolver1D` | 实验室版一维 T2 谱反演求解器（实现 `IInversionSolver1D`，默认可重采样） | 3 |
| `NMR1DKernels` | 一维核函数（CPMG / IR / SR / 扩散加权 CPMGDE 与多组分叠加） | 23 |
| `T1Inversion` | T1 谱反演（饱和恢复 SR / 反转恢复 IR）与拟合回波 | 8 |
| `T2Inversion` | T2 谱反演（含极化校正、扩散加权 DE、参数对象入口） | 6 |
| `T2T1Inversion` | 二维 T2-T1 谱反演（饱和恢复 SR / 反转恢复 IR） | 11 |
| `WeightDistributor` | 回波权重分配（线性 / 负指数 / 负对数） | 3 |

### 2.2.2 类之间的调用关系

```mermaid
graph LR
    LM["LabMatrixSolver1D"] --> T2["T2Inversion"]
    LM --> IF["Logging.IInversionSolver1D"]
    T2 --> K1["NMR1DKernels"]
    T2 --> ES["EquationsSolver"]
    T2 --> EU["Common.EchoUtil"]
    T2 --> TU["Common.T2Util"]
    T2 --> IP["Common.Interpolater"]
    T1["T1Inversion"] --> K1
    T1 --> ES
    T21["T2T1Inversion"] --> ES
    T21 --> K1
    T21 --> EU
    T21 --> TU
    T21 --> MR["Common.Map2DResample"]
    T21 --> PA["Common.PolygonArea"]
    ES --> WD["WeightDistributor"]
    ES --> AC["Common.ArrayConvertor"]
    K1 --> AC
    T2 --> AC
    T21 --> AC
```

图 3：CoreLab 命名空间类型关系图

`LabMatrixSolver1D` 是 `CoreLab` 对 `Logging.IInversionSolver1D` 的适配器（在 `Solve` 中挂接回波、设置重采样并调用 `T2Inversion.Inversion(UserPars_NMR1D_Invresion)`）；`EquationsSolver` 内部通过 `WeightDistributor` 分配回波权重。

### 2.2.3 各类使用说明

**`EquationsSolver`（类，public，方法均为 static）**

`public class EquationsSolver`，源码 `CoreLab/EquationsSolver.cs`。

职责：带非负约束的线性方程组求解器（移植自 NMROS `AL_Lab` 的 REVMAX 求解），`SolveA` 用于一维谱反演，`SolveA2D` 用于二维谱反演（带约束区 `limitlist`）。

| 成员 | 签名 | 可见性 | 功能 | 参数 | 返回值 | 异常 |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `SolveA` | `static double[] SolveA(double[,] ARaw, double[] YAll, double alfa, double weight)`；`static float[] SolveA(float[,] ARaw, float[] YAll, float alfa, float weight)` | public | 非负约束求解一维线性方程组 | 系数矩阵、Y 向量、平滑因子、权重 | 解向量（谱） | 无 |
| `SolveA2D` | `static double[] SolveA2D(double[,] ARaw, double[] EchoAll, bool[] limitlist, double alfa, double weight)`；`static double[] SolveA2D(double[] ARaw, double[] EchoAll, bool[] limitlist, double alfa, double weight)` | public | 非负约束求解二维谱（约束区外的解置零） | 系数矩阵（二维或扁平）、回波向量、约束标记、平滑因子、权重 | 解向量 | 无 |

```csharp
using Mrta.BaseAL.CoreLab;

double[,] A = new double[,] { { 1, 0 }, { 0.5, 0.5 } };
double[] echo = new double[] { 1, 1 };
double[] spectrum = EquationsSolver.SolveA(A, echo, 0.1, 1);
```

**`LabMatrixSolver1D`（类，public sealed）**

`public sealed class LabMatrixSolver1D : IInversionSolver1D`，源码 `CoreLab/LabMatrixSolver1D.cs`。

职责：实验室版一维 T2 谱反演求解器（A 矩阵压缩 + REVMAX 非负求解，double 精度），默认启用回波重采样（200 点）以提升速度，结果经三次样条插值回 `XNoCount` 布点。参数类统一使用 `Mrta.BasePar.Inversion.UserPars_NMR1D_Invresion`，不再有实验版专用参数类。

| 成员 | 签名 | 可见性 | 功能 | 参数 | 返回值 | 异常 |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `DefaultResampleCount` | `const int = 200` | public | 默认重采样回波点数 | 无 | `int` | 无 |
| `ResampleCount` | `int` 属性（get/set，默认 200） | public | 实际重采样点数（0 表示不重采样） | 无 | `int` | 无 |
| `Solve` | `bool Solve(EchoBase echo, UserPars_NMR1D_Invresion pars)` | public | 挂接回波并执行实验版反演 | 回波与参数对象 | 是否成功 | 内部捕获并写入 `pars.Message` |

回波时间缺失时按 `TE` 等间距生成（缺省 TE 0.2 ms）；异常或未返回谱时 `pars.Success = false`。

```csharp
using Mrta.BaseAL.CoreLab;
using Mrta.BaseAL.Logging;
using Mrta.BasePar.Echo;
using Mrta.BasePar.Inversion;

var echo = new EchoCPMG { TE = 0.2f, NoE = 4, EchoAmp = new float[] { 100, 80, 64, 51 } };
var pars = new UserPars_NMR1D_Invresion { XNoCount = 30, XMin = 0.3f, XMax = 3000f };
IInversionSolver1D solver = new LabMatrixSolver1D();
bool ok = solver.Solve(echo, pars);   // 结果写回 pars.XAmpResult
```

**`NMR1DKernels`（类，public，方法均为 static）**

`public class NMR1DKernels`，源码 `CoreLab/NMR1DKernels.cs`。

职责：一维核函数（正演）：IR（反转恢复）、SR（饱和恢复）、CPMG、CPMGDE（扩散加权）与多组分叠加核 `CPMGALL` / `CPMGALL_DE`。`GyromagneticRatio` 默认为氢核旋磁比 267.522 MHz/T。

| 成员 | 签名 | 可见性 | 功能 | 参数 | 返回值 | 异常 |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `GyromagneticRatio` | `static double` 属性（get/set） | public | 氢核旋磁比（MHz/T） | 无 | `double` | 无 |
| `IR` | `static double/float IR(tw, t1, component)`；`static double/float IR(tw, t1scale[], t1amplist[])` | public | 反转恢复核 `1−2e^(−tw/T1)` 及多组分叠加 | 恢复时间、T1 或分布 | 核值 / 拟合幅度 | 无 |
| `SR` | `static double/float SR(tw, t1, component)`；`static double/float SR(tw, t1scale[], t1amplist[])` | public | 饱和恢复核 `1−e^(−tw/T1)` 及多组分叠加 | 同上 | 核值 / 拟合幅度 | 无 |
| `CPMG` | `static double/float CPMG(t, t2, component)`；`static double/float CPMG(t, t2scale[], t2amp[])`；含 `(t, t2, component, tw, R)`、`(t, t2scale[], t2amp[], tw, R)` 极化校正版本 | public | CPMG 衰减核 `e^(−t/T2)` 与分布叠加 | 时间、T2 或分布、极化参数 | 核值 / 拟合幅度 | 无 |
| `CPMGDE` | `static double CPMGDE(t, t2, component, G, D, te)` | public | 扩散加权 CPMG 核（含 `G` 梯度、`D` 扩散系数、`te`） | 时间、T2、梯度、扩散系数、TE | 核值 | 无 |
| `CPMGALL` | `static double CPMGALL(t, t2scale[], t2amp[], tw, R, D, G, te)`；`static double[] CPMGALL(echotime[], ...)` | public | 综合核（衰减 + 极化 + 扩散），单 / 多点 | 同上 | 核值 / 拟合回波序列 | 无 |
| `CPMGALL_DE` | `static double CPMGALL_DE(t, t2scale[], t2amp[], tw, R, D, G, te, longte, longnech)`；`static double[] CPMGALL_DE(echotime[], ...)`；`static double[] CPMGALL_DE(t2scale[], t2amp[], tw, R, D, G, te, longte, longnech, nechall)` | public | 双 TE 综合核 | 同上 + 长 TE 与长 TE 点数 | 核值 / 拟合序列 | 无 |

```csharp
using Mrta.BaseAL.CoreLab;

double k = NMR1DKernels.CPMG(10.0, 50.0, 1.0);          // e^(-10/50)
double[] t2axis = { 1, 10, 100 };
double[] t2amp = { 0.3, 0.4, 0.3 };
double m = NMR1DKernels.CPMG(20.0, t2axis, t2amp);       // 多组分叠加
```

**`T1Inversion`（类，public，方法均为 static）**

`public class T1Inversion`，源码 `CoreLab/T1Inversion.cs`。

职责：T1 谱反演（反转恢复 IR / 饱和恢复 SR 两条入口）与由 T1 谱正演拟合回波。

| 成员 | 签名 | 可见性 | 功能 | 参数 | 返回值 | 异常 |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `Inversion_IR` | `static double[]/float[] Inversion_IR(ECHO, ECHOTime, t1time, ALFA, weight)` | public | 反转恢复 T1 谱反演 | 回波、时间、T1 布点、平滑因子、权重 | T1 谱 | 无 |
| `FitEcho_T1_IR` | `static double[]/float[] FitEcho_T1_IR(twTime, t1time, t1amp)` | public | 由 IR 谱正演拟合回波 | 恢复时间、T1 布点、谱 | 拟合回波 | 无 |
| `Inversion_SR` | `static double[]/float[] Inversion_SR(ECHO, ECHOTime, t1time, ALFA, weight)` | public | 饱和恢复 T1 谱反演 | 同上 | T1 谱 | 无 |
| `FitEcho_T1_SR` | `static double[]/float[] FitEcho_T1_SR(twTime, t1time, t1amp)` | public | 由 SR 谱正演拟合回波 | 同上 | 拟合回波 | 无 |

```csharp
using Mrta.BaseAL.CoreLab;

double[] tw = { 10, 50, 200, 800 };
double[] echo = { -0.8, -0.2, 0.5, 0.9 };
double[] t1axis = { 1, 10, 100, 1000 };
double[] t1dist = T1Inversion.Inversion_IR(echo, tw, t1axis, 0.1, 1);
```

**`T2Inversion`（类，public，方法均为 static）**

`public class T2Inversion`，源码 `CoreLab/T2Inversion.cs`。

职责：T2 谱反演算法（A 矩阵构造 + `EquationsSolver.SolveA` 非负求解），含 `DE` 扩散加权版本、带极化校正版本，以及以 `UserPars_NMR1D_Invresion` 为入口的完整处理流程（重采样、基线校正、拟合回波、SNR / CHI、极化校正、插值谱写回）。

| 成员 | 签名 | 可见性 | 功能 | 参数 | 返回值 | 异常 |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `InversionDE` | `static double[] InversionDE(ECHO, ECHOTime, t2time, ALFA, weight, timecut, G, D, te, longte)` | public | 扩散加权 T2 谱反演 | 回波、T2 布点、平滑 / 权重、时间截断、G / D / TE | T2 谱 | 无 |
| `Inversion` | `static double[]/float[] Inversion(ECHO, ECHOTime, t2time, ALFA, weight)` | public | 标准 T2 谱反演 | 同上 | T2 谱 | 无 |
| `Inversion`（极化校正） | `static double[]/float[] Inversion(ECHO, ECHOTime, t2time, ALFA, weight, TW, TWfactor)` | public | 带极化校正的 T2 谱反演 | 同上 + 等待时间、T1/T2 比 | T2 谱 | 无 |
| `Inversion`（参数入口） | `static void Inversion(UserPars_NMR1D_Invresion up)` | public | 完整反演流程 | 参数对象（含 `Echo`） | 写回 `up`（`XScaleRaw` / `XAmpRaw` / `XScaleResult` / `XAmpResult` / `Echo.EchoFit` / `SNR` / `CHI`） | 无 |

参数入口流程按源码顺序：`T2Util.GetT2TimeList` 生成原始刻度、`EchoUtil.EchoSampling`（`IsReSample_ALL` 时）、可选基线校正、`Inversion` 求原始谱、正演拟合回波、`EchoUtil.CalSNR` / `CalCHI`、可选极化校正、`Interpolater.SplineInterpolation` 插值到 `XNoCount` 布点并截断负值。

```csharp
using Mrta.BaseAL.CoreLab;

double[] echo = { 100, 80, 64, 51 };
double[] time = { 0.2, 0.4, 0.6, 0.8 };
double[] t2axis = { 0.3, 1, 3, 10, 30, 100, 300, 1000, 3000 };
double[] dist = T2Inversion.Inversion(echo, time, t2axis, 0.1, 1);
```

**`T2T1Inversion`（静态类，public）**

`public static class T2T1Inversion`，源码 `CoreLab/T2T1Inversion.cs`。

职责：二维 T2-T1 谱反演（饱和恢复 SR / 反转恢复 IR）。复刻自 NMROS/Common/NMRAL/AL_Lab 的 `NMRXDInversion.T2T1Inversion` + `NMR2DKernels` 核心方法；只迁移 SR / IR T2T1 路径，参数类使用 `Mrta.BasePar.Inversion.NMR2D` 的 `UserPars_NMR2D_Invresion_T2T1_SR` / `_IR`。

| 成员 | 签名 | 可见性 | 功能 | 参数 | 返回值 | 异常 |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `CPMGTWFactor` | `static double CPMGTWFactor(t2, t1, tw, te, time, isIR)` | public | 二维单组分核（T2 衰减 × T1 恢复） | T2、T1、TW、TE、时间、是否 IR | 核值 | 无 |
| `Inversion` | `static void Inversion(UserPars_NMR2D_Invresion_T2T1_SR up)`；`static void Inversion(UserPars_NMR2D_Invresion_T2T1_IR up)` | public | 二维 T2-T1 谱反演主入口 | 参数对象 | 写回参数对象（`Map2D_Data` 等） | 无 |
| `MultipleTWEchoArrange` | `static void MultipleTWEchoArrange(UserPars_NMR2D_Invresion_T2T1_SR up)`；IR 同型 | public | 按 TW 整理多组回波（重采样、截取） | 参数对象 | 写回参数对象 | 无 |
| `AMatrixCal` | `static void AMatrixCal(UserPars_NMR2D_Invresion_T2T1_SR up)`；IR 同型 | public | 构造二维系数矩阵 A | 参数对象 | 写回参数对象 | 无 |
| `CalandFitEcho` | `static void CalandFitEcho(UserPars_NMR2D_Invresion_T2T1_SR up)`；IR 同型 | public | 由二维谱正演拟合并计算拟合回波 | 参数对象 | 写回参数对象 | 无 |
| `ArrangeResult` | `static void ArrangeResult(UserPars_NMR2D_Invresion_T2T1_SR up)`；IR 同型 | public | 二维谱结果整理（重采样 / 约束区置零） | 参数对象 | 写回参数对象 | 无 |

SR / IR 两个版本为对称重载；反演用 `EquationsSolver.SolveA`（或 `SolveA2D`），结果整理用 `Map2DResample.ReSampleDIST2D`，约束区用 `PolygonArea.SetZeroArea`。

```csharp
using Mrta.BaseAL.CoreLab;
using Mrta.BasePar.Inversion.NMR2D;

var pars = new UserPars_NMR2D_Invresion_T2T1_SR();
// pars.EchoList / T2ScaleRaw / T1ScaleRaw 等由数据解析模块填充
T2T1Inversion.Inversion(pars);
double[] map2d = pars.Map2D_Data;   // 二维谱矩阵
```

**`WeightDistributor`（类，public，方法均为 static）**

`public class WeightDistributor`，源码 `CoreLab/WeightDistributor.cs`。

职责：回波权重分配（线性递减 / 负指数 / 负对数），供 `EquationsSolver` 加权。

| 成员 | 签名 | 可见性 | 功能 | 参数 | 返回值 | 异常 |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `WeightLineAssignment` | `static double[] WeightLineAssignment(int NoE, double WeighFactor)` | public | 线性回波权重分配（从权重因子递减） | 回波数、权重因子 | 权重数组 | 无 |
| `WeightPowAssignment` | `static double[] WeightPowAssignment(int NoE, double WeighFactor)` | public | 负指数回波权重分配 | 同上 | 权重数组 | 无 |
| `WeightLogAssignment` | `static double[] WeightLogAssignment(int NoE, double WeighFactor)` | public | 负对数回波权重分配 | 同上 | 权重数组 | 无 |

```csharp
using Mrta.BaseAL.CoreLab;

double[] w = WeightDistributor.WeightLineAssignment(100, 1.0);
```

## 2.3 Mrta.BaseAL.Logging

本命名空间提供一维反演策略接口与求解器（`IInversionSolver1D` / `FastSpectSolver1D` / `EchoSnrCalculator`，原 `Common.Inversion` 已迁入此处）、T2 谱分析算法（孔隙度 / 渗透率 / 束缚水饱和度）以及回波成形通用工具与编组元数据提供者。算法参考历史 `ParanAL.cs` 等，输入为展平谱数组与 `BasePar` 参数类，结果为纯内存对象，不直接落盘。

### 2.3.1 类列表

| 类名 | 职责 | 公开成员数 |
| :--- | :--- | :--- |
| `IInversionSolver1D` | 一维反演求解器策略接口 | 1 |
| `FastSpectSolver1D` | 非负 + Tikhonov 正则（BRD）一维谱快速求解器 | 1 |
| `EchoSnrCalculator` | 从回波幅度稳健估计信噪比 | 3 |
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
    IF["IInversionSolver1D"] --> FS["FastSpectSolver1D"]
    FS --> SN["EchoSnrCalculator"]
    FS --> EP["BasePar.EchoBase"]
    FS --> UP["BasePar.UserPars_NMR1D_Invresion"]
    AA["T2AnalysisAlgorithm"] --> AR["T2AnalysisResult"]
    AA --> ACF["T2CutoffFinder (internal)"]
    AA --> TAP["Mrta.BasePar.Analysis.T2AnalysisPars"]
    AR --> TAP
    META["EchoGroupMeta / IEchoGroupMetaProvider"] --> META
    META --> FAC["EchoGroupMetaFactory"]
    EPH["EchoProcessingHelper"]
```

图：Logging 命名空间类型关系图

`T2CutoffFinder` 为 internal 实现细节，仅在 `T2AnalysisAlgorithm` 的波谷搜索截止方式（方式 1）中调用。`IInversionSolver1D` 有两个实现：本命名空间的 `FastSpectSolver1D` 与 `CoreLab.LabMatrixSolver1D`。

### 2.3.3 各类使用说明

各成员表格的「可见性」列按源码标注，覆盖 public / protected / private；私有方法不逐行展开，仅在说明段中指出。

**`IInversionSolver1D`（接口，public）**

`public interface IInversionSolver1D`，命名空间 `Mrta.BaseAL.Logging`，源码 `Logging/IInversionSolver1D.cs`。

职责：一维反演求解器策略接口，便于后续增加 SVD / NNLS / SIRT 等实现。求解结果直接写回传入的参数对象与回波，不依赖独立噪声回波。

| 成员 | 签名 | 可见性 | 功能 | 参数 | 返回值 | 异常 |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `Solve` | `bool Solve(EchoBase echo, UserPars_NMR1D_Invresion pars)` | public | 对单点 / 单深度回波做一维谱反演 | `echo` 为回波数据与参数，`pars` 同时作参数与结果容器 | 是否成功 | 无 |

失败原因见 `pars.Message`。接口本身不声明抛出异常。当前实现：`FastSpectSolver1D`（测井，BRD 正则）与 `CoreLab.LabMatrixSolver1D`（实验，矩阵求解）。

```csharp
using Mrta.BaseAL.Logging;
using Mrta.BasePar.Echo;
using Mrta.BasePar.Inversion;

IInversionSolver1D solver = new FastSpectSolver1D();
bool ok = solver.Solve(new EchoCPMG(), new UserPars_NMR1D_Invresion());
```

**`FastSpectSolver1D`（类，public）**

`public class FastSpectSolver1D : IInversionSolver1D`，源码 `Logging/FastSpectSolver1D.cs`。

职责：移植自 HERS2.5 的 `SpectAL.FastSpect`（非负约束 + Tikhonov 正则的 BRD 求解）。私有方法 `SWP`（Gauss-Jordan 选主元消去）与 `REVMAX`（非负最小二乘）一并移植。相对原版做了四点稳健性修正：矩阵按 `NoE` / `NoC` 动态分配；CHI 只累计参与反演的有效回波；`SWP` 增加主元接近零保护；不再需要独立噪声回波。当 `pars.IsLimitAlfa = true` 时执行旧版二次自适应反演：首次求解后用 `GetSNRFromSpect`（私有，`CHI` / 拟合回波 / 有效点数）估计 SNR，再经 `GetLimitAlfa`（私有，截断 `[0.01, 50]`）重算正则因子并二次 `FastSpect`，覆盖谱与拟合回波，对齐旧版 SpectAL 口径。

| 成员 | 签名 | 可见性 | 功能 | 参数 | 返回值 | 异常 |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `Solve` | `bool Solve(EchoBase echo, UserPars_NMR1D_Invresion pars)` | public | 执行一维谱反演并写回结果 | `echo` 提供回波幅度，`pars` 提供布点 / 正则化参数 | `true` 成功 | 内部捕获并写入 `pars.Message` |

回波幅度优先取 `EchoAmpCal`，否则取 `EchoAmp`；`pars` 提供 `XNoCount` / `XMin` / `XMax` / `StartEchoNo_ALL` / `Alfa` / `TE` / `IsBoundaryConstraint` / `IsLimitAlfa`。`Alfa` 由上层按组写入：测井场景默认由 `UserPars_NMR1D_Invresion_log` 的按组手动值（A/F=0.6、P=0.5）提供；`IsLimitAlfa=true` 时忽略该初值、改由二次自适应重算。写回字段为 `XScaleResult` / `XAmpResult` / `CHI` / `SNR` / `Success` / `Message` 与 `echo.EchoFit`。失败情形包括回波不足 3 点、参数为空或计算异常。

```csharp
using Mrta.BaseAL.Logging;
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

`public static class EchoSnrCalculator`，源码 `Logging/EchoSnrCalculator.cs`。

职责：从单条回波幅度序列稳健估计噪声水平并计算 SNR。对相邻回波做一阶差分消除衰减趋势，用差分序列的中位数绝对偏差（MAD）估计噪声标准差，信号幅度取回波串最大有效值。供 `FastSpectSolver1D` 与 `COSL_EchoDepthBuilder` 使用。

| 成员 | 签名 | 可见性 | 功能 | 参数 | 返回值 | 异常 |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `NullValue` | `const float = -9999f` | public | 空值标记 | 无 | `float` | 无 |
| `EstimateSnr` | `static float EstimateSnr(float[]? echoAmp)` | public | 估计信噪比 = 信号峰值 / 噪声标准差 | `echoAmp` 为单深度回波幅度序列 | `float` | 无 |
| `EstimateSnrCurve` | `static float[] EstimateSnrCurve(float[]? echoValues, int noE)` | public | 逐深度估计信噪比，生成 SNR 曲线 | `echoValues` 为按深度优先展平的波形，`noE` 为每深度回波数 | `float[]`，每深度一个值 | 无 |

过滤 `NaN` / `Infinity` / `≤ -9000` 的无效值；有效数据不足 4 点或噪声估计为零时返回 `-9999`。不需要额外噪声回波。`EstimateSnrCurve` 内部逐深度调用 `EstimateSnr`，供回波处理模块输出 SNR* 曲线使用。

```csharp
using Mrta.BaseAL.Logging;

float snr = EchoSnrCalculator.EstimateSnr(
    new float[] { 100, 80, 64, 51, 41 });
float[] snrCurve = EchoSnrCalculator.EstimateSnrCurve(
    new float[] { 100, 80, 64, 51, 41, 95, 76, 61 }, 4);
```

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

## 2.4 Mrta.BaseAL.Logging.SLB

### 2.4.1 类列表

| 类名 | 职责 | 公开成员数 |
| :--- | :--- | :--- |
| `SLB_EchoProAlgorithm` | 回波预处理算法与采集参数解析（含 4 个嵌套结果类型） | 6 |
| `SLB_DlisParseMode` | SLB DLIS 测量模式识别 | 5 |
| `EchoGroupSpec` | 单组回波规格 | 6 |
| `EchoGroupResult` | 单组回波处理结果 | 3 |
| `EchoProcessResult` | 多组回波处理整体结果与编组映射 | 9 |
| `EchoDifferenceResult` | 差分组 F = A − B 派生结果 | 6 |

### 2.4.2 类之间的调用关系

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

图：Logging.SLB 命名空间类型关系图

`SLB_EchoProAlgorithm` 的四个嵌套类型以虚线框语义归入算法类；`EchoProcessResult` 在 A、B 均编组时派生 `EchoDifferenceResult`。

### 2.4.3 各类使用说明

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

## 2.5 Mrta.BaseAL.Logging.COSL

本命名空间实现 COSL EMRT 观测模式识别与回波处理链路。观测模式识别依据采集到的回波组数、采集频率数、各组 TE / TW 参数，判定所用观测模式（PPOil / PPGas 等十三种），模式表内置于代码，来源为《磁共振测井数据精细处理软件模块开发_综合研究报告_2025.08.26》表 3.2-1 与表 3.2-2。回波处理链路包括新仪器 P/N 相位预处理（`COSL_NewToolPrePro`）、回波成形（`COSL_EchoProAlgorithm`）与时深转换（`COSL_EchoDepthBuilder`）。全部算法不依赖文件 IO，也不引用 BaseIO，组参数以 `BasePar` 类型承载，其余输入输出均为内存对象。

### 2.5.1 类列表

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

### 2.5.2 类之间的调用关系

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

### 2.5.3 各类使用说明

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

在消费工程中引用 `BaseAL.csproj`，或通过 NuGet 聚合包 `MRTALabAPI` 引用。本工程依赖 `BaseCommon` 与 `BasePar`，另通过 NuGet 引用 `MathNet.Numerics 5.0.0`，包内已包含相应依赖。

```xml
<PackageReference Include="MRTALabAPI" Version="1.1.8" />
```

## 3.2 典型工作流

1. 测井一维反演：用 `EchoCPMG` / `EchoDE` 承载回波数据，用 `UserPars_NMR1D_Invresion_log` 设置反演参数；用 `FastSpectSolver1D.Solve(echo, pars)` 执行反演，结果写回参数对象与 `echo.EchoFit`。
2. 实验一维反演：用 `UserPars_NMR1D_Invresion` 设置布点与重采样参数；用 `LabMatrixSolver1D.Solve(echo, pars)`（接口同为 `IInversionSolver1D`），内部走 `T2Inversion.Inversion(pars)` 全流程。
3. 实验二维 T2-T1 反演：用 `BaseIO.Lab.NIUMAG.NiumagT2T1IO` 读入 `EchoSR2D` 并构造 `UserPars_NMR2D_Invresion_T2T1_SR / _IR`，再调 `T2T1Inversion.Inversion(pars)`，结果在 `pars.Map2D_Data`。
4. SLB 场景：先用 `SLB_DlisParseMode.Detect` 判定仪器模式，再用 `SLB_EchoProAlgorithm.TryResolveAcquisitionParameters` 解析采集参数，然后用 `ProcessGroups` 做多组回波处理与编组（A / B 均编组时派生差分组 F = A − B）。
5. T2 谱分析：用 `new T2AnalysisAlgorithm().Process(dist, depthCount, pars, cutoffInput)` 从解析后的谱（DIST*）计算孔隙度 / 渗透率等曲线。

## 3.3 注意事项

- 反演内核只用 `double` 与 `float`；本方案禁止 `float.NaN`，空值统一 `-9999` / `-9999.9`。
- 求解器不接收独立噪声回波：SNR 由 `EchoSnrCalculator` 从信号回波本身稳健估计；`Alfa` 取上层按组写入的值（测井默认 A/F=0.6、P=0.5，B/C/D 跟随 A），`IsLimitAlfa=true` 时改由二次自适应 `GetLimitAlfa` 重算，不直接用档位值。
- 边界约束：`IsBoundaryConstraint = true` 对应谱两端强制为 0，否则为自由解；测井场景默认 `false`（旧版 SpectAL 口径）。
- 反演结果不单独定义结果类，直接写回参数对象；求解器为策略接口（`Mrta.BaseAL.Logging.IInversionSolver1D`），当前实现为 `FastSpectSolver1D`（测井，BRD）与 `CoreLab.LabMatrixSolver1D`（实验，矩阵求解）。
- `Common` 与 `CoreLab` 为移植代码（`CoreLab` 关闭可空检查，`Common` 部分文件保留旧版写法）；`Common.EchoUtil` / `Common.T2Util` 内部调用 `CoreLab.T2Inversion` / `CoreLab.NMR1DKernels`，修改任一侧需同步检查另一侧。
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
| 2026-12-16 | 命名空间归位与 CoreLab 移植后编译 | 通过 | 解决方案编译 0 错误（75 个既有警告）；BaseAL 当前 28 个源文件 / 5 个命名空间 / 54 个类型 |
| 2026-12-16 | 依据当前代码复核说明文档 | 通过 | 按 28 个源文件 / 5 个命名空间 / 54 个类型重建第 2 章（Common / CoreLab / Logging / Logging.SLB / Logging.COSL） |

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
| 2026-12-16 | 全文 / 封面 / 目录 / 1.1 / 1.2 / 1.3 / 1.4 / 2.1 / 2.2 / 2.3 / 2.4 / 2.5 / 3.1 / 3.2 / 3.3 / 4 | 命名空间重组并按当前源码重建说明文档：原 `Common.Inversion` 撤销，`IInversionSolver1D` / `FastSpectSolver1D` / `EchoSnrCalculator` 迁入 `Logging`；新增 `Common`（7 类：ArrayConvertor / CurveMatching / EchoUtil / Interpolater / Map2DResample / PolygonArea / T2Util）与 `CoreLab`（7 类：EquationsSolver / LabMatrixSolver1D / NMR1DKernels / T1Inversion / T2Inversion / T2T1Inversion / WeightDistributor）两章；封面源码数更新为 28 文件 / 5 命名空间 / 54 类型；依赖补 `MathNet.Numerics 5.0.0` 与 CoreLab 关闭可空检查；2 章重排为 Common / CoreLab / Logging / Logging.SLB / Logging.COSL；3.2 补实验一维与二维 T2-T1 工作流；测试记录补编译与复核项 | `Common/*.cs`、`CoreLab/*.cs`、`Logging/IInversionSolver1D.cs`、`Logging/FastSpectSolver1D.cs`、`Logging/EchoSnrCalculator.cs`、`BaseAL.csproj` |
