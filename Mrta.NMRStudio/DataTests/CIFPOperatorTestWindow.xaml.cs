using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;
using Mrta.BaseIO.Base;
using Mrta.BaseIO.Log.Format_CIFP;
using Mrta.BaseIO.MRTAIO;
using OxyPlot;
using OxyPlot.Axes;
using OxyPlot.Series;

namespace Mrta.NMRStudio.DataTests
{
    /// <summary>
    /// MRT&A Lab 磁共振技术与应用实验室
    /// CIFP 测井数据读写测试窗口：文件信息、曲线信息表、Flow 表、曲线绘图、写副本回读与转 MRTA。
    /// </summary>
    public partial class CIFPOperatorTestWindow : Window
    {
        private const string DefaultPassword = "mrtalab2020";
        private readonly Dictionary<string, BaseCurve> _curves = new Dictionary<string, BaseCurve>(StringComparer.OrdinalIgnoreCase);
        private readonly ObservableCollection<CurveInfoRow> _curveRows = new ObservableCollection<CurveInfoRow>();
        private readonly List<string> _flowNames = new List<string>();
        private readonly Dictionary<string, string> _flowContents = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        private PlotModel? _plotModel;
        private string _fileInfoText = string.Empty;

        /// <summary>曲线信息行 / Curve information row.</summary>
        public sealed class CurveInfoRow
        {
            /// <summary>序号 / No.</summary>
            public int No { get; set; }
            /// <summary>曲线名 / Name.</summary>
            public string Name { get; set; } = string.Empty;
            /// <summary>类型文本 / Type text.</summary>
            public string DisplayType { get; set; } = string.Empty;
            /// <summary>单位 / Unit.</summary>
            public string Unit { get; set; } = string.Empty;
            /// <summary>深度单位 / Depth unit.</summary>
            public string DepthUnit { get; set; } = "m";
            /// <summary>起始深度 / Top depth.</summary>
            public float TopDepth { get; set; }
            /// <summary>结束深度 / Bottom depth.</summary>
            public float BottomDepth { get; set; }
            /// <summary>深度间隔 / Depth spacing.</summary>
            public float DepthSpacing { get; set; }
            /// <summary>深度点数 / Depth sample count.</summary>
            public int DepthSampleCount { get; set; }
            /// <summary>时间采样点数 / Time sample count.</summary>
            public int TimeSampleCount { get; set; }
            /// <summary>采样值总数 / Total sample points.</summary>
            public int SamplePoints { get; set; }
            /// <summary>曲线引用 / Curve reference.</summary>
            public BaseCurve? Curve { get; set; }
        }

        /// <summary>构造函数 / Initializes a new instance.</summary>
        public CIFPOperatorTestWindow()
        {
            InitializeComponent();
            CurveInfoDataGrid.ItemsSource = _curveRows;
        }

        private string Password => string.IsNullOrWhiteSpace(PasswordTextBox.Text) ? DefaultPassword : PasswordTextBox.Text.Trim();

        private void BtnSelectFile_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog { Title = "选择 CIFP 文件", Filter = "CIFP 文件 (*.cifp)|*.cifp|所有文件 (*.*)|*.*" };
            if (dlg.ShowDialog() != true) return;
            FilePathTextBox.Text = dlg.FileName;
            string dir = Path.GetDirectoryName(dlg.FileName) ?? string.Empty;
            string stem = Path.GetFileNameWithoutExtension(dlg.FileName);
            MrtaPathTextBox.Text = Path.Combine(dir, stem + ".mrta");
            OpenAndRefresh(); // 选择后直接打开 / Open immediately after selection
        }

        private void BtnBrowseMrta_Click(object sender, RoutedEventArgs e)
        {
            SaveFileDialog dlg = new SaveFileDialog
            {
                Title = "选择 MRTA 输出文件", Filter = "MRTA 文件 (*.mrta)|*.mrta|所有文件 (*.*)|*.*",
                DefaultExt = ".mrta", OverwritePrompt = true
            };
            if (!string.IsNullOrWhiteSpace(MrtaPathTextBox.Text)) dlg.FileName = MrtaPathTextBox.Text.Trim();
            if (dlg.ShowDialog() == true) MrtaPathTextBox.Text = dlg.FileName;
        }

