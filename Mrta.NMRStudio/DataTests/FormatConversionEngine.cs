using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using Mrta.BaseIO.Base;
using Mrta.BaseIO.Log.Format_ADI;
using Mrta.BaseIO.Log.Format_CFF;
using Mrta.BaseIO.Log.Format_DLIS;
using Mrta.BaseIO.Log.Format_LAS;
using Mrta.BaseIO.MRTAIO;
using Mrta.BaseIO.Log.Format_WIS;
using Mrta.BaseIO.Log.Format_CIFP;

namespace Mrta.NMRStudio.DataTests
{
    /// <summary>
    /// MRT&A Lab 磁共振技术与应用实验室
    /// 格式互转列表行：一条曲线或一个 Flow 参数，供可视化窗口勾选与展示。
    /// A selectable row in the format-conversion window: one curve or one Flow parameter.
    /// </summary>
    internal sealed class ConvertItem : INotifyPropertyChanged
    {
        private bool _Selected = true;
        private bool _Supported = true;
        private string _SupportText = string.Empty;

        public string Name { get; set; } = string.Empty;
        public LoggingDataType DataType { get; set; } = LoggingDataType.Curve;
        public string DataTypeText { get; set; } = string.Empty;
        public bool IsFlow { get; set; }
        public string Unit { get; set; } = string.Empty;
        public float TopDepth { get; set; }
        public float BottomDepth { get; set; }
        public int DepthSampleCount { get; set; }
        public string DepthUnit { get; set; } = "m";
        public string SourceDepthUnit { get; set; } = "m";

        public bool Selected
        {
            get { return _Selected; }
            set { if (_Selected != value) { _Selected = value; OnPropertyChanged(); } }
        }

        public bool Supported
        {
            get { return _Supported; }
            set { if (_Supported != value) { _Supported = value; OnPropertyChanged(); } }
        }

        public string SupportText
        {
            get { return _SupportText; }
            set { if (_SupportText != value) { _SupportText = value; OnPropertyChanged(); } }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    /// <summary>
    /// MRT&A Lab 磁共振技术与应用实验室
    /// 格式互转结果统计。
    /// Statistics and outcome of one format-conversion run.
    /// </summary>
    internal sealed class ConversionResult
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public int WrittenCurves { get; set; }
        public int SkippedCurves { get; set; }
        public int FailedCurves { get; set; }
        public int EmptyCurves { get; set; }
        public int WrittenFlows { get; set; }
        public int SkippedFlows { get; set; }
        public int FailedFlows { get; set; }
        public long WrittenPoints { get; set; }
        public bool Verified { get; set; }
        public int VerifyCurveCount { get; set; }
        public int VerifyFlowCount { get; set; }
    }

    /// <summary>
    /// MRT&A Lab 磁共振技术与应用实验室
    /// DLIS / WIS / LAS 格式互转引擎：加载源文件（只读工作副本）、扫描曲线与参数、
    /// 按用户勾选与目标格式能力矩阵写出新文件，并可选回读校验。
    /// Cross-format conversion engine for DLIS / WIS / LAS: loads a source file through a read-only
    /// working copy, scans curves and Flows, writes selected items into a new file according to the
    /// target format's capability matrix, and optionally reopens the output for verification.
    /// </summary>
    /// <remarks>
    /// 源文件不直接打开：LAS 2.0 不支持从流打开，且 WIS 的 CloseFile 会写回文件头；
    /// 因此先复制到临时工作副本再按路径打开，保证真实样例文件始终不被修改。
    /// The source is never opened directly: LAS 2.0 cannot open from a stream and WIS rewrites its
    /// header on CloseFile, so a temporary working copy is opened by path instead.
    /// 2026-12-05 新增。
    /// </remarks>
    internal sealed class FormatConversionEngine : IDisposable
    {
        internal const string AccessPassword = "mrtalab2020";

        /// <summary>支持的三种目标格式 / Supported target formats</summary>
        public static readonly string[] Formats = { "DLIS", "WIS", "LAS", "MRTA", "CIFP" };

        /// <summary>
        /// CIFP 标准模板路径：写出 CIFP 时以该文件的完整头部为模板，保证 CIFLog 商业软件兼容。
        /// Standard CIFP template used as header base when writing CIFP.
        /// </summary>
        public static string? CifpTemplatePath { get; set; }

