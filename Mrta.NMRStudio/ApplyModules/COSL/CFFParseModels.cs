using System.Collections.ObjectModel;
using Mrta.BaseCommon;
using Mrta.BaseIO.Base;

namespace Mrta.NMRStudio.ApplyModules.COSL
{
    /// <summary>
    /// MRT&A Lab 磁共振技术与应用实验室
    /// COSL CFF 解析模块的曲线勾选行：一条 CFF 曲线及其中文说明、类型、采样信息。
    /// COSL CFF parse module curve-selection row: one CFF curve with its description, type and sampling info.
    /// </summary>
    /// <remarks>
    /// 变更记录 / Change log:
    /// 2026-12-13 新增。
    /// Added on 2026-12-13.
    /// </remarks>
    public class CffParseCurveRow : ObservableObject
    {
        private bool _isSelected;
        private string _name = string.Empty;
        private string _alias = string.Empty;
        private string _unit = string.Empty;
        private LoggingDataType _dataType;
        private int _depthCount;
        private int _timeCount;
        private string _note = string.Empty;

        /// <summary>是否勾选写入工区 / Whether to write this curve to the workspace.</summary>
        public bool IsSelected
        {
            get => _isSelected;
            set => SetField(ref _isSelected, value);
        }

        /// <summary>曲线名 / Curve name.</summary>
        public string Name
        {
            get => _name;
            set => SetField(ref _name, value);
        }

        /// <summary>别名 / Alias.</summary>
        public string Alias
        {
            get => _alias;
            set => SetField(ref _alias, value);
        }

        /// <summary>单位 / Unit.</summary>
        public string Unit
        {
            get => _unit;
            set => SetField(ref _unit, value);
        }

        /// <summary>数据类型 / Data type.</summary>
        public LoggingDataType DataType
        {
            get => _dataType;
            set => SetField(ref _dataType, value);
        }

        /// <summary>深度采样点数 / Depth sample count.</summary>
        public int DepthCount
        {
            get => _depthCount;
            set => SetField(ref _depthCount, value);
        }

        /// <summary>时间/分量采样点数 / Time or component sample count.</summary>
        public int TimeCount
        {
            get => _timeCount;
            set => SetField(ref _timeCount, value);
        }

        /// <summary>说明 / Note.</summary>
        public string Note
        {
            get => _note;
            set => SetField(ref _note, value);
        }
    }

    /// <summary>
    /// MRT&A Lab 磁共振技术与应用实验室
    /// COSL CFF 解析模块配置：源文件、输出格式、工区文件与勾选曲线集合。
    /// COSL CFF parse module configuration: source file, output format, workspace file and selected curves.
    /// </summary>
    public class CffParseConfig : ObservableObject
    {
        private string _sourceFile = string.Empty;
        private string _outputFormat = "mrta";
        private string _workspaceFile = string.Empty;

        /// <summary>CFF 源文件路径 / CFF source file path.</summary>
        public string SourceFile
        {
            get => _sourceFile;
            set => SetField(ref _sourceFile, value);
        }

        /// <summary>输出格式（mrta / dlis / wis）/ Output format.</summary>
        public string OutputFormat
        {
            get => _outputFormat;
            set => SetField(ref _outputFormat, value);
        }

        /// <summary>工区文件路径 / Workspace file path.</summary>
        public string WorkspaceFile
        {
            get => _workspaceFile;
            set => SetField(ref _workspaceFile, value);
        }

        /// <summary>扫描得到的曲线集合 / Scanned curves.</summary>
        public ObservableCollection<CffParseCurveRow> Curves { get; } = new ObservableCollection<CffParseCurveRow>();
    }
}
