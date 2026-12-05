<!-- 封面：不显示"封面"字样，仅呈现标题、版本、日期、作者。 -->

## BaseCommon 通用基础类型

文档版本：2026.12.05

日期：2026-12-05

作者：MRT&A Lab 磁共振技术与应用实验室

| 项目 | 内容 |
| :--- | :--- |
| 版权 | MRT&A Lab 磁共振技术与应用实验室 |
| 文档对应工程 | `BaseCommon.csproj` |
| 根命名空间 | `Mrta.BaseCommon` |
| 目标框架 | `net10.0-windows8.0` |
| 文档性质 | 闭源程序集 API 使用说明（公开副本） |
| 源码范围 | 1 个源文件 / 1 个命名空间 / 1 个类型 |

本文档只描述 `BaseCommon` 工程源码中可确认的类型与成员。无法从源码确认的内容一律标注【待确认】。

<div style="page-break-after: always;"></div>

# 目录

- [1. 项目结构与依赖关系](#1-项目结构与依赖关系)
  - [1.1 项目清单](#11-项目清单)
  - [1.2 调用关系图](#12-调用关系图)
  - [1.3 内部调用链](#13-内部调用链)
  - [1.4 尚未实现的功能](#14-尚未实现的功能)
- [2. 项目详细功能](#2-项目详细功能)
  - [2.1 Mrta.BaseCommon](#21-mrtabasecommon)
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

`BaseCommon` 不声明任何 `ProjectReference` 或 `PackageReference`，是依赖链的底层。

## 1.2 调用关系图

```mermaid
graph LR
    OC["ObservableObject"]
    BC["BaseCurve"]
    VM["Mrta.NMRStudio ViewModels"]
    OC --> BC
    OC --> VM
```

图1：BaseCommon 对外被调用关系

## 1.3 内部调用链

1. `调用方属性 setter → ObservableObject.SetField<T> → ObservableObject.OnPropertyChanged → PropertyChanged 事件`
2. `调用方 → ObservableObject.OnPropertyChanged → PropertyChanged 事件`

## 1.4 尚未实现的功能

`BaseCommon` 源码范围内未声明其他待实现项【待确认：后续是否扩展通用类型】。

<div style="page-break-after: always;"></div>

# 2. 项目详细功能

## 2.1 Mrta.BaseCommon

### 2.1.1 类列表

| 类名 | 职责 | 公开成员数 |
| :--- | :--- | :--- |
| `ObservableObject` | 可通知对象基类，提供 `INotifyPropertyChanged` 实现与属性更新辅助 | 3 |

### 2.1.2 类间调用关系

本命名空间仅有一个类型，不存在类间调用。

### 2.1.3 ObservableObject 使用说明

`public abstract class ObservableObject : INotifyPropertyChanged`

命名空间：`Mrta.BaseCommon`。源码：`ObservableObject.cs`。

职责：作为需要属性变更通知的类型的基类。事件与方法来自 `BaseCurve` 的抽离，行为不变。

#### 成员一览

| 成员 | 签名 | 可见性 | 功能 |
| :--- | :--- | :--- | :--- |
| `PropertyChanged` | `event PropertyChangedEventHandler?` | public | 属性值变更时触发 |
| `OnPropertyChanged` | `void OnPropertyChanged(string? propertyName = null)` | protected virtual | 主动触发变更通知 |
| `SetField<T>` | `bool SetField<T>(ref T field, T value, string? propertyName = null)` | protected | 值变化时更新字段并通知 |

**`PropertyChanged` 事件**

- 签名：`public event PropertyChangedEventHandler? PropertyChanged;`
- 功能：属性值变更时发生，供 WPF 绑定或其他监听方订阅。
- 参数：事件参数为 `PropertyChangedEventArgs`，其 `PropertyName` 为变更的属性名。
- 返回值：无。
- 异常：源码未声明抛出异常。

```csharp
using Mrta.BaseCommon;

public sealed class Sample : ObservableObject
{
    // 订阅基类事件，观察属性变更通知
    public void Watch()
    {
        PropertyChanged += (_, e) => Console.WriteLine($"changed: {e.PropertyName}");
    }
}
```

**`OnPropertyChanged` 方法**

- 签名：`protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)`
- 功能：触发 `PropertyChanged` 事件。可通过 `override` 扩展通知逻辑。
- 参数：`propertyName` 为发生变更的属性名；省略时由编译器通过 `CallerMemberName` 自动填充调用方名称。
- 返回值：无。
- 异常：源码未声明抛出异常；无订阅者时安全返回。

```csharp
using Mrta.BaseCommon;

public sealed class Sample : ObservableObject
{
    private string _name = string.Empty;

    public string Name
    {
        get => _name;
        set
        {
            _name = value;
            OnPropertyChanged(); // 自动填入 "Name"
        }
    }
}
```

**`SetField<T>` 方法**

- 签名：`protected bool SetField<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)`
- 功能：仅在值确实变化时更新字段并触发通知，避免无意义的刷新。
- 参数：`field` 为待更新字段的引用；`value` 为新值；`propertyName` 由编译器自动填充。
- 返回值：`true` 表示值发生变化并已通知，`false` 表示新旧值相等、未做任何修改。
- 异常：源码未声明抛出异常。

```csharp
using Mrta.BaseCommon;

public sealed class Sample : ObservableObject
{
    private int _depth;

    public int Depth
    {
        get => _depth;
        set => SetField(ref _depth, value); // 相同值不触发通知
    }
}
```

<div style="page-break-after: always;"></div>

# 3. 使用规范和示例

## 3.1 安装与引用

`BaseCommon` 通过 NuGet 聚合包 `MRTALabAPI` 分发。在消费工程中以 `PackageReference` 引用：

```xml
<PackageReference Include="MRTALabAPI" Version="1.1.3" />
```

包内同时包含 `BaseIO`、`BaseAL`、`BasePar`，无需单独引用。

## 3.2 典型工作流

1. 让视图模型继承 `ObservableObject`。
2. 用私有字段保存状态，公开属性通过 `SetField<T>` 赋值。
3. 需要在非 setter 场景强制刷新时调用 `OnPropertyChanged()`。
4. WPF 页面直接绑定公开属性，基类事件负责通知 UI 更新。

```csharp
using Mrta.BaseCommon;

public sealed class CurveViewModel : ObservableObject
{
    private string _name = string.Empty;

    public string Name
    {
        get => _name;
        set => SetField(ref _name, value);
    }
}
```

## 3.3 注意事项

- `ObservableObject` 为 `abstract`，不能直接实例化。
- `OnPropertyChanged` 与 `SetField<T>` 均为 `protected`，只能在派生类内部调用。
- 私有字段保持 `_PascalCase` 命名风格（如 `_Name`），与实验室既有代码一致。
- `SetField<T>` 使用 `EqualityComparer<T>.Default` 比较，引用类型按 `Equals` 判定。
- 类的注释第一行保留版权信息「MRT&A Lab 磁共振技术与应用实验室」。

<div style="page-break-after: always;"></div>

# 4. 测试记录

| 日期 | 测试项 | 结果 | 备注 |
| :--- | :--- | :--- | :--- |
| 2026-12-05 | 公开副本文档与源码一致性核对 | 通过 | 依据 `ObservableObject.cs` 逐成员核对 |
| 2026-12-05 | 主工作区 Release 重新生成 | 通过 | 0 错误 / 43 个既有警告（全解决方案） |

<div style="page-break-after: always;"></div>

# 更新日志

| 日期 | 变更章节 | 内容摘要 | 对应代码文件 |
| :--- | :--- | :--- | :--- |
| 2026-12-05 | 全文 | 公开副本首次生成，依据 `ObservableObject.cs` | `ObservableObject.cs` |

**MRT&A Lab 磁共振技术与应用实验室**
