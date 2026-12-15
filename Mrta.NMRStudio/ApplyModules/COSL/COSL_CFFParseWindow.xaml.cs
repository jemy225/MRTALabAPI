using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Microsoft.Win32;
using Mrta.BaseAL.Logging.COSL;
using Mrta.BaseIO.Base;
using Mrta.BaseIO.Log.Format_CFF;
using Mrta.BaseIO.Log.Format_DLIS;
using Mrta.BaseIO.MRTAIO;
using Mrta.BaseIO.Log.Format_WIS;
using Mrta.BasePar.Log.COSL;
using Mrta.NMRStudio.ApplyModules.SLB;

namespace Mrta.NMRStudio.ApplyModules.COSL
{
    /// <summary>
    /// MRT&A Lab 磁共振技术与应用实验室
    /// COSL-原始数据解析窗口（界面参照 SLB_DlisParseWindow）：加载 CFF 后自动扫描曲线与回波组参数，
    /// 「曲线与参数」「原理与帮助」页复用 SLB 公共控件，执行时把勾选曲线与参数 Flow 写入工区文件。
    /// 工区文件按输出格式取原始数据同名文件（仅换扩展名）。
    /// </summary>
    /// <remarks>
    /// 2026-12-13 按 SLB 原始数据解析界面重写：三页结构 + CurveParamView / HelpView 公共控件，
    /// 数据模型改用 SlbCurveRow / SlbParamRow，保留 CFF 扫描与写入业务逻辑。
    /// 2026-12-14 曲线默认勾选改为白名单（COSL_CFFParse.IsDefaultCurve），曲线页加「仅必选曲线 / 全选曲线」按钮。
    /// 绘图遵循项目约定：深度为纵轴（Y，向下增大），数值为横轴（X）；测井空值 -9999 / -9999.9 跳过。
    /// </remarks>
    public partial class COSL_CFFParseWindow : Window
    {
        private const string Password = "mrtalab2020";
        /// <summary>本模块配置流名（用于工区识别）/ Configuration flow name for workspace recognition.</summary>
        private const string ConfigFlowName = COSL_CFFParse.FlowName;

        private COSL_CFFParse _Config = COSL_CFFParse.CreateDefault();
        private CFFOperator? _operator;
        /// <summary>工区文件位置是否由用户手工指定；手工指定后只改扩展名，不再按原始数据文件重新推导。</summary>
        private bool _WorkspaceFileEdited;

        public COSL_CFFParseWindow()
        {
            InitializeComponent();
            // 观测模式下拉：内置 13 种模式 + 空项（未识别 / 不强行指定）。
            List<string> modes = new List<string> { string.Empty };
            modes.AddRange(COSL_ParseMode.GetAllModes());
            ObservedModeComboBox.ItemsSource = modes;
            DataContext = _Config;
            // 数据访问委托：数据解析窗口的数据源是原始 CFF 文件。
            CurveParamView.ValueReader = ReadCffCurveValue;
        }

        /// <summary>曲线与参数页公共控件暴露的集合/参数值，供扫描逻辑与执行写入使用。</summary>
        private System.Collections.ObjectModel.ObservableCollection<SlbCurveRow> CurveRows { get { return CurveParamView.Curves; } }
        private System.Collections.ObjectModel.ObservableCollection<SlbParamRow> ParamRows { get { return CurveParamView.Parameters; } }
        private Dictionary<string, string> ParameterValues { get { return CurveParamView.ParameterValues; } }

        /// <summary>双击查看曲线时，从原始 CFF 读取采样值（公共控件回调）。</summary>
        private float[]? ReadCffCurveValue(string name, LoggingDataType dataType)
        {
            if (_operator == null)
            {
                MessageBox.Show("请先扫描 CFF 文件。", "查看曲线", MessageBoxButton.OK, MessageBoxImage.Warning);
                return null;
            }
            return dataType == LoggingDataType.Wave
                ? _operator.ReadWaveValue(name)
                : _operator.ReadCurveValue(name);
        }

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            _operator?.Dispose();
            _operator = null;
        }

        #region 文件与模式

