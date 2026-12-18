<!-- 封面：不显示"封面"字样，仅呈现标题、版本、日期、作者。Cover: no "封面" caption; title/version/date/author only. -->

## BaseCommon 通用基础类型

文档版本：2026.12.18

日期：2026-12-18

作者：MRT&A Lab 磁共振技术与应用实验室

| 项目 | 内容 |
| :--- | :--- |
| 版权 | MRT&A Lab 磁共振技术与应用实验室 |
| 文档对应工程 | `BaseCommon.csproj` |
| 根命名空间 | `Mrta.BaseCommon` |
| 目标框架 | `net10.0` |
| 文档性质 | 项目说明 |
| 源码范围 | 1 个源文件 / 1 个命名空间 / 1 个类型 |

本文档只描述 `BaseCommon` 工程源码中可确认的类型与成员。本工程是解决方案依赖链的最底层，只提供 `ObservableObject` 一个通用基类，不含测井数据契约与算法。

<div style="page-break-after: always;"></div>

# 目录

<!-- TOC_START -->
<table class="doc-toc" style="width: 100%; border-collapse: collapse; font-size: 10pt;">
<tr><td style="font-weight: bold;padding-top: 2pt; padding-bottom: 2pt; white-space: nowrap;"><a href="#1-项目结构与依赖关系" style="color: inherit; text-decoration: none;">1. 项目结构与依赖关系</a></td><td style="width: 100%; border-bottom: 1px dotted #999; padding: 0 6pt 3pt 6pt;"></td></tr>
<tr><td style="padding-left: 14pt;padding-top: 2pt; padding-bottom: 2pt; white-space: nowrap;"><a href="#11-项目清单" style="color: inherit; text-decoration: none;">1.1 项目清单</a></td><td style="width: 100%; border-bottom: 1px dotted #999; padding: 0 6pt 3pt 6pt;"></td></tr>
<tr><td style="padding-left: 14pt;padding-top: 2pt; padding-bottom: 2pt; white-space: nowrap;"><a href="#12-调用关系图" style="color: inherit; text-decoration: none;">1.2 调用关系图</a></td><td style="width: 100%; border-bottom: 1px dotted #999; padding: 0 6pt 3pt 6pt;"></td></tr>
<tr><td style="padding-left: 14pt;padding-top: 2pt; padding-bottom: 2pt; white-space: nowrap;"><a href="#13-内部调用链" style="color: inherit; text-decoration: none;">1.3 内部调用链</a></td><td style="width: 100%; border-bottom: 1px dotted #999; padding: 0 6pt 3pt 6pt;"></td></tr>
<tr><td style="font-weight: bold;padding-top: 2pt; padding-bottom: 2pt; white-space: nowrap;"><a href="#2-详细内容" style="color: inherit; text-decoration: none;">2. 详细内容</a></td><td style="width: 100%; border-bottom: 1px dotted #999; padding: 0 6pt 3pt 6pt;"></td></tr>
<tr><td style="padding-left: 14pt;padding-top: 2pt; padding-bottom: 2pt; white-space: nowrap;"><a href="#21-mrtabasecommon" style="color: inherit; text-decoration: none;">2.1 Mrta.BaseCommon</a></td><td style="width: 100%; border-bottom: 1px dotted #999; padding: 0 6pt 3pt 6pt;"></td></tr>
<tr><td style="font-weight: bold;padding-top: 2pt; padding-bottom: 2pt; white-space: nowrap;"><a href="#3-使用规范和示例" style="color: inherit; text-decoration: none;">3. 使用规范和示例</a></td><td style="width: 100%; border-bottom: 1px dotted #999; padding: 0 6pt 3pt 6pt;"></td></tr>
<tr><td style="padding-left: 14pt;padding-top: 2pt; padding-bottom: 2pt; white-space: nowrap;"><a href="#31-安装与引用" style="color: inherit; text-decoration: none;">3.1 安装与引用</a></td><td style="width: 100%; border-bottom: 1px dotted #999; padding: 0 6pt 3pt 6pt;"></td></tr>
<tr><td style="padding-left: 14pt;padding-top: 2pt; padding-bottom: 2pt; white-space: nowrap;"><a href="#32-典型工作流" style="color: inherit; text-decoration: none;">3.2 典型工作流</a></td><td style="width: 100%; border-bottom: 1px dotted #999; padding: 0 6pt 3pt 6pt;"></td></tr>
<tr><td style="padding-left: 14pt;padding-top: 2pt; padding-bottom: 2pt; white-space: nowrap;"><a href="#33-注意事项" style="color: inherit; text-decoration: none;">3.3 注意事项</a></td><td style="width: 100%; border-bottom: 1px dotted #999; padding: 0 6pt 3pt 6pt;"></td></tr>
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

`BaseCommon.csproj` 不声明任何 `ProjectReference` 或 `PackageReference`，是依赖链的底层。`BaseIO`、`BaseAL`、`BasePar` 均通过 `ProjectReference` 引用本工程。

## 1.2 调用关系图

```mermaid
graph LR
    subgraph COMMON["Mrta.BaseCommon"]
        OC["ObservableObject"]
        PE["PropertyChanged 事件"]
    end

    subgraph CONSUMER["解决方案内消费者"]
        BC["BaseIO.BaseCurve"]
        PAR["BasePar 参数类"]
        VM["Mrta.NMRStudio ViewModels"]
    end

    OC --> PE
    BC --> OC
    PAR --> OC
    VM --> OC
```

