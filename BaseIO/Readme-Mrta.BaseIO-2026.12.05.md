<!-- 封面：不显示"封面"字样，仅呈现标题、版本、日期、作者。Cover: no "封面" caption; title/version/date/author only. -->

## BaseIO 基础数据读写层

文档版本：2026.12.05

日期：2026-12-05

作者：MRT&A Lab 磁共振技术与应用实验室

| 项目 | 内容 |
| :--- | :--- |
| 版权 | MRT&A Lab 磁共振技术与应用实验室 |
| 文档对应工程 | `BaseIO.csproj` |
| 根命名空间 | `Mrta.BaseIO` |
| 目标框架 | `net10.0` |
| 文档性质 | 项目说明 |
| 源码范围 | 53 个源文件 / 10 个命名空间 |

本文档只描述 `BaseIO` 工程源码中可确认的类型与成员。`Format_ADI`（ADI 只读格式）独立说明见 `ADI_完成说明.md`；`MRTAIO`（通用核磁格式与多实验读写）独立说明见 `MRTAIO/Readme-Mrta.BaseIO.MRTAIO-2026.12.16.md`；`Lab.NIUMAG`（纽迈 pea 一维、srcp T2-T1、多 TE pea T2-D 实验数据）独立说明见 `Lab/NIUMAG/Readme-Mrta.BaseIO.Lab.NIUMAG-2026.12.16.md`。`Format_CFF`（中海油服 CFF 只读格式）在本文 2.6 节说明；`Format_CIFP`（CIFLog CIFPlus 读写格式）在本文 2.7 节说明，格式细节另见 `Log/Format_CIFP/Readme-Mrta.BaseIO.Log.Format_CIFP-2026.12.16.md`。

<div style="page-break-after: always;"></div>

# 目录

<!-- TOC_START -->
<table class="doc-toc" style="width: 100%; border-collapse: collapse; font-size: 10pt;">
<tr><td style="font-weight: bold;padding-top: 2pt; padding-bottom: 2pt; white-space: nowrap;"><a href="#1-项目结构与依赖关系" style="color: inherit; text-decoration: none;">1. 项目结构与依赖关系</a></td><td style="width: 100%; border-bottom: 1px dotted #999; padding: 0 6pt 3pt 6pt;"></td><td style="text-align: right; padding-top: 2pt; padding-bottom: 2pt; white-space: nowrap;">3</td></tr>
<tr><td style="padding-left: 14pt;padding-top: 2pt; padding-bottom: 2pt; white-space: nowrap;"><a href="#11-项目清单" style="color: inherit; text-decoration: none;">1.1 项目清单</a></td><td style="width: 100%; border-bottom: 1px dotted #999; padding: 0 6pt 3pt 6pt;"></td><td style="text-align: right; padding-top: 2pt; padding-bottom: 2pt; white-space: nowrap;">3</td></tr>
<tr><td style="padding-left: 14pt;padding-top: 2pt; padding-bottom: 2pt; white-space: nowrap;"><a href="#12-调用关系图" style="color: inherit; text-decoration: none;">1.2 调用关系图</a></td><td style="width: 100%; border-bottom: 1px dotted #999; padding: 0 6pt 3pt 6pt;"></td><td style="text-align: right; padding-top: 2pt; padding-bottom: 2pt; white-space: nowrap;">3</td></tr>
<tr><td style="padding-left: 14pt;padding-top: 2pt; padding-bottom: 2pt; white-space: nowrap;"><a href="#13-内部调用链" style="color: inherit; text-decoration: none;">1.3 内部调用链</a></td><td style="width: 100%; border-bottom: 1px dotted #999; padding: 0 6pt 3pt 6pt;"></td><td style="text-align: right; padding-top: 2pt; padding-bottom: 2pt; white-space: nowrap;">5</td></tr>
<tr><td style="padding-left: 14pt;padding-top: 2pt; padding-bottom: 2pt; white-space: nowrap;"><a href="#14-尚未实现的功能" style="color: inherit; text-decoration: none;">1.4 尚未实现的功能</a></td><td style="width: 100%; border-bottom: 1px dotted #999; padding: 0 6pt 3pt 6pt;"></td><td style="text-align: right; padding-top: 2pt; padding-bottom: 2pt; white-space: nowrap;">5</td></tr>
<tr><td style="font-weight: bold;padding-top: 2pt; padding-bottom: 2pt; white-space: nowrap;"><a href="#2-详细内容" style="color: inherit; text-decoration: none;">2. 详细内容</a></td><td style="width: 100%; border-bottom: 1px dotted #999; padding: 0 6pt 3pt 6pt;"></td><td style="text-align: right; padding-top: 2pt; padding-bottom: 2pt; white-space: nowrap;">7</td></tr>
<tr><td style="padding-left: 14pt;padding-top: 2pt; padding-bottom: 2pt; white-space: nowrap;"><a href="#21-mrtabaseiobase" style="color: inherit; text-decoration: none;">2.1 Mrta.BaseIO.Base</a></td><td style="width: 100%; border-bottom: 1px dotted #999; padding: 0 6pt 3pt 6pt;"></td><td style="text-align: right; padding-top: 2pt; padding-bottom: 2pt; white-space: nowrap;">7</td></tr>
<tr><td style="padding-left: 14pt;padding-top: 2pt; padding-bottom: 2pt; white-space: nowrap;"><a href="#22-mrtabaseiotools" style="color: inherit; text-decoration: none;">2.2 Mrta.BaseIO.Tools</a></td><td style="width: 100%; border-bottom: 1px dotted #999; padding: 0 6pt 3pt 6pt;"></td><td style="text-align: right; padding-top: 2pt; padding-bottom: 2pt; white-space: nowrap;">15</td></tr>
<tr><td style="padding-left: 14pt;padding-top: 2pt; padding-bottom: 2pt; white-space: nowrap;"><a href="#23-mrtabaseiologformat_wis" style="color: inherit; text-decoration: none;">2.3 Mrta.BaseIO.Log.Format_WIS</a></td><td style="width: 100%; border-bottom: 1px dotted #999; padding: 0 6pt 3pt 6pt;"></td><td style="text-align: right; padding-top: 2pt; padding-bottom: 2pt; white-space: nowrap;">16</td></tr>
<tr><td style="padding-left: 14pt;padding-top: 2pt; padding-bottom: 2pt; white-space: nowrap;"><a href="#24-mrtabaseiologformat_las" style="color: inherit; text-decoration: none;">2.4 Mrta.BaseIO.Log.Format_LAS</a></td><td style="width: 100%; border-bottom: 1px dotted #999; padding: 0 6pt 3pt 6pt;"></td><td style="text-align: right; padding-top: 2pt; padding-bottom: 2pt; white-space: nowrap;">23</td></tr>
<tr><td style="padding-left: 14pt;padding-top: 2pt; padding-bottom: 2pt; white-space: nowrap;"><a href="#25-mrtabaseiologformat_dlis" style="color: inherit; text-decoration: none;">2.5 Mrta.BaseIO.Log.Format_DLIS</a></td><td style="width: 100%; border-bottom: 1px dotted #999; padding: 0 6pt 3pt 6pt;"></td><td style="text-align: right; padding-top: 2pt; padding-bottom: 2pt; white-space: nowrap;">30</td></tr>
<tr><td style="padding-left: 14pt;padding-top: 2pt; padding-bottom: 2pt; white-space: nowrap;"><a href="#26-mrtabaseiologformat_cff" style="color: inherit; text-decoration: none;">2.6 Mrta.BaseIO.Log.Format_CFF</a></td><td style="width: 100%; border-bottom: 1px dotted #999; padding: 0 6pt 3pt 6pt;"></td><td style="text-align: right; padding-top: 2pt; padding-bottom: 2pt; white-space: nowrap;">38</td></tr>
<tr><td style="padding-left: 14pt;padding-top: 2pt; padding-bottom: 2pt; white-space: nowrap;"><a href="#27-mrtabaseiologformat_cifp" style="color: inherit; text-decoration: none;">2.7 Mrta.BaseIO.Log.Format_CIFP</a></td><td style="width: 100%; border-bottom: 1px dotted #999; padding: 0 6pt 3pt 6pt;"></td><td style="text-align: right; padding-top: 2pt; padding-bottom: 2pt; white-space: nowrap;">40</td></tr>
<tr><td style="font-weight: bold;padding-top: 2pt; padding-bottom: 2pt; white-space: nowrap;"><a href="#3-使用规范和示例" style="color: inherit; text-decoration: none;">3. 使用规范和示例</a></td><td style="width: 100%; border-bottom: 1px dotted #999; padding: 0 6pt 3pt 6pt;"></td><td style="text-align: right; padding-top: 2pt; padding-bottom: 2pt; white-space: nowrap;">41</td></tr>
<tr><td style="padding-left: 14pt;padding-top: 2pt; padding-bottom: 2pt; white-space: nowrap;"><a href="#31-安装与引用" style="color: inherit; text-decoration: none;">3.1 安装与引用</a></td><td style="width: 100%; border-bottom: 1px dotted #999; padding: 0 6pt 3pt 6pt;"></td><td style="text-align: right; padding-top: 2pt; padding-bottom: 2pt; white-space: nowrap;">41</td></tr>
<tr><td style="padding-left: 14pt;padding-top: 2pt; padding-bottom: 2pt; white-space: nowrap;"><a href="#32-典型工作流" style="color: inherit; text-decoration: none;">3.2 典型工作流</a></td><td style="width: 100%; border-bottom: 1px dotted #999; padding: 0 6pt 3pt 6pt;"></td><td style="text-align: right; padding-top: 2pt; padding-bottom: 2pt; white-space: nowrap;">41</td></tr>
<tr><td style="padding-left: 14pt;padding-top: 2pt; padding-bottom: 2pt; white-space: nowrap;"><a href="#33-注意事项" style="color: inherit; text-decoration: none;">3.3 注意事项</a></td><td style="width: 100%; border-bottom: 1px dotted #999; padding: 0 6pt 3pt 6pt;"></td><td style="text-align: right; padding-top: 2pt; padding-bottom: 2pt; white-space: nowrap;">41</td></tr>
<tr><td style="font-weight: bold;padding-top: 2pt; padding-bottom: 2pt; white-space: nowrap;"><a href="#4-测试记录" style="color: inherit; text-decoration: none;">4. 测试记录</a></td><td style="width: 100%; border-bottom: 1px dotted #999; padding: 0 6pt 3pt 6pt;"></td><td style="text-align: right; padding-top: 2pt; padding-bottom: 2pt; white-space: nowrap;">43</td></tr>
<tr><td style="font-weight: bold;padding-top: 2pt; padding-bottom: 2pt; white-space: nowrap;"><a href="#更新日志" style="color: inherit; text-decoration: none;">更新日志</a></td><td style="width: 100%; border-bottom: 1px dotted #999; padding: 0 6pt 3pt 6pt;"></td><td style="text-align: right; padding-top: 2pt; padding-bottom: 2pt; white-space: nowrap;">44</td></tr>
</table>
<!-- TOC_END -->

<div style="page-break-after: always;"></div>

# 1. 项目结构与依赖关系

## 1.1 项目清单

下表列出解决方案中的非测试工程。测试工程不列入。

| 工程 | 目标框架 | 角色 |
| :--- | :--- | :--- |
| `BaseCommon` | `net10.0` | 提供 `ObservableObject` 基类 |
| `BaseIO` | `net10.0` | 测井数据契约、工具与 DLIS / WIS / LAS / ADI / MRTA / CFF / CIFP 格式读写及纽迈实验数据解析 |
| `BaseAL` | `net10.0` | 通用算法工具、实验一维 / 二维反演、测井 T2 谱分析与 SLB / COSL 回波处理算法 |
| `BasePar` | `net10.0` | 回波 / 一维与二维反演参数模型及 SLB 模块可序列化配置模型 |

`BaseIO.csproj` 通过 `ProjectReference` 引用 `BaseCommon` 与 `BasePar`。

## 1.2 调用关系图

```mermaid
graph LR
    subgraph BASE["Mrta.BaseIO.Base"]
        ICurve["ICurve"]
        IWave["IWave"]
        IArray["IArray"]
        ITable["ITable"]
        BaseCurve["BaseCurve"]
        IOperator["ILoggingDataBaseOperator"]
        Result["LoggingDataOperationResult"]
        Binary["BinaryOperator"]
    end

    subgraph TOOLS["Mrta.BaseIO.Tools"]
        CurveUtil["CurveUtil"]
        DUC["DepthUnitConverter"]
    end

    subgraph WIS["Mrta.BaseIO.Log.Format_WIS"]
        WISOperator["WISOperator"]
        WisCurve["WisCurve"]
        WisHeader["WisHeader"]
        WisDataCurve["WisDataCurve"]
        WisDim["WisDataCurveDimention"]
        WisObject["WisDataObject"]
    end

    subgraph LAS["Mrta.BaseIO.Log.Format_LAS"]
        Las20Operator["Las20Operator"]
        CommonMethod["CommonMethod"]
        CurveInfo["CurveInfo"]
        VersionInfo["VersionInfo"]
        WellInfo["WellInfo"]
        LasCurve["LasCurve"]
    end

    subgraph DLIS["Mrta.BaseIO.Log.Format_DLIS"]
        DLISOperator["DLISOperator"]
        DlisCurve["DlisCurve"]
        DlisChannelInfo["DlisChannelInfo"]
        DlisFrameInfo["DlisFrameInfo"]
        DlisTable["DlisTable"]
        DlisCodec["DlisCodec"]
        DlisLogicalRecords["DlisLogicalRecords"]
    end

    subgraph ADI["Mrta.BaseIO.Log.Format_ADI"]
        ADIOperator["ADIOperator"]
        AdiReader["AdiReader"]
        AdiHeader["AdiHeader"]
        AdiDataset["AdiDataset"]
    end

    subgraph MRTA["Mrta.BaseIO.MRTAIO"]
        MRTAOperator["MRTAOperator"]
        MrtaModels["MrtaModels"]
        MrtaFileFormat["MrtaFileFormat"]
        MrtaCrc32["MrtaCrc32"]
        ExperimentStore["MrtaExperimentStore"]
        T2DResultStore["MrtaT2DResultStore"]
    end

    subgraph CFF["Mrta.BaseIO.Log.Format_CFF"]
        CFFOperator["CFFOperator"]
        CffReader["CffReader"]
        CffCurve["CffCurve"]
        CffHeader["CffHeader"]
        CffEchoInfo["CffEchoInfo"]
    end

    subgraph CIFP["Mrta.BaseIO.Log.Format_CIFP"]
        CIFPOperator["CIFPOperater"]
        CifpReader["CifpReader"]
        CifpCurve["CifpCurve"]
    end

    subgraph NIUMAG["Mrta.BaseIO.Lab.NIUMAG"]
        NiumagPeaIO["NiumagPeaIO"]
        NiumagT2T1IO["NiumagT2T1IO"]
        NiumagT2DIO["NiumagT2DIO"]
    end

    IWave --> ICurve
    IArray --> IWave
    BaseCurve --> ICurve
    BaseCurve --> IWave
    BaseCurve --> IArray
    IOperator --> Result
    CurveUtil --> ICurve
    BaseCurve --> DUC
    WISOperator --> DUC
    Las20Operator --> DUC
    WISOperator --> IOperator
    WISOperator --> WisCurve
    WISOperator --> WisHeader
    WISOperator --> WisDataCurve
    WisCurve --> WisDataCurve
    WisDataCurve --> WisDim
    WisDataObject --> WisDataCurve
    Las20Operator --> IOperator
    Las20Operator --> LasCurve
    Las20Operator --> CurveInfo
    Las20Operator --> VersionInfo
    Las20Operator --> WellInfo
    CurveInfo --> CommonMethod
    VersionInfo --> CommonMethod
    WellInfo --> CommonMethod
    LasCurve --> BaseCurve
    DLISOperator --> IOperator
    DLISOperator --> DUC
    DLISOperator --> DlisCurve
    DLISOperator --> DlisChannelInfo
    DLISOperator --> DlisFrameInfo
    DLISOperator --> DlisTable
    DLISOperator --> DlisCodec
    DLISOperator --> DlisLogicalRecords
    DlisCurve --> BaseCurve
    DlisChannelInfo --> DlisFrameInfo
    ADIOperator --> IOperator
    ADIOperator --> AdiReader
    AdiReader --> AdiHeader
    AdiReader --> AdiDataset
    MRTAOperator --> IOperator
    MRTAOperator --> MrtaModels
    MRTAOperator --> MrtaFileFormat
    MrtaFileFormat --> MrtaCrc32
    ExperimentStore --> MRTAOperator
    T2DResultStore --> ExperimentStore
    CFFOperator --> IOperator
    CFFOperator --> CffReader
    CffReader --> CffCurve
    CffReader --> CffHeader
    CffReader --> CffEchoInfo
    CFFOperator --> IWave
    CIFPOperator --> IOperator
    CIFPOperator --> CifpReader
    CifpReader --> CifpCurve
    CIFPOperator --> BaseCurve
```

图 1：BaseIO 内部调用关系图

图中只绘制 `BaseIO` 工程内的类型，不展示测试工程与外部工程。`Format_ADI`、`Format_CFF` 为只读格式（所有 `Write*` 返回失败结果）；`Format_CIFP` 支持一维曲线与二维波形读写（Array / Table 不支持）；`MRTAIO` 为本实验室自有可读写格式，含 `MrtaExperimentStore` / `MrtaT2DResultStore` 场景化封装；`Lab.NIUMAG` 三个读取器直接消费 `BasePar` 的参数/回波模型（`EchoCPMG`、`EchoSR2D`、`UserPars_NMR2D_Invresion_*`），工程内无相互调用。ADI、CIFP、MRTA、NIUMAG 成员明细见各自独立说明文档，CFF 见本文 2.6 节。

