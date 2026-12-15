using Mrta.BaseCommon;
using Mrta.BaseIO.Base;
using Mrta.BaseIO.Log.Format_WIS;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Reflection;

namespace Mrta.NMRStudio.DataTests
{
    /// <summary>
    /// MRT&A Lab 磁共振技术与应用实验室
    /// WISOperator 可视化测试窗口的数据上下文：持有文件头绑定、曲线信息、曲线数值、Flow 列表与事件日志。
    /// Data context for the WISOperator visual test window: header binding, curve metadata, curve values,
    /// Flow names and the event log.
    /// </summary>
    internal sealed class WISOperatorTestViewModel : ObservableObject
    {
        private WisHeaderBinding? _header;
        private BaseCurve? _selectedCurve;
        private string _statusText = "尚未打开文件 / No file opened";
        private int _notificationCount;

        /// <summary>内部 WisHeader 的反射绑定对象 / Reflection-backed binding object for the internal WisHeader.</summary>
        public WisHeaderBinding? Header
        {
            get => _header;
            private set => SetField(ref _header, value);
        }

        /// <summary>曲线信息表数据 / Curve information table data.</summary>
        public ObservableCollection<CurveInfoRow> CurveInfos { get; } = new ObservableCollection<CurveInfoRow>();

        /// <summary>曲线名称列表 / Curve name list.</summary>
        public ObservableCollection<string> CurveNames { get; } = new ObservableCollection<string>();

        /// <summary>Flow 名称列表 / Flow name list.</summary>
        public ObservableCollection<string> FlowNames { get; } = new ObservableCollection<string>();

        /// <summary>当前选中曲线的数值表 / Value table of the currently selected curve.</summary>
        public ObservableCollection<ValueRow> ValueRows { get; } = new ObservableCollection<ValueRow>();

        /// <summary>带时间戳的事件日志 / Timestamped event log.</summary>
        public ObservableCollection<string> EventLog { get; } = new ObservableCollection<string>();

        /// <summary>当前被编辑的曲线对象，属性面板与其双向绑定 / Current curve bound two-way to the property editor.</summary>
        public BaseCurve? SelectedCurve
        {
            get => _selectedCurve;
            private set => SetField(ref _selectedCurve, value);
        }

        /// <summary>顶部状态文本 / Top status text.</summary>
        public string StatusText
        {
            get => _statusText;
            set => SetField(ref _statusText, value);
        }

        /// <summary>PropertyChanged 通知累计次数 / Cumulative PropertyChanged notification count.</summary>
        public int NotificationCount
        {
            get => _notificationCount;
            set => SetField(ref _notificationCount, value);
        }

        /// <summary>替换文件头绑定对象 / Replaces the header binding object.</summary>
        public void SetHeader(WisHeaderBinding? header)
        {
            Header = header;
        }

        /// <summary>替换当前曲线对象 / Replaces the currently selected curve.</summary>
        public void SetSelectedCurve(BaseCurve? curve)
        {
            SelectedCurve = curve;
        }

        /// <summary>追加一条事件日志（最新在最前） / Appends an event log entry (newest first).</summary>
        public void AddLog(string line)
        {
            EventLog.Insert(0, DateTime.Now.ToString("HH:mm:ss.fff", CultureInfo.InvariantCulture) + "  " + line);
            while (EventLog.Count > 300)
            {
                EventLog.RemoveAt(EventLog.Count - 1);
            }
        }

        /// <summary>清空日志并归零通知计数 / Clears the log and resets the notification counter.</summary>
        public void ClearLog()
        {
            EventLog.Clear();
            NotificationCount = 0;
        }
    }

    /// <summary>
    /// MRT&A Lab 磁共振技术与应用实验室
    /// WisHeader 反射绑定器：WISOperator 内部 wisHead 未公开，测试项目通过反射绑定真实 WisHeader 对象，
    /// 使界面编辑直接落到同一实例，并转发其属性变更通知。
    /// Reflection binder for the internal WisHeader: UI edits go directly to the same WisHeader instance
    /// held by WISOperator, and its property-change notifications are forwarded.
    /// </summary>
    internal sealed class WisHeaderBinding : INotifyPropertyChanged, IDisposable
    {
        private readonly object _header;
        private readonly Type _headerType;
        private readonly INotifyPropertyChanged? _notify;

        /// <summary>创建绑定器 / Creates the binder.</summary>
        public WisHeaderBinding(object header)
        {
            _header = header ?? throw new ArgumentNullException(nameof(header));
            _headerType = header.GetType();
            _notify = header as INotifyPropertyChanged;
            if (_notify != null)
            {
                _notify.PropertyChanged += OnHeaderPropertyChanged;
            }
        }

        /// <summary>属性变更事件 / Property changed event.</summary>
        public event PropertyChangedEventHandler? PropertyChanged;

        /// <summary>版本标识（定长 10 字符） / Version text (fixed 10 characters).</summary>
        public string VersionText
        {
            get => GetFixedText(nameof(WisHeader.Version), 10);
            set => SetFixedText(nameof(WisHeader.Version), value, 10, nameof(VersionText));
        }