        private ILoggingDataBaseOperator? _Source;
        private bool _OwnsSource;
        private string _WorkCopy = string.Empty;

        public string SourcePath { get; private set; } = string.Empty;
        public string SourceFormat { get; private set; } = string.Empty;
        public string WorkCopyPath { get { return _WorkCopy; } }
        public bool IsLoaded { get { return _Source != null; } }
        public List<ConvertItem> Curves { get; } = new List<ConvertItem>();
        public List<ConvertItem> Flows { get; } = new List<ConvertItem>();

        /// <summary>按扩展名识别格式 / Detects the format from the file extension</summary>
        public static string DetectFormat(string path)
        {
            string ext = Path.GetExtension(path).ToLowerInvariant();
            if (ext == ".dlis") return "DLIS";
            if (ext == ".wis") return "WIS";
            if (ext == ".las") return "LAS";
            if (ext == ".mrta") return "MRTA";
            if (ext == ".adi") return "ADI";
            if (ext == ".cff") return "CFF";
            if (ext == ".cifp") return "CIFP";
            return string.Empty;
        }

        /// <summary>按格式创建读写器 / Creates the operator for the given format</summary>
        public static ILoggingDataBaseOperator CreateOperator(string format)
        {
            switch (format.ToUpperInvariant())
            {
                case "DLIS": return new DLISOperator();
                case "WIS": return new WISOperator();
                case "LAS": return new Las20Operator();
                case "MRTA": return new MRTAOperator();
                case "ADI": return new ADIOperator();
                case "CFF": return new CFFOperator();
                case "CIFP": return new CIFPOperater();
                default: throw new ArgumentException("不支持的格式 / Unsupported format: " + format);
            }
        }

        /// <summary>格式对应的默认扩展名 / Default file extension of a format</summary>
        public static string ExtensionOf(string format)
        {
            return "." + format.ToLowerInvariant();
        }

        /// <summary>目标格式是否支持该类型曲线 / Whether the target supports a curve type</summary>
        public static bool Supports(string targetFormat, LoggingDataType type)
        {
            switch (targetFormat.ToUpperInvariant())
            {
                case "DLIS":
                    return type == LoggingDataType.Curve || type == LoggingDataType.Wave
                        || type == LoggingDataType.Array;
                case "WIS":
                    return type == LoggingDataType.Curve || type == LoggingDataType.Wave;
                case "LAS":
                    return type == LoggingDataType.Curve;
                case "MRTA":
                    return type == LoggingDataType.Curve || type == LoggingDataType.Wave
                        || type == LoggingDataType.Array;
                case "CIFP":
                    return type == LoggingDataType.Curve || type == LoggingDataType.Wave;
                default:
                    return false;
            }
        }

        /// <summary>目标格式是否支持 Flow 参数 / Whether the target supports Flow parameters</summary>
        public static bool SupportsFlow(string targetFormat)
        {
            string f = targetFormat.ToUpperInvariant();
            return f == "DLIS" || f == "WIS" || f == "MRTA" || f == "CIFP";
        }

        /// <summary>目标格式能力说明 / Human-readable capability note for the target</summary>
        public static string CapabilityText(string targetFormat)
        {
            switch (targetFormat.ToUpperInvariant())
            {
                case "DLIS":
                    return "DLIS：一维曲线 / 二维波形 / 阵列曲线 / Flow 参数全部支持。";
                case "WIS":
                    return "WIS：支持一维曲线、二维波形与 Flow 参数；不支持阵列曲线与数值表。";
                case "LAS":
                    return "LAS 2.0：仅支持一维曲线，且整个文件共用一条等间距深度轴（以首条曲线为准）；不支持波形、阵列与 Flow 参数。";
                case "MRTA":
                    return "MRTA：支持一维曲线、二维波形、阵列曲线与 Flow 参数；场景标记与显式深度由格式原生保存。";
                case "CIFP":
                    return "CIFP：支持一维曲线、二维波形与 Flow 参数；不支持阵列曲线。写出时以标准样例头部为模板（CIFLog 兼容）。";
                default:
                    return string.Empty;
            }
        }

