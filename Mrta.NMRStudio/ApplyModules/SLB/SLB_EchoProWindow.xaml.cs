using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;
using Mrta.BaseAL.Common.Inversion;
using Mrta.BaseAL.Logging.SLB;
using Mrta.BaseCommon;
using Mrta.BaseIO.Base;
using Mrta.BaseIO.MRTAIO;
using Mrta.BasePar.Log.SLB;
using MessageBox = System.Windows.MessageBox;

namespace Mrta.NMRStudio.ApplyModules.SLB
{
    /// <summary>
    /// MRT&A Lab 磁共振技术与应用实验室
    /// SLB-回波预处理窗口：加载上游工区 MRTA，设置回波生成参数并写入工区配置 Flow。
    /// 「曲线与参数」「原理与帮助」页复用公共控件；采集参数表展示从数据解析出的每组回波信息供用户确认。
    /// </summary>
    /// <remarks>
    /// 2026-12-12 新建。流程参照历史 EchoForm_CMR：
    /// 工区须含 SLB_DlisParse 配置流（识别为正常工区）；回波曲线 ECHO_AMP_R/X、CMR_PHI_CONV 自动检查。
    /// 2026-12-12 改造：标签「参数与工区」→「处理参数设置」加输入/输出曲线与采集参数表；
    /// 「输入曲线」→「曲线与参数」、「演示与二维码」→「原理与帮助」均改用公共控件供后续模块复用。
    /// 执行按钮显示解析结果并保存配置流，回波数据写回工区待输出规则确认后再接。
    /// </remarks>
    public partial class SLB_EchoProWindow : Window
    {
        private const string Password = "mrtalab2020";
        private static readonly string[] RequiredCurves = { "ECHO_AMP_R", "ECHO_AMP_X", "CMR_PHI_CONV" };

        private SLB_EchoPro _Config = SLB_EchoPro.CreateDefault();
        private readonly ObservableCollection<AcqParamRow> _AcqRows = new ObservableCollection<AcqParamRow>();
        private readonly Dictionary<string, string> _FlowParameters = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        /// <summary>编组下拉选项（值 + 显示名），供采集参数表「编组」列绑定。</summary>
        public List<RoleOption> RoleOptions { get; } = new List<RoleOption>
        {
            new RoleOption(0, "无"),
            new RoleOption(1, "A 标准"),
            new RoleOption(2, "B 短Tw"),
            new RoleOption(3, "C 长Te"),
            new RoleOption(4, "D 中间"),
            new RoleOption(5, "P 粘土")
        };

        /// <summary>编组下拉项：Value 为角色数值，Text 为显示名。</summary>
        public sealed class RoleOption
        {
            public int Value { get; set; }
            public string Text { get; set; } = string.Empty;
            public RoleOption() { }
            public RoleOption(int value, string text) { Value = value; Text = text; }
        }

        public SLB_EchoProWindow()
        {
            InitializeComponent();
            DataContext = _Config;
            AcqParamDataGrid.ItemsSource = _AcqRows;
            // 曲线数据来自 MRTA 工区，读值委托按工区实现。
            CurveParamView.ValueReader = ReadWorkspaceCurveValue;
            // InitializeComponent 期间 SelectedIndex=0 触发的 SelectionChanged 被空值保护跳过，
            // 这里在控件全部生成后补一次，确保输出相位角提示文本正确初始化。
            RefreshPhaseOutputHint();
        }

        /// <summary>相位角模式切换：更新配置并刷新输出相位角提示。</summary>
        private void PhaseModeComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (PhaseModeComboBox.SelectedIndex < 0) return;
            _Config.PhaseMode = PhaseModeComboBox.SelectedIndex == 1 ? PhaseMode.Independent : PhaseMode.Shared;
            RefreshPhaseOutputHint();
        }

