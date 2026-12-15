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
using Mrta.BaseIO.Lab.NIUMAG;
using Mrta.BaseIO.MRTAIO;
using Mrta.BasePar.Echo;
using OxyPlot;
using OxyPlot.Axes;
using OxyPlot.Series;

namespace Mrta.NMRStudio.DataTests
{
    /// <summary>
    /// MRT&A Lab 磁共振技术与应用实验室
    /// 纽迈 pea 一维核磁数据解析测试窗口：完整读取 par 全部采集参数与 pea 回波数据，并以图形显示回波。
    /// </summary>
    public partial class NiumagPeaTestWindow : Window
    {
        /// <summary>参数表行 / One parameter row.</summary>
        public sealed class ParamRow
        {
            /// <summary>参数名 / Parameter name.</summary>
            public string Key { get; set; } = string.Empty;
            /// <summary>参数值 / Parameter value.</summary>
            public string Value { get; set; } = string.Empty;
        }

        private readonly ObservableCollection<ParamRow> _parameters = new ObservableCollection<ParamRow>();
        private EchoCPMG? _echo;
        private PlotModel? _plotModel;

        /// <summary>构造窗口并绑定参数表 / Initializes the window and binds the parameter grid.</summary>
        public NiumagPeaTestWindow()
        {
            InitializeComponent();
            ParDataGrid.ItemsSource = _parameters;
        }

        private void BtnBrowsePea_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog
            {
                Title = "选择 pea 回波文件",
                Filter = "pea 回波文件 (*.pea)|*.pea|所有文件 (*.*)|*.*"
            };
            if (dlg.ShowDialog() != true) return;
            PeaPathTextBox.Text = dlg.FileName;

            // 换文件时无条件重新推导 par 与 MRTA 输出路径，避免沿用上一个文件的名字
            ParPathTextBox.Text = NiumagPeaIO.ParPathOfPea(dlg.FileName);
            string dir = Path.GetDirectoryName(dlg.FileName) ?? string.Empty;
            string stem = Path.GetFileNameWithoutExtension(dlg.FileName);
            int dot = stem.LastIndexOf('.');
            if (dot > 0) stem = stem.Substring(0, dot);
            MrtaPathTextBox.Text = Path.Combine(dir, stem + ".mrta");

            // 清空上一个文件的显示状态，避免把旧回波误转成新文件
            _echo = null;
            _plotModel = null;
            _parameters.Clear();
            ManualTeTextBox.Text = string.Empty;
            ManualTwTextBox.Text = string.Empty;
            ManualScanTextBox.Text = string.Empty;
            ManualFreTextBox.Text = string.Empty;
            EchoPlotView.Model = null;
            ParCountTextBlock.Text = "—";
            EchoSummaryTextBlock.Text = "选择 pea 文件后点击「读取全部参数与回波」";
            StatusTextBlock.Text = "已选择：" + Path.GetFileName(dlg.FileName) + "，请点击读取";
        }

        private void BtnBrowseMrta_Click(object sender, RoutedEventArgs e)
        {
            SaveFileDialog dlg = new SaveFileDialog
            {
                Title = "选择 MRTA 输出文件",
                Filter = "MRTA 文件 (*.mrta)|*.mrta|所有文件 (*.*)|*.*",
                DefaultExt = ".mrta",
                OverwritePrompt = true
            };
            if (!string.IsNullOrWhiteSpace(MrtaPathTextBox.Text))
                dlg.FileName = MrtaPathTextBox.Text.Trim();
            if (dlg.ShowDialog() == true) MrtaPathTextBox.Text = dlg.FileName;
        }

