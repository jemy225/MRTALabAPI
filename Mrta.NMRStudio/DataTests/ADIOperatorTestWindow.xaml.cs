using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using Microsoft.Win32;
using System.Windows;
using System.Windows.Controls;
using Mrta.BaseIO.Base;
using Mrta.BaseIO.Log.Format_ADI;
using OxyPlot;
using OxyPlot.Axes;
using OxyPlot.Series;

namespace Mrta.NMRStudio.DataTests
{
    /// <summary>
    /// MRT&A Lab 磁共振技术与应用实验室
    /// ADI 只读可视化测试窗口：参照 DLIS 测试程序布局，曲线列表按曲线集（数据集）树形展示，
    /// 支持一维波形、二维热力图、数值表与二维曲线一致性自检。
    /// ADI read-only visual test window modeled on the DLIS test program: dataset-curve tree,
    /// one-dimensional waveform, two-dimensional heat map, value grid and 2-D consistency check.
    /// </summary>
    /// <remarks>
    /// 坐标约定：深度为纵轴（Y，向下增大），数值为横轴（X）；
    /// 二维曲线按「深度点 × 切片」展平，索引 = 深度序号 × 切片数 + 切片序号。
    /// Depth is Y (increasing downward) and value is X; a 2-D curve is flattened as depth x slice.
    /// </remarks>
    public partial class ADIOperatorTestWindow : Window
    {
        #region 常量与字段 / Constants and fields

        /// <summary>数值表最多显示的点数 / Maximum rows in the value grid.</summary>
        private const int MaxValueRows = 3000;
        /// <summary>一维曲线绘图最多点数 / Maximum plotted points for a 1-D curve.</summary>
        private const int MaxPlotPoints = 20000;
        /// <summary>热力图最多深度点数 / Maximum depth cells in a heat map.</summary>
        private const int MaxHeatDepth = 256;
        /// <summary>热力图最多切片数 / Maximum slice cells in a heat map.</summary>
        private const int MaxHeatSlices = 256;
        /// <summary>二维自检最多检查的曲线数 / Maximum number of curves checked in one pass.</summary>
        private const int MaxCheckCurves = 40;
        /// <summary>校验和最多采样的点数 / Maximum sampled values in a checksum.</summary>
        private const int CheckSampleCount = 20000;

        private ADIOperator? _operator;
        private readonly List<AdiCurveInfo> _allCurves = new List<AdiCurveInfo>();
        private readonly ObservableCollection<AdiValueRow> _valueRows =
            new ObservableCollection<AdiValueRow>();
        private CurrentCurve? _current;

        #endregion

        #region 构造与生命周期 / Constructor and lifecycle

        /// <summary>创建窗口 / Creates the window.</summary>
        public ADIOperatorTestWindow()
        {
            InitializeComponent();
            ValueDataGrid.ItemsSource = _valueRows;
            Log("就绪：选择 ADI 文件并打开；曲线列表按曲线集分组。");
            Log("坐标约定：深度为纵轴、数值为横轴；二维曲线按「深度点 × 切片」展开。");
        }

        /// <summary>窗口关闭时释放操作器 / Releases the operator when the window closes.</summary>
        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            CloseCurrent();
        }

        #endregion

        #region 文件操作 / File operations

        /// <summary>选择 ADI 文件 / Selects an ADI file.</summary>
        private void BtnSelectFile_Click(object sender, RoutedEventArgs e)
        {
            Microsoft.Win32.OpenFileDialog dialog = new Microsoft.Win32.OpenFileDialog
            {
                Filter = "ADI 文件 (*.adi)|*.adi|所有文件 (*.*)|*.*",
                Title = "选择 ADI 文件 / Select ADI file"
            };
            if (dialog.ShowDialog() == true)
            {
                FilePathTextBox.Text = dialog.FileName;
                BtnOpenFile_Click(sender, e); // 选择后直接打开 / Open immediately after selection
            }
        }

