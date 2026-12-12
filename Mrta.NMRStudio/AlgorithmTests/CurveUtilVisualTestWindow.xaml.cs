using Mrta.BaseIO.Base;
using Mrta.BaseIO.Tools;
using OxyPlot;
using System;
using System.Globalization;
using System.Reflection;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using Mrta.NMRStudio.PlotTests;

namespace Mrta.NMRStudio.AlgorithmTests
{
    /// <summary>
    /// MRT&A Lab 磁共振技术与应用实验室
    /// CurveUtil 三个方法的可视化测试窗口：生成示例曲线，绘图对比源数据与结果数据。
    /// Visual test window for the three CurveUtil methods: generates a sample curve and plots source vs result.
    /// 绘图约定：深度为纵坐标（Y），数值为横坐标（X）。
    /// Plot convention: depth on the vertical axis (Y), value on the horizontal axis (X).
    /// </summary>
    public partial class CurveUtilVisualTestWindow : Window
    {
        private const float NullValue = -9999f;

        // NuGet 包经 .NET Reactor 混淆后私有方法 GetDepthData 会改名为随机串，
        // 因此按方法签名（float 返回、float[] + 4×float 参数）定位，兼容混淆包与本地未混淆项目。
        private static readonly MethodInfo? GetDepthDataMethod = Array.Find(
            typeof(CurveUtil).GetMethods(BindingFlags.NonPublic | BindingFlags.Static),
            IsGetDepthDataSignature);

        private static bool IsGetDepthDataSignature(MethodInfo method)
        {
            if (method.ReturnType != typeof(float)) return false;
            ParameterInfo[] ps = method.GetParameters();
            if (ps.Length != 5 || ps[0].ParameterType != typeof(float[])) return false;
            for (int i = 1; i < 5; i++)
                if (ps[i].ParameterType != typeof(float)) return false;
            return true;
        }

        private BaseCurve? _source;
        private CurveChart _segmentChart;
        private CurveChart _resampleChart;
        private CurveChart _depthChart;

        private float[]? _segmentValues;
        private float _segmentTop;
        private float _segmentSpacing;
        private float[]? _resampleValues;
        private float _resampleTop;
        private float _resampleSpacing;
        private float _depthValue;
        private float _depthX;
        private int[]? _depthNeighbors;

        public CurveUtilVisualTestWindow()
        {
            InitializeComponent();
            _segmentChart = new CurveChart(SegPlot);
            _resampleChart = new CurveChart(ResPlot);
            _depthChart = new CurveChart(DepPlot);
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            GenerateSource();
        }

        /// <summary>
        /// 按界面参数生成示例曲线。Generate a synthetic source curve from UI parameters.
        /// </summary>
        private void BtnApplySource_Click(object sender, RoutedEventArgs e)
        {
            GenerateSource();
        }

        private void GenerateSource()
        {
            if (!TryRead(SrcTopDepth.Text, "起始深度", out float top) ||
                !TryRead(SrcBottomDepth.Text, "结束深度", out float bottom) ||
                !TryRead(SrcSpacing.Text, "采样间距", out float spacing) ||
                !TryRead(SrcAmplitude.Text, "振幅", out float amplitude) ||
                !TryRead(SrcNoise.Text, "噪声幅度", out float noiseAmplitude))
                return;
            if (spacing <= 0 || bottom <= top)
            {
                MessageBox.Show("源曲线参数无效：间距必须大于 0，结束深度必须大于起始深度。", "参数错误");
                return;
            }

            int count = (int)Math.Round((bottom - top) / spacing) + 1;
            float[] values = new float[count];
            Random random = new Random(20261203);
            for (int i = 0; i < count; i++)
            {
                float depth = top + i * spacing;
                switch (SrcShape.SelectedIndex)
                {
                    case 1:
                        values[i] = depth * 0.3f + amplitude * 0.1f;
                        break;
                    case 2:
                        values[i] = depth < (top + bottom) / 2 ? amplitude : -amplitude;
                        break;
                    case 3:
                        values[i] = (float)(amplitude * Math.Sin(depth / 12.0) + depth * 0.1)
                                    + (float)(random.NextDouble() * 2 - 1) * noiseAmplitude;
                        break;
                    default:
                        values[i] = (float)(amplitude * Math.Sin(depth / 12.0) + depth * 0.1);
                        break;
                }
            }

            _source = new BaseCurve("SYNTH", "unit", top, bottom, spacing, count, 1, values, LoggingDataType.Curve);
            SrcSummary.Text = string.Format(CultureInfo.InvariantCulture,
                "{0} 点 / {1:F2}~{2:F2} m, 间距 {3:F2}", count, top, bottom, spacing);

            SegTop.Text = top.ToString("F2", CultureInfo.InvariantCulture);
            SegBottom.Text = Math.Min(bottom, top + (bottom - top) / 2).ToString("F2", CultureInfo.InvariantCulture);
            SegSpacing.Text = spacing.ToString("F2", CultureInfo.InvariantCulture);
            ResTop.Text = top.ToString("F2", CultureInfo.InvariantCulture);
            ResBottom.Text = bottom.ToString("F2", CultureInfo.InvariantCulture);
            ResRawSpacing.Text = spacing.ToString("F2", CultureInfo.InvariantCulture);
            DepTop.Text = top.ToString("F2", CultureInfo.InvariantCulture);
            DepBottom.Text = bottom.ToString("F2", CultureInfo.InvariantCulture);
            DepRawSpacing.Text = spacing.ToString("F2", CultureInfo.InvariantCulture);

            RedrawAll();
        }