        private void BtnBrowsePar_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog
            {
                Title = "选择 par 参数文件",
                Filter = "par 参数文件 (*.par)|*.par|所有文件 (*.*)|*.*"
            };
            if (dlg.ShowDialog() == true) ParPathTextBox.Text = dlg.FileName;
        }

        private void BtnRead_Click(object sender, RoutedEventArgs e)
        {
            string pea = PeaPathTextBox.Text.Trim();
            string par = ParPathTextBox.Text.Trim();
            if (!File.Exists(pea))
            {
                MessageBox.Show("请先选择存在的 pea 文件", "提示", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            if (string.IsNullOrWhiteSpace(par)) par = NiumagPeaIO.ParPathOfPea(pea);

            try
            {
                EchoCPMG echo = NiumagPeaIO.Read(pea, par);
                _echo = echo;
                FillParameters(pea, par, echo);
                DrawEcho();
                EchoSummaryTextBlock.Text = string.Format(
                    "回波点数 {0}；TE={1:0.####} ms；TW={2:0.####} ms；Fre={3:0.####} MHz；Amplitude 首点={4:0.####}",
                    echo.NoE, echo.TE, echo.TW, echo.Fre,
                    echo.EchoAmp.Length > 0 ? echo.EchoAmp[0] : 0f);
                if (!echo.Checked)
                {
                    string reason = echo.OtherInfo?.ToString() ?? "par 参数不可用";
                    StatusTextBlock.Text = "采集参数不可信：" + reason;
                    MessageBox.Show(
                        reason + Environment.NewLine + Environment.NewLine +
                        "回波数据已读取，但重要采集参数为 -9999。" + Environment.NewLine +
                        "请点击 par 文件「浏览」选择正确的 par 后重新读取，" + Environment.NewLine +
                        "或在上方「手动参数」填写 TE / TW / SCAN / Fre 并点击「应用手动参数」。",
                        "缺少有效的 par 参数", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
                else
                {
                    StatusTextBlock.Text = File.Exists(par)
                        ? "读取成功：" + Path.GetFileName(pea) + " + " + Path.GetFileName(par)
                        : "读取成功：" + Path.GetFileName(pea);
                }
            }
            catch (Exception ex)
            {
                StatusTextBlock.Text = "读取失败：" + ex.Message;
                MessageBox.Show(ex.Message, "读取失败", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnApplyManual_Click(object sender, RoutedEventArgs e)
        {
            if (_echo == null)
            {
                MessageBox.Show("请先读取 pea 数据", "提示", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            if (!float.TryParse(ManualTeTextBox.Text.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out float te)
                || !float.TryParse(ManualTwTextBox.Text.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out float tw)
                || !int.TryParse(ManualScanTextBox.Text.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int scan)
                || !float.TryParse(ManualFreTextBox.Text.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out float fre)
                || te <= 0 || tw <= 0 || scan <= 0 || fre <= 0)
            {
                MessageBox.Show("请填写有效的 TE(ms) / TW(ms) / SCAN / Fre(MHz)，四个值都必须大于 0", "手动参数无效",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            NiumagPeaIO.ApplyManualParameters(_echo, te, tw, scan, fre);
            FillParameters(PeaPathTextBox.Text.Trim(), ParPathTextBox.Text.Trim(), _echo);
            EchoSummaryTextBlock.Text = string.Format(
                "回波点数 {0}；TE={1:0.####} ms（手动）；TW={2:0.####} ms（手动）；Fre={3:0.####} MHz（手动）",
                _echo.NoE, _echo.TE, _echo.TW, _echo.Fre);
            StatusTextBlock.Text = "已应用手动参数：TE=" + te + " TW=" + tw + " SCAN=" + scan + " Fre=" + fre;
        }

        private void BtnConvertToMrta_Click(object sender, RoutedEventArgs e)
        {
            if (_echo == null || _echo.EchoAmp.Length == 0)
            {
                MessageBox.Show("请先读取 pea 数据", "提示", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            if (!_echo.Checked)
            {
                MessageBox.Show("采集参数不可信，禁止转 MRTA。" + Environment.NewLine +
                    "请选择正确的 par 文件重新读取，或填写手动参数并应用。",
                    "禁止转换", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            string output = MrtaPathTextBox.Text.Trim();
            if (string.IsNullOrWhiteSpace(output))
            {
                MessageBox.Show("请先选择 MRTA 输出路径", "提示", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            try
            {
                MrtaExperimentData data = BuildExperimentData(_echo);
                string actualId = data.Id;
                using (MrtaExperimentStore store = new MrtaExperimentStore())
                {
                    LoggingDataOperationResult created = store.CreateFile(output, MrtaSceneKind.LabNmMeasurement, "NIUMAG pea 实验数据");
                    if (created.IsFailure) throw new InvalidOperationException(created.ErrorMessage);
                    LoggingDataOperationResult written = store.WriteExperiment(data);
                    if (written.IsFailure) throw new InvalidOperationException(written.ErrorMessage);
                }

                // 回读验证
                using (MrtaExperimentStore check = new MrtaExperimentStore())
                {
                    LoggingDataOperationResult opened = check.OpenFile(output);
                    if (opened.IsFailure) throw new InvalidOperationException("回读失败：" + opened.ErrorMessage);
                    // data.Id 为空时由 Store 自动分配 EXP###，回读必须用目录中的实际 ID
                    var entries = check.ListExperiments();
                    if (entries.Count == 0) throw new InvalidOperationException("回读实验目录为空");
                    actualId = entries[0].Id;
                    MrtaExperimentData? back = check.ReadExperiment(actualId);
                    if (back == null || back.EchoValues == null || back.EchoValues.Length != data.EchoValues!.Length)
                        throw new InvalidOperationException("回读回波点数不一致");
                }

                MrtaPathTextBox.Text = output;
                StatusTextBlock.Text = string.Format(
                    "转 MRTA 成功：{0}（实验 {1}，回波 {2} 点，TE={3:0.####} ms，TW={4:0.####} ms）",
                    Path.GetFileName(output), actualId, data.EchoValues!.Length, data.EchoParameters.Te, data.EchoParameters.Tw);
            }
            catch (Exception ex)
            {
                StatusTextBlock.Text = "转 MRTA 失败：" + ex.Message;
                MessageBox.Show(ex.Message, "转 MRTA 失败", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private static MrtaExperimentData BuildExperimentData(EchoCPMG echo)
        {
            string sampleNo = Path.GetFileNameWithoutExtension(echo.FileName);
            int dot = sampleNo.LastIndexOf('.');
            if (dot > 0) sampleNo = sampleNo.Substring(0, dot);
            int echoCount = Math.Max(1, echo.NoE > 0 ? echo.NoE : echo.EchoAmp.Length);

            float timeBegin = echo.EchoTime.Length > 0 ? echo.EchoTime[0] : 1f;
            float timeSpacing = echo.EchoTime.Length > 1
                ? echo.EchoTime[1] - echo.EchoTime[0]
                : echo.TE > 0 ? echo.TE : 1f;
            if (timeSpacing <= 0) timeSpacing = echo.TE > 0 ? echo.TE : 1f;

            return new MrtaExperimentData
            {
                Id = string.Empty,
                Name = sampleNo,
                Scene = MrtaSceneKind.LabNmMeasurement,
                Note = "NIUMAG pea 转换；源文件=" + echo.FileName,
                SampleInfo = new MrtaSampleInfo
                {
                    SampleNo = sampleNo,
                    Depth = echo.Depth,
                    Lithology = string.Empty,
                    Description = echo.OtherInfo?.ToString() ?? string.Empty
                },
                EchoParameters = new MrtaEchoParameters
                {
                    Te = echo.TE,
                    Tw = echo.TW,
                    Frequency = echo.Fre,
                    EchoCount = echoCount,
                    GroupCount = 1,
                    TimeBegin = timeBegin,
                    TimeSpacing = timeSpacing
                },
                TopDepth = echo.Depth,
                BottomDepth = echo.Depth,
                EchoValues = (float[])echo.EchoAmp.Clone()
            };
        }

        private void FillParameters(string peaPath, string parPath, EchoCPMG echo)
        {
            _parameters.Clear();

            // 1) par 全部键值（旧代文本全部行 / 四代 JSON 全部键含嵌套展平）
            Dictionary<string, string> all = NiumagPeaIO.ReadAllParParameters(parPath);
            foreach (KeyValuePair<string, string> item in all)
                _parameters.Add(new ParamRow { Key = item.Key, Value = item.Value });

            // 2) pea 头信息
            try
            {
                string[] lines = File.ReadAllLines(peaPath);
                for (int i = 0; i < Math.Min(3, lines.Length); i++)
                {
                    string line = lines[i].Trim();
                    if (line.Length == 0) continue;
                    int eq = line.IndexOf('=');
                    if (eq > 0)
                        _parameters.Add(new ParamRow
                        {
                            Key = "[pea] " + line.Substring(0, eq).Trim(),
                            Value = line.Substring(eq + 1).Trim()
                        });
                    else
                        _parameters.Add(new ParamRow { Key = "[pea] 第" + (i + 1) + "行", Value = line });
                }
            }
            catch (IOException) { /* 文件已在 Read 中成功读取，忽略头部附加展示失败 */ }

            // 3) 解析后统一口径的关键字段，便于与历史程序对照
            _parameters.Add(new ParamRow { Key = "[解析] EchoType", Value = echo.EchoType.ToString() });
            _parameters.Add(new ParamRow { Key = "[解析] ToolName", Value = echo.ToolName });
            _parameters.Add(new ParamRow { Key = "[解析] NoE", Value = echo.NoE.ToString(CultureInfo.InvariantCulture) });
            _parameters.Add(new ParamRow { Key = "[解析] TE(ms)", Value = echo.TE.ToString("G", CultureInfo.InvariantCulture) });
            _parameters.Add(new ParamRow { Key = "[解析] TW(ms)", Value = echo.TW.ToString("G", CultureInfo.InvariantCulture) });
            _parameters.Add(new ParamRow { Key = "[解析] SCAN", Value = echo.SCAN.ToString(CultureInfo.InvariantCulture) });
            _parameters.Add(new ParamRow { Key = "[解析] DRG", Value = echo.DRG.ToString(CultureInfo.InvariantCulture) });
            _parameters.Add(new ParamRow { Key = "[解析] RG", Value = echo.RG.ToString(CultureInfo.InvariantCulture) });
            _parameters.Add(new ParamRow { Key = "[解析] PRG", Value = echo.PRG.ToString(CultureInfo.InvariantCulture) });
            _parameters.Add(new ParamRow { Key = "[解析] GAIN", Value = echo.GAIN.ToString(CultureInfo.InvariantCulture) });
            _parameters.Add(new ParamRow { Key = "[解析] Fre(MHz)", Value = echo.Fre.ToString("G", CultureInfo.InvariantCulture) });
            _parameters.Add(new ParamRow { Key = "[解析] Depth(m)", Value = echo.Depth.ToString("G", CultureInfo.InvariantCulture) });
            if (echo.OtherInfo != null)
                _parameters.Add(new ParamRow { Key = "[解析] Note", Value = echo.OtherInfo.ToString() ?? string.Empty });

            ParCountTextBlock.Text = _parameters.Count.ToString(CultureInfo.InvariantCulture);
        }

        private void DrawEcho()
        {
            if (_echo == null) return;
            int mode = SeriesComboBox.SelectedIndex < 0 ? 0 : SeriesComboBox.SelectedIndex;
            bool logX = ChkLogX.IsChecked == true;
            bool logY = ChkLogScale.IsChecked == true;

            string[] titles = { "Amplitude", "Real", "Imag" };
            OxyColor[] colors = { OxyColors.SeaGreen, OxyColors.RoyalBlue, OxyColors.OrangeRed };
            float[][] sources = { _echo.EchoAmp, _echo.RealAmp, _echo.ImageAmp };

            int first = mode == 3 ? 0 : Math.Max(0, Math.Min(2, mode));
            int last = mode == 3 ? 2 : first;
            int available = 0;
            for (int s = first; s <= last; s++) if (sources[s].Length > 0) available++;
            if (available == 0)
            {
                EchoPlotView.Model = null;
                return;
            }

            string axisYTitle = mode == 3 ? "Value" : titles[first];
            PlotModel model = new PlotModel
            {
                Title = "纽迈 pea 回波串 — " + (mode == 3 ? "幅度 / 实部 / 虚部" : titles[first]),
                TextColor = OxyColors.Black,
                Background = OxyColors.White,
                PlotAreaBackground = OxyColors.White,
                TitleColor = OxyColors.Black
            };
            model.Axes.Add(logX
                ? (Axis)new LogarithmicAxis
                {
                    Position = AxisPosition.Bottom,
                    Title = "Time (ms, log)",
                    TitleColor = OxyColors.Black,
                    TextColor = OxyColors.Black,
                    AxislineColor = OxyColors.Gray,
                    TicklineColor = OxyColors.Gray
                }
                : new LinearAxis
                {
                    Position = AxisPosition.Bottom,
                    Title = "Time (ms)",
                    TitleColor = OxyColors.Black,
                    TextColor = OxyColors.Black,
                    AxislineColor = OxyColors.Gray,
                    TicklineColor = OxyColors.Gray
                });
            model.Axes.Add(logY
                ? (Axis)new LogarithmicAxis
                {
                    Position = AxisPosition.Left,
                    Title = axisYTitle,
                    TitleColor = OxyColors.Black,
                    TextColor = OxyColors.Black,
                    AxislineColor = OxyColors.Gray,
                    TicklineColor = OxyColors.Gray
                }
                : new LinearAxis
                {
                    Position = AxisPosition.Left,
                    Title = axisYTitle,
                    TitleColor = OxyColors.Black,
                    TextColor = OxyColors.Black,
                    AxislineColor = OxyColors.Gray,
                    TicklineColor = OxyColors.Gray
                });

            for (int s = first; s <= last; s++)
            {
                float[] source = sources[s];
                if (source.Length == 0) continue;
                LineSeries series = new LineSeries
                {
                    Title = titles[s],
                    Color = colors[s],
                    StrokeThickness = 1.2,
                    MarkerType = MarkerType.None
                };
                int n = Math.Min(source.Length, _echo.EchoTime.Length);
                for (int i = 0; i < n; i++)
                {
                    float t = _echo.EchoTime[i];
                    float v = source[i];
                    if (float.IsNaN(t) || float.IsNaN(v) || float.IsInfinity(v)) continue;
                    if (logX && t <= 0) continue;
                    if (logY && v <= 0) continue;
                    series.Points.Add(new DataPoint(t, v));
                }
                model.Series.Add(series);
            }

            _plotModel = model;
            EchoPlotView.Model = model;
        }

        private void SeriesComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (_echo != null) DrawEcho();
        }

        private void AxisScale_Changed(object sender, RoutedEventArgs e)
        {
            if (_echo != null) DrawEcho();
        }
    }
}
