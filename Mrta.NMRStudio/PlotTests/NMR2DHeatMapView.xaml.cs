using System;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using OxyPlot;
using OxyPlot.Axes;
using OxyPlot.Series;

namespace Mrta.NMRStudio.PlotTests
{
    /// <summary>
    /// MRT&amp;A Lab 磁共振技术与应用实验室
    /// 二维核磁谱绘图控件：主热力图 + X/Y 两个投影视图。
    /// 复刻 NMRLabDataPro/NMR2DView 的核心绘图布局（简化版，不含组分/辅助线/交互编辑）。
    /// 热力图显式设置 Interpolate = true；两轴用对数轴，色阶 Jet。
    /// </summary>
    /// <remarks>2026-12-16 新建。矩阵索引约定：matrix[row(Y), col(X)]，内部转置为 OxyPlot 的 [col, row]。</remarks>
    public partial class NMR2DHeatMapView : UserControl
    {
        private HeatMapSeries _heat;
        private LineSeries _projX;
        private LineSeries _projY;
        private ViewMode _viewMode = ViewMode.DualPane;
        // 手动绘图边界（null=自动）/ Manual plot bounds (null = auto)
        private double? _boundXMin, _boundXMax, _boundYMin, _boundYMax;

        /// <summary>控件布局模式 / Layout mode.</summary>
        public enum ViewMode
        {
            /// <summary>绘图占左、说明占右（数据解析页）。</summary>
            DualPane,
            /// <summary>主图独占全部区域，无投影无说明（回波曲线页）。</summary>
            EchoCurve,
            /// <summary>2×2：左上 X 投影、右上信息、左下主谱、右下 Y 投影（二维谱页）。</summary>
            Spectrum
        }

        /// <summary>设置布局模式 / Sets the layout mode.</summary>
        public ViewMode Mode
        {
            get => _viewMode;
            set { if (_viewMode == value) return; _viewMode = value; ApplyLayout(); }
        }

        /// <summary>兼容旧接口：false=DualPane，true=Spectrum。</summary>
        public bool ShowProjections
        {
            get => _viewMode == ViewMode.Spectrum;
            set => Mode = value ? ViewMode.Spectrum : ViewMode.DualPane;
        }

        /// <summary>设置主图 XY 显示边界（传 null 表示自动）/ Sets manual plot bounds.</summary>
        public void SetBounds(double? xMin, double? xMax, double? yMin, double? yMax)
        {
            _boundXMin = xMin; _boundXMax = xMax; _boundYMin = yMin; _boundYMax = yMax;
        }

        private void ApplyLayout()
        {
            GridLength star(double n) => new GridLength(n, GridUnitType.Star);
            GridLength zero = new GridLength(0);

            switch (_viewMode)
            {
                case ViewMode.EchoCurve:
                    // 主图独占：单列单行，投影与说明全部隐藏
                    ColMain.Width = star(1); ColProjection.Width = zero;
                    RowMain.Height = star(1); RowBottom.Height = zero;
                    BorderX.Visibility = BorderY.Visibility = BorderInfo.Visibility = Visibility.Collapsed;
                    Grid.SetColumn(BorderMap, 0); Grid.SetRow(BorderMap, 0);
                    Grid.SetColumnSpan(BorderMap, 2); Grid.SetRowSpan(BorderMap, 2);
                    break;

                case ViewMode.Spectrum:
                    // 2×2：左上 X 投影、右上信息、左下主谱、右下 Y 投影
                    ColMain.Width = star(3); ColProjection.Width = star(2);
                    RowMain.Height = star(2); RowBottom.Height = star(3);
                    BorderX.Visibility = BorderY.Visibility = BorderInfo.Visibility = Visibility.Visible;
                    Grid.SetColumnSpan(BorderMap, 1); Grid.SetRowSpan(BorderMap, 1);
                    Grid.SetColumn(BorderMap, 0); Grid.SetRow(BorderMap, 1);      // 左下：主谱
                    Grid.SetColumn(BorderX, 0); Grid.SetRow(BorderX, 0);          // 左上：X 投影
                    Grid.SetColumn(BorderInfo, 1); Grid.SetRow(BorderInfo, 0);    // 右上：信息
                    Grid.SetColumn(BorderY, 1); Grid.SetRow(BorderY, 1);          // 右下：Y 投影
                    break;

                default: // DualPane：绘图左、说明右，单行
                    ColMain.Width = star(4); ColProjection.Width = star(1);
                    RowMain.Height = star(1); RowBottom.Height = zero;
                    Grid.SetColumnSpan(BorderMap, 1); Grid.SetRowSpan(BorderMap, 1);
                    Grid.SetColumn(BorderMap, 0); Grid.SetRow(BorderMap, 0);
                    BorderX.Visibility = BorderY.Visibility = Visibility.Collapsed;
                    BorderInfo.Visibility = Visibility.Visible;
                    Grid.SetColumn(BorderInfo, 1); Grid.SetRow(BorderInfo, 0);
                    break;
            }
        }

