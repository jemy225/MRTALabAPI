using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;
using Mrta.BaseIO.Base;
using Mrta.BaseIO.Log.Format_DLIS;
using Mrta.BaseIO.Tools;
using OxyPlot;
using OxyPlot.Axes;
using OxyPlot.Series;
using Mrta.NMRStudio.PlotTests;

namespace Mrta.NMRStudio.DataTests
{
    /// <summary>
    /// MRT&A Lab 磁共振技术与应用实验室
    /// DLIS 读写器全功能可视化测试窗口：参照 WIS 测试界面，重点验证文件打开、文件信息扫描、曲线信息扫描，
    /// 不同类型曲线的读 / 改 / 写，以及参数的读取与修改。
    /// Visual full-feature test window for the DLIS reader/writer, modeled on the WIS test window:
    /// file opening, file/curve information scanning, read-edit-write of every curve type and parameter editing.
    /// </summary>
    /// <remarks>
    /// 安全约束 / Safety constraint: 原始样例文件始终以 FileAccess.Read 只读打开，绝不写回；
    /// 所有「改 / 写」操作只作用于「工作副本」（默认 写测试.dlis）。
    /// Real sample files are always opened read-only and never written back; every edit/write targets
    /// the work copy (写测试.dlis by default) only.
    /// 绘图遵循项目约定：深度为纵坐标（Y，向下增大），数值为横坐标（X）；测井空值 -9999 / -9999.9 跳过。
    /// Plotting follows the project convention: depth on Y (increasing downward), value on X;
    /// logging null values -9999 / -9999.9 are skipped.
    /// </remarks>
    public partial class DLISOperatorTestWindow : Window
    {
        /// <summary>数值表最多显示的点数，避免大曲线卡界面 / Max rows shown in the value grid</summary>
        private const int MaxValueRows = 3000;
        /// <summary>绘图最多使用的点数 / Max points used for plotting</summary>
        private const int MaxPlotPoints = 20000;

        private readonly CurveChart _Chart;
        private readonly ObservableCollection<DlisCurveInfoRow> _CurveRows = new ObservableCollection<DlisCurveInfoRow>();
        private readonly ObservableCollection<DlisValueRow> _ValueRows = new ObservableCollection<DlisValueRow>();
        private readonly ObservableCollection<string> _CurveNames = new ObservableCollection<string>();
        private readonly ObservableCollection<string> _FlowNames = new ObservableCollection<string>();
        private readonly List<DlisCurveInfoRow> _AllCurveRows = new List<DlisCurveInfoRow>();
        private readonly Dictionary<string, float[]> _CurveValues = new Dictionary<string, float[]>(StringComparer.OrdinalIgnoreCase);
        private readonly Dictionary<string, string> _FlowContents = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        private FileStream? _SourceStream;
        private DLISOperator? _Source;
        private string _SourcePath = string.Empty;
        private long _SourceLength;
        private DateTime _SourceWriteTimeUtc;
        private DlisCurveInfoRow? _SelectedMeta;
        private string _SelectedCurveName = string.Empty;
        private bool _SuppressSelectionEvents;

        /// <summary>
        /// 抑制消息框，仅供自动化冒烟测试使用；正常交互时始终为 false。
        /// Suppresses message boxes for automated smoke tests only; always false during normal interaction.
        /// </summary>
        internal static bool SuppressDialogs { get; set; }

        /// <summary>创建窗口并初始化绘图板与下拉列表 / Creates the window and initializes plotters and lists.</summary>
        public DLISOperatorTestWindow()
        {
            InitializeComponent();
            _Chart = new CurveChart(CurvePlot);
            CurveInfoDataGrid.ItemsSource = _CurveRows;
            ValueDataGrid.ItemsSource = _ValueRows;
            CurveNameComboBox.ItemsSource = _CurveNames;
            FlowListBox.ItemsSource = _FlowNames;

            List<string> samples = DLISReadWriteTests.GetSampleFiles();
            if (samples.Count > 0) FilePathTextBox.Text = samples[0];
            WorkCopyTextBox.Text = DLISReadWriteTests.WriteTestFilePath;
            foreach (string file in samples) CopySourceComboBox.Items.Add(file);
            if (CopySourceComboBox.Items.Count > 0) CopySourceComboBox.SelectedIndex = 0;
            CopyTargetTextBox.Text = DLISReadWriteTests.WriteTestFilePath;

            Log("就绪：点「选择文件...」指定源文件，再点「打开(只读)」与「刷新全部信息」。");
            Log("安全约束：源文件以 FileAccess.Read 只读打开；所有「改 / 写」只作用于工作副本，绝不修改原始样例。");
            Log("坐标约定：深度为纵轴（Y，向下增大），数值为横轴（X）。");
            Log("样例目录 / Sample directory: " + DLISReadWriteTests.SampleDirectory);
        }

        #region 通用辅助 / Shared helpers

        /// <summary>当前源文件路径 / Current source file path</summary>
        private string CurrentSourcePath
        {
            get { return FilePathTextBox.Text?.Trim() ?? string.Empty; }
        }

        /// <summary>当前密钥 / Current password</summary>
        private string Password
        {
            get { return PasswordTextBox.Text?.Trim() ?? string.Empty; }
        }

        /// <summary>当前工作副本路径 / Current work-copy path</summary>
        private string WorkCopyPath
        {
            get { return WorkCopyTextBox.Text?.Trim() ?? string.Empty; }
        }

        /// <summary>写入一条日志 / Appends a log line.</summary>
        private void Log(string message)
        {
            LogList.Items.Add(DateTime.Now.ToString("HH:mm:ss", CultureInfo.InvariantCulture) + "  " + message);
            if (LogList.Items.Count > 0) LogList.ScrollIntoView(LogList.Items[LogList.Items.Count - 1]);
        }

        /// <summary>执行操作并捕获异常 / Runs an action and captures exceptions.</summary>
        private void Run(string title, Action action)
        {
            try
            {
                action();
                Log(title + "：完成");
            }
            catch (Exception ex)
            {
                Log(title + "：异常 " + ex.GetType().Name + " - " + ex.Message);
            }
        }

        /// <summary>记录操作结果 / Logs an operation result.</summary>
        private void LogResult(string title, LoggingDataOperationResult result)
        {
            Log(title + "：" + (result.IsSuccess ? "成功" : "失败 - " + result.ErrorMessage));
        }

        /// <summary>格式化浮点数 / Formats a float value.</summary>
        private static string Format(double value)
        {
            return value.ToString("0.0000", CultureInfo.InvariantCulture);
        }

        /// <summary>拼接前若干个采样值 / Joins the first few sample values.</summary>
        private static string ValuesText(IReadOnlyList<float> values, int max)
        {
            int count = Math.Min(max, values.Count);
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < count; i++)
            {
                if (i > 0) sb.Append(", ");
                sb.Append(Format(values[i]));
            }
            if (values.Count > count) sb.Append(" ... (共 ").Append(values.Count).Append(" 点)");
            return sb.ToString();
        }

        /// <summary>逐点比较两组采样值 / Compares two sample arrays element by element.</summary>
        private static bool Same(float[]? actual, float[] expected)
        {
            if (actual == null || actual.Length != expected.Length) return false;
            for (int i = 0; i < expected.Length; i++)
                if (Math.Abs(actual[i] - expected[i]) > 1e-3f) return false;
            return true;
        }

        /// <summary>解析文本框中的浮点数 / Parses a float from a text box.</summary>
        private static bool TryParseFloat(string? text, out float value)
        {
            return float.TryParse(text?.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out value);
        }

        /// <summary>确保源文件已以只读方式打开 / Ensures the source file is open read-only.</summary>
        private bool EnsureSourceOpen()
        {
            if (_Source != null) return true;
            string path = CurrentSourcePath;
            if (string.IsNullOrWhiteSpace(path) || !File.Exists(path))
            {
                Log("打开失败：源文件不存在 / Source file not found: " + path);
                return false;
            }
            try
            {
                FileStream fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
                DLISOperator op = new DLISOperator();
                LoggingDataOperationResult result = op.OpenFile(fs, Password);
                if (result.IsFailure)
                {
                    op.Dispose();
                    fs.Dispose();
                    LogResult("OpenFile(只读)", result);
                    return false;
                }
                _SourceStream = fs;
                _Source = op;
                _SourcePath = path;
                FileInfo info = new FileInfo(path);
                _SourceLength = info.Length;
                _SourceWriteTimeUtc = info.LastWriteTimeUtc;
                LogResult("OpenFile(只读流)", result);
                Log("  文件 / File: " + info.Name + "，大小 / Size: " + (info.Length / 1024.0 / 1024.0).ToString("F2") + " MB");
                StatusTextBlock.Text = "已只读打开 / Read-only: " + info.Name;
                return true;
            }
            catch (Exception ex)
            {
                Log("打开失败：异常 " + ex.GetType().Name + " - " + ex.Message);
                return false;
            }
        }