## 1.3 内部调用链

- WIS 打开：`OpenFile` → `ReadWisHeader` → `ReadObjectEntry` → `ReadChannelEntry`。
- WIS 读曲线：`ReadCurve` → `GetChannelAttr` → `GetObjId` → `WisCurve.CopyFrom` → `ReadCurveValue`。
- WIS 写曲线：`WriteCurve` → `WriteCurveValue` → `GmartWriteFloatWholeCurve` → `SetNewOrUpdateChanObjEntry` → `WriteChannelValue`。
- LAS 读曲线：`OpenFile` → `VersionInfo` → `WellInfo` → `CurveInfo` → `ReadCurve` → `LasCurve.CopyFrom`。
- LAS 写文件：`SetWellSection` → `AddOneCurve` → `SaveLas20` → `GetCurveInfo` → `GetDataValueInfo`。
- DLIS 打开：`OpenFile` → `DlisLogicalRecords.ReadAll` → `ParseEflr` → `ParseChannel` / `ParseFrame` → 按 `DIMENSION` 展开 FFLR 采样值。
- DLIS 写文件：`WriteCurve` 等 → 内存模型 → `CloseFile` → `WriteCurrentFile` → `BuildEflr` / FFLR 组装 → `DlisLogicalRecords.WriteAll`。
- ADI 读文件：`OpenFile` → `AdiReader.ScanFileHeader` → `ScanObjectHeaders` → `ParseDataset` / `ParseItem1` / `ParseItem2` / `ParseItem3` → DataCode=7 二维数组读取（内置 DeflateStream 解压）。
- MRTA 写文件：`OpenFile` → 顺序追加 payload → `CloseFile` → 追加尾部索引 → 回写文件头索引偏移 / 长度 / 记录数 / CRC；读取时先读文件头与索引，按需 seek 到记录读取 payload。
- CFF 读文件：`OpenFile` → `CffReader.Open` 读固定偏移（4288 曲线数 / 8192 数据块起点）→ 逐曲线读 1024 字节头 → 按「头 + 数据」交错布局 seek 读值 → `ExtractEchoGroups` 从 ECHOX 曲线与 TE/TW/FREQ 提取回波组。
- CIFP 读文件：`OpenFile` → `CifpReader.Open` 4096 字节块全盘扫描（`0x8C` 表名 + `NULL TEMPLE` 排除数据块假阳性）→ 解析定义表 / CURVE / DEPTH 行 → 按曲线 `DataBlock` 读 BE float32 数据体；写文件：`CreateFile` → 模板（同源 `.cifp` 或内嵌 `CifpHeaderTemplate.bin`）定位定义表 → `WriteCurveValue` / `WriteWaveValue` → `CloseFile` 按「索引块 + 数据块×N + 定义表块」逐曲线落块。
- 二维 T2-T1 存取：`MrtaT2DResultStore.Save` → 组回波扁平 / 拟合回波 / 二维谱 + `T2D.*` Extras → `MrtaExperimentStore.CreateFile`（`LabNmMeasurement`）→ `WriteExperiment`；`Load` → `OpenFile` → `ListExperiments` → `ReadExperiment` → 按 `T2D.Sequence` 还原为 `UserPars_NMR2D_Invresion_T2T1_SR` / `_IR`。

## 1.4 尚未实现的功能

| 位置 | 功能 | 源码依据 |
| :--- | :--- | :--- |
| `WISOperator` | `ReadArray` 等 6 个方法 | 直接返回 `null` 或失败结果 |
| `Las20Operator` | Wave、Array、Table 与 Stream 系列方法 | 抛 `NotImplementedException`；`GetAllCurvesNullValues*` 已实现，返回不含采样值的框架 |
| `CurveUtil` | `GetCurveDes` 配置加载 | 注释标注 TODO，返回输入名 |
| `WISOperator` | 解释表 `title` 字段 | 写死为枚举名，【待确认】 |
| `DLISOperator` | 原生 RP66 表对象读写 | 表数据经内部 Flow 元数据按表名聚合，不生成 RP66 Table 对象 |
| `CIFPOperater` | Array / Table 读写 | `ReadArray` / `ReadTable` 返回 `null`，`WriteArray*` / `WriteTable` 返回失败结果（只支持 Curve / Wave 与 Flow 表格信息） |
| `NiumagT2DIO` | par 的 `NTI` / `NECH2S` 校验 | 当前仅读取，不参与组数 / 回波数校验【待确认】 |


<div style="page-break-after: always;"></div>

# 2. 详细内容

## 2.1 Mrta.BaseIO.Base

### 2.1.1 类列表

| 类名 | 职责 | 公开成员数 |
| :--- | :--- | :--- |
| `ICurve` | 一维曲线及变体公共契约 | 13 |
| `CurveConsistencyResult` | 一致性校验结果 | 2 |
| `IWave` | 增加时间维 | 3 |
| `IArray` | 增加探头维 | 1 |
| `ITable` | 列式数值表 | 3 |
| `BaseCurve` | 曲线默认内存实现 | 21 |
| `ILoggingDataBaseOperator` | 文件操作总契约 | 27 |
| `LoggingDataOperationResult` | 写操作统一结果 | 4 |
| `BinaryOperator` | 二进制读取与转换 | 10 |
| `LoggingDataType` | 数据类型枚举 | 5 |
| `LoggingDataFormat` | 文件格式枚举 | 12 |
| `LoggingDataFormatExtensions` | 格式与扩展名互转 | 2 |

### 2.1.2 类之间的调用关系

```mermaid
graph LR
    ICurve["ICurve"] --> IWave["IWave"]
    IWave --> IArray["IArray"]
    BaseCurve["BaseCurve"] --> ICurve
    BaseCurve --> IWave
    BaseCurve --> IArray
    BaseCurve --> Result["CurveConsistencyResult"]
    Operator["ILoggingDataBaseOperator"] --> BaseCurve
    Operator --> OpResult["LoggingDataOperationResult"]
    OpResult --> TableType["LoggingDataType"]
    FormatExt["LoggingDataFormatExtensions"] --> Format["LoggingDataFormat"]
```

图 2：Base 命名空间类型关系图

`BinaryOperator` 为独立工具类，源码中未显示它与其他 Base 类型的调用边。

### 2.1.3 各类使用说明

各成员表格的「可见性」列按源码标注，覆盖 public / internal / protected / private；私有后备字段统一采用 `_PascalCase` 命名，除下表特别列出者外不逐行展开。

**`ICurve`（接口，public）**

曲线核心契约。所有属性均可在实现类中读写。`Unit` 是采样值单位，`DepthUnit` 是库内统一后的深度轴单位；`SourceDepthUnit` 与 `DepthUnitFactor` 保留原始深度单位字符串及其到米的换算系数，属于溯源信息，不参与写入换算。

| 成员 | 签名 | 可见性 | 功能 | 参数 | 返回值 | 异常 |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `No` | `int` get/set | public | 曲线编号 | 无 | `int` | 无 |
| `DataType` | `LoggingDataType` get/set | public | 数据类型 | 无 | 枚举 | 无 |
| `Name` | `string` get/set | public | 曲线名称 | 无 | `string` | 无 |
| `Unit` | `string` get/set | public | 曲线采样值单位 | 无 | `string` | 无 |
| `DepthUnit` | `string` get/set | public | 深度轴单位（库内统一 `"m"`） | 无 | `string` | 无 |
| `SourceDepthUnit` | `string` get/set | public | 原始深度单位字符串（文件原值或构造时指定值） | 无 | `string` | 无 |
| `DepthUnitFactor` | `float` get/set | public | 原始单位换算到米的系数（米 = 原始数值 × 系数） | 无 | `float` | 无 |
| `TopDepth` | `float` get/set | public | 起始深度（米） | 无 | `float` | 无 |
| `BottomDepth` | `float` get/set | public | 终止深度（米） | 无 | `float` | 无 |
| `DepthSpacing` | `float` get/set | public | 深度间距（米） | 无 | `float` | 无 |
| `DepthSampleCount` | `int` get/set | public | 深度点数 | 无 | `int` | 无 |
| `Values` | `float[]` get/set | public | 展平采样值 | 无 | `float[]` | 无 |
| `ValidateConsistency` | `ValidateConsistency()` | public | 只读一致性校验 | 无 | `CurveConsistencyResult` | 无 |

调用 `ValidateConsistency` 前应先设置正确的 `DataType`，否则采样值长度公式会选错。

```csharp
using Mrta.BaseIO.Base;

ICurve curve = new BaseCurve
{
    Name = "GR", Unit = "GAPI", TopDepth = 100f,
    BottomDepth = 100.2f, DepthSpacing = 0.1f,
    DepthSampleCount = 3, Values = new[] { 10f, 20f, -9999f },
    DataType = LoggingDataType.Curve
};
CurveConsistencyResult result = curve.ValidateConsistency();

// 读出真实文件后：curve.DepthUnit = "m"，curve.SourceDepthUnit 为文件原始单位
// （如 "0.1 in"），curve.DepthUnitFactor 为对应到米的系数（如 0.00254f）。
```

**`CurveConsistencyResult`（类，public，sealed）**

| 成员 | 签名 | 可见性 | 功能 | 参数 | 返回值 | 异常 |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `IsValid` | `bool` get | public | 是否完全一致 | 无 | `bool` | 无 |
| `Errors` | `IReadOnlyList<string>` get | public | 错误项只读视图 | 无 | 只读列表 | 无 |
| `CurveConsistencyResult(...)` | 构造函数 | internal | 由校验结果构造实例，调用方不可直接 new | 有效性、错误项 | 实例 | 无 |

构造函数为 internal，调用方通过 `ValidateConsistency` 获取实例。

```csharp
using Mrta.BaseIO.Base;

ICurve curve = new BaseCurve { Name = "GR", Values = new[] { 1f } };
CurveConsistencyResult result = curve.ValidateConsistency();
if (!result.IsValid)
{
    string first = result.Errors[0];
}
```

**`IWave`（接口，public）**

| 成员 | 签名 | 可见性 | 功能 | 参数 | 返回值 | 异常 |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `TimeSampleCount` | `int` get/set | public | 时间采样点数 | 无 | `int` | 无 |
| `TimeBegin` | `float` get/set | public | 时间起点 | 无 | `float` | 无 |
| `TimeSpacing` | `float` get/set | public | 时间采样间隔 | 无 | `float` | 无 |

第 `i` 个时间点的位置为 `TimeBegin + i × TimeSpacing`。

```csharp
using Mrta.BaseIO.Base;

IWave wave = new BaseCurve { Name = "W1", TimeSampleCount = 4,
    TimeBegin = 0f, TimeSpacing = 1f };
float timeAt2 = wave.TimeBegin + 2 * wave.TimeSpacing;
```

**`IArray`（接口，public）**

| 成员 | 签名 | 可见性 | 功能 | 参数 | 返回值 | 异常 |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `ArrayCount` | `int` get/set | public | 探头个数 | 无 | `int` | 无 |

```csharp
using Mrta.BaseIO.Base;

IArray array = new BaseCurve { Name = "A1", ArrayCount = 8 };
int probes = array.ArrayCount;
```

**`ITable`（接口，public）**

| 成员 | 签名 | 可见性 | 功能 | 参数 | 返回值 | 异常 |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `Name` | `string` get/set | public | 表格名称 | 无 | `string` | 无 |
| `ColumnNames` | `IReadOnlyList<string>` get | public | 列名 | 无 | 只读列表 | 无 |
| `Columns` | `IReadOnlyList<float[]>` get | public | 按列数值 | 无 | 只读列表 | 无 |

```csharp
using Mrta.BaseIO.Base;

ITable? table = null;
string tip = "列名与数值列按同一下标配对";
```

源码未提供 `ITable` 的实现类，实例获取方式【待确认】。

**`BaseCurve`（类，public）**

继承 `ObservableObject`，实现 `ICurve`、`IWave`、`IArray`。属性经 `SetField<T>` 赋值，仅值变化时触发通知。

| 成员 | 签名 | 可见性 | 功能 | 参数 | 返回值 | 异常 |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `BaseCurve()` | `()` | public | 默认构造 | 无 | 实例 | 无 |
| `BaseCurve(...)` | 9 参 + 可选 `depthUnit` | public | 带元数据构造；并按 `depthUnit` 推导两个溯源字段 | 10 项 | 实例 | 无 |
| `Name` | `string` get/set | public | 曲线名称 | 无 | `string` | 无 |
| `Unit` | `string` get/set | public | 曲线采样值单位 | 无 | `string` | 无 |
| `DepthUnit` | `string` get/set | public | 深度轴单位，默认 `"m"` | 无 | `string` | 无 |
| `SourceDepthUnit` | `string` get/set | public | 原始深度单位字符串，默认 `"m"` | 无 | `string` | 无 |
| `DepthUnitFactor` | `float` get/set | public | 原始单位到米的系数，默认 `1`；非正值归一为 `1` | 无 | `float` | 无 |
| `TopDepth` | `float` get/set | public | 起始深度（米） | 无 | `float` | 无 |
| `BottomDepth` | `float` get/set | public | 终止深度（米） | 无 | `float` | 无 |
| `DepthSpacing` | `float` get/set | public | 深度间距（米） | 无 | `float` | 无 |
| `DepthSampleCount` | `int` get/set | public | 深度点数 | 无 | `int` | 无 |
| `Values` | `float[]` get/set | public | 采样值 | 无 | `float[]` | 无 |
| `DataType` | `LoggingDataType` get/set | public | 数据类型 | 无 | 枚举 | 无 |
| `No` | `int` get/set | public | 曲线编号 | 无 | `int` | 无 |
| `TimeSampleCount` | `int` get/set | public | 时间点数 | 无 | `int` | 无 |
| `TimeSpacing` | `float` get/set | public | 时间间距 | 无 | `float` | 无 |
| `TimeBegin` | `float` get/set | public | 时间起点 | 无 | `float` | 无 |
| `ArrayCount` | `int` get/set | public | 探头个数 | 无 | `int` | 无 |
| `IsSelected` | `bool` get/set | public | UI 选中状态 | 无 | `bool` | 无 |
| `IsSelectedChanged` | `EventHandler<bool>?` | public | 选中变更事件 | 订阅者 | 无 | 无 |
| `ValidateConsistency` | `ValidateConsistency()` | public | 一致性校验 | 无 | 结果对象 | 无 |
| `SampleCountTolerance` | `const double` | private | 采样点数校验容差 | 无 | `double` | 无 |
| `OnIsSelectedChanged` | `(bool)` | private | 触发选中状态变更事件 | 新值 | `void` | 无 |
| `_Name` 等后备字段 | `_PascalCase` | private | 各属性的后备存储，经 `SetField<T>` 赋值 | 无 | 字段 | 无 |

`Values` 的 `null` 被归一为空数组。校验公式：Wave 为深度点数乘时间点数；Array 再乘探头数；Curve 为深度点数；Table 与 Flow 跳过长度校验。

```csharp
using Mrta.BaseIO.Base;

BaseCurve curve = new BaseCurve("GR", "GAPI", 100f, 100.2f,
    0.1f, 3, 1, new[] { 10f, 20f, -9999f }, LoggingDataType.Curve);
curve.IsSelectedChanged += (_, value) => { bool selected = value; };
curve.IsSelected = false;
CurveConsistencyResult result = curve.ValidateConsistency();
```

**`ILoggingDataBaseOperator`（接口，public）**

文件生命周期、数据读写、查询与 Flow 操作的统一契约。

| 成员 | 签名 | 可见性 | 功能 | 参数 | 返回值 | 异常 |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `OpenFile` | `(string, string)` | public | 打开并扫描文件 | 路径、密钥 | 结果对象 | 无 |
| `OpenFile` | `(Stream, string)` | public | 从流读取 | 流、密钥 | 结果对象 | 无 |
| `CreateFile` | `(string, string)` | public | 新建文件 | 路径、密钥 | 结果对象 | 无 |
| `CreateFile` | `(Stream, string)` | public | 向流写入初始化 | 流、密钥 | 结果对象 | 无 |
| `CloseFile` | `()` | public | 关闭并释放 | 无 | `void` | 无 |
| `GetFileName` | `()` | public | 当前文件名 | 无 | `string` | 无 |

| 成员 | 签名 | 可见性 | 功能 | 参数 | 返回值 | 异常 |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `ReadCurve` | `(string)` | public | 读一维曲线对象 | 曲线名 | `ICurve?` | 无 |
| `ReadCurveValue` | `(string)` | public | 读一维曲线值 | 曲线名 | `float[]?` | 无 |
| `ReadWave` | `(string)` | public | 读波形对象 | 波形名 | `IWave?` | 无 |
| `ReadWaveValue` | `(string)` | public | 读波形值 | 波形名 | `float[]?` | 无 |
| `ReadArray` | `(string)` | public | 读阵列对象 | 阵列名 | `IArray?` | 无 |
| `ReadArrayValue` | `(string)` | public | 读阵列值 | 阵列名 | `float[]?` | 无 |
| `ReadTable` | `(string)` | public | 读表格对象 | 表名 | `ITable?` | 无 |

