# Mrta.NMRStudio —— MRT&A Lab 低场核磁共振数据处理与分析平台

**许可**：Apache License 2.0
**作者**：MRT&A Lab 磁共振技术与应用实验室（长江大学地球物理与石油资源学院）
**适用平台**：Windows / WPF
**目标框架**：`net10.0-windows8.0`

---

## 1. 项目简介

MRT&A Lab 低场核磁共振数据处理与分析平台包含四个项目：

- `Mrta.NMRStudio`：平台开源测试代码（本仓库公开源码）
- `Mrta.LabDataPro`：实验室低场核磁共振数据处理分析程序
- `Mrta.WellloggingDataPro`：核磁共振测井处理分析程序
- `Mrta.WellSiteDataPro`：井场（全直径岩心、井壁取心、岩屑）核磁共振扫描数据处理分析程序

Mrta.NMRStudio 作为平台的**开源测试代码**，当前阶段性成果集中在**数据层**，即测井数据格式的读写与转换。

现阶段提供一组可交互的 WPF 窗口，用于演示和验证 DLIS、WIS、LAS 2.0 三种测井数据格式的读取、写入、曲线处理与相互转换。

测试代码覆盖范围：

1. **数据层**（已实现）：测井数据格式读写与转换，当前支持 DLIS、WIS、LAS 2.0。
2. **核磁测井数据处理分析**（规划中）：【待确认：具体模块与发布时间】
3. **核磁实验数据处理分析**（规划中）：【待确认：具体模块与发布时间】
4. **其他低场核磁共振相关工作**（规划中）：【待确认】

本项目公开 Mrta.NMRStudio 的源码。底层实现（`BaseCommon`、`BaseAL`、`BaseIO`、`BasePar`）以**闭源程序集**形式通过 NuGet 统一分发，不包含在本仓库中，其使用受许可条款约束。

> 本仓库不包含任何真实测井样例数据。请自行准备合法授权的 `.dlis` / `.wis` / `.las` 文件。

---

## 2. 功能一览

以下为当前数据层已实现的功能，启动主窗口后可通过按钮打开：

| 入口 | 说明 |
| --- | --- |
| 测试 | 预留的 PEA 文件选择入口（当前未启用解析逻辑） |
| BaseIO 交互测试 | 数据模型一致性校验、属性双向绑定与通知验证、12 项功能自检 |
| CurveUtil 可视化测试 | 曲线截取、等间距重采样、指定深度点求值的可视化对比 |
| WISOperator 全功能测试 | WIS 文件头、曲线元数据和采样值的读取、编辑与写入工作副本 |
| LAS 2.0 读写器全功能测试 | LAS 文件信息、曲线列表、采样值、契约自检与曲线绘图 |
| DLIS 读写器全功能测试 | DLIS 文件信息、曲线信息、曲线读改写、Flow 参数、全量复制、自动测试 |
| 格式互转 DLIS / WIS / LAS | 选择曲线与参数，转换成目标格式并回读校验 |

---

## 3. 目录结构

当前目录结构对应已实现的数据层测试；后续核磁数据处理相关模块将按同类方式分组。

```text
Mrta.NMRStudio/
├── GeneralTests/      常规测试：基础功能自检与属性同步验证
├── DataTests/         数据测试：DLIS / WIS / LAS 读写器与格式互转引擎
├── AlgorithmTests/    算法测试：CurveUtil 曲线处理可视化
├── PlotTests/         绘图支持：基于 OxyPlot 的曲线与热力图绘制
├── MainWindow.xaml    主窗口与功能入口
└── Mrta.NMRStudio.Test.csproj     项目文件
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
| MRTALabAPI 1.1.3 | 闭源 NuGet 包 | 内含 `BaseCommon`、`BaseAL`、`BaseIO`、`BasePar` 四个程序集：`ObservableObject` 等通用类型、算法实现、数据契约与 DLIS / WIS / LAS 读写器、参数与模型类型 |

> 闭源程序集以**单一聚合包** `MRTALabAPI` 发布，在 NuGet 包管理器中搜索 **MRTALabAPI** 即可找到。在 `Mrta.NMRStudio.Test.csproj` 中以 `PackageReference` 引用，不要使用本地 DLL 路径或 `ProjectReference`。若使用内部 NuGet 镜像，按镜像地址配置即可，**不要把访问令牌提交进仓库**。

---

## 6. 快速开始

1. 克隆本仓库到本地，进入项目目录：

   ```bash
   cd MRTALabAPI/Mrta.NMRStudio
   ```

2. 在 NuGet 中搜索 **MRTALabAPI**，确认闭源包可见（公共源无需额外配置）。
3. 设置文件操作密钥与样例目录，推荐通过环境变量提供，避免写入源码或配置文件：

   ```powershell
   $env:MRTA_API_PASSWORD = "your-password"
   $env:MRTA_DLIS_SAMPLE_DIR = "C:\YourSamples\DLIS"
   $env:MRTA_LAS_SAMPLE_DIR = "C:\YourSamples\LAS\2.0"
   ```

   测试窗口的密钥输入框默认留空，可手动填写；不设置上述环境变量时，相关测试无法读取本地样例文件。

4. 还原并生成：

   ```bash
   dotnet restore Mrta.NMRStudio.Test.csproj
   dotnet build Mrta.NMRStudio.Test.csproj -c Release
   ```

5. 运行程序，在主窗口选择功能入口，再在对应窗口中打开本地样例文件。

> **许可证提示**：闭源程序集试用期 3 个月，长期使用需申请绑定硬件的正式许可证，申请方式见 [www.nmrlog.com](http://www.nmrlog.com)。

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

- 仅可通过官方 NuGet 源获取（`MRTALabAPI` 聚合包）；
- 禁止反编译、逆向工程或再分发；
- 试用期 3 个月，长期使用需申请绑定硬件的正式许可证；
- 商业使用需另行获得 MRT&A Lab 授权。

第三方依赖的许可信息见各依赖官方文档；`OxyPlot.Wpf` 采用 MIT 许可。

---

[返回仓库首页](../Readme.md)

**MRT&A Lab 磁共振技术与应用实验室**
