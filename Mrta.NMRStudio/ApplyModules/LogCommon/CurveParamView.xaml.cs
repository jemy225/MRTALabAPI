using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using Microsoft.Win32;
using Mrta.BaseIO.Base;
using Mrta.NMRStudio.ApplyModules.SLB;
using OxyPlot;
using OxyPlot.Axes;
using OxyPlot.Series;
using OxyPlot.Wpf;
using MessageBox = System.Windows.MessageBox;

namespace Mrta.NMRStudio.ApplyModules.LogCommon
{
    /// <summary>
    /// MRT&A Lab 磁共振技术与应用实验室
    /// 公共「曲线与参数」视图：曲线表/参数表、筛选、单击看属性、双击名称列看图/看值。
    /// 双击弹窗支持横轴线性/对数切换、导出曲线值，二维曲线支持色标刻度设置。
    /// </summary>
    public partial class CurveParamView : UserControl
    {
        private const int MaxPlotPoints = 20000;
        private const double NullSentinel = -9999;

        private readonly ObservableCollection<SlbCurveRow> _CurveRows = new ObservableCollection<SlbCurveRow>();
        private readonly ObservableCollection<SlbParamRow> _ParamRows = new ObservableCollection<SlbParamRow>();
        private readonly Dictionary<string, string> _ParameterValues =
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        private ICollectionView _CurveView;
        private ICollectionView _ParamView;

        /// <summary>曲线行集合（宿主填充，控件只显示）。</summary>
        public ObservableCollection<SlbCurveRow> Curves { get { return _CurveRows; } }
        /// <summary>参数行集合（宿主填充，控件只显示）。</summary>
        public ObservableCollection<SlbParamRow> Parameters { get { return _ParamRows; } }
        /// <summary>参数名 → Flow 值（宿主填充，供双击看值）。</summary>
        public Dictionary<string, string> ParameterValues { get { return _ParameterValues; } }

        /// <summary>
        /// 曲线采样值读取委托：宿主按自身数据源（DLIS 原始 / MRTA 工区）实现。
        /// 入参曲线名与数据类型，返回展平采样值；返回 null 表示无值。
        /// </summary>
        public Func<string, LoggingDataType, float[]?>? ValueReader { get; set; }

        /// <summary>扫描状态文本（宿主更新）。</summary>
        public string ScanStatus
        {
            get { return ScanStatusTextBlock.Text; }
            set { ScanStatusTextBlock.Text = value ?? string.Empty; }
        }

        public CurveParamView()
        {
            InitializeComponent();
            CurveDataGrid.ItemsSource = _CurveRows;
            ParamDataGrid.ItemsSource = _ParamRows;
            _CurveView = CollectionViewSource.GetDefaultView(_CurveRows);
            _CurveView.Filter = CurveFilter;
            _ParamView = CollectionViewSource.GetDefaultView(_ParamRows);
            _ParamView.Filter = ParamFilter;
        }

        /// <summary>供宿主在填充数据后刷新筛选视图。</summary>
        public void RefreshViews()
        {
            _CurveView?.Refresh();
            _ParamView?.Refresh();
        }

        #region 筛选