| 成员 | 签名 | 可见性 | 功能 | 参数 | 返回值 | 异常 |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `WriteCurve` | `(ICurve)` | public | 写一维曲线 | 曲线对象 | 结果对象 | 无 |
| `WriteCurveValue` | 5 参 | public | 写一维曲线值 | 名称等单位值 | 结果对象 | 无 |
| `WriteWave` | `(IWave)` | public | 写波形对象 | 波形对象 | 结果对象 | 无 |
| `WriteWaveValue` | 6 参 | public | 写波形值 | 名称等单位值 | 结果对象 | 无 |
| `WriteArray` | `(IArray)` | public | 写阵列对象 | 阵列对象 | 结果对象 | 无 |
| `WriteArrayValue` | 7 参 | public | 写阵列值 | 名称等单位值 | 结果对象 | 无 |
| `WriteTable` | `(ITable)` | public | 写表格对象 | 表格对象 | 结果对象 | 无 |

| 成员 | 签名 | 可见性 | 功能 | 参数 | 返回值 | 异常 |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `GetCurveNames` | `()` | public | 曲线名列表 | 无 | `List<string>` | 无 |
| `GetAllCurvesInfo` | `()` | public | 名称与类型映射 | 无 | 字典 | 无 |
| `GetAllCurvesNullValuesDictionary` | `()` | public | 曲线框架字典 | 无 | 字典 | 无 |
| `GetAllCurvesNullValuesList` | `()` | public | 曲线框架列表 | 无 | 列表 | 无 |
| `ReadFlow` | `(string)` | public | 读 Flow 文本 | 名称 | `string?` | 无 |
| `WriteFlow` | `(string, string?)` | public | 写 Flow 文本 | 名称与内容 | 结果对象 | 无 |
| `GetFlowNameList` | `()` | public | Flow 名称列表 | 无 | 列表 | 无 |

未打开文件时读取返回 `null`，写入返回失败结果，查询返回空集合。重复打开返回失败并保留当前文件。

```csharp
using Mrta.BaseIO.Base;
using Mrta.BaseIO.Log.Format_WIS;

using ILoggingDataBaseOperator op = new WISOperator();
LoggingDataOperationResult opened = op.OpenFile("demo.wis", "mrtalab2020");
if (opened.IsSuccess)
{
    float[]? values = op.ReadCurveValue("GR");
    op.CloseFile();
}
```

**`LoggingDataOperationResult`（类，public，sealed）**

| 成员 | 签名 | 可见性 | 功能 | 参数 | 返回值 | 异常 |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `IsSuccess` | `bool` get | public | 成功标志 | 无 | `bool` | 无 |
| `IsFailure` | `bool` get | public | 失败标志 | 无 | `bool` | 无 |
| `ErrorMessage` | `string?` get | public | 失败原因 | 无 | `string?` | 无 |
| 构造函数 | `(bool, string?)` | public | 创建结果 | 标志与原因 | 实例 | 无 |

```csharp
using Mrta.BaseIO.Base;

LoggingDataOperationResult result = new LoggingDataOperationResult(false, "示例失败");
bool failed = result.IsFailure;
string message = result.ErrorMessage ?? string.Empty;
```

**`BinaryOperator`（类，public）**

| 成员 | 签名 | 可见性 | 功能 | 参数 | 返回值 | 异常 |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `ReadBinaryData` | 6 参，路径 | public | 按类型读文件 | 路径等 6 项 | `float[]` | 越界时抛 |
| `ReadBinaryData` | 6 参，流 | public | 按类型读流 | 流等 6 项 | `float[]` | 越界时抛 |
| `ReadDataFromBytes` | 3 参 | public | 字节转单值 | 字节等 3 项 | `float` | 字节不足抛 |
| `GetBytesFromValue` | `(int, bool)` | public | 整数转字节 | 值与字节序 | `byte[]` | 无 |
| `GetBytesFromValue` | `(short, bool)` | public | 短整数转字节 | 值与字节序 | `byte[]` | 无 |
| `GetBytesFromValue` | `(float, bool)` | public | 单精度转字节 | 值与字节序 | `byte[]` | 无 |
| `GetBytesFromValue` | `(double, bool)` | public | 双精度转字节 | 值与字节序 | `byte[]` | 无 |
| `ReverseBytes` | `(byte[])` | public | 反转字节序 | 字节数组 | `byte[]` | 空引用抛 |
| `ParseDateTime` | `(string)` | public | 解析日期串 | 日期串 | `DateTime` | 非法值抛 |
| `FormatDateTime` | `(DateTime)` | public | 编码日期 | 日期 | `byte[]` | 无 |

类型标签大小写敏感，支持 `float`、`double`、`int`、`short`、`bytes`；未知类型回退 `float`。

```csharp
using Mrta.BaseIO.Base;

byte[] raw = BinaryOperator.GetBytesFromValue(12.5f, false);
float value = BinaryOperator.ReadDataFromBytes(raw, "float", false);
```

**`LoggingDataType`（枚举，public）**

| 成员 | 数值 | 可见性 | 功能 | 参数 | 返回值 | 异常 |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `Curve` | 0 | public | 一维曲线 | 无 | 枚举 | 无 |
| `Wave` | 1 | public | 二维波形 | 无 | 枚举 | 无 |
| `Array` | 2 | public | 阵列曲线 | 无 | 枚举 | 无 |
| `Table` | 3 | public | 表格数据 | 无 | 枚举 | 无 |
| `Flow` | 4 | public | 流数据 | 无 | 枚举 | 无 |

```csharp
using Mrta.BaseIO.Base;

LoggingDataType type = LoggingDataType.Curve;
```

**`LoggingDataFormat`（枚举，public）**

| 成员 | 数值 | 成员 | 数值 |
| :--- | :--- | :--- | :--- |
| `WIS` | 0 | `LAS` | 1 |
| `None` | 2 | `DLIS` | 3 |
| `XTF` | 4 | `CFF` | 5 |
| `CLS` | 6 | `ADI` | 7 |
| `LDF` | 8 | `TXT` | 9 |
| `DAT` | 10 | `CIFP` | 11 |

```csharp
using Mrta.BaseIO.Base;

LoggingDataFormat format = LoggingDataFormat.WIS;
```

**`LoggingDataFormatExtensions`（静态类，public）**

| 成员 | 签名 | 可见性 | 功能 | 参数 | 返回值 | 异常 |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `GetExtension` | `(this LoggingDataFormat)` | public | 格式转扩展名 | 枚举值 | `string` | 无 |
| `ParseExtension` | `(string)` | public | 扩展名转格式 | 扩展名 | 枚举 | 无 |

```csharp
using Mrta.BaseIO.Base;

string ext = LoggingDataFormat.WIS.GetExtension();
LoggingDataFormat back = LoggingDataFormatExtensions.ParseExtension(ext);
```

## 2.2 Mrta.BaseIO.Tools

### 2.2.1 类列表

| 类名 | 职责 | 公开成员数 |
| :--- | :--- | :--- |
| `CurveUtil` | 基于 `ICurve` 的截取与重采样 | 7 |
| `DepthUnitConverter` | 深度单位换算（统一为米） | 6 |

### 2.2.2 类之间的调用关系

```mermaid
graph LR
    CurveUtil --> ICurve["Mrta.BaseIO.Base.ICurve"]
    CurveUtil --> BaseCurve["Mrta.BaseIO.Base.BaseCurve"]
    BaseCurve --> DUC["DepthUnitConverter"]
```

图 3：Tools 命名空间调用关系图

`CurveUtil` 的公开方法只读取 `ICurve` 的元数据与采样值。`DepthUnitConverter` 不依赖任何 BaseIO 类型；`BaseCurve` 构造函数用它推导 `DepthUnitFactor`，WIS / LAS / DLIS 三个 Operator 用它完成读出换算与写入反算。

### 2.2.3 各类使用说明

**`CurveUtil`（类，public）**

纯内存曲线加工工具，不读写文件。两个私有字段记录最近一次截取的实际起止深度。

| 成员 | 签名 | 可见性 | 功能 | 参数 | 返回值 | 异常 |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `TrueTopdep` | `float` get | public | 实际起始深度 | 无 | `float` | 无 |
| `TrueBotdep` | `float` get | public | 实际终止深度 | 无 | `float` | 无 |
| `GetSegmentValue` | 4 参 | public | 按曲线间距截取 | 曲线等 4 项 | `float[]` | 空引用抛 |
| `GetSegmentValue` | 5 参 | public | 按指定间距截取 | 曲线等 5 项 | `float[]` | 空引用抛 |
| `GetSegmentValueCore` | 7 参静态 | public | 截取核心 | 曲线等 7 项 | `float[]` | 空引用抛 |
| `ReSpacing` | 5 参静态 | public | 线性重采样 | 数组等 5 项 | `float[]` | 无 |
| `GetCurveDes` | `(string)` | public | 曲线含义占位 | 名称 | `string?` | 无 |

截取点数公式为 `(int)(跨度 / 间距 + 1.5)`。深度在插值前截断到 4 位小数。插值越界返回 `-9999`。

```csharp
using Mrta.BaseIO.Base;
using Mrta.BaseIO.Tools;

ICurve curve = new BaseCurve
{
    Name = "GR", TopDepth = 100f, BottomDepth = 101f,
    DepthSpacing = 0.1f, DepthSampleCount = 11,
    Values = new float[11], DataType = LoggingDataType.Curve
};
CurveUtil tool = new CurveUtil();
float[] part = tool.GetSegmentValue(curve, 100f, 100.5f, -9999f);
float realTop = tool.TrueTopdep;
```

**`DepthUnitConverter`（静态类，public）**

深度单位换算工具，位于 `Mrta.BaseIO.Tools`，与 `CurveUtil` 同属工具层；本类不依赖任何 BaseIO 类型，仅依赖 `System.*`。库内深度统一为米：各格式读出时按文件原单位乘系数换算为米并令 `ICurve.DepthUnit = "m"`；写入以米写入并标注 `"m"`。可识别 `m` / `ft` / `in` / `cm` / `mm` / `km` / `yd` 及带数字前缀的复合表达式（如 `0.1 in`）；无法识别的单位按系数 1 处理，不破坏原始数值。换算所得的原单位字符串与系数分别保存到 `ICurve.SourceDepthUnit` 与 `ICurve.DepthUnitFactor`，供溯源与反算使用。

| 成员 | 签名 | 可见性 | 功能 | 参数 | 返回值 | 异常 |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `Meters` | `const string` | public | 规范米单位字符串 `"m"` | 无 | `string` | 无 |
| `Factor` | `(string?)` | public | 返回换算为米的系数 | 单位表达式 | `float` | 无 |
| `ToMeters` | `(float, string?)` | public | 把数值换算为米 | 数值、原单位 | `float` | 无 |
| `FromMeters` | `(float, string?)` | public | 把米反算为目标单位 | 米值、目标单位 | `float` | 无 |
| `IsKnown` | `(string?)` | public | 单位是否可识别 | 单位表达式 | `bool` | 无 |
| `Normalize` | `(string?)` | public | 规范化单位表达式 | 单位表达式 | `string` | 无 |

```csharp
using Mrta.BaseIO.Tools;

float metres = DepthUnitConverter.ToMeters(14757.03f, "ft");   // ≈ 4497.94
float factor = DepthUnitConverter.Factor("0.1 in");            // 0.00254
```

## 2.3 Mrta.BaseIO.Log.Format_WIS

### 2.3.1 类列表

| 类名 | 职责 | 公开成员数 |
| :--- | :--- | :--- |
| `WISOperator` | WIS 文件读写器 | 54 |
| `WisHeader` | 文件头模型 | 10 |
| `WisCurve` | WIS 曲线载体 | 8 |
| `WisDataCurve` | 通道元数据，internal | 14 |
| `WisDataCurveDimention` | 通道维信息，internal | 14 |
| `WisDataObject` | 对象目录项，internal | 11 |
| `OG_RESULT` | 油气结论枚举，internal | 29 |
| `OG_DZLJ_OIL` | 含油级别枚举，internal | 7 |
| `OG_DZLJ_LITH` | 岩性枚举，internal | 55 |

### 2.3.2 类之间的调用关系

```mermaid
graph LR
    WISOperator --> IOperator["ILoggingDataBaseOperator"]
    WISOperator --> WisHeader
    WISOperator --> WisCurve
    WISOperator --> WisDataCurve
    WISOperator --> WisObject["WisDataObject"]
    WisCurve --> BaseCurve["BaseCurve"]
    WisDataCurve --> WisDim["WisDataCurveDimention"]
    WisObject --> WisDataCurve
```

图 4：Format_WIS 命名空间调用关系图

### 2.3.3 各类使用说明

**`WISOperator`（类，public）**

实现 `ILoggingDataBaseOperator`。文件操作密钥为源码常量 `mrtalab2020`，文本读写使用 UTF-8。

| 成员 | 签名 | 可见性 | 功能 | 参数 | 返回值 | 异常 |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `OpenFile` | `(string, string)` | public | 打开并扫描 | 路径与密钥 | 结果对象 | 头校验抛 |
| `OpenFile` | `(Stream, string)` | public | 从流打开 | 流与密钥 | 结果对象 | 头校验抛 |
| `CreateFile` | `(string, string)` | public | 新建文件 | 路径与密钥 | 结果对象 | 无 |
| `CreateFile` | `(Stream, string)` | public | 向流新建 | 流与密钥 | 结果对象 | 无 |
| `CloseFile` | `()` | public | 写回头并关闭 | 无 | `void` | 无 |
| `GetFileName` | `()` | public | 当前文件名 | 无 | `string` | 无 |
| `Dispose` | `()` | public | 释放资源 | 无 | `void` | 无 |

| 成员 | 签名 | 可见性 | 功能 | 参数 | 返回值 | 异常 |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `SetNewWisHeader` | `()` | public | 初始化内存头 | 无 | `void` | 无 |
| `ReadWisHeader` | `()` | public | 读取并校验头 | 无 | `void` | 校验抛 |
| `WriteWisHeader` | `()` | public | 写回文件头 | 无 | `void` | 无 |
| `ReadObjectEntry` | `()` | public | 读对象入口表 | 无 | `void` | 无 |
| `WriteObjectEntry` | `(int)` | public | 写对象入口项 | 对象号 | `void` | 无 |
| `GetObjId` | `(string)` | public | 按名查对象号 | 对象名 | `int` | 无 |
| `DeleteCurve` | `(string)` | public | 逻辑删除曲线 | 曲线名 | `void` | 无 |
| `ReadChannelEntry` | `()` | public | 读通道入口表 | 无 | `void` | 无 |
| `WriteChannelEntry` | `(int)` | public | 写通道入口项 | 对象号 | `void` | 无 |

| 成员 | 签名 | 可见性 | 功能 | 参数 | 返回值 | 异常 |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `LenWisCode` | `(int)` | public | 编码转字节数 | 编码 | `int` | 无 |
| `GetChannelAttr` | 7 个 out | public | 查完整通道元数据 | 名称与 out | `int` | 无 |
| `GetChannelAttr` | 5 个 out | public | 查基本通道元数据 | 名称与 out | `int` | 无 |
| `SetNewOrUpdateChanObjEntry` | 11 参 | public | 建或更新通道 | 元数据 11 项 | `int` | 无 |
| `SetCurveDepthUnit` | 3 参 | public | 修改深度单位 | 名称等单位 | `void` | 无 |
| `ReadChannelValue` | 5 参 | public | 读通道数值 | 对象与范围 | `int` | 无 |
| `ReadChannelBytes` | 5 参 | public | 读通道原始字节 | 对象与范围 | `int` | 无 |
| `WriteChannelValue` | 5 参 | public | 按深度点写值 | 对象与值 | `void` | 越界抛 |
| `WriteChannelValueToDataPointOffset` | 4 参 | public | 按点偏移写值 | 对象与值 | `void` | 越界抛 |
| `WriteChannelBytesToByteOffset` | 4 参 | public | 按字节偏移写值 | 对象与字节 | `void` | 越界抛 |

| 成员 | 签名 | 可见性 | 功能 | 参数 | 返回值 | 异常 |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `GmartWriteFloatWholeCurve` | 10 参 | public | 建通道并写整曲线 | 元数据与值 | `void` | 无 |
| `GmartWriteFloatWholeCurve` | 8 参 | public | 同上，默认时间 | 元数据与值 | `void` | 无 |
| `WriteCurveValue` | 5 参 | public | 写一维曲线值 | 名称等单位值 | 结果对象 | 无 |
| `ReadCurveValue` | `(string)` | public | 读一维曲线值 | 曲线名 | `float[]?` | 无 |
| `ReadCurve` | `(string)` | public | 读一维曲线对象 | 曲线名 | `ICurve?` | 无 |
| `WriteCurve` | `(ICurve)` | public | 写一维曲线对象 | 曲线对象 | 结果对象 | 无 |
| `WriteWaveValue` | 8 参 | public | 写波形值 | 名称等单位值 | 结果对象 | 无 |
| `WriteWaveValue` | 6 参 | public | 写波形值，默认时间 | 名称等单位值 | 结果对象 | 无 |
| `ReadWaveValue` | `(string)` | public | 读波形展平值 | 波形名 | `float[]?` | 无 |
| `ReadWave` | `(string)` | public | 读波形对象 | 波形名 | `IWave?` | 无 |
| `WriteWave` | `(IWave)` | public | 写波形对象 | 波形对象 | 结果对象 | 无 |

