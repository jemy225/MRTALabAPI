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
using Mrta.BaseIO.Log.Format_CFF;
using OxyPlot;
using OxyPlot.Axes;
using OxyPlot.Series;

namespace Mrta.NMRStudio.DataTests
{
    /// <summary>
    /// MRT&A Lab 磁共振技术与应用实验室
    /// CFF 只读可视化测试窗口：参照 ADI 测试程序布局，曲线列表、一维波形、二维热力图、数值表，
    /// 并验证把 CFF 数据转换为 MRTA 格式。
    /// CFF read-only visual test window modeled on the ADI test program: curve list, 1-D waveform,
    /// 2-D heat map, value grid and verification of CFF→MRTA conversion.
    /// </summary>
    /// <remarks>
    /// 坐标约定：深度为纵轴（Y，向下增大），数值为横轴（X）；
    /// 二维曲线按「深度点 × 切片」展平，索引 = 深度序号 × 切片数 + 切片序号。
    /// Depth is Y (increasing downward) and value is X; a 2-D curve is flattened as depth x slice.
    /// </remarks>
    public partial class CFFOperatorTestWindow : Window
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

        private CFFOperator? _operator;
        private readonly List<CffCurveRow> _allCurves = new List<CffCurveRow>();
        private readonly ObservableCollection<CffValueRow> _valueRows = new ObservableCollection<CffValueRow>();
        private CffCurrentCurve? _current;

        #endregion

        #region 视图行模型 / View-row models

        /// <summary>MRT&A Lab 磁共振技术与应用实验室 / 曲线列表行 / Curve-list row.</summary>
        private sealed class CffCurveRow
        {
            public string Name { get; set; } = string.Empty;
            public LoggingDataType Type { get; set; }
            public int DepthCount { get; set; }
            public int TimeCount { get; set; }
            public string Display => $"{Name}  [{Type}, {DepthCount}×{TimeCount}]";
        }

        /// <summary>MRT&A Lab 磁共振技术与应用实验室 / 数值表行 / Value-grid row.</summary>
        private sealed class CffValueRow
        {
            public CffValueRow(int index, double depth, int slice, string valueText)
            {
                Index = index;
                Depth = depth;
                Slice = slice;
                ValueText = valueText;
            }

            public int Index { get; }
            public double Depth { get; }
            public int Slice { get; }
            public string ValueText { get; }
        }

        /// <summary>MRT&A Lab 磁共振技术与应用实验室 / 当前曲线的展平上下文 / Flattened context of the current curve.</summary>
        private sealed class CffCurrentCurve
        {
            public string Name { get; set; } = string.Empty;
            public float[] Values { get; set; } = Array.Empty<float>();
            public int DepthCount { get; set; }
            public int Slices { get; set; } = 1;
            public float TopDepth { get; set; }
            public float DepthSpacing { get; set; } = 1f;
            public float TimeSpacing { get; set; } = 1f;
            public string Unit { get; set; } = string.Empty;
            public bool IsWave { get; set; }
        }

        #endregion

        #region 构造与生命周期 / Constructor and lifecycle