        private bool ShowMarkers
        {
            get { return ChkShowMarkers.IsChecked == true; }
        }

        private void ChkShowMarkers_Changed(object sender, RoutedEventArgs e)
        {
            RedrawAll();
        }

        private void RedrawAll()
        {
            RunSegment();
            RunResample();
            RunDepth();
        }

        /// <summary>
        /// GetSegmentValue：截取子曲线并与源曲线叠加绘图。
        /// GetSegmentValue: extracts a segment and plots it together with the source curve.
        /// </summary>
        private void BtnSegment_Click(object sender, RoutedEventArgs e)
        {
            RunSegment();
        }

        private void RunSegment()
        {
            if (_source == null) return;
            if (!TryRead(SegTop.Text, "topDepth", out float top) ||
                !TryRead(SegBottom.Text, "botdep", out float bottom) ||
                !TryRead(SegSpacing.Text, "spacing", out float spacing) ||
                !TryRead(SegNull.Text, "nullValue", out float nullValue))
                return;

            try
            {
                CurveUtil util = new CurveUtil();
                float[] result = util.GetSegmentValue(_source, top, bottom, spacing, nullValue);
                _segmentValues = result;
                _segmentTop = util.TrueTopdep;
                _segmentSpacing = spacing;
                DrawSegment();

                SegResult.Text = string.Format(CultureInfo.InvariantCulture,
                    "返回 {0} 点；TrueTopdep={1:F4}, TrueBotdep={2:F4}；值(前 16)={3}",
                    result.Length, util.TrueTopdep, util.TrueBotdep, FormatValues(result, 16));
            }
            catch (Exception ex)
            {
                SegResult.Text = "错误 / Error: " + ex.Message;
            }
        }

        private void DrawSegment()
        {
            if (_segmentValues == null || _source == null) return;
            CurveChart.Series source = new CurveChart.Series
            {
                Name = "源曲线 Source",
                X = _source.Values,
                Y = DepthAxis(_source.TopDepth, _source.DepthSpacing, _source.Values.Length),
                Color = OxyColors.Silver,
                Thickness = 1.5,
                ShowLine = true
            };
            CurveChart.Series result = new CurveChart.Series
            {
                Name = "截取段 Segment",
                X = _segmentValues,
                Y = DepthAxis(_segmentTop, _segmentSpacing, _segmentValues.Length),
                Color = OxyColor.FromRgb(214, 39, 43),
                Thickness = 3,
                ShowLine = true
            };
            _segmentChart.Draw(new[] { source, result }, ShowMarkers);
        }

        /// <summary>
        /// ReSpacing：重采样并与源曲线叠加绘图。
        /// ReSpacing: resamples and plots the result together with the source curve.
        /// </summary>
        private void BtnRespace_Click(object sender, RoutedEventArgs e)
        {
            RunResample();
        }

        private void RunResample()
        {
            if (_source == null) return;
            if (!TryRead(ResTop.Text, "topDepth", out float top) ||
                !TryRead(ResBottom.Text, "botDep", out float bottom) ||
                !TryRead(ResRawSpacing.Text, "rawSpacing", out float rawSpacing) ||
                !TryRead(ResNowSpacing.Text, "nowSpacing", out float nowSpacing))
                return;

            try
            {
                float[] result = CurveUtil.ReSpacing(_source.Values, top, bottom, rawSpacing, nowSpacing);
                _resampleValues = result;
                _resampleTop = top;
                _resampleSpacing = nowSpacing;
                DrawResample();

                ResResult.Text = string.Format(CultureInfo.InvariantCulture,
                    "重采样 {0} 点（{1:F2}~{2:F2}, 间距 {3:F2}）；值(前 16)={4}",
                    result.Length, top, bottom, nowSpacing, FormatValues(result, 16));
            }
            catch (Exception ex)
            {
                ResResult.Text = "错误 / Error: " + ex.Message;
            }
        }

        private void DrawResample()
        {
            if (_resampleValues == null || _source == null) return;
            CurveChart.Series source = new CurveChart.Series
            {
                Name = "源曲线 Source",
                X = _source.Values,
                Y = DepthAxis(_source.TopDepth, _source.DepthSpacing, _source.Values.Length),
                Color = OxyColors.Silver,
                Thickness = 1.5,
                ShowLine = true
            };
            CurveChart.Series result = new CurveChart.Series
            {
                Name = "重采样 Resampled",
                X = _resampleValues,
                Y = DepthAxis(_resampleTop, _resampleSpacing, _resampleValues.Length),
                Color = OxyColor.FromRgb(214, 39, 43),
                Thickness = 2,
                ShowLine = true,
                PointRadius = 2.5
            };
            _resampleChart.Draw(new[] { source, result }, ShowMarkers);
        }