| 成员 | 签名 | 可见性 | 功能 | 参数 | 返回值 | 异常 |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `GetCurveNames` | `()` | public | 曲线名列表 | 无 | 列表 | 无 |
| `GetAllCurvesInfo` | `()` | public | 名称与类型映射 | 无 | 字典 | 无 |
| `GetAllCurvesNullValuesDictionary` | `()` | public | 曲线框架字典 | 无 | 字典 | 无 |
| `GetAllCurvesNullValuesList` | `()` | public | 曲线框架列表 | 无 | 列表 | 无 |
| `GetFlowNameList` | `()` | public | Flow 名称列表 | 无 | 列表 | 无 |
| `ReadStream` | 3 参 | public | 读流文本 | 名称与 ref | `int` | 无 |
| `ReadStreamBytes` | 3 参，按名 | public | 读流字节 | 名称与 out | `int` | 无 |
| `ReadStreamBytes` | 3 参，按号 | public | 读流字节 | 编号与 out | `int` | 无 |
| `WriteStream` | 4 参 | public | 写文本流 | 名称与内容 | `int` | 无 |
| `ReadFlow` | `(string)` | public | 读 Flow 文本 | 名称 | `string?` | 无 |
| `WriteFlow` | `(string, string?)` | public | 写 Flow 文本 | 名称与内容 | 结果对象 | 无 |

未实现桩：`ReadArray`、`WriteArray`、`ReadArrayValue`、`WriteArrayValue`、`ReadTable`、`WriteTable`。

```csharp
using Mrta.BaseIO.Base;
using Mrta.BaseIO.Log.Format_WIS;

using ILoggingDataBaseOperator op = new WISOperator();
LoggingDataOperationResult opened = op.OpenFile("demo.wis", "mrtalab2020");
if (opened.IsSuccess)
{
    List<string> names = op.GetCurveNames();
    float[]? values = names.Count > 0 ? op.ReadCurveValue(names[0]) : null;
    op.CloseFile();
}
```

```csharp
using Mrta.BaseIO.Base;
using Mrta.BaseIO.Log.Format_WIS;

using ILoggingDataBaseOperator op = new WISOperator();
LoggingDataOperationResult created = op.CreateFile("new.wis", "mrtalab2020");
if (created.IsSuccess)
{
    float[] values = { 10f, 20f, -9999f };
    LoggingDataOperationResult written = op.WriteCurveValue(
        "GR", "GAPI", values, 100f, 100.2f);
    op.CloseFile();
}
```

**`WisHeader`（类，public）**

| 成员 | 签名 | 可见性 | 功能 | 参数 | 返回值 | 异常 |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `Version` | `char[]` get/set | public | 版本标识 | 无 | `char[]` | 无 |
| `MachineType` | `short` get/set | public | 机器类型 | 无 | `short` | 无 |
| `MaxObjectCount` | `short` get/set | public | 最大对象数 | 无 | `short` | 无 |
| `ObjectCount` | `short` get/set | public | 当前对象数 | 无 | `short` | 无 |
| `BlockLength` | `short` get/set | public | 块长度 | 无 | `short` | 无 |
| `EntryOffset` | `int` get/set | public | 入口表偏移 | 无 | `int` | 无 |
| `DataOffset` | `int` get/set | public | 数据区偏移 | 无 | `int` | 无 |
| `FileSize` | `int` get/set | public | 文件字节数 | 无 | `int` | 无 |
| `CreationTime` | `int` get/set | public | 创建时间戳 | 无 | `int` | 无 |
| `Reserved` | `char[]` get/set | public | 保留字符 | 无 | `char[]` | 无 |

```csharp
using Mrta.BaseIO.Log.Format_WIS;

WisHeader header = new WisHeader();
short block = header.BlockLength;
```

**`WisCurve`（类，public）**

继承 `BaseCurve`，承载 WIS 通道元数据。

| 成员 | 签名 | 可见性 | 功能 | 参数 | 返回值 | 异常 |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `RepCode` | `short` get/set | public | 数据类型码 | 无 | `short` | 无 |
| `CodeLen` | `short` get/set | public | 类型字节长度 | 无 | `short` | 无 |
| `ValueMin` | `float` get/set | public | 通道最小值 | 无 | `float` | 无 |
| `ValueMax` | `float` get/set | public | 通道最大值 | 无 | `float` | 无 |
| `AliasName` | `string` get/set | public | 通道别名 | 无 | `string` | 无 |
| `AliasUnit` | `string` get/set | public | 单位别名 | 无 | `string` | 无 |
| `NumOfDim` | `short` get/set | public | 维数 | 无 | `short` | 无 |
| `IsChannel` | `int` get/set | public | 是否通道对象 | 无 | `int` | 无 |

`DimInfo` 与 `CopyFrom` 为 internal，外部不可调用。

```csharp
using Mrta.BaseIO.Log.Format_WIS;

WisCurve curve = new WisCurve();
curve.Name = "GR";
curve.Unit = "GAPI";
```

**`WisDataCurve`（类，internal）**

| 成员 | 签名 | 可见性 | 功能 | 参数 | 返回值 | 异常 |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `Unit` | `char[]` get/set | public | 通道单位 | 无 | `char[]` | 长度越界抛 |
| `AliasName` | `char[]` get/set | public | 通道别名 | 无 | `char[]` | 无 |
| `AliasUnit` | `char[]` get/set | public | 单位别名 | 无 | `char[]` | 无 |
| `RepCode` | `short` get/set | public | 数据类型码 | 无 | `short` | 无 |
| `CodeLen` | `short` get/set | public | 类型长度 | 无 | `short` | 无 |
| `ValueMin` | `float` get/set | public | 最小值 | 无 | `float` | 无 |
| `ValueMax` | `float` get/set | public | 最大值 | 无 | `float` | 无 |
| `Reserve` | `short` get/set | public | 保留字段 | 无 | `short` | 无 |
| `NumOfDim` | `short` get/set | public | 维数 | 无 | `short` | 无 |
| `DimInfo` | `WisDataCurveDimention[]` get/set | public | 维信息 | 无 | 数组 | 无 |
| `Name` | `string` get/set | public | 对象名称 | 无 | `string` | 无 |
| `IsChannel` | `int` get/set | public | 是否通道 | 无 | `int` | 无 |
| `DepthSampleCount` | `int` get/set | public | 深度点数 | 无 | `int` | 无 |
| `TimeSampleCount` | `int` get/set | public | 时间点数 | 无 | `int` | 无 |

```csharp
// 类型不可在程序集外实例化，示例仅说明成员布局。
// WisDataCurve channel = new WisDataCurve();
// channel.NumOfDim = 2;
```

**`WisDataCurveDimention`（类，internal）**

| 成员 | 签名 | 可见性 | 功能 | 参数 | 返回值 | 异常 |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `Name` | `char[]` get/set | public | 维名称 | 无 | `char[]` | 长度越界抛 |
| `Unit` | `char[]` get/set | public | 维单位 | 无 | `char[]` | 长度越界抛 |
| `AliasName` | `char[]` get/set | public | 维别名 | 无 | `char[]` | 无 |
| `StartValue` | `float` get/set | public | 起始值 | 无 | `float` | 无 |
| `Delta` | `float` get/set | public | 步长 | 无 | `float` | 无 |
| `SampleCount` | `int` get/set | public | 采样点数 | 无 | `int` | 无 |
| `MaxSampleCount` | `int` get/set | public | 最大点数 | 无 | `int` | 无 |
| `ByteSize` | `int` get/set | public | 每点字节数 | 无 | `int` | 无 |
| `RepCode` | `short` get/set | public | 数据类型码 | 无 | `short` | 无 |
| `Reserved` | `short` get/set | public | 保留字段 | 无 | `short` | 无 |
| `StartVal` | `float` get/set | public | 旧名兼容 | 无 | `float` | 无 |
| `Samples` | `int` get/set | public | 旧名兼容 | 无 | `int` | 无 |
| `MaxSamples` | `int` get/set | public | 旧名兼容 | 无 | `int` | 无 |
| `Size` | `int` get/set | public | 旧名兼容 | 无 | `int` | 无 |

```csharp
// 类型不可在程序集外实例化，示例仅说明旧名转发关系。
// WisDataCurveDimention dim = new WisDataCurveDimention();
// dim.StartVal = 100f; // 转发到 StartValue
```

**`WisDataObject`（类，internal）**

| 成员 | 签名 | 可见性 | 功能 | 参数 | 返回值 | 异常 |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `Name` | `char[]` get/set | public | 对象名称 | 无 | `char[]` | 无 |
| `Status` | `int` get/set | public | 对象状态 | 无 | `int` | 无 |
| `Attribute` | `short` get/set | public | 对象类型 | 无 | `short` | 无 |
| `SubAttribute` | `short` get/set | public | 子类型 | 无 | `short` | 无 |
| `Offset` | `int` get/set | public | 数据偏移 | 无 | `int` | 无 |
| `BlockCount` | `int` get/set | public | 占用块数 | 无 | `int` | 无 |
| `CreationTime` | `int` get/set | public | 创建时间 | 无 | `int` | 无 |
| `ModificationTime` | `int` get/set | public | 修改时间 | 无 | `int` | 无 |
| `Reserved` | `char[]` get/set | public | 保留字符 | 无 | `char[]` | 无 |
| `NameText` | `string` get/set | public | 名称文本 | 无 | `string` | 空引用抛 |
| `NameBytes` | `byte[]` get/set | public | 原始名称字节 | 无 | `byte[]` | 无 |

```csharp
// 类型不可在程序集外实例化，示例仅说明状态取值。
// WisDataObject obj = new WisDataObject();
// obj.Status = 0; // 0 表示有效
```

**油气解释枚举（internal）**

| 枚举 | 成员数 | 功能 | 参数 | 返回值 | 异常 |
| :--- | :--- | :--- | :--- | :--- | :--- |
| `OG_RESULT` | 29 | 油气结论显示 | 无 | 枚举 | 无 |
| `OG_DZLJ_OIL` | 7 | 含油级别显示 | 无 | 枚举 | 无 |
| `OG_DZLJ_LITH` | 55 | 岩性显示 | 无 | 枚举 | 无 |

```csharp
// 枚举仅在程序集内使用。
// string text = OG_DZLJ_OIL.油砂.ToString();
```

## 2.4 Mrta.BaseIO.Log.Format_LAS

### 2.4.1 类列表

| 类名 | 职责 | 公开成员数 |
| :--- | :--- | :--- |
| `Las20Operator` | LAS 2.0 文件读写器 | 42 |
| `OpenMode` | 打开模式枚举 | 2 |
| `CommonMethod` | 段扫描与字段解析 | 8 |
| `CurveInfo` | 曲线段与数据段解析 | 17 |
| `VersionInfo` | 版本段解析与生成 | 12 |
| `WellInfo` | 井信息段解析与生成 | 44 |
| `LasCurve` | LAS 曲线载体 | 4 |

### 2.4.2 类之间的调用关系

```mermaid
graph LR
    Las20Operator --> IOperator["ILoggingDataBaseOperator"]
    Las20Operator --> VersionInfo
    Las20Operator --> WellInfo
    Las20Operator --> CurveInfo
    Las20Operator --> LasCurve
    LasCurve --> BaseCurve["BaseCurve"]
    CurveInfo --> CommonMethod
    VersionInfo --> CommonMethod
    WellInfo --> CommonMethod
```

图 5：Format_LAS 命名空间调用关系图

### 2.4.3 各类使用说明

**`Las20Operator`（类，public）**

实现 `ILoggingDataBaseOperator`。文件操作密钥为源码常量 `mrtalab2020`。写路径由 `VersionInfo`、`WellInfo`、`CurveInfo`、`LasCurve` 生成文本，输出为 UTF-8 无 BOM、4 位小数。

| 成员 | 签名 | 可见性 | 功能 | 参数 | 返回值 | 异常 |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `Las20Operator()` | `()` | public | 默认构造 | 无 | 实例 | 无 |
| `Las20Operator(...)` | `(string, OpenMode)` | public | 按模式构造 | 路径与模式 | 实例 | 无 |
| `OpenFile` | `(string, string)` | public | 打开文件 | 路径与密钥 | 结果对象 | 无 |
| `OpenFile` | `(Stream, string)` | public | 流打开 | 流与密钥 | 结果对象 | 无 |
| `CreateFile` | `(string, string)` | public | 创建文件 | 路径与密钥 | 结果对象 | 无 |
| `CreateFile` | `(Stream, string)` | public | 流创建 | 流与密钥 | 结果对象 | 无 |
| `CloseFile` | `()` | public | 关闭文件 | 无 | `void` | 无 |
| `Dispose` | `()` | public | 释放资源 | 无 | `void` | 无 |

| 成员 | 签名 | 可见性 | 功能 | 参数 | 返回值 | 异常 |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `ReadCurve` | `(string)` | public | 读曲线对象 | 曲线名 | `ICurve?` | 无 |
| `ReadCurveValue` | `(string)` | public | 读曲线值 | 曲线名 | `float[]?` | 无 |
| `WriteCurve` | `(ICurve)` | public | 写曲线对象 | 曲线对象 | 结果对象 | 无 |
| `WriteCurveValue` | 5 参 | public | 写曲线值 | 名称等单位值 | 结果对象 | 无 |
| `GetCurveNames` | `()` | public | 曲线名列表 | 无 | 列表 | 无 |
| `GetAllCurvesInfo` | `()` | public | 名称与类型映射 | 无 | 字典 | 无 |
| `GetCurveDes` | `(int)` | public | 按序号取描述 | 序号 | `string` | 无 |
| `GetCurveDes` | `(string)` | public | 按名称取描述 | 曲线名 | `string` | 无 |
| `GetCurvsName` | `()` | public | 旧名取曲线名 | 无 | 列表 | 无 |
| `GetALLCurvesInfo` | `()` | public | 旧名取类型映射 | 无 | 字典 | 无 |
| `GetFileName` | `()` | public | 当前文件名 | 无 | `string` | 无 |

| 成员 | 签名 | 可见性 | 功能 | 参数 | 返回值 | 异常 |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `SetWellSection` | 15 参 | public | 设置井信息模型 | 井信息 15 项 | `void` | 无 |
| `AddOneCurve` | 3 参 | public | 添加曲线到写模型 | 名称单位值 | `void` | 无 |
| `SaveLas20` | `()` | public | 写出 LAS 文件 | 无 | `void` | 无 |
| `GetALLCurvesNullValuesDic` | `()` | public | 旧名框架字典 | 无 | 字典 | 未实现抛 |
| `ReadStream` | `(string)` | public | 读流 | 名称 | `string` | 未实现抛 |
| `WriteStream` | `(string, string)` | public | 写流 | 名称与内容 | `bool` | 未实现抛 |
| `GetStreamNameList` | `()` | public | 流名称列表 | 无 | 列表 | 未实现抛 |
| `GetOtherInformation` | `()` | public | 其他信息 | 无 | `void` | 未实现抛 |
| `ReadWave` | `(string)` | public | 读波形 | 波形名 | `IWave?` | 未实现抛 |
| `WriteWave` | `(IWave)` | public | 写波形 | 波形对象 | 结果对象 | 未实现抛 |
| `ReadArray` | `(string)` | public | 读阵列 | 阵列名 | `IArray?` | 未实现抛 |
| `WriteArray` | `(IArray)` | public | 写阵列 | 阵列对象 | 结果对象 | 未实现抛 |
| `ReadTable` | `(string)` | public | 读表格 | 表名 | `ITable?` | 未实现抛 |
| `WriteTable` | `(ITable)` | public | 写表格 | 表格对象 | 结果对象 | 未实现抛 |

未实现方法统一抛 `NotImplementedException`，消息为 `LAS 2.0 不支持此操作。`。

```csharp
using Mrta.BaseIO.Base;
using Mrta.BaseIO.Log.Format_LAS;

using ILoggingDataBaseOperator op = new Las20Operator();
LoggingDataOperationResult opened = op.OpenFile("demo.las", "mrtalab2020");
if (opened.IsSuccess)
{
    List<string> names = op.GetCurveNames();
    ICurve? curve = names.Count > 0 ? op.ReadCurve(names[0]) : null;
    Las20Operator las = (Las20Operator)op;
    string description = names.Count > 0 ? las.GetCurveDes(names[0]) : string.Empty;
    op.CloseFile();
}
```

```csharp
using Mrta.BaseIO.Log.Format_LAS;

Las20Operator op = new Las20Operator();
LoggingDataOperationResult created = op.CreateFile("new.las", "mrtalab2020");
if (created.IsSuccess)
{
    op.SetWellSection("M", 100f, 100.2f, 0.1f, -9999f,
        "WELL", "FIELD", System.DateTime.Now, 0f, 0f,
        "", "", "", "", "");
    op.AddOneCurve("DEPT", "M", new[] { 100f, 100.1f, 100.2f });
    op.AddOneCurve("GR", "GAPI", new[] { 10f, 20f, -9999f });
    op.SaveLas20();
    op.CloseFile();
}
```

**`OpenMode`（枚举，public）**

| 成员 | 数值 | 可见性 | 功能 | 参数 | 返回值 | 异常 |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `Create` | 1 | public | 创建模式 | 无 | 枚举 | 无 |
| `Open` | 2 | public | 打开模式 | 无 | 枚举 | 无 |

```csharp
using Mrta.BaseIO.Log.Format_LAS;

OpenMode mode = OpenMode.Open;
```

**`CommonMethod`（静态类，public）**

| 成员 | 签名 | 可见性 | 功能 | 参数 | 返回值 | 异常 |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `Sign` | `const char` | public | 段头标识 | 无 | `char` | 无 |
| `SkipSign` | `const char` | public | 注释标识 | 无 | `char` | 无 |
| `GetLasInformation` | 4 参 | public | 读取段内有效行 | 路径与标识 | 列表 | 无 |
| `GetValueString` | `(string)` | public | 取冒号前数值 | 原始行 | `string` | 无 |
| `GetValueString` | 3 参 | public | 按助记符取值 | 行与索引 | `string` | 无 |
| `ParseFloat` | `(string?)` | public | 安全解析浮点 | 文本 | `float?` | 无 |
| `BuildMnemonicIndex` | `(List<string>)` | public | 建助记符索引 | 行列表 | 字典 | 无 |
| `ApplyString` | 4 参 | public | 非空则赋值 | 行与 setter | `void` | 无 |

