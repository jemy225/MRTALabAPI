using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Microsoft.Win32;
using Mrta.BaseAL.Common.Inversion;
using Mrta.BaseIO.Base;
using Mrta.BaseIO.Format_MRTA;
using Mrta.BasePar.Echo;
using Mrta.BasePar.Inversion;
using Mrta.BasePar.Log;
using Mrta.BasePar.Log.SLB;
using Mrta.NMRStudio.ApplyModules.SLB;
using MessageBox = System.Windows.MessageBox;
using OxyPlot;
using OxyPlot.Axes;
using OxyPlot.Series;

namespace Mrta.NMRStudio.ApplyModules.LogCommon
{
    /// <summary>
    /// MRT&A Lab 磁共振技术与应用实验室
    /// 核磁测井一维 T2 谱反演窗口：按编组复选框选择输入回波，支持单点测试与多组整井反演。
    /// </summary>
    /// <remarks>
    /// 2026-12-13 新建并多次修订：输入回波限定 ECHOA/B/C/D/P/F 六个复选框（ECHOA 必选，
    /// 不存在者禁用），TE/TW/NoE 从上游 SLB_EchoPro 配置流读取并标注；输出名基 DIST / FECHO 只读；
    /// 平滑因子用高/中/低下拉；单点测试显示 SNR、平滑 T2 谱与同步参数摘要。
    /// 配置以 T2InversionPro 模块参数类经 string stream 存入 MRTA Flow，供下游 T2 谱参数计算模块读取。
    /// </remarks>
    public partial class T2InversionWindow : Window
    {
        private const string Password = "mrtalab2020";
        /// <summary>本模块配置 Flow 名（string stream）：统一由 T2InversionPro 模块参数类定义。</summary>
        public const string FlowName = T2InversionPro.FlowName;

        private static readonly string[] EchoRoleNames =
        {
            "ECHOA", "ECHOB", "ECHOC", "ECHOD", "ECHOP", "ECHOF"
        };
        /// <summary>平滑因子档位与 UserPars.SNRSelectNo 的七级一致（0..6），Alfa 由 SNRSelectNo setter 联动。</summary>
        private static readonly string[] AlfaLevelNames =
        {
            "Very Very High", "Very High", "High", "Normal", "Low", "Very Low", "Very Very Low"
        };

        private sealed class EchoMeta
        {
            public float Te = -9999f;
            public float Tw = -9999f;
            public int NoE;
        }

        private UserPars_NMR1D_Invresion_log _Config = new UserPars_NMR1D_Invresion_log();
        private readonly IInversionSolver1D _Solver = new FastSpectSolver1D();
        private readonly Dictionary<string, LoggingDataType> _WaveCandidates =
            new Dictionary<string, LoggingDataType>(StringComparer.OrdinalIgnoreCase);
        private readonly Dictionary<string, bool> _EchoAvailability =
            new Dictionary<string, bool>(StringComparer.OrdinalIgnoreCase);
        private readonly Dictionary<string, EchoMeta> _EchoMeta =
            new Dictionary<string, EchoMeta>(StringComparer.OrdinalIgnoreCase);
        private bool _GroupComboReady;
        private bool _Ready;

        public T2InversionWindow()
        {
            InitializeComponent();
            DataContext = _Config;
            CurveParamView.ValueReader = ReadWorkspaceCurveValue;
            BottomStatusTextBlock.Text = "尚未加载工区。";
            _Ready = true;
            SetAlfaLevelFromConfig();
            RefreshParamSummary();
        }

        #region 工区、回波元数据与配置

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