        public CFFOperatorTestWindow()
        {
            InitializeComponent();
            ValueDataGrid.ItemsSource = _valueRows;
            Log("就绪：选择 CFF 文件并打开（只读）。");
            Log("坐标约定：深度为纵轴、数值为横轴；二维曲线按「深度点 × 切片」展开。");
        }

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            CloseCurrent();
        }

        #endregion

        #region 文件操作 / File operations

        private void BtnSelectFile_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog
            {
                Filter = "CFF 文件 (*.cff)|*.cff|所有文件 (*.*)|*.*",
                Title = "选择 CFF 文件"
            };
            if (dialog.ShowDialog() == true)
            {
                FilePathTextBox.Text = dialog.FileName;
                BtnOpenFile_Click(sender, e); // 选择后直接打开 / Open immediately after selection
            }
        }

        private void BtnOpenFile_Click(object sender, RoutedEventArgs e)
        {
            CloseCurrent();
            string file = FilePathTextBox.Text?.Trim() ?? string.Empty;
            if (!File.Exists(file))
            {
                SetStatus("文件不存在 / File not found");
                return;
            }

            CFFOperator op = new CFFOperator();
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
                CffCurve? curve = FindCurve(op, name);
                if (curve == null) continue;
                _allCurves.Add(new CffCurveRow
                {
                    Name = name,
                    Type = types.TryGetValue(name, out LoggingDataType t) ? t : LoggingDataType.Curve,
                    DepthCount = curve.NumLev,
                    TimeCount = curve.Dimension * curve.NumPoint
                });
            }
            ApplyFilter();
            EchoDataGrid.ItemsSource = op.EchoGroups;
            foreach (string line in op.Log.Take(30)) Log(line);
            SetStatus($"已打开：{_allCurves.Count} 条曲线，{op.EchoGroups.Count} 组回波");
            Log($"打开成功：{Path.GetFileName(file)}，{_allCurves.Count} 条曲线，{op.EchoGroups.Count} 组回波");
        }

        private void BtnCloseFile_Click(object sender, RoutedEventArgs e)
        {
            CloseCurrent();
            SetStatus("已关闭 / Closed");
        }

        private void CloseCurrent()
        {
            _operator?.Dispose();
            _operator = null;
            _allCurves.Clear();
            _current = null;
            _valueRows.Clear();
            CurveListBox.ItemsSource = null;
            EchoDataGrid.ItemsSource = null;
            CurvePlotView.Model = null;
            CurveSummary.Text = "选择曲线查看波形 / Select a curve to preview";
        }

        #endregion

        #region 曲线选择与读取 / Curve selection and reading

        private void FilterTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            ApplyFilter();
        }

        private void ApplyFilter()
        {
            string filter = FilterTextBox.Text?.Trim() ?? string.Empty;
            IEnumerable<CffCurveRow> source = string.IsNullOrEmpty(filter)
                ? _allCurves
                : _allCurves.Where(r => r.Name.IndexOf(filter, StringComparison.OrdinalIgnoreCase) >= 0);
            CurveListBox.ItemsSource = source.ToList();
            TreeSummary.Text = $"曲线 {_allCurves.Count} 条 / 显示 {CurveListBox.Items.Count} 条";
        }

        private void CurveListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (CurveListBox.SelectedItem is CffCurveRow row)
                ReadCurveCore(row.Name);
        }

        /// <summary>重新读取当前选中曲线 / Re-reads the currently selected curve.</summary>
        private void BtnReadCurve_Click(object sender, RoutedEventArgs e)
        {
            if (_operator == null) { Log("请先打开文件 / Open a file first"); return; }
            if (CurveListBox.SelectedItem is CffCurveRow row)
                ReadCurveCore(row.Name);
            else
                Log("请先选择曲线 / Select a curve first");
        }

        /// <summary>读取曲线并按类型构建展平上下文 / Reads a curve into a flattened context.</summary>
        private void ReadCurveCore(string name)
        {
            if (_operator == null) return;
            try
            {
                CffCurve? curve = FindCurve(_operator, name);
                if (curve == null) { Log("读取失败 / Read failed: " + name); return; }

                int slices = curve.IsWave ? Math.Max(1, curve.Dimension * curve.NumPoint) : 1;
                float[] values = curve.IsWave
                    ? (_operator.ReadWaveValue(name) ?? Array.Empty<float>())
                    : (_operator.ReadCurveValue(name) ?? Array.Empty<float>());
                if (values.Length == 0)
                {
                    _current = null;
                    CurvePlotView.Model = null;
                    _valueRows.Clear();
                    CurveSummary.Text = name + "：无数据 / No data";
                    Log("读取失败（无数据）/ No data: " + name);
                    return;
                }

                int depthCount = slices > 1 ? Math.Max(1, values.Length / slices) : values.Length;
                _current = new CffCurrentCurve
                {
                    Name = name,
                    Values = values,
                    DepthCount = depthCount,
                    Slices = slices,
                    TopDepth = curve.TopDepth,
                    DepthSpacing = curve.DepthSpacing > 0 ? curve.DepthSpacing : 1f,
                    TimeSpacing = curve.LevelSpacing > 0 ? curve.LevelSpacing : 1f,
                    Unit = curve.Unit,
                    IsWave = curve.IsWave
                };
                Log(curve.IsWave
                    ? $"ReadWave {name}: {depthCount} 深度点 × {slices} 切片，点数 {values.Length}，采样间距 {curve.LevelSpacing:F3}"
                    : $"ReadCurve {name}: {depthCount} 点，深度 {curve.TopDepth:F3}~{curve.BottomDepth:F3} m");
                BuildValueRows();
                DrawCurrent();
            }
            catch (Exception ex)
            {
                Log($"读取异常 / Read exception: {ex.GetType().Name} - {ex.Message}");
            }
        }

        private static CffCurve? FindCurve(CFFOperator op, string name)
        {
            return op.GetCffCurve(name);
        }

        /// <summary>填充数值表（最多 3000 行）/ Fills the value grid (at most 3000 rows).</summary>
        private void BuildValueRows()
        {
            _valueRows.Clear();
            if (_current == null) return;
            int count = Math.Min(MaxValueRows, _current.Values.Length);
            for (int i = 0; i < count; i++)
            {
                _valueRows.Add(new CffValueRow(
                    i,
                    _current.TopDepth + (i / _current.Slices) * _current.DepthSpacing,
                    i % _current.Slices,
                    FormatValue(_current.Values[i])));
            }
        }

        #endregion

        #region 绘图 / Plotting

        /// <summary>按当前显示模式绘图 / Draws the plot for the current view mode.</summary>
        private void DrawCurrent()
        {
            if (_current == null) return;
            if (_current.Values.Length == 0)
            {
                CurvePlotView.Model = null;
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
            CurvePlotView.Model = model;
            CurveSummary.Text = $"{_current.Name} | {(_current.IsWave ? "二维" : "一维")} | {_current.DepthCount} 深度点"
                + $" × {_current.Slices} 切片 | 绘图 {shown} 点，跳过空值/非法值 {invalid} 点"
                + (_current.IsWave ? $" | 采样间距 {_current.TimeSpacing:F3}" : string.Empty);
        }

        /// <summary>
        /// MRT&A Lab 磁共振技术与应用实验室
        /// 绘制二维热力图：X 为切片、Y 为真实深度（向下增大）；抽样显示，空值与非法值转为 NaN。
        /// Draws the 2-D heat map: slice on X, real depth on Y (increasing downward);
        /// sampled display, invalid values become NaN.
        /// </summary>
        private void DrawHeatMap()
        {
            CffCurrentCurve c = _current!;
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
            CurvePlotView.Model = model;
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

        #region 转换 / Conversion

        private void BtnConvertToMrta_Click(object sender, RoutedEventArgs e)
        {
            string source = FilePathTextBox.Text?.Trim() ?? string.Empty;
            if (_operator == null || !File.Exists(source))
            {
                SetStatus("请先打开 CFF 文件 / Open a CFF file first");
                return;
            }

            SaveFileDialog dialog = new SaveFileDialog
            {
                Filter = "MRTA 文件|*.mrta|所有文件|*.*",
                DefaultExt = ".mrta",
                OverwritePrompt = true,
                FileName = Path.GetFileNameWithoutExtension(source) + ".mrta"
            };
            if (dialog.ShowDialog() != true) return;

            try
            {
                ConversionResult result = FormatConversionEngine.ConvertToMrta(
                    _operator, "CFF", source, dialog.FileName, true, Log);
                SetStatus(result.Success
                    ? $"转换完成：写入 {result.WrittenCurves} 条曲线、{result.WrittenFlows} 项参数"
                    : "转换失败：" + result.Message);
            }
            catch (Exception ex)
            {
                SetStatus("转换异常：" + ex.Message);
                Log("转换异常: " + ex.Message);
            }
        }

        #endregion

        #region 状态与日志 / Status and log

        private void SetStatus(string text) => StatusTextBlock.Text = text;

        private void Log(string message)
        {
            if (LogTextBox == null) return;
            LogTextBox.AppendText(DateTime.Now.ToString("HH:mm:ss", CultureInfo.InvariantCulture) + "  " + message + Environment.NewLine);
            LogTextBox.ScrollToEnd();
        }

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
}