```csharp
using Mrta.BaseIO.Log.Format_LAS;

List<string> lines = CommonMethod.GetLasInformation(
    "demo.las", "~V", CommonMethod.SkipSign, CommonMethod.Sign);
Dictionary<string, int> index = CommonMethod.BuildMnemonicIndex(lines);
string version = CommonMethod.GetValueString(lines, index, "VERS");
float? number = CommonMethod.ParseFloat("12.5");
```

**`CurveInfo`（类，public）**

| 成员 | 签名 | 可见性 | 功能 | 参数 | 返回值 | 异常 |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `CurveInfo()` | `()` | public | 空构造 | 无 | 实例 | 无 |
| `CurveInfo(...)` | 3 参 | public | 解析文件 | 路径等 3 项 | 实例 | 路径非法抛 |
| `DataDic` | 字典 get | public | 名称到值数组 | 无 | 字典 | 无 |
| `CurveName` | 列表 get | public | 曲线名 | 无 | 列表 | 无 |
| `CurveUnit` | 列表 get | public | 曲线单位 | 无 | 列表 | 无 |
| `CurveDes` | 列表 get | public | 曲线描述 | 无 | 列表 | 无 |
| `CurveInfoSign` | `string` get | public | 曲线段标识 | 无 | `string` | 无 |
| `ValueSign` | `string` get | public | 数据段标识 | 无 | `string` | 无 |
| `CurveInfoHeader` | `string` get | public | 段标题模板 | 无 | `string` | 无 |
| `TemLine1` | `string` get | public | 表头模板 1 | 无 | `string` | 无 |
| `TemLine2` | `string` get | public | 表头模板 2 | 无 | `string` | 无 |
| `AddCurveInfo` | 3 参 | public | 添加曲线信息 | 名称等单位 | `bool` | 无 |
| `DeleteCurveInfo` | `(string)` | public | 删除曲线信息 | 名称 | `bool` | 无 |
| `GetCurveInfo` | `()` | public | 生成曲线段文本 | 无 | `string` | 无 |
| `ReadValue` | `()` | public | 解析数据段 | 无 | `bool` | 无 |
| `GetDataValueInfo` | `()` | public | 生成数据段文本 | 无 | `string` | 无 |
| `GetCurveValue` | `(string)` | public | 取曲线数值 | 曲线名 | `float[]?` | 无 |

公开属性均为只读 getter，setter 为 internal。`IsWrap` 为 internal 属性。

```csharp
using Mrta.BaseIO.Log.Format_LAS;

CurveInfo curves = new CurveInfo();
curves.AddCurveInfo("GR", "GAPI", "自然伽马");
curves.DataDic["GR"] = new[] { 10f, -9999f };
string text = curves.GetCurveInfo() + curves.GetDataValueInfo();
```

**`VersionInfo`（类，public）**

| 成员 | 签名 | 可见性 | 功能 | 参数 | 返回值 | 异常 |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `VersionInfo()` | `()` | public | 默认构造 | 无 | 实例 | 无 |
| `VersionInfo(string)` | `(string)` | public | 解析文件版本段 | 路径 | 实例 | 无 |
| `VersionSign` | `string` get | public | 版本段标识 | 无 | `string` | 无 |
| `VersionHeader` | `string` get | public | 版本段标题 | 无 | `string` | 无 |
| `TemVerNum` | `string` get | public | 版本行模板 | 无 | `string` | 无 |
| `Version` | `string` get | public | 版本号 | 无 | `string` | 无 |
| `TemIsWrap` | `string` get | public | 非换行模板 | 无 | `string` | 无 |
| `TemIsWrapMulti` | `string` get | public | 换行模板 | 无 | `string` | 无 |
| `IsWrap` | `bool` get | public | 是否换行模式 | 无 | `bool` | 无 |
| `DLM` | `string` get | public | 分隔符名称 | 无 | `string` | 无 |
| `SplitChars` | `string` get | public | 分隔符字符 | 无 | `string` | 无 |
| `GetVersion` | `()` | public | 生成版本段文本 | 无 | `string` | 无 |

属性 setter 为 internal。非 2.0 版本在解析构造中抛 `NotSupportedException`。

```csharp
using Mrta.BaseIO.Log.Format_LAS;

VersionInfo version = new VersionInfo("demo.las");
bool wrap = version.IsWrap;
string text = version.GetVersion();
```

**`WellInfo`（类，public）**

井信息段的模型。公开属性均为只读 getter，setter 为 internal。

| 成员 | 签名 | 可见性 | 功能 | 参数 | 返回值 | 异常 |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `WellInfo()` | `()` | public | 默认构造 | 无 | 实例 | 无 |
| `WellInfo(string)` | `(string)` | public | 解析井信息段 | 路径 | 实例 | 无 |
| `WellSign` | `string` get | public | 井段标识 | 无 | `string` | 无 |
| `TemWellHeader` | `string` get | public | 井段标题 | 无 | `string` | 无 |
| `TemLine1` | `string` get | public | 表头模板 1 | 无 | `string` | 无 |
| `TemLine2` | `string` get | public | 表头模板 2 | 无 | `string` | 无 |
| `Strt` | `float` get | public | 起始深度 | 无 | `float` | 无 |
| `Stop` | `float` get | public | 终止深度 | 无 | `float` | 无 |
| `Step` | `float` get | public | 采样间距 | 无 | `float` | 无 |
| `DepthUnit` | `string` get | public | 深度单位 | 无 | `string` | 无 |
| `Null` | `float` get | public | 空值标记 | 无 | `float` | 无 |
| `Well` | `string` get | public | 井名 | 无 | `string` | 无 |
| `Loc` | `string` get | public | 位置 | 无 | `string` | 无 |
| `Fld` | `string` get | public | 油田 | 无 | `string` | 无 |
| `Prov` | `string` get | public | 省份 | 无 | `string` | 无 |
| `Comp` | `string` get | public | 公司 | 无 | `string` | 无 |
| `Srvc` | `string` get | public | 服务公司 | 无 | `string` | 无 |
| `Date` | `string` get | public | 测井日期 | 无 | `string` | 无 |
| `Uwi` | `string` get | public | 唯一井号 | 无 | `string` | 无 |
| `Catename` | `string` get | public | 类别名 | 无 | `string` | 无 |
| `Area` | `string` get | public | 地区 | 无 | `string` | 无 |
| `Mudden` | `float` get | public | 泥浆密度 | 无 | `float` | 无 |
| `Mudres` | `float` get | public | 泥浆电阻率 | 无 | `float` | 无 |
| `Ctry` | `string` get | public | 国家 | 无 | `string` | 无 |
| `Cnty` | `string` get | public | 县 | 无 | `string` | 无 |
| `TemStrt` 等 18 项 | `string` get | public | 各行模板 | 无 | `string` | 无 |
| `GetWellInfo` | `()` | public | 生成井信息段 | 无 | `string` | 无 |

`TemStrt`、`TemStop`、`TemStep`、`TemNull`、`TemWell`、`TemLoc`、`TemFld`、`TemProv`、`TemComp`、`TemSrvc`、`TemDate`、`TemUwi`、`TemCatename`、`TemArea`、`TemMudden`、`TemMudres`、`TemCtry`、`TemCnty` 均为输出行模板。

```csharp
using Mrta.BaseIO.Log.Format_LAS;

WellInfo well = new WellInfo("demo.las");
float start = well.Strt;
float step = well.Step;
string text = well.GetWellInfo();
```

**`LasCurve`（类，public）**

继承 `BaseCurve`，增加 LAS 曲线元数据。

| 成员 | 签名 | 可见性 | 功能 | 参数 | 返回值 | 异常 |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `LasCurve()` | `()` | public | 默认构造 | 无 | 实例 | 无 |
| `LasCurve(...)` | 10 参 | public | 带元数据构造 | 元数据与值 | 实例 | 无 |
| `Description` | `string` get | public | 曲线描述 | 无 | `string` | 无 |
| `ApiCode` | `string` get | public | API 编码 | 无 | `string` | 无 |

`CopyFrom` 为 internal。`ApiCode` 当前解析路径未赋值，默认空串。

```csharp
using Mrta.BaseIO.Log.Format_LAS;

LasCurve curve = new LasCurve();
curve.Name = "GR";
curve.Unit = "GAPI";
```

## 2.5 Mrta.BaseIO.Log.Format_DLIS

本命名空间实现 RP66 V1 版 DLIS（Digital Log Interchange Standard）逻辑文件的读取与写出，覆盖存储单元标签（SUL）、可见记录（VR）、逻辑记录段头（LRSH）、显式格式化逻辑记录（EFLR）与帧数据逻辑记录（IFLR / FFLR）。文件内以对象名（OBNAME）标识 SET 与 OBJECT，以 Template 描述属性列；曲线维度来自 CHANNEL 对象的 `DIMENSION`，深度来自 FRAME 的首个索引通道。所有多字节数值按 RP66 规定使用大端字节序。

### 2.5.1 类列表

| 类名 | 职责 | 公开成员数 |
| :--- | :--- | :--- |
| `DLISOperator` | DLIS 读写器，实现 `ILoggingDataBaseOperator` | 29 |
| `DlisCurve` | 曲线模型，继承 `BaseCurve` | 6 |
| `DlisTable` | 列式数值表，实现 `ITable` | 4 |
| `DlisChannelInfo` | CHANNEL 对象元数据与采样值 | 12 |
| `DlisFrameInfo` | FRAME 对象、通道顺序与深度轴元数据 | 14 |
| `DlisRepresentationCode` | RP66 v1 Appendix B 的 27 种表示码 | 27 |
| `DlisObjectName` | OBNAME：来源号 / 拷贝号 / 标识符 | 6 |
| `DlisAttribute` | EFLR 属性：标签 / 表示码 / 值列表 | 5 |
| `DlisEflrObject` | SET 中的 OBJECT：对象名 + 属性集合 | 6 |
| `DlisCodec` | UVARI / IDENT / ASCII / OBNAME 与原子值编解码 | 29 |
| `DlisStorageUnitLabel` | 80 字节 SUL | 8 |
| `DlisLogicalRecord` | 单条逻辑记录（类型 / 属性 / 体） | 9 |
| `DlisLogicalRecords` | VR 封装、多段拼接、EFLR 解析与生成 | 11 |
| `TemplateEntry` | private 嵌套类，EFLR Template 的一列 | 5 |

成员数按源码中的声明数统计（含重载与枚举值），与 2.1～2.4 各章口径一致。`TemplateEntry` 是 `DlisLogicalRecords` 内的 private 嵌套类，仅在解析标准 EFLR 时使用。

### 2.5.2 类之间的调用关系

```mermaid
graph LR
    Op["DLISOperator"] --> LR["DlisLogicalRecords"]
    Op --> Curve["DlisCurve"]
    Op --> Chan["DlisChannelInfo"]
    Op --> Frame["DlisFrameInfo"]
    Op --> Table["DlisTable"]
    Op --> Codec["DlisCodec"]
    Op --> Operator["Mrta.BaseIO.Base.ILoggingDataBaseOperator"]
    Op --> DUC["Mrta.BaseIO.Tools.DepthUnitConverter"]
    Curve --> BaseCurve["Mrta.BaseIO.Base.BaseCurve"]
    Table --> ITable["Mrta.BaseIO.Base.ITable"]
    LR --> SUL["DlisStorageUnitLabel"]
    LR --> Rec["DlisLogicalRecord"]
    LR --> Obj["DlisEflrObject"]
    LR --> Tpl["TemplateEntry"]
    Obj --> Attr["DlisAttribute"]
    Obj --> Name["DlisObjectName"]
    Attr --> RepCode["DlisRepresentationCode"]
    Codec --> RepCode
    Codec --> Name
```

图：Format_DLIS 命名空间类型关系图

`DlisCodec` 是纯静态编解码层，不依赖任何 Operator 状态；`DlisChannelInfo` 与 `DlisFrameInfo` 同处 `DlisChannelInfo.cs`，分别对应 CHANNEL 与 FRAME 两类 EFLR 对象。

### 2.5.3 各类使用说明

**`DLISOperator`（类，public）**

DLIS 文件读写总类。打开时按 SUL → VR → LRSH → EFLR / FFLR 顺序把逻辑记录读入内存，按 SET 类型分发到 `ParseChannel`、`ParseFrame` 等解析器；写出时按「一曲线一 FRAME」组织 EFLR 与 FFLR，由 `CloseFile` 统一落盘。

| 成员 | 签名 | 可见性 | 功能 | 参数 | 返回值 | 异常 |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `OpenFile` | `(string, string)` | public | 打开 DLIS 文件并扫描 SUL / EFLR / FFLR | 路径、访问口令 | `LoggingDataOperationResult` | 无 |
| `OpenFile` | `(Stream, string)` | public | 从已打开的流读取；调用方负责关闭流 | 流、访问口令 | `LoggingDataOperationResult` | 无 |
| `CreateFile` | `(string, string)` | public | 新建文件并写初始 SUL 与 FILE-HEADER | 路径、访问口令 | `LoggingDataOperationResult` | 无 |
| `CreateFile` | `(Stream, string)` | public | 向已打开的流写初始内容 | 流、访问口令 | `LoggingDataOperationResult` | 无 |
| `CloseFile` | `()` | public | 关闭文件；创建模式下先把内存模型写回 | 无 | `void` | 无 |
| `Dispose` | `()` | public | 释放持有的流 | 无 | `void` | 无 |
| `GetFileName` | `()` | public | 当前文件路径 | 无 | `string` | 无 |
| `AutoFlush` | `bool` get/set | public | 每次写入是否立即全量落盘，默认 `true` | 无 | `bool` | 无 |
| `ReadCurve` | `(string)` | public | 读一维曲线（含元数据与溯源字段） | 曲线名 | `ICurve?` | 无 |
| `ReadCurveValue` | `(string)` | public | 只读采样值 | 曲线名 | `float[]?` | 无 |
| `ReadWave` | `(string)` | public | 读二维波形 | 曲线名 | `IWave?` | 无 |
| `ReadWaveValue` | `(string)` | public | 读波形展平值 | 曲线名 | `float[]?` | 无 |
| `ReadArray` | `(string)` | public | 读阵列曲线 | 曲线名 | `IArray?` | 无 |
| `ReadArrayValue` | `(string)` | public | 读阵列展平值 | 曲线名 | `float[]?` | 无 |
| `ReadTable` | `(string)` | public | 读参数表（由内部 Flow 元数据聚合） | 表名 | `ITable?` | 无 |
| `WriteCurve` | `(ICurve)` | public | 写一维曲线 | 曲线 | `LoggingDataOperationResult` | 无 |
| `WriteCurveValue` | 6 参 | public | 按名称 / 单位 / 值 / 起止深度写曲线 | 名称等 6 项 | `LoggingDataOperationResult` | 无 |
| `WriteWave` | `(IWave)` | public | 写二维波形 | 波形 | `LoggingDataOperationResult` | 无 |
| `WriteWaveValue` | 7 参 | public | 按展平值与时间采样数写波形 | 名称等 7 项 | `LoggingDataOperationResult` | 无 |
| `WriteArray` | `(IArray)` | public | 写阵列曲线 | 阵列 | `LoggingDataOperationResult` | 无 |
| `WriteArrayValue` | 8 参 | public | 按展平值写阵列 | 名称等 8 项 | `LoggingDataOperationResult` | 无 |
| `WriteTable` | `(ITable)` | public | 写参数表（转为内部 Flow 元数据） | 表 | `LoggingDataOperationResult` | 无 |
| `GetCurveNames` | `()` | public | 全部曲线名 | 无 | `List<string>` | 无 |
| `GetAllCurvesInfo` | `()` | public | 曲线名 → 类型映射 | 无 | `Dictionary<string, LoggingDataType>` | 无 |
| `GetAllCurvesNullValuesDictionary` | `()` | public | 不含采样值的曲线框架字典 | 无 | `Dictionary<string, BaseCurve>` | 无 |
| `GetAllCurvesNullValuesList` | `()` | public | 不含采样值的曲线框架列表 | 无 | `List<BaseCurve>` | 无 |
| `ReadFlow` | `(string)` | public | 读命名字符串流 | 流名 | `string?` | 无 |
| `WriteFlow` | `(string, string?)` | public | 写命名字符串流 | 流名、内容 | `LoggingDataOperationResult` | 无 |
| `GetFlowNameList` | `()` | public | 全部流名 | 无 | `List<string>` | 无 |
| `IndexChannelPlaceholder` | `const string` | private | 索引占位通道名 `__DLIS_INDEX__` | 无 | `string` | 无 |

调用规则：

- 批量写入大量曲线前须把 `AutoFlush` 设为 `false`，否则每次 `Write*` 都会全量重写文件（O(n²)）；写完后调用 `CloseFile()` 一次性落盘。
- 写出端按标准 RP66 v1 编码：CHANNEL / FRAME 各合并进一条 EFLR（记录类型 `3` = CHANNL、`4` = FRAME），IFLR 采用 OBNAME 引用 + UVARI 帧号 + 按帧通道顺序的采样值，帧号从 1 逐帧递增；SUL 最大记录长度声明为 `8192`。
- 写出的 FRAME 以「深度曲线」作为索引通道：若群组内存在采样值即深度序列的曲线（如 `TDEP`），直接用其名作索引；否则合成 `__DLIS_INDEX__` 占位通道承载深度单位，解析时过滤该占位通道。
- 读取端把不同 FRAME 中的同名曲线作为独立通道读入，并对重复出现的名称追加所属帧号后缀（`NAME`、`NAME_<帧号>`），保证对外接口（`GetCurveNames` / `ReadCurve` / `GetAllCurvesInfo`）返回唯一名，上层互转与 WIS 写出不会重名冲突。
- 读取端对采样值统一做空值规范化：外部文件常见的 `-999.25`（RP66 / LAS 标准空值）与 `≤ -9999` 均映射为库空值 `-9999.9`，避免下游绘图 / 统计把极端负值当有效数据。
- 同名 CHANNEL 对象按属性级合并：带 `DIMENSION` 的标准对象优先，厂商扩展 SET 只补齐空字段；`DIMENSION` 乘积为每个深度点的数值个数。
- 深度读出统一换算为米，`DepthUnit = "m"`，并用 `SourceDepthUnit` / `DepthUnitFactor` 保留原始单位信息；写入以米写入并标注 `"m"`。