        /// <summary>关闭源文件并释放只读流 / Closes the source file and releases the read-only stream.</summary>
        private void CloseSource()
        {
            _Source?.Dispose();
            _Source = null;
            _SourceStream?.Dispose();
            _SourceStream = null;
            _SourcePath = string.Empty;
        }

        /// <summary>校验写入目标，拒绝与源文件相同的路径 / Validates the write target and rejects the source path.</summary>
        private bool ValidateTarget(string target)
        {
            if (string.IsNullOrWhiteSpace(target))
            {
                Log("写入已阻止：工作副本路径为空 / Work-copy path is empty");
                return false;
            }
            try
            {
                if (string.Equals(Path.GetFullPath(target), Path.GetFullPath(_SourcePath), StringComparison.OrdinalIgnoreCase))
                {
                    Log("写入已阻止：目标与源文件相同，原始样例必须保持只读 / Target equals source; samples stay read-only");
                    return false;
                }
            }
            catch (Exception ex)
            {
                Log("写入已阻止：路径无效 / Invalid path - " + ex.Message);
                return false;
            }
            if (!SuppressDialogs && File.Exists(target)
                && MessageBox.Show("工作副本已存在，将按当前内容整体重建，是否继续？", "写入工作副本",
                    MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
                return false;
            return true;
        }

        /// <summary>
        /// 若当前只读打开的源文件恰好就是即将写入的目标，先释放只读流，避免文件被占用。
        /// Releases the read-only source stream when it is the same file as the write target,
        /// so the target can be rebuilt without a file-lock conflict.
        /// </summary>
        private void ReleaseSourceIfSameAs(string target)
        {
            if (_Source == null || string.IsNullOrWhiteSpace(_SourcePath) || string.IsNullOrWhiteSpace(target)) return;
            try
            {
                if (string.Equals(Path.GetFullPath(_SourcePath), Path.GetFullPath(target), StringComparison.OrdinalIgnoreCase))
                {
                    CloseSource();
                    Log("已释放以该目标为源的只读流，避免写入时文件占用 / Released the read-only source before rebuilding it");
                }
            }
            catch (Exception)
            {
                // 路径异常时保持原状 / Keep the current state when path normalization fails.
            }
        }

        /// <summary>按名称查找曲线元数据行 / Finds a curve metadata row by name.</summary>
        private DlisCurveInfoRow? FindRow(string name)
        {
            for (int i = 0; i < _AllCurveRows.Count; i++)
                if (string.Equals(_AllCurveRows[i].Name, name, StringComparison.OrdinalIgnoreCase)) return _AllCurveRows[i];
            return null;
        }

        #endregion

        #region 扫描 / Scanning

        /// <summary>
        /// 从已打开的只读源提取全部曲线 / 参数快照。
        /// Takes a full curve/parameter snapshot from an opened read-only operator.
        /// </summary>
        private static void TakeSnapshot(DLISOperator op, out List<CopyCurve> curves,
            out List<KeyValuePair<string, string>> flows, out List<DlisCurveInfoRow> rows,
            out Dictionary<string, float[]> values)
        {
            curves = new List<CopyCurve>();
            flows = new List<KeyValuePair<string, string>>();
            rows = new List<DlisCurveInfoRow>();
            values = new Dictionary<string, float[]>(StringComparer.OrdinalIgnoreCase);

            Dictionary<string, LoggingDataType> info = op.GetAllCurvesInfo();
            foreach (BaseCurve f in op.GetAllCurvesNullValuesList())
            {
                float[] v = op.ReadCurveValue(f.Name) ?? Array.Empty<float>();
                values[f.Name] = v;
                DlisCurve? dc = f as DlisCurve;
                int[] dims = dc?.Dimensions ?? new int[] { 1 };
                int per = 1;
                foreach (int d in dims) per *= Math.Max(1, d);
                LoggingDataType type = info.TryGetValue(f.Name, out LoggingDataType t) ? t : f.DataType;
                DlisCurveInfoRow row = new DlisCurveInfoRow
                {
                    No = rows.Count + 1,
                    Name = f.Name,
                    DataType = type,
                    Unit = f.Unit,
                    DepthUnit = f.DepthUnit,
                    SourceDepthUnit = f.SourceDepthUnit,
                    DepthUnitFactor = f.DepthUnitFactor,
                    TopDepth = f.TopDepth,
                    BottomDepth = f.BottomDepth,
                    DepthSpacing = f.DepthSpacing,
                    DepthSampleCount = per > 0 ? v.Length / per : v.Length,
                    TimeSampleCount = f.TimeSampleCount,
                    ArrayCount = f.ArrayCount,
                    SamplePoints = v.Length,
                    Dimensions = dims,
                    FrameName = dc?.FrameName ?? string.Empty,
                    FrameNumber = dc?.FrameNumber ?? 0
                };
                rows.Add(row);
                curves.Add(new CopyCurve
                {
                    Name = row.Name,
                    Unit = row.Unit,
                    DepthUnit = row.DepthUnit,
                    Type = type,
                    Top = row.TopDepth,
                    Bottom = row.BottomDepth,
                    TimeCount = Math.Max(1, row.TimeSampleCount),
                    ArrayCount = Math.Max(1, row.ArrayCount),
                    Values = (float[])v.Clone()
                });
            }
            foreach (string name in op.GetFlowNameList())
                flows.Add(new KeyValuePair<string, string>(name, op.ReadFlow(name) ?? string.Empty));
        }

        /// <summary>扫描并刷新全部信息 / Scans the source and refreshes all tabs.</summary>
        private void ScanAll()
        {
            if (!EnsureSourceOpen()) return;
            Stopwatch sw = Stopwatch.StartNew();
            TakeSnapshot(_Source!, out List<CopyCurve> ignoredCurves, out List<KeyValuePair<string, string>> flows,
                out List<DlisCurveInfoRow> rows, out Dictionary<string, float[]> values);
            sw.Stop();

            _AllCurveRows.Clear();
            _AllCurveRows.AddRange(rows);
            _CurveValues.Clear();
            foreach (KeyValuePair<string, float[]> pair in values) _CurveValues[pair.Key] = pair.Value;
            _CurveNames.Clear();
            foreach (DlisCurveInfoRow row in rows) _CurveNames.Add(row.Name);
            _FlowNames.Clear();
            _FlowContents.Clear();
            foreach (KeyValuePair<string, string> pair in flows)
            {
                _FlowNames.Add(pair.Key);
                _FlowContents[pair.Key] = pair.Value;
            }

            ApplyCurveFilter();
            FileInfo info = new FileInfo(_SourcePath);
            long points = rows.Sum(r => (long)r.SamplePoints);
            int curveCount = rows.Count(r => r.DataType == LoggingDataType.Curve);
            int waveCount = rows.Count(r => r.DataType == LoggingDataType.Wave);
            int arrayCount = rows.Count(r => r.DataType == LoggingDataType.Array);
            CurveInfoSummary.Text = "共 " + rows.Count + " 条曲线（Curve=" + curveCount + " / Wave=" + waveCount
                + " / Array=" + arrayCount + "），" + _FlowNames.Count + " 个参数，扫描 " + sw.ElapsedMilliseconds + " ms";
            FileInfoSummary.Text = "扫描完成 / Scan done: " + rows.Count + " 条曲线，" + _FlowNames.Count
                + " 个参数，" + points + " 个采样点";
            FillFileInfo(sw.ElapsedMilliseconds, points, curveCount, waveCount, arrayCount);
            Log("扫描完成 / Scan done：" + rows.Count + " 条曲线（名称 + 深度 + 单位 + 类型 + 维度），"
                + _FlowNames.Count + " 个参数，" + points + " 个采样点，耗时 " + sw.ElapsedMilliseconds + " ms");
            Log("只读校验 / Read-only check: 大小=" + info.Length + "（打开时 " + _SourceLength
                + "），时间戳未变=" + (info.LastWriteTimeUtc == _SourceWriteTimeUtc));
        }

        /// <summary>按名称过滤刷新曲线信息表 / Refreshes the curve info grid with the current name filter.</summary>
        private void ApplyCurveFilter()
        {
            string filter = CurveFilterTextBox.Text?.Trim() ?? string.Empty;
            _SuppressSelectionEvents = true;
            try
            {
                _CurveRows.Clear();
                foreach (DlisCurveInfoRow row in _AllCurveRows)
                {
                    if (filter.Length == 0 || row.Name.IndexOf(filter, StringComparison.OrdinalIgnoreCase) >= 0)
                        _CurveRows.Add(row);
                }
            }
            finally
            {
                _SuppressSelectionEvents = false;
            }
        }

        /// <summary>填充「文件信息」页 / Fills the file information tab.</summary>
        private void FillFileInfo(long scanMs, long points, int curveCount, int waveCount, int arrayCount)
        {
            FileInfo info = new FileInfo(_SourcePath);
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("========== 1. 文件信息扫描 / File information scan ==========");
            sb.AppendLine("文件名称 / File name      : " + info.Name);
            sb.AppendLine("完整路径 / Full path      : " + info.FullName);
            sb.AppendLine("文件大小 / File size      : " + info.Length + " 字节 (" + (info.Length / 1024.0 / 1024.0).ToString("F2") + " MB)");
            sb.AppendLine("修改时间 / Last write     : " + info.LastWriteTime.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture));
            sb.AppendLine("打开方式 / Open mode      : FileAccess.Read + OpenFile(Stream)，只读 / read-only");
            sb.AppendLine("格式版本 / Format         : DLIS v1 (RP66 V1)");
            sb.AppendLine("深度单位 / Depth unit     : " + (_AllCurveRows.Count > 0 ? _AllCurveRows[0].DepthUnit : "m")
                + "（读出已统一换算为米 / depths normalized to metres on read）");
            sb.AppendLine("原始深度单位 / Native     : " + (_AllCurveRows.Count > 0 ? _AllCurveRows[0].SourceDepthUnit : "m")
                + "（到米系数 / factor to metres = "
                + (_AllCurveRows.Count > 0 ? _AllCurveRows[0].DepthUnitFactor : 1f).ToString("F6", CultureInfo.InvariantCulture)
                + "）");
            sb.AppendLine("扫描耗时 / Scan elapsed   : " + scanMs + " ms");
            sb.AppendLine();
            sb.AppendLine("---------- 扫描统计 / Scan statistics ----------");
            sb.AppendLine("曲线总数 / Curve count    : " + _AllCurveRows.Count);
            sb.AppendLine("  一维曲线 / Curve        : " + curveCount);
            sb.AppendLine("  二维波形 / Wave         : " + waveCount);
            sb.AppendLine("  阵列曲线 / Array        : " + arrayCount);
            sb.AppendLine("参数数量 / Parameters     : " + _FlowNames.Count);
            sb.AppendLine("采样点总数 / Samples      : " + points);
            sb.AppendLine();
            sb.AppendLine("---------- 安全约束 / Safety ----------");
            sb.AppendLine("· 源文件以 FileAccess.Read 打开，CloseFile 只释放内存模型，不写回。");
            sb.AppendLine("  The source is opened read-only; CloseFile releases the model without writing back.");
            sb.AppendLine("· 所有「改 / 写」按钮只作用于工作副本：");
            sb.AppendLine("  " + WorkCopyPath);
            sb.AppendLine("  All edit/write buttons target the work copy only.");
            sb.AppendLine("· 打开时记录大小 " + _SourceLength + " 字节；当前 " + info.Length + " 字节，时间戳未变 = "
                + (info.LastWriteTimeUtc == _SourceWriteTimeUtc));
            sb.AppendLine();
            sb.AppendLine("---------- 曲线清单（前 40 条）/ Curve list (first 40) ----------");
            foreach (DlisCurveInfoRow r in _AllCurveRows.Take(40))
                sb.AppendLine("  " + r.No.ToString().PadLeft(3) + "  " + r.Name.PadRight(26) + r.DisplayType.PadRight(8)
                    + " 深度 " + Format(r.TopDepth) + " ~ " + Format(r.BottomDepth)
                    + "  点数 " + r.SamplePoints);
            FileInfoTextBox.Text = sb.ToString();
        }

        #endregion

        #region 写入工作副本 / Writing the work copy

        /// <summary>从当前内存快照构建写入内容（含所有修改）/ Builds the write payload from the in-memory snapshot.</summary>
        private void BuildSnapshot(out List<CopyCurve> curves, out List<KeyValuePair<string, string>> flows)
        {
            curves = new List<CopyCurve>();
            foreach (DlisCurveInfoRow row in _AllCurveRows)
            {
                float[] v = _CurveValues.TryGetValue(row.Name, out float[]? cached) ? cached : Array.Empty<float>();
                if (v.Length == 0) continue;
                curves.Add(new CopyCurve
                {
                    Name = row.Name,
                    Unit = row.Unit,
                    DepthUnit = row.DepthUnit,
                    Type = row.DataType,
                    Top = row.TopDepth,
                    Bottom = row.BottomDepth,
                    TimeCount = Math.Max(1, row.TimeSampleCount),
                    ArrayCount = Math.Max(1, row.ArrayCount),
                    Values = (float[])v.Clone()
                });
            }
            flows = new List<KeyValuePair<string, string>>();
            foreach (string name in _FlowNames)
                flows.Add(new KeyValuePair<string, string>(name,
                    _FlowContents.TryGetValue(name, out string? content) ? content : string.Empty));
        }

        /// <summary>
        /// 把快照整体写入目标 DLIS 文件（新建 / 覆盖）；AutoFlush=false，CloseFile 一次性落盘。
        /// Writes the whole snapshot into the target DLIS file; AutoFlush is disabled so CloseFile writes once.
        /// </summary>
        private bool WriteSnapshotTo(string target, List<CopyCurve> curves,
            List<KeyValuePair<string, string>> flows, out string message)
        {
            message = string.Empty;
            try
            {
                ReleaseSourceIfSameAs(target);
                string? directory = Path.GetDirectoryName(target);
                if (!string.IsNullOrEmpty(directory)) Directory.CreateDirectory(directory);
                Stopwatch sw = Stopwatch.StartNew();
                int failures = 0;
                using (DLISOperator dst = new DLISOperator())
                {
                    LoggingDataOperationResult create = dst.CreateFile(target, Password);
                    if (create.IsFailure) { message = create.ErrorMessage ?? string.Empty; return false; }
                    dst.AutoFlush = false;
                    foreach (CopyCurve c in curves)
                    {
                        // 快照深度按 DepthUnit 反算为米后再写入（库内统一米）。
                        // Convert snapshot depths from DepthUnit to metres before writing.
                        float factor = DepthUnitConverter.Factor(c.DepthUnit);
                        float top = c.Top * factor;
                        float bottom = c.Bottom * factor;
                        LoggingDataOperationResult r;
                        if (c.Type == LoggingDataType.Wave)
                            r = dst.WriteWaveValue(c.Name, c.Unit, c.Values, c.TimeCount, top, bottom);
                        else if (c.Type == LoggingDataType.Array)
                            r = dst.WriteArrayValue(c.Name, c.Unit, c.Values, c.ArrayCount, c.TimeCount, top, bottom);
                        else
                            r = dst.WriteCurveValue(c.Name, c.Unit, c.Values, top, bottom);
                        if (r.IsFailure)
                        {
                            failures++;
                            if (failures <= 5) Log("  曲线写入失败 / Curve write failed: " + c.Name + " - " + r.ErrorMessage);
                        }
                    }
                    foreach (KeyValuePair<string, string> pair in flows)
                    {
                        LoggingDataOperationResult r = dst.WriteFlow(pair.Key, pair.Value);
                        if (r.IsFailure) failures++;
                    }
                    dst.CloseFile();
                }
                sw.Stop();
                if (failures > 0) { message = failures + " 项写入失败 / write failures"; return false; }
                FileInfo info = new FileInfo(target);
                message = "已写入 " + curves.Count + " 条曲线、" + flows.Count + " 个参数，文件大小 "
                    + (info.Length / 1024.0 / 1024.0).ToString("F2") + " MB，耗时 " + sw.ElapsedMilliseconds + " ms";
                return true;
            }
            catch (Exception ex)
            {
                message = "异常 " + ex.GetType().Name + " - " + ex.Message;
                return false;
            }
        }

        /// <summary>只读打开目标文件并输出统计 / Opens the target read-only and reports statistics.</summary>
        private void VerifyTarget(string target, string? curveName, string? flowName, out string detail)
        {
            StringBuilder sb = new StringBuilder();
            detail = string.Empty;
            using (FileStream fs = new FileStream(target, FileMode.Open, FileAccess.Read, FileShare.Read))
            using (DLISOperator op = new DLISOperator())
            {
                LoggingDataOperationResult open = op.OpenFile(fs, Password);
                sb.AppendLine("OpenFile(只读回读) / Reopen read-only: " + (open.IsSuccess ? "成功" : "失败 - " + open.ErrorMessage));
                if (open.IsFailure) { detail = sb.ToString(); return; }
                List<string> names = op.GetCurveNames();
                List<string> flows = op.GetFlowNameList();
                sb.AppendLine("曲线数 / Curve count: " + names.Count + "    参数数 / Parameter count: " + flows.Count);
                if (!string.IsNullOrEmpty(curveName))
                {
                    float[]? values = op.ReadCurveValue(curveName);
                    float[]? expected = _CurveValues.TryGetValue(curveName, out float[]? cached) ? cached : null;
                    bool match = expected != null && Same(values, expected);
                    sb.AppendLine("曲线 " + curveName + "：点数=" + (values?.Length ?? 0)
                        + "，与当前修改值一致 / matches edited values = " + match);
                    sb.AppendLine("  前若干值 / First values: " + ValuesText(values ?? Array.Empty<float>(), 12));
                }
                if (!string.IsNullOrEmpty(flowName))
                {
                    string? content = op.ReadFlow(flowName);
                    string? expected = _FlowContents.TryGetValue(flowName, out string? cached) ? cached : null;
                    sb.AppendLine("参数 " + flowName + " = " + content);
                    sb.AppendLine("  与当前修改值一致 / matches edited value = " + (content == expected));
                }
                op.CloseFile();
            }
            detail = sb.ToString();
        }

        #endregion

        #region 文件操作 / File operations

        private void BtnSelectFile_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog
            {
                Filter = "DLIS 文件|*.dlis|所有文件|*.*",
                CheckFileExists = true,
                FileName = CurrentSourcePath
            };
            if (dialog.ShowDialog() == true)
            {
                CloseSource();
                FilePathTextBox.Text = dialog.FileName;
                Log("选择文件 / File selected: " + dialog.FileName);
                BtnOpenFile_Click(sender, e); // 选择后直接打开 / Open immediately after selection
            }
        }