        /// <summary>加载源文件并扫描 / Loads the source file and scans its contents</summary>
        public void Load(string path, Action<string> log)
        {
            Dispose();
            if (!File.Exists(path)) throw new FileNotFoundException("源文件不存在 / Source file not found", path);
            string format = DetectFormat(path);
            if (format.Length == 0)
                throw new ArgumentException("无法识别源文件格式（支持 .dlis / .wis / .las / .mrta / .adi / .cff）");

            string copy = Path.Combine(Path.GetTempPath(),
                "MRTALabAPI_Convert_" + Guid.NewGuid().ToString("N") + Path.GetExtension(path));
            File.Copy(path, copy, true);
            _WorkCopy = copy;

            ILoggingDataBaseOperator op = CreateOperator(format);
            LoggingDataOperationResult opened;
            try
            {
                opened = op.OpenFile(copy, AccessPassword);
            }
            catch (Exception ex)
            {
                SafeClose(op);
                CleanupCopy();
                throw new InvalidOperationException("打开源文件失败 / Failed to open source: " + ex.Message, ex);
            }
            if (opened.IsFailure)
            {
                SafeClose(op);
                CleanupCopy();
                throw new InvalidOperationException("打开源文件失败 / Failed to open source: " + opened.ErrorMessage);
            }

            _Source = op;
            _OwnsSource = true;
            SourcePath = path;
            SourceFormat = format;
            log("源文件格式：" + format + "；已创建只读工作副本（原文件不会被修改）：" + copy);
            Scan(log);
        }

        /// <summary>
        /// 使用调用方已打开的读写器作为转换源，避免重复打开被独占的源文件（如 WIS 的 FileShare.None）。
        /// Uses a caller-owned open operator as the source so exclusively locked files need not be reopened.
        /// </summary>
        public void Load(ILoggingDataBaseOperator source, string sourceFormat, string sourcePath, Action<string> log)
        {
            Dispose();
            if (source == null) throw new ArgumentNullException(nameof(source));
            _Source = source;
            _OwnsSource = false;
            SourcePath = sourcePath ?? string.Empty;
            SourceFormat = sourceFormat.ToUpperInvariant();
            log("源文件格式：" + SourceFormat + "；使用当前测试窗口已打开的数据作为转换源。");
            Scan(log);
        }

        /// <summary>
        /// 便捷入口：把任意已打开的格式数据转换为 MRTA，并可选回读校验。
        /// Convenience entry that converts an already-open source into MRTA with optional verification.
        /// </summary>
        public static ConversionResult ConvertToMrta(ILoggingDataBaseOperator source, string sourceFormat,
            string sourcePath, string targetPath, bool verify, Action<string> log)
        {
            using FormatConversionEngine engine = new FormatConversionEngine();
            engine.Load(source, sourceFormat, sourcePath, log);
            engine.RefreshSupport("MRTA");
            return engine.Convert("MRTA", targetPath, verify, log);
        }

        private void Scan(Action<string> log)
        {
            Curves.Clear();
            Flows.Clear();
            if (_Source == null) return;

            Dictionary<string, LoggingDataType> info = _Source.GetAllCurvesInfo();
            Dictionary<string, BaseCurve> frames;
            try { frames = _Source.GetAllCurvesNullValuesDictionary(); }
            catch (Exception ex)
            {
                frames = new Dictionary<string, BaseCurve>();
                log("读取曲线框架信息失败（仅影响列表显示）：" + ex.Message);
            }

            foreach (KeyValuePair<string, LoggingDataType> pair in info)
            {
                BaseCurve? framework = FindFramework(frames, pair.Key);
                ConvertItem item = new ConvertItem
                {
                    Name = pair.Key,
                    DataType = pair.Value,
                    DataTypeText = TypeText(pair.Value),
                    Unit = framework?.Unit ?? string.Empty,
                    TopDepth = framework?.TopDepth ?? -9999f,
                    BottomDepth = framework?.BottomDepth ?? -9999f,
                    DepthSampleCount = framework?.DepthSampleCount ?? 0,
                    DepthUnit = framework?.DepthUnit ?? "m",
                    SourceDepthUnit = framework?.SourceDepthUnit ?? "m",
                    Selected = true
                };
                Curves.Add(item);
            }

            try
            {
                List<string> flowNames = _Source.GetFlowNameList();
                foreach (string name in flowNames)
                {
                    Flows.Add(new ConvertItem
                    {
                        Name = name,
                        DataType = LoggingDataType.Flow,
                        DataTypeText = "参数 Flow",
                        IsFlow = true,
                        Selected = true
                    });
                }
            }
            catch (NotImplementedException)
            {
                log("源格式 " + SourceFormat + " 未提供 Flow 参数列表，参数区为空。");
            }
            catch (Exception ex)
            {
                log("读取 Flow 参数列表失败：" + ex.Message);
            }

            log("扫描完成：曲线 " + Curves.Count + " 条，参数 Flow " + Flows.Count + " 项。");
        }