```csharp
using Mrta.BaseIO.Base;
using Mrta.BaseIO.Log.Format_DLIS;

using ILoggingDataBaseOperator op = new DLISOperator();
if (op.OpenFile("sample.dlis", "mrtalab2020").IsSuccess)
{
    Dictionary<string, LoggingDataType> all = op.GetAllCurvesInfo();
    float[]? gr = op.ReadCurveValue("GR");
    IWave? echo = op.ReadWave("ECHO_AMP_R");
    op.CloseFile();
}
```

**`DlisCurve`（类，public）**

继承 `BaseCurve`，承载 CHANNEL 对象的助记符、描述、维度与所属 FRAME 信息。`CopyFrom` 为 internal，由 `DLISOperator` 在读出时调用。

| 成员 | 签名 | 可见性 | 功能 | 参数 | 返回值 | 异常 |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `DlisCurve()` | `()` | public | 默认构造 | 无 | 实例 | 无 |
| `DlisCurve(...)` | 7 参 | public | 带元数据构造 | 名称等 7 项 | 实例 | 无 |
| `Description` | `string` get/set | public | 通道描述（LONG-NAME） | 无 | `string` | 无 |
| `FrameName` | `string` get/set | public | 所属 FRAME 名 | 无 | `string` | 无 |
| `FrameNumber` | `int` get/set | public | 所属 FRAME 号 | 无 | `int` | 无 |
| `Dimensions` | `int[]` get/set | public | 各维元素个数 | 无 | `int[]` | 无 |
| `CopyFrom` | `(DlisFrameInfo, DlisChannelInfo, float[])` | internal | 由帧 / 通道元数据填充曲线 | 3 项 | `void` | 无 |

波形与阵列的 `DepthSampleCount = Values.Length / SampleValueCount`，不是 `Values.Length`；一维曲线两者相等。

**`DlisTable`（类，public）**

实现 `ITable` 的列式数值表，用于参数表读写。

| 成员 | 签名 | 可见性 | 功能 | 参数 | 返回值 | 异常 |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `Name` | `string` get/set | public | 表名 | 无 | `string` | 无 |
| `ColumnNames` | `IList<string>` get | public | 列名 | 无 | 列表 | 无 |
| `Columns` | `IList<float[]>` get | public | 各列数值 | 无 | 列表 | 无 |
| `AddColumn` | `(string, float[])` | public | 追加一列 | 列名、数值 | `void` | 无 |

表数据在 DLIS 文件内以内部 Flow 元数据按表名聚合，不占用 CHANNEL / FRAME 结构。

**`DlisChannelInfo`（类，public）**

CHANNEL 对象元数据与采样值。`SampleValueCount` 为 `Dimensions` 各维乘积，决定该通道每个深度点存几个数值。

| 成员 | 签名 | 可见性 | 功能 | 参数 | 返回值 | 异常 |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `Identifier` | `string` get/set | public | 通道助记符 | 无 | `string` | 无 |
| `Unit` | `string` get/set | public | 单位（UNITS） | 无 | `string` | 无 |
| `Description` | `string` get/set | public | 描述（LONG-NAME） | 无 | `string` | 无 |
| `Origin` | `int` get/set | public | OBNAME 来源号 | 无 | `int` | 无 |
| `CopyNumber` | `int` get/set | public | OBNAME 拷贝号 | 无 | `int` | 无 |
| `Dimensions` | `int[]` get/set | public | 维度数组（DIMENSION） | 无 | `int[]` | 无 |
| `DataType` | `LoggingDataType` get/set | public | 曲线 / 波形 / 阵列 | 无 | 枚举 | 无 |
| `RepCode` | `int` get/set | public | 表示码 | 无 | `int` | 无 |
| `Values` | `IList<float>` get | public | 展平采样值 | 无 | 列表 | 无 |
| `DepthValues` | `IList<float>` get | public | 索引通道采样值 | 无 | 列表 | 无 |
| `SampleValueCount` | `int` get | public | 每深度点数值个数 | 无 | `int` | 无 |
| `DepthSampleCount` | `int` get | public | 深度点数 | 无 | `int` | 无 |

**`DlisFrameInfo`（类，public）**

FRAME 对象与深度轴元数据，与 `DlisChannelInfo` 同文件定义。

| 成员 | 签名 | 可见性 | 功能 | 参数 | 返回值 | 异常 |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `Identifier` | `string` get/set | public | FRAME 名 | 无 | `string` | 无 |
| `Number` | `int` get/set | public | 帧号 | 无 | `int` | 无 |
| `IndexType` | `string` get/set | public | 索引类型（INDEX-TYPE） | 无 | `string` | 无 |
| `Direction` | `string` get/set | public | 深度方向（DIRECTION） | 无 | `string` | 无 |
| `Spacing` | `float` get/set | public | 文件原始间距（绝对值） | 无 | `float` | 无 |
| `DepthSpacing` | `float` get/set | public | 换算为米后的间距 | 无 | `float` | 无 |
| `TopDepth` | `float` get/set | public | 起始深度（米） | 无 | `float` | 无 |
| `BottomDepth` | `float` get/set | public | 终止深度（米） | 无 | `float` | 无 |
| `DepthUnit` | `string` get/set | public | 库内深度单位，恒为 `"m"` | 无 | `string` | 无 |
| `SourceDepthUnit` | `string` get/set | public | 文件原始深度单位 | 无 | `string` | 无 |
| `DepthUnitFactor` | `float` get/set | public | 原始单位到米的系数 | 无 | `float` | 无 |
| `ChannelNames` | `IList<string>` get | public | 通道顺序（首个为索引通道） | 无 | 列表 | 无 |
| `ChannelRefs` | `IList<DlisObjectName>` get | public | 与 `ChannelNames` 对齐的完整 OBNAME 引用，用于区分不同 FRAME 的同名通道 | 无 | 列表 | 无 |
| `DepthValues` | `IList<float>` get | public | 索引通道采样值 | 无 | 列表 | 无 |

**`DlisRepresentationCode`（枚举，public）**

RP66 v1 Appendix B 定义的 27 种原子数据类型编码。

| 成员 | 数值 | 可见性 | 功能 | 参数 | 返回值 | 异常 |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `FSHORT` / `FSINGL` / `FSING1` / `FSING2` / `ISINGL` / `VSINGL` | 1～6 | public | 单精度类浮点与整数 | 无 | 枚举值 | 无 |
| `FDOUBL` / `FDOUB1` / `FDOUB2` / `CSINGL` / `CDOUBL` | 7～11 | public | 双精度与复数 | 无 | 枚举值 | 无 |
| `SSHORT` / `SNORM` / `SLONG` / `USHORT` / `UNORM` / `ULONG` / `UVARI` | 12～18 | public | 有符号 / 无符号整数与变长无符号数 | 无 | 枚举值 | 无 |
| `IDENT` / `ASCII` / `DTIME` / `ORIGIN` / `OBNAME` / `OBJREF` / `ATTREF` / `STATUS` / `UNITS` | 19～27 | public | 字符串、时间、对象引用与单位 | 无 | 枚举值 | 无 |

`FSINGL` / `FDOUBL` 按大端读写；`UVARI` 由 `DlisCodec.ReadUVARI` 按高位判别 1 / 2 / 4 字节长度。

**`DlisObjectName`（类，public）**

OBNAME 三元组，唯一标识逻辑文件内一个对象。

| 成员 | 签名 | 可见性 | 功能 | 参数 | 返回值 | 异常 |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `DlisObjectName()` | `()` | public | 默认构造 | 无 | 实例 | 无 |
| `DlisObjectName(...)` | 3 参 | public | 指定来源号 / 拷贝号 / 标识符 | 3 项 | 实例 | 无 |
| `Origin` | `int` get/set | public | 来源号 | 无 | `int` | 无 |
| `CopyNumber` | `int` get/set | public | 拷贝号 | 无 | `int` | 无 |
| `Identifier` | `string` get/set | public | 标识符 | 无 | `string` | 无 |
| `ToString` | `()` | public | 可读表示 | 无 | `string` | 无 |

**`DlisAttribute`（类，public）**

EFLR 属性：标签、表示码与值列表。

| 成员 | 签名 | 可见性 | 功能 | 参数 | 返回值 | 异常 |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `Label` | `string` get/set | public | 属性标签 | 无 | `string` | 无 |
| `Code` | `DlisRepresentationCode` get/set | public | 值的表示码 | 无 | 枚举 | 无 |
| `Values` | `IList<object>` get | public | 值列表 | 无 | 列表 | 无 |
| `Text` | `string` get | public | 首个值的文本形式 | 无 | `string` | 无 |
| `Number` | `float` get | public | 首个值的数值形式 | 无 | `float` | 无 |

**`DlisEflrObject`（类，public）**

SET 中的一个 OBJECT：对象名与属性集合。

| 成员 | 签名 | 可见性 | 功能 | 参数 | 返回值 | 异常 |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `Name` | `DlisObjectName` get/set | public | 对象名 | 无 | `DlisObjectName` | 无 |
| `SetName` | `string` get/set | public | 所属 SET 名 | 无 | `string` | 无 |
| `Attributes` | `IList<DlisAttribute>` get | public | 属性集合 | 无 | 列表 | 无 |
| `Find` | `(string)` | public | 按标签查找属性，不区分大小写 | 标签 | `DlisAttribute?` | 无 |
| `GetText` | `(string)` | public | 取属性文本值 | 标签 | `string` | 无 |
| `GetNumber` | `(string)` | public | 取属性数值 | 标签 | `float` | 无 |

**`DlisCodec`（静态类，public）**

RP66 二进制编解码工具，全部为 `public static`，不持有状态。空值常量为 `-9999.9f` / `-9999`，与实验室测井数据空值约定一致。

| 成员 | 签名 | 可见性 | 功能 | 参数 | 返回值 | 异常 |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `NullValue` | `const float` | public | 浮点空值 `-9999.9f` | 无 | `float` | 无 |
| `NullIntValue` | `const int` | public | 整数空值 `-9999` | 无 | `int` | 无 |
| `ReadUVARI` / `WriteUVARI` | `(Stream, int)` | public | 变长无符号数读写 | 流、数值 | `int` / `void` | 无 |
| `ReadByte` | `(Stream)` | public | 读单字节 | 流 | `int` | 无 |
| `ReadIdent` / `WriteIdent` | `(Stream, string)` | public | IDENT 读写 | 流、文本 | `string` / `void` | 无 |
| `ReadUnits` / `WriteUnits` | `(Stream, string)` | public | UNITS 读写 | 流、文本 | `string` / `void` | 无 |
| `ReadAscii` / `WriteAscii` | `(Stream, string)` | public | ASCII 读写 | 流、文本 | `string` / `void` | 无 |
| `ReadObname` / `WriteObname` | `(Stream, DlisObjectName)` | public | OBNAME 读写 | 流、对象名 | `DlisObjectName` / `void` | 无 |
| `FixedSize` | `(DlisRepresentationCode)` | public | 定长表示码字节数 | 表示码 | `int` | 无 |
| `ReadValue` / `WriteValue` | `(Stream, code, object)` | public | 按表示码读写原子值 | 流、表示码、值 | `object` / `void` | 无 |
| `ReadInt16` / `ReadUInt16` / `ReadInt32` / `ReadUInt32` / `ReadInt64` / `ReadUInt64` | `(Stream)` | public | 大端整数读取 | 流 | 对应整数 | 无 |
| `WriteUInt16` / `WriteInt32` / `WriteUInt32` / `WriteUInt64` | `(Stream, value)` | public | 大端整数写出 | 流、值 | `void` | 无 |
| `ReadSingle` / `WriteSingle` / `WriteDouble` | `(Stream, value)` | public | 大端浮点读写 | 流、值 | `float` / `void` | 无 |

**`DlisStorageUnitLabel`（类，public）**

80 字节 ASCII SUL，位于物理文件起始处。

| 成员 | 签名 | 可见性 | 功能 | 参数 | 返回值 | 异常 |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `SequenceNumber` | `string` get/set | public | 存储单元序号 | 无 | `string` | 无 |
| `Version` | `string` get/set | public | 版本号 | 无 | `string` | 无 |
| `Structure` | `string` get/set | public | 结构描述 | 无 | `string` | 无 |
| `MaximumRecordLength` | `string` get/set | public | 最大记录长度 | 无 | `string` | 无 |
| `SetIdentifier` | `string` get/set | public | 存储单元标识 | 无 | `string` | 无 |
| `IsVersion1` | `bool` get | public | 是否 V1 版 | 无 | `bool` | 无 |
| `Read` | `(Stream)` 静态 | public | 从流读取 SUL | 流 | `DlisStorageUnitLabel` | 无 |
| `Write` | `(Stream)` | public | 写出 80 字节 SUL | 流 | `void` | 无 |

**`DlisLogicalRecord`（类，public）**

单条逻辑记录：类型、属性位与记录体。属性位由 `DlisLogicalRecords` 的常量解释。

| 成员 | 签名 | 可见性 | 功能 | 参数 | 返回值 | 异常 |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `DlisLogicalRecord()` | `()` | public | 默认构造 | 无 | 实例 | 无 |
| `DlisLogicalRecord(...)` | 3 参 | public | 指定类型 / 属性 / 体 | 3 项 | 实例 | 无 |
| `Attributes` | `byte` get/set | public | 属性位 | 无 | `byte` | 无 |
| `Type` | `byte` get/set | public | 记录类型 | 无 | `byte` | 无 |
| `Body` | `byte[]` get/set | public | 记录体（不含段头与段尾） | 无 | `byte[]` | 无 |
| `IsEflr` | `bool` get | public | 是否 EFLR | 无 | `bool` | 无 |
| `HasPredecessor` | `bool` get | public | 是否有前驱段 | 无 | `bool` | 无 |
| `HasSuccessor` | `bool` get | public | 是否有后继段 | 无 | `bool` | 无 |
| `BodyStream` | `()` | public | 以内存流包装记录体 | 无 | `MemoryStream` | 无 |

**`DlisLogicalRecords`（静态类，public）**

VR 封装、多段逻辑记录拼接、段尾（Trailing Length / Checksum / Padding）剥离，以及 EFLR 的解析与生成。

| 成员 | 签名 | 可见性 | 功能 | 参数 | 返回值 | 异常 |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `VisibleHeaderSize` | `const int` | public | VR 头长度 | 无 | `int` | 无 |
| `SegmentHeaderSize` | `const int` | public | LRSH 长度 | 无 | `int` | 无 |
| `EflrBit` / `PredecessorBit` / `SuccessorBit` / `PaddingBit` | `const byte` | public | 属性位掩码 | 无 | `byte` | 无 |
| `ReadAll` | `(Stream, out SUL)` | public | 读取整个文件的逻辑记录序列 | 流 | `List<DlisLogicalRecord>` | 无 |
| `WriteAll` | `(Stream, SUL, IList)` | public | 先写 SUL 再按 VR 分帧写出；补齐偶数段长（不足 16 字节扩到 16）并按位声明填充，落盘后截断残留尾部 | 流、SUL、记录 | `void` | 无 |
| `ParseEflr` | `(DlisLogicalRecord)` | public | 解析 EFLR（标准 Template 与简化格式分流） | 记录 | `List<DlisEflrObject>` | 无 |
| `BuildEflr` | `(byte, string, IList)` | public | 生成 EFLR 记录 | 类型、SET 名、对象 | `DlisLogicalRecord` | 无 |
| `BuildFileHeader` | `(string)` | public | 生成 FILE-HEADER EFLR | 标识 | `DlisLogicalRecord` | 无 |
| `BuildOrigin` | `(string)` | public | 生成 ORIGIN EFLR | 标识 | `DlisLogicalRecord` | 无 |

标准 RP66 V1 记录以 SET 组件描述符（高 3 位 `111`）开始，使用 Template 定义列、其后为多个 OBJECT；本库早期写入的简化记录以 IDENT 长度开始，`ParseEflr` 按首字节自动分流。

**`TemplateEntry`（类，private，嵌套于 `DlisLogicalRecords`）**

标准 EFLR Template 的一列，仅用于解析期，不对外暴露。

| 成员 | 签名 | 可见性 | 功能 | 参数 | 返回值 | 异常 |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `Label` | `string` 字段 | public（所在类 private） | 列标签 | 无 | `string` | 无 |
| `Count` | `int` 字段 | public（所在类 private） | 重复次数 | 无 | `int` | 无 |
| `Code` | `DlisRepresentationCode` 字段 | public（所在类 private） | 列表示码 | 无 | 枚举 | 无 |
| `Units` | `string` 字段 | public（所在类 private） | 列单位 | 无 | `string` | 无 |
| `Values` | `List<object>?` 字段 | public（所在类 private） | 列默认值 | 无 | 列表 | 无 |

## 2.6 Mrta.BaseIO.Log.Format_CFF

