using OxyPlot;
using OxyPlot.Axes;
using OxyPlot.Legends;
using OxyPlot.Series;
using OxyPlot.Wpf;
using System;
using System.Collections.Generic;

namespace Mrta.NMRStudio.PlotTests
{
    /// <summary>
    /// MRT&A Lab 磁共振技术与应用实验室
    /// 基于 OxyPlot 的曲线绘图板：深度为纵坐标（Y，向下增大），数值为横坐标（X）。
    /// OxyPlot-based curve plotter: depth on the vertical axis (Y, increasing downward), value on the horizontal axis (X).
    /// </summary>
    internal sealed class CurveChart
    {
        private readonly PlotView _view;
        private const double NullSentinel = -9000;

        public CurveChart(PlotView view)
        {
            _view = view;
        }

        /// <summary>
        /// 绘制一组曲线。
        /// Draw a set of series.
        /// </summary>
        /// <param name="series">曲线系列 / Series to draw.</param>
        /// <param name="showMarkers">是否显示 marker 点 / Whether to show marker points.</param>
        /// <param name="valueTitle">横轴标题 / Horizontal axis title.</param>
        /// <param name="depthTitle">纵轴标题 / Vertical axis title.</param>
        public void Draw(IReadOnlyList<Series> series, bool showMarkers,
            string valueTitle = "数值 Value", string depthTitle = "深度 Depth (m)")
        {
            PlotModel model = new PlotModel
            {
                TitleFontSize = 13,
                TextColor = OxyColors.Black,
                PlotAreaBackground = OxyColors.WhiteSmoke,
                Background = OxyColors.White
            };

            model.Axes.Add(new LinearAxis
            {
                Position = AxisPosition.Bottom,
                Title = valueTitle,
                TitleFontSize = 12,
                FontSize = 11,
                MajorGridlineStyle = LineStyle.Solid,
                MajorGridlineColor = OxyColors.LightGray,
                MinorGridlineStyle = LineStyle.Dot,
                MinorGridlineColor = OxyColors.LightGray
            });
            model.Axes.Add(new LinearAxis
            {
                Position = AxisPosition.Left,
                Title = depthTitle,
                TitleFontSize = 12,
                FontSize = 11,
                StartPosition = 1,
                EndPosition = 0,
                MajorGridlineStyle = LineStyle.Solid,
                MajorGridlineColor = OxyColors.LightGray,
                MinorGridlineStyle = LineStyle.Dot,
                MinorGridlineColor = OxyColors.LightGray
            });
            model.Legends.Add(new Legend
            {
                LegendPosition = LegendPosition.TopRight,
                LegendOrientation = LegendOrientation.Vertical,
                LegendFontSize = 11,
                LegendBorder = OxyColors.LightGray,
                LegendBackground = OxyColors.White
            });

            foreach (Series s in series)
            {
                if (s?.X == null || s.Y == null) continue;
                int count = Math.Min(s.X.Length, s.Y.Length);

                if (!s.ShowLine)
                {
                    ScatterSeries scatter = new ScatterSeries
                    {
                        Title = s.Name,
                        MarkerType = MarkerType.Circle,
                        MarkerSize = Math.Max(6, s.PointRadius * 2),
                        MarkerFill = s.Color,
                        MarkerStroke = OxyColors.White,
                        MarkerStrokeThickness = 1
                    };
                    for (int i = 0; i < count; i++)
                    {
                        if (IsValid(s.X[i]) && IsValid(s.Y[i]) && s.X[i] > NullSentinel)
                            scatter.Points.Add(new ScatterPoint(s.X[i], s.Y[i]));
                    }
                    model.Series.Add(scatter);
                    continue;
                }

                LineSeries line = new LineSeries
                {
                    Title = s.Name,
                    Color = s.Color,
                    StrokeThickness = s.Thickness,
                    MarkerType = showMarkers ? MarkerType.Circle : MarkerType.None,
                    MarkerSize = Math.Max(4, s.PointRadius * 2),
                    MarkerFill = s.Color,
                    MarkerStroke = OxyColors.White,
                    MarkerStrokeThickness = 0.8
                };
                for (int i = 0; i < count; i++)
                {
                    if (!IsValid(s.X[i]) || !IsValid(s.Y[i]) || s.X[i] <= NullSentinel) continue;
                    line.Points.Add(new DataPoint(s.X[i], s.Y[i]));
                }
                model.Series.Add(line);
            }

            _view.Model = model;
        }

