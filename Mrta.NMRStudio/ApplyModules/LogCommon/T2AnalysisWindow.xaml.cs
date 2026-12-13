using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;
using Mrta.BaseAL.Logging;
using Mrta.BaseIO.Base;
using Mrta.BaseIO.Format_MRTA;
using Mrta.BasePar.Analysis;
using Mrta.BasePar.Inversion;
using Mrta.BasePar.Log;
using Mrta.NMRStudio.ApplyModules.SLB;
using MessageBox = System.Windows.MessageBox;
using OxyPlot;
using OxyPlot.Axes;
using OxyPlot.Series;

namespace Mrta.NMRStudio.ApplyModules.LogCommon
{
    /// <summary>
    /// MRT&A Lab 磁共振技术与应用实验室
    /// T2 谱分析窗口：由上游一维反演输出的 T2 谱逐深度计算孔隙度、束缚水饱和度与渗透率。
    /// </summary>
    /// <remarks>
    /// 2026-12-13 新建。四页布局（参数设置含分段表 / 单点测试 / 曲线与参数 / 帮助），
    /// 预留动画区与二维码位；配置以 T2AnalysisPro 写入 MRTA Flow，供下游模块读取。
    /// </remarks>
    public partial class T2AnalysisWindow : Window
    {
        private const string Password = "mrtalab2020";
        /// <summary>本模块配置 Flow 名。</summary>
        public const string FlowName = T2AnalysisPro.FlowName;

        private T2AnalysisPars _Config = T2AnalysisParsFactory.CreateDefault();
        private readonly T2AnalysisAlgorithm _Algorithm = new T2AnalysisAlgorithm();
        private readonly Dictionary<string, LoggingDataType> _WaveCandidates =
            new Dictionary<string, LoggingDataType>(StringComparer.OrdinalIgnoreCase);
        private readonly Dictionary<string, LoggingDataType> _CurveCandidates =
            new Dictionary<string, LoggingDataType>(StringComparer.OrdinalIgnoreCase);
        /// <summary>上游一维反演模块写入 Flow 的配置（加载工区时缓存一次，供布点自动获取）。</summary>
        private UserPars_NMR1D_Invresion_log? _UpstreamInv;
        private bool _Ready;

        private static readonly string[] CutoffMethodNames =
        {
            "常数 (Constant)", "波谷搜索 (Valley Search)", "T2LM 经验式", "输入曲线 (Input Curve)"
        };
        private static readonly string[] HydrogenNames =
        {
            "全孔隙度校正", "有效孔隙度校正", "仅可动孔隙度校正"
        };
        private static readonly string[] PermPorNames =
        {
            "有效孔隙度 (PME/PMCC)", "总孔隙度 (PMT/PMB)"
        };

        public T2AnalysisWindow()
        {
            InitializeComponent();
            CutoffMethodComboBox.ItemsSource = CutoffMethodNames;
            HydrogenComboBox.ItemsSource = HydrogenNames;
            PermPorComboBox.ItemsSource = PermPorNames;
            DataContext = _Config;
            CurveParamView.ValueReader = ReadWorkspaceCurveValue;
            SegmentsDataGrid.ItemsSource = _Config.Segments;
            BottomStatusTextBlock.Text = "尚未加载工区。";
            _Ready = true;
            SyncComboFromConfig();
            BuildOutputNameEditors();
            BuildBinCutoffEditors();
            TestDepthTextBox.Text = "0";
        }

        #region 配置与工区
        private void SyncComboFromConfig()
        {
            CutoffMethodComboBox.SelectedIndex = (int)_Config.CutoffMethod;
            HydrogenComboBox.SelectedIndex = (int)_Config.HydrogenCorrection;
            PermPorComboBox.SelectedIndex = (int)_Config.PermeabilityPorosity;
        }

        private void CutoffMethodComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (!_Ready || CutoffMethodComboBox.SelectedIndex < 0) return;
            _Config.CutoffMethod = (T2CutoffMethod)CutoffMethodComboBox.SelectedIndex;
            CutoffCurveComboBox.IsEnabled = _Config.CutoffMethod == T2CutoffMethod.InputCurve;
        }