本命名空间实现中海油服（COSL）CFF 核磁测井原始文件的**只读**解析。CFF 以固定偏移（曲线数 @4288、数据块起点 @8192）记录全局信息，每条曲线由 1024 字节头与 `NumLev × Dimension × NumPoint` 个 float 数据块组成，头与数据交错存放。字符串字段为 GBK(936) 编码，深度按中断模式换算（0=英尺 ×0.3048、1=米、2=时间）。回波组从 ECHOX 系列曲线及 TE / TW / FREQ 参数曲线提取。所有 `Write*` 方法返回失败结果，本层不改变采样值（空值保持文件原样，下游可归一化为 -9999.9）。

### 2.6.1 类列表

| 类名 | 职责 | 公开成员数 |
| :--- | :--- | :--- |
| `CffHeader` | 固定偏移常量、全局信息与解析日志 | 8 |
| `CffCurve` | 曲线头模型与深度换算结果 | 24 |
| `CffEchoInfo` | 从 ECHOX 曲线提取的回波组信息（含历史别名） | 11 |
| `CffReader` | 底层只读解析：打开文件、扫描曲线、读值、提取回波组 | 11 |
| `CFFOperator` | 实现 `ILoggingDataBaseOperator` 的只读格式操作器 | 31 |

成员数按源码声明统计，含常量与只读派生属性。`CffEchoInfo` 保留 `NameNo` / `EchoName` / `EchoCount` / `Suffix` 等历史别名以兼容下游。

### 2.6.2 类之间的调用关系

```mermaid
graph LR
    Op["CFFOperator"] --> Reader["CffReader"]
    Op --> Echo["CffEchoInfo"]
    Op --> IOperator["Mrta.BaseIO.Base.ILoggingDataBaseOperator"]
    Reader --> Header["CffHeader"]
    Reader --> Curve["CffCurve"]
    Reader --> Echo
    Curve --> BaseCurve["Mrta.BaseIO.Base.BaseCurve"]
```

图：Format_CFF 命名空间类型关系图

`CffReader` 是纯解析层，不依赖 `CFFOperator`；`CFFOperator` 在其上封装为统一的 `ILoggingDataBaseOperator` 契约，并把回波组作为名为 `CFF_EchoGroups` 的 Flow 暴露。

### 2.6.3 各类使用说明

**`CffHeader`（类，public）**

保存固定偏移常量与扫描汇总。`CurveCountOffset`、`DataBlockOffsetAddress`、`CurveHeaderSize`、`MaxEchoGroupCount` 四个常量供解析定位使用。

| 成员 | 签名 | 可见性 | 功能 | 参数 | 返回值 | 异常 |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `CurveCountOffset` | `const int` | public | 曲线数固定偏移 4288 | 无 | `int` | 无 |
| `DataBlockOffsetAddress` | `const int` | public | 数据块起点固定偏移 8192 | 无 | `int` | 无 |
| `CurveHeaderSize` | `const int` | public | 每条曲线头长度 1024 | 无 | `int` | 无 |
| `MaxEchoGroupCount` | `const int` | public | 历史最大回波组数 30 | 无 | `int` | 无 |
| `CurveCount` | `int` get/set | public | 文件曲线总数 | 无 | `int` | 无 |
| `DataBlockOffset` | `int` get/set | public | 数据块起始字节偏移 | 无 | `int` | 无 |
| `FileLength` | `long` get/set | public | 文件总字节数 | 无 | `long` | 无 |
| `Warnings` | `List<string>` get | public | 扫描解析日志 | 无 | `List<string>` | 无 |

**`CffCurve`（类，public）**

一条曲线的 1024 字节头解析结果与换算后的深度信息。`IsWave` 与 `IsTimeDomain` 为只读派生属性。

| 成员 | 签名 | 可见性 | 功能 | 参数 | 返回值 | 异常 |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `Name` / `NameAlias` | `string` get/set | public | 名称 / 别名（各 16 字节） | 无 | `string` | 无 |
| `Unit` / `ToolID` | `string` get/set | public | 单位 / 仪器标识 | 无 | `string` | 无 |
| `Type` / `Dimension` / `NumPoint` | `int` get/set | public | 类型码 / 维数 / 每分量采样数 | 无 | `int` | 无 |
| `LevelSpacing` | `float` get/set | public | 原始采样间距 | 无 | `float` | 无 |
| `DepthStart` / `DepthEnd` | `float` get/set | public | 原始起止深度 | 无 | `float` | 无 |
| `MeasurePoint` | `float` get/set | public | 测量点 | 无 | `float` | 无 |
| `TimeStart` / `TimeEnd` | `int` get/set | public | 起止时间 | 无 | `int` | 无 |
| `InterruptMode` / `NumLev` | `int` get/set | public | 中断模式 / 深度采样点数 | 无 | `int` | 无 |
| `NumOfDataPoint` / `DataOffset` | `int` get/set | public | float 总数 / 数据块字节偏移 | 无 | `int` | 无 |
| `TopDepth` / `BottomDepth` / `DepthSpacing` | `float` get/set | public | 换算为米后的深度与间距 | 无 | `float` | 无 |
| `SourceDepthUnit` / `DepthUnitFactor` | `string` / `float` get/set | public | 原始深度单位与到米系数 | 无 | 字符串 / 浮点 | 无 |
| `IsTimeDomain` | `bool` get | public | 中断模式为 2 时为 `true` | 无 | `bool` | 无 |
| `IsWave` | `bool` get | public | 维数或每点采样数大于 1 时为 `true` | 无 | `bool` | 无 |

**`CffEchoInfo`（类，public）**

一组回波采集参数，字段口径沿用历史 CffIO；`Suffix` / `EchoName` / `EchoCount` 为兼容别名。

| 成员 | 签名 | 可见性 | 功能 | 参数 | 返回值 | 异常 |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `GroupNo` | `int` get/set | public | 组号（从 1 开始） | 无 | `int` | 无 |
| `NameNo` / `Suffix` | `string` get/set | public | 两位组号文本及别名 | 无 | `string` | 无 |
| `Name` / `EchoName` | `string` get/set | public | 回波曲线名及别名 | 无 | `string` | 无 |
| `NoE` / `EchoCount` | `int` get/set | public | 回波个数及别名 | 无 | `int` | 无 |
| `Te` / `Tw` / `Frequency` | `float` get/set | public | TE / TW / 频率 | 无 | `float` | 无 |
| `EchoCurveIndex` | `int` get/set | public | 原始曲线在 `CffReader.Curves` 中的下标 | 无 | `int` | 无 |

**`CffReader`（类，public，实现 `IDisposable`）**

底层只读解析。`Open` 后通过 `Curves` 与 `EchoGroups` 访问扫描结果，`ReadValues` 按曲线对象或名称读取采样值。回波组参数曲线兼容两套命名：标准仪器 `TE01/TW01/FREQ01/ECHOS01`（按两位组号），新仪器 `TEA1/TWA1/FREQA1/ECHOSA1`（从 `ECHOXA1P/N` 去掉末尾 P/N 相位标记推导后缀）；先查标准命名，未命中才回退备选后缀，标准样例行为不变。

| 成员 | 签名 | 可见性 | 功能 | 参数 | 返回值 | 异常 |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `CurveCount` / `DataOffset` | `int` get/private set | public | 曲线数 / 数据块偏移 | 无 | `int` | 无 |
| `Curves` | `List<CffCurve>` get | public | 已扫描曲线集合 | 无 | 列表 | 无 |
| `EchoGroups` | `List<CffEchoInfo>` get | public | 已提取回波组集合 | 无 | 列表 | 无 |
| `Log` | `List<string>` get | public | 解析日志 | 无 | 列表 | 无 |
| `IsOpen` | `bool` get | public | 是否已打开 | 无 | `bool` | 无 |
| `Open` | `(string)` | public | 打开 CFF 文件并扫描曲线与回波组 | 路径 | `void` | 文件 / 格式异常 |
| `Close` / `Dispose` | `()` | public | 关闭文件、释放流 | 无 | `void` | 无 |
| `ReadValues` | `(CffCurve)` | public | 按曲线对象读取采样值 | 曲线 | `float[]` | 参数异常 |
| `ReadValues` | `(string)` | public | 按曲线名读取采样值 | 名称 | `float[]` | 参数异常 |

**`CFFOperator`（类，public，实现 `ILoggingDataBaseOperator`）**

只读格式操作器，把 CFF 封装为统一数据访问契约。`OpenFile` 成功后可用 `ReadCurve` / `ReadWave` / `ReadFlow`；所有 `Write*` 与 `CreateFile` 返回失败结果。

| 成员 | 签名 | 可见性 | 功能 | 参数 | 返回值 | 异常 |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `EchoGroupsFlowName` | `const string` | public | 回波组 Flow 名 `CFF_EchoGroups` | 无 | `string` | 无 |
| `Log` / `EchoGroups` | `IReadOnlyList<T>` get | public | 解析日志 / 回波组 | 无 | 只读列表 | 无 |
| `GetCffCurve` | `(string)` | public | 按名取 `CffCurve` | 名称 | `CffCurve?` | 无 |
| `ReadValuesPublic` | `(CffCurve)` | public | 读取曲线采样值 | 曲线 | `float[]` | 无 |
| `OpenFile` | `(string, string)` / `(Stream, string)` | public | 打开 CFF（路径或流） | 目标、口令 | `LoggingDataOperationResult` | 无 |
| `CreateFile` | `(string, string)` / `(Stream, string)` | public | 不支持，返回失败 | 目标、口令 | `LoggingDataOperationResult` | 无 |
| `CloseFile` / `Dispose` | `()` | public | 关闭并释放 | 无 | `void` | 无 |
| `GetFileName` | `()` | public | 当前文件路径 | 无 | `string` | 无 |
| `ReadCurve` / `ReadCurveValue` | `(string)` | public | 读一维曲线对象 / 采样值 | 名称 | `ICurve?` / `float[]?` | 无 |
| `ReadWave` / `ReadWaveValue` | `(string)` | public | 读二维波形对象 / 采样值 | 名称 | `IWave?` / `float[]?` | 无 |
| `ReadArray` / `ReadTable` 系列 | `(string)` | public | 不支持，返回 `null` | 名称 | `null` | 无 |
| `GetCurveNames` | `()` | public | 曲线名列表 | 无 | `List<string>` | 无 |
| `GetAllCurvesInfo` 系列 | `()` | public | 曲线元数据与空值框架 | 无 | 字典 / 列表 | 无 |
| `ReadFlow` | `(string)` | public | 读取回波组 Flow（JSON） | Flow 名 | `string?` | 无 |
| `GetFlowNameList` | `()` | public | Flow 名列表（含 `CFF_EchoGroups`） | 无 | `List<string>` | 无 |
| `WriteCurve` / `WriteWave` / `WriteFlow` 系列 | 多重载 | public | 不支持，返回失败 | — | `LoggingDataOperationResult` | 无 |

```csharp
// CFF 只读解析并读取一维曲线值 / Read a CFF file and read a 1D curve
using Mrta.BaseIO.Log.Format_CFF;

using var op = new CFFOperator();
var opened = op.OpenFile(@"D:\data\raw.cff", "mrtalab2020");
if (!opened.IsFailure)
{
    foreach (CffEchoInfo g in op.EchoGroups)
        Console.WriteLine($"{g.GroupNo}:{g.Name} NoE={g.NoE} TE={g.Te}");
    float[]? values = op.ReadCurveValue("CHT");
    Console.WriteLine(values?.Length ?? 0);
}
```

## 2.7 Mrta.BaseIO.Log.Format_CIFP

本命名空间实现 CIFLog 平台 CIFPlus 格式（`.cifp`）的**独立读写**，不依赖 CIFLog 平台或 CDLL.dll。文件由 4096 字节记录块组成，字符串为 UTF-16 Big-Endian，数值为 Big-Endian float32 / double；曲线定义表与数据体分块存放，读取需全盘扫描定义表，写出按「索引块 + 数据块×N + 定义表块」排列。支持一维曲线与二维波形的读写及 Flow（表格信息），Array / Table 不支持。格式要点与样例验证详见 `Log/Format_CIFP/Readme-Mrta.BaseIO.Log.Format_CIFP-2026.12.16.md`。

### 2.7.1 类列表

| 类名 | 职责 | 公开成员数 |
| :--- | :--- | :--- |
| `CifpReader` | CIFP 只读解析：4096 字节块扫描、表格解析、曲线定义与 BE float 数据体读取 | 17 |
| `CifpCurve` | 曲线定义模型（名称 / 单位 / 类型码 / 深度参数 / Nps / Npw / 块号） | 15 |
| `CIFPOperater` | 实现 `ILoggingDataBaseOperator` 的 CIFP 读写操作器 | 29 |

成员数按源码声明统计，含常量与属性。`CIFPOperater.StandardTemplatePath`（static）可指定外部写出模板；为空时使用内嵌资源 `CifpHeaderTemplate.bin`，并优先探测源文件同目录同名 `.cifp` 模板。

### 2.7.2 类之间的调用关系

```mermaid
graph LR
    Op["CIFPOperater"] --> Reader["CifpReader"]
    Reader --> Curve["CifpCurve"]
    Op --> IOperator["Mrta.BaseIO.Base.ILoggingDataBaseOperator"]
    Op --> BaseCurve["Mrta.BaseIO.Base.BaseCurve"]
```

图：Format_CIFP 命名空间类型关系图

`CifpReader` 是纯解析层，不依赖 `CIFPOperater`；`CIFPOperater` 在其上封装为统一的 `ILoggingDataBaseOperator` 契约，写出时负责模板选择、块布局与定义表改写。

### 2.7.3 各类使用说明

**`CifpReader`（类，public，IDisposable）**

| 成员 | 签名 / 类型 | 可见性 | 功能 | 返回值 |
| :--- | :--- | :--- | :--- | :--- |
| `BlockSize` | `const int = 4096` | public | 记录块大小 | `int` |
| `Open` | `(string)` / `(Stream, string)` | public | 打开 CIFP 并全盘扫描定义表 / 数据块 | `void` |
| `Log` | `IReadOnlyList<string>` 属性 | public | 解析日志 | 列表 |
| `Flows` | `IReadOnlyDictionary<string, string>` 属性 | public | 表格信息（Flow）字典 | 字典 |
| `Curves` | `IReadOnlyList<CifpCurve>` 属性 | public | 曲线定义列表 | 列表 |
| `IsLabWritten` | `bool` 属性 | public | 是否本实验室写出布局（文件头 `0x22=0x4C`） | 布尔 |
| `DataStartBlock` / `TotalBlocks` | `int` 属性 | public | 数据起始块号 / 文件总块数 | 整数 |
| `DepthTop` / `DepthBottom` / `DepthLevel` | `float` 属性 | public | DEPTH 行起止深度与采样间隔（米） | 浮点 |
| `DepthUnit` | `string` 属性 | public | 深度单位 | 字符串 |
| `ReadCurveValues` | `(CifpCurve, int depthCount, int valueCount)` | public | 读取指定曲线数据体（二维时按行优先展开） | `float[]` |
| `ReadAllBodyValues` | `(CifpCurve)` | public | 读取曲线全部数据块 | `float[]` |
| `Close` / `Dispose` | `()` | public | 关闭释放 | `void` |

**`CifpCurve`（类，public）**

| 属性 | 类型 | 可见性 | 功能 |
| :--- | :--- | :--- | :--- |
| `Name` / `TableName` | `string` | public | 曲线真名（定义块 `0x8C` 表标识）/ 定义表名 |
| `Unit` | `string` | public | 数值单位 |
| `TypeCode` | `int` | public | 类型码（01 一维 / 02 波形） |
| `BlockIndex` / `RowIndex` / `DataBlock` | `int` | public | 所在定义块 / 定义表行号 / 数据块起点 |
| `DepthTop` / `DepthBottom` / `DepthLevel` | `float` | public | 深度参数（缺省 `-9999`） |
| `Nps` / `Npw` | `int` | public | 深度点数 / 第二维时间采样点数 |
| `CifId` / `RecordCount` / `NextDefBlock` | `int` | public | 索引块 CIF-ID / 数据块数（-1 未知）/ 下一个定义块号 |

**`CIFPOperater`（类，public sealed，IDisposable，ILoggingDataBaseOperator）**

| 成员 | 签名 | 可见性 | 功能 | 返回值 |
| :--- | :--- | :--- | :--- | :--- |
| `OpenFile` | `(string, string)` / `(Stream, string)` | public | 打开 CIFP（路径或流） | `LoggingDataOperationResult` |
| `CreateFile` | `(string, string)` / `(Stream, string)` | public | 新建 CIFP（按模板写入头与定义表） | `LoggingDataOperationResult` |
| `CloseFile` / `Dispose` | `()` | public | 落盘关闭 / 释放 | `void` |
| `GetFileName` | `()` | public | 当前文件路径 | `string` |
| `ReadCurve` / `ReadCurveValue` | `(string)` | public | 读一维曲线对象 / 采样值 | `ICurve?` / `float[]?` |
| `ReadWave` / `ReadWaveValue` | `(string)` | public | 读二维波形对象 / 采样值 | `IWave?` / `float[]?` |
| `ReadArray` / `ReadArrayValue` / `ReadTable` | `(string)` | public | 不支持，返回 `null` | `null` |
| `WriteCurve` / `WriteCurveValue` | `(ICurve)` / `(string, string, float[], float, float)` | public | 写一维曲线（定义表按模板改写） | `LoggingDataOperationResult` |
| `WriteWave` / `WriteWaveValue` | `(IWave)` / `(string, string, float[], int, float, float)` | public | 写二维波形 | `LoggingDataOperationResult` |
| `WriteArray` / `WriteArrayValue` / `WriteTable` | 多重载 | public | 不支持，返回失败 | `LoggingDataOperationResult` |
| `WriteFlow` | `(string, string?)` | public | 写入 Flow（仅存内存字典，不落盘；读取时文件内表格信息优先） | `LoggingDataOperationResult` |
| `GetCurveNames` | `()` | public | 曲线名列表（文件顺序） | `List<string>` |
| `GetAllCurvesInfo` | `()` | public | 曲线名 → `LoggingDataType` | `Dictionary<string, LoggingDataType>` |
| `GetAllCurvesNullValuesDictionary` / `GetAllCurvesNullValuesList` | `()` | public | 不含采样值的曲线框架 | 字典 / 列表 |
| `ReadFlow` / `GetFlowNameList` | `(string)` / `()` | public | 读取表格信息 / Flow 名列表 | `string?` / `List<string>` |
| `StandardTemplatePath` | `static string?` 属性 | public | 外部模板路径，为空用内嵌模板 | — |