        /// <summary>机器类型 / Machine type.</summary>
        public short MachineType
        {
            get => GetValue<short>(nameof(WisHeader.MachineType));
            set => SetValue(nameof(WisHeader.MachineType), value);
        }

        /// <summary>最大对象数 / Maximum object count.</summary>
        public short MaxObjectCount
        {
            get => GetValue<short>(nameof(WisHeader.MaxObjectCount));
            set => SetValue(nameof(WisHeader.MaxObjectCount), value);
        }

        /// <summary>当前对象数 / Current object count.</summary>
        public short ObjectCount
        {
            get => GetValue<short>(nameof(WisHeader.ObjectCount));
            set => SetValue(nameof(WisHeader.ObjectCount), value);
        }

        /// <summary>块长度 / Block length.</summary>
        public short BlockLength
        {
            get => GetValue<short>(nameof(WisHeader.BlockLength));
            set => SetValue(nameof(WisHeader.BlockLength), value);
        }

        /// <summary>入口表偏移 / Entry table offset.</summary>
        public int EntryOffset
        {
            get => GetValue<int>(nameof(WisHeader.EntryOffset));
            set => SetValue(nameof(WisHeader.EntryOffset), value);
        }

        /// <summary>数据区偏移 / Data area offset.</summary>
        public int DataOffset
        {
            get => GetValue<int>(nameof(WisHeader.DataOffset));
            set => SetValue(nameof(WisHeader.DataOffset), value);
        }

        /// <summary>文件大小 / File size.</summary>
        public int FileSize
        {
            get => GetValue<int>(nameof(WisHeader.FileSize));
            set => SetValue(nameof(WisHeader.FileSize), value);
        }

        /// <summary>创建时间 / Creation time.</summary>
        public int CreationTime
        {
            get => GetValue<int>(nameof(WisHeader.CreationTime));
            set => SetValue(nameof(WisHeader.CreationTime), value);
        }

        /// <summary>保留文本（定长 32 字符） / Reserved text (fixed 32 characters).</summary>
        public string ReservedText
        {
            get => GetFixedText(nameof(WisHeader.Reserved), 32);
            set => SetFixedText(nameof(WisHeader.Reserved), value, 32, nameof(ReservedText));
        }

        /// <summary>释放对内部对象通知的订阅 / Unsubscribes from the internal object.</summary>
        public void Dispose()
        {
            if (_notify != null)
            {
                _notify.PropertyChanged -= OnHeaderPropertyChanged;
            }
        }

        private PropertyInfo GetProperty(string name)
        {
            PropertyInfo? property = _headerType.GetProperty(name);
            if (property == null)
            {
                throw new MissingMemberException(_headerType.FullName, name);
            }
            return property;
        }

        private T GetValue<T>(string name)
        {
            object? value = GetProperty(name).GetValue(_header);
            return value == null ? default! : (T)Convert.ChangeType(value, typeof(T), CultureInfo.InvariantCulture);
        }

        private void SetValue<T>(string name, T value)
        {
            PropertyInfo property = GetProperty(name);
            object? converted = Convert.ChangeType(value, property.PropertyType, CultureInfo.InvariantCulture);
            property.SetValue(_header, converted);
            OnPropertyChanged(name);
        }

        private string GetFixedText(string name, int length)
        {
            if (GetProperty(name).GetValue(_header) is not char[] chars)
            {
                return string.Empty;
            }
            return new string(chars, 0, Math.Min(chars.Length, length)).TrimEnd('\0', ' ');
        }

        private void SetFixedText(string name, string? value, int length, string alias)
        {
            char[] chars = new char[length];
            string text = value ?? string.Empty;
            int count = Math.Min(text.Length, length);
            for (int i = 0; i < count; i++)
            {
                chars[i] = text[i];
            }
            GetProperty(name).SetValue(_header, chars);
            OnPropertyChanged(alias);
        }

        private void OnHeaderPropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            string? name = e.PropertyName;
            if (string.IsNullOrEmpty(name)) return;
            if (name == nameof(WisHeader.Version))
            {
                OnPropertyChanged(nameof(VersionText));
            }
            else if (name == nameof(WisHeader.Reserved))
            {
                OnPropertyChanged(nameof(ReservedText));
            }
            else
            {
                OnPropertyChanged(name);
            }
        }