        private static string TypeText(LoggingDataType type)
        {
            switch (type)
            {
                case LoggingDataType.Wave: return "波形 Wave";
                case LoggingDataType.Array: return "阵列 Array";
                case LoggingDataType.Table: return "表格 Table";
                default: return "一维 Curve";
            }
        }

        private static BaseCurve? FindFramework(Dictionary<string, BaseCurve> frames, string name)
        {
            if (frames.TryGetValue(name, out BaseCurve? exact)) return exact;
            foreach (KeyValuePair<string, BaseCurve> pair in frames)
            {
                if (string.Equals(pair.Key, name, StringComparison.OrdinalIgnoreCase)) return pair.Value;
            }
            return null;
        }

        /// <summary>按目标格式刷新每一行的可转换标记 / Refreshes per-row support flags</summary>
        public void RefreshSupport(string targetFormat)
        {
            foreach (ConvertItem item in Curves)
            {
                bool ok = Supports(targetFormat, item.DataType);
                item.Supported = ok;
                item.SupportText = ok ? "可转换" : "目标不支持";
            }
            bool flowOk = SupportsFlow(targetFormat);
            foreach (ConvertItem item in Flows)
            {
                item.Supported = flowOk;
                item.SupportText = flowOk ? "可转换" : "目标不支持";
            }
        }

        /// <summary>
        /// 按需返回某条曲线的实际展平采样点数（扫描阶段不逐条读取，避免大文件开销）。
        /// Returns the actual flattened sample count of one curve on demand; the scan itself does not
        /// read every curve's values to avoid a costly pass over large files.
        /// </summary>
        public int GetSamplePointCount(string curveName)
        {
            if (_Source == null) return 0;
            try
            {
                float[]? values = _Source.ReadCurveValue(curveName);
                return values == null ? 0 : values.Length;
            }
            catch (Exception)
            {
                return 0;
            }
        }

        /// <summary>预览 Flow 内容（截断显示）/ Previews Flow content, truncated</summary>
        public string? PreviewFlow(string flowName, int maxChars = 4000)
        {
            if (_Source == null) return null;
            try
            {
                string? text = _Source.ReadFlow(flowName);
                if (text == null) return null;
                if (text.Length <= maxChars) return text;
                return text.Substring(0, maxChars) + Environment.NewLine
                    + "...（已截断，共 " + text.Length + " 字符 / truncated）";
            }
            catch (Exception ex)
            {
                return "读取 Flow 失败 / Failed to read Flow: " + ex.Message;
            }
        }