```csharp
// CIFP 读写闭环示例 / Read then write a CIFP file
using Mrta.BaseIO.Log.Format_CIFP;

using (CIFPOperater op = new CIFPOperater())
{
    var opened = op.OpenFile(@"D:\data\示例.cifp", "mrtalab2020");
    if (opened.IsSuccess)
    {
        List<string> names = op.GetCurveNames();
        float[]? values = op.ReadCurveValue(names[0]);
        Console.WriteLine($"{names[0]} 点数={values?.Length ?? 0}");
        op.CloseFile();
    }
}

using (CIFPOperater op = new CIFPOperater())
{
    var created = op.CreateFile(@"D:\data\输出.cifp", "mrtalab2020");
    if (created.IsSuccess)
    {
        op.WriteCurveValue("GR", "gAPI", new float[] { 10, 20, 30 }, 1000f, 1000.5f);
        op.CloseFile();
    }
}
```

<div style="page-break-after: always;"></div>

# 3. 使用规范和示例

## 3.1 安装与引用

在消费工程中引用 `BaseIO.csproj`。`BaseIO` 自身引用 `BaseCommon` 与 `BasePar`，调用方通过传递引用可获得 `ObservableObject`、回波与二维反演参数模型。

## 3.2 典型工作流

读取流程：创建读写器 → `OpenFile` → 检查 `IsSuccess` → 查询名称 → 读取曲线或 Flow → `CloseFile`。

写入流程：创建读写器 → `CreateFile` → 先校验曲线一致性 → `WriteCurve` 或 `WriteFlow` → `CloseFile` 落盘。

LAS 另存流程：先 `OpenFile` → 再 `CreateFile` 指向新路径 → `SetWellSection` → 逐曲线 `AddOneCurve` → `SaveLas20`。同一实例先开后建可继承 WRAP 设置。

```csharp
using Mrta.BaseIO.Base;
using Mrta.BaseIO.Log.Format_WIS;

using ILoggingDataBaseOperator op = new WISOperator();
LoggingDataOperationResult opened = op.OpenFile("demo.wis", "mrtalab2020");
if (opened.IsSuccess)
{
    foreach (string name in op.GetCurveNames())
    {
        float[]? samples = op.ReadCurveValue(name);
        bool hasSamples = samples != null && samples.Length > 0;
    }
    op.CloseFile();
}
```

## 3.3 注意事项

- 测井数据空值统一使用 `-9999` 或 `-9999.9`，不使用 `float.NaN`。
- **深度单位统一为米**：读出侧 `ICurve.DepthUnit` 恒为 `"m"`；调用方自行构造曲线时可传入其它 `depthUnit`，写入侧按该值反算为米。WIS 读 `DimInfo[0].Unit`、LAS 读 `~W` 段 STRT 行单位、DLIS 读 FRAME 首个索引通道的 `UNITS`，再经 `Mrta.BaseIO.Tools.DepthUnitConverter` 换算为米；曲线采样值与 `Unit`（数值单位）保持文件原值，不做换算。
- 写入以米写入并标注 `"m"`；若调用方构造的曲线带其它 `DepthUnit`，各 Operator 在写入前反算为米。
- **深度单位溯源**：读出曲线同时携带 `SourceDepthUnit`（文件原始深度单位字符串，如 `"0.1 in"` / `"F"` / `"m"`）与 `DepthUnitFactor`（米 = 原始数值 × 系数）。系数等于 `DepthUnitConverter.Factor(SourceDepthUnit)`，两者仅用于溯源与反算，**不参与写入换算**；写出文件仍标注 `"m"`，故写出文件回读后的溯源字段为 `"m"` / `1`。
- WIS 文本读写使用 UTF-8；LAS 写出使用 UTF-8 无 BOM 与 4 位小数。
- 曲线名称匹配不区分大小写，推荐统一使用大写。
- 深度为纵轴 Y，数值为横轴 X；绘图时坐标点按 `DataPoint(value, depth)` 构造。
- 公开属性以外的数据模型 setter 多为 internal，外部调用方只能读取。
- `WriteCurveValue` 单点间距由实现决定：WIS 为 `1`，LAS 为 `0.1`。
- Flow 是命名 UTF-8 文本流，不是 .NET 字节流，也不是曲线采样数组。
- **DLIS 同名 CHANNEL 合并**：RP66 文件常把同一通道在标准 `CHANNEL` SET 与厂商扩展 SET（如 `440-CHANNEL`）中重复定义；带 `DIMENSION` 的标准对象拥有元数据优先级，扩展对象只补齐空字段，避免维度、单位、表示码被覆盖而把波形曲线误判为一维曲线。`DIMENSION` 乘积即每个深度点的数值个数，波形/阵列的 `DepthSampleCount = Values.Length / SampleValueCount`。
- 仅在 `CHANNEL` SET 中声明、不属于任何 FRAME 的派生/解释曲线没有 FFLR 采样值；曲线扫描会列出它们（返回空框架），但其 `Values` 为空，不能据此判定读取失败。

<div style="page-break-after: always;"></div>

# 4. 测试记录

| 日期 | 测试项 | 结果 | 备注 |
| :--- | :--- | :--- | :--- |
| 2026-12-04 | WIS 真实文件全量读取 | 32 项通过 | 43,330,564 字节文件 |
| 2026-12-04 | WIS 写回闭环 | 5 项通过 | Flow 读写后重开一致 |
| 2026-12-04 | LAS 合成闭环 | 34 项通过 | WRAP 与描述保持 |
| 2026-12-04 | LAS 真实样例闭环 | 183 项通过 | 5 个 2.0 样例文件 |
| 2026-12-04 | LAS 数值精度修复 | 通过 | 2692.7075 写回一致 |
| 2026-12-04 | 解决方案编译 | 0 错误 | 43 警告 |
| 2026-12-04 | 测试程序启动 | 无异常 | 窗口正常创建 |
| 2026-12-05 | 深度单位统一回归 | 通过 | 真实 DLIS `0.1 in` 换算为米；写测试.dlis 索引通道标注 `m`；三格式读出 `DepthUnit = m` |
| 2026-12-05 | 深度单位溯源字段回归 | 通过 | 真实 DLIS 保留 `0.1 in` / `0.00254`；写测试.dlis 为 `m` / `1`；LAS 英尺样例与 WIS 样例溯源字段实测一致 |
| 2026-12-05 | DLIS 同名 CHANNEL 合并与波形恢复 | 通过 | 3 个 SWOGC 真实样例由「381 条全 Curve」恢复为「363 Curve + 18 Wave」；IFLR 记录长度与 `DIMENSION` 展开字节数精确吻合；Main pass 读出 28,123,601 个采样点（约 107 MB）；自动化测试 187 项全通过、0 错误编译 |
| 2026-12-05 | 说明文档全面重建与同源 PDF | 通过 | 按源码核对 32 个源文件 / 44 个类型；补齐 2.5 DLIS 章节与成员表格可见性列；md 与 PDF 由同一份 md 生成；全量 Rebuild 0 错误 / 43 警告 |
| 2026-12-11 | ADI 格式只读解析 | 通过 | 4/4 真实样例两轮读取一致；异常输入受控；0 错误编译 |
| 2026-12-11 | MRTA 自有格式读写 | 通过 | 五类场景写入回读一致；CRC / 截断 / 损坏受控；0 错误编译 |
| 2026-12-13 | 依据当前代码复核说明文档 | 通过 | 按 40 个源文件 / 7 个命名空间更新封面、项目清单、调用图与调用链；框架与依赖按 csproj 更新 |
| 2026-12-13 | CFF 只读格式解析与转换 | 通过 | 真实样例 653 曲线 / 24 回波组，组号 1~24；CFF→MRTA 653 条曲线全部写入、回读一致 |
| 2026-12-14 | CFF 新仪器参数曲线命名兼容 | 通过 | 标准样例（PPOIL_rpt / CFF测试文件）回波组参数与识别结果不变；新仪器 T2D1F 样例由 `ECHOXA1P/N` 推导 `A1` 后缀读到 `TEA1/TWA1/FREQA1`（16 组 / 1 频 / TE 0.4,0.5），观测模式命中 T2D |
| 2026-12-16 | CIFP 独立读写 | 通过 | 示例1（659×3000 点）与示例2（5 条曲线含 12 点波形）均通过「读 → 写工作副本 → 回读 → 逐点比对」；MRILP 76 条曲线 75 条与 WIS 逐点一致（TDEP 为深度道语义差异） |
| 2026-12-16 | 说明文档按当前源码复核更新 | 通过 | 源码范围 48 → 53 文件 / 9 → 10 命名空间；补 2.7 `Format_CIFP` 章节、调用图与调用链补 CIFP / NIUMAG / 场景存储节点 |

测试记录来自本轮开发中的临时测试程序与可视化窗口，临时测试代码未纳入工程。

<div style="page-break-after: always;"></div>

# 更新日志

| 日期 | 变更章节 | 内容摘要 | 对应代码文件 |
| :--- | :--- | :--- | :--- |
| 2026-12-04 | 全部 | 按新规则重写结构与内容 | `BaseIO/**/*.cs` |
| 2026-12-04 | 2.4 | LAS 章节改为当前实现 | `Format_LAS/*.cs` |
| 2026-12-04 | 1.1 | 项目清单排除测试工程 | `MRTALabAPI.slnx` |
| 2026-12-05 | 2.1 / 3.3 | 新增 `ICurve.DepthUnit` 与 `DepthUnitConverter`；三种格式读出统一换算为米、写入统一标注米；LAS 补框架查询 | `Base/*.cs`、`Format_WIS/*.cs`、`Format_LAS/*.cs`、`Format_DLIS/*.cs` |
| 2026-12-05 | 2.1 / 3.3 / 4 | 新增 `ICurve.SourceDepthUnit` 与 `ICurve.DepthUnitFactor`；三种格式读出保留原始单位字符串与到米系数；可视化表格增两列、自动化测试增断言 | `Base/ICurve.cs`、`Base/BaseCurve.cs`、`Base/ILoggingDataBaseOperator.cs`、`Format_WIS/*.cs`、`Format_LAS/*.cs`、`Format_DLIS/*.cs`、`APITest/*` |
| 2026-12-05 | 1.2 / 2.1 / 2.2 / 3.3 | `DepthUnitConverter` 由 `Mrta.BaseIO.Base` 迁入 `Mrta.BaseIO.Tools`（与 `CurveUtil` 同属工具层），6 处引用补 `using Mrta.BaseIO.Tools;`；2.2.3 表格补可见性列 | `Tools/DepthUnitConverter.cs`、`Base/BaseCurve.cs`、`Format_WIS/WISOperator.cs`、`Format_LAS/Las20Operator.cs`、`Format_DLIS/DLISOperator.cs`、`APITest/DLISReadWriteTests.cs`、`APITest/DLISOperatorTestWindow.xaml.cs` |
| 2026-12-05 | 3.3 / 4 | 修复 DLIS 同名 CHANNEL 对象按名整体覆盖导致 `DIMENSION` / `UNITS` / `REPRESENTATION-CODE` 丢失、波形被误判为一维曲线；改为属性级合并（标准对象优先），修正波形 `DepthSampleCount`，框架查询覆盖无 FRAME 的元数据通道；自动化测试增波形断言与可配置写测试目标 | `Format_DLIS/DLISOperator.cs`、`Format_DLIS/DlisCurve.cs`、`APITest/DLISReadWriteTests.cs` |
| 2026-12-05 | 全部 | 以当前源码为准全面重建说明文档：新增 2.5 `Mrta.BaseIO.Log.Format_DLIS` 章节、为全部属性 / 方法表格补「可见性」列、同步目录 / 项目清单 / 调用关系图 / 调用链 / 核心规范 / 测试记录；重建 PDF 生成链使 md 与 PDF 同源（文档更名为 `Readme-Mrta.BaseIO-2026.12.05.md`） | `Readme-Mrta.BaseIO-2026.12.05.md`、`Readme-Mrta.BaseIO-2026.12.05.pdf`、`DocGen/*` |
| 2026-12-05 | 1.3 / 2.5 | DLIS 写出端全面改为标准 RP66 v1 编码（CHANNEL=3 / FRAME=4、OBNAME 引用、帧号从 1 递增、偶数段长填充、SUL 最大记录长度 8192）；读取端支持多帧同名曲线（复合键 `origin/copy/name` 分离 + 重名追加 `_帧号` 后缀）、跳过帧号 < 1 的残缺行、采样值空值统一 `-9999.9` | `Format_DLIS/DLISOperator.cs`、`Format_DLIS/DlisChannelInfo.cs`、`Format_DLIS/DlisLogicalRecord.cs` |
| 2026-12-11 | 封面 / 1.1 / 1.2 / 1.3 / 4 | 新增 `Format_ADI` 与 `Format_MRTA` 命名空间说明（调用图节点、调用链与测试记录）；框架由 `net10.0-windows8.0` 更正为 `net10.0`；依赖更新为引用 `BaseCommon` + `BasePar` | `Format_ADI/*.cs`、`Format_MRTA/*.cs`、`BaseIO.csproj` |
| 2026-12-13 | 封面 / 1.1 | 源码范围按当前 csproj 与目录更新为 40 个源文件 / 7 个命名空间，并指向 ADI、MRTA 独立说明文档 | `BaseIO.csproj` |
| 2026-12-13 | 目录 / 更新日志 | 按新正文重新生成 PDF 并实测回填目录页码（更新日志条目由 `#5-更新日志` 修正为 `#更新日志`）；PDF 共 45 页 | `Readme-Mrta.BaseIO-2026.12.05.md` |
| 2026-12-13 | 封面 / 1.1 / 1.2 / 1.3 / 2.6 / 4 | 新增 `Format_CFF` 只读格式说明：封面源码数更新为 45 文件 / 8 命名空间；项目清单、调用图、调用链补 CFF 节点；新增 2.6 章（5 类成员表 + 示例）；测试记录补 CFF 真实样例项 | `Format_CFF/*.cs`（`CffReader.cs`、`CFFOperator.cs`、`CffCurve.cs`、`CffHeader.cs`、`CffEchoInfo.cs`） |
| 2026-12-14 | 2.6 / 4 | CffReader 回波组参数曲线命名兼容：标准 `TW01/TE01/FREQ01` 优先，未命中回退从 `ECHOXA1P/N` 推导的 `A1` 后缀（`TWA1/TEA1/FREQA1`）；同步修订类职责与测试记录 | `Format_CFF/CffReader.cs` |
| 2026-12-15 | 封面 / 1.1 / 目录 / 2.3-2.6 | 6 个测井格式模块由 `BaseIO/Format_*` 迁入 `BaseIO/Log/Format_*`，命名空间统一改为 `Mrta.BaseIO.Log.Format_*`；目录锚点同步更新，MRTA 独立说明文档更名为 `Readme-Mrta.BaseIO.Log.Format_MRTA-2026.12.15.md` | `Log/Format_*.cs`、`Readme-Mrta.BaseIO-2026.12.05.md` |
| 2026-12-16 | 封面 / 1.1 | MRTA 覆盖测井、实验与井场扫描三类数据，不再是测井格式分支：由 `BaseIO/Log/Format_MRTA` 提升为 `BaseIO/MRTAIO`，命名空间改为 `Mrta.BaseIO.MRTAIO`；独立说明文档更名为 `Readme-Mrta.BaseIO.MRTAIO-2026.12.16.md` | `MRTAIO/*.cs`、`Readme-Mrta.BaseIO-2026.12.05.md` |
| 2026-12-16 | 封面 | 源码范围按当前目录更新为 48 个源文件 / 9 个命名空间；补充 `Lab.NIUMAG`（纽迈 pea 实验数据）独立说明文档引用 | `Lab/NIUMAG/NiumagPeaIO.cs`、`Readme-Mrta.BaseIO-2026.12.05.md` |
| 2026-12-16 | 封面 / 目录 / 1.1 / 1.2 / 1.3 / 1.4 / 2.7 / 3.1 / 4 | 源码范围更新为 53 个源文件 / 10 个命名空间；新增 2.7 `Mrta.BaseIO.Log.Format_CIFP` 章节（3 类成员表 + 示例）；调用图与调用链补 CIFP、`MrtaExperimentStore` / `MrtaT2DResultStore` 与 NIUMAG 三个读取器节点；NIUMAG 说明扩为 pea 一维 + srcp T2-T1 + 多 TE pea T2-D；MRTAIO 独立文档补 9.2 二维 T2-T1 结果存取与深度 1..N 口径 | `Log/Format_CIFP/*.cs`、`Lab/NIUMAG/NiumagT2DIO.cs`、`Lab/NIUMAG/NiumagT2T1IO.cs`、`MRTAIO/MrtaT2DResultStore.cs`、`MRTAIO/MrtaExperimentStore.cs` |