        public NMR2DHeatMapView()
        {
            InitializeComponent();
            InitializePlots();
        }

        private static string LogLabel(double d)
        {
            if (d <= 0 || double.IsNaN(d) || double.IsInfinity(d)) return string.Empty;
            if (d >= 10000 || d < 0.01) return d.ToString("0.0E0", CultureInfo.InvariantCulture);
            return d.ToString("0.###", CultureInfo.InvariantCulture);
        }

        /// <summary>
        /// 投影轴用的稀疏对数标签：只在偶数次幂显示（0.01/1/100/10000），
        /// 避免窄空间里标签挤成一团；格式用短科学计数法。
        /// </summary>
        private static string SparseLogLabel(double d)
        {
            if (d <= 0 || double.IsNaN(d) || double.IsInfinity(d)) return string.Empty;
            double exp = Math.Log10(d);
            int nearest = (int)Math.Round(exp);
            // 只显示偶数次幂（0.01 / 1 / 100 / 10000），其余一律空白，避免窄轴标签重叠
            if (Math.Abs(exp - nearest) > 1e-3 || nearest % 2 != 0) return string.Empty;
            if (nearest == 0) return "1";
            if (nearest == 2) return "100";
            if (nearest == 4) return "10^4";
            if (nearest == -2) return "0.01";
            return string.Empty;
        }

        private static LinearAxis NewProjXAxis(string title) => new LinearAxis
        {
            Title = title, Position = AxisPosition.Bottom,
            MajorGridlineStyle = LineStyle.Solid, MinorGridlineStyle = LineStyle.Solid
        };

        private static LogarithmicAxis NewLogAxis(string title, AxisPosition pos) => new LogarithmicAxis
        {
            Title = title, Position = pos,
            // 对数轴必须给正的合法范围；缺省 Minimum=0 会导致渲染时 GetClippingRect 空引用
            Minimum = 1, Maximum = 100,
            MajorGridlineStyle = LineStyle.Solid, MinorGridlineStyle = LineStyle.Solid,
            LabelFormatter = LogLabel
        };

        /// <summary>投影用的稀疏对数轴：每 2 个数量级一个主刻度、无副刻度标签，避免窄空间标签重叠。</summary>
        private static LogarithmicAxis NewProjLogAxis(string title, AxisPosition pos) => new LogarithmicAxis
        {
            Title = title, Position = pos,
            Minimum = 1, Maximum = 100,
            MajorStep = 2,                      // 每 2 个 decade 一个主刻度（共 4 个标签）
            MinorStep = 2,                      // 副刻度与主刻度重合 → 不产生额外标签
            MajorGridlineStyle = LineStyle.Solid, MinorGridlineStyle = LineStyle.None,
            LabelFormatter = SparseLogLabel
        };