        /// <summary>
        /// 执行转换：按勾选与目标能力矩阵逐条读写，关闭目标文件落盘，可选回读校验。
        /// Runs the conversion; closes the target so buffered writers flush, and optionally reopens it.
        /// </summary>
        public ConversionResult Convert(string targetFormat, string targetPath, bool verify, Action<string> log)
        {
            ConversionResult result = new ConversionResult();
            if (_Source == null)
            {
                result.Message = "请先加载并扫描源文件。";
                return result;
            }
            if (!Formats.Contains(targetFormat))
            {
                result.Message = "目标格式无效。";
                return result;
            }
            if (SamePath(targetPath, SourcePath))
            {
                result.Message = "目标文件不能与源文件相同，请选择另一个文件名。";
                return result;
            }

            List<ConvertItem> selectedCurves = Curves.Where(i => i.Selected).ToList();
            List<ConvertItem> selectedFlows = Flows.Where(i => i.Selected).ToList();
            if (selectedCurves.Count == 0 && selectedFlows.Count == 0)
            {
                result.Message = "未勾选任何曲线或参数。";
                return result;
            }

            string fullTarget = Path.GetFullPath(targetPath);
            string? dir = Path.GetDirectoryName(fullTarget);
            if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
            {
                result.Message = "目标目录不存在：" + dir;
                return result;
            }

            log("开始转换：" + SourceFormat + " → " + targetFormat + "，目标文件 " + fullTarget);
            log(CapabilityText(targetFormat));
            if (targetFormat == "LAS" && selectedCurves.Count(i => Supports("LAS", i.DataType)) > 1)
            {
                log("提示：LAS 以首条曲线的起止深度与间距生成全局深度轴，深度范围不一致的曲线会被对齐。");
            }

            ILoggingDataBaseOperator? target = null;
            try
            {
                target = CreateOperator(targetFormat);
                // DLIS 默认每条写入都全量重写文件，批量转换时改为关闭时一次性落盘。
                if (target is DLISOperator dlis) dlis.AutoFlush = false;

                // CIFP 写出模板：优先显式指定；否则自动探测源文件同目录的同名 .cifp
                // （不同 CIFP 生成器的定义表偏移不同，用同源模板才能保证商业软件兼容）。
                if (targetFormat.ToUpperInvariant() == "CIFP")
                {
                    string? tpl = CifpTemplatePath;
                    if (string.IsNullOrWhiteSpace(tpl) && !string.IsNullOrWhiteSpace(SourcePath))
                    {
                        string candidate = Path.ChangeExtension(SourcePath, ".cifp");
                        if (File.Exists(candidate)) tpl = candidate;
                    }
                    CIFPOperater.StandardTemplatePath = tpl;
                }

                LoggingDataOperationResult created = target.CreateFile(fullTarget, AccessPassword);
                if (created.IsFailure)
                {
                    result.Message = "创建目标文件失败：" + created.ErrorMessage;
                    log(result.Message);
                    return result;
                }

                foreach (ConvertItem item in selectedCurves)
                {
                    if (!Supports(targetFormat, item.DataType))
                    {
                        result.SkippedCurves++;
                        log("跳过（目标格式不支持 " + item.DataTypeText + "）：" + item.Name);
                        continue;
                    }
                    try
                    {
                        ICurve? sourceCurve = ReadCurveObject(item);
                        if (sourceCurve == null || sourceCurve.Values == null || sourceCurve.Values.Length == 0)
                        {
                            result.EmptyCurves++;
                            log("跳过（无采样值）：" + item.Name);
                            continue;
                        }

                        BaseCurve normalized = Normalize(sourceCurve, item.DataType, log);
                        LoggingDataOperationResult written;
                        switch (item.DataType)
                        {
                            case LoggingDataType.Wave:
                                written = target.WriteWave(normalized);
                                break;
                            case LoggingDataType.Array:
                                written = target.WriteArray(normalized);
                                break;
                            default:
                                written = target.WriteCurve(normalized);
                                break;
                        }

                        if (written.IsFailure)
                        {
                            result.FailedCurves++;
                            log("写入失败 " + item.Name + "：" + written.ErrorMessage);
                        }
                        else
                        {
                            result.WrittenCurves++;
                            result.WrittenPoints += normalized.Values.Length;
                        }
                    }
                    catch (Exception ex)
                    {
                        result.FailedCurves++;
                        log("写入异常 " + item.Name + "：" + ex.Message);
                    }
                }

                foreach (ConvertItem item in selectedFlows)
                {
                    if (!SupportsFlow(targetFormat))
                    {
                        result.SkippedFlows++;
                        log("跳过（目标格式不支持 Flow 参数）：" + item.Name);
                        continue;
                    }
                    try
                    {
                        string? content = _Source.ReadFlow(item.Name);
                        LoggingDataOperationResult written = target.WriteFlow(item.Name, content ?? string.Empty);
                        if (written.IsFailure)
                        {
                            result.FailedFlows++;
                            log("写入参数失败 " + item.Name + "：" + written.ErrorMessage);
                        }
                        else
                        {
                            result.WrittenFlows++;
                        }
                    }
                    catch (Exception ex)
                    {
                        result.FailedFlows++;
                        log("写入参数异常 " + item.Name + "：" + ex.Message);
                    }
                }

                // 三个 Operator 都在 CloseFile 时完成最终落盘（LAS 的 WriteALLCurve、DLIS 的 WriteCurrentFile、WIS 的写头）。
                target.CloseFile();
                log("已写入并关闭目标文件。曲线成功 " + result.WrittenCurves
                    + " / 跳过 " + result.SkippedCurves + " / 空值 " + result.EmptyCurves
                    + " / 失败 " + result.FailedCurves
                    + "；参数成功 " + result.WrittenFlows + " / 跳过 " + result.SkippedFlows
                    + " / 失败 " + result.FailedFlows
                    + "；采样点 " + result.WrittenPoints + " 个。");

                if (verify) VerifyOutput(targetFormat, fullTarget, result, log);

                result.Success = result.FailedCurves == 0 && result.FailedFlows == 0
                    && (result.WrittenCurves > 0 || result.WrittenFlows > 0);
                result.Message = result.Success
                    ? "转换完成：" + result.WrittenCurves + " 条曲线、" + result.WrittenFlows + " 项参数已写入。"
                    : "转换结束，但存在失败项或未写出任何数据，请查看日志。";
                log(result.Message);
                return result;
            }
            catch (Exception ex)
            {
                result.Message = "转换过程异常：" + ex.Message;
                log(result.Message);
                return result;
            }
            finally
            {
                if (target != null) SafeClose(target);
            }
        }

