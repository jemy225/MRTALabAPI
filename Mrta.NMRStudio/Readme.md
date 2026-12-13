# Mrta.NMRStudio —— MRT&A Lab 低场核磁共振数据处理与分析平台

**许可**：Apache License 2.0

**作者**：MRT&A Lab 磁共振技术与应用实验室

**适用平台**：Windows / WPF

**目标框架**：`net10.0-windows8.0`

---

## 1. 项目简介

Mrta.NMRStudio 是 MRT&A Lab 面向**低场核磁共振**（Low-Field NMR）相关工作的**开源测试与示例程序**。项目定位覆盖核磁测井数据处理分析、核磁实验数据处理分析，以及所有与低场核磁共振相关的工作；当前的阶段性成果集中在**数据层**，即测井数据格式的读写与转换。

现阶段提供一组可交互的 WPF 窗口，用于演示和验证 DLIS、WIS、LAS 2.0 三种测井数据格式的读取、写入、曲线处理与相互转换。

项目范围：

1. **数据层**（已实现）：测井数据格式读写与转换，支持 DLIS、WIS、LAS 2.0、ADI（只读）与 MRTA 自有格式。
2. **核磁测井数据处理分析**（部分实现）：斯伦贝谢（SLB）CMR 数据解析、回波预处理、一维 T2 谱反演与 T2 谱参数分析模块已落地；中海油服（COSL）CFF 原始数据解析模块已落地。
3. **核磁实验数据处理分析**（规划中）：
4. **其他低场核磁共振相关工作**（规划中）：

本仓库只公开 Mrta.NMRStudio 的源码。底层实现（`BaseCommon`、`BaseAL`、`BaseIO`、`BasePar`）以通过 NuGet 分发，不包含在本仓库中，其使用受各自许可条款约束。

> 本仓库不包含任何真实测井样例数据。请自行准备合法授权的 `.dlis` / `.wis` / `.las` 文件。

---

## 2. 功能一览

以下为当前数据层已实现的功能，启动主窗口后可通过按钮打开：

| 入口 | 说明 |
| --- | --- |
| BaseIO 交互测试 | 数据模型一致性校验、属性双向绑定与通知验证、12 项功能自检 |
| CurveUtil 可视化测试 | 曲线截取、等间距重采样、指定深度点求值的可视化对比 |
| WISOperator 全功能测试 | WIS 文件头、曲线元数据和采样值的读取、编辑与写入工作副本 |
| LAS 2.0 读写器全功能测试 | LAS 文件信息、曲线列表、采样值、契约自检与曲线绘图 |
| DLIS 读写器全功能测试 | DLIS 文件信息、曲线信息、曲线读改写、Flow 参数、全量复制、自动测试 |
| ADI 只读测试 | ADI 文件头、曲线列表（带过滤）、二维波形预览与解析日志 |
| MRTA 自有格式测试 | MRTA 文件读写、曲线 / Flow / 场景元数据、热力图绘图与格式转换 |
| CFF 只读解析测试 | 中海油服 CFF 原始文件的曲线 / 回波组只读解析、二维波形预览与转 MRTA |
| 格式互转 DLIS / WIS / LAS | 选择曲线与参数，转换成目标格式并回读校验 |
| SLB 数据解析 | 斯伦贝谢 CMR / Plus / NG / NG2 模式识别、原始数据解析并另存工区 |
| SLB 回波预处理 | 相位角计算、回波深度叠加与旋转、孔隙度刻度、A/B/C/D/P/F 编组 |
| 一维 T2 反演 | 参数设置、单点测试、多组批量反演，输出 T2 谱（DIST*）与拟合回波（FECHO*） |
| T2 谱参数分析 | 孔隙度 / 渗透率 / 束缚水饱和度计算、T2C 四方式、分段标定、自定义输出名 |
| COSL 原始数据解析（CFF） | 中海油服 CFF 数据解析并另存工区，回波分组信息写入配置流 |

---

## 3. 目录结构

当前目录结构对应已实现的数据层测试与 SLB 核磁测井处理模块；后续核磁实验相关模块将按同类方式分组。