        private void OnPropertyChanged(string name)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }

    /// <summary>
    /// MRT&A Lab 磁共振技术与应用实验室
    /// 曲线信息表格行：包装 WisCurve，表格编辑直接写回曲线对象并转发属性通知。
    /// Curve information grid row: wraps a WisCurve; cell edits write back to the curve and forward notifications.
    /// </summary>
    internal sealed class CurveInfoRow : ObservableObject
    {
        private readonly WisCurve _curve;

        /// <summary>用 WisCurve 创建表格行 / Creates a row from a WisCurve.</summary>
        public CurveInfoRow(WisCurve curve)
        {
            _curve = curve ?? throw new ArgumentNullException(nameof(curve));
            _curve.PropertyChanged += OnSourcePropertyChanged;
        }

        /// <summary>曲线编号 / Curve number.</summary>
        public int No
        {
            get => _curve.No;
            set { _curve.No = value; OnPropertyChanged(nameof(No)); }
        }

        /// <summary>曲线名称 / Curve name.</summary>
        public string Name
        {
            get => _curve.Name;
            set { _curve.Name = value; OnPropertyChanged(nameof(Name)); }
        }

        /// <summary>显示类型（按时间采样点数推断） / Display type inferred from the time sample count.</summary>
        public string DisplayType => _curve.TimeSampleCount > 1 ? "Wave" : "Curve";

        /// <summary>单位 / Unit.</summary>
        public string Unit
        {
            get => _curve.Unit;
            set { _curve.Unit = value; OnPropertyChanged(nameof(Unit)); }
        }

        /// <summary>RepCode / Representation code.</summary>
        public short RepCode => _curve.RepCode;

        /// <summary>RepCode 字节长度 / Code length.</summary>
        public short CodeLen => _curve.CodeLen;

        /// <summary>起始深度 / Top depth.</summary>
        public float TopDepth
        {
            get => _curve.TopDepth;
            set { _curve.TopDepth = value; OnPropertyChanged(nameof(TopDepth)); }
        }

        /// <summary>终止深度 / Bottom depth.</summary>
        public float BottomDepth
        {
            get => _curve.BottomDepth;
            set { _curve.BottomDepth = value; OnPropertyChanged(nameof(BottomDepth)); }
        }

        /// <summary>深度间距 / Depth spacing.</summary>
        public float DepthSpacing
        {
            get => _curve.DepthSpacing;
            set { _curve.DepthSpacing = value; OnPropertyChanged(nameof(DepthSpacing)); }
        }

        /// <summary>深度采样点数 / Depth sample count.</summary>
        public int DepthSampleCount
        {
            get => _curve.DepthSampleCount;
            set { _curve.DepthSampleCount = value; OnPropertyChanged(nameof(DepthSampleCount)); }
        }

        /// <summary>时间采样点数 / Time sample count.</summary>
        public int TimeSampleCount
        {
            get => _curve.TimeSampleCount;
            set { _curve.TimeSampleCount = value; OnPropertyChanged(nameof(TimeSampleCount)); }
        }

        /// <summary>时间起点 / Time begin.</summary>
        public float TimeBegin
        {
            get => _curve.TimeBegin;
            set { _curve.TimeBegin = value; OnPropertyChanged(nameof(TimeBegin)); }
        }

        /// <summary>时间间距 / Time spacing.</summary>
        public float TimeSpacing
        {
            get => _curve.TimeSpacing;
            set { _curve.TimeSpacing = value; OnPropertyChanged(nameof(TimeSpacing)); }
        }

        /// <summary>别名 / Alias name.</summary>
        public string AliasName => _curve.AliasName;

        /// <summary>单位别名 / Alias unit.</summary>
        public string AliasUnit => _curve.AliasUnit;

        private void OnSourcePropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            string? name = e.PropertyName;
            if (string.IsNullOrEmpty(name)) return;
            OnPropertyChanged(name);
            if (name == nameof(BaseCurve.DepthSampleCount) || name == nameof(BaseCurve.TimeSampleCount))
            {
                OnPropertyChanged(nameof(DisplayType));
            }
        }
    }

    /// <summary>
    /// MRT&A Lab 磁共振技术与应用实验室
    /// 数值表格行：显示一个深度点的值，编辑时把新值写回展平数组对应位置。
    /// Value grid row: shows one depth sample and writes edits back into the flattened array.
    /// </summary>
    internal sealed class ValueRow : ObservableObject
    {
        private readonly Action<float>? _onValueChanged;
        private float _value;

        /// <summary>创建数值行 / Creates a value row.</summary>
        public ValueRow(int index, double depth, float value, Action<float>? onValueChanged)
        {
            Index = index;
            Depth = depth;
            _value = value;
            _onValueChanged = onValueChanged;
        }

        /// <summary>序号 / Row index.</summary>
        public int Index { get; }

        /// <summary>深度（米） / Depth in metres.</summary>
        public double Depth { get; }

        /// <summary>采样值 / Sample value.</summary>
        public float Value
        {
            get => _value;
            set
            {
                if (SetField(ref _value, value))
                {
                    _onValueChanged?.Invoke(value);
                }
            }
        }
    }

    /// <summary>
    /// MRT&A Lab 磁共振技术与应用实验室
    /// 测试用列式数值表，实现 ITable，用于验证 WriteTable 的实际返回状态。
    /// Minimal ITable implementation used to verify the current WriteTable return status.
    /// </summary>
    internal sealed class TestTable : ITable
    {
        /// <summary>创建表格 / Creates the table.</summary>
        public TestTable(string name, string[] columnNames, float[][] columns)
        {
            Name = name;
            ColumnNames = columnNames;
            Columns = columns;
        }

        /// <summary>表名 / Table name.</summary>
        public string Name { get; set; }

        /// <summary>列名 / Column names.</summary>
        public IReadOnlyList<string> ColumnNames { get; }

        /// <summary>按列存储的值 / Column-oriented values.</summary>
        public IReadOnlyList<float[]> Columns { get; }
    }
}