        private void InitializePlots()
        {
            // 初始化只建「轴范围合法、无 series」的空 model：
            // 空 series（尤其 HeatMap）配合未定范围的对数轴会在首次渲染时抛 NullReferenceException。
            // series 延迟到 PlotData() 首次拿到真实数据时再加入。

            // 主图：X 轴 / Y 轴对数 + 右侧色阶
            PlotMap.Model = new PlotModel { Title = "二维谱 (T2 × T1/D)", TitleFontSize = 13 };
            PlotMap.Model.Axes.Add(NewLogAxis("T2 / Time (ms)", AxisPosition.Bottom));
            PlotMap.Model.Axes.Add(NewLogAxis("T1 / TE (ms)", AxisPosition.Left));
            PlotMap.Model.Axes.Add(new LinearColorAxis
            {
                Palette = OxyPalettes.Jet(256), Position = AxisPosition.Right, Title = "Amp",
                Minimum = 0, Maximum = 1
            });
            _heat = new HeatMapSeries
            {
                X0 = 1, X1 = 100, Y0 = 1, Y1 = 100,
                Interpolate = true, RenderMethod = HeatMapRenderMethod.Bitmap,
                Data = new double[2, 2] { { 0, 0.5 }, { 0.5, 1 } }
            };

            // X 投影：X 对数轴（稀疏标签），Y 线性幅度
            PlotX.Model = new PlotModel { Title = "X 维投影", TitleFontSize = 12 };
            PlotX.Model.Axes.Add(NewProjLogAxis("T2 / Time (ms)", AxisPosition.Bottom));
            PlotX.Model.Axes.Add(NewProjXAxis("归一化幅度"));
            _projX = new LineSeries { Color = OxyColors.Blue };

            // Y 投影：Y 对数轴，X 线性幅度
            PlotY.Model = new PlotModel { Title = "Y 维投影", TitleFontSize = 12 };
            PlotY.Model.Axes.Add(NewProjXAxis("归一化幅度"));
            PlotY.Model.Axes.Add(NewProjLogAxis("T1 / TE (ms)", AxisPosition.Left));
            _projY = new LineSeries { Color = OxyColors.Green };
        }

        /// <summary>
        /// 抑制无标题多余轴的标签（OxyPlot 渲染时可能自动补轴，Remove 后仍会重现，
        /// 因此直接把它的标签格式化为空，杜绝与主轴刻度重叠）。
        /// </summary>
        private static void SuppressUntitledAxisLabels(PlotModel model)
        {
            foreach (Axis axis in model.Axes)
            {
                if (string.IsNullOrEmpty(axis.Title) && !(axis is LinearColorAxis))
                    axis.LabelFormatter = _ => string.Empty;
            }
        }

        /// <summary>确保处于热力图模式：若主图被 PlotEchoCurves 切走则重建。</summary>
        private void EnsureHeatMapMode()
        {
            if (PlotMap.Model.Series.Contains(_heat)) return;
            // 主图 model 被曲线模式替换过，重建热力图三个 model
            InitializePlots();
        }

        /// <summary>确保 series 已挂到 model（首次有数据时调用）。</summary>
        private void EnsureSeriesAdded()
        {
            if (PlotMap.Model.Series.Count == 0) PlotMap.Model.Series.Add(_heat);
            if (PlotX.Model.Series.Count == 0) PlotX.Model.Series.Add(_projX);
            if (PlotY.Model.Series.Count == 0) PlotY.Model.Series.Add(_projY);
        }