        /// <summary>只读打开当前文件并重建曲线集树 / Opens the file read-only and rebuilds the dataset tree.</summary>
        private void BtnOpenFile_Click(object sender, RoutedEventArgs e)
        {
            CloseCurrent();
            string file = FilePathTextBox.Text?.Trim() ?? string.Empty;
            if (!File.Exists(file))
            {
                SetStatus("文件不存在 / File not found");
                return;
            }

            ADIOperator op = new ADIOperator();
            LoggingDataOperationResult result = op.OpenFile(file, PasswordTextBox.Text?.Trim() ?? "mrtalab2020");
            if (result.IsFailure)
            {
                op.Dispose();
                SetStatus("打开失败 / Open failed: " + result.ErrorMessage);
                Log("打开失败: " + result.ErrorMessage);
                return;
            }

            _operator = op;
            Dictionary<string, LoggingDataType> types = op.GetAllCurvesInfo();
            foreach (string name in op.GetCurveNames())
            {
                _allCurves.Add(new AdiCurveInfo
                {
                    Name = name,
                    Alias = op.GetCurveAlias(name),
                    Type = types.TryGetValue(name, out LoggingDataType t) ? t : LoggingDataType.Curve
                });
            }
            ApplyFilter();
            int waves = _allCurves.Count(c => c.Type == LoggingDataType.Wave);
            SetStatus($"已打开 / Opened: {_allCurves.Count} 条曲线，其中二维 {waves} 条；日志 {op.Log.Count} 条");
            Log($"打开成功 / Opened: {Path.GetFileName(file)}，{_allCurves.Count} 条曲线，二维 {waves} 条");
            foreach (string warning in op.Log.Take(20)) Log("解析: " + warning);
            if (op.Log.Count > 20) Log($"其余 {op.Log.Count - 20} 条解析日志已省略 / omitted");
        }

        /// <summary>关闭当前文件并清空界面 / Closes the current file and clears the UI.</summary>
        private void BtnCloseFile_Click(object sender, RoutedEventArgs e)
        {
            CloseCurrent();
            SetStatus("已关闭 / Closed");
        }

        /// <summary>把当前窗口已打开的 ADI 数据转换为 MRTA / Converts the open ADI data into MRTA.</summary>
        private void BtnConvertToMrta_Click(object sender, RoutedEventArgs e)
        {
            string source = FilePathTextBox.Text?.Trim() ?? string.Empty;
            if (_operator == null || !File.Exists(source))
            {
                SetStatus("请先打开 ADI 文件 / Open an ADI file first");
                return;
            }
            SaveFileDialog dialog = new SaveFileDialog
            {
                Filter = "MRTA 文件|*.mrta|所有文件|*.*",
                DefaultExt = ".mrta",
                OverwritePrompt = true,
                FileName = Path.GetFileNameWithoutExtension(source) + ".mrta"
            };
            if (dialog.ShowDialog() == true)
            {
                ConversionResult result = ConvertToMrtaForTest(dialog.FileName, true);
                SetStatus(result.Success
                    ? "转换完成 / MRTA written: " + result.WrittenCurves + " 条曲线"
                    : "转换失败 / Conversion failed: " + result.Message);
            }
        }

        /// <summary>把当前窗口已打开的 ADI 数据转换为 MRTA；供自动化冒烟测试调用。</summary>
        internal ConversionResult ConvertToMrtaForTest(string targetPath, bool verify)
        {
            string source = FilePathTextBox.Text?.Trim() ?? string.Empty;
            if (_operator == null)
                return new ConversionResult { Message = "未打开 ADI 文件 / No ADI file is open" };
            return FormatConversionEngine.ConvertToMrta(_operator, "ADI", source, targetPath, verify, Log);
        }

        /// <summary>释放当前操作器与界面状态 / Releases the current operator and UI state.</summary>
        private void CloseCurrent()
        {
            _operator?.Dispose();
            _operator = null;
            _allCurves.Clear();
            _current = null;
            _valueRows.Clear();
            CurveTree.ItemsSource = null;
            CurvePlot.Model = null;
            TreeSummary.Text = "未读取 / Not loaded";
            CurveSummary.Text = "选择曲线查看波形 / Select a curve to preview";
        }

        #endregion

        #region 曲线集树 / Dataset-curve tree