图 1：BaseCommon 内部成员与对外被调用关系图

图中只绘制 `BaseCommon` 工程内的类型及其解决方案内的直接消费者。消费者节点不属于本工程，仅用于说明继承来源。

## 1.3 内部调用链

- 属性更新：`调用方属性 setter` → `ObservableObject.SetField<T>` → `ObservableObject.OnPropertyChanged` → `PropertyChanged 事件`。
- 主动通知：`调用方` → `ObservableObject.OnPropertyChanged` → `PropertyChanged 事件`。

# 2. 详细内容

## 2.1 Mrta.BaseCommon

### 2.1.1 类列表

| 类名 | 职责 | 公开成员数 |
| :--- | :--- | :--- |
| `ObservableObject` | 可通知对象基类，提供 `INotifyPropertyChanged` 实现与属性更新辅助 | 3 |

### 2.1.2 类之间的调用关系

```mermaid
graph LR
    SF["SetField&lt;T&gt;"] --> OPC["OnPropertyChanged"]
    OPC --> PC["PropertyChanged 事件"]
    CALLER["派生类属性 setter"] --> SF
    CALLER --> OPC
```

图 2：ObservableObject 成员调用关系图

本命名空间仅有一个类型，不存在类间调用；上图展示的是该类型内部的通知链路。

### 2.1.3 各类使用说明

各成员表格的「可见性」列按源码标注，覆盖 public / protected。

**`ObservableObject`（抽象类，public）**

`public abstract class ObservableObject : INotifyPropertyChanged`。命名空间 `Mrta.BaseCommon`，源码 `ObservableObject.cs`。

职责：作为需要属性变更通知的类型的基类。

| 成员 | 签名 | 可见性 | 功能 | 参数 | 返回值 | 异常 |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `PropertyChanged` | `event PropertyChangedEventHandler?` | public | 属性值变更时触发 | 事件参数 `PropertyChangedEventArgs` | 无 | 无 |
| `OnPropertyChanged` | `void OnPropertyChanged([CallerMemberName] string? propertyName = null)` | protected virtual | 主动触发变更通知 | `propertyName` 为变更属性名，可省略 | 无 | 无 |
| `SetField<T>` | `bool SetField<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)` | protected | 值变化时更新字段并通知 | `field` 为字段引用，`value` 为新值，`propertyName` 可省略 | `true` 表示已变化并通知，`false` 表示未变化 | 无 |

`PropertyChanged` 事件发生在使用 `SetField<T>` 更新属性或显式调用 `OnPropertyChanged` 时，供 WPF 绑定或其他监听方订阅。无订阅者时触发安全返回。

```csharp
using Mrta.BaseCommon;

public sealed class Sample : ObservableObject
{
    // 订阅基类事件，观察属性变更通知
    public void Watch()
    {
        PropertyChanged += (_, e) => System.Console.WriteLine(e.PropertyName);
    }
}
```

`OnPropertyChanged` 为 `protected virtual`，只能在派生类内部调用，可通过 `override` 扩展通知逻辑。`propertyName` 省略时由编译器通过 `CallerMemberName` 自动填充调用方名称。

```csharp
using Mrta.BaseCommon;

public sealed class Sample : ObservableObject
{
    private string _name = string.Empty;

    public string Name
    {
        get { return _name; }
        set { _name = value; OnPropertyChanged(); } // 自动填入 "Name"
    }
}
```

`SetField<T>` 使用 `EqualityComparer<T>.Default` 比较新旧值：相等时直接返回 `false`，不触发通知；不等时更新字段、调用 `OnPropertyChanged` 并返回 `true`。引用类型按 `Equals` 判定。

```csharp
using Mrta.BaseCommon;

public sealed class Sample : ObservableObject
{
    private int _depth;

    public int Depth
    {
        get { return _depth; }
        set { SetField(ref _depth, value); } // 相同值不触发通知
    }
}
```

<div style="page-break-after: always;"></div>

# 3. 使用规范和示例

## 3.1 安装与引用

在消费工程中引用 `BaseCommon.csproj`，或通过 NuGet 聚合包 `MRTALabAPI` 引用。本工程无外部依赖，可独立使用。

```xml
<PackageReference Include="MRTALabAPI" Version="x.y.z" />
```

## 3.2 典型工作流

1. 让视图模型或参数类继承 `ObservableObject`。
2. 用公开属性承载状态，通过 `SetField<T>` 赋值并触发变更通知。
3. 需要在非 setter 场景强制刷新时调用 `OnPropertyChanged()`。
4. WPF 页面直接绑定公开属性，基类事件负责通知 UI 更新。

```csharp
using Mrta.BaseCommon;

public sealed class CurveViewModel : ObservableObject
{
    private string _name = string.Empty;

    public string Name
    {
        get { return _name; }
        set { SetField(ref _name, value); }
    }
}
```

## 3.3 注意事项

- `ObservableObject` 为 `abstract`，不能直接实例化。
- `OnPropertyChanged` 与 `SetField<T>` 均为 `protected`，只能在派生类内部调用。
- `SetField<T>` 使用 `EqualityComparer<T>.Default` 比较，引用类型按 `Equals` 判定。
- 类的注释第一行保留版权信息「MRT&A Lab 磁共振技术与应用实验室」。
