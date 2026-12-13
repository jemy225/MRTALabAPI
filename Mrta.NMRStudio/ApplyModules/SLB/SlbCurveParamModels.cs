using System.Collections.Generic;
using Mrta.BaseCommon;
using Mrta.BaseIO.Base;

namespace Mrta.NMRStudio.ApplyModules.SLB
{
    /// <summary>
    /// MRT&A Lab 磁共振技术与应用实验室
    /// SLB 公共曲线/参数行模型：供数据解析、回波预处理及后续模块的「曲线与参数」页复用。
    /// 继承 ObservableObject，供复选框与输出名称双向绑定。
    /// </summary>
    public sealed class SlbCurveRow : ObservableObject
    {
        private bool _IsSelected;
        /// <summary>是否勾选（写入工区）。</summary>
        public bool IsSelected
        {
            get { return _IsSelected; }
            set { SetField(ref _IsSelected, value); }
        }

        private int _No;
        /// <summary>序号。</summary>
        public int No
        {
            get { return _No; }
            set { SetField(ref _No, value); }
        }

        private string _Name = string.Empty;
        /// <summary>曲线名称。</summary>
        public string Name
        {
            get { return _Name; }
            set { SetField(ref _Name, value ?? string.Empty); }
        }

        private string _OutputName = string.Empty;
        /// <summary>输出名称（写入工区时改名）。</summary>
        public string OutputName
        {
            get { return _OutputName; }
            set { SetField(ref _OutputName, value ?? string.Empty); }
        }

        private string _Unit = string.Empty;
        /// <summary>单位。</summary>
        public string Unit
        {
            get { return _Unit; }
            set { SetField(ref _Unit, value ?? string.Empty); }
        }

        private int _DepthSampleCount;
        /// <summary>深度采样点数。</summary>
        public int DepthSampleCount
        {
            get { return _DepthSampleCount; }
            set { SetField(ref _DepthSampleCount, value); }
        }

        private int _TimeSampleCount = 1;
        /// <summary>时间采样点数（一维为 1）。</summary>
        public int TimeSampleCount
        {
            get { return _TimeSampleCount; }
            set { SetField(ref _TimeSampleCount, value); }
        }

        private double _TopDepth;
        /// <summary>顶深（m）。</summary>
        public double TopDepth
        {
            get { return _TopDepth; }
            set { SetField(ref _TopDepth, value); }
        }

        private double _BottomDepth;
        /// <summary>底深（m）。</summary>
        public double BottomDepth
        {
            get { return _BottomDepth; }
            set { SetField(ref _BottomDepth, value); }
        }

        private double _DepthSpacing;
        /// <summary>深度间隔（m）。</summary>
        public double DepthSpacing
        {
            get { return _DepthSpacing; }
            set { SetField(ref _DepthSpacing, value); }
        }

        /// <summary>数据类型（Curve / Wave / Array），用于复制时选择读写入口。</summary>
        public LoggingDataType DataType { get; set; } = LoggingDataType.Curve;

        /// <summary>探头数量（Array 使用）。</summary>
        public int ArrayCount { get; set; } = 1;

        /// <summary>曲线类型显示文本：一维（Curve）/ 二维（Wave、Array）。</summary>
        public string CurveType
        {
            get { return DataType == LoggingDataType.Curve ? "一维" : "二维"; }
        }

        /// <summary>原始曲线对象（含完整属性），供信息框逐项显示。</summary>
        public ICurve? Source { get; set; }
    }

    /// <summary>
    /// MRT&A Lab 磁共振技术与应用实验室
    /// SLB 公共参数行模型：供各模块「曲线与参数」页参数表复用。
    /// </summary>
    public sealed class SlbParamRow : ObservableObject
    {
        private bool _IsSelected;
        /// <summary>是否勾选（写入工区）。</summary>
        public bool IsSelected
        {
            get { return _IsSelected; }
            set { SetField(ref _IsSelected, value); }
        }

        private string _Name = string.Empty;
        /// <summary>参数名称。</summary>
        public string Name
        {
            get { return _Name; }
            set { SetField(ref _Name, value ?? string.Empty); }
        }
    }
}