        /// <summary>按过滤文本刷新曲线集树 / Rebuilds the dataset tree by filter text.</summary>
        private void FilterTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            ApplyFilter();
        }

        /// <summary>构建「曲线集 → 曲线」两级树 / Builds the two-level dataset-to-curve tree.</summary>
        private void ApplyFilter()
        {
            string filter = FilterTextBox.Text?.Trim() ?? string.Empty;
            Dictionary<string, AdiTreeNode> groups = new Dictionary<string, AdiTreeNode>(StringComparer.OrdinalIgnoreCase);
            List<AdiTreeNode> roots = new List<AdiTreeNode>();
            int shown = 0;

            foreach (AdiCurveInfo info in _allCurves)
            {
                if (filter.Length > 0
                    && info.Name.IndexOf(filter, StringComparison.OrdinalIgnoreCase) < 0
                    && info.Alias.IndexOf(filter, StringComparison.OrdinalIgnoreCase) < 0)
                    continue;
                int dot = info.Name.IndexOf('.');
                string dataset = dot > 0 ? info.Name.Substring(0, dot) : "(未分组 / Ungrouped)";
                string leaf = dot > 0 ? info.Name.Substring(dot + 1) : info.Name;
                if (!groups.TryGetValue(dataset, out AdiTreeNode? node))
                {
                    node = new AdiTreeNode { Header = dataset, IsDataset = true, FullName = dataset };
                    groups.Add(dataset, node);
                    roots.Add(node);
                }
                node.Children.Add(new AdiTreeNode
                {
                    Header = leaf,
                    AliasText = string.IsNullOrWhiteSpace(info.Alias) ? string.Empty : "[LIS: " + info.Alias + "]",
                    FullName = info.Name,
                    IsDataset = false,
                    TypeText = info.Type == LoggingDataType.Wave ? "Wave" : "Curve"
                });
                shown++;
            }

            foreach (AdiTreeNode node in roots)
            {
                int waves = node.Children.Count(c => c.TypeText == "Wave");
                node.TypeText = waves > 0
                    ? $"{node.Children.Count} 条（二维 {waves}）"
                    : $"{node.Children.Count} 条";
            }
            CurveTree.ItemsSource = roots;
            TreeSummary.Text = $"{roots.Count} 个曲线集 / {shown} 条曲线"
                + (filter.Length > 0 ? $"（过滤: {filter}）" : string.Empty);
        }

        /// <summary>选中树节点后读取曲线 / Reads the curve selected in the tree.</summary>
        private void CurveTree_SelectedItemChanged(object sender,
            System.Windows.RoutedPropertyChangedEventArgs<object> e)
        {
            if (_operator == null || e.NewValue is not AdiTreeNode node) return;
            if (node.IsDataset)
            {
                _current = null;
                CurvePlot.Model = null;
                _valueRows.Clear();
                CurveSummary.Text = $"{node.Header}：{node.Children.Count} 条曲线（"
                    + $"其中二维 {node.Children.Count(c => c.TypeText == "Wave")} 条）；展开后选择曲线查看。";
                return;
            }
            ReadCurveCore(node.FullName);
        }

        #endregion

        #region 曲线读取与绘图 / Curve reading and plotting

        /// <summary>重新读取当前选中曲线 / Re-reads the currently selected curve.</summary>
        private void BtnReadCurve_Click(object sender, RoutedEventArgs e)
        {
            if (_operator == null) { Log("请先打开文件 / Open a file first"); return; }
            if (CurveTree.SelectedItem is AdiTreeNode node && !node.IsDataset)
                ReadCurveCore(node.FullName);
            else
                Log("请先选择曲线 / Select a curve first");
        }

        /// <summary>读取曲线并按类型构建一维或二维上下文 / Reads a curve into a 1-D or 2-D context.</summary>
        private void ReadCurveCore(string name)
        {
            if (_operator == null) return;
            try
            {
                LoggingDataType type = _allCurves.FirstOrDefault(c => c.Name == name)?.Type
                    ?? LoggingDataType.Curve;
                if (type == LoggingDataType.Wave)
                {
                    IWave? wave = _operator.ReadWave(name);
                    if (wave != null)
                    {
                        _current = new CurrentCurve
                        {
                            Name = name,
                            Alias = _allCurves.FirstOrDefault(c => c.Name == name)?.Alias ?? string.Empty,
                            Values = wave.Values,
                            DepthCount = wave.DepthSampleCount,
                            Slices = Math.Max(1, wave.TimeSampleCount),
                            TopDepth = wave.TopDepth,
                            DepthSpacing = wave.DepthSpacing,
                            TimeSpacing = wave.TimeSpacing,
                            Unit = wave.Unit,
                            IsWave = true
                        };
                        Log($"ReadWave {name}: {wave.DepthSampleCount} 深度点 × {wave.TimeSampleCount} 切片，"
                            + $"点数 {wave.Values.Length}，时间间距 {wave.TimeSpacing:F3}");
                    }
                    else
                    {
                        // DataCode=7 但每记录仅 1 个元素：ReadWave 返回 null，回退为一维显示。
                        ICurve? fallback = _operator.ReadCurve(name);
                        if (fallback == null) { Log("读取失败 / Read failed: " + name); return; }
                        Set1D(name, fallback, "（DataCode=7 单元素，按一维显示 / single-element 2-D read as 1-D）");
                    }
                }
                else
                {
                    ICurve? curve = _operator.ReadCurve(name);
                    if (curve == null) { Log("读取失败 / Read failed: " + name); return; }
                    Set1D(name, curve, string.Empty);
                }
                BuildValueRows();
                DrawCurrent();
            }
            catch (Exception ex)
            {
                Log($"读取异常 / Read exception: {ex.GetType().Name} - {ex.Message}");
            }
        }

        /// <summary>构建一维曲线上下文 / Builds a one-dimensional curve context.</summary>
        private void Set1D(string name, ICurve curve, string note)
        {
            _current = new CurrentCurve
            {
                Name = name,
                Alias = _allCurves.FirstOrDefault(c => c.Name == name)?.Alias ?? string.Empty,
                Values = curve.Values,
                DepthCount = curve.DepthSampleCount,
                Slices = 1,
                TopDepth = curve.TopDepth,
                DepthSpacing = curve.DepthSpacing,
                Unit = curve.Unit,
                IsWave = false
            };
            Log($"ReadCurve {name}: {curve.DepthSampleCount} 点，深度 {curve.TopDepth:F3}~{curve.BottomDepth:F3} m"
                + (note.Length > 0 ? " " + note : string.Empty));
        }

        /// <summary>填充数值表（最多 3000 行）/ Fills the value grid (at most 3000 rows).</summary>
        private void BuildValueRows()
        {
            _valueRows.Clear();
            if (_current == null) return;
            int count = Math.Min(MaxValueRows, _current.Values.Length);
            float step = _current.DepthSpacing > 0 ? _current.DepthSpacing : 0.1f;
            for (int i = 0; i < count; i++)
            {
                _valueRows.Add(new AdiValueRow(
                    i,
                    _current.TopDepth + (i / _current.Slices) * step,
                    i % _current.Slices,
                    FormatValue(_current.Values[i]),
                    _current.Alias));
            }
        }

        /// <summary>按当前显示模式绘图 / Draws the plot for the current view mode.</summary>
        private void DrawCurrent()
        {
            if (_current == null) return;
            if (_current.Values.Length == 0)
            {
                CurvePlot.Model = null;
                CurveSummary.Text = _current.Name + "：无数据 / No data";
                return;
            }
            if (ViewModeComboBox.SelectedIndex == 1 && _current.Slices > 1)
            {
                DrawHeatMap();
                return;
            }

            int slice = 0;
            if (int.TryParse(SliceIndexTextBox.Text?.Trim(), out int parsed)) slice = Math.Max(0, parsed);
            if (_current.Slices > 1 && slice >= _current.Slices) slice = _current.Slices - 1;

            int stride = Math.Max(1, (int)Math.Ceiling(_current.DepthCount / (double)MaxPlotPoints));
            LineSeries series = new LineSeries
            {
                Title = _current.Name + (_current.Slices > 1 ? $" [slice {slice}]" : string.Empty),
                StrokeThickness = 1.4,
                MarkerType = ChkShowMarkers.IsChecked == true && _current.DepthCount <= 1000
                    ? MarkerType.Circle : MarkerType.None
            };
            int shown = 0, invalid = 0;
            for (int d = 0; d < _current.DepthCount; d += stride)
            {
                int src = d * _current.Slices + slice;
                if (src >= _current.Values.Length) break;
                float v = _current.Values[src];
                if (!IsPlotValue(v)) { invalid++; continue; }
                series.Points.Add(new DataPoint(v, DepthAt(d)));
                shown++;
            }

            PlotModel model = new PlotModel
            {
                Title = _current.Name,
                TextColor = OxyColors.Black,
                PlotAreaBackground = OxyColors.WhiteSmoke,
                Background = OxyColors.White
            };
            model.Axes.Add(new LinearAxis
            {
                Position = AxisPosition.Bottom,
                Title = "数值 Value (" + _current.Unit + ")",
                MajorGridlineStyle = LineStyle.Solid,
                MajorGridlineColor = OxyColors.LightGray
            });
            model.Axes.Add(new LinearAxis
            {
                Position = AxisPosition.Left,
                Title = "深度 Depth (m)",
                StartPosition = 1,
                EndPosition = 0,
                MajorGridlineStyle = LineStyle.Solid,
                MajorGridlineColor = OxyColors.LightGray
            });
            model.Series.Add(series);
            CurvePlot.Model = model;
            CurveSummary.Text = $"{_current.Name} | {(_current.IsWave ? "二维" : "一维")} | {_current.DepthCount} 深度点"
                + $" × {_current.Slices} 切片 | 绘图 {shown} 点，跳过空值/非法值 {invalid} 点"
                + (_current.IsWave ? $" | 时间间距 {_current.TimeSpacing:F3}" : string.Empty);
        }

        /// <summary>
        /// MRT&A Lab 磁共振技术与应用实验室
        /// 绘制二维热力图：X 为切片、Y 为真实深度（向下增大）；抽样显示，空值与非法值转为 NaN。
        /// Draws the 2-D heat map: slice on X, real depth on Y (increasing downward);
        /// sampled display, invalid values become NaN.
        /// </summary>
        private void DrawHeatMap()
        {
            CurrentCurve c = _current!;
            int depthStep = Math.Max(1, (int)Math.Ceiling(c.DepthCount / (double)MaxHeatDepth));
            int sliceStep = Math.Max(1, (int)Math.Ceiling(c.Slices / (double)MaxHeatSlices));
            int shownDepth = (c.DepthCount + depthStep - 1) / depthStep;
            int shownSlices = (c.Slices + sliceStep - 1) / sliceStep;
            double[,] data = new double[shownSlices, shownDepth];
            List<double> valid = new List<double>();
            int invalid = 0;

            for (int d = 0; d < shownDepth; d++)
            {
                int srcDepth = Math.Min(c.DepthCount - 1, d * depthStep);
                for (int s = 0; s < shownSlices; s++)
                {
                    int srcSlice = Math.Min(c.Slices - 1, s * sliceStep);
                    int src = srcDepth * c.Slices + srcSlice;
                    double v = src < c.Values.Length ? c.Values[src] : double.NaN;
                    if (IsPlotValue((float)v))
                    {
                        data[s, d] = v;
                        valid.Add(v);
                    }
                    else
                    {
                        data[s, d] = double.NaN;
                        invalid++;
                    }
                }
            }

            double min = 0, max = 1;
            if (valid.Count > 0)
            {
                valid.Sort();
                min = valid[Math.Min(valid.Count - 1, (int)(0.02 * (valid.Count - 1)))];
                max = valid[Math.Max(0, (int)(0.98 * (valid.Count - 1)))];
                if (max - min < 1e-9) { min -= 1; max += 1; }
            }

            double y0 = DepthAt(0);
            double y1 = DepthAt(Math.Min(c.DepthCount - 1, (shownDepth - 1) * depthStep));
            double yStep = shownDepth > 1 ? Math.Abs(y1 - y0) / (shownDepth - 1)
                : (c.DepthSpacing > 0 ? c.DepthSpacing : 0.1);
            if (y1 <= y0) y1 = y0 + yStep;

            PlotModel model = new PlotModel
            {
                Title = c.Name + " 热力图 / HeatMap",
                TextColor = OxyColors.Black,
                PlotAreaBackground = OxyColors.WhiteSmoke,
                Background = OxyColors.White
            };
            model.Axes.Add(new LinearAxis
            {
                Position = AxisPosition.Bottom,
                Title = $"切片 Slice（步长 {sliceStep}）",
                MajorStep = Math.Max(1, shownSlices / 8),
                MajorGridlineStyle = LineStyle.Solid,
                MajorGridlineColor = OxyColors.LightGray
            });
            model.Axes.Add(new LinearAxis
            {
                Position = AxisPosition.Left,
                Title = "深度 Depth (m)",
                StartPosition = 1,
                EndPosition = 0,
                Minimum = y0 - yStep / 2,
                Maximum = y1 + yStep / 2,
                MajorGridlineStyle = LineStyle.Solid,
                MajorGridlineColor = OxyColors.LightGray
            });
            model.Axes.Add(new LinearColorAxis
            {
                Position = AxisPosition.Right,
                Title = "数值 Value (" + c.Unit + ")",
                Palette = OxyPalettes.Jet(128),
                Minimum = min,
                Maximum = max
            });
            model.Series.Add(new HeatMapSeries
            {
                X0 = 0,
                X1 = Math.Max(0, shownSlices - 1),
                Y0 = y0,
                Y1 = y1,
                Data = data,
                Interpolate = true
            });
            CurvePlot.Model = model;
            CurveSummary.Text = $"{c.Name} | 热力图 {shownDepth} 深度点 × {shownSlices} 切片（原 {c.DepthCount} × {c.Slices}）"
                + $" | 色彩范围 {min:G4}~{max:G4}（2%~98% 分位）| 跳过 {invalid} 个空值/非法值";
            Log($"热力图 / HeatMap: {c.Name}，抽样 {shownDepth}×{shownSlices}，"
                + $"有效值 {valid.Count}，跳过 {invalid}，色彩范围 {min:G4}~{max:G4}");
        }

        /// <summary>切换显示模式后重绘 / Redraws when the view mode changes.</summary>
        private void ViewModeComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (IsLoaded) DrawCurrent();
        }

        /// <summary>应用指定切片后重绘 / Redraws with the selected slice.</summary>
        private void BtnApplySlice_Click(object sender, RoutedEventArgs e)
        {
            if (_current == null) { Log("请先选择曲线 / Select a curve first"); return; }
            if (ViewModeComboBox.SelectedIndex == 1 && _current.Slices > 1)
                Log("热力图模式下切片输入框不生效；请切换到一维曲线模式查看单层曲线。");
            DrawCurrent();
        }

        #endregion

        #region 二维曲线自检 / 2-D curve self-check

        /// <summary>对当前文件全部二维曲线做一致性自检 / Runs consistency checks on all 2-D curves.</summary>
        private void BtnCheck2D_Click(object sender, RoutedEventArgs e)
        {
            if (_operator == null) { Log("请先打开文件 / Open a file first"); return; }
            try
            {
                List<string> waves = _allCurves.Where(c => c.Type == LoggingDataType.Wave)
                    .Select(c => c.Name).ToList();
                if (waves.Count == 0) { Log("当前文件无二维曲线 / No 2-D curve in this file"); return; }

                int pass = 0, fail = 0, fallback = 0, skipped = 0;
                Log($"二维自检开始 / 2-D check start: {waves.Count} 条曲线");
                foreach (string name in waves.Take(MaxCheckCurves))
                {
                    IWave? a = _operator.ReadWave(name);
                    if (a == null)
                    {
                        ICurve? c = _operator.ReadCurve(name);
                        fallback++;
                        Log($"回退一维 / 1-D fallback: {name}"
                            + (c == null ? "（读取失败 / read failed）" : $"（{c.Values.Length} 点）"));
                        continue;
                    }
                    long expected = (long)a.DepthSampleCount * a.TimeSampleCount;
                    if (expected > 20_000_000L)
                    {
                        skipped++;
                        Log($"跳过 / Skipped: {name}（{expected} 点，超过 2000 万阈值 / above threshold）");
                        continue;
                    }
                    IWave? b = _operator.ReadWave(name);
                    bool reproducible = b != null && b.Values.Length == a.Values.Length
                        && Checksum(b.Values) == Checksum(a.Values);
                    bool shape = a.Values.Length == expected;
                    int invalid = a.Values.Count(v => !IsPlotValue(v));
                    bool ok = reproducible && shape;
                    if (ok) pass++; else fail++;
                    Log($"{(ok ? "通过 / PASS" : "异常 / FAIL")}: {name} | {a.DepthSampleCount}×{a.TimeSampleCount}"
                        + $" | 点数 {a.Values.Length}/{expected} | 两次一致 {reproducible}"
                        + $" | 空值/非法值 {invalid} | 阈值 {a.TimeSpacing:G4}"
                        + (invalid > 0 ? "（绘图时跳过，数据原样保留 / skipped in plot only）" : string.Empty));
                }
                if (waves.Count > MaxCheckCurves)
                    Log($"仅检查前 {MaxCheckCurves} 条，其余 {waves.Count - MaxCheckCurves} 条未检查 / not checked");
                Log($"二维自检结束 / 2-D check done: 通过 {pass}，异常 {fail}，回退一维 {fallback}，跳过 {skipped}");
            }
            catch (Exception ex)
            {
                Log($"二维自检异常 / Check exception: {ex.GetType().Name} - {ex.Message}");
            }
        }

        /// <summary>计算确定性抽样校验和 / Computes a deterministic sampled checksum.</summary>
        private static string Checksum(float[] values)
        {
            int stride = Math.Max(1, values.Length / CheckSampleCount);
            using MemoryStream ms = new MemoryStream();
            for (int i = 0; i < values.Length; i += stride)
            {
                byte[] bytes = BitConverter.GetBytes(values[i]);
                ms.Write(bytes, 0, bytes.Length);
            }
            return Convert.ToHexString(SHA256.HashData(ms.ToArray()));
        }

        #endregion

        #region 名称清单导出 / Curve-name export

        /// <summary>按用户选择导出原始曲线名或 LIS 别名清单 / Exports original names or LIS aliases.</summary>
        private void BtnExportNames_Click(object sender, RoutedEventArgs e)
        {
            if (_operator == null || _allCurves.Count == 0)
            {
                Log("请先打开文件 / Open a file first");
                return;
            }

            bool useAlias = NameModeComboBox.SelectedIndex == 1;
            Microsoft.Win32.SaveFileDialog dialog = new Microsoft.Win32.SaveFileDialog
            {
                Filter = "文本文件 (*.txt)|*.txt|CSV 文件 (*.csv)|*.csv|所有文件 (*.*)|*.*",
                DefaultExt = ".txt",
                FileName = Path.GetFileNameWithoutExtension(FilePathTextBox.Text?.Trim()) + "_曲线名清单.txt",
                Title = "导出曲线名清单 / Export curve names"
            };
            if (dialog.ShowDialog(this) != true) return;
            ExportNames(dialog.FileName, useAlias);
        }

        /// <summary>按指定模式写出名称清单（自动化测试可直接调用）/ Writes the name list for tests.</summary>
        internal void ExportNames(string path, bool useAlias)
        {
            List<string> lines = new List<string>();
            int fallbacks = 0;
            foreach (AdiCurveInfo info in _allCurves)
            {
                string name = useAlias ? info.Alias : info.Name;
                if (useAlias && string.IsNullOrWhiteSpace(name))
                {
                    name = info.Name;
                    fallbacks++;
                }
                lines.Add(name);
            }

            try
            {
                File.WriteAllLines(path, lines, new System.Text.UTF8Encoding(true));
                Log($"名称清单已导出 / Exported: {path}（{lines.Count} 行，"
                    + (useAlias ? "LIS别名" : "原始名") + (fallbacks > 0 ? $"，{fallbacks} 条无别名回退原始名" : string.Empty) + "）");
            }
            catch (Exception ex)
            {
                Log($"导出失败 / Export failed: {ex.GetType().Name} - {ex.Message}");
            }
        }

        #endregion

        #region 状态与日志 / Status and log

        /// <summary>设置状态文本 / Sets the status text.</summary>
        private void SetStatus(string text) => StatusTextBlock.Text = text;

        /// <summary>追加一条日志 / Appends a log line.</summary>
        private void Log(string message)
        {
            LogList.Items.Add(DateTime.Now.ToString("HH:mm:ss", CultureInfo.InvariantCulture) + "  " + message);
            if (LogList.Items.Count > 0) LogList.ScrollIntoView(LogList.Items[LogList.Items.Count - 1]);
        }

        /// <summary>清空日志 / Clears the log.</summary>
        private void BtnClearLog_Click(object sender, RoutedEventArgs e) => LogList.Items.Clear();

        /// <summary>深度坐标 / Depth coordinate of a depth point.</summary>
        private double DepthAt(int depthIndex)
        {
            if (_current == null) return 0;
            float step = _current.DepthSpacing > 0 ? _current.DepthSpacing : 0.1f;
            return _current.TopDepth + depthIndex * step;
        }

        /// <summary>判断数值是否适合绘图 / Whether a value is suitable for plotting.</summary>
        private static bool IsPlotValue(float v) =>
            !float.IsNaN(v) && !float.IsInfinity(v) && v > -9000 && Math.Abs(v) < 1e12;

        /// <summary>格式化单值 / Formats one value.</summary>
        private static string FormatValue(float v)
        {
            if (float.IsNaN(v)) return "NaN";
            if (float.IsPositiveInfinity(v)) return "+Inf";
            if (float.IsNegativeInfinity(v)) return "-Inf";
            return v.ToString("F4", CultureInfo.InvariantCulture);
        }

        #endregion
    }

    /// <summary>
    /// MRT&A Lab 磁共振技术与应用实验室
    /// 曲线集树节点：数据集节点或曲线节点 / Dataset or curve node of the curve tree.
    /// </summary>
    public sealed class AdiTreeNode
    {
        /// <summary>显示文本 / Display text.</summary>
        public string Header { get; set; } = string.Empty;
        /// <summary>别名显示文本（含 LIS 前缀）/ Alias display text with LIS prefix.</summary>
        public string AliasText { get; set; } = string.Empty;
        /// <summary>类型说明或条数 / Type text or child count.</summary>
        public string TypeText { get; set; } = string.Empty;
        /// <summary>数据集名或完整曲线名 / Dataset name or full curve name.</summary>
        public string FullName { get; set; } = string.Empty;
        /// <summary>是否为曲线集节点 / Whether this node is a dataset.</summary>
        public bool IsDataset { get; set; }
        /// <summary>子节点 / Child nodes.</summary>
        public List<AdiTreeNode> Children { get; } = new List<AdiTreeNode>();
    }

    /// <summary>
    /// MRT&A Lab 磁共振技术与应用实验室
    /// 数值表行：索引、深度、切片与文本值 / Value-grid row: index, depth, slice and formatted value.
    /// </summary>
    public sealed class AdiValueRow
    {
        /// <summary>创建一行 / Creates a row.</summary>
        public AdiValueRow(int index, double depth, int slice, string valueText, string alias)
        {
            Index = index;
            Depth = depth;
            Slice = slice;
            ValueText = valueText;
            Alias = alias;
        }

        /// <summary>展平索引 / Flattened index.</summary>
        public int Index { get; }
        /// <summary>深度（米）/ Depth in metres.</summary>
        public double Depth { get; }
        /// <summary>切片序号 / Slice index.</summary>
        public int Slice { get; }
        /// <summary>数值文本 / Formatted value.</summary>
        public string ValueText { get; }
        /// <summary>LIS 别名 / LIS alias.</summary>
        public string Alias { get; }
    }

    /// <summary>
    /// MRT&A Lab 磁共振技术与应用实验室
    /// 当前曲线的展平上下文 / Flattened context of the currently selected curve.
    /// </summary>
    internal sealed class CurrentCurve
    {
        /// <summary>曲线名 / Curve name.</summary>
        public string Name { get; set; } = string.Empty;
        /// <summary>LIS 别名 / LIS alias.</summary>
        public string Alias { get; set; } = string.Empty;
        /// <summary>展平数值 / Flattened values.</summary>
        public float[] Values { get; set; } = Array.Empty<float>();
        /// <summary>深度点数 / Depth point count.</summary>
        public int DepthCount { get; set; }
        /// <summary>每深度点切片数 / Slices per depth point.</summary>
        public int Slices { get; set; } = 1;
        /// <summary>起始深度 / Top depth.</summary>
        public float TopDepth { get; set; }
        /// <summary>深度间距 / Depth spacing.</summary>
        public float DepthSpacing { get; set; } = 1f;
        /// <summary>时间间距 / Time spacing.</summary>
        public float TimeSpacing { get; set; } = 1f;
        /// <summary>单位 / Unit.</summary>
        public string Unit { get; set; } = string.Empty;
        /// <summary>是否为二维曲线 / Whether the curve is two-dimensional.</summary>
        public bool IsWave { get; set; }
    }

    /// <summary>
    /// MRT&A Lab 磁共振技术与应用实验室
    /// 曲线列表项：完整曲线名、LIS 别名与类型 / Curve list item: full name, LIS alias and type.
    /// </summary>
    internal sealed class AdiCurveInfo
    {
        /// <summary>完整曲线名（数据集名.曲线名）/ Full curve name.</summary>
        public string Name { get; set; } = string.Empty;
        /// <summary>LIS 别名 / LIS alias.</summary>
        public string Alias { get; set; } = string.Empty;
        /// <summary>曲线类型 / Curve type.</summary>
        public LoggingDataType Type { get; set; } = LoggingDataType.Curve;
    }
}