        /// <summary>校验并加载工区。公开供入口或测试注入路径调用。</summary>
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
                string? parseFlow = op.ReadFlow("SLB_DlisParse");
                if (string.IsNullOrWhiteSpace(parseFlow))
                {
                    MessageBox.Show("该文件不是正常的测井工区（缺少 SLB_DlisParse 流），未做任何操作。",
                        "加载工区", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return false;
                }

                _Config = DeserializeConfig(op.ReadFlow(FlowName));
                _Config.WorkFile = path;
                RefreshCurveParamViews(op);
                LoadEchoMeta(op);

                if (!_EchoAvailability.TryGetValue("ECHOA", out bool hasA) || !hasA)
                {
                    MessageBox.Show("工区缺少 ECHOA 标准组，反演至少需要 A 组；请先完成回波预处理编组。",
                        "加载工区", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return false;
                }

                List<string> saved = (_Config.WaveNames ?? new List<string>())
                    .Where(n => _EchoAvailability.TryGetValue(n, out bool ok) && ok)
                    .ToList();
                if (saved.Count == 0 && !string.IsNullOrWhiteSpace(_Config.WaveName)
                    && _EchoAvailability.TryGetValue(_Config.WaveName, out bool oldOk) && oldOk)
                {
                    saved.Add(_Config.WaveName);
                }
                if (saved.Count == 0) saved = EchoRoleNames.Where(ValidEcho).ToList();
                if (!saved.Contains("ECHOA", StringComparer.OrdinalIgnoreCase)) saved.Insert(0, "ECHOA");
                _Config.WaveNames = saved;
                _Config.WaveName = saved[0];

                DataContext = _Config;
                SyncEchoCheckBoxes(saved);
                RefreshTestGroupComboBox();
                SetAlfaLevelFromConfig();
                RefreshParamSummary();

                StatusTextBlock.Text = "工区已加载：曲线 " + CurveParamView.Curves.Count
                    + " 条 / 参数 " + CurveParamView.Parameters.Count + " 个；已选回波 "
                    + saved.Count + " 组。";
                BottomStatusTextBlock.Text = "工区：" + path;
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("加载工区异常：" + ex.Message, "加载工区", MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }
        }

        private static UserPars_NMR1D_Invresion_log DeserializeConfig(string? json)
        {
            try
            {
                // Flow 内容为 T2InversionPro 模块配置；LoadFromJson 内部兼容旧格式（直接存算法参数）。
                return T2InversionPro.LoadFromJson(json ?? string.Empty).Parameters;
            }
            catch (Exception)
            {
                return new UserPars_NMR1D_Invresion_log();
            }
        }

        private bool EnsureWorkspace()
        {
            if (string.IsNullOrWhiteSpace(_Config.WorkFile) || !File.Exists(_Config.WorkFile))
            {
                MessageBox.Show("请先加载工区。", "一维 T2 反演", MessageBoxButton.OK, MessageBoxImage.Information);
                return false;
            }
            return true;
        }

        /// <summary>从上游 SLB_EchoPro 配置流读取各组 TE/TW/NoE，并标记哪些编组回波实际存在。</summary>
        private void LoadEchoMeta(MRTAOperator op)
        {
            _EchoAvailability.Clear();
            _EchoMeta.Clear();
            SLB_EchoPro? echoCfg = null;
            string? json = op.ReadFlow(SLB_EchoPro.FlowName);
            if (!string.IsNullOrWhiteSpace(json))
            {
                try { echoCfg = SLB_EchoPro.LoadFromJson(json); }
                catch (Exception) { echoCfg = null; }
            }
            Dictionary<EchoRole, EchoGroupInfo> byRole = new Dictionary<EchoRole, EchoGroupInfo>();
            if (echoCfg != null)
            {
                foreach (EchoGroupInfo g in echoCfg.EchoAcquisition.Groups)
                {
                    if (g.Role != EchoRole.None && !byRole.ContainsKey(g.Role)) byRole[g.Role] = g;
                }
            }

            // 各组 TE/TW/NoE 直接来自回波生成时写入的 SLB_EchoPro 配置流（按 UI 定稿的编组角色）。
            // 工区加载已强制要求 ECHOA 波形存在，回波生成必然同时写出该流，无需再解析 NWT 等原始采集参数。
            foreach (string name in EchoRoleNames)
            {
                _EchoAvailability[name] = _WaveCandidates.ContainsKey(name);
                EchoMeta meta = new EchoMeta();
                EchoRole role = RoleOf(name);
                if (byRole.TryGetValue(role, out EchoGroupInfo? g))
                {
                    meta.Te = g.Te;
                    meta.Tw = g.Tw;
                    meta.NoE = g.NoE;
                }

                if (role == EchoRole.F)
                {
                    // F=A−B：TE 取 A、TW=A−B、NoE 取较小者（F 无独立物理组，由 A/B 派生）。
                    EchoMeta a = byRole.TryGetValue(EchoRole.A, out EchoGroupInfo? ga)
                        ? new EchoMeta { Te = ga.Te, Tw = ga.Tw, NoE = ga.NoE } : new EchoMeta();
                    EchoMeta b = byRole.TryGetValue(EchoRole.B, out EchoGroupInfo? gb)
                        ? new EchoMeta { Te = gb.Te, Tw = gb.Tw, NoE = gb.NoE } : new EchoMeta();
                    if (a.Te > -9000f || b.Te > -9000f)
                    {
                        meta.Te = a.Te > -9000f ? a.Te : b.Te;
                        meta.Tw = a.Tw > -9000f && b.Tw > -9000f ? a.Tw - b.Tw : -9999f;
                        meta.NoE = Math.Min(a.NoE, b.NoE);
                    }
                }
                _EchoMeta[name] = meta;
            }
            UpdateEchoGroupMeta();
        }

        private static EchoRole RoleOf(string name)
        {
            switch (name)
            {
                case "ECHOA": return EchoRole.A;
                case "ECHOB": return EchoRole.B;
                case "ECHOC": return EchoRole.C;
                case "ECHOD": return EchoRole.D;
                case "ECHOP": return EchoRole.P;
                case "ECHOF": return EchoRole.F;
                default: return EchoRole.None;
            }
        }

        private static string FormatValue(float value)
        {
            return value > -9000f ? value.ToString("F3") : "—";
        }

        private void UpdateEchoGroupMeta()
        {
            List<string> parts = new List<string>();
            foreach (string name in EchoRoleNames)
            {
                if (!ValidEcho(name)) continue;
                EchoMeta m = _EchoMeta[name];
                parts.Add(name + "：TE=" + FormatValue(m.Te) + " ms，TW=" + FormatValue(m.Tw)
                    + " ms，NoE=" + (m.NoE > 0 ? m.NoE.ToString() : "—"));
            }
            EchoGroupMetaTextBlock.Text = parts.Count == 0
                ? "未发现可用的编组回波。"
                : "采集信息（来自回波预处理配置）：" + string.Join("；", parts);
        }

        /// <summary>填充公共「曲线与参数」视图，并记录可选 Wave 曲线。</summary>
        private void RefreshCurveParamViews(MRTAOperator op)
        {
            CurveParamView.Curves.Clear();
            CurveParamView.ParameterValues.Clear();
            CurveParamView.Parameters.Clear();
            _WaveCandidates.Clear();

            foreach (KeyValuePair<string, LoggingDataType> pair in op.GetAllCurvesInfo())
            {
                ICurve? curve = pair.Value switch
                {
                    LoggingDataType.Wave => op.ReadWave(pair.Key),
                    LoggingDataType.Array => op.ReadArray(pair.Key),
                    _ => op.ReadCurve(pair.Key)
                };
                if (curve == null) continue;
                int timeCount = curve is IWave wave ? wave.TimeSampleCount : 1;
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

        /// <summary>公共曲线表双击看图时，从当前 MRTA 工区读取采样值。</summary>
        private float[]? ReadWorkspaceCurveValue(string name, LoggingDataType dataType)
        {
            if (!EnsureWorkspace()) return null;
            using MRTAOperator op = new MRTAOperator();
            LoggingDataOperationResult opened = op.OpenFile(_Config.WorkFile, Password);
            if (opened.IsFailure)
            {
                MessageBox.Show("打开工区失败：" + opened.ErrorMessage, "查看曲线",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return null;
            }
            return dataType switch
            {
                LoggingDataType.Wave => op.ReadWaveValue(name),
                LoggingDataType.Array => op.ReadArrayValue(name),
                _ => op.ReadCurveValue(name)
            };
        }

        #endregion

        #region 输入回波复选框与参数摘要

        private CheckBox CheckBoxOf(string name)
        {
            switch (name)
            {
                case "ECHOA": return ECHOACheckBox;
                case "ECHOB": return ECHOBCheckBox;
                case "ECHOC": return ECHOCCheckBox;
                case "ECHOD": return ECHODCheckBox;
                case "ECHOP": return ECHOPCheckBox;
                default: return ECHOFCheckBox;
            }
        }

        private bool ValidEcho(string name)
        {
            return _EchoAvailability.TryGetValue(name, out bool ok) && ok;
        }

        private void SyncEchoCheckBoxes(List<string>? selected)
        {
            foreach (string name in EchoRoleNames)
            {
                CheckBox cb = CheckBoxOf(name);
                cb.IsEnabled = ValidEcho(name);
                cb.IsChecked = cb.IsEnabled && (selected == null
                    || selected.Contains(name, StringComparer.OrdinalIgnoreCase));
            }
            if (ValidEcho("ECHOA")) ECHOACheckBox.IsChecked = true;
            CommitWaveSelection();
        }

        private void EchoGroupCheckBox_Click(object sender, RoutedEventArgs e)
        {
            if (sender == ECHOACheckBox && ECHOACheckBox.IsEnabled && ECHOACheckBox.IsChecked != true)
            {
                ECHOACheckBox.IsChecked = true;
                MessageBox.Show("ECHOA 是标准组，必须选择。", "输入回波编组",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            CommitWaveSelection();
        }

        private void CommitWaveSelection()
        {
            List<string> selected = EchoRoleNames.Where(n => CheckBoxOf(n).IsChecked == true).ToList();
            if (ValidEcho("ECHOA") && !selected.Contains("ECHOA", StringComparer.OrdinalIgnoreCase))
            {
                selected.Insert(0, "ECHOA");
                ECHOACheckBox.IsChecked = true;
            }
            _Config.WaveNames = selected;
            _Config.WaveName = selected.Count > 0 ? selected[0] : string.Empty;
            WaveSelectionTextBlock.Text = selected.Count == 0
                ? "未选择回波编组。"
                : "已选 " + selected.Count + " 组：" + string.Join("、", selected) + "（ECHOA 必选）。";
            RefreshTestGroupComboBox();
            RefreshParamSummary();
        }

        private void RefreshTestGroupComboBox()
        {
            _GroupComboReady = false;
            string? old = TestGroupComboBox.SelectedItem as string;
            TestGroupComboBox.Items.Clear();
            List<string> available = EchoRoleNames.Where(ValidEcho).ToList();
            foreach (string name in available) TestGroupComboBox.Items.Add(name);
            if (old != null && available.Contains(old, StringComparer.OrdinalIgnoreCase))
                TestGroupComboBox.SelectedItem = old;
            else if (available.Count > 0)
                TestGroupComboBox.SelectedIndex = 0;
            _GroupComboReady = true;
        }

        private void TestGroupComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (!_GroupComboReady) return;
            if (!string.IsNullOrWhiteSpace(TestDepthTextBox.Text)) ShowEchoAtDepth();
        }

        /// <summary>把配置中的 SNRSelectNo（七级，0..6）同步到两个界面的下拉框。</summary>
        private void SetAlfaLevelFromConfig()
        {
            int idx = _Config.SNRSelectNo;
            if (idx < 0) idx = 0;
            if (idx >= AlfaLevelNames.Length) idx = AlfaLevelNames.Length - 1;
            _LevelSyncReady = false;
            AlfaLevelComboBox.SelectedIndex = idx;
            TestAlfaLevelComboBox.SelectedIndex = idx;
            _LevelSyncReady = true;
        }

        private bool _LevelSyncReady = true;

        private void AlfaLevelComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // XAML 初始化阶段设置 SelectedIndex 就会触发本事件，此时另一处的下拉框尚未创建，
            // 且 _Config / 其它控件可能还未就绪；必须等构造函数末尾 _Ready=true 后才处理。
            if (!_Ready || !_LevelSyncReady) return;
            ComboBox? source = sender as ComboBox;
            if (source == null || source.SelectedIndex < 0 || source.SelectedIndex >= AlfaLevelNames.Length) return;
            int idx = source.SelectedIndex;
            // 设置 SNRSelectNo（其 setter 会按七级档位联动 Alfa）
            _Config.SNRSelectNo = idx;
            // 同步另一个下拉框，避免两个界面显示不一致（初始化未完成时为 null，判空跳过）
            _LevelSyncReady = false;
            if (AlfaLevelComboBox != null && !ReferenceEquals(source, AlfaLevelComboBox))
                AlfaLevelComboBox.SelectedIndex = idx;
            if (TestAlfaLevelComboBox != null && !ReferenceEquals(source, TestAlfaLevelComboBox))
                TestAlfaLevelComboBox.SelectedIndex = idx;
            _LevelSyncReady = true;
            RefreshParamSummary();
        }

        private void GridParamTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            RefreshParamSummary();
        }

        private void BoundaryConstraintCheckBox_Click(object sender, RoutedEventArgs e)
        {
            RefreshParamSummary();
        }

        private void MainTabControl_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            RefreshParamSummary();
        }

        /// <summary>单点测试页下方显示当前实际参与计算的参数，随设置页变化同步刷新。</summary>
        private void RefreshParamSummary()
        {
            if (!_Ready || SinglePointParamsTextBlock == null) return;
            int idx = AlfaLevelComboBox.SelectedIndex >= 0 ? AlfaLevelComboBox.SelectedIndex : 1;
            string selected = string.Join("、", EchoRoleNames.Where(n => CheckBoxOf(n).IsChecked == true));
            string metaA = _EchoMeta.TryGetValue("ECHOA", out EchoMeta? m)
                ? "；ECHOA TE=" + FormatValue(m.Te) + " ms / TW=" + FormatValue(m.Tw) + " ms"
                : string.Empty;
            SinglePointParamsTextBlock.Text = string.Format(
                "布点：{0}–{1}–{2}；平滑因子：{3}（Alfa={4:0.###}）；边界约束：{5}；起始回波：{6}；输入回波：{7}{8}。",
                _Config.XMin, _Config.XMax, _Config.XNoCount, AlfaLevelNames[idx], _Config.Alfa,
                _Config.IsBoundaryConstraint ? "开启" : "关闭", _Config.StartEchoNo_ALL,
                string.IsNullOrEmpty(selected) ? "未选择" : selected, metaA);
        }

        private static string SuffixOf(string waveName, int index)
        {
            if (waveName.StartsWith("ECHO", StringComparison.OrdinalIgnoreCase) && waveName.Length > 4)
                return waveName.Substring(4);
            return (index + 1).ToString("00");
        }

        private static string OutputName(string baseName, string waveName, int index, string fallback)
        {
            string b = string.IsNullOrWhiteSpace(baseName) ? fallback : baseName.Trim();
            return b + SuffixOf(waveName, index);
        }

        private float GetTe(string groupName)
        {
            if (_EchoMeta.TryGetValue(groupName, out EchoMeta? m) && m.Te > -9000f) return m.Te;
            return 0.2f;
        }

        #endregion

        #region 单点测试

        private void TestDepthTextBox_LostFocus(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(TestDepthTextBox.Text)) ShowEchoAtDepth();
        }

        private void TestDepthTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                ShowEchoAtDepth();
                e.Handled = true;
            }
        }