        /// <summary>选择原始数据文件：存在则自动扫描，并把工区文件设为同名换扩展名。</summary>
        private void BrowseSourceButton_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog
            {
                Title = "选择原始数据文件",
                Filter = "CFF 数据 (*.cff)|*.cff|所有文件 (*.*)|*.*",
                FileName = _Config.SourceFile
            };
            if (dlg.ShowDialog() != true) return;

            _Config.SourceFile = dlg.FileName;
            _WorkspaceFileEdited = false;
            UpdateWorkspacePath();
            ScanSource();
        }

        /// <summary>切换输出格式时：未手工编辑过则按原始数据文件推导；已编辑则只改扩展名。</summary>
        private void OutputFormatComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (OutputFormatComboBox.SelectedValue is string ext && !string.IsNullOrWhiteSpace(ext))
                _Config.OutputFormat = ext;
            UpdateWorkspacePath();
        }

        /// <summary>
        /// 工区文件位置：用户手工指定时保留其路径/文件名，仅按输出格式补全扩展名；
        /// 否则按原始数据文件同目录同名，仅扩展名改为输出格式。
        /// </summary>
        private void UpdateWorkspacePath()
        {
            string ext = string.IsNullOrWhiteSpace(_Config.OutputFormat) ? "mrta" : _Config.OutputFormat;
            string basePath = _WorkspaceFileEdited ? _Config.WorkspaceFile : _Config.SourceFile;
            if (string.IsNullOrWhiteSpace(basePath)) return;
            basePath = basePath.Trim();
            string target = Path.ChangeExtension(basePath, "." + ext);
            if (!string.Equals(target, _Config.WorkspaceFile, StringComparison.OrdinalIgnoreCase))
                _Config.WorkspaceFile = target;
        }

        /// <summary>
        /// 工区文件位置失去焦点：视为手工指定，按输出格式自动补上扩展名。
        /// 用 dispatched callback 让绑定先写回文本，再规范化路径。
        /// </summary>
        private void WorkspaceFileTextBox_LostFocus(object sender, RoutedEventArgs e)
        {
            string text = WorkspaceFileTextBox.Text ?? string.Empty;
            if (string.IsNullOrWhiteSpace(text)) return;
            _WorkspaceFileEdited = true;
            string ext = string.IsNullOrWhiteSpace(_Config.OutputFormat) ? "mrta" : _Config.OutputFormat;
            string normalized = Path.ChangeExtension(text.Trim(), "." + ext);
            if (!string.Equals(normalized, _Config.WorkspaceFile, StringComparison.Ordinal))
                _Config.WorkspaceFile = normalized;
        }

        /// <summary>扫描源 CFF：填充曲线表与回波组参数表，并更新状态。</summary>
        private void ScanSource()
        {
            string path = _Config.SourceFile;
            if (string.IsNullOrWhiteSpace(path) || !File.Exists(path))
            {
                CurveParamView.ScanStatus = "原始数据文件不存在";
                return;
            }
            try
            {
                Cursor = Cursors.Wait;
                CurveParamView.ScanStatus = "正在扫描，请稍候…";
                _operator?.Dispose();

                CFFOperator op = new CFFOperator();
                LoggingDataOperationResult opened = op.OpenFile(path, Password);
                if (opened.IsFailure)
                {
                    op.Dispose();
                    CurveParamView.ScanStatus = "打开失败：" + opened.ErrorMessage;
                    MessageBox.Show("打开 CFF 失败：" + opened.ErrorMessage, "原始数据解析",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
                _operator = op;

                // 曲线表（框架信息，不含采样值）
                Dictionary<string, LoggingDataType> types = op.GetAllCurvesInfo();
                CurveRows.Clear();
                int no = 0;
                foreach (string name in op.GetCurveNames())
                {
                    CffCurve? c = op.GetCffCurve(name);
                    if (c == null) continue;
                    LoggingDataType type = types.TryGetValue(name, out LoggingDataType t) ? t : LoggingDataType.Curve;
                    CurveRows.Add(new SlbCurveRow
                    {
                        // 与 SLB 数据解析一致：沿用配置中已选曲线，否则按白名单默认勾选必需曲线。
                        IsSelected = _Config.Curves.Contains(c.Name, StringComparer.OrdinalIgnoreCase)
                            || COSL_CFFParse.IsDefaultCurve(c.Name),
                        No = ++no,
                        Name = c.Name,
                        OutputName = c.Name,
                        Unit = c.Unit,
                        DepthSampleCount = c.NumLev,
                        TimeSampleCount = c.Dimension * c.NumPoint > 0 ? c.Dimension * c.NumPoint : 1,
                        TopDepth = c.TopDepth,
                        BottomDepth = c.BottomDepth,
                        DepthSpacing = c.DepthSpacing,
                        DataType = type,
                        ArrayCount = 1,
                        Source = null
                    });
                }

                // 参数表：CFF 的回波组参数流（Flow）作为参数对象
                ParameterValues.Clear();
                string? echoFlow = op.ReadFlow(CFFOperator.EchoGroupsFlowName);
                ParameterValues[CFFOperator.EchoGroupsFlowName] = echoFlow ?? string.Empty;
                ParamRows.Clear();
                ParamRows.Add(new SlbParamRow
                {
                    IsSelected = true,
                    Name = CFFOperator.EchoGroupsFlowName
                });
                SyncConfigFromUi(op);
                DetectAndStoreMode(op);
                AddOrUpdateConfigParamRow(_Config.Save());
                CurveParamView.RefreshViews();

                int selectedCurves = CurveRows.Count(r => r.IsSelected);
                CurveParamView.ScanStatus = string.Format(
                    "已扫描：{0} 条曲线（勾选 {1}）/ {2} 个参数；{3} 组回波；工区：{4}",
                    CurveRows.Count, selectedCurves, ParamRows.Count, op.EchoGroups.Count, _Config.WorkspaceFile);

                foreach (string line in op.Log.Take(30)) Log(line);
                SetStatus($"已扫描：{CurveRows.Count} 条曲线，{op.EchoGroups.Count} 组回波");
            }
            catch (Exception ex)
            {
                CurveParamView.ScanStatus = "扫描失败";
                MessageBox.Show("扫描 CFF 失败：" + ex.Message, "原始数据解析",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                Cursor = null;
            }
        }

        /// <summary>快捷选择：只勾选 COSL 后续处理必需的曲线（白名单），参数表不动。</summary>
        private void SelectRequiredCurvesButton_Click(object sender, RoutedEventArgs e)
        {
            if (CurveRows.Count == 0)
            {
                CurveParamView.ScanStatus = "曲线列表为空，请先扫描 CFF 文件";
                return;
            }
            foreach (SlbCurveRow row in CurveRows)
                row.IsSelected = COSL_CFFParse.IsDefaultCurve(row.Name);
            CurveParamView.RefreshViews();
            SyncConfigFromUi();
            int count = CurveRows.Count(r => r.IsSelected);
            CurveParamView.ScanStatus = "已按白名单勾选 " + count + " 条必需曲线（共 "
                + CurveRows.Count + " 条）";
            Log("快捷选择：仅勾选必需曲线 " + count + " 条");
        }

        /// <summary>快捷选择：全选曲线（参数表不动）。</summary>
        private void SelectAllCurvesButton_Click(object sender, RoutedEventArgs e)
        {
            if (CurveRows.Count == 0)
            {
                CurveParamView.ScanStatus = "曲线列表为空，请先扫描 CFF 文件";
                return;
            }
            foreach (SlbCurveRow row in CurveRows) row.IsSelected = true;
            CurveParamView.RefreshViews();
            SyncConfigFromUi();
            CurveParamView.ScanStatus = "已全选 " + CurveRows.Count + " 条曲线";
            Log("快捷选择：全选曲线 " + CurveRows.Count + " 条");
        }

        /// <summary>加载工区文件：按输出格式选择算子，读取配置 Flow 判定是否正常工区。</summary>
        private void LoadWorkspaceButton_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog
            {
                Title = "选择工区文件",
                Filter = "工区文件 (*.mrta;*.dlis;*.wis)|*.mrta;*.dlis;*.wis|所有文件 (*.*)|*.*",
                FileName = _Config.WorkspaceFile
            };
            if (dlg.ShowDialog() != true) return;

            string path = dlg.FileName;
            if (!File.Exists(path))
            {
                MessageBox.Show("工区文件不存在。", "加载工区", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                using ILoggingDataBaseOperator op = CreateOperatorByExtension(path);
                LoggingDataOperationResult opened = op.OpenFile(path, Password);
                if (opened.IsFailure)
                {
                    MessageBox.Show("打开工区失败：" + opened.ErrorMessage, "加载工区",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
                string? json = op.ReadFlow(ConfigFlowName);
                if (string.IsNullOrEmpty(json))
                {
                    MessageBox.Show("该文件不是正常工区：缺少 " + ConfigFlowName + " 配置流，未做任何操作。",
                        "加载工区", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                ApplyConfig(LoadConfigFromFlow(json));
                AddOrUpdateConfigParamRow(json);
                _Config.WorkspaceFile = path;
                _WorkspaceFileEdited = true;
                Log("已从配置流 " + ConfigFlowName + " 恢复参数（回波组 " + _Config.EchoGroups.Count + " 组）");
                CurveParamView.ScanStatus = "已识别为正常工区并恢复参数：" + path;
                if (!string.IsNullOrWhiteSpace(_Config.SourceFile) && File.Exists(_Config.SourceFile))
                    ScanSource();
            }
            catch (Exception ex)
            {
                MessageBox.Show("加载工区失败：" + ex.Message, "加载工区",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>按扩展名创建对应格式的算子（mrta / dlis / wis）。</summary>
        private static ILoggingDataBaseOperator CreateOperatorByExtension(string path)
        {
            string ext = Path.GetExtension(path);
            if (string.Equals(ext, ".dlis", StringComparison.OrdinalIgnoreCase)
                || string.Equals(ext, ".cls", StringComparison.OrdinalIgnoreCase))
                return new DLISOperator();
            if (string.Equals(ext, ".wis", StringComparison.OrdinalIgnoreCase))
                return new WISOperator();
            return new MRTAOperator();
        }

        #endregion

        #region 执行 / 关闭

        /// <summary>执行：把勾选曲线数据与参数 Flow、配置 Flow 写入工区文件。</summary>
        private void ExecuteButton_Click(object sender, RoutedEventArgs e)
        {
            if (_operator == null)
            {
                MessageBox.Show("请先扫描存在的数据文件。", "执行", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            UpdateWorkspacePath();
            string workspace = _Config.WorkspaceFile;
            if (string.IsNullOrWhiteSpace(workspace))
            {
                MessageBox.Show("无法确定工区文件路径。", "执行", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            SyncConfigFromUi(_operator);
            AddOrUpdateConfigParamRow(_Config.Save());
            CurveParamView.RefreshViews();

            List<SlbCurveRow> selectedCurves = CurveRows.Where(r => r.IsSelected).ToList();
            List<SlbParamRow> selectedParams = ParamRows.Where(r => r.IsSelected).ToList();
            try
            {
                Cursor = Cursors.Wait;
                CurveParamView.ScanStatus = "正在写入工区，请稍候…";

                using (ILoggingDataBaseOperator target = CreateOperatorByExtension(workspace))
                {
                    LoggingDataOperationResult created = target.CreateFile(workspace, Password);
                    if (created.IsFailure)
                    {
                        MessageBox.Show("创建工区失败：" + created.ErrorMessage, "执行",
                            MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }

                    foreach (SlbCurveRow row in selectedCurves)
                    {
                        float[]? values = row.DataType == LoggingDataType.Wave
                            ? _operator.ReadWaveValue(row.Name)
                            : _operator.ReadCurveValue(row.Name);
                        if (values == null) continue;
                        string outName = string.IsNullOrWhiteSpace(row.OutputName) ? row.Name : row.OutputName;
                        float top = (float)row.TopDepth;
                        float bottom = (float)row.BottomDepth;
                        LoggingDataOperationResult result = row.DataType == LoggingDataType.Wave
                            ? target.WriteWaveValue(outName, row.Unit, values, row.TimeSampleCount, top, bottom)
                            : target.WriteCurveValue(outName, row.Unit, values, top, bottom);
                        if (result.IsFailure)
                            MessageBox.Show("写曲线 " + outName + " 失败：" + result.ErrorMessage, "执行",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                    }
                    foreach (SlbParamRow row in selectedParams)
                    {
                        string content = ParameterValues.TryGetValue(row.Name, out string? v) ? v : string.Empty;
                        LoggingDataOperationResult flowResult = target.WriteFlow(row.Name, content);
                        if (flowResult.IsFailure)
                        {
                            MessageBox.Show("写参数 " + row.Name + " 失败：" + flowResult.ErrorMessage,
                                "执行", MessageBoxButton.OK, MessageBoxImage.Warning);
                            continue;
                        }
                        if (string.Equals(row.Name, COSL_CFFParse.FlowName, StringComparison.OrdinalIgnoreCase))
                            Log("配置流 " + row.Name + " 已写入（回波组 " + _Config.EchoGroups.Count + " 组）");
                    }
                }
                CurveParamView.ScanStatus = "写入完成：" + workspace;
                MessageBox.Show("已写入 " + selectedCurves.Count + " 条曲线、" + selectedParams.Count
                    + " 个参数（含配置流）到工区：" + workspace, "执行", MessageBoxButton.OK, MessageBoxImage.Information);
                SetStatus($"写入完成：{selectedCurves.Count} 条曲线 → {workspace}");
                Log($"写入完成：{selectedCurves.Count} 条曲线、{selectedParams.Count} 个参数 → {workspace}");
            }
            catch (Exception ex)
            {
                MessageBox.Show("执行失败：" + ex.Message, "执行",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                Log("执行异常：" + ex.Message);
            }
            finally
            {
                Cursor = null;
            }
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            // 本窗口由 MainWindow 以 Show()（非模态）打开；非模态窗口设置 DialogResult 会抛异常，故直接 Close()。
            Close();
        }

        #endregion

        #region 辅助 / Helpers

        /// <summary>
        /// 从配置 Flow 恢复参数：优先按新 JSON 读取，兼容旧版「源文件\\n输出格式」两行文本。
        /// </summary>
        private static COSL_CFFParse LoadConfigFromFlow(string content)
        {
            string text = content?.Trim() ?? string.Empty;
            if (text.StartsWith("{", StringComparison.Ordinal))
                return COSL_CFFParse.LoadFromJson(text);

            COSL_CFFParse config = COSL_CFFParse.CreateDefault();
            string[] lines = text.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
            if (lines.Length > 0) config.SourceFile = lines[0].Trim();
            if (lines.Length > 1) config.OutputFormat = lines[1].Trim();
            return config;
        }

        /// <summary>
        /// 扫描完成后自动识别观测模式，写入配置对象并刷新界面显示。
        /// 识别参数取自 CFF 实际回波组；命中的模式写入 ObservedMode 供人工确认。
        /// </summary>
        private void DetectAndStoreMode(CFFOperator op)
        {
            List<COSL_ParseMode.EchoGroupPars> pars = op.EchoGroups
                .Select(g => new COSL_ParseMode.EchoGroupPars(g.Te, g.Tw, g.Frequency, g.NoE))
                .ToList();
            COSL_ParseMode.DetectResult result = COSL_ParseMode.Detect(pars);

            _Config.ObservedMode = result.Mode;
            _Config.ObservedModeDetail = result.Detail;
            _Config.ObservedModeGroupCount = result.ValidGroupCount;
            _Config.ObservedModeFrequencyCount = result.FrequencyCount;
            _Config.ObservedModeCandidates.Clear();
            foreach (string candidate in result.Candidates)
                _Config.ObservedModeCandidates.Add(candidate);

            ObservedModeDetailTextBlock.Text = string.IsNullOrEmpty(result.Detail)
                ? "模式识别摘要：无有效回波组"
                : "模式识别摘要：" + result.Detail;

            if (result.IsMatched)
            {
                DetectModeResultTextBlock.Text = string.Format("识别结果：{0}（{1}）",
                    result.Mode, COSL_ParseMode.GetTitle(result.Mode));
                Log(string.Format("观测模式自动识别：{0}（{1}）", result.Mode,
                    COSL_ParseMode.GetTitle(result.Mode)));
            }
            else if (result.Candidates.Count > 0)
            {
                DetectModeResultTextBlock.Text = "识别结果：未严格命中，候选 " +
                    string.Join(" / ", result.Candidates) + "，请人工确认";
                Log("观测模式自动识别：未严格命中，候选 " + string.Join(" / ", result.Candidates));
            }
            else
            {
                DetectModeResultTextBlock.Text = "识别结果：无法判定（回波组 TE / TW / FREQ 无效）";
                Log("观测模式自动识别：无法判定，回波组 TE / TW / FREQ 为空值");
            }
        }

        /// <summary>替换配置对象并重设 DataContext；绑定负责把属性刷新到界面。</summary>
        private void ApplyConfig(COSL_CFFParse config)
        {
            _Config = config ?? COSL_CFFParse.CreateDefault();
            DataContext = _Config;
            DetectModeResultTextBlock.Text = string.IsNullOrEmpty(_Config.ObservedMode)
                ? "识别结果：待扫描后判定"
                : "识别结果：" + _Config.ObservedMode +
                  "（" + COSL_ParseMode.GetTitle(_Config.ObservedMode) + "，从工区恢复）";
            ObservedModeDetailTextBlock.Text = string.IsNullOrEmpty(_Config.ObservedModeDetail)
                ? "模式识别摘要：待扫描后生成"
                : "模式识别摘要：" + _Config.ObservedModeDetail;
        }

        /// <summary>
        /// 在参数表中加入（或刷新）COSL_CFFParse 配置 Flow 行，供界面查看并随执行写入工区。
        /// 该行始终勾选，保证工区可被识别并恢复参数。
        /// </summary>
        private void AddOrUpdateConfigParamRow(string? content)
        {
            string name = COSL_CFFParse.FlowName;
            ParameterValues[name] = string.IsNullOrEmpty(content) ? _Config.Save() : content!;
            SlbParamRow? row = ParamRows.FirstOrDefault(r =>
                string.Equals(r.Name, name, StringComparison.OrdinalIgnoreCase));
            if (row == null)
                ParamRows.Add(new SlbParamRow { IsSelected = true, Name = name });
            else
                row.IsSelected = true;
        }

        /// <summary>
        /// 把当前界面选择与回波分组信息同步到配置对象。
        /// source 为空时保留配置中已有的 EchoGroups，避免加载工区后误清空。
        /// </summary>
        private void SyncConfigFromUi(CFFOperator? source = null)
        {
            _Config.Curves.Clear();
            foreach (SlbCurveRow row in CurveRows.Where(r => r.IsSelected))
                _Config.Curves.Add(string.IsNullOrWhiteSpace(row.OutputName) ? row.Name : row.OutputName);

            _Config.Parameters.Clear();
            foreach (SlbParamRow row in ParamRows.Where(r => r.IsSelected))
                _Config.Parameters.Add(row.Name);

            if (source == null) return;
            _Config.EchoGroups.Clear();
            foreach (CffEchoInfo group in source.EchoGroups)
            {
                _Config.EchoGroups.Add(new COSL_CFFParseEchoGroup
                {
                    GroupNo = group.GroupNo,
                    NameNo = group.NameNo,
                    Name = group.Name,
                    NoE = group.NoE,
                    Te = group.Te,
                    Tw = group.Tw,
                    Frequency = group.Frequency,
                    EchoCurveIndex = group.EchoCurveIndex
                });
            }
        }

        private void SetStatus(string text) => StatusTextBlock.Text = text;

        private void Log(string message)
        {
            if (LogTextBox == null) return;
            LogTextBox.AppendText(DateTime.Now.ToString("HH:mm:ss") + " " + message + Environment.NewLine);
            LogTextBox.ScrollToEnd();
        }

        #endregion
    }
}