        private ICurve? ReadCurveObject(ConvertItem item)
        {
            switch (item.DataType)
            {
                case LoggingDataType.Wave: return _Source!.ReadWave(item.Name);
                case LoggingDataType.Array: return _Source!.ReadArray(item.Name);
                default: return _Source!.ReadCurve(item.Name);
            }
        }

        /// <summary>
        /// 把源曲线规整为独立的 BaseCurve 副本：统一时间/阵列字段与深度单位溯源信息，
        /// 避免不同 Operator 的实现对象直接互传带来的差异。
        /// Normalizes a source curve into a standalone BaseCurve copy so objects from different
        /// operators are never passed directly across formats.
        /// </summary>
        private static BaseCurve Normalize(ICurve source, LoggingDataType type, Action<string> log)
        {
            float[] values = source.Values ?? Array.Empty<float>();
            int depthCount = type == LoggingDataType.Curve
                ? values.Length
                : (source.DepthSampleCount > 0 ? source.DepthSampleCount : values.Length);
            float top = source.TopDepth;
            float bottom = source.BottomDepth;
            float rawSpacing = source.DepthSpacing;
            float spacing = Math.Abs(rawSpacing) > 0
                ? Math.Abs(rawSpacing)
                : (depthCount > 1 && bottom != top
                    ? Math.Abs((bottom - top) / (depthCount - 1))
                    : 0.1f);

            IWave? wave = source as IWave;
            int timeSampleCount = wave != null && wave.TimeSampleCount > 0 ? wave.TimeSampleCount : 1;
            int perDepth = depthCount > 0 && values.Length % depthCount == 0
                ? values.Length / depthCount : 1;

            // LAS 允许 STRT > STOP 且 STEP 为负（递减深度）。库内契约要求 TopDepth <= BottomDepth，
            // 因此倒挂时改为递增深度、取间距绝对值，并反转采样点的深度块顺序以保持深度-值对应关系。
            // LAS files may declare STRT > STOP with a negative STEP (decreasing depth). The library
            // contract requires TopDepth <= BottomDepth, so reverse the depth axis and flip the
            // per-depth value blocks to preserve the depth/value pairing.
            if (bottom < top && depthCount > 1)
            {
                float oldTop = top;
                top = bottom;
                bottom = oldTop;
                if (depthCount > 1 && (bottom - top) / (depthCount - 1) > 0
                    && Math.Abs((bottom - top) / (depthCount - 1) - spacing) > 0.0001f)
                {
                    spacing = (bottom - top) / (depthCount - 1);
                }
                values = ReverseDepthBlocks(values, perDepth, depthCount);
                log("深度规整 " + source.Name + "：源深度倒挂（Top=" + oldTop.ToString("F2")
                    + " > Bottom=" + top.ToString("F2")
                    + "），已转为递增深度并反转采样点顺序 / reversed decreasing depth axis");
            }
            else if (rawSpacing < 0)
            {
                log("深度规整 " + source.Name + "：源间距为负，已取绝对值 "
                    + spacing.ToString("F4") + " / negative spacing normalized");
            }

            BaseCurve result = new BaseCurve(
                source.Name, source.Unit, top, bottom,
                spacing, depthCount, timeSampleCount, values, type, source.DepthUnit);
            result.SourceDepthUnit = source.SourceDepthUnit;
            result.DepthUnitFactor = source.DepthUnitFactor;
            result.No = source.No;
            if (wave != null)
            {
                result.TimeBegin = wave.TimeBegin;
                result.TimeSpacing = wave.TimeSpacing > 0 ? wave.TimeSpacing : 1f;
                result.TimeSampleCount = timeSampleCount;
            }
            if (source is IArray array && array.ArrayCount > 0)
            {
                result.ArrayCount = array.ArrayCount;
            }
            return result;
        }