        private void BtnOpenFile_Click(object sender, RoutedEventArgs e)
        {
            Run("打开文件并扫描", () =>
            {
                CloseSource();
                if (!EnsureSourceOpen()) return;
                ScanAll();
                MainTab.SelectedIndex = 0;
                Log("生命周期演示 / Lifecycle: OpenFile(只读) → 扫描 → 保持打开供各页读取；关闭文件时释放。");
            });
        }

        private void BtnCloseFile_Click(object sender, RoutedEventArgs e)
        {
            Run("关闭文件", () =>
            {
                CloseSource();
                StatusTextBlock.Text = "文件已关闭 / File closed";
                Log("CloseFile：只读流已释放，源文件未被写入 / read-only stream released, source untouched");
            });
        }

        private void BtnConvertToMrta_Click(object sender, RoutedEventArgs e)
        {
            string source = CurrentSourcePath;
            if (_Source == null || !File.Exists(source))
            {
                Log("请先打开 DLIS 源文件 / Open a DLIS source file first");
                StatusTextBlock.Text = "尚未打开源文件 / No source file opened";
                return;
            }
            SaveFileDialog dialog = new SaveFileDialog
            {
                Filter = "MRTA 文件|*.mrta|所有文件|*.*",
                DefaultExt = ".mrta",
                OverwritePrompt = true,
                FileName = Path.GetFileNameWithoutExtension(source) + ".mrta"
            };
            if (dialog.ShowDialog() != true) return;
            ConversionResult result = ConvertToMrtaForTest(dialog.FileName, true);
            StatusTextBlock.Text = result.Success
                ? "已转换为 MRTA / MRTA written: " + result.WrittenCurves + " 条曲线"
                : "转换失败 / Conversion failed: " + result.Message;
        }