```text
Mrta.NMRStudio/
├── GeneralTests/      常规测试：基础功能自检与属性同步验证
├── DataTests/         数据测试：DLIS / WIS / LAS / ADI / MRTA / CFF 读写器与格式互转引擎
├── AlgorithmTests/    算法测试：CurveUtil 曲线处理可视化
├── PlotTests/         绘图支持：基于 OxyPlot 的曲线与热力图绘制
├── ApplyModules/      应用模块
│   ├── SLB/              SLB 数据解析与回波预处理窗口
│   ├── COSL/             COSL CFF 原始数据解析窗口
│   └── LogCommon/        一维 T2 反演、T2 谱参数分析窗口与曲线参数 / 帮助公共视图
├── MainWindow.xaml    主窗口与功能入口
└── Mrta.NMRStudio.csproj     项目文件
```

---

## 4. 环境要求

- Windows 10 / 11（x64）
- .NET 10 SDK（含 Windows Desktop 工作负载）
- 可访问 NuGet 官方源（公共源，无需额外配置）

## 5. 依赖

| 依赖 | 类型 | 说明 |
| --- | --- | --- |
| OxyPlot.Wpf 2.2.0 | 开源 NuGet 包 | 曲线绘制与二维热力图 |
| BaseCommon | 闭源 NuGet 包 | 通用基础类型与 `ObservableObject` |
| BaseAL | 闭源 NuGet 包 | 算法实现 |
| BaseIO | 闭源 NuGet 包 | 数据契约与 DLIS / WIS / LAS 读写器 |
| BasePar | 闭源 NuGet 包 | 参数与模型类型 |

> 四个闭源包已发布到 NuGet，在 NuGet 包管理器中搜索 **MRTALabAPI** 即可找到。在 `Mrta.NMRStudio.csproj` 中以 `PackageReference` 引用对应包，不要使用本地 DLL 路径或 `ProjectReference`。

---

## 6. 快速开始

1. 克隆本仓库到本地。
2. 在 NuGet 中搜索 **MRTALabAPI**，确认四个闭源包可见（公共源无需额外配置）。
3. 测试程序中已内置文件操作密钥 `mrtalab2020`（见 `DataTests/DLISReadWriteTests.cs`），用于读取本地样例文件。若使用自有授权数据，请按实际情况修改该常量与各测试窗口中的样例目录。 

4. 还原并生成：

   ```bash
   dotnet restore Mrta.NMRStudio.csproj
   dotnet build Mrta.NMRStudio.csproj -c Release
   ```

5. 运行程序，在主窗口选择功能入口，再在对应窗口中打开本地样例文件。

---

## 7. 格式互转能力

转换引擎先复制源文件为只读工作副本，源文件不会被修改；转换后可回读校验。

| 目标格式 | 一维曲线 | 二维波形 | 阵列曲线 | Flow 参数 |
| --- | --- | --- | --- | --- |
| DLIS | 支持 | 支持 | 支持 | 支持 |
| WIS | 支持 | 支持 | 不支持 | 支持 |
| LAS 2.0 | 支持 | 不支持 | 不支持 | 不支持 |

LAS 2.0 的目标深度轴为等间距，整个文件共用一条深度轴，以首条选中曲线为准。

---

## 8. 使用约定

- **深度方向**：绘图时深度为纵坐标（Y 轴，向下增大），采样值为横坐标（X 轴）。
- **深度单位**：读出后统一换算为米（`m`），同时保留原始单位字符串与到米的换算系数用于溯源。
- **空值**：测井数据中的空值与控制值使用 `-9999` 或 `-9999.9`，不使用 `float.NaN`。
- **写入安全**：所有写入操作只作用于新建的工作副本，原始样例文件保持只读。

---

## 9. 已知问题

- `BinaryOperator.ParseDateTime` 按 `MMDDYYYY` 解析，`FormatDateTime` 按 `DDMMYYYY` 写出，两者不互逆。
- `ITable` 与 `ILoggingDataBaseOperator` 当前仅作接口契约引用，部分测试只做编译期检查。

---

## 10. 许可与边界

Mrta.NMRStudio 源码采用 **Apache License 2.0**，可自由使用、修改与再发布，但须保留版权与许可声明。

闭源程序集不属于本许可范围：

- 仅可通过官方 NuGet 源获取；
- 禁止反编译、逆向工程或再分发；
- 试用期 3 个月，长期使用需申请绑定硬件的正式许可证；
- 商业使用需另行获得 MRT&A Lab 授权。

第三方依赖的许可信息见各依赖官方文档；如`OxyPlot.Wpf` 采用 MIT 许可。

---
[返回仓库首页](../Readme.md)

**MRT&A Lab 磁共振技术与应用实验室**
