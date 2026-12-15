using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Microsoft.Win32;
using Mrta.BaseAL.Logging;
using Mrta.BaseAL.Logging.COSL;
using Mrta.BaseIO.Base;
using Mrta.BaseIO.MRTAIO;
using Mrta.BasePar.Log.COSL;
using MessageBox = System.Windows.MessageBox;

namespace Mrta.NMRStudio.ApplyModules.COSL
{
    /// <summary>
    /// MRT&A Lab 磁共振技术与应用实验室
    /// COSL-回波生成窗口：加载上游 COSL-原始数据解析生成的工区，读取 COSL_CFFParse 配置流的
    /// 回波组参数与观测模式，设置相位角/叠加/刻度/时深参数，逐组执行 EMRT 回波成形并写回工区。
    /// 三页结构参照 SLB_EchoProWindow，复用 CurveParamView / HelpView 公共控件。
    /// </summary>
    /// <remarks>
    /// 2026-12-14 新建。类分布对标 SLB 回波生成三层结构。
    /// ECHOS 仅作中间过程不输出；输出每组一条标准回波 ECHO+两位组号，按编组角色另输出 ECHOA/B/C/D/P；
    /// 同角色多组按各自乘法因子加权平均后写一条别名，F=A−B 为派生输出（界面不列出）。
    /// CFF 转存的工区深度为虚拟深度（自然序号），时深转换按深度曲线重采样（TimeToDepth）。
    /// 预留动画演示区与二维码位由 HelpView 提供。
    /// </remarks>
    public partial class COSL_EchoProWindow : Window
    {
        private const string Password = "mrtalab2020";
        private COSL_EchoPro _Config = COSL_EchoPro.CreateDefault();
        private MRTAOperator? _opened;

        /// <summary>深度曲线下拉选项：从当前工区的一维曲线筛选。</summary>
        public ObservableCollection<string> DepthCurveOptions { get; } = new ObservableCollection<string>();

        /// <summary>编组下拉选项（值 + 显示名）。Value 直接用枚举，避免 int→枚举转换在"无"(0)时报错。</summary>
        public List<RoleOption> RoleOptions { get; } = new List<RoleOption>
        {
            new RoleOption(EchoRoleCOSL.None, "无（空组不编入）"),
            new RoleOption(EchoRoleCOSL.A, "A 长Tw短Te"),
            new RoleOption(EchoRoleCOSL.P, "P 超短Tw短Te"),
            new RoleOption(EchoRoleCOSL.B, "B 短Tw短Te"),
            new RoleOption(EchoRoleCOSL.C, "C 长Tw长Te"),
            new RoleOption(EchoRoleCOSL.D, "D 短Tw长Te")
        };

        /// <summary>编组下拉项：Value 为角色枚举，Text 为显示名。</summary>
        public sealed class RoleOption
        {
            public EchoRoleCOSL Value { get; set; }
            public string Text { get; set; } = string.Empty;
            public RoleOption() { }
            public RoleOption(EchoRoleCOSL value, string text) { Value = value; Text = text; }
        }

        public COSL_EchoProWindow()
        {
            InitializeComponent();
            DataContext = _Config;
            GroupDataGrid.ItemsSource = _Config.Groups;
            CurveParamView.ValueReader = ReadWorkspaceCurveValue;
            UpdateStackCountTextBoxState();
        }

        /// <summary>双击查看曲线时，从已加载工区读取采样值。</summary>
        private float[]? ReadWorkspaceCurveValue(string name, LoggingDataType dataType)
        {
            if (_opened == null)
            {
                MessageBox.Show("请先加载工区。", "查看曲线", MessageBoxButton.OK, MessageBoxImage.Warning);
                return null;
            }
            return dataType == LoggingDataType.Wave
                ? _opened.ReadWaveValue(name)
                : _opened.ReadCurveValue(name);
        }

        /// <summary>窗口关闭时必须释放工区文件句柄，否则同一工区再次加载会被占用。</summary>
        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            try
            {
                _opened?.Dispose();
            }
            catch (Exception ex)
            {
                // 关闭阶段的索引写回异常不应阻塞窗口关闭。
                System.Diagnostics.Debug.WriteLine("COSL_EchoProWindow 关闭工区失败：" + ex.Message);
            }
            finally
            {
                _opened = null;
                CurveParamView.Curves.Clear();
                CurveParamView.ParameterValues.Clear();
                CurveParamView.Parameters.Clear();
                DepthCurveOptions.Clear();
            }
        }

        /// <summary>选择工区：打开并校验 COSL_CFFParse 配置流，恢复回波组参数与观测模式。</summary>
        private void BrowseWorkspaceButton_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog
            {
                Title = "选择 COSL 工区文件",
                Filter = "MRTA 工区 (*.mrta)|*.mrta|DLIS (*.dlis)|*.dlis|WIS (*.wis)|*.wis|所有文件 (*.*)|*.*",
                FileName = _Config.WorkspaceFile
            };
            if (dlg.ShowDialog() != true) return;

