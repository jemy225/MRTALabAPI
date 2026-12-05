<!-- 封面：不显示"封面"字样，仅呈现标题、版本、日期、作者。 -->

## BasePar 参数与模型程序集

文档版本：2026.12.05

日期：2026-12-05

作者：MRT&A Lab 磁共振技术与应用实验室

| 项目 | 内容 |
| :--- | :--- |
| 版权 | MRT&A Lab 磁共振技术与应用实验室 |
| 文档对应工程 | `BasePar.csproj` |
| 根命名空间 | `Mrta.BasePar` |
| 目标框架 | `net10.0-windows8.0` |
| 文档性质 | 闭源程序集 API 使用说明（公开副本） |
| 源码范围 | 1 个源文件 / 1 个命名空间 / 1 个类型 |

本文档只描述 `BasePar` 工程源码中可确认的类型与成员。无法从源码确认的内容一律标注【待确认】。

<div style="page-break-after: always;"></div>

# 目录

- [1. 项目结构与依赖关系](#1-项目结构与依赖关系)
  - [1.1 项目清单](#11-项目清单)
  - [1.2 调用关系图](#12-调用关系图)
  - [1.3 内部调用链](#13-内部调用链)
  - [1.4 尚未实现的功能](#14-尚未实现的功能)
- [2. 项目详细功能](#2-项目详细功能)
  - [2.1 Mrta.BasePar](#21-mrtabasepar)
- [3. 使用规范和示例](#3-使用规范和示例)
  - [3.1 安装与引用](#31-安装与引用)
  - [3.2 典型工作流](#32-典型工作流)
  - [3.3 注意事项](#33-注意事项)
- [4. 测试记录](#4-测试记录)
- [更新日志](#更新日志)

<div style="page-break-after: always;"></div>

# 1. 项目结构与依赖关系

## 1.1 项目清单

下表列出解决方案中的非测试工程。测试工程不列入。

| 工程 | 目标框架 | 角色 |
| :--- | :--- | :--- |
| `BaseCommon` | `net10.0-windows8.0` | 通用 `INotifyPropertyChanged` 基类 |
| `BaseIO` | `net10.0-windows8.0` | 测井数据契约、工具与格式读写 |
| `BaseAL` | `net10.0-windows8.0` | 当前为占位工程 |
| `BasePar` | `net10.0-windows8.0` | 当前为占位工程 |

`BasePar` 不声明任何 `ProjectReference` 或 `PackageReference`，也没有对外暴露可调用的功能。

## 1.2 调用关系图

```mermaid
graph LR
    PAR["Mrta.BasePar"]
    EMPTY["Class1（空占位类）"]
    PAR --> EMPTY
```

图1：Mrta.BasePar 内部组成

## 1.3 内部调用链

当前源码内不存在实际调用链。唯一的类型 `Class1` 无成员、无依赖【待确认：后续参数与模型模块的实现计划】。

## 1.4 尚未实现的功能

- 参数与模型类型尚未实现【待确认：具体类型与发布时间】。
- 对外 API 尚未定义【待确认】。

<div style="page-break-after: always;"></div>

# 2. 项目详细功能

## 2.1 Mrta.BasePar

### 2.1.1 类列表

| 类名 | 职责 | 公开成员数 |
| :--- | :--- | :--- |
| `Class1` | 占位类，当前无实现 | 0 |

### 2.1.2 类间调用关系

本命名空间仅有一个类型，不存在类间调用。

### 2.1.3 Class1 使用说明

`public class Class1`

命名空间：`Mrta.BasePar`。源码：`Class1.cs`。

职责：Visual Studio 生成工程时默认的占位类，当前没有字段、属性或方法，不提供任何业务功能。

#### 成员一览

| 成员 | 签名 | 可见性 | 功能 |
| :--- | :--- | :--- | :--- |
| 隐式构造函数 | `Class1()` | public | 由编译器生成，无自定义逻辑 |

源码中不存在显式声明的属性或方法。

```csharp
using Mrta.BasePar;

// 当前仅能实例化占位类，无业务 API 可用
var placeholder = new Class1();
```

<div style="page-break-after: always;"></div>

# 3. 使用规范和示例

## 3.1 安装与引用

`BasePar` 通过 NuGet 聚合包 `MRTALabAPI` 分发。在消费工程中以 `PackageReference` 引用：

```xml
<PackageReference Include="MRTALabAPI" Version="1.1.3" />
```

包内同时包含 `BaseCommon`、`BaseIO`、`BaseAL`，无需单独引用。

## 3.2 典型工作流

当前版本没有可调用的参数或模型 API，暂无典型工作流【待确认：后续模块的使用流程】。

## 3.3 注意事项

- `Class1` 为占位类型，不应在业务代码中依赖。
- 程序集虽已加密加壳并随 NuGet 包发布，但当前不提供功能。
- 类的注释第一行保留版权信息「MRT&A Lab 磁共振技术与应用实验室」（后续新增类型时遵循）。

<div style="page-break-after: always;"></div>

# 4. 测试记录

| 日期 | 测试项 | 结果 | 备注 |
| :--- | :--- | :--- | :--- |
| 2026-12-05 | 公开副本文档与源码一致性核对 | 通过 | 依据 `Class1.cs` 逐成员核对 |
| 2026-12-05 | 主工作区 Release 重新生成 | 通过 | 0 错误 / 43 个既有警告（全解决方案） |

<div style="page-break-after: always;"></div>

# 更新日志

| 日期 | 变更章节 | 内容摘要 | 对应代码文件 |
| :--- | :--- | :--- | :--- |
| 2026-12-05 | 全文 | 公开副本首次生成，依据 `Class1.cs` | `Class1.cs` |

**MRT&A Lab 磁共振技术与应用实验室**
