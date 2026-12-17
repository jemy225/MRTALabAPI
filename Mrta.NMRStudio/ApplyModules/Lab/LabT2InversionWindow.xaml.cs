using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;
using Mrta.BaseAL.Logging;
using Mrta.BaseAL.CoreLab;
using Mrta.BaseIO.Lab.NIUMAG;
using Mrta.BaseIO.MRTAIO;
using Mrta.BasePar.Echo;
using Mrta.BasePar.Inversion;
using OxyPlot;
using OxyPlot.Axes;
using OxyPlot.Series;

namespace Mrta.NMRStudio.ApplyModules.Lab
{
    /// <summary>
    /// MRT&amp;A Lab 磁共振技术与应用实验室
    /// 一维核磁实验数据处理分析工具：多格式读取（当前纽迈 pea）→ 自动转 MRTA 工区 →
    /// 后续回波回放与 T2 谱反演全部基于 MRTA 文件。
    /// </summary>
    public partial class LabT2InversionWindow : Window
    {
        /// <summary>数据读取器接口：保留其它仪器格式扩展点 / Extensible reader interface.</summary>
        public interface ILabDataReader
        {
            string FormatName { get; }
            bool CanRead(string path);
            EchoCPMG Read(string path);
        }

        /// <summary>纽迈 pea 读取器 / NIUMAG pea reader.</summary>
        private sealed class NiumagPeaReader : ILabDataReader
        {
            public string FormatName => "Niumag pea";
            public bool CanRead(string path) => string.Equals(Path.GetExtension(path), ".pea", StringComparison.OrdinalIgnoreCase);
            public EchoCPMG Read(string path) => NiumagPeaIO.Read(path);
        }

        private readonly Dictionary<int, ILabDataReader> _Readers = new Dictionary<int, ILabDataReader>
        {
            { 0, new NiumagPeaReader() }
        };

        private readonly FastSpectSolver1D _LogSolver = new FastSpectSolver1D();
        private readonly LabMatrixSolver1D _LabSolver = new LabMatrixSolver1D();

        /// <summary>按界面选择返回当前反演求解器 / Returns selected inversion solver.</summary>
        private IInversionSolver1D CurrentSolver =>
            AlgorithmComboBox.SelectedIndex == 1 ? _LogSolver : (IInversionSolver1D)_LabSolver;
        private MrtaExperimentStore? _Store;
        private EchoCPMG? _Echo;
        private float[] _SpectrumScale = Array.Empty<float>();
        private float[] _SpectrumAmp = Array.Empty<float>();

        public LabT2InversionWindow()
        {
            InitializeComponent();
            BottomStatusTextBlock.Text = "就绪：选择 pea 文件后自动转换 MRTA 工区";
        }

        private ILabDataReader CurrentReader =>
            _Readers.TryGetValue(ReaderComboBox.SelectedIndex < 0 ? 0 : ReaderComboBox.SelectedIndex, out var r)
                ? r : new NiumagPeaReader();

        private void BtnSelect_Click(object sender, RoutedEventArgs e)
        {
            ILabDataReader reader = CurrentReader;
            OpenFileDialog dialog = new OpenFileDialog
            {
                Title = "选择核磁实验数据 / Select NMR experiment data",
                Filter = "纽迈 pea (*.pea)|*.pea|所有文件 (*.*)|*.*"
            };
            if (dialog.ShowDialog() != true) return;
            SourcePathTextBox.Text = dialog.FileName;
            LoadAndConvert(dialog.FileName, reader);
        }