        private bool CurveFilter(object item)
        {
            if (!(item is SlbCurveRow row)) return false;
            string text = CurveFilterTextBox.Text.Trim();
            if (text.Length == 0) return true;
            return row.Name.IndexOf(text, StringComparison.OrdinalIgnoreCase) >= 0
                || row.OutputName.IndexOf(text, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private bool ParamFilter(object item)
        {
            if (!(item is SlbParamRow row)) return false;
            string text = ParamFilterTextBox.Text.Trim();
            if (text.Length == 0) return true;
            return row.Name.IndexOf(text, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private void CurveFilterTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            _CurveView?.Refresh();
        }

        private void ParamFilterTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            _ParamView?.Refresh();
        }

        #endregion

        #region 单击看属性 / 双击看图 / 看值

        private void CurveDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (!(CurveDataGrid.SelectedItem is SlbCurveRow row)) return;
            ShowCurveInfo(row);
        }

        private void ShowCurveInfo(SlbCurveRow row)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("曲线名称：" + row.Name);
            sb.AppendLine("输出名称：" + row.OutputName);
            sb.AppendLine("曲线类型：" + row.CurveType + "（" + row.DataType + "）");
            sb.AppendLine("单位：" + (string.IsNullOrWhiteSpace(row.Unit) ? "（空）" : row.Unit));
            sb.AppendLine("是否勾选：" + (row.IsSelected ? "是" : "否"));
            sb.AppendLine("序号：" + row.No);
            ICurve? c = row.Source;
            if (c != null)
            {
                sb.AppendLine("深度单位：" + c.DepthUnit + "（原始 " + c.SourceDepthUnit + "，换算系数 " +
                    c.DepthUnitFactor.ToString("G", CultureInfo.InvariantCulture) + "）");
                sb.AppendLine("顶深：" + c.TopDepth.ToString("F3", CultureInfo.InvariantCulture) + " m");
                sb.AppendLine("底深：" + c.BottomDepth.ToString("F3", CultureInfo.InvariantCulture) + " m");
                sb.AppendLine("深度间隔：" + c.DepthSpacing.ToString("F3", CultureInfo.InvariantCulture) + " m");
            }
            else
            {
                sb.AppendLine("顶深：" + row.TopDepth.ToString("F3", CultureInfo.InvariantCulture) + " m");
                sb.AppendLine("底深：" + row.BottomDepth.ToString("F3", CultureInfo.InvariantCulture) + " m");
                sb.AppendLine("深度间隔：" + row.DepthSpacing.ToString("F3", CultureInfo.InvariantCulture) + " m");
            }
            sb.AppendLine("深度采样点数：" + row.DepthSampleCount);
            sb.AppendLine("时间采样点数：" + row.TimeSampleCount);
            if (row.DataType == LoggingDataType.Wave || row.DataType == LoggingDataType.Array)
            {
                if (c is IWave wave)
                {
                    sb.AppendLine("时间采样间隔：" + wave.TimeSpacing.ToString("G", CultureInfo.InvariantCulture) + " ms");
                    sb.AppendLine("时间起始：" + wave.TimeBegin.ToString("G", CultureInfo.InvariantCulture) + " ms");
                }
                sb.AppendLine("探头数量：" + row.ArrayCount);
            }
            if (c != null) sb.AppendLine("采样值个数：" + c.Values.Length);
            InfoTextBox.Text = sb.ToString();
        }

        private void ParamDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (!(ParamDataGrid.SelectedItem is SlbParamRow row)) return;
            string value = _ParameterValues.TryGetValue(row.Name, out string? v) ? v : string.Empty;
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("参数名称：" + row.Name);
            sb.AppendLine("是否勾选：" + (row.IsSelected ? "是" : "否"));
            sb.AppendLine("来源：DLIS / 工区参数对象（Flow 流）");
            sb.AppendLine("参数值长度：" + (value == null ? 0 : value.Length) + " 字符");
            sb.AppendLine("参数值：");
            sb.AppendLine(string.IsNullOrEmpty(value) ? "（空值）" : value);
            InfoTextBox.Text = sb.ToString();
        }

        /// <summary>取双击事件实际落在的列标题；只处理名称列。</summary>
        private static string? ClickedColumnHeader(object originalSource)
        {
            DependencyObject? obj = originalSource as DependencyObject;
            while (obj != null && !(obj is DataGridCell)) obj = VisualTreeHelper.GetParent(obj);
            return (obj as DataGridCell)?.Column?.Header?.ToString();
        }