        private void BrowseWorkspaceButton_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog
            {
                Title = "选择工区文件（MRTA）",
                Filter = "MRTA 工区 (*.mrta)|*.mrta|所有文件 (*.*)|*.*",
                FileName = _Config.WorkFile
            };
            if (dlg.ShowDialog() != true) return;
            LoadWorkspace(dlg.FileName);
        }

        /// <summary>校验并加载工区，读取本模块 Flow 配置与曲线列表。</summary>
        public bool LoadWorkspace(string path)
        {
            if (string.IsNullOrWhiteSpace(path) || !File.Exists(path))
            {
                MessageBox.Show("工区文件不存在。", "加载工区", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }
            try
            {
                using MRTAOperator op = new MRTAOperator();
                LoggingDataOperationResult opened = op.OpenFile(path, Password);
                if (opened.IsFailure)
                {
                    MessageBox.Show("打开工区失败：" + opened.ErrorMessage, "加载工区",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return false;
                }

                _Config = T2AnalysisPro.LoadFromJson(op.ReadFlow(FlowName)).Parameters;
                _Config.WorkFile = path;
                DataContext = _Config;
                SegmentsDataGrid.ItemsSource = _Config.Segments;
                SyncComboFromConfig();
                RefreshCurveParamViews(op);

                // 缓存上游一维反演配置（布点 / 输出名基），供谱下拉与布点自动获取共用
                string? invJson = op.ReadFlow(T2InversionPro.FlowName);
                _UpstreamInv = string.IsNullOrWhiteSpace(invJson)
                    ? null : T2InversionPro.LoadFromJson(invJson).Parameters;
                ApplyUpstreamGrid();
                FillCurveCombos();
                SetDefaultTestDepth(_Config.SpectrumCurve);
                SyncBinCutoffEditors();

                BottomStatusTextBlock.Text = "工区：" + path + "（曲线 " + CurveParamView.Curves.Count + " 条）";
                StatusTextBlock.Text = "工区已加载。请选择 T2 谱曲线并核对分段参数。";
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("加载工区异常：" + ex.Message, "加载工区", MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }
        }

        /// <summary>
        /// 由上游反演流（T2InversionPro）里的输出名基 DistName 与参与反演的回波编组 WaveNames，
        /// 还原上游实际写出的 T2 谱曲线名（名基 + 组后缀，如 DISTA / DISTB / DISTF）。
        /// 规则与 T2InversionWindow.RunBatch 的 OutputName / SuffixOf 一致；兼容旧流只存 WaveName 的情况。
        /// </summary>
        private static List<string> ExpectedSpectrumNamesFromUpstream(UserPars_NMR1D_Invresion_log? inv)
        {
            List<string> names = new List<string>();
            if (inv == null) return names;
            string baseName = string.IsNullOrWhiteSpace(inv.DistName) ? "DIST" : inv.DistName.Trim();
            List<string> waves = inv.WaveNames ?? new List<string>();
            if (waves.Count == 0 && !string.IsNullOrWhiteSpace(inv.WaveName))
                waves = new List<string> { inv.WaveName };
            for (int i = 0; i < waves.Count; i++)
            {
                string wave = waves[i] ?? string.Empty;
                string suffix = wave.StartsWith("ECHO", StringComparison.OrdinalIgnoreCase) && wave.Length > 4
                    ? wave.Substring(4)
                    : (i + 1).ToString("00");
                string name = baseName + suffix;
                if (!names.Any(n => string.Equals(n, name, StringComparison.OrdinalIgnoreCase)))
                    names.Add(name);
            }
            if (names.Count == 0 && !string.IsNullOrWhiteSpace(baseName)) names.Add(baseName + "A");
            return names;
        }

        /// <summary>
        /// T2 谱是以 Wave 类型写入的二维波形（上游反演用 WriteWaveValue），不是一维 Curve。
        /// 谱曲线下拉优先按上游反演流存下的「输出名基 + 回波编组」还原实际谱名，且只列工区中存在的 Wave；
        /// 无上游流或还原结果对不上时，退回按名基前缀扫描（默认 DIST）。T2C 输入曲线仍用一维曲线列表。
        /// </summary>
        private void FillCurveCombos()
        {
            const string defaultBase = "DIST";
            string distBase = defaultBase;
            if (_UpstreamInv != null && !string.IsNullOrWhiteSpace(_UpstreamInv.DistName))
                distBase = _UpstreamInv.DistName.Trim();

            // 优先取上游反演流记录的谱曲线名，顺序与反演时的回波编组一致
            List<string> spectra = ExpectedSpectrumNamesFromUpstream(_UpstreamInv)
                .Where(n => _WaveCandidates.ContainsKey(n))
                .ToList();
            if (spectra.Count == 0)
            {
                spectra = _WaveCandidates.Keys
                    .Where(k => k.StartsWith(distBase, StringComparison.OrdinalIgnoreCase))
                    .OrderBy(k => k).ToList();
            }
            SpectrumCurveComboBox.ItemsSource = spectra;
            CutoffCurveComboBox.ItemsSource = _CurveCandidates.Keys.OrderBy(k => k).ToList();

            // 默认 DISTA：名字等于名基 + "A" 者优先，其次保留已配置值，最后取第一条。
            string preferred = distBase + "A";
            if (spectra.Contains(preferred)) SpectrumCurveComboBox.SelectedItem = preferred;
            else if (!string.IsNullOrWhiteSpace(_Config.SpectrumCurve)
                     && spectra.Contains(_Config.SpectrumCurve))
                SpectrumCurveComboBox.SelectedItem = _Config.SpectrumCurve;
            else if (spectra.Count > 0) SpectrumCurveComboBox.SelectedIndex = 0;

            if (!string.IsNullOrWhiteSpace(_Config.CutoffInputCurve)
                && CutoffCurveComboBox.Items.Contains(_Config.CutoffInputCurve))
                CutoffCurveComboBox.SelectedItem = _Config.CutoffInputCurve;
            else if (CutoffCurveComboBox.Items.Count > 0) CutoffCurveComboBox.SelectedIndex = 0;
        }

        /// <summary>
        /// 选择 T2 谱曲线后，从上游反演模块写入的 T2InversionPro 流自动获取布点参数
        /// （NoC / T2Min / T2Max），这些参数一般不修改（界面已设为只读）。
        /// 上游流不存在时保留当前值。
        /// </summary>
        private void SpectrumCurveComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (!_Ready) return;
            if (SpectrumCurveComboBox.SelectedItem is string s) _Config.SpectrumCurve = s;
            ApplyUpstreamGrid();
            SetDefaultTestDepth(_Config.SpectrumCurve);
        }

        /// <summary>把单点测试深度默认设为所选 T2 谱曲线的深度中心值（顶深与底深均值）。</summary>
        private void SetDefaultTestDepth(string spectrumName)
        {
            if (string.IsNullOrWhiteSpace(spectrumName)) return;
            SlbCurveRow? row = CurveParamView.Curves.FirstOrDefault(c =>
                c.DataType == LoggingDataType.Wave
                && string.Equals(c.Name, spectrumName, StringComparison.OrdinalIgnoreCase));
            if (row == null) return;
            double center = (row.TopDepth + row.BottomDepth) / 2.0;
            TestDepthTextBox.Text = center.ToString("F2");
        }

        /// <summary>用缓存的上游反演配置刷新布点（NoC / T2Min / T2Max）；无上游配置时保留当前值。</summary>
        private void ApplyUpstreamGrid()
        {
            if (_UpstreamInv == null) return;
            if (_UpstreamInv.XNoCount > 1) _Config.NoC = _UpstreamInv.XNoCount;
            if (_UpstreamInv.XMin > 0) _Config.T2Min = _UpstreamInv.XMin;
            if (_UpstreamInv.XMax > _UpstreamInv.XMin) _Config.T2Max = _UpstreamInv.XMax;
        }

        private void RefreshCurveParamViews(MRTAOperator op)
        {
            CurveParamView.Curves.Clear();
            CurveParamView.ParameterValues.Clear();
            CurveParamView.Parameters.Clear();
            _WaveCandidates.Clear();
            _CurveCandidates.Clear();

            foreach (KeyValuePair<string, LoggingDataType> pair in op.GetAllCurvesInfo())
            {
                ICurve? curve = pair.Value switch
                {
                    LoggingDataType.Wave => op.ReadWave(pair.Key),
                    LoggingDataType.Array => op.ReadArray(pair.Key),
                    _ => op.ReadCurve(pair.Key)
                };
                if (curve == null) continue;
                int timeCount = curve is IWave w ? w.TimeSampleCount : 1;
                CurveParamView.Curves.Add(new SlbCurveRow
                {
                    IsSelected = true,
                    No = CurveParamView.Curves.Count + 1,
                    Name = pair.Key,
                    OutputName = pair.Key,
                    Unit = curve.Unit ?? string.Empty,
                    DepthSampleCount = curve.DepthSampleCount,
                    TimeSampleCount = timeCount,
                    TopDepth = curve.TopDepth,
                    BottomDepth = curve.BottomDepth,
                    DepthSpacing = curve.DepthSpacing,
                    DataType = pair.Value,
                    ArrayCount = curve is IArray arr && arr.ArrayCount > 0 ? arr.ArrayCount : 1,
                    Source = curve
                });
                if (pair.Value == LoggingDataType.Wave) _WaveCandidates[pair.Key] = pair.Value;
                else _CurveCandidates[pair.Key] = pair.Value;
            }

            foreach (string flow in op.GetFlowNameList())
            {
                string? content = op.ReadFlow(flow);
                if (content == null) continue;
                CurveParamView.ParameterValues[flow] = content;
                CurveParamView.Parameters.Add(new SlbParamRow { IsSelected = true, Name = flow });
            }
            CurveParamView.RefreshViews();
            CurveParamView.ScanStatus = "工区曲线 " + CurveParamView.Curves.Count
                + " 条 / 参数 " + CurveParamView.Parameters.Count + " 个：" + _Config.WorkFile;
        }

        private float[]? ReadWorkspaceCurveValue(string name, LoggingDataType dataType)
        {
            if (!EnsureWorkspace()) return null;
            using MRTAOperator op = new MRTAOperator();
            LoggingDataOperationResult opened = op.OpenFile(_Config.WorkFile, Password);
            if (opened.IsFailure) return null;
            return dataType switch
            {
                LoggingDataType.Wave => op.ReadWaveValue(name),
                LoggingDataType.Array => op.ReadArrayValue(name),
                _ => op.ReadCurveValue(name)
            };
        }

        private bool EnsureWorkspace()
        {
            if (string.IsNullOrWhiteSpace(_Config.WorkFile) || !File.Exists(_Config.WorkFile))
            {
                MessageBox.Show("请先加载工区文件。", "T2 谱分析", MessageBoxButton.OK, MessageBoxImage.Information);
                return false;
            }
            return true;
        }
        #endregion

        #region 分段表与输出名编辑器
        private void AddSegmentButton_Click(object sender, RoutedEventArgs e)
        {
            float top = _Config.Segments.Count > 0 ? _Config.Segments[_Config.Segments.Count - 1].BotDepth : 0f;
            _Config.Segments.Add(new T2SpectrumSegItem { TopDepth = top, BotDepth = top + 1000f });
            SegmentsDataGrid.ItemsSource = null;
            SegmentsDataGrid.ItemsSource = _Config.Segments;
        }

        private void RemoveSegmentButton_Click(object sender, RoutedEventArgs e)
        {
            T2SpectrumSegItem? sel = SegmentsDataGrid.SelectedItem as T2SpectrumSegItem;
            if (sel == null) { MessageBox.Show("请先选中要删除的分段。", "删除分段", MessageBoxButton.OK, MessageBoxImage.Information); return; }
            if (_Config.Segments.Count <= 1) { MessageBox.Show("至少保留一个分段。", "删除分段", MessageBoxButton.OK, MessageBoxImage.Information); return; }
            _Config.Segments.Remove(sel);
            SegmentsDataGrid.ItemsSource = null;
            SegmentsDataGrid.ItemsSource = _Config.Segments;
        }

        private void BuildOutputNameEditors()
        {
            OutputNamesPanel.Children.Clear();
            AddOutEditor("T2CV", () => _Config.OutT2CV, v => _Config.OutT2CV = v);
            AddOutEditor("PMT", () => _Config.OutPMT, v => _Config.OutPMT = v);
            AddOutEditor("PME", () => _Config.OutPME, v => _Config.OutPME = v);
            AddOutEditor("PMF", () => _Config.OutPMF, v => _Config.OutPMF = v);
            AddOutEditor("PMB", () => _Config.OutPMB, v => _Config.OutPMB = v);
            AddOutEditor("PMCL", () => _Config.OutPMCL, v => _Config.OutPMCL = v);
            AddOutEditor("PMCC", () => _Config.OutPMCC, v => _Config.OutPMCC = v);
            AddOutEditor("SWB", () => _Config.OutSWB, v => _Config.OutSWB = v);
            AddOutEditor("SWBF", () => _Config.OutSWBF, v => _Config.OutSWBF = v);
            AddOutEditor("T2LM", () => _Config.OutT2LM, v => _Config.OutT2LM = v);
            AddOutEditor("T2LMF", () => _Config.OutT2LMF, v => _Config.OutT2LMF = v);
            AddOutEditor("T2LMB", () => _Config.OutT2LMB, v => _Config.OutT2LMB = v);
            AddOutEditor("KSDR", () => _Config.OutKSDR, v => _Config.OutKSDR = v);
            AddOutEditor("KTIM", () => _Config.OutKTIM, v => _Config.OutKTIM = v);
            AddOutEditor("KSTC", () => _Config.OutKSTC, v => _Config.OutKSTC = v);
            AddOutEditor("PMB*", () => _Config.OutPMBPrefix, v => _Config.OutPMBPrefix = v);
            AddOutEditor("PMF*", () => _Config.OutPMFPrefix, v => _Config.OutPMFPrefix = v);
        }

        private void AddOutEditor(string label, Func<string> get, Action<string> set)
        {
            StackPanel sp = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(4, 2, 12, 2) };
            TextBlock tb = new TextBlock { Text = label, Width = 42,
                VerticalAlignment = System.Windows.VerticalAlignment.Center,
                Foreground = System.Windows.Media.Brushes.DarkSlateGray };
            TextBox box = new TextBox { Width = 84, Margin = new Thickness(2, 0, 0, 0) };
            box.Text = get();
            box.TextChanged += (s, e) => set(box.Text);
            sp.Children.Add(tb);
            sp.Children.Add(box);
            OutputNamesPanel.Children.Add(sp);
        }

        /// <summary>构建 7 个区间孔隙度截止值输入框（把 T2 谱分成 8 个 bin）。</summary>
        private void BuildBinCutoffEditors()
        {
            BinCutoffsPanel.Children.Clear();
            for (int i = 0; i < 7; i++)
            {
                TextBlock tb = new TextBlock
                {
                    Text = "截止" + (i + 1), Width = 42,
                    VerticalAlignment = System.Windows.VerticalAlignment.Center,
                    Foreground = System.Windows.Media.Brushes.DarkSlateGray
                };
                TextBox box = new TextBox { Width = 72, Margin = new Thickness(2, 0, 10, 0), Tag = i };
                BinCutoffsPanel.Children.Add(tb);
                BinCutoffsPanel.Children.Add(box);
            }
            SyncBinCutoffEditors();
        }

        /// <summary>用当前配置的 CutoffBins 刷新输入框。</summary>
        private void SyncBinCutoffEditors()
        {
            foreach (object child in BinCutoffsPanel.Children)
            {
                if (child is TextBox box && box.Tag is int idx)
                    box.Text = idx < _Config.CutoffBins.Count
                        ? _Config.CutoffBins[idx].ToString() : string.Empty;
            }
        }

        /// <summary>把 7 个输入框的当前值写回配置 CutoffBins（升序、去重、剔除无效值）。</summary>
        private void CommitBinCutoffs()
        {
            List<float> bins = new List<float>();
            foreach (object child in BinCutoffsPanel.Children)
            {
                if (child is TextBox box && box.Tag is int
                    && float.TryParse(box.Text, out float v) && v > 0)
                    bins.Add(v);
            }
            bins.Sort();
            if (bins.Count > 0) _Config.CutoffBins = bins;
        }
        #endregion

        #region 单点测试
        private void SingleTestButton_Click(object sender, RoutedEventArgs e)
        {
            if (!EnsureWorkspace()) return;
            if (!CommitInputs()) return;
            string specName = _Config.SpectrumCurve;
            if (string.IsNullOrWhiteSpace(specName))
            {
                MessageBox.Show("请选择 T2 谱曲线。", "单点测试", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            if (!float.TryParse(TestDepthTextBox.Text, out float depth))
            {
                MessageBox.Show("请输入有效的测试深度。", "单点测试", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            using MRTAOperator op = new MRTAOperator();
            if (op.OpenFile(_Config.WorkFile, Password).IsFailure)
            {
                MessageBox.Show("打开工区失败。", "单点测试", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            IWave? curve = op.ReadWave(specName);
            if (curve == null)
            {
                MessageBox.Show("读取 T2 谱失败（应为 Wave 类型）：" + specName,
                    "单点测试", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            float[] all = curve.Values ?? Array.Empty<float>();
            int noC = _Config.NoC;
            int depthCount = all.Length / noC;
            if (depthCount < 1)
            {
                MessageBox.Show("T2 谱采样点数不足。", "单点测试", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            float top = curve.TopDepth, spacing = curve.DepthSpacing > 0 ? curve.DepthSpacing : _Config.DepthSpacing;
            int idx = (int)Math.Round((depth - top) / spacing);
            if (idx < 0) idx = 0;
            if (idx >= depthCount) idx = depthCount - 1;
            float[] spectrum = new float[noC];
            Array.Copy(all, idx * noC, spectrum, 0, noC);

            float[]? cutoffCurve = null;
            if (_Config.CutoffMethod == T2CutoffMethod.InputCurve
                && !string.IsNullOrWhiteSpace(_Config.CutoffInputCurve))
                cutoffCurve = op.ReadCurveValue(_Config.CutoffInputCurve);

            // 构造单深度谱，沿用整井算法（分段按 _Config.TopDepth + idx*spacing 匹配）
            T2AnalysisPars singlePars = CloneForSingle(idx, top, spacing);
            float[] flat = new float[noC];
            Array.Copy(spectrum, flat, noC);
            T2AnalysisResult result = _Algorithm.Process(flat, 1, singlePars, cutoffCurve);
            if (!result.Success)
            {
                SingleTestResultTextBlock.Text = "单点计算失败：" + result.Message;
                return;
            }

            double actualDepth = top + idx * spacing;
            SingleTestResultTextBlock.Text = "深度 " + actualDepth.ToString("F2") + " m："
                + "T2C=" + F(result.T2CV[0]) + " ms，PMT=" + F(result.PMT[0])
                + "，PME=" + F(result.PME[0]) + "，PMF=" + F(result.PMF[0])
                + "，PMB=" + F(result.PMB[0]) + "，SWB=" + F(result.SWB[0]) + "%";
            SingleParamSummaryTextBlock.Text = "S(SDR)=" + F(result.KSDR[0])
                + "，K(TIM)=" + F(result.KTIM[0]) + "，K(STC)=" + F(result.KSTC[0])
                + "，T2LM=" + F(result.T2LM[0]) + " ms，T2LMF=" + F(result.T2LMF[0])
                + "，T2LMB=" + F(result.T2LMB[0])
                + "；输入谱曲线=" + specName + "，NoC=" + noC;
            DrawSingleSpectrum(spectrum, noC);
            ShowSingleResultValues(result, singlePars);
        }

        private T2AnalysisPars CloneForSingle(int globalIndex, float top, float spacing)
        {
            string json = T2AnalysisPro.FromParameters(_Config).Save();
            T2AnalysisPars p = T2AnalysisPro.LoadFromJson(json).Parameters;
            // 让分段解析深度 = 曲线顶深 + globalIndex*间距：以处理顶深为基准平移。
            p.TopDepth = top - globalIndex * spacing;
            p.DepthSpacing = spacing;
            return p;
        }

        private static string F(float v) { return v <= -9998 ? "-" : v.ToString("F3"); }

        /// <summary>绘制单点 T2 谱：横坐标按 T2 对数显示，纵坐标为幅度。</summary>
        private void DrawSingleSpectrum(float[] spectrum, int noC)
        {
            double t2Min = _Config.T2Min > 0 ? _Config.T2Min : 0.3;
            double t2Max = _Config.T2Max > t2Min ? _Config.T2Max : t2Min * 1000.0;

            PlotModel sm = new PlotModel { Title = "T2 Spectrum (log X)" };
            sm.Axes.Add(new LogarithmicAxis
            {
                Position = AxisPosition.Bottom,
                Title = "T2 (ms, log)",
                Minimum = t2Min,
                Maximum = t2Max,
                MajorGridlineStyle = LineStyle.Solid,
                MinorGridlineStyle = LineStyle.Dot
            });
            sm.Axes.Add(new LinearAxis { Position = AxisPosition.Left, Title = "Amplitude" });
            LineSeries s = new LineSeries { Title = "谱", Color = OxyColors.SteelBlue };
            double step = Math.Log10(t2Max / t2Min) / Math.Max(1, noC - 1);
            for (int i = 0; i < noC; i++)
            {
                double t2 = t2Min * Math.Pow(10, i * step);
                s.Points.Add(new DataPoint(t2, spectrum[i]));
            }
            sm.Series.Add(s);
            SpectrumPlotView.Model = sm;
        }

        /// <summary>右侧直接列出本次计算产生的全部输出曲线在该深度的值，不再绘制柱状图。</summary>
        private void ShowSingleResultValues(T2AnalysisResult result, T2AnalysisPars pars)
        {
            List<string> lines = new List<string>();
            foreach (KeyValuePair<string, float[]> kv in result.BuildNamedOutputs(pars))
            {
                if (kv.Value == null || kv.Value.Length == 0) continue;
                lines.Add(kv.Key + " = " + F(kv.Value[0]));
            }
            SingleResultValuesTextBlock.Text = lines.Count > 0
                ? string.Join(Environment.NewLine, lines)
                : "本次计算没有可显示的输出曲线。";
        }
        #endregion

        #region 整井计算
        private async void ExecuteButton_Click(object sender, RoutedEventArgs e)
        {
            if (!EnsureWorkspace()) return;
            if (!CommitInputs()) return;
            string specName = _Config.SpectrumCurve;
            if (string.IsNullOrWhiteSpace(specName))
            {
                MessageBox.Show("请选择 T2 谱曲线。", "整井计算", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            string configJson = T2AnalysisPro.FromParameters(_Config).Save();
            ExecuteButton.IsEnabled = false;
            ProgressProgressBar.Visibility = Visibility.Visible;
            ProgressTextBlock.Text = "正在读取 T2 谱并计算…";
            try
            {
                Progress<ProgressInfo> progress = new Progress<ProgressInfo>(p =>
                {
                    ProgressTextBlock.Text = p.Text;
                    ProgressProgressBar.Value = p.Done;
                    ProgressProgressBar.Maximum = Math.Max(1, p.Total);
                });
                BatchOutcome outcome = await Task.Run(() => RunBatch(configJson, progress));
                if (!outcome.Success)
                {
                    MessageBox.Show(outcome.Message, "整井计算", MessageBoxButton.OK, MessageBoxImage.Warning);
                    ProgressTextBlock.Text = outcome.Message;
                    return;
                }
                using (MRTAOperator op = new MRTAOperator())
                {
                    if (!op.OpenFile(_Config.WorkFile, Password).IsFailure) RefreshCurveParamViews(op);
                }
                string summary = "整井计算完成：" + outcome.Message
                    + "\n输出曲线：\n  " + string.Join("\n  ", outcome.OutputNames);
                StatusTextBlock.Text = summary.Replace("\n", " ");
                BottomStatusTextBlock.Text = "工区：" + _Config.WorkFile + "（已刷新曲线/参数列表）";
                MessageBox.Show(summary, "整井计算", MessageBoxButton.OK, MessageBoxImage.Information);
                ProgressTextBlock.Text = "计算完成。";
            }
            catch (Exception ex)
            {
                MessageBox.Show("整井计算异常：" + ex.Message, "整井计算", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                ExecuteButton.IsEnabled = true;
                ProgressProgressBar.Visibility = Visibility.Collapsed;
            }
        }

        private sealed class BatchOutcome
        {
            public bool Success;
            public string Message = string.Empty;
            public List<string> OutputNames = new List<string>();
        }

        private sealed class ProgressInfo
        {
            public int Done;
            public int Total;
            public string Text = string.Empty;
        }

        private BatchOutcome RunBatch(string configJson, IProgress<ProgressInfo> progress)
        {
            BatchOutcome outcome = new BatchOutcome();
            T2AnalysisPars pars = T2AnalysisPro.LoadFromJson(configJson).Parameters;
            using MRTAOperator op = new MRTAOperator();
            if (op.OpenFile(_Config.WorkFile, Password).IsFailure)
            {
                outcome.Message = "打开工区失败。";
                return outcome;
            }
            IWave? curve = op.ReadWave(pars.SpectrumCurve);
            float[] all = curve?.Values ?? Array.Empty<float>();
            if (curve == null || all.Length == 0)
            {
                outcome.Message = "读取 T2 谱失败（应为 Wave 类型）：" + pars.SpectrumCurve;
                return outcome;
            }
            int noC = pars.NoC;
            int depthCount = all.Length / noC;
            if (depthCount < 1)
            {
                outcome.Message = "T2 谱采样点数不足。";
                return outcome;
            }
            // 让分段解析深度与曲线真实深度对齐：以曲线顶深为基准，间距取曲线间距。
            pars.TopDepth = curve.TopDepth;
            pars.DepthSpacing = curve.DepthSpacing > 0 ? curve.DepthSpacing : pars.DepthSpacing;
            pars.BottomDepth = curve.BottomDepth;

            float[]? cutoffCurve = null;
            if (pars.CutoffMethod == T2CutoffMethod.InputCurve
                && !string.IsNullOrWhiteSpace(pars.CutoffInputCurve))
                cutoffCurve = op.ReadCurveValue(pars.CutoffInputCurve);

            progress.Report(new ProgressInfo { Done = 0, Total = depthCount, Text = "计算 " + depthCount + " 个深度点…" });
            T2AnalysisResult result = _Algorithm.Process(all, depthCount, pars, cutoffCurve);
            if (!result.Success)
            {
                outcome.Message = result.Message;
                return outcome;
            }
            progress.Report(new ProgressInfo { Done = depthCount, Total = depthCount, Text = "写入曲线…" });

            List<string> errors = new List<string>();
            foreach (KeyValuePair<string, float[]> outCurve in result.BuildNamedOutputs(pars))
            {
                LoggingDataOperationResult wr = op.WriteCurveValue(outCurve.Key, "", outCurve.Value,
                    curve.TopDepth, curve.BottomDepth);
                if (wr.IsFailure) errors.Add(outCurve.Key + "：" + wr.ErrorMessage);
                else outcome.OutputNames.Add(outCurve.Key);
            }
            LoggingDataOperationResult fr = op.WriteFlow(FlowName, configJson);
            if (fr.IsFailure) errors.Add("配置流：" + fr.ErrorMessage);
            if (errors.Count > 0)
            {
                outcome.Message = "部分写入失败：" + string.Join("；", errors);
                return outcome;
            }
            outcome.Success = true;
            outcome.Message = result.Message;
            return outcome;
        }
        #endregion

        #region 输入提交与杂项
        /// <summary>把界面上非绑定控件（下拉框、输出名）提交回配置。</summary>
        private bool CommitInputs()
        {
            if (_Ready && CutoffMethodComboBox.SelectedIndex >= 0)
                _Config.CutoffMethod = (T2CutoffMethod)CutoffMethodComboBox.SelectedIndex;
            if (_Ready && HydrogenComboBox.SelectedIndex >= 0)
                _Config.HydrogenCorrection = (HydrogenCorrectionMode)HydrogenComboBox.SelectedIndex;
            if (_Ready && PermPorComboBox.SelectedIndex >= 0)
                _Config.PermeabilityPorosity = (PermeabilityPorosityMode)PermPorComboBox.SelectedIndex;
            if (SpectrumCurveComboBox.SelectedItem is string s) _Config.SpectrumCurve = s;
            if (CutoffCurveComboBox.SelectedItem is string c) _Config.CutoffInputCurve = c;
            CommitBinCutoffs();
            SegmentsDataGrid.CommitEdit(DataGridEditingUnit.Row, true);
            return true;
        }

        private void ResetButton_Click(object sender, RoutedEventArgs e)
        {
            string? workFile = _Config.WorkFile;
            _Config = T2AnalysisParsFactory.CreateDefault();
            _Config.WorkFile = workFile ?? string.Empty;
            DataContext = _Config;
            SegmentsDataGrid.ItemsSource = null;
            SegmentsDataGrid.ItemsSource = _Config.Segments;
            SyncComboFromConfig();
            BuildOutputNameEditors();
            BuildBinCutoffEditors();
            ApplyUpstreamGrid();
            FillCurveCombos();
            SetDefaultTestDepth(_Config.SpectrumCurve);
            SpectrumPlotView.Model = new PlotModel();
            SingleResultValuesTextBlock.Text = "尚未计算。";
            SingleTestResultTextBlock.Text = "尚未测试。";
            SingleParamSummaryTextBlock.Text = "";
            StatusTextBlock.Text = "已恢复默认参数。";
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
        #endregion
    }
}
