using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Microsoft.Win32;
using Mrta.BaseAL.Logging.SLB;
using Mrta.BaseIO.Base;
using Mrta.BaseIO.Format_DLIS;
using Mrta.BaseIO.Format_MRTA;
using Mrta.BaseIO.Format_WIS;
using Mrta.BasePar.Log.SLB;

namespace Mrta.NMRStudio.ApplyModules.SLB
{
    /// <summary>
    /// MRT&A Lab 磁共振技术与应用实验室
    /// SLB-原始数据解析窗口：加载 DLIS 后自动扫描曲线与参数，按内置白名单勾选目标曲线/参数，
    /// 执行时把勾选曲线数据与参数 Flow、以及 SLB_DlisParse 配置 Flow 一并写入工区文件。
    /// 工区文件按输出格式取原始数据同名文件（仅换扩展名）；加载工区时按配置 Flow 判定是否为正常工区。
    /// </summary>
    /// <remarks>
    /// 2026-12-12 按用户新流程重构：自动扫描、复选框勾选、输出名称、左右布局、双击看图/看值、
    /// 执行复制数据、工区加载判定，并清理配置操作等冗余按钮。
    /// 2026-12-12 二次改造：默认勾选清单内置到 SLB_DlisParse；曲线表加类型/深度采样点数/时间采样点数；
    /// 表头加筛选；底部信息框单击显示属性；一维默认曲线图、二维默认热力图。
    /// 2026-12-12 三次改造：曲线与参数页、原理与帮助页抽为公共控件 SlbCurveParamView / SlbHelpView，
    /// 供后续 SLB 模块复用；本窗口保留扫描/加载/写入业务逻辑，数据模型改用 SlbCurveRow / SlbParamRow。
    /// 绘图遵循项目约定：深度为纵轴（Y，向下增大），数值为横轴（X）；测井空值 -9999 / -9999.9 跳过。
    /// </remarks>
    public partial class SLB_DlisParseWindow : Window
    {
        private const string Password = "mrtalab2020";

        private SLB_DlisParse _Config = SLB_DlisParse.CreateDefault();

        public SLB_DlisParseWindow()
        {
            InitializeComponent();
            DataContext = _Config;
            // 数据访问委托：数据解析窗口的数据源是原始 DLIS 文件。
            CurveParamView.ValueReader = ReadDlisCurveValue;
        }

        /// <summary>曲线与参数页公共控件暴露的集合/参数值，供扫描逻辑与执行写入使用。</summary>
        private System.Collections.ObjectModel.ObservableCollection<SlbCurveRow> CurveRows { get { return CurveParamView.Curves; } }
        private System.Collections.ObjectModel.ObservableCollection<SlbParamRow> ParamRows { get { return CurveParamView.Parameters; } }
        private Dictionary<string, string> ParameterValues { get { return CurveParamView.ParameterValues; } }