        private void ShowEchoButton_Click(object sender, RoutedEventArgs e)
        {
            ShowEchoAtDepth();
        }

        private static int ResolveDepthIndex(string text, IWave wave)
        {
            int last = Math.Max(0, wave.DepthSampleCount - 1);
            if (!float.TryParse(text, out float depth) || wave.DepthSpacing <= 0) return 0;
            int idx = (int)Math.Round((depth - wave.TopDepth) / wave.DepthSpacing, MidpointRounding.AwayFromZero);
            return Math.Max(0, Math.Min(last, idx));
        }

        private static float[] ExtractEchoAmp(IWave wave, int depthIndex)
        {
            int noE = wave.TimeSampleCount;
            float[] values = wave.Values ?? Array.Empty<float>();
            if (noE < 3 || values.Length < (depthIndex + 1) * noE) return Array.Empty<float>();
            float[] amp = new float[noE];
            Array.Copy(values, depthIndex * noE, amp, 0, noE);
            return amp;
        }

        private void ShowEchoAtDepth()
        {
            if (!EnsureWorkspace()) return;
            string? group = TestGroupComboBox.SelectedItem as string ?? EchoRoleNames.FirstOrDefault(ValidEcho);
            if (string.IsNullOrWhiteSpace(group))
            {
                MessageBox.Show("工区中没有可用的编组回波。", "单点测试",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            try
            {
                using MRTAOperator op = new MRTAOperator();
                LoggingDataOperationResult opened = op.OpenFile(_Config.WorkFile, Password);
                if (opened.IsFailure)
                {
                    MessageBox.Show("打开工区失败：" + opened.ErrorMessage, "单点测试",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
                IWave? wave = op.ReadWave(group);
                if (wave == null || wave.TimeSampleCount < 3 || wave.DepthSampleCount < 1)
                {
                    MessageBox.Show("回波波形不可查看：点数不足或曲线不存在。", "单点测试",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                int idx = ResolveDepthIndex(TestDepthTextBox.Text, wave);
                float depth = wave.TopDepth + idx * wave.DepthSpacing;
                float[] amp = ExtractEchoAmp(wave, idx);
                if (amp.Length == 0)
                {
                    MessageBox.Show("该深度点的回波采样不足。", "单点测试",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                TestDepthTextBox.Text = depth.ToString("F3");
                float te = GetTe(group);
                float snr = EchoSnrCalculator.EstimateSnr(amp);
                PlotEchoFit(amp, Array.Empty<float>(), te);
                SpectrumPlotView.Model = new PlotModel();
                SinglePointResultTextBlock.Text = string.Format(
                    "已显示 {0} 深度 {1:F3} m（点号 {2}）的原始回波；回波信噪比 SNR={3:F1}；点击「单点反演测试」查看拟合回波与 T2 谱。",
                    group, depth, idx, snr);
                BottomStatusTextBlock.Text = "单点回波：" + group + " @" + depth.ToString("F3") + " m";
                RefreshParamSummary();
            }
            catch (Exception ex)
            {
                MessageBox.Show("显示回波异常：" + ex.Message, "单点测试", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void SinglePointTestButton_Click(object sender, RoutedEventArgs e)
        {
            if (!EnsureWorkspace()) return;
            string? group = TestGroupComboBox.SelectedItem as string ?? EchoRoleNames.FirstOrDefault(ValidEcho);
            if (string.IsNullOrWhiteSpace(group))
            {
                MessageBox.Show("工区中没有可用的编组回波。", "单点测试",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            try
            {
                using MRTAOperator op = new MRTAOperator();
                LoggingDataOperationResult opened = op.OpenFile(_Config.WorkFile, Password);
                if (opened.IsFailure)
                {
                    MessageBox.Show("打开工区失败：" + opened.ErrorMessage, "单点测试",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
                IWave? wave = op.ReadWave(group);
                if (wave == null || wave.TimeSampleCount < 3 || wave.DepthSampleCount < 1)
                {
                    MessageBox.Show("回波波形不可反演：点数不足或曲线不存在。", "单点测试",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                int idx = ResolveDepthIndex(TestDepthTextBox.Text, wave);
                float depth = wave.TopDepth + idx * wave.DepthSpacing;
                float[] echoAmp = ExtractEchoAmp(wave, idx);
                if (echoAmp.Length == 0)
                {
                    MessageBox.Show("该深度点的回波采样不足。", "单点测试", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                TestDepthTextBox.Text = depth.ToString("F3");

                float te = GetTe(group);
                float snr = EchoSnrCalculator.EstimateSnr(echoAmp);
                EchoCPMG echo = new EchoCPMG
                {
                    Name = group + "@" + depth.ToString("F3"),
                    TE = te,
                    NoE = echoAmp.Length,
                    EchoAmp = echoAmp,
                    Depth = depth
                };
                bool success = _Solver.Solve(echo, _Config);
                if (!success)
                {
                    SinglePointResultTextBlock.Text = "反演失败：" + _Config.Message + "；回波 SNR=" + snr.ToString("F1") + "。";
                    PlotEchoFit(echoAmp, Array.Empty<float>(), te);
                    SpectrumPlotView.Model = new PlotModel();
                    return;
                }

                double[] xAmp = _Config.XAmpResult;
                double[] xScale = _Config.XScaleResult;
                int peak = 0;
                for (int i = 1; i < xAmp.Length; i++)
                    if (xAmp[i] > xAmp[peak]) peak = i;
                float peakT2 = peak < xScale.Length ? (float)xScale[peak] : -9999f;
                SinglePointResultTextBlock.Text = string.Format(
                    "{0}：深度 {1:F3} m（点号 {2}）；{3}；谱峰 T2 = {4:F3} ms；CHI = {5:F4}；回波 SNR = {6:F1}。",
                    group, depth, idx, _Config.Message, peakT2, _Config.CHI, snr);

                PlotEchoFit(echoAmp, echo.EchoFit, te);
                PlotSpectrum(xScale, xAmp);
                BottomStatusTextBlock.Text = "单点测试完成：" + group + " @" + depth.ToString("F3") + " m";
                RefreshParamSummary();
            }
            catch (Exception ex)
            {
                MessageBox.Show("单点测试异常：" + ex.Message, "单点测试", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        #endregion

        #region 多组整井反演

        private sealed class ProgressInfo
        {
            public int Done;
            public int Total;
            public string Text = string.Empty;
        }

        private sealed class BatchResult
        {
            public bool Success;
            public string Message = string.Empty;
            public int GroupCount;
            public int DepthCount;
            public int OkCount;
            public List<string> OutputNames = new List<string>();
        }

        private async void ExecuteButton_Click(object sender, RoutedEventArgs e)
        {
            if (!EnsureWorkspace()) return;
            CommitWaveSelection();
            List<string> groups = GetSelectedWaveNames();
            if (groups.Count == 0)
            {
                MessageBox.Show("请至少选择一个回波编组（ECHOA 必选）。", "多组整井反演",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            // 以模块参数类封装用户配置写 Flow，供下游 T2 谱参数计算模块读取。
            string configJson = T2InversionPro.FromParameters(_Config).Save();
            Dictionary<string, float> teMap = groups.ToDictionary(g => g, GetTe);
            ProgressProgressBar.Visibility = Visibility.Visible;
            ProgressProgressBar.Minimum = 0;
            ProgressProgressBar.Maximum = Math.Max(1, groups.Count);
            ProgressProgressBar.Value = 0;
            ProgressTextBlock.Text = "准备反演 " + groups.Count + " 组回波…";
            ExecuteButton.IsEnabled = false;
            try
            {
                Progress<ProgressInfo> progress = new Progress<ProgressInfo>(p =>
                {
                    ProgressProgressBar.Maximum = Math.Max(1, p.Total);
                    ProgressProgressBar.Value = p.Done;
                    ProgressTextBlock.Text = p.Text;
                });
                BatchResult outcome = await Task.Run(() => RunBatch(groups, teMap, configJson, progress));
                ProgressProgressBar.Value = ProgressProgressBar.Maximum;
                if (!outcome.Success)
                {
                    MessageBox.Show(outcome.Message, "多组整井反演", MessageBoxButton.OK, MessageBoxImage.Warning);
                    ProgressTextBlock.Text = outcome.Message;
                    return;
                }

                using (MRTAOperator op = new MRTAOperator())
                {
                    if (!op.OpenFile(_Config.WorkFile, Password).IsFailure) RefreshCurveParamViews(op);
                }
                string summary = "多组整井反演完成：成功 " + outcome.OkCount + "/" + outcome.DepthCount
                    + " 个深度点 × " + outcome.GroupCount + " 组。\n输出曲线：\n  "
                    + string.Join("\n  ", outcome.OutputNames);
                StatusTextBlock.Text = summary.Replace("\n", " ");
                BottomStatusTextBlock.Text = "工区：" + _Config.WorkFile + "（已刷新曲线/参数列表）";
                MessageBox.Show(summary, "多组整井反演", MessageBoxButton.OK, MessageBoxImage.Information);
                ProgressTextBlock.Text = "反演完成。";
            }
            catch (Exception ex)
            {
                MessageBox.Show("多组整井反演异常：" + ex.Message, "多组整井反演",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                ExecuteButton.IsEnabled = true;
                ProgressProgressBar.Visibility = Visibility.Collapsed;
            }
        }

        private List<string> GetSelectedWaveNames()
        {
            return EchoRoleNames.Where(n => CheckBoxOf(n).IsChecked == true && ValidEcho(n)).ToList();
        }

        private BatchResult RunBatch(List<string> groups, Dictionary<string, float> teMap,
            string configJson, IProgress<ProgressInfo> progress)
        {
            BatchResult result = new BatchResult();
            UserPars_NMR1D_Invresion_log pars = DeserializeConfig(configJson);
            if (string.IsNullOrWhiteSpace(_Config.WorkFile) || !File.Exists(_Config.WorkFile))
            {
                result.Message = "工区文件不存在。";
                return result;
            }
            using MRTAOperator op = new MRTAOperator();
            LoggingDataOperationResult opened = op.OpenFile(_Config.WorkFile, Password);
            if (opened.IsFailure)
            {
                result.Message = "打开工区失败：" + opened.ErrorMessage;
                return result;
            }

            List<(string Name, IWave Wave)> waves = new List<(string, IWave)>();
            foreach (string name in groups)
            {
                IWave? w = op.ReadWave(name);
                if (w != null && w.TimeSampleCount >= 3 && w.DepthSampleCount >= 1) waves.Add((name, w));
            }
            if (waves.Count == 0)
            {
                result.Message = "所选回波组均不存在或点数不足。";
                return result;
            }

            int noC = pars.XNoCount > 1 ? pars.XNoCount : 30;
            int total = waves.Sum(entry => entry.Wave.DepthSampleCount);
            int done = 0, okCount = 0;
            List<(string Name, float[] Values, int Slice, float Top, float Bottom)> outputs =
                new List<(string, float[], int, float, float)>();
            string distBase = string.IsNullOrWhiteSpace(pars.DistName) ? "DIST" : pars.DistName.Trim();
            string fitBase = string.IsNullOrWhiteSpace(pars.FitName) ? "FECHO" : pars.FitName.Trim();

            for (int g = 0; g < waves.Count; g++)
            {
                string groupName = waves[g].Name;
                IWave wave = waves[g].Wave;
                float te = teMap.TryGetValue(groupName, out float v) && v > 0 ? v : 0.2f;
                int noE = wave.TimeSampleCount;
                int depthCount = wave.DepthSampleCount;
                float[] values = wave.Values ?? Array.Empty<float>();
                float[] distValues = new float[depthCount * noC];
                float[] fitValues = new float[depthCount * noE];
                for (int i = 0; i < distValues.Length; i++) distValues[i] = -9999f;
                for (int i = 0; i < fitValues.Length; i++) fitValues[i] = -9999f;

                for (int d = 0; d < depthCount; d++)
                {
                    float[] amp = new float[noE];
                    if (values.Length >= (d + 1) * noE)
                    {
                        Array.Copy(values, d * noE, amp, 0, noE);
                        EchoCPMG echo = new EchoCPMG
                        {
                            Name = groupName + "@" + d,
                            TE = te,
                            NoE = noE,
                            EchoAmp = amp,
                            Depth = wave.TopDepth + d * wave.DepthSpacing
                        };
                        bool ok = _Solver.Solve(echo, pars);
                        double[] xAmp = pars.XAmpResult;
                        if (ok && xAmp.Length == noC && echo.EchoFit.Length == noE)
                        {
                            for (int k = 0; k < noC; k++) distValues[d * noC + k] = (float)xAmp[k];
                            Array.Copy(echo.EchoFit, 0, fitValues, d * noE, noE);
                            okCount++;
                        }
                    }
                    done++;
                    progress.Report(new ProgressInfo
                    {
                        Done = done,
                        Total = total,
                        Text = groupName + "：深度 " + (d + 1) + "/" + depthCount
                    });
                }

                string distName = OutputName(distBase, groupName, g, "DIST");
                string fitName = OutputName(fitBase, groupName, g, "FECHO");
                outputs.Add((distName, distValues, noC, wave.TopDepth, wave.BottomDepth));
                outputs.Add((fitName, fitValues, noE, wave.TopDepth, wave.BottomDepth));
                result.OutputNames.Add(groupName + " → " + distName + " / " + fitName);
            }

            if (okCount == 0)
            {
                result.Message = "所有回波组深度点反演均失败，未写入任何曲线。";
                return result;
            }

            List<string> errors = new List<string>();
            foreach (var output in outputs)
            {
                LoggingDataOperationResult wr = op.WriteWaveValue(output.Name, "", output.Values,
                    output.Slice, output.Top, output.Bottom);
                if (wr.IsFailure) errors.Add(output.Name + "：" + wr.ErrorMessage);
            }
            LoggingDataOperationResult flowResult = op.WriteFlow(FlowName, configJson);
            if (flowResult.IsFailure) errors.Add("配置流：" + flowResult.ErrorMessage);
            if (errors.Count > 0)
            {
                result.Message = "部分写入失败：" + string.Join("；", errors);
                return result;
            }
            result.Success = true;
            result.GroupCount = waves.Count;
            result.DepthCount = total;
            result.OkCount = okCount;
            return result;
        }

        #endregion

        #region 绘图与杂项

        /// <summary>Catmull-Rom 插值生成密集点，使 T2 谱显示为光滑曲线（OxyPlot 当前版本无 Smooth 属性）。</summary>
        private static void AddSmoothPoints(LineSeries series, List<DataPoint> points, int subdivisions = 8)
        {
            if (points.Count == 0) return;
            if (points.Count < 3)
            {
                foreach (DataPoint p in points) series.Points.Add(p);
                return;
            }
            for (int i = 0; i < points.Count - 1; i++)
            {
                DataPoint p0 = points[Math.Max(0, i - 1)];
                DataPoint p1 = points[i];
                DataPoint p2 = points[i + 1];
                DataPoint p3 = points[Math.Min(points.Count - 1, i + 2)];
                double xMin = Math.Min(p1.X, p2.X);
                double xMax = Math.Max(p1.X, p2.X);
                for (int k = 0; k < subdivisions; k++)
                {
                    double t = k / (double)subdivisions;
                    double x = Catmull(p0.X, p1.X, p2.X, p3.X, t);
                    double y = Catmull(p0.Y, p1.Y, p2.Y, p3.Y, t);
                    series.Points.Add(new DataPoint(
                        Math.Min(xMax, Math.Max(xMin, x)), Math.Max(0, y)));
                }
            }
            series.Points.Add(points[points.Count - 1]);
        }

        private static double Catmull(double p0, double p1, double p2, double p3, double t)
        {
            double t2 = t * t;
            double t3 = t2 * t;
            return 0.5 * ((2 * p1) + (-p0 + p2) * t
                + (2 * p0 - 5 * p1 + 4 * p2 - p3) * t2
                + (-p0 + 3 * p1 - 3 * p2 + p3) * t3);
        }

        private void PlotSpectrum(double[] xScale, double[] xAmp)
        {
            PlotModel model = new PlotModel
            {
                Title = "T2 Spectrum",
                TextColor = OxyColors.Black,
                PlotAreaBackground = OxyColors.WhiteSmoke,
                Background = OxyColors.White
            };
            model.Axes.Add(new LogarithmicAxis
            {
                Position = AxisPosition.Bottom,
                Title = "T2 (ms)",
                Minimum = Math.Max(1e-6, _Config.XMin),
                Maximum = Math.Max(_Config.XMax, _Config.XMin * 2)
            });
            model.Axes.Add(new LinearAxis { Position = AxisPosition.Left, Title = "Amplitude" });
            LineSeries series = new LineSeries
            {
                Title = "谱",
                Color = OxyColors.SeaGreen
            };
            List<DataPoint> rawPoints = new List<DataPoint>();
            for (int i = 0; i < xAmp.Length && i < xScale.Length; i++)
            {
                if (xScale[i] <= 0) continue;
                rawPoints.Add(new DataPoint(xScale[i], xAmp[i]));
            }
            AddSmoothPoints(series, rawPoints);
            model.Series.Add(series);
            SpectrumPlotView.Model = model;
        }

        private void PlotEchoFit(float[] original, float[] fitted, float te)
        {
            PlotModel model = new PlotModel
            {
                Title = "Echo & Fit",
                TextColor = OxyColors.Black,
                PlotAreaBackground = OxyColors.WhiteSmoke,
                Background = OxyColors.White
            };
            model.Axes.Add(new LinearAxis { Position = AxisPosition.Bottom, Title = "Time (ms)" });
            model.Axes.Add(new LinearAxis { Position = AxisPosition.Left, Title = "Amplitude" });
            LineSeries raw = new LineSeries { Title = "原始回波", Color = OxyColors.SteelBlue };
            for (int i = 0; i < original.Length; i++)
                raw.Points.Add(new DataPoint((i + 1) * te, original[i]));
            model.Series.Add(raw);
            if (fitted != null && fitted.Length > 0)
            {
                LineSeries fit = new LineSeries { Title = "拟合回波", Color = OxyColors.IndianRed };
                int n = Math.Min(original.Length, fitted.Length);
                for (int i = 0; i < n; i++)
                    fit.Points.Add(new DataPoint((i + 1) * te, fitted[i]));
                model.Series.Add(fit);
            }
            EchoFitPlotView.Model = model;
        }

        private void ReturnEmptyPlots()
        {
            EchoFitPlotView.Model = new PlotModel();
            SpectrumPlotView.Model = new PlotModel();
        }

        private void ResetButton_Click(object sender, RoutedEventArgs e)
        {
            string? workFile = _Config.WorkFile;
            _Config = new UserPars_NMR1D_Invresion_log { WorkFile = workFile };
            DataContext = _Config;
            SyncEchoCheckBoxes(null);
            SetAlfaLevelFromConfig();
            SinglePointResultTextBlock.Text = "尚未测试。";
            ReturnEmptyPlots();
            RefreshParamSummary();
            StatusTextBlock.Text = "已恢复测井默认参数（0.3-3000-30、平滑中、边界约束、起始回波 1）。";
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        #endregion
    }
}