        /// <summary>
        /// GetDepthData：反射调用私有静态方法，求单个深度点数值并标记插值区间。
        /// GetDepthData: invokes the private static method via reflection and marks the interpolation interval.
        /// </summary>
        private void BtnDepth_Click(object sender, RoutedEventArgs e)
        {
            RunDepth();
        }

        private void RunDepth()
        {
            if (_source == null) return;
            if (!TryRead(DepTop.Text, "topDepth", out float top) ||
                !TryRead(DepBottom.Text, "botDep", out float bottom) ||
                !TryRead(DepRawSpacing.Text, "rlev", out float rawSpacing) ||
                !TryRead(DepDepth.Text, "depth", out float depth))
                return;

            try
            {
                if (GetDepthDataMethod == null)
                    throw new MissingMethodException("CurveUtil", "GetDepthData");

                object? value = GetDepthDataMethod.Invoke(null,
                    new object[] { _source.Values, top, bottom, rawSpacing, depth });
                _depthValue = Convert.ToSingle(value, CultureInfo.InvariantCulture);
                _depthX = depth;

                float truncated = (float)Math.Truncate(depth * 10000f) / 10000f;
                int index = (int)((truncated - top) / rawSpacing);
                int begin;
                int end;
                if (index >= _source.Values.Length - 1)
                {
                    begin = _source.Values.Length - 2;
                    end = _source.Values.Length - 1;
                }
                else if (index <= 0)
                {
                    begin = 0;
                    end = 1;
                }
                else
                {
                    begin = index;
                    end = index + 1;
                }
                _depthNeighbors = new[] { begin, end };

                DrawDepth(top, rawSpacing);
                string inRange = Math.Abs(_depthValue - NullValue) < 0.01f ? "（越界空值 out of range）" : "";
                DepResult.Text = string.Format(CultureInfo.InvariantCulture,
                    "GetDepthData(depth={0:F4}) = {1:F4}{2}；插值区间 index={3}, begin={4}, end={5}；data[begin]={6:F4}, data[end]={7:F4}",
                    depth, _depthValue, inRange, index, begin, end,
                    begin >= 0 && begin < _source.Values.Length ? _source.Values[begin] : float.NaN,
                    end >= 0 && end < _source.Values.Length ? _source.Values[end] : float.NaN);
            }
            catch (TargetInvocationException ex)
            {
                DepResult.Text = "错误 / Error: " + (ex.InnerException?.Message ?? ex.Message);
            }
            catch (Exception ex)
            {
                DepResult.Text = "错误 / Error: " + ex.Message;
            }
        }

        private void DrawDepth(float top, float rawSpacing)
        {
            if (_depthNeighbors == null || _source == null) return;
            CurveChart.Series source = new CurveChart.Series
            {
                Name = "源曲线 Source",
                X = _source.Values,
                Y = DepthAxis(_source.TopDepth, _source.DepthSpacing, _source.Values.Length),
                Color = OxyColors.Silver,
                Thickness = 1.5,
                ShowLine = true
            };
            int begin = (int)_depthNeighbors[0];
            int end = (int)_depthNeighbors[1];
            CurveChart.Series interval = new CurveChart.Series
            {
                Name = "插值区间 Interval",
                X = new[] { _source.Values[begin], _source.Values[end] },
                Y = new[] { top + begin * rawSpacing, top + end * rawSpacing },
                Color = OxyColor.FromRgb(30, 111, 186),
                Thickness = 3,
                ShowLine = true,
                PointRadius = 5
            };
            CurveChart.Series target = new CurveChart.Series
            {
                Name = "目标点 depth",
                X = new[] { _depthValue },
                Y = new[] { _depthX },
                Color = OxyColor.FromRgb(214, 39, 43),
                ShowLine = false,
                PointRadius = 7
            };
            _depthChart.Draw(new[] { source, interval, target }, ShowMarkers);
        }

        private void MainTabs_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (MainTabs.SelectedIndex == 0) DrawSegment();
            else if (MainTabs.SelectedIndex == 1) DrawResample();
            else if (MainTabs.SelectedIndex == 2) RunDepth();
        }

        private static float[] DepthAxis(float top, float spacing, int count)
        {
            float[] axis = new float[count];
            for (int i = 0; i < count; i++) axis[i] = top + i * spacing;
            return axis;
        }

        private static string FormatValues(float[] values, int limit)
        {
            StringBuilder builder = new StringBuilder();
            builder.Append('[');
            int count = Math.Min(limit, values.Length);
            for (int i = 0; i < count; i++)
            {
                if (i > 0) builder.Append(", ");
                builder.Append(values[i].ToString("F3", CultureInfo.InvariantCulture));
            }
            if (values.Length > count) builder.Append(", ...");
            builder.Append(']');
            return builder.ToString();
        }

        private static bool TryRead(string text, string name, out float value)
        {
            if (float.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out value))
                return true;
            MessageBox.Show(string.Format("参数「{0}」不是有效数值：{1}", name, text), "参数错误");
            return false;
        }
    }
}