        /// <summary>
        /// 绘制二维热力图：横轴为时间片（或探头），纵轴为深度（向下增大），颜色表示数值大小。
        /// Draws a 2-D heat map: horizontal axis is time slice (or probe), vertical axis is depth
        /// (increasing downward), and color represents the sample value.
        /// </summary>
        /// <param name="matrix">二维数组，第一维为深度、第二维为时间/探头 / 2-D array: depth first, time/probe second.</param>
        /// <param name="showMarkers">热力图忽略此参数 / Ignored by heat maps.</param>
        /// <param name="valueTitle">横轴标题 / Horizontal axis title.</param>
        /// <param name="depthTitle">纵轴标题 / Vertical axis title.</param>
        public void DrawHeatMap(double[,] matrix, bool showMarkers,
            string valueTitle = "时间片 / 探头 Slice", string depthTitle = "深度 Depth (m)")
        {
            int depthCount = matrix.GetLength(0);
            int sliceCount = matrix.GetLength(1);
            // OxyPlot 的 Data 索引为 [列(X), 行(Y)]，这里传入的是 [深度(Y), 切片(X)]，故需转置。
            // OxyPlot indexes Data as [column(X), row(Y)]; input is [depth(Y), slice(X)], so transpose it.
            double[,] plotData = new double[sliceCount, depthCount];
            for (int d = 0; d < depthCount; d++)
            {
                for (int s = 0; s < sliceCount; s++)
                {
                    plotData[s, d] = matrix[d, s];
                }
            }

            PlotModel model = new PlotModel
            {
                TitleFontSize = 13,
                TextColor = OxyColors.Black,
                PlotAreaBackground = OxyColors.WhiteSmoke,
                Background = OxyColors.White
            };

            model.Axes.Add(new LinearAxis
            {
                Position = AxisPosition.Bottom,
                Title = valueTitle,
                TitleFontSize = 12,
                FontSize = 11,
                MajorGridlineStyle = LineStyle.Solid,
                MajorGridlineColor = OxyColors.LightGray
            });
            model.Axes.Add(new LinearAxis
            {
                Position = AxisPosition.Left,
                Title = depthTitle,
                TitleFontSize = 12,
                FontSize = 11,
                StartPosition = 1,
                EndPosition = 0,
                MajorGridlineStyle = LineStyle.Solid,
                MajorGridlineColor = OxyColors.LightGray
            });
            model.Axes.Add(new LinearColorAxis
            {
                Position = AxisPosition.Right,
                Title = "数值 Value",
                TitleFontSize = 12,
                FontSize = 11,
                Palette = OxyPalettes.Jet(128)
            });

            HeatMapSeries heat = new HeatMapSeries
            {
                X0 = 0,
                X1 = Math.Max(0, sliceCount - 1),
                Y0 = 0,
                Y1 = Math.Max(0, depthCount - 1),
                Data = plotData,
                Interpolate = true
            };
            model.Series.Add(heat);
            _view.Model = model;
        }

        private static bool IsValid(float value)
        {
            return !float.IsNaN(value) && !float.IsInfinity(value);
        }

        /// <summary>
        /// 一条曲线系列：X 为数值（横轴），Y 为深度（纵轴）。
        /// A plot series: X is value (horizontal), Y is depth (vertical).
        /// </summary>
        internal sealed class Series
        {
            public string? Name;
            public float[]? X;
            public float[]? Y;
            public OxyColor Color = OxyColors.SteelBlue;
            public double Thickness = 2;
            public bool ShowLine = true;
            public double PointRadius = 3;
        }
    }
}