        private void BtnOpenFile_Click(object sender, RoutedEventArgs e) => OpenAndRefresh();
        private void BtnRefreshAll_Click(object sender, RoutedEventArgs e) => OpenAndRefresh();

        private void OpenAndRefresh()
        {
            string path = FilePathTextBox.Text.Trim();
            if (!File.Exists(path))
            {
                MessageBox.Show("请先选择 CIFP 文件", "提示", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            try
            {
                using CIFPOperater op = new CIFPOperater();
                LoggingDataOperationResult open = op.OpenFile(path, Password);
                if (open.IsFailure) throw new InvalidOperationException(open.ErrorMessage);
                LoadFromOperator(op, path);
                MainTab.SelectedIndex = 0;
                StatusTextBlock.Text = "打开成功：" + Path.GetFileName(path);
            }
            catch (Exception ex)
            {
                StatusTextBlock.Text = "打开失败：" + ex.Message;
                MessageBox.Show(ex.Message, "打开失败", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadFromOperator(CIFPOperater op, string path)
        {
            _curves.Clear();
            _curveRows.Clear();
            _flowNames.Clear();
            _flowContents.Clear();

            List<BaseCurve> defs = op.GetAllCurvesNullValuesList();
            int no = 1;
            foreach (BaseCurve c in defs)
            {
                _curves[c.Name] = c;
                _curveRows.Add(new CurveInfoRow
                {
                    No = no++, Name = c.Name, DisplayType = c.DataType.ToString(), Unit = c.Unit,
                    DepthUnit = c.DepthUnit, TopDepth = c.TopDepth, BottomDepth = c.BottomDepth,
                    DepthSpacing = c.DepthSpacing, DepthSampleCount = c.DepthSampleCount,
                    TimeSampleCount = c.TimeSampleCount, SamplePoints = c.Values.Length, Curve = c
                });
            }
            CurveInfoSummary.Text = "曲线 " + defs.Count + " 条";

            foreach (string f in op.GetFlowNameList())
            {
                _flowNames.Add(f);
                _flowContents[f] = op.ReadFlow(f) ?? string.Empty;
            }
            FlowListBox.ItemsSource = null;
            FlowListBox.ItemsSource = _flowNames;
            FlowSummary.Text = "Flow " + _flowNames.Count + " 个";

            PlotCurveListBox.ItemsSource = null;
            PlotCurveListBox.ItemsSource = op.GetCurveNames();
            if (PlotCurveListBox.Items.Count > 0) PlotCurveListBox.SelectedIndex = 0;

            _fileInfoText = BuildFileInfo(path, op, defs);
            FileInfoTextBox.Text = _fileInfoText;
            FileInfoSummary.Text = "文件 " + Path.GetFileName(path) + "，曲线 " + defs.Count + " 条，Flow " + _flowNames.Count + " 个";
        }

        private static string BuildFileInfo(string path, CIFPOperater op, List<BaseCurve> defs)
        {
            FileInfo fi = new FileInfo(path);
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            sb.AppendLine("CIFP（CIFPlus）文件信息");
            sb.AppendLine("========================");
            sb.AppendLine("文件: " + fi.FullName);
            sb.AppendLine("大小: " + fi.Length.ToString("N0") + " 字节 / " + (fi.Length / CifpReader.BlockSize) + " 记录块 (4096 B)");
            sb.AppendLine("修改时间: " + fi.LastWriteTime.ToString("yyyy-MM-dd HH:mm:ss"));
            sb.AppendLine("曲线数: " + defs.Count);
            sb.AppendLine("Flow 数: " + op.GetFlowNameList().Count);
            sb.AppendLine();
            sb.AppendLine("格式口径:");
            sb.AppendLine("  字符串: UTF-16 Big-Endian (FE FF BOM)");
            sb.AppendLine("  数值:   Big-Endian float32 / double");
            sb.AppendLine("  数据体: 每条曲线定义块后第 2 块，BE float32");
            sb.AppendLine();
            sb.AppendLine("曲线概览:");
            int i = 1;
            foreach (BaseCurve c in defs)
                sb.AppendLine(string.Format(CultureInfo.InvariantCulture,
                    "  {0,2}. {1,-16} {2,-5} unit={3,-8} depth={4}/{5} @{6:G} time={7} values={8}",
                    i++, c.Name, c.DataType, c.Unit, c.DepthSampleCount, c.TimeSampleCount, c.DepthSpacing, c.TimeSampleCount, c.Values.Length));
            return sb.ToString();
        }

        private void BtnCloseFile_Click(object sender, RoutedEventArgs e)
        {
            _curves.Clear();
            _curveRows.Clear();
            _flowNames.Clear();
            _flowContents.Clear();
            FlowListBox.ItemsSource = null;
            PlotCurveListBox.ItemsSource = null;
            ValueDataGrid.ItemsSource = null;
            CurvePlotView.Model = null;
            FileInfoTextBox.Text = string.Empty;
            FlowContentTextBox.Text = string.Empty;
            CurveInfoSummary.Text = "未读取 / Not loaded";
            FlowSummary.Text = "未读取 / Not loaded";
            FileInfoSummary.Text = "尚未扫描 / Not scanned";
            StatusTextBlock.Text = "已关闭";
        }

        private void BtnScanFileInfo_Click(object sender, RoutedEventArgs e)
        {
            FileInfoTextBox.Text = _fileInfoText;
            if (string.IsNullOrEmpty(_fileInfoText)) BtnRefreshAll_Click(sender, e);
        }

        private void BtnRefreshCurveInfo_Click(object sender, RoutedEventArgs e) => ApplyCurveFilter();

        private void CurveFilterTextBox_TextChanged(object sender, TextChangedEventArgs e) => ApplyCurveFilter();

        private void ApplyCurveFilter()
        {
            string filter = CurveFilterTextBox.Text.Trim();
            if (string.IsNullOrWhiteSpace(filter))
            {
                CurveInfoDataGrid.ItemsSource = _curveRows;
                CurveInfoSummary.Text = "曲线 " + _curveRows.Count + " 条";
                return;
            }
            List<CurveInfoRow> rows = _curveRows.Where(r =>
                r.Name.IndexOf(filter, StringComparison.OrdinalIgnoreCase) >= 0 ||
                r.Unit.IndexOf(filter, StringComparison.OrdinalIgnoreCase) >= 0).ToList();
            CurveInfoDataGrid.ItemsSource = rows;
            CurveInfoSummary.Text = "筛选 " + rows.Count + " / " + _curveRows.Count + " 条";
        }

        private void BtnRefreshFlows_Click(object sender, RoutedEventArgs e)
        {
            FlowListBox.ItemsSource = null;
            FlowListBox.ItemsSource = _flowNames;
            FlowSummary.Text = "Flow " + _flowNames.Count + " 个";
        }

        private void FlowListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            string? name = FlowListBox.SelectedItem as string;
            if (string.IsNullOrEmpty(name)) return;
            FlowContentTextBox.Text = _flowContents.TryGetValue(name, out string? txt) && !string.IsNullOrEmpty(txt)
                ? txt : "(空 / empty)";
        }

        private void PlotCurveListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            string? name = PlotCurveListBox.SelectedItem as string;
            if (!string.IsNullOrEmpty(name) && _curves.TryGetValue(name, out BaseCurve? c)) DrawCurve(c);
        }

        private void AxisScale_Changed(object sender, RoutedEventArgs e)
        {
            string? name = PlotCurveListBox.SelectedItem as string;
            if (!string.IsNullOrEmpty(name) && _curves.TryGetValue(name, out BaseCurve? c)) DrawCurve(c);
        }

        /// <summary>值列表行 / Value row.</summary>
        public sealed class ValueRow
        {
            /// <summary>序号 / Index.</summary>
            public int Index { get; set; }
            /// <summary>深度 / Depth.</summary>
            public double Depth { get; set; }
            /// <summary>时间片 / Time slice.</summary>
            public int Slice { get; set; }
            /// <summary>采样值 / Value.</summary>
            public double Value { get; set; }
        }

        /// <summary>是否为有效测井数值（排除 NaN、Inf 与 -9999 系列空值）/ Checks for a valid logging value.</summary>
        private static bool IsValid(double v) => !double.IsNaN(v) && !double.IsInfinity(v) && v > -9000;

        /// <summary>
        /// 稳健数值范围：用有效值排序后取 1%~99% 分位数，避免极端离群值把刻度拉得过大。
        /// Robust range from 1st~99th percentile of valid values, so outliers do not stretch the scale.
        /// </summary>
        private static bool TryRobustRange(IEnumerable<double> values, bool logScale, out double min, out double max)
        {
            List<double> sorted = values.Where(IsValid).OrderBy(x => x).ToList();
            min = 0; max = 1;
            if (sorted.Count == 0) return false;
            int lo = Math.Min(sorted.Count - 1, (int)Math.Floor(sorted.Count * 0.01));
            int hi = Math.Min(sorted.Count - 1, (int)Math.Ceiling(sorted.Count * 0.99));
            if (logScale)
            {
                List<double> pos = sorted.Where(x => x > 0).ToList();
                if (pos.Count == 0) return false;
                int plo = Math.Min(pos.Count - 1, (int)Math.Floor(pos.Count * 0.01));
                int phi = Math.Min(pos.Count - 1, (int)Math.Ceiling(pos.Count * 0.99));
                min = pos[plo]; max = pos[phi];
            }
            else { min = sorted[lo]; max = sorted[hi]; }
            if (max - min < 1e-9)
            {
                double pad = Math.Max(1.0, Math.Abs(min) * 0.01);
                min -= pad; max += pad;
            }
            return true;
        }

        private void DrawCurve(BaseCurve curve)
        {
            bool logX = ChkLogX.IsChecked == true;
            bool logY = ChkLogY.IsChecked == true;
            PlotModel model = new PlotModel
            {
                Title = curve.Name + (curve.TimeSampleCount > 1 ? " 热力图 / HeatMap" : " 曲线 / Curve"),
                TextColor = OxyColors.Black, Background = OxyColors.White,
                PlotAreaBackground = OxyColors.White, TitleColor = OxyColors.Black
            };

            if (curve.TimeSampleCount <= 1)
            {
                // 一维：横轴数值、纵轴深度（测井约定）
                int n = Math.Min(curve.Values.Length, curve.DepthSampleCount);
                // 只统计有效值来定横轴范围，避免异常值压缩曲线
                List<double> valid = new List<double>();
                for (int i = 0; i < n; i++)
                    if (IsValid(curve.Values[i]) && (!logX || curve.Values[i] > 0)) valid.Add(curve.Values[i]);
                bool rangeOk = TryRobustRange(valid, logX, out double vMin, out double vMax);

                model.Axes.Add(logX
                    ? (Axis)new LogarithmicAxis { Position = AxisPosition.Bottom, Title = "Value (log)", TextColor = OxyColors.Black, TitleColor = OxyColors.Black,
                        Minimum = rangeOk ? vMin : 1e-3, Maximum = rangeOk ? vMax : 1e3 }
                    : new LinearAxis { Position = AxisPosition.Bottom, Title = "Value (" + curve.Unit + ")", TextColor = OxyColors.Black, TitleColor = OxyColors.Black,
                        Minimum = rangeOk ? vMin : 0, Maximum = rangeOk ? vMax : 1 });
                model.Axes.Add(logY
                    ? (Axis)new LogarithmicAxis { Position = AxisPosition.Left, Title = "Depth (log)", TextColor = OxyColors.Black, TitleColor = OxyColors.Black }
                    : new LinearAxis { Position = AxisPosition.Left, Title = "Depth (m)", TextColor = OxyColors.Black, TitleColor = OxyColors.Black, StartPosition = 1, EndPosition = 0 });
                LineSeries s = new LineSeries { Color = OxyColors.SeaGreen, StrokeThickness = 1.2, MarkerType = MarkerType.None };
                List<ValueRow> rows = new List<ValueRow>();
                int plotted = 0, skipped = 0;
                for (int i = 0; i < n; i++)
                {
                    float v = curve.Values[i];
                    double d = curve.TopDepth + i * curve.DepthSpacing;
                    rows.Add(new ValueRow { Index = i, Depth = d, Slice = 0, Value = v });
                    // 跳过空值与对数轴非正值；超出稳健范围的离群点画到边界而不拉伸刻度
                    if (!IsValid(v) || (logX && v <= 0) || (logY && d <= 0)) { skipped++; continue; }
                    double xv = v;
                    if (rangeOk)
                    {
                        if (xv < vMin) xv = vMin;
                        else if (xv > vMax) xv = vMax;
                    }
                    s.Points.Add(new DataPoint(xv, d));
                    plotted++;
                }
                model.Series.Add(s);
                ValueDataGrid.ItemsSource = rows;
                CurveSummaryTextBlock.Text = string.Format("一维曲线：横轴={0}，纵轴=深度(m)，共 {1} 点，有效绘制 {2} 点，跳过空值/异常 {3} 点，横轴范围 {4:G}~{5:G}",
                    curve.Unit, n, plotted, skipped, rangeOk ? vMin : 0, rangeOk ? vMax : 1);
            }
            else
            {
                // 二维：热力图（横轴=时间片 X，纵轴=深度 Y），Interpolate = true
                int depthCount = Math.Min(curve.DepthSampleCount, curve.Values.Length / curve.TimeSampleCount);
                int sliceCount = curve.TimeSampleCount;
                double y0 = curve.TopDepth;
                double yStep = curve.DepthSpacing > 0 ? curve.DepthSpacing : 0.1;
                double y1 = y0 + Math.Max(1, depthCount - 1) * yStep;

                // OxyPlot 的 Data 索引为 [列(X)=时间片, 行(Y)=深度]，需把 [深度,时间片] 转置。
                double[,] plotData = new double[sliceCount, depthCount];
                // 统计取样：大曲线（百万点）只抽约 10 万个有效值算分位，避免排序卡界面
                const int StatSampleLimit = 100000;
                long totalSamples = (long)depthCount * sliceCount;
                int statStride = (int)Math.Max(1, totalSamples / StatSampleLimit);
                List<double> valid = new List<double>();
                List<ValueRow> rows = new List<ValueRow>();
                int invalidCount = 0;
                for (int d = 0; d < depthCount; d++)
                {
                    for (int t = 0; t < sliceCount; t++)
                    {
                        int idx = d * sliceCount + t;
                        float v = idx < curve.Values.Length ? curve.Values[idx] : -9999f;
                        bool ok = IsValid(v);
                        plotData[t, d] = ok ? v : double.NaN; // 空值转 NaN，OxyPlot 不着色
                        if (ok)
                        {
                            if (idx % statStride == 0 && valid.Count < StatSampleLimit) valid.Add(v);
                        }
                        else invalidCount++;
                        if (rows.Count < 20000) // 限制值表行数，避免二维海量数据卡界面
                            rows.Add(new ValueRow { Index = idx, Depth = y0 + d * yStep, Slice = t, Value = v });
                    }
                }
                bool rangeOk = TryRobustRange(valid, logY, out double min, out double max);
                if (!rangeOk) { min = 0; max = 1; }

                model.Axes.Add(new LinearAxis
                {
                    Position = AxisPosition.Bottom, Title = "时间片 Slice (ms)", TextColor = OxyColors.Black, TitleColor = OxyColors.Black,
                    Minimum = -0.5, Maximum = sliceCount - 0.5, MajorStep = Math.Max(1, sliceCount / 10)
                });
                model.Axes.Add(new LinearAxis
                {
                    Position = AxisPosition.Left, Title = "深度 Depth (m)", TextColor = OxyColors.Black, TitleColor = OxyColors.Black,
                    StartPosition = 1, EndPosition = 0, Minimum = y0 - yStep / 2, Maximum = y1 + yStep / 2
                });
                model.Axes.Add(new LinearColorAxis
                {
                    Position = AxisPosition.Right, Title = "Value (" + curve.Unit + ")",
                    Palette = OxyPalettes.Jet(128), Minimum = min, Maximum = max,
                    TextColor = OxyColors.Black, TitleColor = OxyColors.Black
                });
                model.Series.Add(new HeatMapSeries
                {
                    X0 = 0, X1 = Math.Max(0, sliceCount - 1), Y0 = y0, Y1 = y1,
                    Data = plotData, Interpolate = true
                });
                ValueDataGrid.ItemsSource = rows;
                CurveSummaryTextBlock.Text = string.Format("二维热力图：横轴=时间片、纵轴=深度，{0} 深度 × {1} 时间片；有效值 {2}~{3}（1%~99% 分位裁剪），空值/异常 {4} 个不着色；值表显示前 {5} 行",
                    depthCount, sliceCount, min, max, invalidCount, rows.Count);
            }
            _plotModel = model;
            CurvePlotView.Model = model;
        }

        private void BtnWriteTest_Click(object sender, RoutedEventArgs e)
        {
            if (_curves.Count == 0) { MessageBox.Show("请先打开 CIFP 文件", "提示", MessageBoxButton.OK, MessageBoxImage.Information); return; }
            SaveFileDialog dlg = new SaveFileDialog
            {
                Title = "选择写入测试副本", Filter = "CIFP 文件 (*.cifp)|*.cifp|所有文件 (*.*)|*.*",
                DefaultExt = ".cifp", FileName = Path.GetFileNameWithoutExtension(FilePathTextBox.Text) + "_副本.cifp", OverwritePrompt = true
            };
            if (dlg.ShowDialog() != true) return;
            try
            {
                using (CIFPOperater writer = new CIFPOperater())
                {
                    LoggingDataOperationResult created = writer.CreateFile(dlg.FileName, Password);
                    if (created.IsFailure) throw new InvalidOperationException(created.ErrorMessage);
                    foreach (BaseCurve c in _curves.Values)
                    {
                        LoggingDataOperationResult r = c.TimeSampleCount > 1
                            ? writer.WriteWaveValue(c.Name, c.Unit, c.Values, c.TimeSampleCount, c.TopDepth, c.BottomDepth)
                            : writer.WriteCurveValue(c.Name, c.Unit, c.Values, c.TopDepth, c.BottomDepth);
                        if (r.IsFailure) throw new InvalidOperationException(c.Name + "：" + r.ErrorMessage);
                    }
                }
                int same = 0;
                using (CIFPOperater check = new CIFPOperater())
                {
                    LoggingDataOperationResult opened = check.OpenFile(dlg.FileName, Password);
                    if (opened.IsFailure) throw new InvalidOperationException("回读失败：" + opened.ErrorMessage);
                    foreach (BaseCurve c in _curves.Values)
                    {
                        float[]? back = check.ReadWaveValue(c.Name) ?? check.ReadCurveValue(c.Name);
                        if (back == null || back.Length != c.Values.Length || !back.SequenceEqual(c.Values))
                            throw new InvalidOperationException("曲线 " + c.Name + " 回读不一致");
                        same++;
                    }
                }
                StatusTextBlock.Text = string.Format("写副本并回读通过：{0}/{1} 条曲线逐点一致，{2} 字节",
                    same, _curves.Count, new FileInfo(dlg.FileName).Length);
            }
            catch (Exception ex)
            {
                StatusTextBlock.Text = "写入测试失败：" + ex.Message;
                MessageBox.Show(ex.Message, "写入测试失败", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnConvertToMrta_Click(object sender, RoutedEventArgs e)
        {
            if (_curves.Count == 0) { MessageBox.Show("请先打开 CIFP 文件", "提示", MessageBoxButton.OK, MessageBoxImage.Information); return; }
            string output = MrtaPathTextBox.Text.Trim();
            if (string.IsNullOrWhiteSpace(output)) { MessageBox.Show("请先选择 MRTA 输出路径", "提示", MessageBoxButton.OK, MessageBoxImage.Information); return; }
            try
            {
                using (MRTAOperator store = new MRTAOperator())
                {
                    LoggingDataOperationResult created = store.CreateFile(output, DefaultPassword);
                    if (created.IsFailure) throw new InvalidOperationException(created.ErrorMessage);
                    foreach (BaseCurve c in _curves.Values)
                    {
                        LoggingDataOperationResult r = c.TimeSampleCount > 1
                            ? store.WriteWaveValue(c.Name, c.Unit, c.Values, c.TimeSampleCount, c.TopDepth, c.BottomDepth)
                            : store.WriteCurveValue(c.Name, c.Unit, c.Values, c.TopDepth, c.BottomDepth);
                        if (r.IsFailure) throw new InvalidOperationException(c.Name + "：" + r.ErrorMessage);
                    }
                }
                using (MRTAOperator check = new MRTAOperator())
                {
                    LoggingDataOperationResult opened = check.OpenFile(output, DefaultPassword);
                    if (opened.IsFailure) throw new InvalidOperationException("回读失败：" + opened.ErrorMessage);
                    if (check.GetCurveNames().Count != _curves.Count) throw new InvalidOperationException("回读曲线数不一致");
                }
                StatusTextBlock.Text = "转 MRTA 成功：" + Path.GetFileName(output) + "，共 " + _curves.Count + " 条曲线";
            }
            catch (Exception ex)
            {
                StatusTextBlock.Text = "转 MRTA 失败：" + ex.Message;
                MessageBox.Show(ex.Message, "转 MRTA 失败", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
