using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;
using Mrta.BaseIO.Lab.NIUMAG;
using Mrta.BaseIO.MRTAIO;
using Mrta.BasePar.Echo;
using Mrta.NMRStudio.PlotTests;

namespace Mrta.NMRStudio.DataTests
{
    /// <summary>
    /// MRT&amp;A Lab 磁共振技术与应用实验室
    /// 纽迈二维核磁数据解析测试窗口：解析 SR-CPMG / IR-CPMG / T2-D 三类原始数据，
    /// 用二维热力图 + X/Y 投影显示采集矩阵（回波 × TI / 回波 × TE）。
    /// </summary>
    /// <remarks>2026-12-16 新建。绘图复用 PlotTests.NMR2DHeatMapView。</remarks>
    public partial class Niumag2DParseTestWindow : Window
    {
        private string _currentPath = string.Empty;
        private EchoSR2D? _currentSrIr;   // 当前 SR/IR 原始数据（供保存 MRTA）
        private Mrta.BasePar.Inversion.NMR2D.UserPars_NMR2D_Invresion_T2D_MTE? _currentT2D;

        public Niumag2DParseTestWindow()
        {
            InitializeComponent();
            HeatMapView.ShowProjections = false;   // 数据解析界面不要投影
        }

        private void DataTypeComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // InitializeComponent 期间触发时其它控件尚未生成，跳过
            if (DataFileLabel == null || DataPathTextBox == null || HeatMapView == null || StatusTextBlock == null) return;
            // 标签随类型切换：SR→srcp / IR→ircp / T2-D→pea
            DataFileLabel.Text = DataTypeComboBox.SelectedIndex switch
            {
                0 => "srcp 文件",
                1 => "ircp 文件",
                2 => "pea 文件",
                _ => "数据文件"
            };
            DataPathTextBox.Text = string.Empty;
            _currentPath = string.Empty;
            _currentSrIr = null; _currentT2D = null;
            HeatMapView.Clear();
            StatusTextBlock.Text = "已切换数据类型：" + (DataTypeComboBox.SelectedItem as ComboBoxItem)?.Content;
        }

        private void BtnBrowse_Click(object sender, RoutedEventArgs e)
        {
            int idx = DataTypeComboBox.SelectedIndex;
            OpenFileDialog dlg = new OpenFileDialog
            {
                Title = idx == 2 ? "选择 T2-D 任一 pea 文件" : "选择二维核磁数据文件",
                Filter = idx switch
                {
                    0 => "srcp 文件 (*.srcp)|*.srcp|所有文件 (*.*)|*.*",
                    1 => "ircp 文件 (*.ircp)|*.ircp|所有文件 (*.*)|*.*",
                    2 => "pea 文件 (*.pea)|*.pea|所有文件 (*.*)|*.*",
                    _ => "所有文件 (*.*)|*.*"
                }
            };
            if (dlg.ShowDialog() == true)
            {
                DataPathTextBox.Text = dlg.FileName;
                ParseCurrent();   // 选完文件直接解析绘图
            }
        }