        /// <summary>
        /// 按「每个深度点 perDepth 个数值」反转深度块顺序（块内顺序不变）。
        /// Reverses depth-block order while keeping the order inside each block.
        /// </summary>
        private static float[] ReverseDepthBlocks(float[] values, int perDepth, int depthCount)
        {
            if (perDepth <= 0 || depthCount <= 1 || values.Length != perDepth * depthCount)
                return values;
            float[] reversed = new float[values.Length];
            for (int d = 0; d < depthCount; d++)
            {
                Array.Copy(values, d * perDepth,
                    reversed, (depthCount - 1 - d) * perDepth, perDepth);
            }
            return reversed;
        }

        private static void VerifyOutput(string targetFormat, string targetPath,
            ConversionResult result, Action<string> log)
        {
            ILoggingDataBaseOperator? check = null;
            try
            {
                check = CreateOperator(targetFormat);
                LoggingDataOperationResult opened = check.OpenFile(targetPath, AccessPassword);
                if (opened.IsFailure)
                {
                    log("回读校验：目标文件打开失败 " + opened.ErrorMessage);
                    return;
                }
                result.VerifyCurveCount = check.GetCurveNames().Count;
                try { result.VerifyFlowCount = check.GetFlowNameList().Count; }
                catch (NotImplementedException) { result.VerifyFlowCount = 0; }
                catch (Exception) { result.VerifyFlowCount = 0; }
                result.Verified = true;
                check.CloseFile();
                log("回读校验通过：目标文件可读，曲线 " + result.VerifyCurveCount
                    + " 条，参数 Flow " + result.VerifyFlowCount + " 项。");
            }
            catch (Exception ex)
            {
                log("回读校验异常：" + ex.Message);
            }
            finally
            {
                if (check != null) SafeClose(check);
            }
        }

        private static bool SamePath(string a, string b)
        {
            if (string.IsNullOrWhiteSpace(a) || string.IsNullOrWhiteSpace(b)) return false;
            try
            {
                return string.Equals(Path.GetFullPath(a), Path.GetFullPath(b),
                    StringComparison.OrdinalIgnoreCase);
            }
            catch (Exception)
            {
                return false;
            }
        }

        private static void SafeClose(ILoggingDataBaseOperator op)
        {
            try { op.CloseFile(); } catch (Exception) { }
            try { op.Dispose(); } catch (Exception) { }
        }

        private void CleanupCopy()
        {
            if (_WorkCopy.Length == 0) return;
            try { if (File.Exists(_WorkCopy)) File.Delete(_WorkCopy); }
            catch (Exception) { }
            _WorkCopy = string.Empty;
        }

        public void Dispose()
        {
            if (_Source != null)
            {
                if (_OwnsSource) SafeClose(_Source);
                _Source = null;
            }
            _OwnsSource = false;
            CleanupCopy();
            Curves.Clear();
            Flows.Clear();
            SourcePath = string.Empty;
            SourceFormat = string.Empty;
        }
    }
}