        /// <summary>把当前窗口已打开的 DLIS 数据转换为 MRTA；供自动化冒烟测试调用。</summary>
        internal ConversionResult ConvertToMrtaForTest(string targetPath, bool verify)
        {
            string source = CurrentSourcePath;
            if (_Source == null)
                return new ConversionResult { Message = "未打开 DLIS 源文件 / No DLIS source is open" };
            return FormatConversionEngine.ConvertToMrta(_Source, "DLIS", source, targetPath, verify, Log);
        }

        private void BtnRefreshAll_Click(object sender, RoutedEventArgs e)
        {
            Run("刷新全部信息", () =>
            {
                ScanAll();
                MainTab.SelectedIndex = 0;
            });
        }

        private void BtnNewWorkCopy_Click(object sender, RoutedEventArgs e)
        {
            Run("新建工作副本", () =>
            {
                if (!EnsureSourceOpen()) return;
                string target = WorkCopyPath;
                if (!ValidateTarget(target)) return;
                BuildSnapshot(out List<CopyCurve> curves, out List<KeyValuePair<string, string>> flows);
                bool ok = WriteSnapshotTo(target, curves, flows, out string message);
                Log((ok ? "工作副本写入成功 / Work copy written: " : "工作副本写入失败 / Write failed: ") + message);
                if (ok)
                {
                    VerifyTarget(target, null, null, out string detail);
                    Log(detail.TrimEnd());
                }
            });
        }

        private void Window_Closing(object sender, CancelEventArgs e)
        {
            CloseSource();
        }

        private void BtnClearLog_Click(object sender, RoutedEventArgs e)
        {
            LogList.Items.Clear();
            Log("日志已清空 / Log cleared");
        }

        #endregion

        #region 1. 文件信息 / File info

        private void BtnScanFileInfo_Click(object sender, RoutedEventArgs e)
        {
            Run("扫描文件信息", () =>
            {
                ScanAll();
                MainTab.SelectedIndex = 0;
            });
        }

        #endregion

        #region 2. 曲线信息 / Curve info

        private void BtnRefreshCurveInfo_Click(object sender, RoutedEventArgs e)
        {
            Run("刷新曲线信息", () =>
            {
                ScanAll();
                MainTab.SelectedIndex = 1;
            });
        }