        private void CurveDataGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (!string.Equals(ClickedColumnHeader(e.OriginalSource), "名称", StringComparison.Ordinal)) return;
            if (!(CurveDataGrid.SelectedItem is SlbCurveRow row)) return;
            if (string.IsNullOrWhiteSpace(row.Name)) return;
            if (ValueReader == null)
            {
                MessageBox.Show("当前模块未配置曲线读值方式，无法查看曲线值。", "查看曲线",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            try
            {
                float[]? values = ValueReader(row.Name, row.DataType);
                if (values == null || values.Length == 0)
                {
                    MessageBox.Show("该曲线没有采样值（可能为派生/解释曲线）。", "查看曲线",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }
                if (row.DataType == LoggingDataType.Curve) ShowCurveWindow(row, values);
                else ShowHeatMapWindow(row, values);
            }
            catch (Exception ex)
            {
                MessageBox.Show("读取曲线失败：" + ex.Message, "查看曲线",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ParamDataGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (!string.Equals(ClickedColumnHeader(e.OriginalSource), "参数名称", StringComparison.Ordinal)) return;
            if (!(ParamDataGrid.SelectedItem is SlbParamRow row)) return;
            string value = _ParameterValues.TryGetValue(row.Name, out string? v) ? v : string.Empty;
            if (string.IsNullOrEmpty(value)) value = "（空值）";
            MessageBox.Show("参数 " + row.Name + " 的值：\n\n" + value, "参数值",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }

        #endregion

        #region 预览弹窗与绘图

        /// <summary>绘图弹窗：上方工具条 + 下方 PlotView。</summary>
        private static Window NewPlotWindow(string title, out StackPanel toolbar)
        {
            Window win = new Window
            {
                Title = title,
                Width = 880,
                Height = 600,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                Owner = Application.Current?.Windows.OfType<Window>().FirstOrDefault(w => w.IsActive)
            };
            Grid root = new Grid();
            root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            root.RowDefinitions.Add(new RowDefinition());
            toolbar = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(6, 5, 6, 2) };
            PlotView view = new PlotView();
            Grid.SetRow(toolbar, 0);
            Grid.SetRow(view, 1);
            root.Children.Add(toolbar);
            root.Children.Add(view);
            win.Content = root;
            return win;
        }

        private static PlotModel BuildCurveModel(float[] x, float[] y, string title, string unit, bool logX)
        {
            PlotModel model = new PlotModel
            {
                Title = title + " (" + unit + ")",
                TextColor = OxyColors.Black,
                PlotAreaBackground = OxyColors.WhiteSmoke,
                Background = OxyColors.White
            };
            if (logX)
            {
                double minPositive = double.PositiveInfinity;
                double maxPositive = double.NegativeInfinity;
                foreach (float value in x)
                {
                    if (value <= 0 || value <= NullSentinel) continue;
                    minPositive = Math.Min(minPositive, value);
                    maxPositive = Math.Max(maxPositive, value);
                }
                if (double.IsPositiveInfinity(minPositive)) { minPositive = 1e-6; maxPositive = 1; }
                if (maxPositive <= minPositive) maxPositive = minPositive * 10;
                model.Axes.Add(new LogarithmicAxis
                {
                    Position = AxisPosition.Bottom,
                    Title = "数值 Value（对数）",
                    Minimum = Math.Max(1e-6, minPositive),
                    Maximum = maxPositive
                });
            }
            else
            {
                model.Axes.Add(new LinearAxis { Position = AxisPosition.Bottom, Title = "数值 Value" });
            }
            model.Axes.Add(new LinearAxis
            {
                Position = AxisPosition.Left,
                Title = "深度 Depth (m)",
                StartPosition = 1,
                EndPosition = 0
            });
            LineSeries series = new LineSeries { Title = title, Color = OxyColors.SteelBlue };
            for (int i = 0; i < x.Length && i < y.Length; i++)
            {
                if (x[i] <= NullSentinel || (logX && x[i] <= 0)) continue;
                series.Points.Add(new DataPoint(x[i], y[i]));
            }
            model.Series.Add(series);
            return model;
        }

        private static PlotModel BuildHeatMapModel(double[,] data, int sliceCount,
            double y0, double y1, double yStep, double cMin, double cMax, string title, string unit, bool logX)
        {
            PlotModel model = new PlotModel
            {
                Title = title + " 热力图 / HeatMap",
                TextColor = OxyColors.Black,
                PlotAreaBackground = OxyColors.WhiteSmoke,
                Background = OxyColors.White
            };
            double x0 = logX ? 1 : 0;
            double x1 = logX ? Math.Max(2, sliceCount) : Math.Max(0, sliceCount - 1);
            if (logX)
            {
                model.Axes.Add(new LogarithmicAxis
                {
                    Position = AxisPosition.Bottom,
                    Title = "时间片 / 探头 Slice（对数）",
                    Minimum = 0.9,
                    Maximum = Math.Max(2, sliceCount + 0.5)
                });
            }
            else
            {
                model.Axes.Add(new LinearAxis
                {
                    Position = AxisPosition.Bottom,
                    Title = "时间片 / 探头 Slice",
                    Minimum = -0.5,
                    Maximum = Math.Max(0.5, sliceCount - 0.5),
                    MajorStep = 1,
                    MajorGridlineStyle = LineStyle.Solid,
                    MajorGridlineColor = OxyColors.LightGray
                });
            }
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
            if (cMax <= cMin) cMax = cMin + 1;
            model.Axes.Add(new LinearColorAxis
            {
                Position = AxisPosition.Right,
                Title = "数值 Value (" + unit + ")",
                Palette = OxyPalettes.Jet(128),
                Minimum = cMin,
                Maximum = cMax
            });
            model.Series.Add(new HeatMapSeries
            {
                X0 = x0,
                X1 = x1,
                Y0 = y0,
                Y1 = y1,
                Data = data,
                Interpolate = true
            });
            return model;
        }

        #endregion

        #region 曲线与热力图弹窗

        private static void ShowCurveWindow(SlbCurveRow row, float[] values)
        {
            int stride = values.Length > MaxPlotPoints
                ? (int)Math.Ceiling(values.Length / (double)MaxPlotPoints) : 1;
            int n = (values.Length + stride - 1) / stride;
            float[] x = new float[n];
            float[] y = new float[n];
            double step = row.DepthSpacing > 0 ? row.DepthSpacing : 0.1;
            for (int i = 0; i < n; i++)
            {
                int idx = Math.Min(values.Length - 1, i * stride);
                x[i] = values[idx];
                y[i] = (float)(row.TopDepth + idx * step);
            }

            Window win = NewPlotWindow("曲线预览 - " + row.Name + " (" + row.Unit + ")", out StackPanel toolbar);
            PlotView view = (PlotView)((Grid)win.Content).Children[1];
            CheckBox logBox = new CheckBox { Content = "横坐标对数", Margin = new Thickness(0, 0, 16, 0) };
            Button exportButton = new Button { Content = "导出曲线值", Width = 106 };
            toolbar.Children.Add(logBox);
            toolbar.Children.Add(exportButton);
            logBox.Click += (s, e) => view.Model = BuildCurveModel(x, y, row.Name, row.Unit, logBox.IsChecked == true);
            exportButton.Click += (s, e) => ExportCurveValues(row, values, step);
            view.Model = BuildCurveModel(x, y, row.Name, row.Unit, false);
            win.Show();
        }

        private static void ShowHeatMapWindow(SlbCurveRow row, float[] values)
        {
            int sliceCount;
            if (row.DataType == LoggingDataType.Array)
                sliceCount = Math.Max(1, row.ArrayCount * row.TimeSampleCount);
            else
                sliceCount = Math.Max(1, row.TimeSampleCount);
            if (sliceCount < 1 || sliceCount > values.Length || values.Length % sliceCount != 0) sliceCount = 1;
            int depthCount = Math.Max(1, values.Length / sliceCount);

            int step = depthCount > 2000 ? (int)Math.Ceiling(depthCount / 2000.0) : 1;
            int shown = (depthCount + step - 1) / step;
            double[,] matrix = new double[shown, sliceCount];
            double[] depths = new double[shown];
            double stepDepth = row.DepthSpacing > 0 ? row.DepthSpacing : 0.1;
            for (int d = 0; d < shown; d++)
            {
                int di = Math.Min(depthCount - 1, d * step);
                depths[d] = row.TopDepth + di * stepDepth;
                for (int s = 0; s < sliceCount; s++)
                {
                    int src = di * sliceCount + s;
                    matrix[d, s] = src < values.Length ? values[src] : double.NaN;
                }
            }

            double[,] plotData = new double[sliceCount, shown];
            double min = double.PositiveInfinity, max = double.NegativeInfinity;
            bool any = false;
            for (int d = 0; d < shown; d++)
            {
                for (int s = 0; s < sliceCount; s++)
                {
                    double v = matrix[d, s];
                    bool valid = !double.IsNaN(v) && !double.IsInfinity(v) && v > -9000;
                    plotData[s, d] = valid ? v : double.NaN;
                    if (valid)
                    {
                        any = true;
                        if (v < min) min = v;
                        if (v > max) max = v;
                    }
                }
            }
            if (!any) { min = 0; max = 1; }
            if (max - min < 1e-9)
            {
                double pad = Math.Max(1.0, Math.Abs(min) * 0.01);
                min -= pad;
                max += pad;
            }

            double y0 = depths.Length > 0 ? depths[0] : row.TopDepth;
            double y1 = depths.Length > 1 ? depths[depths.Length - 1] : y0;
            double yStep = shown > 1 ? Math.Abs(y1 - y0) / (shown - 1)
                : (row.DepthSpacing > 0 ? row.DepthSpacing : 0.1);
            if (y1 <= y0) y1 = y0 + yStep;

            Window win = NewPlotWindow("热力图 - " + row.Name + " (" + row.Unit + ")", out StackPanel toolbar);
            PlotView view = (PlotView)((Grid)win.Content).Children[1];
            CheckBox logBox = new CheckBox { Content = "横坐标对数", Margin = new Thickness(0, 0, 12, 0) };
            TextBlock minLabel = new TextBlock { Text = "色标最小", VerticalAlignment = System.Windows.VerticalAlignment.Center };
            TextBox minBox = new TextBox { Width = 68, Margin = new Thickness(4, 0, 10, 0),
                Text = min.ToString("G", CultureInfo.InvariantCulture) };
            TextBlock maxLabel = new TextBlock { Text = "色标最大", VerticalAlignment = System.Windows.VerticalAlignment.Center };
            TextBox maxBox = new TextBox { Width = 68, Margin = new Thickness(4, 0, 10, 0),
                Text = max.ToString("G", CultureInfo.InvariantCulture) };
            Button applyButton = new Button { Content = "应用刻度", Width = 86, Margin = new Thickness(0, 0, 8, 0) };
            Button exportButton = new Button { Content = "导出曲线值", Width = 106 };
            toolbar.Children.Add(logBox);
            toolbar.Children.Add(minLabel);
            toolbar.Children.Add(minBox);
            toolbar.Children.Add(maxLabel);
            toolbar.Children.Add(maxBox);
            toolbar.Children.Add(applyButton);
            toolbar.Children.Add(exportButton);

            double cMin = min, cMax = max;
            applyButton.Click += (s, e) =>
            {
                if (!double.TryParse(minBox.Text, NumberStyles.Float, CultureInfo.InvariantCulture, out double pMin)
                    || !double.TryParse(maxBox.Text, NumberStyles.Float, CultureInfo.InvariantCulture, out double pMax)
                    || pMax <= pMin)
                {
                    MessageBox.Show("色标刻度无效：请填写数值，且最大值需大于最小值。", "二维曲线刻度设置",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                cMin = pMin;
                cMax = pMax;
                view.Model = BuildHeatMapModel(plotData, sliceCount, y0, y1, yStep, cMin, cMax,
                    row.Name, row.Unit, logBox.IsChecked == true);
            };
            logBox.Click += (s, e) => view.Model = BuildHeatMapModel(plotData, sliceCount, y0, y1, yStep,
                cMin, cMax, row.Name, row.Unit, logBox.IsChecked == true);
            exportButton.Click += (s, e) => ExportHeatMapValues(row, values, sliceCount, stepDepth);
            view.Model = BuildHeatMapModel(plotData, sliceCount, y0, y1, yStep, cMin, cMax,
                row.Name, row.Unit, false);
            win.Show();
        }

        #endregion

        #region 导出

        private static void ExportCurveValues(SlbCurveRow row, float[] values, double depthStep)
        {
            SaveFileDialog dlg = new SaveFileDialog
            {
                Title = "导出曲线值",
                Filter = "CSV 文件 (*.csv)|*.csv|所有文件 (*.*)|*.*",
                FileName = SafeFileName(row.Name) + ".csv"
            };
            if (dlg.ShowDialog() != true) return;
            try
            {
                using StreamWriter writer = new StreamWriter(dlg.FileName, false, Encoding.UTF8);
                writer.WriteLine("Depth(m),Value");
                for (int i = 0; i < values.Length; i++)
                {
                    if (values[i] <= NullSentinel) continue;
                    writer.WriteLine((row.TopDepth + i * depthStep).ToString("F4", CultureInfo.InvariantCulture)
                        + "," + values[i].ToString("G", CultureInfo.InvariantCulture));
                }
                MessageBox.Show("曲线值已导出：" + dlg.FileName, "导出曲线值",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("导出失败：" + ex.Message, "导出曲线值", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private static void ExportHeatMapValues(SlbCurveRow row, float[] values, int sliceCount, double depthStep)
        {
            SaveFileDialog dlg = new SaveFileDialog
            {
                Title = "导出二维曲线值",
                Filter = "CSV 文件 (*.csv)|*.csv|所有文件 (*.*)|*.*",
                FileName = SafeFileName(row.Name) + "_2D.csv"
            };
            if (dlg.ShowDialog() != true) return;
            try
            {
                using StreamWriter writer = new StreamWriter(dlg.FileName, false, Encoding.UTF8);
                writer.WriteLine("Depth(m),Slice,Value");
                int depthCount = values.Length / sliceCount;
                for (int d = 0; d < depthCount; d++)
                {
                    for (int s = 0; s < sliceCount; s++)
                    {
                        float v = values[d * sliceCount + s];
                        if (v <= NullSentinel) continue;
                        writer.WriteLine((row.TopDepth + d * depthStep).ToString("F4", CultureInfo.InvariantCulture)
                            + "," + (s + 1) + "," + v.ToString("G", CultureInfo.InvariantCulture));
                    }
                }
                MessageBox.Show("二维曲线值已导出：" + dlg.FileName, "导出曲线值",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("导出失败：" + ex.Message, "导出曲线值", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private static string SafeFileName(string name)
        {
            foreach (char c in Path.GetInvalidFileNameChars()) name = name.Replace(c, '_');
            return string.IsNullOrWhiteSpace(name) ? "curve" : name;
        }

        #endregion
    }
}