            LoadWorkspace(dlg.FileName);
        }

        /// <summary>加载工区并恢复配置。</summary>
        private void LoadWorkspace(string path)
        {
            if (string.IsNullOrWhiteSpace(path) || !System.IO.File.Exists(path))
            {
                MessageBox.Show("工区文件不存在。", "加载工区", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            // 必须先释放上一次打开的同一工区，否则 MRTA 文件句柄仍被本窗口占用，第二次打开会失败。
            _opened?.Dispose();
            _opened = null;
            MRTAOperator? op = null;
            bool attached = false;
            try
            {
                op = new MRTAOperator();
                LoggingDataOperationResult opened = op.OpenFile(path, Password);
                if (opened.IsFailure)
                {
                    op.Dispose();
                    MessageBox.Show("打开工区失败：" + opened.ErrorMessage, "加载工区",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
                string? json = op.ReadFlow(COSL_CFFParse.FlowName);
                if (string.IsNullOrEmpty(json))
                {
                    op.Dispose();
                    MessageBox.Show("该文件不是正常工区：缺少 " + COSL_CFFParse.FlowName
                        + " 配置流（请先运行 COSL-原始数据解析）。", "加载工区",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                _opened = op;
                attached = true;

                COSL_CFFParse parse = COSL_CFFParse.LoadFromJson(json!);
                _Config.WorkspaceFile = path;
                _Config.ObservedMode = parse.ObservedMode;
                _Config.Groups.Clear();
                foreach (COSL_CFFParseEchoGroup g in parse.EchoGroups)
                {
                    _Config.Groups.Add(new EchoGroupSetting
                    {
                        GroupNo = g.GroupNo,
                        Name = g.Name,
                        NoE = g.NoE,
                        Te = g.Te,
                        Tw = g.Tw,
                        Frequency = g.Frequency,
                        Selected = true,
                        Role = EchoRoleCOSL.None
                    });
                }

                // 若工区已存本模块参数，覆盖默认界面参数。
                string? echoJson = op.ReadFlow(COSL_EchoPro.FlowName);
                if (!string.IsNullOrEmpty(echoJson))
                {
                    COSL_EchoPro saved = COSL_EchoPro.LoadFromJson(echoJson!);
                    ApplySavedSettings(saved);
                    UpdateStackCountTextBoxState();
                }

                DataContext = _Config;
                GroupDataGrid.ItemsSource = _Config.Groups;
                ObservedModeTextBlock.Text = string.IsNullOrEmpty(_Config.ObservedMode)
                    ? "观测模式：未识别"
                    : "观测模式：" + _Config.ObservedMode + "（" + COSL_ParseMode.GetTitle(_Config.ObservedMode) + "）";

                // 深度曲线下拉：从工区一维曲线筛选，默认优先选 DEPTH_* 曲线（如 DEPTH_MRT61）。
                FillDepthCurveOptions(op);
                // 刻度系数文件：优先自动查找工区同目录 *.cal，找不到时保留用户/配置中的选择。
                AutoLocateCalibrationFile(path);
                // 编组表：默认给出编组建议（用户仍可逐组修改）。
                ApplyRoleSuggestion(showMessage: false);
                // 温度来源单选同步。
                SyncTempSourceRadios();

                StatusTextBlock.Text = "工区已加载：" + path + "（回波组 " + _Config.Groups.Count + " 组）";
                BottomStatusTextBlock.Text = "观测模式 " + _Config.ObservedMode
                    + "；回波组 " + _Config.Groups.Count + " 组；ECHOS 仅中间过程不输出";

                RefreshCurveParamViews(op);
            }
            catch (Exception ex)
            {
                MessageBox.Show("加载工区失败：" + ex.Message, "加载工区",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                if (op != null && !attached) op.Dispose();
            }
        }

        /// <summary>用已保存配置覆盖界面参数（工区路径与组参数以本次加载为准）。</summary>
        private void ApplySavedSettings(COSL_EchoPro saved)
        {
            if (saved == null) return;
            // 输出回波前缀固定 ECHO，取当前值不读旧配置（setter 已忽略旧值）。
            _Config.OutputEchoPrefix = saved.OutputEchoPrefix;
            _Config.InputPhaseCurve = saved.InputPhaseCurve;
            _Config.InputDepthCurve = saved.InputDepthCurve;
            _Config.TempSourceMode = saved.TempSourceMode;
            _Config.InputTempCurve = saved.InputTempCurve;
            _Config.InputRloopCurve = saved.InputRloopCurve;
            _Config.CalibrationFile = saved.CalibrationFile;
            _Config.StartEcho = saved.StartEcho;
            _Config.EndEcho = saved.EndEcho;
            _Config.PhaseLevel = saved.PhaseLevel;
            _Config.EchoLevel = saved.EchoLevel;
            _Config.PhaseStackCountIn = saved.PhaseStackCountIn;
            _Config.EchoStackCountIn = saved.EchoStackCountIn;
            _Config.Conv = saved.Conv;
            _Config.PhaseCorrectMode = saved.PhaseCorrectMode;
            _Config.AbnormalLevelMax = saved.AbnormalLevelMax;
            _Config.CalCorrect = saved.CalCorrect;
            _Config.TempCorrect = saved.TempCorrect;
            _Config.RloopCorrect = saved.RloopCorrect;
            _Config.PowerRevise = saved.PowerRevise;
            _Config.ScaleInterpMethod = saved.ScaleInterpMethod;
            _Config.TimeDepthMode = saved.TimeDepthMode;
            _Config.DepthSpacing = saved.DepthSpacing;
            _Config.DepthOffset = saved.DepthOffset;
            _Config.DepthScaleFactor = saved.DepthScaleFactor;
            // 编组角色按组号回填。
            foreach (EchoGroupSetting g in _Config.Groups)
            {
                EchoGroupSetting? s = saved.Groups.FirstOrDefault(x => x.GroupNo == g.GroupNo);
                if (s != null) g.Role = s.Role;
            }
        }

        /// <summary>刷新曲线与参数列表。</summary>
        private void RefreshCurveParamViews(MRTAOperator op)
        {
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
                int timeCount = curve is IWave w ? w.TimeSampleCount : 1;
                CurveParamView.Curves.Add(new Mrta.NMRStudio.ApplyModules.SLB.SlbCurveRow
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
            CurveParamView.ParameterValues.Clear();
            CurveParamView.Parameters.Clear();
            foreach (string flow in op.GetFlowNameList())
            {
                string? content = op.ReadFlow(flow);
                if (content == null) continue;
                CurveParamView.ParameterValues[flow] = content;
                CurveParamView.Parameters.Add(new Mrta.NMRStudio.ApplyModules.SLB.SlbParamRow
                {
                    IsSelected = true,
                    Name = flow
                });
            }
            CurveParamView.RefreshViews();
        }

        /// <summary>选择刻度系数文件。</summary>
        private void BrowseCalFileButton_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog
            {
                Title = "选择 EMRT 刻度系数文件",
                Filter = "刻度文件 (*.cal)|*.cal|文本文件 (*.txt)|*.txt|所有文件 (*.*)|*.*",
                FileName = _Config.CalibrationFile
            };
            if (dlg.ShowDialog() == true) _Config.CalibrationFile = dlg.FileName;
        }

        /// <summary>自定义温度曲线：弹出工区一维曲线列表，选中后回填曲线名。</summary>
        private void BrowseTempCurveButton_Click(object sender, RoutedEventArgs e)
        {
            if (_opened == null)
            {
                MessageBox.Show("请先加载工区。", "选择温度曲线", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            List<string> curveNames = _opened.GetAllCurvesInfo()
                .Where(p => p.Value == LoggingDataType.Curve)
                .Select(p => p.Key)
                .ToList();
            if (curveNames.Count == 0)
            {
                MessageBox.Show("工区内没有一维曲线。", "选择温度曲线", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            // 内联构造曲线选择窗口（与 SLB 回波生成窗口保持一致的做法）。
            ListBox listBox = new ListBox
            {
                SelectionMode = SelectionMode.Single,
                Margin = new Thickness(12),
                ItemsSource = curveNames
            };
            if (curveNames.Contains(_Config.InputTempCurve)) listBox.SelectedItem = _Config.InputTempCurve;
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
                Title = "选择温度曲线",
                Width = 420,
                Height = 420,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                Owner = this,
                Content = grid
            };
            ok.Click += (s2, e2) => { win.DialogResult = true; };
            cancel.Click += (s2, e2) => { win.DialogResult = false; };
            if (win.ShowDialog() != true || listBox.SelectedItem == null) return;
            string selected = listBox.SelectedItem.ToString() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(selected)) return;
            _Config.InputTempCurve = selected;
            InputTempCurveTextBox.Text = selected;
            StatusTextBlock.Text = "自定义温度曲线已选为：" + selected;
        }

        /// <summary>叠加级别下拉变化：只有选『指定次数』时对应次数文本框才可用。</summary>
        private void StackLevelComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // 直接按当前下拉值判断，避免绑定回写与事件触发顺序造成状态不同步。
            if (sender is not ComboBox combo) return;
            bool specific = int.TryParse(combo.SelectedValue?.ToString(), out int level) && level == 3;
            if (combo == PhaseLevelComboBox) PhaseStackCountTextBox.IsEnabled = specific;
            else if (combo == EchoLevelComboBox) EchoStackCountTextBox.IsEnabled = specific;
        }

        /// <summary>按当前叠加级别刷新两个指定次数文本框的可用性。</summary>
        private void UpdateStackCountTextBoxState()
        {
            if (PhaseStackCountTextBox == null || EchoStackCountTextBox == null) return;
            PhaseStackCountTextBox.IsEnabled = _Config.PhaseLevel == 3;
            EchoStackCountTextBox.IsEnabled = _Config.EchoLevel == 3;
        }

        /// <summary>自动编组建议按钮：按 TW/TE 判据重新给每组建议角色。</summary>
        private void SuggestRolesButton_Click(object sender, RoutedEventArgs e)
        {
            if (_Config.Groups.Count == 0)
            {
                MessageBox.Show("请先加载工区。", "自动编组", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            ApplyRoleSuggestion(showMessage: true);
        }

        /// <summary>
        /// 按 TW/TE 判据给出编组建议。加载工区后默认调用一次（不弹提示），按钮点击时再调用可覆盖人工修改。
        /// A=长TW短TE、P=超短TW短TE、B=短TW短TE、C=长TW长TE、D=短TW长TE；空组不编入，F=A−B 派生。
        /// </summary>
        private void ApplyRoleSuggestion(bool showMessage)
        {
            if (_Config.Groups.Count == 0) return;
            EchoGroupSpec[] specs = _Config.Groups
                .Select(g => new EchoGroupSpec
                {
                    GroupNo = g.GroupNo,
                    NoE = g.NoE,
                    Tw = g.Tw,
                    Te = g.Te,
                    Selected = g.Selected
                }).ToArray();
            int[] roles = COSL_EchoProAlgorithm.SuggestRoles(specs);
            for (int i = 0; i < _Config.Groups.Count && i < roles.Length; i++)
                _Config.Groups[i].Role = (EchoRoleCOSL)roles[i];
            GroupDataGrid.ItemsSource = null;
            GroupDataGrid.ItemsSource = _Config.Groups;
            if (showMessage)
                StatusTextBlock.Text = "已给出编组建议（A=长TW短TE、B=短TW短TE、C=长TW长TE、D=短TW长TE、P=超短TW短TE），请人工确认。";
        }

        /// <summary>填充深度曲线下拉：仅取工区一维曲线，默认优先选 DEPTH_* 曲线（如 DEPTH_MRT61）。</summary>
        private void FillDepthCurveOptions(MRTAOperator op)
        {
            DepthCurveOptions.Clear();
            foreach (KeyValuePair<string, LoggingDataType> pair in op.GetAllCurvesInfo())
            {
                if (pair.Value != LoggingDataType.Curve) continue;
                if (!DepthCurveOptions.Contains(pair.Key)) DepthCurveOptions.Add(pair.Key);
            }

            string? current = _Config.InputDepthCurve;
            // 已保存配置中的深度曲线若仍在工区内，沿用；否则优先选 DEPTH_*（如 DEPTH_MRT61）。
            if (!string.IsNullOrWhiteSpace(current) && DepthCurveOptions.Contains(current)
                && current.ToUpperInvariant().StartsWith("DEPTH_", StringComparison.Ordinal)) return;

            string? best = DepthCurveOptions
                .OrderBy(n => DepthNameDistance(n)).FirstOrDefault();
            _Config.InputDepthCurve = best ?? string.Empty;
        }

        /// <summary>曲线名与 DEPTH 的接近度：DEPTH_* 最优，DEPTH 次之，包含 DEPTH 再次，其余按长度差。</summary>
        private static int DepthNameDistance(string name)
        {
            string upper = (name ?? string.Empty).ToUpperInvariant();
            if (upper.StartsWith("DEPTH_", StringComparison.Ordinal) && upper.Length > 6) return 0;
            if (upper == "DEPTH") return 10;
            if (upper.Contains("DEPTH")) return 20 + Math.Abs(upper.Length - 5);
            return 1000 + Math.Abs(upper.Length - 5);
        }

        /// <summary>自动查找刻度系数文件：优先工区同目录 *.cal（同名优先，否则取第一个）。</summary>
        private void AutoLocateCalibrationFile(string workspacePath)
        {
            if (!string.IsNullOrWhiteSpace(_Config.CalibrationFile)) return;
            try
            {
                string? dir = System.IO.Path.GetDirectoryName(workspacePath);
                if (string.IsNullOrEmpty(dir) || !System.IO.Directory.Exists(dir)) return;
                string[] calFiles = System.IO.Directory.GetFiles(dir, "*.cal");
                if (calFiles.Length == 0) return;
                string baseName = System.IO.Path.GetFileNameWithoutExtension(workspacePath);
                string? matched = calFiles.FirstOrDefault(f =>
                    string.Equals(System.IO.Path.GetFileNameWithoutExtension(f), baseName,
                        StringComparison.OrdinalIgnoreCase));
                _Config.CalibrationFile = matched ?? calFiles.OrderBy(f => f).First();
            }
            catch (Exception)
            {
                // 目录访问失败时不影响主流程，交由用户自选。
            }
        }

        /// <summary>温度来源单选变化：同步 TempSourceMode 与对应默认曲线名。</summary>
        private void TempSourceRadio_Checked(object sender, RoutedEventArgs e)
        {
            if (sender is not RadioButton radio) return;
            if (!int.TryParse(radio.Tag?.ToString(), out int mode)) return;
            _Config.TempSourceMode = mode;
            if (BrowseTempCurveButton != null) BrowseTempCurveButton.IsEnabled = mode == 3;
            if (mode != 3)
            {
                string? name = COSL_EchoPro.TempCurveNameOfMode(mode);
                if (!string.IsNullOrEmpty(name)) _Config.InputTempCurve = name;
            }
        }

        /// <summary>按已保存的 TempSourceMode 同步单选按钮勾选状态与曲线选择按钮可用性。</summary>
        private void SyncTempSourceRadios()
        {
            RadioButton? target = _Config.TempSourceMode switch
            {
                0 => TempSourceMagnetRadio,
                1 => TempSourceOuterRadio,
                2 => TempSourceTxtRadio,
                3 => TempSourceCustomRadio,
                _ => TempSourceMagnetRadio
            };
            target.IsChecked = true;
            BrowseTempCurveButton.IsEnabled = _Config.TempSourceMode == 3;
        }

        /// <summary>单组阶段1结果：时间域标准回波（供阶段2时深转换）。</summary>
        /// <summary>
        /// 执行（两阶段，对标历史 EchoForm + T2D）：
        /// 阶段1 回波成形 → 时间域 ES/EN/PHAS 诊断曲线 + SpectEchoTime 流；
        /// 阶段2 时深转换 → 深度域 ECHO01.. + 编组 ECHOA/B/C/D/P/F + EchoPara 流；最后保存配置流。
        /// </summary>
        private void ExecuteButton_Click(object sender, RoutedEventArgs e)
        {
            if (_opened == null)
            {
                MessageBox.Show("请先加载工区。", "执行", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            List<EchoGroupSetting> groups = _Config.Groups.Where(g => g.Selected && g.NoE > 0).ToList();
            if (groups.Count == 0)
            {
                MessageBox.Show("没有参与处理的回波组。", "执行", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(_Config.InputDepthCurve)
                || !_opened.GetAllCurvesInfo().ContainsKey(_Config.InputDepthCurve))
            {
                MessageBox.Show("请先选择深度曲线（必填，须为工区内的一维曲线）。", "执行",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                Cursor = Cursors.Wait;
                List<string> written = new List<string>();

                // ── 预处理（新仪器 P/N 相位）：ECHOXAnP/N 交错合并成标准 ECHOX/ECHOY，
                //    深度/温度/相位曲线按深度点数翻倍。对标旧版 EMRT2DNewToolCurveSet.PrePro。
                //    命中后用内存结果替换 groups 与读取源，原始 P/N 曲线不改动。
                StatusTextBlock.Text = "预处理：检测新仪器 P/N 相位回波…";
                Dictionary<string, LoggingDataType> allCurveInfos = _opened.GetAllCurvesInfo();
                bool isNewTool = COSL_NewToolPrePro.IsNewTool(allCurveInfos.Keys.ToList());
                COSL_NewToolPrePro.PreProResult pre = new COSL_NewToolPrePro.PreProResult();
                if (isNewTool)
                {
                    pre = COSL_NewToolPrePro.Build(groups,
                        (string nm, out float[] v, out int nl, out int sp, out float tp, out float bt, out float spc) =>
                        {
                            v = Array.Empty<float>(); nl = 0; sp = 0; tp = 0; bt = 0; spc = 0;
                            Mrta.BaseIO.Base.IWave? w = _opened.ReadWave(nm);
                            if (w == null) return false;
                            v = w.Values ?? Array.Empty<float>();
                            nl = w.DepthSampleCount; sp = w.TimeSampleCount;
                            tp = (float)w.TopDepth; bt = (float)w.BottomDepth; spc = w.DepthSpacing;
                            return true;
                        });
                    if (pre.Detected)
                    {
                        groups = pre.Groups.Where(g => g.Selected && g.NoE > 0).ToList();
                        StatusTextBlock.Text = pre.Message;
                    }
                    else isNewTool = false;
                }

                // ── 准备：刻度因子 / 相位 / 温度曲线 ──
                StatusTextBlock.Text = "阶段1/2：正在生成时间域回波，请稍候…";
                COSL_EchoProAlgorithm.FaceParams face = BuildFaceParams();
                TryBuildCalibration(groups, out float[] echoScale, out float[] echoOffset, out float[] mineLoopCal);

                // 深度曲线原始采样：新仪器 P/N 合并后深度点数翻倍，一维曲线须同步重采样。
                float[] depthRaw0 = _opened.ReadCurveValue(_Config.InputDepthCurve) ?? Array.Empty<float>();
                int preDepthCount = depthRaw0.Length;
                float depTop0 = 0f, depBottom0 = 0f;
                if (preDepthCount > 0)
                {
                    Mrta.BaseIO.Base.ICurve? depCurve = _opened.ReadCurve(_Config.InputDepthCurve);
                    if (depCurve != null) { depTop0 = (float)depCurve.TopDepth; depBottom0 = (float)depCurve.BottomDepth; }
                    else { depBottom0 = preDepthCount - 1f; }
                }

                float[]? plusPhase = null;
                if (face.IsPhaCoSet != COSL_EchoProAlgorithm.PhaseCorrectNone
                    && !string.IsNullOrWhiteSpace(_Config.InputPhaseCurve))
                {
                    plusPhase = _opened.ReadCurveValue(_Config.InputPhaseCurve);
                    if (isNewTool && plusPhase != null && preDepthCount > 0)
                        plusPhase = COSL_NewToolPrePro.ResampleToOneDimensional(
                            plusPhase, depTop0, depBottom0, preDepthCount, preDepthCount * 2);
                }
                float[]? tempRaw = _Config.TempCorrect && !string.IsNullOrWhiteSpace(_Config.InputTempCurve)
                    ? _opened.ReadCurveValue(_Config.InputTempCurve) : null;
                if (tempRaw != null)
                {
                    if (isNewTool && preDepthCount > 0)
                        tempRaw = COSL_NewToolPrePro.ResampleToOneDimensional(
                            tempRaw, depTop0, depBottom0, preDepthCount, preDepthCount * 2);
                    else
                        tempRaw = (float[])tempRaw.Clone();
                    // 旧版 GetTempCorrectCurve 前先修补温度曲线空值（一维，首点取索引 1）。
                    COSL_EchoProAlgorithm.RawCurveDataCorrect(tempRaw, tempRaw.Length, 1, 1);
                }

                // ── 阶段1：逐组成形 → 时间域标准回波 ──
                List<EchoTimeInput> timeEchoes = new List<EchoTimeInput>();
                for (int gi = 0; gi < groups.Count; gi++)
                {
                    EchoGroupSetting g = groups[gi];
                    Dictionary<string, LoggingDataType> allInfos = _opened.GetAllCurvesInfo();
                    string realName = EchoProcessingHelper.PairedEchoName(
                        g.Name, COSL_EchoPro.EchoRealPrefixConst, name => allInfos.ContainsKey(name));
                    string imagName = EchoProcessingHelper.PairedEchoName(
                        g.Name, COSL_EchoPro.EchoImagPrefixConst, name => allInfos.ContainsKey(name));
                    float[]? rawR;
                    float[]? rawX;
                    Mrta.BaseIO.Base.IWave? wave;
                    int numLev;
                    if (isNewTool)
                    {
                        // 预处理结果：内存中的 ECHOXnn/ECHOYnn 已是 P/N 交错合并采样。
                        rawR = pre.EchoX.TryGetValue(realName, out float[]? rx) ? rx : null;
                        rawX = pre.EchoY.TryGetValue(imagName, out float[]? ix) ? ix : null;
                        wave = _opened.ReadWave(COSL_NewToolPrePro.FirstPhaseName(g.Name, "ECHOX"));
                        // 合并后深度点数翻倍；时间采样数 NoE 不变。
                        // 不能读 wave.DepthSampleCount：预处理的 ECHOXnn 仅存在于内存字典，
                        // 工区并无 ECHOXnnP 波形，FirstPhaseName 命中 null 会把 numLev 误算成 2，
                        // 导致成形只取前 2 层、深度域标准组回波整条被铺成同一条。
                        // 合并数组长度 = 深度点数 × NoE，直接反推最可靠。
                        numLev = rawR != null && g.NoE > 0 ? rawR.Length / g.NoE : 0;
                    }
                    else
                    {
                        rawR = _opened.ReadWaveValue(realName);
                        rawX = _opened.ReadWaveValue(imagName);
                        wave = _opened.ReadWave(realName);
                        numLev = wave == null ? 1 : wave.DepthSampleCount;
                    }
                    if (rawR == null)
                    {
                        StatusTextBlock.Text = "警告：组 " + g.GroupNo + " 实部曲线 " + realName + " 读取失败，已跳过。";
                        continue;
                    }
                    long need = (long)numLev * g.NoE;
                    if (rawR.Length < need)
                    {
                        StatusTextBlock.Text = "警告：组 " + g.GroupNo + " 回波数据长度不足（需 " + need + "），已跳过。";
                        continue;
                    }

                    // 孔隙度刻度：按组取该组刻度值；温度因子按 (T+273.15)/(TempCal+273.15)。
                    face.EchoScale = EchoProcessingHelper.ExpandGroupValue(echoScale, gi, numLev);
                    face.EchoOffset = EchoProcessingHelper.ExpandGroupValue(echoOffset, gi, numLev);
                    face.TempFactor = tempRaw == null ? null
                        : EchoProcessingHelper.BuildTempFactorForLength(tempRaw, numLev, _Config.TempCal);

                    // 增益因子：优先 OPERFREQ→MINISWP 自动匹配，否则用手工 RLOOP；因子 = mineLoopCal/RLOOP。
                    face.GainFactor = null;
                    if (_Config.RloopCorrect)
                    {
                        string loopName = _Config.AutoMatchGainCurve
                            ? MatchGainCurveName(gi, g.Frequency)
                            : _Config.InputRloopCurve;
                        float[]? rloop = string.IsNullOrWhiteSpace(loopName) ? null : ReadGainRloop(loopName);
                        if (rloop != null && rloop.Length > 0)
                        {
                            // 新仪器 P/N 合并后深度点数翻倍：增益回路（MINISWP 等，原始深度点数）
                            // 也须按每点重复 2 次翻到 numLev，否则 PadFactor 会把后半段补成 1，
                            // 令合并进来的 N 相层增益丢失、ES/标准组回波整段偏低。
                            float[] rloopLev = isNewTool
                                ? COSL_NewToolPrePro.DoubleDepth(rloop)
                                : EchoProcessingHelper.PadFactor(rloop, numLev);
                            face.GainFactor = COSL_EchoProAlgorithm.BuildGainFactor(rloopLev, mineLoopCal[gi]);
                        }
                    }

                    // 旧版 EchoForm 在 EchoCorrectProcess 前调用 UtilAL.RawCurveDataCorrect 修补空值；
                    // 回波波形首点修补按旧产物口径从第 3 层（索引 2）开始，否则 PHAS/ES/EN 首几层会错。
                    COSL_EchoProAlgorithm.RawCurveDataCorrect(rawR, numLev, g.NoE, 2);
                    float[] echoX = rawX ?? new float[rawR.Length];
                    if (rawX != null) COSL_EchoProAlgorithm.RawCurveDataCorrect(echoX, numLev, g.NoE, 2);
                    COSL_EchoProAlgorithm.EchoFormResult result = COSL_EchoProAlgorithm.Process(
                        rawR, echoX, numLev, g.NoE, plusPhase, face);
                    if (!result.Success)
                    {
                        StatusTextBlock.Text = "组 " + g.GroupNo + " 处理失败：" + result.ErrorMessage;
                        continue;
                    }

                    // 时间域诊断波形（ES/EN/PHAS）的虚拟深度轴：
                    // 新仪器的标准是 ECHOSnn，工区并无 ECHOXnnP 波形，FirstPhaseName 命中 null，
                    // 若此时把 g.NoE（时间采样数 1002）当深度上限，spacing 会被算成 1002/25=40.08，
                    // 与老版本 ES 的 spacing=1.0 不符。改从预处理的原始 P 相深度轴外推：
                    // top=原 top，bottom=top+(合并后深度点数-1)×原间距，间距保持不变。
                    float top;
                    float bottom;
                    if (isNewTool && pre.DepthAxisOfGroup.TryGetValue(g.Name, out var depAxis))
                    {
                        top = depAxis.Top;
                        bottom = top + Math.Max(0, numLev - 1) * depAxis.Spacing;
                    }
                    else
                    {
                        top = wave == null ? 0f : (float)wave.TopDepth;
                        bottom = wave == null ? g.NoE : (float)wave.BottomDepth;
                    }
                    string two = g.GroupNo.ToString("00");
                    // 时间域诊断曲线：ES（实部标准回波）、EN（虚部）、PHAS（相位角）。
                    WriteWaveSafe(COSL_EchoPro.TimeEchoPrefixConst + two, result.Es, g.NoE, top, bottom, written);
                    WriteWaveSafe(COSL_EchoPro.TimeEchoImagPrefixConst + two, result.En, g.NoE, top, bottom, written);
                    if (top > bottom - 1e-6f) top = bottom - 0.0762f;
                    WriteWaveSafe(COSL_EchoPro.PhaseEchoPrefixConst + two, result.Phase, 1, top, bottom, written);

                    timeEchoes.Add(new EchoTimeInput
                    {
                        GroupNo = g.GroupNo,
                        NoE = g.NoE,
                        Tw = g.Tw,
                        Te = g.Te,
                        Frequency = g.Frequency,
                        Role = g.Role,
                        Multiplier = g.Multiplier,
                        Es = result.Es,
                        NumLevTime = numLev
                    });
                }

                if (timeEchoes.Count == 0)
                {
                    MessageBox.Show("所有回波组处理失败，未生成回波。", "执行", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // SpectEchoTime 流：时间域回波组参数（组名后缀、NoE/TW/TE），供反演按历史接口取参。
                WriteTimeEchoFlow(timeEchoes);

                // ── 阶段2：时深转换 → 深度域 ECHO01.. + 编组（算法层统一编排）──
                StatusTextBlock.Text = "阶段2/2：正在做时深转换，请稍候…";
                // 时深索引口径：与老版本一致，按原始深度曲线点数定位 ES 层。
                // 新仪器回波虽经 P/N 合并为 26 层，但 ES 取层仍用原始 13 点深度的索引（0..N-1），
                // 只在 ES 前半段取层；若把深度翻倍成 26 点，索引范围变 0..25，取层位置约翻倍，
                // 导致深度域 ECHO 与老版本逐层错位。故此处不做 DoubleDepth。
                float[] depthRaw = depthRaw0;
                EchoDepthPlan plan = COSL_EchoDepthBuilder.Build(
                    timeEchoes, depthRaw, _Config.DepthScaleFactor, _Config.DepthSpacing,
                    _Config.NoEchoSmoothLevel, _Config.IsReviseFirstEcho, COSL_EchoPro.EchoOutputPrefixConst);
                if (plan.Curves.Count == 0)
                {
                    MessageBox.Show("深度曲线无有效数据，时深转换中止。", "执行", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                // 只负责把算法层算好的曲线写入工区。
                foreach (EchoDepthCurve curve in plan.Curves)
                {
                    if (curve.IsCurve)
                        WriteCurveSafe(curve.Name, curve.Values, plan.Top, plan.Bottom, written);
                    else
                        WriteWaveSafe(curve.Name, curve.Values, curve.NoE, plan.Top, plan.Bottom, written);
                }

                // EchoPara 流：深度域标准组回波参数，供下游反演。
                _opened.WriteFlow(COSL_EchoPro.EchoParaFlowName,
                    Newtonsoft.Json.JsonConvert.SerializeObject(plan.EchoPara, Newtonsoft.Json.Formatting.Indented));
                // 配置流。
                LoggingDataOperationResult flowResult = _opened.WriteFlow(COSL_EchoPro.FlowName, _Config.Save());
                if (flowResult.IsFailure)
                    MessageBox.Show("配置流保存失败：" + flowResult.ErrorMessage, "执行",
                        MessageBoxButton.OK, MessageBoxImage.Warning);

                RefreshCurveParamViews(_opened);
                StatusTextBlock.Text = "回波处理完成（回波生成+时深转换）：写入 " + written.Count + " 条曲线";
                BottomStatusTextBlock.Text = StatusTextBlock.Text;
                MessageBox.Show("回波处理完成，写入 " + written.Count + " 条曲线。", "执行",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("执行失败：" + ex.Message, "执行", MessageBoxButton.OK, MessageBoxImage.Error);
                StatusTextBlock.Text = "执行失败：" + ex.Message;
            }
            finally
            {
                Cursor = null;
            }
        }

        /// <summary>安全写波形并记录名称；top≥bottom 时按间距纠偏。</summary>
        private void WriteWaveSafe(string name, float[] values, int noE, float top, float bottom,
            List<string> written)
        {
            if (values == null || values.Length == 0) return;
            if (top >= bottom) top = bottom - 0.0762f * Math.Max(1, values.Length / Math.Max(1, noE) - 1);
            LoggingDataOperationResult r = _opened!.WriteWaveValue(name, "", values, noE, top, bottom);
            if (r.IsFailure)
                MessageBox.Show("写入 " + name + " 失败：" + r.ErrorMessage, "执行",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            else
                written.Add(name);
        }

        /// <summary>安全写一维曲线并记录名称；top≥bottom 时按间距纠偏。</summary>
        private void WriteCurveSafe(string name, float[] values, float top, float bottom,
            List<string> written)
        {
            if (values == null || values.Length == 0) return;
            if (top >= bottom) top = bottom - 0.0762f * Math.Max(0, values.Length - 1);
            LoggingDataOperationResult r = _opened!.WriteCurveValue(name, "", values, top, bottom);
            if (r.IsFailure)
                MessageBox.Show("写入 " + name + " 失败：" + r.ErrorMessage, "执行",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            else
                written.Add(name);
        }

        /// <summary>写时间域回波参数流（对标 SpectEchoTime），供反演按历史接口取参。</summary>
        private void WriteTimeEchoFlow(List<EchoTimeInput> echoes)
        {
            var items = echoes.Select(t => new
            {
                Name = COSL_EchoPro.TimeEchoPrefixConst + t.GroupNo.ToString("00"),
                t.NoE,
                t.Tw,
                t.Te,
                t.Frequency
            }).ToArray();
            _opened!.WriteFlow(COSL_EchoPro.SpectEchoTimeFlowName,
                Newtonsoft.Json.JsonConvert.SerializeObject(items, Newtonsoft.Json.Formatting.Indented));
        }

        /// <summary>组装算法参数。</summary>
        private COSL_EchoProAlgorithm.FaceParams BuildFaceParams()
        {
            return new COSL_EchoProAlgorithm.FaceParams
            {
                NoEsta = _Config.StartEcho,
                NoEend = _Config.EndEcho,
                LevPha = _Config.PhaseLevel,
                LevStk = _Config.EchoLevel,
                NumStkPha = _Config.PhaseStackCountIn,
                NumStkStk = _Config.EchoStackCountIn,
                Conv = _Config.Conv,
                // 错相三档：0=校正+邻近代替，1=校正+本数据，2=不校正（与算法常量一致）。
                IsPhaCoSet = _Config.PhaseCorrectMode < 0 ? 0 : (_Config.PhaseCorrectMode > 2 ? 2 : _Config.PhaseCorrectMode),
                AbnormalLevMx = _Config.AbnormalLevelMax,
                TempCal = _Config.TempCal
            };
        }

        /// <summary>
        /// 解析 .cal 刻度文件并计算各组刻度斜率/偏移与最小回路刻度。
        /// 孔隙度刻度关闭或文件无效时返回全默认（scale=1、offset=0、mineLoop=1）。
        /// </summary>
        private bool TryBuildCalibration(
            List<EchoGroupSetting> groups,
            out float[] echoScale, out float[] echoOffset, out float[] mineLoopCal)
        {
            int n = groups.Count;
            echoScale = Enumerable.Repeat(1f, n).ToArray();
            echoOffset = new float[n];
            mineLoopCal = Enumerable.Repeat(1f, n).ToArray();
            if (!_Config.CalCorrect || string.IsNullOrWhiteSpace(_Config.CalibrationFile)
                || !System.IO.File.Exists(_Config.CalibrationFile)) return false;

            try
            {
                string content = System.IO.File.ReadAllText(_Config.CalibrationFile);
                COSL_EchoProAlgorithm.CalibrationTable? table = COSL_EchoProAlgorithm.ParseCalibration(
                    content.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries).ToList());
                if (table == null || table.GroupCount == 0) return false;
                // 组采集频率：kHz→Hz（.cal 的 FREQ 为 Hz，如 586.5；组 Frequency 单位与 CFF 一致）。
                float[] freqs = groups.Select(g => g.Frequency).ToArray();
                COSL_EchoProAlgorithm.BuildCalibrationFactors(
                    table, freqs, _Config.ScaleInterpMethod, out echoScale, out echoOffset, out mineLoopCal);
                if (Math.Abs(_Config.TempCal - 25f) < 1e-6f && table.TempCal > 0f)
                    _Config.TempCal = table.TempCal;
                return true;
            }
            catch (Exception ex)
            {
                StatusTextBlock.Text = "刻度文件解析失败：" + ex.Message + "（按无刻度继续）";
                return false;
            }
        }

        /// <summary>按组频率自动匹配 OPERFREQnn → MINISWPnn（匹配规则在通用算法层，这里只提供工区读值）。</summary>
        private string MatchGainCurveName(int groupIndex, float groupFreq)
        {
            Dictionary<string, LoggingDataType> infos = _opened!.GetAllCurvesInfo();
            return EchoProcessingHelper.MatchGainCurveName(
                groupFreq, _Config.FreqMatchTolerance, 32,
                name => infos.ContainsKey(name), name => _opened.ReadCurveValue(name));
        }

        /// <summary>
        /// 读取增益回路曲线（MINISWP / RLOOP）作为 RLOOP 序列。
        /// 多维波（MINISWP，dim&gt;1）按历史口径取每个深度点的最大频点值；一维曲线直接读取。
        /// </summary>
        private float[]? ReadGainRloop(string curveName)
        {
            if (string.IsNullOrWhiteSpace(curveName) || _opened == null) return null;
            Dictionary<string, LoggingDataType> infos = _opened.GetAllCurvesInfo();
            if (!infos.TryGetValue(curveName, out LoggingDataType type)) return null;
            if (type == LoggingDataType.Wave)
            {
                IWave? wave = _opened.ReadWave(curveName);
                if (wave == null) return null;
                return EchoProcessingHelper.BuildRloopFromWave(
                    wave.Values ?? Array.Empty<float>(), wave.DepthSampleCount,
                    wave.TimeSampleCount > 0 ? wave.TimeSampleCount : 1);
            }
            float[]? curve = _opened.ReadCurveValue(curveName);
            return curve == null ? null : EchoProcessingHelper.BuildRloopFromCurve(curve);
        }

        /// <summary>恢复默认参数。</summary>
        private void ResetButton_Click(object sender, RoutedEventArgs e)
        {
            string workspace = _Config.WorkspaceFile;
            COSL_EchoPro fresh = COSL_EchoPro.CreateDefault();
            fresh.WorkspaceFile = workspace;
            fresh.ObservedMode = _Config.ObservedMode;
            _Config = fresh;
            DataContext = _Config;
            GroupDataGrid.ItemsSource = _Config.Groups;
            SyncTempSourceRadios();
            UpdateStackCountTextBoxState();
            StatusTextBlock.Text = "已恢复默认参数（回波组与观测模式保留）。";
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