        /// <summary>刷新输出相位角提示（随相位角模式与回波组数变化）。</summary>
        private void RefreshPhaseOutputHint()
        {
            // InitializeComponent 期间该 TextBlock 还未生成，事件回调会提前进入，此处判空避免空引用。
            if (PhaseOutputHintTextBlock == null) return;
            int groupCount = _Config.EchoAcquisition.Groups.Count;
            if (groupCount <= 0)
            {
                PhaseOutputHintTextBlock.Text = _Config.PhaseMode == PhaseMode.Shared
                    ? "PHAD（一套）" : "PHAD01、PHAD02…（组间独立）";
                return;
            }
            List<string> names = _Config.GetPhaseOutputNames(groupCount);
            PhaseOutputHintTextBlock.Text = string.Join("、", names)
                + "（" + (_Config.PhaseMode == PhaseMode.Shared ? "一套" : "组间独立") + "）";
        }

        /// <summary>
        /// 输入曲线重定向：弹出工区曲线列表，选中后回填对应曲线名。
        /// Tag: EchoR / EchoX / PhiConv。
        /// </summary>
        private void RedirectCurveButton_Click(object sender, RoutedEventArgs e)
        {
            string? tag = (sender as Button)?.Tag as string;
            if (string.IsNullOrEmpty(tag)) return;
            List<string> curveNames = CurveParamView.Curves.Select(r => r.Name).ToList();
            if (curveNames.Count == 0)
            {
                MessageBox.Show("请先加载工区，曲线列表为空。", "重定向曲线",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            string current = tag switch
            {
                "EchoR" => _Config.InputEchoR,
                "EchoX" => _Config.InputEchoX,
                _ => _Config.InputPhiConv
            };
            // 内联构造曲线选择窗口（不新增 XAML 文件）：列表 + 确定/取消。
            ListBox listBox = new ListBox
            {
                SelectionMode = SelectionMode.Single,
                Margin = new Thickness(12),
                ItemsSource = curveNames
            };
            if (curveNames.Contains(current)) listBox.SelectedItem = current;
            Button ok = new Button { Content = "确定", IsDefault = true, Width = 80, Margin = new Thickness(0, 0, 8, 0) };
            Button cancel = new Button { Content = "取消", IsCancel = true, Width = 80 };
            System.Windows.Controls.StackPanel buttons = new System.Windows.Controls.StackPanel
            {
                Orientation = Orientation.Horizontal,
                HorizontalAlignment = HorizontalAlignment.Right,
                Margin = new Thickness(12, 0, 12, 12)
            };
            buttons.Children.Add(ok);
            buttons.Children.Add(cancel);
            System.Windows.Controls.Grid grid = new System.Windows.Controls.Grid();
            grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            System.Windows.Controls.Grid.SetRow(listBox, 0);
            System.Windows.Controls.Grid.SetRow(buttons, 1);
            grid.Children.Add(listBox);
            grid.Children.Add(buttons);
            Window win = new Window
            {
                Title = "选择曲线 - " + tag,
                Width = 420, Height = 420,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                Owner = this, Content = grid
            };
            ok.Click += (s2, e2) => { win.DialogResult = true; };
            cancel.Click += (s2, e2) => { win.DialogResult = false; };
            if (win.ShowDialog() != true || listBox.SelectedItem == null) return;
            string selected = listBox.SelectedItem.ToString() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(selected)) return;

            switch (tag)
            {
                case "EchoR": _Config.InputEchoR = selected; InputEchoRTextBox.Text = selected; break;
                case "EchoX": _Config.InputEchoX = selected; InputEchoXTextBox.Text = selected; break;
                case "PhiConv": _Config.InputPhiConv = selected; InputPhiConvTextBox.Text = selected; break;
            }
            StatusTextBlock.Text = "已将 " + tag + " 重定向到曲线：" + selected;
        }

        /// <summary>
        /// MRT&A Lab 磁共振技术与应用实验室
        /// 采集参数表行：映射 EchoGroupInfo，展示一组回波的子测量/组号/间隔/个数/等待时间/主采集标记/拆分偏移。
        /// </summary>
        public sealed class AcqParamRow : ObservableObject
        {
            private string _SubIndex = string.Empty;
            private int _GroupIndex;
            private int _SubGroupIndex;
            private string _TeText = string.Empty;
            private int _NoE;
            private string _TwText = string.Empty;
            private string _IsMainText = string.Empty;
            private int _SplitOffset;
            private int _Role;
            private string _RoleText = "无";

            /// <summary>对应配置中的回波组（用于把编组回写 EchoGroupInfo.Role）。</summary>
            public EchoGroupInfo? GroupRef { get; set; }

            public string SubIndex
            {
                get { return _SubIndex; }
                set { SetField(ref _SubIndex, value ?? string.Empty); }
            }
            public int GroupIndex
            {
                get { return _GroupIndex; }
                set { SetField(ref _GroupIndex, value); }
            }
            public int SubGroupIndex
            {
                get { return _SubGroupIndex; }
                set { SetField(ref _SubGroupIndex, value); }
            }
            public string TeText
            {
                get { return _TeText; }
                set { SetField(ref _TeText, value ?? string.Empty); }
            }
            public int NoE
            {
                get { return _NoE; }
                set { SetField(ref _NoE, value); }
            }
            public string TwText
            {
                get { return _TwText; }
                set { SetField(ref _TwText, value ?? string.Empty); }
            }
            public string IsMainText
            {
                get { return _IsMainText; }
                set { SetField(ref _IsMainText, value ?? string.Empty); }
            }
            public int SplitOffset
            {
                get { return _SplitOffset; }
                set { SetField(ref _SplitOffset, value); }
            }

            /// <summary>编组角色值（0=无、1=A、2=B、3=C、4=D、5=P）。</summary>
            public int Role
            {
                get { return _Role; }
                set
                {
                    if (SetField(ref _Role, value))
                    {
                        RoleText = RoleTextOf(value);
                        if (GroupRef != null) GroupRef.Role = (EchoRole)value;
                    }
                }
            }

            /// <summary>编组角色显示名（表格只读列）。</summary>
            public string RoleText
            {
                get { return _RoleText; }
                set { SetField(ref _RoleText, value ?? "无"); }
            }

            /// <summary>角色值对应的显示名。</summary>
            public static string RoleTextOf(int role)
            {
                switch (role)
                {
                    case 1: return "A 标准";
                    case 2: return "B 短Tw";
                    case 3: return "C 长Te";
                    case 4: return "D 中间";
                    case 5: return "P 粘土";
                    default: return "无";
                }
            }
        }

        /// <summary>双击查看曲线时，从 MRTA 工区读取采样值（公共控件回调）。</summary>
        private float[]? ReadWorkspaceCurveValue(string name, LoggingDataType dataType)
        {
            if (string.IsNullOrWhiteSpace(_Config.WorkspaceFile) || !File.Exists(_Config.WorkspaceFile))
            {
                MessageBox.Show("工区文件不存在，无法读取曲线。", "查看曲线",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return null;
            }
            using (MRTAOperator op = new MRTAOperator())
            {
                LoggingDataOperationResult opened = op.OpenFile(_Config.WorkspaceFile, Password);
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
        }

        /// <summary>加载工区：打开 MRTA，校验 SLB_DlisParse 流，恢复配置，列曲线/参数并填采集参数表。</summary>
        private void BrowseWorkspaceButton_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog
            {
                Title = "选择工区文件（MRTA）",
                Filter = "MRTA 工区 (*.mrta)|*.mrta|所有文件 (*.*)|*.*",
                FileName = _Config.WorkspaceFile
            };
            if (dlg.ShowDialog() != true) return;
            LoadWorkspace(dlg.FileName);
        }

        /// <summary>校验并加载工区文件。公开供入口或测试注入路径调用。</summary>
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

                // 工区判定：必须含 SLB_DlisParse 配置流。
                string? parseFlow = op.ReadFlow(SLB_DlisParse.FlowName);
                if (string.IsNullOrWhiteSpace(parseFlow))
                {
                    MessageBox.Show("该文件不是正常的 SLB 工区（缺少 " + SLB_DlisParse.FlowName + " 流），未做任何操作。",
                        "加载工区", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return false;
                }

                // 恢复本模块参数流（若工区尚未生成则用默认值）。
                string? echoJson = op.ReadFlow(SLB_EchoPro.FlowName);
                _Config = SLB_EchoPro.LoadFromJson(echoJson ?? string.Empty);
                _Config.WorkspaceFile = path;
                DataContext = _Config;

                // 同步输入曲线只读框与相位角模式下拉（Flow 恢复的值优先）。
                InputEchoRTextBox.Text = _Config.InputEchoR;
                InputEchoXTextBox.Text = _Config.InputEchoX;
                InputPhiConvTextBox.Text = _Config.InputPhiConv;
                PhaseModeComboBox.SelectedIndex = _Config.PhaseMode == PhaseMode.Independent ? 1 : 0;
                RefreshPhaseOutputHint();

                // 曲线表 + 参数表：填充公共控件（执行写入后也复用本方法刷新）。
                RefreshCurveParamViews(op);

                // 校验必需回波曲线。
                List<string> missing = RequiredCurves
                    .Where(n => !CurveParamView.Curves.Any(r => string.Equals(r.Name, n, StringComparison.OrdinalIgnoreCase)))
                    .ToList();
                StatusTextBlock.Text = missing.Count > 0
                    ? "工区已加载，但缺少回波曲线：" + string.Join("、", missing) + "。"
                    : "工区已加载，回波曲线齐全。";

                // 缓存参数流并解析采集参数，填充采集参数表。
                _FlowParameters.Clear();
                foreach (KeyValuePair<string, string> pair in CurveParamView.ParameterValues)
                    _FlowParameters[pair.Key] = pair.Value;

                FillAcqParams();
                CurveParamView.ScanStatus = "工区曲线 " + CurveParamView.Curves.Count
                    + " 条 / 参数 " + CurveParamView.Parameters.Count + " 个：" + path;
                BottomStatusTextBlock.Text = "工区：" + path;
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("加载工区异常：" + ex.Message, "加载工区", MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }
        }

        /// <summary>
        /// 从已打开的 MRTA 工区重新读取全部曲线与参数流，填充公共曲线/参数控件。
        /// LoadWorkspace 初次加载与执行写入后刷新共用，确保执行结果立即在列表可见。
        /// </summary>
        private void RefreshCurveParamViews(MRTAOperator op)
        {
            // 曲线表。
            CurveParamView.Curves.Clear();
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
            }

            // 参数表 + 参数值（供双击看值）。
            CurveParamView.ParameterValues.Clear();
            CurveParamView.Parameters.Clear();
            foreach (string flow in op.GetFlowNameList())
            {
                string? content = op.ReadFlow(flow);
                if (content == null) continue;
                CurveParamView.ParameterValues[flow] = content;
                CurveParamView.Parameters.Add(new SlbParamRow { IsSelected = true, Name = flow });
            }
            CurveParamView.RefreshViews();
            CurveParamView.ScanStatus = "工区曲线 " + CurveParamView.Curves.Count
                + " 条 / 参数 " + CurveParamView.Parameters.Count + " 个：" + _Config.WorkspaceFile;
        }

        /// <summary>解析采集参数并填入采集参数表，每组回波一行（子测量/组号/Te/NoE/Tw）。</summary>
        private void FillAcqParams()
        {
            _AcqRows.Clear();
            if (!SLB_EchoProAlgorithm.TryResolveAcquisitionParameters(_FlowParameters,
                out SLB_EchoProAlgorithm.AcquisitionParams? acq) || acq == null)
            {
                StatusTextBlock.Text += "\n未找到完整采集参数（NWT/NECH_V/PT_V/TCP_V），无法解析每组回波信息。";
                return;
            }

            // 展开顺序索引：子测量下标 + 组内序号，交给 ApplyAcquisition 存入 EchoAcquisition.Groups。
            List<int> subIdxList = new List<int>();
            List<int> subGrpList = new List<int>();
            foreach (SLB_EchoProAlgorithm.SubMeasurement sub in acq.SubMeasurements)
            {
                for (int j = 0; j < sub.GroupCount; j++)
                {
                    subIdxList.Add(sub.Index);
                    subGrpList.Add(j + 1);
                }
            }

            // ECHO_AMP 时间采样点数：用于自动选主采集（NG2 的 2590）。
            int echoTime = 0;
            SlbCurveRow? echoCurve = CurveParamView.Curves.FirstOrDefault(
                r => string.Equals(r.Name, "ECHO_AMP_R", StringComparison.OrdinalIgnoreCase));
            if (echoCurve != null) echoTime = echoCurve.TimeSampleCount;

            // 重建采集信息前先保存已定稿的编组（按组号），避免 ApplyAcquisition 冲掉用户编组。
            Dictionary<int, EchoRole> savedRoles = new Dictionary<int, EchoRole>();
            foreach (EchoGroupInfo old in _Config.EchoAcquisition.Groups)
                if (old.Role != EchoRole.None) savedRoles[old.GroupNo] = old.Role;

            // 采集信息写入配置实例（随 Flow 序列化），供回波拆分使用。
            _Config.ApplyAcquisition(acq.NoG, acq.NoE, acq.Tw, acq.Te,
                subIdxList.ToArray(), subGrpList.ToArray(), echoTime);

            // 编组建议：仅主采集组参与编组（执行时只处理主采集组）。按 GroupNo 对齐建议数组。
            List<EchoGroupSpec> mainSpecs = new List<EchoGroupSpec>();
            foreach (EchoGroupInfo g in _Config.EchoAcquisition.Groups)
                if (g.IsMainAcquisition)
                    mainSpecs.Add(new EchoGroupSpec
                    {
                        GroupNo = g.GroupNo, NoE = g.NoE, SplitOffset = g.SplitOffset,
                        Tw = g.Tw, Te = g.Te
                    });
            int[] suggested = SLB_EchoProAlgorithm.SuggestRoles(mainSpecs.ToArray());
            Dictionary<int, int> suggestByGroup = new Dictionary<int, int>();
            for (int i = 0; i < suggested.Length && i < mainSpecs.Count; i++)
                suggestByGroup[mainSpecs[i].GroupNo] = suggested[i];

            // UI 表格直接映射 EchoAcquisition.Groups，与序列化进 Flow 的回波信息保持同一数据源。
            foreach (EchoGroupInfo g in _Config.EchoAcquisition.Groups)
            {
                if (g.IsMainAcquisition)
                {
                    // 优先恢复用户已定稿编组；否则采用算法建议。
                    if (savedRoles.TryGetValue(g.GroupNo, out EchoRole saved)) g.Role = saved;
                    else if (suggestByGroup.TryGetValue(g.GroupNo, out int sug)) g.Role = (EchoRole)sug;
                }
                AcqParamRow row = new AcqParamRow
                {
                    SubIndex = "测量" + (g.SubMeasurementIndex + 1),
                    GroupIndex = g.GroupNo,
                    SubGroupIndex = g.SubGroupIndex,
                    TeText = g.Te.ToString("F3"),
                    NoE = g.NoE,
                    TwText = g.Tw.ToString("F3"),
                    IsMainText = g.IsMainAcquisition ? "是" : "—",
                    SplitOffset = g.SplitOffset,
                    GroupRef = g
                };
                // 先绑 GroupRef 再设 Role，确保 setter 把值写回 EchoGroupInfo.Role。
                row.Role = (int)g.Role;
                _AcqRows.Add(row);
            }

            string mainDesc = _Config.EchoAcquisition.SubMeasurementCount > 1
                ? "；主采集=测量" + (_Config.EchoAcquisition.MainSubIndex + 1)
                  + "（" + _Config.EchoAcquisition.MainTotalEcho + " 回波，拆 " + _Config.EchoAcquisition.Groups.Count(g => g.IsMainAcquisition) + " 组）"
                : string.Empty;
            StatusTextBlock.Text += "\n采集参数：" + acq.SubMeasurements.Length + " 个子测量 / 共 "
                + acq.NoG + " 组回波，已列入参数表" + mainDesc + "。";
            RefreshPhaseOutputHint();
        }

        /// <summary>
        /// 执行：读原始回波曲线 → 多组处理 → 写回输出曲线与相位角曲线 → 保存界面参数 Flow。
        /// </summary>
        private void ExecuteButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_Config.WorkspaceFile) || !File.Exists(_Config.WorkspaceFile))
            {
                MessageBox.Show("请先加载工区文件。", "执行", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (_Config.EchoAcquisition.Groups.Count == 0)
            {
                MessageBox.Show("未解析出回波组信息，未执行。", "执行", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                using MRTAOperator op = new MRTAOperator();
                LoggingDataOperationResult opened = op.OpenFile(_Config.WorkspaceFile, Password);
                if (opened.IsFailure)
                {
                    MessageBox.Show("打开工区失败：" + opened.ErrorMessage, "执行", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                // 输入曲线（可为重定向后的名字）：同相/正交 Wave + 孔隙度 Curve。
                float[]? echoR = op.ReadWaveValue(_Config.InputEchoR);
                float[]? echoX = op.ReadWaveValue(_Config.InputEchoX);
                float[]? phiConv = op.ReadCurveValue(_Config.InputPhiConv);
                IWave? wave = op.ReadWave(_Config.InputEchoR);
                if (echoR == null || echoX == null || phiConv == null || wave == null)
                {
                    MessageBox.Show("读取输入曲线失败：请确认 " + _Config.InputEchoR + " / " + _Config.InputEchoX
                        + " 为 Wave、" + _Config.InputPhiConv + " 为 Curve。", "执行",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                int numSamples = wave.TimeSampleCount;
                int numLev = wave.DepthSampleCount;
                if (numSamples <= 0 || numLev <= 0 || echoR.Length != echoX.Length || echoR.Length != (long)numLev * numSamples)
                {
                    MessageBox.Show("输入回波曲线长度与深度×时间采样点数不符，未执行。", "执行",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                // 组装各组规格：仅主采集组（非主采集 SplitOffset=0，不能参与拆分）。
                List<EchoGroupSpec> specs = new List<EchoGroupSpec>();
                foreach (EchoGroupInfo g in _Config.EchoAcquisition.Groups)
                {
                    if (!g.IsMainAcquisition) continue;
                    specs.Add(new EchoGroupSpec
                    {
                        GroupNo = g.GroupNo,
                        NoE = g.NoE,
                        SplitOffset = g.SplitOffset,
                        Tw = g.Tw,
                        Te = g.Te,
                        Role = (int)g.Role
                    });
                }
                if (specs.Count == 0)
                {
                    MessageBox.Show("没有可用于拆分的主采集回波组，未执行。", "执行",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                SLB_EchoProAlgorithm.FaceParams face = new SLB_EchoProAlgorithm.FaceParams
                {
                    NoEsta = _Config.StartEcho,
                    NoEend = _Config.EndEcho,
                    LevPha = _Config.PhaseLevel,
                    LevStk = _Config.EchoLevel,
                    Conv = _Config.EchoFactor
                };
                EchoProcessResult processed = SLB_EchoProAlgorithm.ProcessGroups(
                    echoR, echoX, phiConv, numLev, numSamples,
                    specs.ToArray(),
                    _Config.PhaseMode == PhaseMode.Shared, face);
                if (!processed.Success)
                {
                    MessageBox.Show("回波处理失败：" + processed.ErrorMessage, "执行",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                // 写回输出回波曲线：ECHO01…、按用户编组写 A/B/C/D/P 别名、派生 F=A−B。
                float top = wave.TopDepth;
                float bottom = wave.BottomDepth;
                List<string> written = new List<string>();
                for (int i = 0; i < processed.Groups.Count; i++)
                {
                    EchoGroupResult gr = processed.Groups[i];
                    string echoName = SLB_EchoPro.EchoCurveName(i);
                    LoggingDataOperationResult wr = op.WriteWaveValue(echoName, "", gr.Echo, gr.GroupSpec.NoE, top, bottom);
                    if (wr.IsFailure)
                    {
                        MessageBox.Show("写入 " + echoName + " 失败：" + wr.ErrorMessage, "执行",
                            MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }
                    written.Add(echoName);
                }
                // 角色别名：只写用户编组的角色（A/B/C/D/P），数据复用对应组。
                WriteRoleAliases(op, processed, top, bottom, written);
                // 派生 F=A−B：A、B 均编组时由回波预处理模块直接写出 ECHOF。
                if (processed.DiffEcho != null && processed.DiffEcho.Success)
                {
                    LoggingDataOperationResult wrF = op.WriteWaveValue(SLB_EchoPro.DiffEchoName, "",
                        processed.DiffEcho.Echo, processed.DiffEcho.NoE, top, bottom);
                    if (wrF.IsFailure)
                    {
                        MessageBox.Show("写入 " + SLB_EchoPro.DiffEchoName + " 失败：" + wrF.ErrorMessage, "执行",
                            MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }
                    written.Add(SLB_EchoPro.DiffEchoName);
                    WriteSnrCurve(op, SLB_EchoPro.DiffEchoName, processed.DiffEcho.Echo,
                        processed.DiffEcho.NoE, top, bottom, written);
                }

                // 写回相位角曲线：一套→PHAD；独立→PHAD01..（每条长度=深度点数的一维曲线）。
                if (_Config.PhaseMode == PhaseMode.Shared)
                {
                    WritePhaseCurve(op, SLB_EchoPro.SharedPhaseName, processed.SharedPhase, top, bottom, written);
                }
                else
                {
                    for (int i = 0; i < processed.Groups.Count; i++)
                        WritePhaseCurve(op, SLB_EchoPro.PhaseCurveName(i),
                            processed.Groups[i].Phase, top, bottom, written);
                }

                // 复用已打开的 op 写配置流：同一文件被本 op 以读写方式占用时，
                // 另开 MRTAOperator 会因 FileShare.Read 冲突而失败。
                LoggingDataOperationResult flowResult = op.WriteFlow(SLB_EchoPro.FlowName, _Config.Save());
                if (flowResult.IsFailure)
                {
                    MessageBox.Show("界面参数 Flow 保存失败：" + flowResult.ErrorMessage, "执行",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                // 写完后刷新曲线/参数列表：AppendRecord 已更新 op 内存索引，此处复用同一连接读取最新结果。
                RefreshCurveParamViews(op);
                BottomStatusTextBlock.Text = "工区：" + _Config.WorkspaceFile + "（已刷新曲线/参数列表）";

                List<string> aliasDesc = new List<string>();
                int[] roleOrder = { 1, 2, 3, 4, 5 };
                foreach (int role in roleOrder)
                {
                    int idx = processed.IndexOfRole(role);
                    if (idx < 0) continue;
                    aliasDesc.Add(AcqParamRow.RoleTextOf(role) + "=ECHO" + (idx + 1).ToString("00"));
                }
                string summary = "回波处理完成：写入 " + written.Count + " 条曲线。\n"
                    + string.Join("、", written) + "\n"
                    + "编组：" + (aliasDesc.Count > 0 ? string.Join("，", aliasDesc) : "未编组")
                    + (processed.DiffEcho != null && processed.DiffEcho.Success
                        ? "；F=A−B 已派生（" + processed.DiffEcho.NoE + " 回波）" : "") + "。";
                StatusTextBlock.Text = summary.Replace("\n", " ");
                MessageBox.Show(summary, "执行", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("回波处理异常：" + ex.Message, "执行", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// 按用户编组角色写别名回波曲线：A/B/C/D/P 各复用对应组的回波数据。
        /// 角色数值 1=A、2=B、3=C、4=D、5=P；未编组角色不写。
        /// </summary>
        private static void WriteRoleAliases(MRTAOperator op, EchoProcessResult processed,
            float top, float bottom, List<string> written)
        {
            Dictionary<int, string> roleNames = new Dictionary<int, string>
            {
                { 1, SLB_EchoPro.StandardEchoName },
                { 2, SLB_EchoPro.ShortTwEchoName },
                { 3, SLB_EchoPro.LongTeEchoName },
                { 4, SLB_EchoPro.MiddleEchoName },
                { 5, SLB_EchoPro.ClayEchoName }
            };
            foreach (KeyValuePair<int, int> pair in processed.RoleGroupIndex)
            {
                if (!roleNames.TryGetValue(pair.Key, out string? name)) continue;
                int idx = pair.Value;
                if (idx < 0 || idx >= processed.Groups.Count) continue;
                EchoGroupResult gr = processed.Groups[idx];
                LoggingDataOperationResult wr = op.WriteWaveValue(name, "", gr.Echo, gr.GroupSpec.NoE, top, bottom);
                if (wr.IsFailure) throw new InvalidOperationException("写入 " + name + " 失败：" + wr.ErrorMessage);
                written.Add(name);
                WriteSnrCurve(op, name, gr.Echo, gr.GroupSpec.NoE, top, bottom, written);
            }
        }

        /// <summary>
        /// 按深度点从标准组回波估计 SNR，并写出一维 SNR* 曲线（ECHOA → SNRA）。
        /// </summary>
        private static void WriteSnrCurve(MRTAOperator op, string echoName, float[] echoValues,
            int noE, float top, float bottom, List<string> written)
        {
            float[] snr = EchoSnrCalculator.EstimateSnrCurve(echoValues, noE);
            if (snr.Length == 0) return;
            string suffix = echoName.StartsWith("ECHO", StringComparison.OrdinalIgnoreCase) && echoName.Length > 4
                ? echoName.Substring(4)
                : echoName;
            string name = "SNR" + suffix;
            LoggingDataOperationResult wr = op.WriteCurveValue(name, "", snr, top, bottom);
            if (wr.IsFailure) throw new InvalidOperationException("写入 " + name + " 失败：" + wr.ErrorMessage);
            written.Add(name);
        }

        /// <summary>写一条相位角曲线（一维 Curve）。</summary>
        private static void WritePhaseCurve(MRTAOperator op, string name, float[] values,
            float top, float bottom, List<string> written)
        {
            if (values == null || values.Length == 0) return;
            LoggingDataOperationResult wr = op.WriteCurveValue(name, "", values, top, bottom);
            if (wr.IsFailure) throw new InvalidOperationException("写入 " + name + " 失败：" + wr.ErrorMessage);
            written.Add(name);
        }

        private void ResetButton_Click(object sender, RoutedEventArgs e)
        {
            string workspace = _Config.WorkspaceFile;
            _Config = SLB_EchoPro.CreateDefault();
            _Config.WorkspaceFile = workspace;
            DataContext = _Config;
            // 配置实例已恢复默认（EchoAcquisition 清空），表格同步清空，避免残留旧行。
            _AcqRows.Clear();
            InputEchoRTextBox.Text = _Config.InputEchoR;
            InputEchoXTextBox.Text = _Config.InputEchoX;
            InputPhiConvTextBox.Text = _Config.InputPhiConv;
            PhaseModeComboBox.SelectedIndex = 0;
            RefreshPhaseOutputHint();
            StatusTextBlock.Text = "已恢复默认参数。";
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