        /// <summary>
        /// 加载源数据并自动转 MRTA 工区；后续所有处理从 MRTA 读回 / Loads source and converts to MRTA workspace.
        /// </summary>
        private void LoadAndConvert(string sourcePath, ILabDataReader reader)
        {
            try
            {
                if (!reader.CanRead(sourcePath))
                {
                    MessageBox.Show("当前读取器不支持该文件格式：" + sourcePath, "格式不支持", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                EchoCPMG echo = reader.Read(sourcePath);
                if (echo == null || echo.EchoAmp == null || echo.EchoAmp.Length == 0)
                {
                    MessageBox.Show("未读到有效回波数据。", "数据为空", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // 自动转成 MRTA 工区文件：与源文件同目录同名 .mrta
                string workFile = Path.ChangeExtension(sourcePath, ".mrta");
                MrtaExperimentData data = new MrtaExperimentData
                {
                    Id = string.Empty,
                    Name = Path.GetFileNameWithoutExtension(sourcePath),
                    Scene = MrtaSceneKind.LabNmMeasurement,
                    Note = "一维核磁实验分析；源文件=" + sourcePath,
                    SampleInfo = new MrtaSampleInfo
                    {
                        SampleNo = echo.FileName ?? Path.GetFileNameWithoutExtension(sourcePath),
                        Depth = echo.Depth,
                        Description = echo.OtherInfo?.ToString() ?? string.Empty
                    },
                    EchoParameters = new MrtaEchoParameters
                    {
                        Te = echo.TE,
                        Tw = echo.TW,
                        Frequency = echo.Fre,
                        EchoCount = echo.NoE > 0 ? echo.NoE : echo.EchoAmp.Length,
                        GroupCount = 1,
                        TimeBegin = echo.EchoTime.Length > 0 ? echo.EchoTime[0] : 1f,
                        TimeSpacing = echo.TE > 0 ? echo.TE : 1f
                    },
                    TopDepth = echo.Depth,
                    BottomDepth = echo.Depth,
                    EchoValues = (float[])echo.EchoAmp.Clone()
                };

                _Store?.Dispose();
                _Store = new MrtaExperimentStore();
                var created = _Store.CreateFile(workFile, MrtaSceneKind.LabNmMeasurement, "一维核磁实验分析");
                if (created.IsFailure) throw new Exception("创建 MRTA 工区失败：" + created.ErrorMessage);
                var written = _Store.WriteExperiment(data);
                if (written.IsFailure) throw new Exception("写入 MRTA 工区失败：" + written.ErrorMessage);
                // 写入用的 store 持有文件流，必须先释放，否则下面的读回会被占用
                _Store.Dispose();
                _Store = null;

                WorkFilePathTextBox.Text = workFile;
                // 后续处理全部基于 MRTA 读回
                LoadFromMrta(workFile);
                StatusTextBlock.Text = "已加载并转换：" + Path.GetFileName(sourcePath) + " → " + Path.GetFileName(workFile);
                BottomStatusTextBlock.Text = "MRTA 工区已就绪：" + workFile;
            }
            catch (Exception ex)
            {
                MessageBox.Show("加载失败：" + ex.Message, "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                StatusTextBlock.Text = "加载失败：" + ex.Message;
            }
        }

        /// <summary>从 MRTA 工区读回实验数据与回波 / Reloads experiment and echo from MRTA workspace.</summary>
        private void LoadFromMrta(string workFile)
        {
            MrtaExperimentStore store = new MrtaExperimentStore();
            var opened = store.OpenFile(workFile);
            if (opened.IsFailure) throw new Exception("打开 MRTA 工区失败：" + opened.ErrorMessage);
            var entries = store.ListExperiments();
            if (entries.Count == 0) throw new Exception("MRTA 工区中没有实验数据");
            MrtaExperimentData? data = store.ReadExperiment(entries[0].Id);
            if (data?.EchoValues == null || data.EchoValues.Length == 0)
                throw new Exception("MRTA 工区中实验回波为空");
            _Store?.Dispose();
            _Store = store;

            int timeCount = Math.Max(1, data.EchoParameters?.EchoCount ?? 1);
            float te = data.EchoParameters?.Te ?? 0.2f;
            _Echo = new EchoCPMG
            {
                Name = entries[0].Id,
                FileName = workFile,
                TE = te,
                TW = data.EchoParameters?.Tw ?? 0f,
                Fre = data.EchoParameters?.Frequency ?? 0f,
                NoE = timeCount,
                EchoAmp = data.EchoValues,
                Depth = data.SampleInfo?.Depth ?? 0f
            };
            ShowEchoInfo();
            DrawEcho();
        }

        private void ShowEchoInfo()
        {
            if (_Echo == null) return;
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("实验 / Experiment : " + _Echo.Name);
            sb.AppendLine("文件 / File       : " + Path.GetFileName(_Echo.FileName));
            sb.AppendLine("回波数 / NoE      : " + _Echo.NoE);
            sb.AppendLine("TE (ms)           : " + _Echo.TE.ToString("F4", CultureInfo.InvariantCulture));
            sb.AppendLine("TW (ms)           : " + _Echo.TW.ToString("F4", CultureInfo.InvariantCulture));
            sb.AppendLine("频率 / Fre (MHz)  : " + _Echo.Fre.ToString("F4", CultureInfo.InvariantCulture));
            sb.AppendLine("深度 / Depth      : " + _Echo.Depth.ToString("F3", CultureInfo.InvariantCulture));
            sb.AppendLine("SNR               : " + EchoSnrCalculator.EstimateSnr(_Echo.EchoAmp).ToString("F1", CultureInfo.InvariantCulture));
            if (_Echo.TE <= 0 || _Echo.TW <= 0)
                sb.AppendLine("注意：源文件采集参数缺失(-9999)，反演将使用默认 TE；T2 轴仅供参考。");
            EchoInfoTextBlock.Text = sb.ToString();
        }

        private void DrawEcho()
        {
            if (_Echo == null) return;
            int mode = EchoSeriesComboBox.SelectedIndex < 0 ? 0 : EchoSeriesComboBox.SelectedIndex;
            float[] src = mode switch
            {
                1 => _Echo.RealAmp,
                2 => _Echo.ImageAmp,
                _ => _Echo.EchoAmp
            };
            if (src == null || src.Length == 0)
            {
                EchoPlotView.Model = null;
                return;
            }
            PlotModel model = new PlotModel { Title = "原始回波回放 / Echo replay", TextColor = OxyColors.Black, Background = OxyColors.White };
            model.Axes.Add(ChkLogX.IsChecked == true
                ? (Axis)new LogarithmicAxis { Position = AxisPosition.Bottom, Title = "Echo index" }
                : new LinearAxis { Position = AxisPosition.Bottom, Title = "Echo index" });
            model.Axes.Add(ChkLogY.IsChecked == true
                ? (Axis)new LogarithmicAxis { Position = AxisPosition.Left, Title = "Amplitude" }
                : new LinearAxis { Position = AxisPosition.Left, Title = "Amplitude" });
            LineSeries series = new LineSeries { Title = "Echo", Color = OxyColors.SeaGreen, MarkerType = MarkerType.None };
            float te = _Echo.TE > 0 ? _Echo.TE : 1f;
            for (int i = 0; i < src.Length; i++) series.Points.Add(new DataPoint((i + 1) * te, src[i]));
            model.Series.Add(series);
            EchoPlotView.Model = model;
        }

        private void EchoSeriesComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e) => DrawEcho();
        private void EchoOption_Click(object sender, RoutedEventArgs e) => DrawEcho();

        private void BtnInvert_Click(object sender, RoutedEventArgs e)
        {
            if (_Echo == null)
            {
                MessageBox.Show("请先加载数据。", "提示", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            if (!float.TryParse(XMinTextBox.Text, NumberStyles.Float, CultureInfo.InvariantCulture, out float xMin)) xMin = 0.01f;
            if (!float.TryParse(XMaxTextBox.Text, NumberStyles.Float, CultureInfo.InvariantCulture, out float xMax)) xMax = 1000f;
            if (!int.TryParse(XNoCountTextBox.Text, out int noC)) noC = 256;
            if (!float.TryParse(AlfaTextBox.Text, NumberStyles.Float, CultureInfo.InvariantCulture, out float alfa)) alfa = 0.5f;
            if (!int.TryParse(StartEchoTextBox.Text, out int startEcho)) startEcho = 1;

            // 参数参考 NMRLabDataPro.NMR1D_T2：XNoCount=256、边界约束开启
            UserPars_NMR1D_Invresion_lab pars = new UserPars_NMR1D_Invresion_lab
            {
                WorkFile = WorkFilePathTextBox.Text,
                XNoCount = Math.Max(3, noC),
                XMin = xMin > 0 ? xMin : 0.01f,
                XMax = xMax > xMin ? xMax : 1000f,
                Alfa = alfa > 0 ? alfa : 0.5f,
                StartEchoNo_ALL = Math.Max(1, startEcho),
                IsBoundaryConstraint = ChkBoundary.IsChecked == true,
                IsFitEcho = true
            };

            // 实验版求解器的重采样点数可在界面调整；测井版忽略
            if (int.TryParse(ResampleTextBox.Text, out int rs)) _LabSolver.ResampleCount = Math.Max(0, rs);
            IInversionSolver1D solver = CurrentSolver;
            bool ok = solver.Solve(_Echo, pars);
            if (!ok || pars.XAmpResult == null || pars.XAmpResult.Length == 0)
            {
                InversionResultTextBlock.Text = "反演失败：" + pars.Message;
                return;
            }

            double[] xs = pars.XScaleResult;
            double[] ys = pars.XAmpResult;
            _SpectrumScale = new float[xs.Length];
            _SpectrumAmp = new float[ys.Length];
            for (int i = 0; i < xs.Length; i++) { _SpectrumScale[i] = (float)xs[i]; _SpectrumAmp[i] = (float)ys[i]; }
            int peak = 0;
            for (int i = 1; i < ys.Length; i++) if (ys[i] > ys[peak]) peak = i;
            string algo = AlgorithmComboBox.SelectedIndex == 1 ? "测井版BRD" : "实验版矩阵";
            InversionResultTextBlock.Text = string.Format(CultureInfo.InvariantCulture,
                "{4}：布点 {0}，T2 峰 = {1:F3} ms，CHI = {2:F4}，SNR = {3:F1}",
                ys.Length, xs[peak], pars.CHI, pars.SNR, algo);
            PlotFit(_Echo, pars);
            PlotSpectrum(_SpectrumScale, _SpectrumAmp);
            BottomStatusTextBlock.Text = "T2 谱反演完成";
        }

        private void PlotFit(EchoCPMG echo, UserPars_NMR1D_Invresion pars)
        {
            PlotModel model = new PlotModel { Title = "回波拟合 / Echo fit", TextColor = OxyColors.Black, Background = OxyColors.White };
            LineSeries raw = new LineSeries { Title = "原始", Color = OxyColors.SeaGreen };
            LineSeries fit = new LineSeries { Title = "拟合", Color = OxyColors.OrangeRed, StrokeThickness = 2 };
            float te = echo.TE > 0 ? echo.TE : 1f;
            for (int i = 0; i < echo.EchoAmp.Length; i++)
            {
                double x = (i + 1) * te;
                raw.Points.Add(new DataPoint(x, echo.EchoAmp[i]));
                if (echo.EchoFit != null && i < echo.EchoFit.Length) fit.Points.Add(new DataPoint(x, echo.EchoFit[i]));
            }
            model.Series.Add(raw);
            model.Series.Add(fit);
            FitPlotView.Model = model;
        }

        private void PlotSpectrum(float[] scale, float[] amp)
        {
            PlotModel model = new PlotModel { Title = "T2 谱 / T2 spectrum", TextColor = OxyColors.Black, Background = OxyColors.White };
            model.Axes.Add(new LogarithmicAxis { Position = AxisPosition.Bottom, Title = "T2 (ms)" });
            LineSeries s = new LineSeries { Title = "T2 谱", Color = OxyColors.RoyalBlue };
            for (int i = 0; i < scale.Length && i < amp.Length; i++)
                if (scale[i] > 0) s.Points.Add(new DataPoint(scale[i], amp[i]));
            model.Series.Add(s);
            SpectrumPlotView.Model = model;
        }

        private void BtnSaveSpectrum_Click(object sender, RoutedEventArgs e)
        {
            if (_Store == null || _SpectrumScale.Length == 0)
            {
                MessageBox.Show("请先完成反演。", "提示", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            var entries = _Store.ListExperiments();
            if (entries.Count == 0) return;
            MrtaExperimentData? data = _Store.ReadExperiment(entries[0].Id);
            if (data == null) return;
            data.T2Spectrum = (float[])_SpectrumAmp.Clone();
            data.T2BinCount = _SpectrumScale.Length;
            data.T2Bins = (float[])_SpectrumScale.Clone();
            // 源 pea 的 TE 可能为 -9999；回填实验时采样间隔必须为正，否则 Wave 写入被拒
            if (data.EchoParameters != null && data.EchoParameters.TimeSpacing <= 0)
                data.EchoParameters.TimeSpacing = 1f;
            // WriteExperiment 只接受新 ID：先从目录移除同名实验，再以同一 ID 覆盖写入
            string id = data.Id;
            _Store.RemoveExperiment(id);
            var r = _Store.WriteExperiment(data);
            if (r.IsFailure)
                MessageBox.Show("保存失败：" + r.ErrorMessage, "错误", MessageBoxButton.OK, MessageBoxImage.Error);
            else
                BottomStatusTextBlock.Text = "T2 谱已保存到 MRTA 工区（" + id + "）";
        }

        protected override void OnClosed(EventArgs e)
        {
            _Store?.Dispose();
            _Store = null;
            base.OnClosed(e);
        }
    }
}