        private void CurveFilterTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            ApplyCurveFilter();
            CurveInfoSummary.Text = "显示 " + _CurveRows.Count + " / " + _AllCurveRows.Count + " 条曲线";
        }

        private void CurveInfoDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (_SuppressSelectionEvents) return;
            if (CurveInfoDataGrid.SelectedItem is DlisCurveInfoRow row)
            {
                _SuppressSelectionEvents = true;
                try { CurveNameComboBox.Text = row.Name; }
                finally { _SuppressSelectionEvents = false; }
                CurvePropertySummary.Text = row.Name + " | " + row.DisplayType + " | " + row.Unit
                    + " | 深度 " + Format(row.TopDepth) + " ~ " + Format(row.BottomDepth)
                    + " " + row.DepthUnit + "（原始 " + row.SourceDepthUnit
                    + " ×" + row.DepthUnitFactor.ToString("F6", CultureInfo.InvariantCulture)
                    + "） | 点数 " + row.SamplePoints;
                ReadSelectedCurve(true);
            }
        }

        #endregion

        #region 3. 曲线读改写 / Curve read-edit-write

        private void CurveNameComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (_SuppressSelectionEvents) return;
            string name = CurveNameComboBox.Text?.Trim() ?? string.Empty;
            DlisCurveInfoRow? row = FindRow(name);
            if (row == null) return;
            CurvePropertySummary.Text = row.Name + " | " + row.DisplayType + " | " + row.Unit
                + " | 深度 " + Format(row.TopDepth) + " ~ " + Format(row.BottomDepth)
                + " " + row.DepthUnit + "（原始 " + row.SourceDepthUnit
                + " ×" + row.DepthUnitFactor.ToString("F6", CultureInfo.InvariantCulture)
                + "） | 点数 " + row.SamplePoints;
            // 热力图模式下切换二维曲线时自动读取，保证图形随所选曲线刷新。
            // Auto-read a 2-D curve in heat-map mode so the plot follows the selection.
            if (IsLoaded && ViewModeComboBox.SelectedIndex == 1 && SliceCountOf(row) > 1)
                ReadSelectedCurve(true);
        }

        /// <summary>
        /// 读取当前选中的曲线（按类型分别调用 ReadCurve / ReadWave / ReadArray），填充属性、数值表并绘图。
        /// Reads the selected curve using the type-specific API, fills metadata, the value grid and the plot.
        /// </summary>
        private void ReadSelectedCurve(bool withObject)
        {
            if (!EnsureSourceOpen()) return;
            string name = CurveNameComboBox.Text?.Trim() ?? string.Empty;
            if (name.Length == 0) { Log("读取：未选择曲线 / No curve selected"); return; }
            DlisCurveInfoRow? row = FindRow(name);
            if (row == null) { Log("读取：未找到曲线 / Curve not found: " + name); return; }
            _SelectedCurveName = name;
            _SelectedMeta = row;

            float[] values;
            switch (row.DataType)
            {
                case LoggingDataType.Wave:
                    IWave? wave = withObject ? _Source!.ReadWave(name) : null;
                    values = _Source!.ReadWaveValue(name) ?? _CurveValues[name];
                    Log("ReadWave" + (withObject ? "" : " (仅数值 / values only)") + "：" + name
                        + "，TimeSampleCount=" + (wave?.TimeSampleCount ?? row.TimeSampleCount)
                        + "，点数=" + values.Length);
                    break;
                case LoggingDataType.Array:
                    IArray? array = withObject ? _Source!.ReadArray(name) : null;
                    values = _Source!.ReadArrayValue(name) ?? _CurveValues[name];
                    Log("ReadArray" + (withObject ? "" : " (仅数值 / values only)") + "：" + name
                        + "，ArrayCount=" + (array?.ArrayCount ?? row.ArrayCount)
                        + "，TimeSampleCount=" + (array?.TimeSampleCount ?? row.TimeSampleCount)
                        + "，点数=" + values.Length);
                    break;
                default:
                    ICurve? curve = withObject ? _Source!.ReadCurve(name) : null;
                    values = _Source!.ReadCurveValue(name) ?? _CurveValues[name];
                    Log("ReadCurve" + (withObject ? "" : " (仅数值 / values only)") + "：" + name
                        + "，Unit=" + (curve?.Unit ?? row.Unit)
                        + "，深度 " + Format(curve?.TopDepth ?? row.TopDepth) + " ~ " + Format(curve?.BottomDepth ?? row.BottomDepth)
                        + "，点数=" + values.Length);
                    break;
            }
            _CurveValues[name] = values;

            CurveNameEditTextBox.Text = row.Name;
            CurveUnitEditTextBox.Text = row.Unit;
            CurveTopEditTextBox.Text = Format(row.TopDepth);
            CurveBottomEditTextBox.Text = Format(row.BottomDepth);
            CurveSpacingEditTextBox.Text = Format(row.DepthSpacing);
            CurveTimeEditTextBox.Text = row.TimeSampleCount.ToString(CultureInfo.InvariantCulture);
            CurveValueSummary.Text = name + " | " + row.DisplayType + " | " + row.Unit
                + " | 深度 " + Format(row.TopDepth) + " ~ " + Format(row.BottomDepth)
                + " | 间距 " + Format(row.DepthSpacing) + " | 共 " + values.Length + " 点"
                + (values.Length > MaxValueRows ? "（表格仅显示前 " + MaxValueRows + " 点）" : "");

            BuildValueRows(row, values);
            DrawSelected(row, values);
        }

        private void BtnReadCurve_Click(object sender, RoutedEventArgs e)
        {
            Run("读取曲线对象与数值", () => ReadSelectedCurve(true));
        }

        private void BtnReadValuesOnly_Click(object sender, RoutedEventArgs e)
        {
            Run("仅读取数值", () => ReadSelectedCurve(false));
        }

        /// <summary>构建可编辑的数值表 / Builds the editable value grid.</summary>
        private void BuildValueRows(DlisCurveInfoRow row, float[] values)
        {
            _ValueRows.Clear();
            int sliceCount = SliceCountOf(row);
            if (sliceCount < 1 || sliceCount > values.Length || values.Length % sliceCount != 0) sliceCount = 1;
            int count = Math.Min(MaxValueRows, values.Length);
            float step = row.DepthSpacing > 0 ? row.DepthSpacing : 0.1f;
            for (int i = 0; i < count; i++)
            {
                int index = i;
                float[] target = values;
                // 二维曲线的扁平数组按「深度点 × 切片」排列，深度按深度点递增而非逐值递增。
                // A 2-D curve is flattened as depth x slice; depth advances per depth point, not per value.
                _ValueRows.Add(new DlisValueRow(i, row.TopDepth + (i / sliceCount) * step,
                    i % sliceCount, values[i], v => { target[index] = v; }));
            }
        }

        /// <summary>
        /// 每个深度点的数值个数（二维曲线的切片数）：优先用 DIMENSIONS 乘积，
        /// 元数据缺失时回退到 ArrayCount / TimeSampleCount。
        /// Values per depth point (slice count): prefer the product of DIMENSIONS,
        /// falling back to ArrayCount / TimeSampleCount when metadata is missing.
        /// </summary>
        private static int SliceCountOf(DlisCurveInfoRow row)
        {
            if (row.Dimensions != null && row.Dimensions.Length > 0)
            {
                long per = 1;
                foreach (int d in row.Dimensions) per *= Math.Max(1, d);
                if (per > 1 && per <= int.MaxValue) return (int)per;
            }
            if (row.DataType == LoggingDataType.Array)
                return Math.Max(1, row.ArrayCount * row.TimeSampleCount);
            if (row.DataType == LoggingDataType.Wave) return Math.Max(1, row.TimeSampleCount);
            return 1;
        }

        /// <summary>按当前显示模式绘图（深度 Y / 数值 X）/ Draws the plot for the current view mode.</summary>
        private void DrawSelected(DlisCurveInfoRow row, float[] values)
        {
            if (values.Length == 0) { Log("绘图跳过：数据为空 / Empty data, plot skipped"); return; }
            int sliceCount = SliceCountOf(row);
            if (sliceCount < 1 || sliceCount > values.Length || values.Length % sliceCount != 0) sliceCount = 1;
            int depthCount = Math.Max(1, values.Length / sliceCount);

            if (ViewModeComboBox.SelectedIndex == 1)
            {
                if (sliceCount <= 1)
                {
                    Log("热力图：当前为一维曲线（每深度点仅 1 个值），请选二维曲线 Wave / Array；现按折线显示。");
                }
                else
                {
                    int step = depthCount > 2000 ? (int)Math.Ceiling(depthCount / 2000.0) : 1;
                    int shown = (depthCount + step - 1) / step;
                    double[,] matrix = new double[shown, sliceCount];
                    double[] depths = new double[shown];
                    float stepDepth = row.DepthSpacing > 0 ? row.DepthSpacing : 0.1f;
                    for (int d = 0; d < shown; d++)
                    {
                        int di = Math.Min(depthCount - 1, d * step);
                        depths[d] = row.TopDepth + di * stepDepth;
                        for (int s = 0; s < sliceCount; s++)
                        {
                            int src = di * sliceCount + s;
                            matrix[d, s] = src < values.Length ? values[src] : double.NaN;
                        }
                    }
                    DrawDlisHeatMap(matrix, depths, row, sliceCount);
                    return;
                }
            }

            int stride = values.Length > MaxPlotPoints
                ? (int)Math.Ceiling(values.Length / (double)MaxPlotPoints) : 1;
            int n = (depthCount + stride - 1) / stride;
            float[] x = new float[n];
            float[] y = new float[n];
            float plotStepDepth = row.DepthSpacing > 0 ? row.DepthSpacing : 0.1f;
            int slice = 0;
            if (int.TryParse(SliceIndexTextBox.Text?.Trim(), out int parsed)) slice = Math.Max(0, parsed);
            if (sliceCount > 1 && slice >= sliceCount) slice = sliceCount - 1;
            for (int i = 0; i < n; i++)
            {
                int depthIndex = Math.Min(depthCount - 1, i * stride);
                int src = Math.Min(values.Length - 1, depthIndex * sliceCount + slice);
                x[i] = values[src];
                y[i] = row.TopDepth + depthIndex * plotStepDepth;
            }
            _Chart.Draw(new List<CurveChart.Series>
            {
                new CurveChart.Series
                {
                    Name = row.Name + (sliceCount > 1 ? " [slice " + slice + "]" : ""),
                    X = x,
                    Y = y,
                    Color = OxyColors.SteelBlue,
                    Thickness = 2
                }
            }, ChkShowMarkers.IsChecked == true, row.Name + " (" + row.Unit + ")",
                "深度 Depth (" + row.DepthUnit + ")");
        }

        /// <summary>
        /// MRT&A Lab 磁共振技术与应用实验室
        /// 绘制 DLIS 二维曲线热力图：X 为切片序号，Y 为真实深度（向下增大），离散色块显示；
        /// 测井空值 -9999 / -9999.9 转为 NaN 跳过，颜色轴按有效值范围固定，避免被空值压成一片。
        /// Draws the DLIS 2-D heat map: slice index on X, real depth on Y (increasing downward),
        /// discrete color cells; logging nulls become NaN and the color axis uses the valid data range.
        /// </summary>
        private void DrawDlisHeatMap(double[,] matrix, double[] depths, DlisCurveInfoRow row, int sliceCount)
        {
            int depthCount = matrix.GetLength(0);
            // OxyPlot 的 Data 索引为 [列(X), 行(Y)]，输入为 [深度(Y), 切片(X)]，需转置。
            // OxyPlot indexes Data as [column(X), row(Y)]; input is [depth(Y), slice(X)], so transpose.
            double[,] plotData = new double[sliceCount, depthCount];
            double min = double.PositiveInfinity, max = double.NegativeInfinity;
            bool any = false;
            for (int d = 0; d < depthCount; d++)
            {
                for (int s = 0; s < sliceCount; s++)
                {
                    double v = matrix[d, s];
                    bool valid = !double.IsNaN(v) && !double.IsInfinity(v) && v > -9000;
                    plotData[s, d] = valid ? v : double.NaN;
                    if (valid)
                    {
                        any = true;
                        if (v < min) min = v;
                        if (v > max) max = v;
                    }
                }
            }
            if (!any) { min = 0; max = 1; }
            if (max - min < 1e-9)
            {
                double pad = Math.Max(1.0, Math.Abs(min) * 0.01);
                min -= pad;
                max += pad;
            }

            double y0 = depths.Length > 0 ? depths[0] : row.TopDepth;
            double y1 = depths.Length > 1 ? depths[depths.Length - 1] : y0;
            double yStep = depthCount > 1 ? Math.Abs(y1 - y0) / (depthCount - 1)
                : (row.DepthSpacing > 0 ? row.DepthSpacing : 0.1);
            if (y1 <= y0) y1 = y0 + yStep;

            PlotModel model = new PlotModel
            {
                Title = row.Name + " 热力图 / HeatMap",
                TitleFontSize = 13,
                TextColor = OxyColors.Black,
                PlotAreaBackground = OxyColors.WhiteSmoke,
                Background = OxyColors.White
            };
            model.Axes.Add(new LinearAxis
            {
                Position = AxisPosition.Bottom,
                Title = "时间片 / 探头 Slice",
                TitleFontSize = 12,
                FontSize = 11,
                Minimum = -0.5,
                Maximum = sliceCount - 0.5,
                MajorStep = 1,
                MajorGridlineStyle = LineStyle.Solid,
                MajorGridlineColor = OxyColors.LightGray
            });
            model.Axes.Add(new LinearAxis
            {
                Position = AxisPosition.Left,
                Title = "深度 Depth (m)",
                TitleFontSize = 12,
                FontSize = 11,
                StartPosition = 1,
                EndPosition = 0,
                Minimum = y0 - yStep / 2,
                Maximum = y1 + yStep / 2,
                MajorGridlineStyle = LineStyle.Solid,
                MajorGridlineColor = OxyColors.LightGray
            });
            model.Axes.Add(new LinearColorAxis
            {
                Position = AxisPosition.Right,
                Title = "数值 Value (" + row.Unit + ")",
                TitleFontSize = 12,
                FontSize = 11,
                Palette = OxyPalettes.Jet(128),
                Minimum = min,
                Maximum = max
            });
            model.Series.Add(new HeatMapSeries
            {
                X0 = 0,
                X1 = Math.Max(0, sliceCount - 1),
                Y0 = y0,
                Y1 = y1,
                Data = plotData,
                Interpolate = true
            });
            CurvePlot.Model = model;
            Log("热力图 / HeatMap：" + row.Name + "，" + depthCount + " 个深度点 × " + sliceCount
                + " 个切片，有效值范围 " + Format(min) + " ~ " + Format(max));
        }

        private void BtnApplyCurveMeta_Click(object sender, RoutedEventArgs e)
        {
            Run("应用曲线属性修改", () =>
            {
                if (_SelectedMeta == null) { Log("请先选择并读取一条曲线 / Select and read a curve first"); return; }
                DlisCurveInfoRow row = _SelectedMeta;
                string newName = CurveNameEditTextBox.Text?.Trim() ?? row.Name;
                if (newName.Length == 0) newName = row.Name;
                row.Unit = CurveUnitEditTextBox.Text?.Trim() ?? row.Unit;
                if (TryParseFloat(CurveTopEditTextBox.Text, out float top)) row.TopDepth = top;
                if (TryParseFloat(CurveBottomEditTextBox.Text, out float bottom)) row.BottomDepth = bottom;
                if (TryParseFloat(CurveSpacingEditTextBox.Text, out float spacing) && spacing > 0) row.DepthSpacing = spacing;
                if (int.TryParse(CurveTimeEditTextBox.Text?.Trim(), out int time) && time > 0) row.TimeSampleCount = time;
                if (!string.Equals(newName, row.Name, StringComparison.Ordinal))
                {
                    if (_CurveValues.TryGetValue(row.Name, out float[]? vals)) { _CurveValues.Remove(row.Name); _CurveValues[newName] = vals; }
                    row.Name = newName;
                    _CurveNames.Clear();
                    foreach (DlisCurveInfoRow r in _AllCurveRows) _CurveNames.Add(r.Name);
                    CurveNameComboBox.Text = newName;
                    _SelectedCurveName = newName;
                }
                ApplyCurveFilter();
                Log("属性已更新 / Metadata updated: " + row.Name + " | " + row.Unit + " | "
                    + Format(row.TopDepth) + " ~ " + Format(row.BottomDepth) + " | 间距 " + Format(row.DepthSpacing)
                    + " | TimeCount=" + row.TimeSampleCount + "（写入工作副本时生效）");
            });
        }

        private void BtnEditValue_Click(object sender, RoutedEventArgs e)
        {
            Run("按索引修改采样值", () =>
            {
                if (_SelectedMeta == null || !_CurveValues.TryGetValue(_SelectedCurveName, out float[]? values))
                {
                    Log("请先选择并读取一条曲线 / Select and read a curve first");
                    return;
                }
                if (!int.TryParse(EditIndexTextBox.Text?.Trim(), out int index) || index < 0 || index >= values.Length)
                {
                    Log("索引越界 / Index out of range (0 ~ " + (values.Length - 1) + ")");
                    return;
                }
                if (!TryParseFloat(EditValueTextBox.Text, out float newValue))
                {
                    Log("新值不是有效数字 / New value is not a number");
                    return;
                }
                float old = values[index];
                values[index] = newValue;
                if (index < _ValueRows.Count) _ValueRows[index].SetValueSilently(newValue);
                Log("已修改 / Edited: " + _SelectedCurveName + "[" + index + "]  " + Format(old) + " → " + Format(newValue)
                    + "（仅内存，点「写入到工作副本」后落盘）");
            });
        }

        private void BtnWriteCurve_Click(object sender, RoutedEventArgs e)
        {
            Run("写入曲线到工作副本", () =>
            {
                if (!EnsureSourceOpen()) return;
                string target = WorkCopyPath;
                if (!ValidateTarget(target)) return;
                BuildSnapshot(out List<CopyCurve> curves, out List<KeyValuePair<string, string>> flows);
                bool ok = WriteSnapshotTo(target, curves, flows, out string message);
                Log((ok ? "写入成功 / Write succeeded: " : "写入失败 / Write failed: ") + message);
                if (ok)
                {
                    VerifyTarget(target, _SelectedCurveName, null, out string detail);
                    Log("回读验证 / Read-back verification: " + detail.Replace(Environment.NewLine, " | ").Trim());
                }
            });
        }

        private void BtnVerifyCurve_Click(object sender, RoutedEventArgs e)
        {
            Run("从工作副本读回曲线", () =>
            {
                string target = WorkCopyPath;
                if (!File.Exists(target)) { Log("工作副本不存在 / Work copy not found: " + target); return; }
                VerifyTarget(target, _SelectedCurveName, null, out string detail);
                Log(detail.TrimEnd());
            });
        }

        private void ViewModeComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // 初始化期间（IsSelected=True 触发）不处理，避免误读曲线。
            // Skip the event raised while the XAML is being loaded.
            if (!IsLoaded) return;
            if (_SelectedMeta == null)
            {
                string name = CurveNameComboBox.Text?.Trim() ?? string.Empty;
                if (name.Length > 0 && FindRow(name) != null) ReadSelectedCurve(true);
                else Log("切换显示模式：请先选择并读取一条曲线 / Select and read a curve first");
                return;
            }
            if (_CurveValues.TryGetValue(_SelectedCurveName, out float[]? values))
                DrawSelected(_SelectedMeta, values);
        }

        private void BtnApplySlice_Click(object sender, RoutedEventArgs e)
        {
            Run("应用切片", () =>
            {
                if (_SelectedMeta != null && _CurveValues.TryGetValue(_SelectedCurveName, out float[]? values))
                {
                    if (ViewModeComboBox.SelectedIndex == 1)
                        Log("热力图展示全部切片；切片序号仅在「一维曲线 / Curve」折线模式下生效。");
                    DrawSelected(_SelectedMeta, values);
                }
                else Log("请先读取一条曲线 / Read a curve first");
            });
        }

        #endregion

        #region 4. 参数 / Flow

        private void BtnRefreshFlows_Click(object sender, RoutedEventArgs e)
        {
            Run("刷新参数列表", () =>
            {
                ScanAll();
                MainTab.SelectedIndex = 3;
            });
        }

        private void FlowListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (FlowListBox.SelectedItem is string name)
            {
                FlowNameTextBox.Text = name;
                FlowContentTextBox.Text = _FlowContents.TryGetValue(name, out string? content) ? content : string.Empty;
                FlowSummary.Text = "参数 / Parameter: " + name + "  长度 / Length: " + (FlowContentTextBox.Text?.Length ?? 0);
            }
        }

        private void BtnReadFlow_Click(object sender, RoutedEventArgs e)
        {
            Run("读取参数", () =>
            {
                if (!EnsureSourceOpen()) return;
                string name = FlowNameTextBox.Text?.Trim() ?? string.Empty;
                if (name.Length == 0) { Log("请输入参数名称 / Enter a parameter name"); return; }
                string? content = _Source!.ReadFlow(name);
                FlowContentTextBox.Text = content ?? string.Empty;
                FlowSummary.Text = "ReadFlow(" + name + ") = " + (content ?? "<null>");
                FlowResultTextBox.Text = "名称 / Name: " + name + Environment.NewLine
                    + "内容 / Content: " + (content ?? "<null>") + Environment.NewLine
                    + "说明 / Note: 读取源文件的参数值；修改后点「修改并写入工作副本」。";
                Log("ReadFlow(" + name + ") = " + (content ?? "<null>"));
            });
        }

        private void BtnWriteFlow_Click(object sender, RoutedEventArgs e)
        {
            Run("修改参数并写入工作副本", () =>
            {
                if (!EnsureSourceOpen()) return;
                string name = FlowNameTextBox.Text?.Trim() ?? string.Empty;
                if (name.Length == 0) { Log("请输入参数名称 / Enter a parameter name"); return; }
                string content = FlowContentTextBox.Text ?? string.Empty;
                _FlowContents[name] = content;
                if (!_FlowNames.Contains(name)) _FlowNames.Add(name);
                string target = WorkCopyPath;
                if (!ValidateTarget(target)) return;
                BuildSnapshot(out List<CopyCurve> curves, out List<KeyValuePair<string, string>> flows);
                bool ok = WriteSnapshotTo(target, curves, flows, out string message);
                Log((ok ? "参数写入成功 / Parameter written: " : "参数写入失败 / Write failed: ") + message);
                if (ok)
                {
                    VerifyTarget(target, null, name, out string detail);
                    FlowResultTextBox.Text = detail;
                    Log("参数回读 / Parameter read-back: " + detail.Replace(Environment.NewLine, " | ").Trim());
                }
            });
        }

        private void BtnVerifyFlow_Click(object sender, RoutedEventArgs e)
        {
            Run("从工作副本读回参数", () =>
            {
                string target = WorkCopyPath;
                if (!File.Exists(target)) { Log("工作副本不存在 / Work copy not found: " + target); return; }
                string name = FlowNameTextBox.Text?.Trim() ?? string.Empty;
                VerifyTarget(target, null, name, out string detail);
                FlowResultTextBox.Text = detail;
                Log(detail.TrimEnd());
            });
        }

        #endregion

        #region 5. 全量复制 / Full copy

        private void BtnRunFullCopy_Click(object sender, RoutedEventArgs e)
        {
            Run("全量复制写入 写测试.dlis", () =>
            {
                string source = string.IsNullOrWhiteSpace(CopySourceComboBox.Text) ? CurrentSourcePath : CopySourceComboBox.Text.Trim();
                string target = CopyTargetTextBox.Text?.Trim() ?? string.Empty;
                if (!File.Exists(source)) { Log("源文件不存在 / Source not found: " + source); return; }
                if (string.IsNullOrWhiteSpace(target)) { Log("目标路径为空 / Target path is empty"); return; }
                if (string.Equals(Path.GetFullPath(source), Path.GetFullPath(target), StringComparison.OrdinalIgnoreCase))
                {
                    Log("已阻止：目标与源文件相同 / Blocked: target equals source");
                    return;
                }
                if (!SuppressDialogs && File.Exists(target)
                    && MessageBox.Show("目标文件已存在，将整体重建，是否继续？", "全量复制",
                        MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
                    return;

                StringBuilder sb = new StringBuilder();
                long sizeBefore = new FileInfo(source).Length;
                DateTime timeBefore = new FileInfo(source).LastWriteTimeUtc;
                sb.AppendLine("源文件 / Source: " + source);
                sb.AppendLine("目标文件 / Target: " + target + "（新建 / new file）");
                sb.AppendLine("源文件大小 / Source size: " + sizeBefore + " 字节");
                sb.AppendLine("说明 / Note: 源文件以 FileAccess.Read 只读打开；写入内容包含全部一维曲线、二维曲线与参数。");

                List<CopyCurve> curves;
                List<KeyValuePair<string, string>> flows;
                using (FileStream fs = new FileStream(source, FileMode.Open, FileAccess.Read, FileShare.Read))
                using (DLISOperator srcOp = new DLISOperator())
                {
                    LoggingDataOperationResult open = srcOp.OpenFile(fs, Password);
                    if (open.IsFailure) { sb.AppendLine("打开源文件失败 / Open failed: " + open.ErrorMessage); CopyResultTextBox.Text = sb.ToString(); return; }
                    TakeSnapshot(srcOp, out curves, out flows, out _, out _);
                    srcOp.CloseFile();
                }
                sb.AppendLine("源内容 / Source content: " + curves.Count + " 条曲线，" + flows.Count + " 个参数，"
                    + curves.Sum(c => (long)c.Values.Length) + " 个采样点。");

                // 源文件不含二维曲线时补充合成二维数据，保证一维 / 二维 / 参数三类全部覆盖。
                // Add synthesized 2-D data when the source has none, so all three data categories are covered.
                int waveCount = curves.Count(c => c.Type == LoggingDataType.Wave);
                int arrayCount = curves.Count(c => c.Type == LoggingDataType.Array);
                if (waveCount == 0)
                {
                    int depth = 8, time = 16;
                    float[] values = new float[depth * time];
                    for (int d = 0; d < depth; d++)
                        for (int t = 0; t < time; t++) values[d * time + t] = (float)(Math.Sin((d + t) * 0.35) * 40 + 60);
                    curves.Add(new CopyCurve
                    {
                        Name = DLISReadWriteTests.SynthWaveName, Unit = "mV", Type = LoggingDataType.Wave,
                        Top = 1000f, Bottom = 1000.7f, TimeCount = time, ArrayCount = 1, Values = values
                    });
                }
                if (arrayCount == 0)
                {
                    int depth = 4, probe = 2, time = 3;
                    float[] values = new float[depth * probe * time];
                    for (int d = 0; d < depth; d++)
                        for (int p = 0; p < probe; p++)
                            for (int t = 0; t < time; t++)
                                values[d * probe * time + p * time + t] = d * 100f + p * 10f + t + 1f;
                    curves.Add(new CopyCurve
                    {
                        Name = DLISReadWriteTests.SynthArrayName, Unit = "n/a", Type = LoggingDataType.Array,
                        Top = 2000f, Bottom = 2000.3f, TimeCount = time, ArrayCount = probe, Values = values
                    });
                }
                sb.AppendLine("补充 / Added: Wave=" + (waveCount == 0 ? 1 : 0) + "，Array=" + (arrayCount == 0 ? 1 : 0)
                    + "（源文件无二维曲线时合成 / synthesized when the source has no 2-D curves）");

                bool ok = WriteSnapshotTo(target, curves, flows, out string message);
                sb.AppendLine("写入结果 / Write result: " + (ok ? "成功 / success" : "失败 / FAILED") + " - " + message);
                if (ok)
                {
                    using (FileStream fs = new FileStream(target, FileMode.Open, FileAccess.Read, FileShare.Read))
                    using (DLISOperator verify = new DLISOperator())
                    {
                        LoggingDataOperationResult reopen = verify.OpenFile(fs, Password);
                        sb.AppendLine("回读 / Reopen: " + (reopen.IsSuccess ? "成功 / success" : "失败 - " + reopen.ErrorMessage));
                        if (reopen.IsSuccess)
                        {
                            List<string> names = verify.GetCurveNames();
                            sb.AppendLine("回读曲线数 / Curves: " + names.Count + "    参数数 / Parameters: " + verify.GetFlowNameList().Count);
                            int mismatch = 0;
                            foreach (CopyCurve c in curves)
                                if (!Same(verify.ReadCurveValue(c.Name), c.Values)) mismatch++;
                            sb.AppendLine("逐点比对不一致曲线数 / Mismatched curves: " + mismatch);
                            verify.CloseFile();
                        }
                    }
                }
                FileInfo after = new FileInfo(source);
                sb.AppendLine("源文件只读校验 / Source unchanged: 大小=" + (after.Length == sizeBefore)
                    + "，时间戳=" + (after.LastWriteTimeUtc == timeBefore));
                CopyResultTextBox.Text = sb.ToString();
                Log("全量复制完成 / Full copy done: " + message);
            });
        }

        private void BtnVerifyCopy_Click(object sender, RoutedEventArgs e)
        {
            Run("只读验证目标文件", () =>
            {
                string target = CopyTargetTextBox.Text?.Trim() ?? string.Empty;
                if (!File.Exists(target)) { Log("目标文件不存在 / Target not found: " + target); return; }
                StringBuilder sb = new StringBuilder();
                using (FileStream fs = new FileStream(target, FileMode.Open, FileAccess.Read, FileShare.Read))
                using (DLISOperator op = new DLISOperator())
                {
                    LoggingDataOperationResult open = op.OpenFile(fs, Password);
                    sb.AppendLine("OpenFile(只读) / Reopen read-only: " + (open.IsSuccess ? "成功" : "失败 - " + open.ErrorMessage));
                    if (open.IsSuccess)
                    {
                        List<string> names = op.GetCurveNames();
                        sb.AppendLine("曲线数 / Curve count: " + names.Count);
                        sb.AppendLine("参数数 / Parameter count: " + op.GetFlowNameList().Count);
                        sb.AppendLine("采样点总数 / Sample points: " + names.Sum(n => (long)(op.ReadCurveValue(n)?.Length ?? 0)));
                        sb.AppendLine("前 20 条曲线 / First 20 curves: " + string.Join(", ", names.Take(20)));
                        sb.AppendLine("二维曲线 / 2-D curves: " + string.Join(", ", names.Where(n =>
                            n == DLISReadWriteTests.SynthWaveName || n == DLISReadWriteTests.SynthArrayName)));
                        op.CloseFile();
                    }
                }
                CopyResultTextBox.Text += Environment.NewLine
                    + "---------- 只读验证 / Read-only verification ----------" + Environment.NewLine
                    + sb.ToString();
                Log(sb.ToString().Replace(Environment.NewLine, " | ").Trim());
            });
        }

        private void BtnUseAsWorkCopy_Click(object sender, RoutedEventArgs e)
        {
            string target = CopyTargetTextBox.Text?.Trim() ?? string.Empty;
            if (target.Length == 0) { Log("目标路径为空 / Target path is empty"); return; }
            WorkCopyTextBox.Text = target;
            Log("工作副本已设为 / Work copy set to: " + target);
        }

        #endregion

        #region 6. 自动测试 / Automated tests

        private void BtnRunAutoTests_Click(object sender, RoutedEventArgs e)
        {
            Run("运行全部自动测试", () =>
            {
                // 自动测试会重建 写测试.dlis，先释放可能占用它的只读源流。
                // Auto tests rebuild 写测试.dlis; release the read-only source that may hold it open.
                ReleaseSourceIfSameAs(DLISReadWriteTests.WriteTestFilePath);
                StringBuilder sb = new StringBuilder();
                DLISReadWriteTests.TestReport report = DLISReadWriteTests.Run(null, line => sb.AppendLine(line));
                AutoTestTextBox.Text = sb.ToString();
                AutoTestSummary.Text = "PASS=" + report.Passed + "  FAIL=" + report.Failed
                    + "  " + (report.AllPass ? "全部通过 ALL PASS" : "存在失败 FAILURES");
                Log("自动测试汇总 / Auto-test summary: PASS=" + report.Passed + "，FAIL=" + report.Failed
                    + "，只读文件=" + report.ReadOnlyFileCount + "，写入曲线=" + report.WriteCurveCount
                    + "，写入参数=" + report.WriteParameterCount);
                Log("提示：自动测试会按测试规则重建 " + DLISReadWriteTests.WriteTestFileName + "，如需保留工作副本请先另存。");
                if (!report.AllPass && !SuppressDialogs)
                    MessageBox.Show("存在失败断言，请查看自动测试输出。", "DLIS 自动测试",
                        MessageBoxButton.OK, MessageBoxImage.Error);
            });
        }

        #endregion
    }

    /// <summary>
    /// MRT&A Lab 磁共振技术与应用实验室
    /// 曲线信息表格行：展示扫描得到的名称、类型、单位、深度、深度单位溯源、间距、点数与 FRAME 信息。
    /// Curve information grid row: scanned name, type, unit, depth, depth-unit traceability, spacing,
    /// sample count and FRAME info.
    /// </summary>
    internal sealed class DlisCurveInfoRow
    {
        public int No { get; set; }
        public string Name { get; set; } = string.Empty;
        public LoggingDataType DataType { get; set; } = LoggingDataType.Curve;
        public string DisplayType { get { return DataType.ToString(); } }
        public string Unit { get; set; } = string.Empty;
        public string DepthUnit { get; set; } = "m";
        public string SourceDepthUnit { get; set; } = "m";
        public float DepthUnitFactor { get; set; } = 1f;
        public float TopDepth { get; set; }
        public float BottomDepth { get; set; }
        public float DepthSpacing { get; set; }
        public int DepthSampleCount { get; set; }
        public int TimeSampleCount { get; set; }
        public int ArrayCount { get; set; }
        public int SamplePoints { get; set; }
        public int[] Dimensions { get; set; } = new int[] { 1 };
        public string DimensionsText { get { return string.Join("x", Dimensions); } }
        public string FrameName { get; set; } = string.Empty;
        public int FrameNumber { get; set; }
    }

    /// <summary>
    /// MRT&A Lab 磁共振技术与应用实验室
    /// 数值表格行：显示一个采样点，编辑时把新值写回内存数组（对应「改」操作）。
    /// Value grid row: shows one sample and writes edits back into the in-memory array (the "edit" step).
    /// </summary>
    internal sealed class DlisValueRow : INotifyPropertyChanged
    {
        private readonly Action<float>? _OnValueChanged;
        private float _Value;

        public DlisValueRow(int index, double depth, int slice, float value, Action<float>? onValueChanged)
        {
            Index = index;
            Depth = depth;
            Slice = slice;
            _Value = value;
            _OnValueChanged = onValueChanged;
        }

        /// <summary>属性变更事件 / Property changed event.</summary>
        public event PropertyChangedEventHandler? PropertyChanged;

        public int Index { get; }
        public double Depth { get; }
        /// <summary>二维曲线中的切片序号（一维曲线恒为 0）/ Slice index within a 2-D curve (0 for 1-D curves)</summary>
        public int Slice { get; }

        public float Value
        {
            get { return _Value; }
            set
            {
                if (Math.Abs(_Value - value) > 1e-6f)
                {
                    _Value = value;
                    _OnValueChanged?.Invoke(value);
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Value)));
                }
            }
        }

        /// <summary>以代码方式更新显示值，不触发写回回调 / Updates the displayed value without raising the callback.</summary>
        public void SetValueSilently(float value)
        {
            _Value = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Value)));
        }
    }

    /// <summary>
    /// MRT&A Lab 磁共振技术与应用实验室
    /// 写入快照中的一条曲线：名称、单位、类型、深度范围、维度与采样值。
    /// One curve in a write snapshot: name, unit, type, depth range, dimensions and values.
    /// </summary>
    internal sealed class CopyCurve
    {
        public string Name = string.Empty;
        public string Unit = string.Empty;
        public string DepthUnit = "m";
        public LoggingDataType Type = LoggingDataType.Curve;
        public float Top;
        public float Bottom;
        public int TimeCount = 1;
        public int ArrayCount = 1;
        public float[] Values = Array.Empty<float>();
    }
}
