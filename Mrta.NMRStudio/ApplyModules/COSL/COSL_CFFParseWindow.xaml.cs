using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Microsoft.Win32;
using Mrta.BaseIO.Base;
using Mrta.BaseIO.Format_CFF;
using Mrta.BaseIO.Format_DLIS;
using Mrta.BaseIO.Format_MRTA;
using Mrta.BaseIO.Format_WIS;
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
    /// 绘图遵循项目约定：深度为纵轴（Y，向下增大），数值为横轴（X）；测井空值 -9999 / -9999.9 跳过。
    /// </remarks>
    public partial class COSL_CFFParseWindow : Window
    {
        private const string Password = "mrtalab2020";
        /// <summary>本模块配置流名（用于工区识别）/ Configuration flow name for workspace recognition.</summary>
        private const string ConfigFlowName = COSL_CFFParse.FlowName;

        private COSL_CFFParse _Config = COSL_CFFParse.CreateDefault();
        private CFFOperator? _operator;

        public COSL_CFFParseWindow()
        {
            InitializeComponent();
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
            UpdateWorkspacePath();
            ScanSource();
        }

        /// <summary>切换输出格式时，自动把工区文件名改为对应扩展名。</summary>
        private void OutputFormatComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (OutputFormatComboBox.SelectedValue is string ext && !string.IsNullOrWhiteSpace(ext))
                _Config.OutputFormat = ext;
            UpdateWorkspacePath();
        }

        /// <summary>工区文件 = 原始数据文件同目录同名，仅扩展名改为输出格式。</summary>
        private void UpdateWorkspacePath()
        {
            string source = _Config.SourceFile;
            if (string.IsNullOrWhiteSpace(source)) return;
            string ext = string.IsNullOrWhiteSpace(_Config.OutputFormat) ? "mrta" : _Config.OutputFormat;
            _Config.WorkspaceFile = Path.ChangeExtension(source, "." + ext);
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
                        IsSelected = true,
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
                AddOrUpdateConfigParamRow(_Config.Save());
                CurveParamView.RefreshViews();

                int selectedCurves = CurveRows.Count(r => r.IsSelected);
                CurveParamView.ScanStatus = string.Format(
                    "已扫描：{0} 条曲线（勾选 {1}）/ {2} 个参数；{3} 组回波；工区：{4}",
                    CurveRows.Count, selectedCurves, ParamRows.Count, op.EchoGroups.Count, _Config.WorkspaceFile);
                DetectModeResultTextBlock.Text = string.Format(
                    "识别结果：中海油服 CFF，{0} 条曲线、{1} 组回波，深度单位 {2}",
                    CurveRows.Count, op.EchoGroups.Count,
                    CurveRows.FirstOrDefault()?.Source?.DepthUnit ?? "以曲线头为准");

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

        /// <summary>替换配置对象并重设 DataContext；绑定负责把属性刷新到界面。</summary>
        private void ApplyConfig(COSL_CFFParse config)
        {
            _Config = config ?? COSL_CFFParse.CreateDefault();
            DataContext = _Config;
            DetectModeResultTextBlock.Text = "识别结果：待扫描后判定";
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