        /// <summary>解析当前文件并绘图 / Parses the selected file and plots it.</summary>
        private void ParseCurrent()
        {
            string path = DataPathTextBox.Text;
            if (string.IsNullOrWhiteSpace(path) || !File.Exists(path))
            {
                MessageBox.Show("请先选择有效的数据文件。", "提示", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            _currentPath = path;
            try
            {
                switch (DataTypeComboBox.SelectedIndex)
                {
                    case 0: ParseSr(path); break;
                    case 1: ParseIr(path); break;
                    case 2: ParseT2D(path); break;
                    default: break;
                }
            }
            catch (Exception ex)
            {
                StatusTextBlock.Text = "解析失败：" + ex.Message;
                MessageBox.Show(ex.Message, "解析失败", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void AxisLogCheckBox_Changed(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrEmpty(_currentPath)) ParseCurrent();   // 切换对数选项即时重绘
        }

        /// <summary>把当前解析的二维数据保存为 MRTA 工区 / Saves current data as MRTA workspace.</summary>
        private void BtnSaveMrta_Click(object sender, RoutedEventArgs e)
        {
            if (_currentSrIr == null && _currentT2D == null)
            {
                MessageBox.Show("请先解析数据再保存。", "提示", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            SaveFileDialog dlg = new SaveFileDialog
            {
                Title = "保存为 MRTA 工区",
                Filter = "MRTA 工区 (*.mrta)|*.mrta|所有文件 (*.*)|*.*",
                FileName = (string.IsNullOrEmpty(_currentPath) ? "2D_NMR" : Path.GetFileNameWithoutExtension(_currentPath)) + ".mrta"
            };
            if (dlg.ShowDialog() != true) return;
            try
            {
                MrtaExperimentData data = BuildMrtaData();
                using MrtaExperimentStore store = new MrtaExperimentStore();
                var created = store.CreateFile(dlg.FileName, MrtaSceneKind.LabNmMeasurement, "二维核磁实验");
                if (created.IsFailure) throw new Exception("创建 MRTA 失败：" + created.ErrorMessage);
                var written = store.WriteExperiment(data);
                if (written.IsFailure) throw new Exception("写入 MRTA 失败：" + written.ErrorMessage);
                StatusTextBlock.Text = "已保存为 MRTA：" + dlg.FileName;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "保存失败", MessageBoxButton.OK, MessageBoxImage.Error);
                StatusTextBlock.Text = "保存失败：" + ex.Message;
            }
        }

        private MrtaExperimentData BuildMrtaData()
        {
            MrtaExperimentData data = new MrtaExperimentData
            {
                Id = string.Empty,
                Name = string.IsNullOrEmpty(_currentPath) ? "2D_NMR" : Path.GetFileNameWithoutExtension(_currentPath),
                Scene = MrtaSceneKind.LabNmMeasurement,
                Note = "二维核磁实验原始数据；源文件=" + _currentPath
            };
            if (_currentSrIr != null)
            {
                EchoSR2D d = _currentSrIr;
                // 扁平回波数组：每组 TI 一段；虚拟深度 = 组号 1..N
                float[] flat = (float[])d.Amplitudes.Clone();
                float[] depths = Enumerable.Range(1, d.TiCount).Select(i => (float)i).ToArray();
                data.EchoValues = flat;
                data.Depths = depths;
                data.EchoParameters = new MrtaEchoParameters
                {
                    Te = d.Te, Tw = d.Tw, Frequency = d.Frequency,
                    EchoCount = d.EchoCount, GroupCount = d.TiCount,
                    TimeBegin = d.EchoTime.Length > 0 ? d.EchoTime[0] : 1f,
                    TimeSpacing = d.Te > 0 ? d.Te : 1f
                };
                // 组参数（每组 TI）以 JSON 存 Extras，避免改动文件结构
                data.EchoParameters.Extras["SequenceType"] = d.SequenceType;
                data.EchoParameters.Extras["TiList"] = Newtonsoft.Json.JsonConvert.SerializeObject(d.TiList);
                data.EchoParameters.Extras["EchoTime"] = Newtonsoft.Json.JsonConvert.SerializeObject(d.EchoTime);
            }
            else if (_currentT2D != null)
            {
                var model = _currentT2D;
                int maxEcho = model.EchoList.Max(e => e.NoE);
                int groups = model.EchoList.Count;
                float[] flat = new float[groups * maxEcho];
                for (int g = 0; g < groups; g++)
                {
                    float[] amp = model.EchoList[g].EchoAmp;
                    for (int i = 0; i < maxEcho; i++)
                        flat[g * maxEcho + i] = i < amp.Length ? amp[i] : -9999f;   // 测井空值约定
                }
                data.EchoValues = flat;
                data.Depths = Enumerable.Range(1, groups).Select(i => (float)i).ToArray();
                data.EchoParameters = new MrtaEchoParameters
                {
                    EchoCount = maxEcho, GroupCount = groups,
                    Te = model.EchoList[0].TE, Tw = model.EchoList[0].TW,
                    Frequency = model.EchoList[0].Fre,
                    TimeBegin = model.EchoList[0].EchoTime.Length > 0 ? model.EchoList[0].EchoTime[0] : 1f,
                    TimeSpacing = model.EchoList[0].TE > 0 ? model.EchoList[0].TE : 1f
                };
                data.EchoParameters.Extras["SequenceType"] = "T2D_MTE";
                data.EchoParameters.Extras["TeList"] = Newtonsoft.Json.JsonConvert.SerializeObject(model.DScaleRaw);
            }
            return data;
        }

        private void ParseSr(string path)
        {
            EchoSR2D d = NiumagT2T1IO.Read(path);
            _currentSrIr = d; _currentT2D = null;
            PlotRawMatrix(d, "SR-CPMG 测量回波曲线");
            StatusTextBlock.Text = string.Format(CultureInfo.InvariantCulture,
                "SR 解析完成：{0}，回波 {1} 点 × TI {2} 点，TE={3:F3} ms，TW={4:F3} ms，矩阵 {5} 点",
                d.SequenceType, d.EchoCount, d.TiCount, d.Te, d.Tw, d.Amplitudes.Length);
        }

        private void ParseIr(string path)
        {
            EchoSR2D d = NiumagT2T1IO.Read(path);
            _currentSrIr = d; _currentT2D = null;
            PlotRawMatrix(d, "IR-CPMG 测量回波曲线");
            StatusTextBlock.Text = string.Format(CultureInfo.InvariantCulture,
                "IR 解析完成：{0}，回波 {1} 点 × TI {2} 点，TE={3:F3} ms，负值 {4} 个（反转恢复特征）",
                d.SequenceType, d.EchoCount, d.TiCount, d.Te, d.Amplitudes.Count(x => x < 0));
        }

        private void ParseT2D(string path)
        {
            var model = NiumagT2DIO.Read(path);
            _currentT2D = model; _currentSrIr = null;
            int groups = model.EchoList.Count;
            int echoCount = model.EchoList[0].NoE;
            double[] y = model.DScaleRaw.Select(t => (double)t).ToArray();
            // 多曲线模式：每个 TE 一组回波曲线，Legend 标 TE 值
            var curves = new List<NMR2DHeatMapView.EchoCurve>();
            for (int g = 0; g < groups; g++)
            {
                var e = model.EchoList[g];
                curves.Add(new NMR2DHeatMapView.EchoCurve
                {
                    Legend = "TE=" + e.TE.ToString("F3", CultureInfo.InvariantCulture) + " ms",
                    X = e.EchoTime.Select(t => (double)t).ToArray(),
                    Y = e.EchoAmp.Select(a => (double)a).ToArray()
                });
            }
            HeatMapView.PlotEchoCurves(curves, "T2-D 多TE 测量回波曲线", "回波时间 (ms)", "幅度 (a.u.)",
                XLogCheckBox.IsChecked == true, YLogCheckBox.IsChecked == true);
            HeatMapView.SetInfo(BuildT2DInfo(model));
            StatusTextBlock.Text = string.Format(CultureInfo.InvariantCulture,
                "T2-D 解析完成：{0} 组回波，每组 {1} 点，TE 轴 {2}",
                groups, echoCount, string.Join(", ", y.Select(v => v.ToString("F2", CultureInfo.InvariantCulture))));
        }

        private void PlotRawMatrix(EchoSR2D d, string title)
        {
            // 多曲线模式：每个等待时间 TI 一条回波衰减曲线，Legend 标 TI 值
            double[] x = d.EchoTime.Select(t => (double)t).ToArray();
            var curves = new List<NMR2DHeatMapView.EchoCurve>();
            for (int j = 0; j < d.TiCount; j++)
            {
                double[] amp = new double[d.EchoCount];
                for (int i = 0; i < d.EchoCount; i++) amp[i] = d.Amplitudes[i * d.TiCount + j];
                curves.Add(new NMR2DHeatMapView.EchoCurve
                {
                    Legend = "TI=" + d.TiList[j].ToString("F3", CultureInfo.InvariantCulture) + " ms",
                    X = x,
                    Y = amp
                });
            }
            HeatMapView.PlotEchoCurves(curves, title, "回波时间 (ms)", "幅度 (a.u.)",
                XLogCheckBox.IsChecked == true, YLogCheckBox.IsChecked == true);
            HeatMapView.SetInfo(BuildRawInfo(d));
        }

        private static string BuildRawInfo(EchoSR2D d)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("序列：" + d.SequenceType + "　谱仪：" + d.Generator);
            sb.AppendLine("样品：" + d.SampleName);
            sb.AppendLine(string.Format(CultureInfo.InvariantCulture,
                "回波点数：{0}　TI 点数：{1}", d.EchoCount, d.TiCount));
            sb.AppendLine(string.Format(CultureInfo.InvariantCulture,
                "TE：{0:F3} ms　TW：{1:F3} ms", d.Te, d.Tw));
            sb.AppendLine(string.Format(CultureInfo.InvariantCulture,
                "频率：{0:F3} MHz　NS：{1}", d.Frequency, d.Scan));
            sb.AppendLine("回波时间：" + d.EchoTime[0].ToString("F3") + " ~ " + d.EchoTime[^1].ToString("F3") + " ms");
            sb.AppendLine("TI 列表：" + string.Join(", ", d.TiList.Select(v => v.ToString("F3"))) + " ms");
            sb.AppendLine("幅度范围：" + d.Amplitudes.Min().ToString("F2") + " ~ " + d.Amplitudes.Max().ToString("F2"));
            return sb.ToString();
        }

        private static string BuildT2DInfo(Mrta.BasePar.Inversion.NMR2D.UserPars_NMR2D_Invresion_T2D_MTE model)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("序列：T2-D 多 TE（纽迈旧谱仪 SFG-CPMG）");
            sb.AppendLine(string.Format(CultureInfo.InvariantCulture,
                "回波组数：{0}　TE 维点数：{1}", model.EchoList.Count, model.DNoCount / 4));
            sb.AppendLine(string.Format(CultureInfo.InvariantCulture,
                "频率：{0:F3} MHz　NS：{1}", model.EchoList[0].Fre, model.EchoList[0].SCAN));
            for (int i = 0; i < model.EchoList.Count; i++)
            {
                var e = model.EchoList[i];
                sb.AppendLine(string.Format(CultureInfo.InvariantCulture,
                    "  TE{0}={1:F3} ms，回波 {2} 点，首幅 {3:F2}",
                    i + 1, e.TE, e.NoE, e.EchoAmp.Length > 0 ? e.EchoAmp[0] : 0f));
            }
            return sb.ToString();
        }
    }
}