        /// <summary>双击查看曲线时，从原始 DLIS 读取采样值（公共控件回调）。</summary>
        private float[]? ReadDlisCurveValue(string name, LoggingDataType dataType)
        {
            if (string.IsNullOrWhiteSpace(_Config.SourceFile) || !File.Exists(_Config.SourceFile))
            {
                MessageBox.Show("原始数据文件不存在，无法读取曲线。", "查看曲线",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return null;
            }
            using (DLISOperator op = new DLISOperator())
            {
                LoggingDataOperationResult opened = op.OpenFile(_Config.SourceFile, Password);
                if (opened.IsFailure)
                {
                    MessageBox.Show("打开 DLIS 失败：" + opened.ErrorMessage, "查看曲线",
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

        #region 文件与模式

        /// <summary>选择原始数据文件：存在则自动扫描，并把工区文件设为同名换扩展名。</summary>
        private void BrowseSourceButton_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog
            {
                Title = "选择原始数据文件",
                Filter = "DLIS/CLS 数据 (*.cls;*.dlis)|*.cls;*.dlis|所有文件 (*.*)|*.*",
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

        /// <summary>扫描源 DLIS：填充曲线表与参数表，按配置默认勾选，并识别仪器模式。</summary>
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
                using (DLISOperator op = new DLISOperator())
                {
                    LoggingDataOperationResult opened = op.OpenFile(path, Password);
                    if (opened.IsFailure)
                    {
                        CurveParamView.ScanStatus = "打开失败：" + opened.ErrorMessage;
                        MessageBox.Show("打开 DLIS 失败：" + opened.ErrorMessage, "原始数据解析",
                            MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }

                    // 曲线表（框架信息，不含采样值）
                    List<BaseCurve> curves = op.GetAllCurvesNullValuesList();
                    CurveRows.Clear();
                    List<string> curveNames = new List<string>();
                    for (int i = 0; i < curves.Count; i++)
                    {
                        BaseCurve c = curves[i];
                        bool selected = _Config.Curves.Contains(c.Name, StringComparer.OrdinalIgnoreCase)
                            || SLB_DlisParse.IsDefaultCurve(c.Name);
                        CurveRows.Add(new SlbCurveRow
                        {
                            IsSelected = selected,
                            No = i + 1,
                            Name = c.Name,
                            OutputName = selected ? c.Name : c.Name,
                            Unit = c.Unit,
                            DepthSampleCount = c.DepthSampleCount,
                            TimeSampleCount = c.TimeSampleCount > 0 ? c.TimeSampleCount : 1,
                            TopDepth = c.TopDepth,
                            BottomDepth = c.BottomDepth,
                            DepthSpacing = c.DepthSpacing,
                            DataType = c.DataType,
                            ArrayCount = c.ArrayCount > 0 ? c.ArrayCount : 1,
                            Source = c
                        });
                        curveNames.Add(c.Name);
                    }

                    // 参数表（DLIS 的 Flow 即参数对象）
                    ParameterValues.Clear();
                    foreach (string flowName in op.GetFlowNameList())
                        ParameterValues[flowName] = op.ReadFlow(flowName) ?? string.Empty;

                    ParamRows.Clear();
                    foreach (KeyValuePair<string, string> pair in ParameterValues)
                    {
                        ParamRows.Add(new SlbParamRow
                        {
                            IsSelected = _Config.Parameters.Contains(pair.Key, StringComparer.OrdinalIgnoreCase)
                                || SLB_DlisParse.IsDefaultParameter(pair.Key),
                            Name = pair.Key
                        });
                    }
                    CurveParamView.RefreshViews();

                    int selectedCurves = CurveRows.Count(r => r.IsSelected);
                    int selectedParams = ParamRows.Count(r => r.IsSelected);
                    CurveParamView.ScanStatus = string.Format(
                        "已扫描：{0} 条曲线（勾选 {1}）/ {2} 个参数（勾选 {3}）；工区：{4}",
                        CurveRows.Count, selectedCurves, ParamRows.Count, selectedParams, _Config.WorkspaceFile);

                    string mode = SLB_DlisParseMode.Detect(curveNames, ParameterValues);
                    if (string.IsNullOrEmpty(mode))
                        DetectModeResultTextBlock.Text = "识别结果：未发现识别特征";
                    else
                    {
                        _Config.InstrumentMode = mode;
                        DetectModeResultTextBlock.Text = "识别结果：" + mode;
                    }
                }
            }
            catch (Exception ex)
            {
                CurveParamView.ScanStatus = "扫描失败";
                MessageBox.Show("扫描 DLIS 失败：" + ex.Message, "原始数据解析",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                Cursor = null;
            }
        }

        /// <summary>加载工区文件：按输出格式选择算子，读取 SLB_DlisParse Flow 判定是否正常工区。</summary>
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
                string? json = op.ReadFlow(SLB_DlisParse.FlowName);
                if (string.IsNullOrEmpty(json))
                {
                    MessageBox.Show("该文件不是正常工区：缺少 " + SLB_DlisParse.FlowName + " 配置流，未做任何操作。",
                        "加载工区", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                ApplyConfig(SLB_DlisParse.LoadFromJson(json));
                _Config.WorkspaceFile = path;
                CurveParamView.ScanStatus = "已识别为正常工区并恢复参数：" + path;
                DetectModeResultTextBlock.Text = "识别结果：" + _Config.InstrumentMode;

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

        /// <summary>替换配置对象并重设 DataContext；绑定负责把属性刷新到界面。</summary>
        private void ApplyConfig(SLB_DlisParse config)
        {
            _Config = config;
            DataContext = _Config;
            DetectModeResultTextBlock.Text = "识别结果：待扫描后判定";
        }

        #endregion

        #region 执行 / 关闭

        /// <summary>执行：把勾选曲线数据与参数 Flow、配置 Flow 写入工区文件。</summary>
        private void ExecuteButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_Config.SourceFile) || !File.Exists(_Config.SourceFile))
            {
                MessageBox.Show("请先选择存在的数据文件。", "执行", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            UpdateWorkspacePath();
            string workspace = _Config.WorkspaceFile;
            if (string.IsNullOrWhiteSpace(workspace))
            {
                MessageBox.Show("无法确定工区文件路径。", "执行", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            List<SlbCurveRow> selectedCurves = CurveRows.Where(r => r.IsSelected).ToList();
            List<SlbParamRow> selectedParams = ParamRows.Where(r => r.IsSelected).ToList();
            if (selectedCurves.Count == 0 && selectedParams.Count == 0)
            {
                MessageBox.Show("请至少勾选一条曲线或一个参数。", "执行", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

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

                    using (DLISOperator source = new DLISOperator())
                    {
                        LoggingDataOperationResult opened = source.OpenFile(_Config.SourceFile, Password);
                        if (opened.IsFailure)
                        {
                            MessageBox.Show("打开原始数据失败：" + opened.ErrorMessage, "执行",
                                MessageBoxButton.OK, MessageBoxImage.Error);
                            return;
                        }
                        foreach (SlbCurveRow row in selectedCurves)
                        {
                            float[]? values = row.DataType switch
                            {
                                LoggingDataType.Wave => source.ReadWaveValue(row.Name),
                                LoggingDataType.Array => source.ReadArrayValue(row.Name),
                                _ => source.ReadCurveValue(row.Name)
                            };
                            if (values == null) continue;
                            string outName = string.IsNullOrWhiteSpace(row.OutputName) ? row.Name : row.OutputName;
                            float top = (float)row.TopDepth;
                            float bottom = (float)row.BottomDepth;
                            LoggingDataOperationResult result = row.DataType switch
                            {
                                LoggingDataType.Wave => target.WriteWaveValue(outName, row.Unit, values,
                                    row.TimeSampleCount, top, bottom),
                                LoggingDataType.Array => target.WriteArrayValue(outName, row.Unit, values,
                                    row.ArrayCount, row.TimeSampleCount, top, bottom),
                                _ => target.WriteCurveValue(outName, row.Unit, values, top, bottom)
                            };
                            if (result.IsFailure)
                                MessageBox.Show("写曲线 " + outName + " 失败：" + result.ErrorMessage, "执行",
                                    MessageBoxButton.OK, MessageBoxImage.Warning);
                        }
                        foreach (SlbParamRow row in selectedParams)
                        {
                            string content = ParameterValues.TryGetValue(row.Name, out string? v) ? v : string.Empty;
                            target.WriteFlow(row.Name, content);
                        }
                    }
                    SyncConfigFromSelection(selectedCurves, selectedParams);
                    target.WriteFlow(SLB_DlisParse.FlowName, _Config.Save());
                }
                CurveParamView.ScanStatus = "写入完成：" + workspace;
                MessageBox.Show("已写入 " + selectedCurves.Count + " 条曲线、" + selectedParams.Count
                    + " 个参数及配置流到工区：" + workspace, "执行", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("执行失败：" + ex.Message, "执行",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                Cursor = null;
            }
        }

        /// <summary>把当前勾选结果同步回配置（曲线名、参数名），供 Flow 序列化保存。</summary>
        private void SyncConfigFromSelection(List<SlbCurveRow> selectedCurves, List<SlbParamRow> selectedParams)
        {
            _Config.Curves.Clear();
            foreach (SlbCurveRow row in selectedCurves)
                if (!string.IsNullOrWhiteSpace(row.Name)) _Config.Curves.Add(row.Name);

            _Config.Parameters.Clear();
            foreach (SlbParamRow row in selectedParams)
                if (!string.IsNullOrWhiteSpace(row.Name)) _Config.Parameters.Add(row.Name);
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            // 本窗口由 MainWindow 以 Show()（非模态）打开；非模态窗口设置 DialogResult 会抛
            // InvalidOperationException 导致界面无响应，故直接 Close()。
            Close();
        }

        #endregion
    }
}