        /// <summary>
        /// 绘制二维谱与两个投影 / Plots matrix plus X/Y projections.
        /// </summary>
        /// <param name="xValues">X 轴（回波时间/T2），长度 = 矩阵列数。</param>
        /// <param name="yValues">Y 轴（TI/TE），长度 = 矩阵行数。</param>
        /// <param name="matrix">二维数据 matrix[y, x]。</param>
        /// <param name="xTitle">X 轴标题。</param>
        /// <param name="yTitle">Y 轴标题。</param>
        public void PlotData(double[] xValues, double[] yValues, double[,] matrix,
            string xTitle = "T2 / Time (ms)", string yTitle = "T1 / TE (ms)")
        {
            if (xValues == null || yValues == null || matrix == null ||
                xValues.Length == 0 || yValues.Length == 0) return;
            EnsureHeatMapMode();
            EnsureSeriesAdded();
            // 隐藏投影视图里多余的无标题轴（OxyPlot 自动生成的副轴会叠加刻度标签导致拥挤）
            SuppressUntitledAxisLabels(PlotX.Model);
            SuppressUntitledAxisLabels(PlotY.Model);

            int ny = matrix.GetLength(0), nx = matrix.GetLength(1);
            // 转置成 OxyPlot 的 [列 X, 行 Y]
            double[,] data = new double[nx, ny];
            for (int r = 0; r < ny; r++)
                for (int c = 0; c < nx; c++)
                    data[c, r] = matrix[r, c];
            _heat.Data = data;

            double x0 = Math.Max(1e-6, xValues[0]);
            double x1 = Math.Max(x0 * 1.001, xValues[xValues.Length - 1]);
            double y0 = Math.Max(1e-6, yValues[0]);
            double y1 = Math.Max(y0 * 1.001, yValues[yValues.Length - 1]);
            _heat.X0 = x0; _heat.X1 = x1; _heat.Y0 = y0; _heat.Y1 = y1;
            _heat.Interpolate = true;

            var ax = (LogarithmicAxis)PlotMap.Model.Axes[0];
            ax.Title = xTitle; ax.Minimum = _boundXMin ?? x0; ax.Maximum = _boundXMax ?? x1;
            var ay = (LogarithmicAxis)PlotMap.Model.Axes[1];
            ay.Title = yTitle; ay.Minimum = _boundYMin ?? y0; ay.Maximum = _boundYMax ?? y1;

            // 色阶范围（噪音过滤：截掉 2% 极值）
            double max = matrix.Cast<double>().Where(v => !double.IsNaN(v)).DefaultIfEmpty(1).Max();
            double min = matrix.Cast<double>().Where(v => !double.IsNaN(v)).DefaultIfEmpty(0).Min();
            var ca = (LinearColorAxis)PlotMap.Model.Axes[2];
            ca.Minimum = min + (max - min) * 0.02;
            ca.Maximum = max - (max - min) * 0.02;

            // X 投影：按列求和归一化
            _projX.Points.Clear();
            double[] colSum = new double[nx];
            for (int c = 0; c < nx; c++)
                for (int r = 0; r < ny; r++) colSum[c] += Math.Max(0, matrix[r, c]);
            double cs = colSum.Sum();
            for (int c = 0; c < nx; c++)
                _projX.Points.Add(new DataPoint(xValues[c], cs > 0 ? colSum[c] / cs : 0));
            // 投影轴与主图使用完全相同的范围（含用户边界），保证刻度对齐
            var px = (LogarithmicAxis)PlotX.Model.Axes[0];
            px.Title = xTitle; px.Minimum = ax.Minimum; px.Maximum = ax.Maximum;

            // Y 投影：按行求和归一化
            _projY.Points.Clear();
            double[] rowSum = new double[ny];
            for (int r = 0; r < ny; r++)
                for (int c = 0; c < nx; c++) rowSum[r] += Math.Max(0, matrix[r, c]);
            double rs = rowSum.Sum();
            for (int r = 0; r < ny; r++)
                _projY.Points.Add(new DataPoint(rowSum[r] > 0 && rs > 0 ? rowSum[r] / rs : 0, yValues[r]));
            var py = (LogarithmicAxis)PlotY.Model.Axes[1];
            py.Title = yTitle; py.Minimum = ay.Minimum; py.Maximum = ay.Maximum;

            PlotMap.Model.InvalidatePlot(true);
            PlotX.Model.InvalidatePlot(true);
            PlotY.Model.InvalidatePlot(true);
        }

        /// <summary>
        /// 多曲线模式：把主图切成多条回波曲线叠加显示，每条曲线的 Legend 为传入标签。
        /// </summary>
        /// <param name="curves">每条曲线：(Legend 标签, X 回波时间, Y 幅度)。</param>
        /// <param name="title">主图标题（如「IR-CPMG 测量回波曲线」）。</param>
        /// <param name="xTitle">X 轴标题。</param>
        /// <param name="yTitle">Y 轴标题。</param>
        /// <param name="xLog">X 轴是否对数。</param>
        /// <param name="yLog">Y 轴是否对数（IR 数据含负值时会自动退化为线性）。</param>
        public void PlotEchoCurves(IReadOnlyList<EchoCurve> curves, string title,
            string xTitle = "回波时间 (ms)", string yTitle = "幅度 (a.u.)",
            bool xLog = false, bool yLog = false)
        {
            PlotModel model = new PlotModel { Title = title ?? "测量回波曲线", TitleFontSize = 13 };
            // IR 数据幅度可能为负，对数轴无意义：只有负值才强制线性。
            // 0 值允许对数轴（Minimum=1e-3 会把 0 截断显示，不影响其余有效数据）。
            bool hasNegative = curves != null && curves.Any(c =>
                c?.Y != null && c.Y.Any(v => v < 0));
            double? xMinB = _boundXMin, xMaxB = _boundXMax, yMinB = _boundYMin, yMaxB = _boundYMax;
            if (xLog)
                model.Axes.Add(new LogarithmicAxis
                {
                    Title = xTitle, Position = AxisPosition.Bottom,
                    Minimum = xMinB ?? 1e-3, Maximum = xMaxB ?? double.NaN,
                    MajorGridlineStyle = LineStyle.Solid, MinorGridlineStyle = LineStyle.Solid,
                    LabelFormatter = LogLabel
                });
            else
                model.Axes.Add(new LinearAxis
                {
                    Title = xTitle, Position = AxisPosition.Bottom,
                    Minimum = xMinB ?? double.NaN, Maximum = xMaxB ?? double.NaN,
                    MajorGridlineStyle = LineStyle.Solid, MinorGridlineStyle = LineStyle.Solid
                });
            if (yLog && !hasNegative)
                model.Axes.Add(new LogarithmicAxis
                {
                    Title = yTitle, Position = AxisPosition.Left,
                    Minimum = yMinB ?? 1e-3, Maximum = yMaxB ?? double.NaN,
                    MajorGridlineStyle = LineStyle.Solid, MinorGridlineStyle = LineStyle.Solid,
                    LabelFormatter = LogLabel
                });
            else
                model.Axes.Add(new LinearAxis
                {
                    Title = yTitle, Position = AxisPosition.Left,
                    Minimum = yMinB ?? double.NaN, Maximum = yMaxB ?? double.NaN,
                    MajorGridlineStyle = LineStyle.Solid, MinorGridlineStyle = LineStyle.Solid
                });
            model.Legends.Add(new OxyPlot.Legends.Legend
            {
                LegendPlacement = OxyPlot.Legends.LegendPlacement.Outside,
                LegendPosition = OxyPlot.Legends.LegendPosition.RightMiddle,
                LegendOrientation = OxyPlot.Legends.LegendOrientation.Vertical,
                FontSize = 10
            });
            if (curves != null)
            {
                foreach (EchoCurve c in curves)
                {
                    if (c?.X == null || c.Y == null || c.X.Length == 0) continue;
                    LineSeries ls = new LineSeries
                    {
                        Title = c.Legend,
                        // 拟合曲线用虚线区分，颜色随序列自动分配
                        LineStyle = c.IsFit ? LineStyle.Dash : LineStyle.Solid,
                        StrokeThickness = c.IsFit ? 1.5 : 2.0
                    };
                    int n = Math.Min(c.X.Length, c.Y.Length);
                    for (int i = 0; i < n; i++) ls.Points.Add(new DataPoint(c.X[i], c.Y[i]));
                    model.Series.Add(ls);
                }
            }
            PlotMap.Model = model;
            PlotMap.Model.InvalidatePlot(true);
            // 投影区清空并给出提示
            PlotX.Model.Series.Clear();
            PlotY.Model.Series.Clear();
            PlotX.Model.InvalidatePlot(true);
            PlotY.Model.InvalidatePlot(true);
        }

        /// <summary>一条回波曲线：Legend 标签 + X/Y 数据。</summary>
        public sealed class EchoCurve
        {
            public string Legend { get; set; } = string.Empty;
            public double[] X { get; set; } = Array.Empty<double>();
            public double[] Y { get; set; } = Array.Empty<double>();
            /// <summary>是否拟合曲线（虚线显示，用于和原始回波对比）。</summary>
            public bool IsFit { get; set; }
        }

        /// <summary>强制刷新绘图（Tab 切换后调用，确保 PlotView 重新渲染）/ Forces a redraw.</summary>
        public void Refresh()
        {
            PlotMap.Model?.InvalidatePlot(true);
            PlotX.Model?.InvalidatePlot(true);
            PlotY.Model?.InvalidatePlot(true);
        }

        /// <summary>设置右下角说明文字。</summary>
        public void SetInfo(string text) => InfoTextBlock.Text = text ?? string.Empty;

        /// <summary>清空所有视图。</summary>
        public void Clear()
        {
            // 移除 series 回到安全的空 model 状态（避免空数据触发渲染异常）
            SetBounds(null, null, null, null);
            PlotMap.Model.Series.Clear();
            PlotX.Model.Series.Clear();
            PlotY.Model.Series.Clear();
            InfoTextBlock.Text = "选择数据并开始解析后，此处显示采集参数与二维谱信息。";
            PlotMap.Model.InvalidatePlot(true);
            PlotX.Model.InvalidatePlot(true);
            PlotY.Model.InvalidatePlot(true);
        }
    }
}
