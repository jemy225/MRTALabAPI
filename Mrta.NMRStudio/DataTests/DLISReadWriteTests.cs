using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using Mrta.BaseIO.Base;
using Mrta.BaseIO.Format_DLIS;
using Mrta.BaseIO.Tools;

namespace Mrta.NMRStudio
{
    /// <summary>
    /// MRT&A Lab 磁共振技术与应用实验室
    /// DLIS 读写功能自动化测试：真实样例只读测试、全量复制写测试与合成数据闭环回归。
    /// Automated DLIS tests: read-only checks on real samples, a full-content copy-write test,
    /// and the original synthetic write-then-read round-trip regression.
    /// </summary>
    /// <remarks>
    /// 核心约束 / Core constraint: 原始样例目录下的 DLIS 文件只读，任何写入只作用于新建的「写测试.dlis」。
    /// Real sample DLIS files are opened read-only; every write targets the newly created 写测试.dlis only.
    /// 本类为纯 C# 逻辑，不依赖 WPF，可被可视化测试窗口与独立控制台测试程序共同调用。
    /// This class is pure C# without WPF dependencies, so both the visual test window and a
    /// standalone console runner can invoke it.
    /// </remarks>
    internal static class DLISReadWriteTests
    {
        /// <summary>测试用密钥 / Test password（从环境变量 MRTA_API_PASSWORD 读取）</summary>
        public static string Password => Environment.GetEnvironmentVariable("MRTA_API_PASSWORD") ?? string.Empty;

        /// <summary>测井数据空值 / Missing-value sentinel for logging data</summary>
        public const float NullValue = -9999.9f;

        /// <summary>真实样例数据目录 / Real sample data directory（从环境变量 MRTA_DLIS_SAMPLE_DIR 读取）</summary>
        public static string SampleDirectory => Environment.GetEnvironmentVariable("MRTA_DLIS_SAMPLE_DIR") ?? string.Empty;

        /// <summary>写测试文件名 / Write-test file name</summary>
        public const string WriteTestFileName = "写测试.dlis";

        /// <summary>合成二维波形名称 / Synthesized 2-D wave name</summary>
        public const string SynthWaveName = "SYN_VDL";

        /// <summary>合成阵列曲线名称 / Synthesized array curve name</summary>
        public const string SynthArrayName = "SYN_ARRAY";

        /// <summary>一维曲线名称 / One-dimensional curve name</summary>
        public const string CurveName = "GR";
        /// <summary>一维曲线单位 / One-dimensional curve unit</summary>
        public const string CurveUnit = "gAPI";
        /// <summary>第二条一维曲线名称 / Second one-dimensional curve name</summary>
        public const string SecondCurveName = "RHOB";
        /// <summary>二维波形曲线名称 / Two-dimensional wave name</summary>
        public const string WaveName = "VDL";
        /// <summary>阵列曲线名称 / Array curve name</summary>
        public const string ArrayName = "NMR_ARRAY";
        /// <summary>参数表名称 / Parameter table name</summary>
        public const string TableName = "PARAMS";
        /// <summary>Flow 名称 / Flow name</summary>
        public const string FlowName = "NOTE";

        /// <summary>
        /// 写测试文件完整路径 / Full path of the write-test file。
        /// 默认写入样例目录下的「写测试.dlis」；独立回归可通过 SetWriteTestFilePath 指到临时目录，
        /// 以免与已打开该文件的可视化界面冲突。
        /// Defaults to 写测试.dlis in the sample directory; a standalone regression can point it to a
        /// temporary directory to avoid clashing with a visual test window holding the file open.
        /// </summary>
        private static string _WriteTestFilePathOverride = string.Empty;
        public static string WriteTestFilePath
        {
            get
            {
                return _WriteTestFilePathOverride.Length > 0
                    ? _WriteTestFilePathOverride : Path.Combine(SampleDirectory, WriteTestFileName);
            }
        }

        /// <summary>设置或清除写测试目标路径 / Sets or clears the write-test target path</summary>
        public static void SetWriteTestFilePath(string? path)
        {
            _WriteTestFilePathOverride = string.IsNullOrWhiteSpace(path) ? string.Empty : path!;
        }

        /// <summary>合成回归样例文件路径 / Default path of the synthetic round-trip sample</summary>
        public static string DefaultFilePath
        {
            get { return Path.Combine(Path.GetTempPath(), "MRTALabAPI_DLIS_Test", "dlis_roundtrip.dlis"); }
        }

        /// <summary>
        /// 获取只读样例文件列表（按文件大小升序，排除写测试文件本身）。
        /// Gets the read-only sample file list, ordered by size and excluding the write-test file.
        /// </summary>
        public static List<string> GetSampleFiles()
        {
            List<string> files = new List<string>();
            if (!Directory.Exists(SampleDirectory)) return files;
            foreach (string path in Directory.GetFiles(SampleDirectory, "*.dlis"))
            {
                if (string.Equals(Path.GetFileName(path), WriteTestFileName, StringComparison.OrdinalIgnoreCase)) continue;
                files.Add(path);
            }
            files.Sort((a, b) => new FileInfo(a).Length.CompareTo(new FileInfo(b).Length));
            return files;
        }

        /// <summary>
        /// 测试结果：包含逐条断言日志、统计以及供可视化复用的样例数据。
        /// Test report: per-assertion log, statistics and sample data reused by the visual test window.
        /// </summary>
        public sealed class TestReport
        {
            /// <summary>通过条数 / Number of passed checks</summary>
            public int Passed { get; set; }
            /// <summary>失败条数 / Number of failed checks</summary>
            public int Failed { get; set; }
            /// <summary>是否全部通过 / Whether all checks passed</summary>
            public bool AllPass { get { return Failed == 0 && Passed > 0; } }
            /// <summary>样例文件路径 / Sample file path</summary>
            public string SampleFilePath { get; set; } = string.Empty;
            /// <summary>写测试文件路径 / Write-test file path</summary>
            public string WriteTestFilePath { get; set; } = string.Empty;
            /// <summary>只读测试文件数 / Number of read-only sample files</summary>
            public int ReadOnlyFileCount { get; set; }
            /// <summary>只读测试累计采样点数 / Total sample points scanned read-only</summary>
            public long ReadOnlySamplePoints { get; set; }
            /// <summary>全量复制写入的源曲线数 / Source curves written in the full-copy test</summary>
            public int WriteCurveCount { get; set; }
            /// <summary>全量复制写入的参数数 / Parameters written in the full-copy test</summary>
            public int WriteParameterCount { get; set; }
            /// <summary>全量复制写入的采样点数 / Sample points written in the full-copy test</summary>
            public long WriteSamplePoints { get; set; }
            /// <summary>逐条日志 / Per-check log lines</summary>
            public List<string> Lines { get; } = new List<string>();

            /// <summary>一维曲线样例值 / Sample values of the one-dimensional curve</summary>
            public float[] CurveValues { get; set; } = Array.Empty<float>();
            /// <summary>一维曲线起始深度 / Top depth of the one-dimensional curve</summary>
            public float CurveTop { get; set; }
            /// <summary>一维曲线终止深度 / Bottom depth of the one-dimensional curve</summary>
            public float CurveBottom { get; set; }
            /// <summary>一维曲线深度间距 / Depth spacing of the one-dimensional curve</summary>
            public float CurveSpacing { get; set; }
            /// <summary>一维曲线单位 / Unit of the one-dimensional curve</summary>
            public string CurveUnit { get; set; } = string.Empty;

            /// <summary>二维波形样例值（按深度优先展平）/ Sample wave values, flattened depth-first</summary>
            public float[] WaveValues { get; set; } = Array.Empty<float>();
            /// <summary>二维波形深度点数 / Depth count of the wave</summary>
            public int WaveDepthCount { get; set; }
            /// <summary>二维波形时间采样点数 / Time sample count of the wave</summary>
            public int WaveTimeCount { get; set; }
            /// <summary>二维波形起始深度 / Top depth of the wave</summary>
            public float WaveTop { get; set; }
            /// <summary>二维波形终止深度 / Bottom depth of the wave</summary>
            public float WaveBottom { get; set; }

            /// <summary>阵列曲线样例值 / Sample array values</summary>
            public float[] ArrayValues { get; set; } = Array.Empty<float>();
            /// <summary>参数表名称 / Parameter table name</summary>
            public string TableName { get; set; } = string.Empty;
            /// <summary>参数表列名 / Parameter table column names</summary>
            public List<string> TableColumnNames { get; } = new List<string>();
            /// <summary>参数表列值 / Parameter table column values</summary>
            public List<float[]> TableColumns { get; } = new List<float[]>();
        }

        /// <summary>
        /// MRT&A Lab 磁共振技术与应用实验室
        /// 一条曲线的内存快照，用于「源文件 → 新文件」的全量复制。
        /// In-memory snapshot of one curve, used by the full-content source-to-target copy.
        /// </summary>
        private sealed class CurveSnapshot
        {
            public string Name = string.Empty;
            public string Unit = string.Empty;
            public float Top;
            public float Bottom;
            public float Spacing;
            public int TimeCount;
            public int ArrayCount;
            public LoggingDataType Type = LoggingDataType.Curve;
            public float[] Values = Array.Empty<float>();
        }

        /// <summary>
        /// 运行全部测试：真实样例只读测试 → 全量复制写测试 → 合成闭环回归。
        /// Runs the whole suite: real-sample read-only tests, full-copy write test, synthetic round-trip regression.
        /// </summary>
        /// <param name="filePath">合成回归样例文件路径；为空时使用默认路径 / Synthetic sample path; the default is used when null</param>
        /// <param name="log">日志回调，可为 null / Optional log callback</param>
        /// <returns>测试报告 / Test report</returns>
        public static TestReport Run(string? filePath = null, Action<string>? log = null)
        {
            TestReport report = new TestReport();

            void Emit(string text)
            {
                report.Lines.Add(text);
                log?.Invoke(text);
            }

            void Check(bool ok, string name)
            {
                if (ok) report.Passed++; else report.Failed++;
                Emit((ok ? "PASS " : "FAIL ") + name);
            }

            Emit("========== DLIS 测试开始 / DLIS test suite started ==========");
            Emit("样例目录 / Sample directory: " + SampleDirectory);
            Emit("约束 / Constraint: 原始样例文件只读；所有写入只作用于新建的 " + WriteTestFileName + "。");
            Emit("      / Real samples are read-only; every write targets the new " + WriteTestFileName + " only.");

            RunReadOnlyTests(Emit, Check, report);
            RunFullCopyWriteTests(Emit, Check, report);
            RunSyntheticRoundTripTests(string.IsNullOrWhiteSpace(filePath) ? DefaultFilePath : filePath!, Emit, Check, report);
            RunDepthUnitTests(Emit, Check, report);

            Emit("========== 汇总 / Summary: PASS=" + report.Passed + "  FAIL=" + report.Failed
                 + "  " + (report.AllPass ? "全部通过 ALL PASS" : "存在失败 FAILURES") + " ==========");
            return report;
        }

        #region 阶段 4：深度单位统一回归 / Phase 4: depth-unit normalization regression

        /// <summary>
        /// 验证深度单位换算工具、读出后深度统一为米的契约，以及原始单位与换算系数的溯源信息。
        /// Verifies the depth-unit converter, the metres-only contract on read, and the retained
        /// native depth unit / conversion factor traceability fields.
        /// </summary>
        private static void RunDepthUnitTests(Action<string> emit, Action<bool, string> check, TestReport report)
        {
            emit("---- 阶段 4：深度单位统一回归 / Phase 4 depth-unit normalization ----");

            check(Math.Abs(DepthUnitConverter.Factor("m") - 1f) < 1e-6,
                "  m 系数为 1 / factor of m is 1");
            check(Math.Abs(DepthUnitConverter.Factor("ft") - 0.3048f) < 1e-5,
                "  ft 系数为 0.3048 / factor of ft is 0.3048");
            check(Math.Abs(DepthUnitConverter.Factor("0.1 in") - 0.00254f) < 1e-7,
                "  0.1 in 系数为 0.00254 / factor of 0.1 in is 0.00254");
            check(Math.Abs(DepthUnitConverter.ToMeters(14757.03f, "ft") - 4497.94f) < 1.0,
                "  ft 深度换算为米 / ft depth converted to metres, actual="
                + DepthUnitConverter.ToMeters(14757.03f, "ft").ToString("F3", System.Globalization.CultureInfo.InvariantCulture));
            check(Math.Abs(DepthUnitConverter.FromMeters(1f, "ft") - 3.28084f) < 1e-3,
                "  米反算为 ft / metre converted back to ft");
            check(!DepthUnitConverter.IsKnown("GAPI") && Math.Abs(DepthUnitConverter.Factor("GAPI") - 1f) < 1e-9,
                "  未知单位不换算 / unknown unit falls back to factor 1");

            // 真实 DLIS 源文件：索引通道 TDEP 的 UNITS 为 "0.1 in"，读出后深度三量必须是米。
            // Real DLIS sample: the TDEP index channel UNITS is "0.1 in"; depths must be metres after read.
            List<string> files = GetSampleFiles();
            if (files.Count > 0)
            {
                using (DLISOperator op = new DLISOperator())
                using (FileStream fs = new FileStream(files[0], FileMode.Open, FileAccess.Read, FileShare.Read))
                {
                    LoggingDataOperationResult open = op.OpenFile(fs, Password);
                    check(!open.IsFailure, "  真实样例只读打开 / real sample opened read-only");
                    if (!open.IsFailure)
                    {
                        ICurve? tdep = op.ReadCurve("TDEP");
                        check(tdep != null && string.Equals(tdep.DepthUnit, "m", StringComparison.OrdinalIgnoreCase),
                            "  真实样例 DepthUnit = m / real sample DepthUnit is m");
                        check(tdep != null && tdep.TopDepth > 0 && tdep.TopDepth < 10000,
                            "  真实样例深度已换算为米（<10000）/ depth converted to metres (<10000), actual="
                            + (tdep == null ? "null" : tdep.TopDepth.ToString("F3", System.Globalization.CultureInfo.InvariantCulture)));
                        check(tdep != null && tdep.DepthSpacing > 0 && tdep.DepthSpacing < 1,
                            "  真实样例间距已换算为米（<1）/ spacing converted to metres (<1), actual="
                            + (tdep == null ? "null" : tdep.DepthSpacing.ToString("F6", System.Globalization.CultureInfo.InvariantCulture)));
                        check(tdep != null && string.Equals(tdep.SourceDepthUnit, "0.1 in", StringComparison.OrdinalIgnoreCase),
                            "  真实样例保留原始深度单位 0.1 in / native depth unit 0.1 in retained, actual="
                            + (tdep == null ? "null" : tdep.SourceDepthUnit));
                        check(tdep != null && Math.Abs(tdep.DepthUnitFactor - 0.00254f) < 1e-7f
                            && Math.Abs(DepthUnitConverter.Factor(tdep.SourceDepthUnit) - tdep.DepthUnitFactor) < 1e-7f,
                            "  真实样例到米系数 0.00254 且与换算工具一致 / factor 0.00254 matches converter, actual="
                            + (tdep == null ? "null" : tdep.DepthUnitFactor.ToString("F6", System.Globalization.CultureInfo.InvariantCulture)));
                    }
                    op.CloseFile();
                }
            }

            // 写测试.dlis：索引占位通道的 UNITS 必须为 m，回读全部曲线 DepthUnit 也必须为 m。
            // Write-test file: the index placeholder UNITS must be m and every read curve must report m.
            string writePath = WriteTestFilePath;
            if (File.Exists(writePath))
            {
                using (DLISOperator op = new DLISOperator())
                using (FileStream fs = new FileStream(writePath, FileMode.Open, FileAccess.Read, FileShare.Read))
                {
                    LoggingDataOperationResult open = op.OpenFile(fs, Password);
                    check(!open.IsFailure, "  写测试.dlis 只读打开 / write-test file opened read-only");
                    if (!open.IsFailure)
                    {
                        List<BaseCurve> frames = op.GetAllCurvesNullValuesList();
                        bool allMeters = frames.Count > 0;
                        foreach (BaseCurve f in frames)
                        {
                            if (!string.Equals(f.DepthUnit, "m", StringComparison.OrdinalIgnoreCase)) { allMeters = false; break; }
                        }
                        check(allMeters, "  写测试.dlis 全部曲线 DepthUnit = m / all curves DepthUnit is m, count=" + frames.Count);
                        bool allTrace = frames.Count > 0;
                        foreach (BaseCurve f in frames)
                        {
                            if (!string.Equals(f.SourceDepthUnit, "m", StringComparison.OrdinalIgnoreCase)
                                || Math.Abs(f.DepthUnitFactor - 1f) > 1e-6f)
                            {
                                allTrace = false;
                                break;
                            }
                        }
                        check(allTrace, "  写测试.dlis 溯源字段为 m / 1 / native unit m and factor 1, count=" + frames.Count);
                    }
                    op.CloseFile();
                }
            }
        }

        #endregion

        #region 阶段 1：真实样例只读测试 / Phase 1: real-sample read-only tests

        /// <summary>
        /// 对样例目录下全部 DLIS 文件执行只读扫描与读取断言，并校验原文件 MD5 / 大小 / 时间戳完全不变。
        /// Scans every sample DLIS file read-only and verifies the original MD5, size and timestamp are unchanged.
        /// </summary>
        private static void RunReadOnlyTests(Action<string> emit, Action<bool, string> check, TestReport report)
        {
            emit("---- 阶段 1：真实样例只读测试 / Phase 1 real-sample read-only tests ----");
            List<string> files = GetSampleFiles();
            check(files.Count > 0, "找到样例 DLIS 文件 / Sample DLIS files found, count=" + files.Count);
            if (files.Count == 0)
            {
                emit("未找到样例文件，跳过只读测试 / No sample files found, read-only tests skipped");
                return;
            }

            long totalPoints = 0;
            foreach (string file in files)
            {
                FileInfo before = new FileInfo(file);
                string hashBefore = FileHash(file);
                long lengthBefore = before.Length;
                DateTime timeBefore = before.LastWriteTimeUtc;

                Stopwatch sw = Stopwatch.StartNew();
                using (FileStream fs = new FileStream(file, FileMode.Open, FileAccess.Read, FileShare.Read))
                using (DLISOperator op = new DLISOperator())
                {
                    LoggingDataOperationResult open = op.OpenFile(fs, Password);
                    sw.Stop();
                    check(open.IsSuccess, "只读打开 / Open read-only: " + before.Name + " " + open.ErrorMessage);
                    if (open.IsFailure) continue;

                    List<string> names = op.GetCurveNames();
                    Dictionary<string, LoggingDataType> info = op.GetAllCurvesInfo();
                    List<string> flows = op.GetFlowNameList();
                    List<BaseCurve> frameworks = op.GetAllCurvesNullValuesList();
                    Dictionary<string, BaseCurve> frameDict = op.GetAllCurvesNullValuesDictionary();
                    emit("  " + before.Name + "：大小=" + (lengthBefore / 1024.0 / 1024.0).ToString("F2") + " MB"
                        + "，打开=" + sw.ElapsedMilliseconds + " ms"
                        + "，曲线=" + names.Count + "，参数=" + flows.Count);

                    check(names.Count > 0, "  曲线清单非空 / Curve list not empty");
                    check(info.Count == names.Count, "  GetAllCurvesInfo 数量一致 / type map count");
                    check(frameworks.Count == names.Count, "  GetAllCurvesNullValuesList 数量一致 / framework list count");
                    check(frameDict.Count == names.Count, "  GetAllCurvesNullValuesDictionary 数量一致 / framework dictionary count");
                    check(flows.Count > 0, "  参数（Flow）清单非空 / Parameter list not empty");

                    int emptyCurves = 0;
                    int metadataOnly = 0;
                    long points = 0;
                    int invalidDepth = 0;
                    foreach (string name in names)
                    {
                        float[]? values = op.ReadCurveValue(name);
                        if (values == null || values.Length == 0)
                        {
                            emptyCurves++;
                            // 不属于任何 FRAME 的通道只有 CHANNEL 元数据，本来就没有 FFLR 采样值。
                            // Channels belonging to no FRAME carry CHANNEL metadata only and have no FFLR samples.
                            BaseCurve? frame = frameworks.FirstOrDefault(
                                f => string.Equals(f.Name, name, StringComparison.OrdinalIgnoreCase));
                            if (frame is DlisCurve dc && string.IsNullOrEmpty(dc.FrameName)) metadataOnly++;
                        }
                        else points += values.Length;
                    }
                    foreach (BaseCurve f in frameworks)
                    {
                        if (f.TopDepth <= NullValue + 1 || f.BottomDepth <= NullValue + 1) invalidDepth++;
                    }
                    totalPoints += points;
                    check(emptyCurves == metadataOnly,
                        "  仅无 FRAME 的元数据通道无采样值 / only metadata-only channels lack samples, empty="
                        + emptyCurves + ", metadataOnly=" + metadataOnly);

                    // 修复同名 CHANNEL 覆盖后，真实样例中的多维通道应能被识别为 Wave 并读出完整采样值。
                    // After fixing same-name CHANNEL overwrites, multi-dimensional channels in real samples
                    // must be recognized as waves with their full sample data.
                    int waveCount = info.Count(kv => kv.Value == LoggingDataType.Wave);
                    check(waveCount > 0, "  样例含二维波形曲线 / sample contains wave curves, count=" + waveCount);
                    BaseCurve? waveFramework = frameworks.FirstOrDefault(f => f.DataType == LoggingDataType.Wave
                        && f is DlisCurve wf && !string.IsNullOrEmpty(wf.FrameName));
                    IWave? sampleWave = waveFramework == null ? null : op.ReadWave(waveFramework.Name);
                    check(sampleWave != null && sampleWave.TimeSampleCount > 1
                        && sampleWave.Values.Length >= sampleWave.TimeSampleCount,
                        "  二维波形可读且采样值完整 / wave curve readable with samples, name="
                        + (waveFramework == null ? "<none>" : waveFramework.Name));
                    check(invalidDepth == 0, "  全部曲线深度信息有效 / All curve depth ranges valid");
                    check(frameworks.All(f => string.Equals(f.DepthUnit, "m", StringComparison.OrdinalIgnoreCase)),
                        "  全部曲线 DepthUnit = m / all frameworks DepthUnit is m");
                    check(points > 0, "  累计采样点数 > 0 / Total sample points > 0, actual=" + points);

                    ICurve? tdep = op.ReadCurve("TDEP");
                    check(tdep != null, "  ReadCurve(TDEP) 返回对象 / ReadCurve(TDEP) returns an object");
                    check(tdep != null && tdep.TopDepth > 0 && tdep.BottomDepth >= tdep.TopDepth,
                        "  TDEP 深度范围合理 / TDEP depth range is sensible");
                    check(tdep != null && tdep.TopDepth > 0 && tdep.TopDepth < 10000,
                        "  TDEP 深度已由 0.1 in 换算为米 / TDEP depth converted from 0.1 in to metres, actual="
                        + (tdep == null ? "null" : tdep.TopDepth.ToString("F3", System.Globalization.CultureInfo.InvariantCulture)));
                    float[]? tdepValues = op.ReadCurveValue("TDEP");
                    check(tdepValues != null && tdepValues.Length > 0, "  ReadCurveValue(TDEP) 非空 / TDEP values not empty");
                    string? temp = op.ReadFlow("TEMP_MC");
                    check(!string.IsNullOrEmpty(temp), "  ReadFlow(TEMP_MC) 非空 / TEMP_MC parameter readable, value=" + temp);
                    check(op.ReadCurveValue("__NO_SUCH_CURVE__") == null, "  不存在的曲线返回 null / Missing curve returns null");
                    check(op.ReadFlow("__NO_SUCH_FLOW__") == null, "  不存在的参数返回 null / Missing parameter returns null");
                    check(op.ReadCurveValue("tdep") != null, "  曲线名大小写不敏感 / Curve name is case-insensitive");

                    op.CloseFile();
                }

                FileInfo after = new FileInfo(file);
                string hashAfter = FileHash(file);
                bool unchanged = hashAfter == hashBefore && after.Length == lengthBefore
                                 && after.LastWriteTimeUtc == timeBefore;
                check(unchanged, "  原文件完全未改变（MD5 / 大小 / 时间戳）/ Source file unchanged (MD5, size, timestamp)");
                emit("  MD5=" + hashBefore + (unchanged ? "（未变化 / unchanged）" : "（已变化 / CHANGED）"));
            }

            report.ReadOnlyFileCount = files.Count;
            report.ReadOnlySamplePoints = totalPoints;
            emit("只读测试完成 / Read-only tests done: " + files.Count + " 个文件，累计 " + totalPoints
                 + " 个采样点，原始文件均未改变 / files, " + totalPoints + " sample points, no source file changed.");
        }

        #endregion

        #region 阶段 2：全量复制写测试 / Phase 2: full-content copy-write test

        /// <summary>
        /// 把最小样例文件的全部内容（一维曲线、二维曲线与参数）写入新建的「写测试.dlis」，再回读逐点校验。
        /// Writes the complete content of the smallest sample (1-D curves, 2-D curves and parameters)
        /// into a new 写测试.dlis, then reopens it and verifies every value.
        /// </summary>
        private static void RunFullCopyWriteTests(Action<string> emit, Action<bool, string> check, TestReport report)
        {
            emit("---- 阶段 2：全量复制写测试 / Phase 2 full-content copy-write test ----");
            List<string> files = GetSampleFiles();
            if (files.Count == 0)
            {
                check(false, "存在可用的源文件 / A source sample exists");
                return;
            }

            string source = files[0];
            string target = WriteTestFilePath;
            string sourceHashBefore = FileHash(source);
            emit("源文件 / Source (smallest sample): " + Path.GetFileName(source));
            emit("目标文件 / Target (new file): " + target);
            emit("说明 / Note: 源文件仅以 FileAccess.Read 打开；若样例中不含二维曲线，将额外合成二维波形与阵列曲线，"
                 + "以保证一维 / 二维 / 参数三类数据全部覆盖。");
            emit("      / If the sample contains no 2-D curves, a synthesized wave and array curve are added.");

            List<CurveSnapshot> curves = new List<CurveSnapshot>();
            List<KeyValuePair<string, string>> flows = new List<KeyValuePair<string, string>>();
            int sourceWaveCount = 0;
            int sourceArrayCount = 0;

            using (FileStream fs = new FileStream(source, FileMode.Open, FileAccess.Read, FileShare.Read))
            using (DLISOperator src = new DLISOperator())
            {
                LoggingDataOperationResult open = src.OpenFile(fs, Password);
                check(open.IsSuccess, "只读打开源文件 / Open source read-only " + open.ErrorMessage);
                if (open.IsFailure) return;

                Dictionary<string, LoggingDataType> info = src.GetAllCurvesInfo();
                foreach (BaseCurve f in src.GetAllCurvesNullValuesList())
                {
                    float[]? values = src.ReadCurveValue(f.Name);
                    if (values == null || values.Length == 0) continue;
                    LoggingDataType type = info.TryGetValue(f.Name, out LoggingDataType t) ? t : LoggingDataType.Curve;
                    if (type == LoggingDataType.Wave) sourceWaveCount++;
                    if (type == LoggingDataType.Array) sourceArrayCount++;
                    curves.Add(new CurveSnapshot
                    {
                        Name = f.Name,
                        Unit = f.Unit,
                        Top = f.TopDepth,
                        Bottom = f.BottomDepth,
                        Spacing = f.DepthSpacing,
                        TimeCount = f.TimeSampleCount,
                        ArrayCount = f.ArrayCount,
                        Type = type,
                        Values = values
                    });
                }
                foreach (string name in src.GetFlowNameList())
                    flows.Add(new KeyValuePair<string, string>(name, src.ReadFlow(name) ?? string.Empty));
                src.CloseFile();
            }
            emit("源内容 / Source content: " + curves.Count + " 条曲线（Wave=" + sourceWaveCount
                 + ", Array=" + sourceArrayCount + "），" + flows.Count + " 个参数，"
                 + curves.Sum(c => (long)c.Values.Length) + " 个采样点。");
            check(curves.Count > 0 && flows.Count > 0, "源内容扫描完整 / Source content scanned");

            // 合成二维数据：源文件不含二维曲线时补齐三类数据 / Synthesized 2-D data when the source has none.
            int synthWaveDepth = 8;
            int synthWaveTime = 16;
            float[] synthWave = new float[synthWaveDepth * synthWaveTime];
            for (int d = 0; d < synthWaveDepth; d++)
                for (int t = 0; t < synthWaveTime; t++)
                    synthWave[d * synthWaveTime + t] = (float)(Math.Sin((d + t) * 0.35) * 40 + 60);
            int synthArrayProbe = 2;
            int synthArrayTime = 3;
            int synthArrayDepth = 4;
            float[] synthArray = new float[synthArrayDepth * synthArrayProbe * synthArrayTime];
            for (int d = 0; d < synthArrayDepth; d++)
                for (int p = 0; p < synthArrayProbe; p++)
                    for (int t = 0; t < synthArrayTime; t++)
                        synthArray[d * synthArrayProbe * synthArrayTime + p * synthArrayTime + t] = d * 100f + p * 10f + t + 1f;

            if (File.Exists(target)) File.Delete(target);
            Stopwatch sw = Stopwatch.StartNew();
            int writeFailures = 0;
            using (DLISOperator dst = new DLISOperator())
            {
                LoggingDataOperationResult create = dst.CreateFile(target, Password);
                check(create.IsSuccess, "创建 写测试.dlis / Create 写测试.dlis " + create.ErrorMessage);
                if (create.IsFailure) return;
                // 批量导入：关闭即时落盘，由 CloseFile 一次性写出全部内容。
                // Bulk import: disable per-write flushing so CloseFile writes the whole model once.
                dst.AutoFlush = false;

                foreach (CurveSnapshot c in curves)
                {
                    LoggingDataOperationResult r;
                    if (c.Type == LoggingDataType.Wave)
                        r = dst.WriteWaveValue(c.Name, c.Unit, c.Values, Math.Max(1, c.TimeCount), c.Top, c.Bottom);
                    else if (c.Type == LoggingDataType.Array)
                        r = dst.WriteArrayValue(c.Name, c.Unit, c.Values, Math.Max(1, c.ArrayCount),
                            Math.Max(1, c.TimeCount), c.Top, c.Bottom);
                    else
                        r = dst.WriteCurveValue(c.Name, c.Unit, c.Values, c.Top, c.Bottom);
                    if (r.IsFailure)
                    {
                        writeFailures++;
                        if (writeFailures <= 5) emit("  写入失败 / Write failed: " + c.Name + " - " + r.ErrorMessage);
                    }
                }
                check(writeFailures == 0, "全部 " + curves.Count + " 条源曲线写入成功 / All source curves written");

                LoggingDataOperationResult w1 = dst.WriteWaveValue(SynthWaveName, "mV", synthWave,
                    synthWaveTime, 1000f, 1000f + (synthWaveDepth - 1) * 0.1f);
                check(w1.IsSuccess, "写入二维波形 " + SynthWaveName + " / Write 2-D wave " + w1.ErrorMessage);
                LoggingDataOperationResult w2 = dst.WriteArrayValue(SynthArrayName, "n/a", synthArray,
                    synthArrayProbe, synthArrayTime, 2000f, 2000f + (synthArrayDepth - 1) * 0.1f);
                check(w2.IsSuccess, "写入阵列曲线 " + SynthArrayName + " / Write array curve " + w2.ErrorMessage);

                int flowFailures = 0;
                foreach (KeyValuePair<string, string> pair in flows)
                {
                    LoggingDataOperationResult r = dst.WriteFlow(pair.Key, pair.Value);
                    if (r.IsFailure) flowFailures++;
                }
                check(flowFailures == 0, "全部 " + flows.Count + " 个参数写入成功 / All parameters written");

                dst.CloseFile();
            }
            sw.Stop();
            FileInfo targetInfo = new FileInfo(target);
            check(targetInfo.Exists && targetInfo.Length > 1024,
                "写测试.dlis 已落盘且非空 / Write-test file written and non-empty, size=" + targetInfo.Length);
            emit("写入耗时 / Write elapsed: " + sw.ElapsedMilliseconds + " ms，文件大小 / File size: "
                 + (targetInfo.Length / 1024.0 / 1024.0).ToString("F2") + " MB");

            // 回读校验 / Reopen and verify.
            using (FileStream fs = new FileStream(target, FileMode.Open, FileAccess.Read, FileShare.Read))
            using (DLISOperator verify = new DLISOperator())
            {
                LoggingDataOperationResult open = verify.OpenFile(fs, Password);
                check(open.IsSuccess, "重新打开 写测试.dlis / Reopen 写测试.dlis " + open.ErrorMessage);
                if (open.IsFailure) return;

                List<string> names = verify.GetCurveNames();
                check(names.Count == curves.Count + 2,
                    "曲线总数 = 源曲线 + 2 条合成二维曲线 / Curve count = source + 2 synthesized, actual=" + names.Count);

                int mismatch = 0;
                long verifiedPoints = 0;
                foreach (CurveSnapshot c in curves)
                {
                    float[]? values = verify.ReadCurveValue(c.Name);
                    if (!Same(values, c.Values))
                    {
                        mismatch++;
                        if (mismatch <= 5) emit("  回读不一致 / Read-back mismatch: " + c.Name);
                    }
                    else verifiedPoints += c.Values.Length;
                }
                check(mismatch == 0, "全部源曲线采样值逐点一致 / All source curve values match point by point");

                IWave? wave = verify.ReadWave(SynthWaveName);
                check(wave != null && wave.TimeSampleCount == synthWaveTime
                      && Same(verify.ReadWaveValue(SynthWaveName), synthWave),
                    "合成二维波形回读一致 / Synthesized 2-D wave round trip");
                IArray? array = verify.ReadArray(SynthArrayName);
                check(array != null && array.ArrayCount == synthArrayProbe
                      && Same(verify.ReadArrayValue(SynthArrayName), synthArray),
                    "合成阵列曲线回读一致 / Synthesized array curve round trip");

                List<string> verifyFlows = verify.GetFlowNameList();
                check(verifyFlows.Count == flows.Count,
                    "参数数量一致 / Parameter count matches, actual=" + verifyFlows.Count);
                int asciiTotal = 0;
                int asciiMatch = 0;
                int nonAscii = 0;
                foreach (KeyValuePair<string, string> pair in flows)
                {
                    string? content = verify.ReadFlow(pair.Key);
                    bool isAscii = pair.Value.Length == 0 || pair.Value.All(ch => ch < 128);
                    if (!isAscii) { nonAscii++; continue; }
                    asciiTotal++;
                    if (content == pair.Value) asciiMatch++;
                }
                check(asciiMatch == asciiTotal,
                    "纯 ASCII 参数内容一致 / ASCII parameter contents match " + asciiMatch + "/" + asciiTotal);
                emit("  非 ASCII 参数 / Non-ASCII parameters: " + nonAscii
                     + " 个（DLIS ASCII 表示码会退化为 '?'，仅记录不判失败 / recorded only, not a failure）");

                verify.CloseFile();
            }

            check(FileHash(source) == sourceHashBefore, "源文件 MD5 未改变 / Source MD5 unchanged");
            report.WriteTestFilePath = target;
            report.WriteCurveCount = curves.Count + 2;
            report.WriteParameterCount = flows.Count;
            report.WriteSamplePoints = curves.Sum(c => (long)c.Values.Length) + synthWave.Length + synthArray.Length;
            emit("全量复制写测试完成 / Full-copy write test done: " + report.WriteCurveCount + " 条曲线，"
                 + report.WriteParameterCount + " 个参数，" + report.WriteSamplePoints + " 个采样点。");
        }

        #endregion

        #region 阶段 3：合成闭环回归 / Phase 3: synthetic round-trip regression

        /// <summary>
        /// 原有 69 项合成数据闭环回归：一维曲线、二维波形、阵列曲线、参数表与 Flow 的写入 → 读取 → 覆盖。
        /// Original 69-check synthetic round trip for curves, waves, arrays, tables and flows.
        /// </summary>
        private static void RunSyntheticRoundTripTests(string path, Action<string> emit,
            Action<bool, string> check, TestReport report)
        {
            emit("---- 阶段 3：合成闭环回归 / Phase 3 synthetic round-trip regression ----");
            report.SampleFilePath = path;
            string? directory = Path.GetDirectoryName(path);
            if (!string.IsNullOrEmpty(directory)) Directory.CreateDirectory(directory);
            if (File.Exists(path)) File.Delete(path);
            emit("回归样例 / Regression sample: " + path);

            // 一维曲线：8 个深度点，含一个 -9999.9 空值 / 1-D curve: 8 depth samples with one -9999.9 null
            float[] gr = { 12.5f, 22.0f, NullValue, 42.5f, 52.0f, 61.5f, 70.0f, 88.5f };
            float[] rhob = { 2.10f, 2.15f, 2.20f, 2.25f, 2.30f, 2.35f, 2.40f, 2.45f };
            float grTop = 1000.0f;
            float grBottom = 1000.7f;
            float grSpacing = 0.1f;

            // 二维波形：6 个深度点 × 8 个时间采样 / 2-D wave: 6 depth points x 8 time samples
            int waveDepth = 6;
            int waveTime = 8;
            float[] wave = new float[waveDepth * waveTime];
            for (int d = 0; d < waveDepth; d++)
                for (int t = 0; t < waveTime; t++)
                    wave[d * waveTime + t] = d * 10f + t + 0.5f;
            float waveTop = 1000.0f;
            float waveBottom = 1000.5f;

            // 阵列曲线：4 深度 × 2 探头 × 3 时间 / Array curve: 4 depth x 2 probes x 3 time samples
            int arrayProbe = 2;
            int arrayTime = 3;
            float[] array = new float[4 * arrayProbe * arrayTime];
            for (int d = 0; d < 4; d++)
                for (int p = 0; p < arrayProbe; p++)
                    for (int t = 0; t < arrayTime; t++)
                        array[d * arrayProbe * arrayTime + p * arrayTime + t] = d * 100f + p * 10f + t + 1f;

            string[] columnNames = { "P_ALPHA", "P_BETA", "P_GAMMA" };
            float[][] columns =
            {
                new float[] { 1.0f, 2.0f, 3.0f, 4.0f, 5.0f },
                new float[] { 10.5f, 20.5f, 30.5f, 40.5f, 50.5f },
                new float[] { -1.0f, -2.0f, -3.0f, -4.0f, NullValue }
            };

            report.CurveValues = gr;
            report.CurveTop = grTop;
            report.CurveBottom = grBottom;
            report.CurveSpacing = grSpacing;
            report.CurveUnit = CurveUnit;
            report.WaveValues = wave;
            report.WaveDepthCount = waveDepth;
            report.WaveTimeCount = waveTime;
            report.WaveTop = waveTop;
            report.WaveBottom = waveBottom;
            report.ArrayValues = array;
            report.TableName = TableName;
            foreach (string name in columnNames) report.TableColumnNames.Add(name);
            foreach (float[] col in columns) report.TableColumns.Add(col);

            using (DLISOperator op = new DLISOperator())
            {
                check(op.CreateFile(path, "wrong-password").IsFailure, "错误密钥创建被拒绝 / Wrong password rejected");
                LoggingDataOperationResult create = op.CreateFile(path, Password);
                check(create.IsSuccess, "创建 DLIS 文件 / Create DLIS file: " + create.ErrorMessage);

                LoggingDataOperationResult r1 = op.WriteCurveValue(CurveName, CurveUnit, gr, grTop, grBottom);
                check(r1.IsSuccess, "写入一维曲线 GR / Write 1-D curve GR: " + r1.ErrorMessage);
                LoggingDataOperationResult r2 = op.WriteCurveValue(SecondCurveName, "g/cm3", rhob, grTop, grBottom);
                check(r2.IsSuccess, "写入一维曲线 RHOB / Write 1-D curve RHOB: " + r2.ErrorMessage);
                LoggingDataOperationResult r3 = op.WriteWaveValue(WaveName, "mV", wave, waveTime, waveTop, waveBottom);
                check(r3.IsSuccess, "写入二维波形 VDL / Write 2-D wave VDL: " + r3.ErrorMessage);
                LoggingDataOperationResult r4 = op.WriteArrayValue(ArrayName, "n/a", array, arrayProbe, arrayTime, waveTop, waveBottom);
                check(r4.IsSuccess, "写入阵列曲线 NMR_ARRAY / Write array curve: " + r4.ErrorMessage);

                DlisTable table = new DlisTable { Name = TableName };
                for (int i = 0; i < columnNames.Length; i++) table.AddColumn(columnNames[i], columns[i]);
                LoggingDataOperationResult r5 = op.WriteTable(table);
                check(r5.IsSuccess, "写入参数表 PARAMS / Write parameter table PARAMS: " + r5.ErrorMessage);
                LoggingDataOperationResult r6 = op.WriteFlow(FlowName, "DLIS round trip NOTE");
                check(r6.IsSuccess, "写入 Flow NOTE / Write Flow NOTE: " + r6.ErrorMessage);

                check(op.GetCurveNames().Count == 7, "写入态曲线数为 7 / Seven curves present while writing");
                op.CloseFile();
                check(File.Exists(path) && new FileInfo(path).Length > 80, "文件已落盘且非空 / File written and non-empty");
            }

            using (DLISOperator op = new DLISOperator())
            {
                LoggingDataOperationResult open = op.OpenFile(path, Password);
                check(open.IsSuccess, "打开 DLIS 文件 / Open DLIS file: " + open.ErrorMessage);
                check(op.OpenFile(path, Password).IsFailure, "重复打开被拒绝 / Duplicate open rejected");
                check(op.GetFileName() == path, "GetFileName 返回当前文件 / GetFileName returns current file");

                List<string> names = op.GetCurveNames();
                check(names.Count == 7, "曲线总数为 7 / Total curve count = 7, actual " + names.Count);
                check(names.Contains(CurveName) && names.Contains(SecondCurveName) && names.Contains(WaveName)
                      && names.Contains(ArrayName) && names.Contains("P_ALPHA"), "曲线名称齐全 / All curve names present");

                ICurve? curve = op.ReadCurve(CurveName);
                check(curve != null, "ReadCurve 返回曲线对象 / ReadCurve returns an object");
                check(curve != null && curve.Name == CurveName, "ReadCurve 名称 / curve name");
                check(curve != null && curve.Unit == CurveUnit, "ReadCurve 单位 / curve unit, actual " + curve?.Unit);
                check(curve != null && string.Equals(curve.DepthUnit, "m", StringComparison.OrdinalIgnoreCase),
                    "ReadCurve 深度单位 DepthUnit = m / depth unit is m, actual " + curve?.DepthUnit);
                check(curve != null && string.Equals(curve.SourceDepthUnit, "m", StringComparison.OrdinalIgnoreCase)
                    && Math.Abs(curve.DepthUnitFactor - 1f) < 1e-6f,
                    "ReadCurve 溯源字段 m / 1 / native unit m and factor 1, actual "
                    + curve?.SourceDepthUnit + " / " + curve?.DepthUnitFactor);
                check(curve != null && Nearly(curve.TopDepth, grTop), "ReadCurve 起始深度 / top depth, actual " + curve?.TopDepth);
                check(curve != null && Nearly(curve.BottomDepth, grBottom), "ReadCurve 终止深度 / bottom depth, actual " + curve?.BottomDepth);
                check(curve != null && Nearly(curve.DepthSpacing, grSpacing), "ReadCurve 深度间距 / depth spacing, actual " + curve?.DepthSpacing);
                check(curve != null && curve.DepthSampleCount == gr.Length, "ReadCurve 采样点数 / sample count, actual " + curve?.DepthSampleCount);
                check(curve != null && Same(curve.Values, gr), "ReadCurve 采样值 / sample values");
                check(Same(op.ReadCurveValue(CurveName), gr), "ReadCurveValue 采样值 / curve values");
                check(Same(op.ReadCurveValue("gr"), gr), "曲线名大小写不敏感 / curve name is case-insensitive");
                float[]? grValues = op.ReadCurveValue(CurveName);
                check(grValues != null && grValues.Length > 2 && Nearly(grValues[2], NullValue),
                    "空值 -9999.9 原样保留 / -9999.9 null value preserved");
                check(op.ReadCurveValue("NO_SUCH_CURVE") == null, "不存在的曲线返回 null / Missing curve returns null");
                check(Same(op.ReadCurveValue(SecondCurveName), rhob), "ReadCurveValue RHOB / second curve values");

                IWave? w = op.ReadWave(WaveName);
                check(w != null, "ReadWave 返回波形对象 / ReadWave returns an object");
                check(w != null && w.TimeSampleCount == waveTime, "ReadWave 时间采样点数 / time sample count, actual " + w?.TimeSampleCount);
                check(w != null && Same(w.Values, wave), "ReadWave 采样值 / wave values");
                check(Same(op.ReadWaveValue(WaveName), wave), "ReadWaveValue 采样值 / wave values by name");
                check(op.ReadWave(CurveName) == null, "一维曲线不能当波形读取 / A 1-D curve is not readable as a wave");

                IArray? a = op.ReadArray(ArrayName);
                check(a != null, "ReadArray 返回阵列对象 / ReadArray returns an object");
                check(a != null && a.ArrayCount == arrayProbe, "ReadArray 探头数 / probe count, actual " + a?.ArrayCount);
                check(a != null && a.TimeSampleCount == arrayTime, "ReadArray 时间采样点数 / time sample count, actual " + a?.TimeSampleCount);
                check(a != null && Same(a.Values, array), "ReadArray 采样值 / array values");
                check(Same(op.ReadArrayValue(ArrayName), array), "ReadArrayValue 采样值 / array values by name");

                ITable? t = op.ReadTable(TableName);
                check(t != null, "ReadTable 返回参数表 / ReadTable returns a table");
                check(t != null && t.Name == TableName, "ReadTable 表名 / table name");
                check(t != null && t.ColumnNames.Count == columnNames.Length && t.Columns.Count == columnNames.Length,
                    "ReadTable 列数 / column count, actual " + t?.ColumnNames.Count);
                if (t != null)
                {
                    for (int i = 0; i < columnNames.Length; i++)
                    {
                        check(t.ColumnNames[i] == columnNames[i], "ReadTable 列名 " + columnNames[i] + " / column name");
                        check(Same(t.Columns[i], columns[i]), "ReadTable 列值 " + columnNames[i] + " / column values");
                    }
                }
                check(op.ReadTable("NO_SUCH_TABLE") == null, "不存在的表返回 null / Missing table returns null");

                check(op.ReadFlow(FlowName) == "DLIS round trip NOTE", "ReadFlow 内容 / Flow content, actual " + op.ReadFlow(FlowName));
                check(op.ReadFlow("NO_SUCH_FLOW") == null, "不存在的 Flow 返回 null / Missing Flow returns null");
                check(op.GetFlowNameList().Count == 1, "内部表映射对 Flow 列表隐藏 / Internal table mapping hidden, actual " + op.GetFlowNameList().Count);
                Dictionary<string, LoggingDataType> info = op.GetAllCurvesInfo();
                check(info.Count == 7 && info[CurveName] == LoggingDataType.Curve
                      && info[WaveName] == LoggingDataType.Wave && info[ArrayName] == LoggingDataType.Array,
                    "GetAllCurvesInfo 类型正确 / curve data types");
                Dictionary<string, BaseCurve> frameworks = op.GetAllCurvesNullValuesDictionary();
                check(frameworks.Count == 7 && frameworks[CurveName].Values.Length == 0,
                    "GetAllCurvesNullValuesDictionary 不含采样值 / frameworks without values");
                check(op.GetAllCurvesNullValuesList().Count == 7, "GetAllCurvesNullValuesList / framework list");

                op.CloseFile();
                check(op.ReadCurveValue(CurveName) == null, "关闭后读取返回 null / Read after close returns null");
            }

            // 流重载 / Stream overload
            using (FileStream fs = File.OpenRead(path))
            using (DLISOperator op = new DLISOperator())
            {
                check(op.OpenFile(fs, Password).IsSuccess, "从流打开 / Open from stream");
                check(Same(op.ReadCurveValue(CurveName), gr), "流读取一维曲线 / Read 1-D curve from stream");
                check(Same(op.ReadWaveValue(WaveName), wave), "流读取二维波形 / Read 2-D wave from stream");
                ITable? t = op.ReadTable(TableName);
                check(t != null && t.ColumnNames.Count == 3, "流读取参数表 / Read parameter table from stream");
                op.CloseFile();
                check(fs.CanRead, "CloseFile 不关闭调用方流 / CloseFile leaves the caller stream open");
            }

            // 覆盖写入 / Overwrite
            string overwritePath = Path.Combine(directory ?? Path.GetTempPath(), "dlis_overwrite.dlis");
            if (File.Exists(overwritePath)) File.Delete(overwritePath);
            using (DLISOperator op = new DLISOperator())
            {
                check(op.CreateFile(overwritePath, Password).IsSuccess, "创建覆盖测试文件 / Create overwrite file");
                check(op.WriteCurveValue(CurveName, CurveUnit, new float[] { 1f, 2f, 3f }, 2000f, 2000.2f).IsSuccess,
                    "首次写入 GR / First GR write");
                check(op.WriteCurveValue(CurveName, CurveUnit, new float[] { 9f, 8f, 7f, 6f }, 2000f, 2000.3f).IsSuccess,
                    "同名覆盖写入 GR / Overwrite GR");
                DlisTable first = new DlisTable { Name = TableName };
                first.AddColumn("C1", new float[] { 1f, 2f });
                first.AddColumn("C2", new float[] { 3f, 4f });
                check(op.WriteTable(first).IsSuccess, "首次写入参数表 / First table write");
                DlisTable second = new DlisTable { Name = TableName };
                second.AddColumn("C1", new float[] { 5f, 6f, 7f });
                second.AddColumn("C2", new float[] { 8f, 9f, 10f });
                second.AddColumn("C3", new float[] { 11f, 12f, 13f });
                check(op.WriteTable(second).IsSuccess, "同名覆盖写入参数表 / Overwrite table");
                op.CloseFile();
            }
            using (DLISOperator op = new DLISOperator())
            {
                check(op.OpenFile(overwritePath, Password).IsSuccess, "打开覆盖测试文件 / Open overwrite file");
                check(Same(op.ReadCurveValue(CurveName), new float[] { 9f, 8f, 7f, 6f }),
                    "同名曲线覆盖生效 / Overwritten curve values");
                ITable? t = op.ReadTable(TableName);
                check(t != null && t.ColumnNames.Count == 3, "同名参数表覆盖生效 / Overwritten table columns, actual " + t?.ColumnNames.Count);
                check(t != null && Same(t.Columns[2], new float[] { 11f, 12f, 13f }), "覆盖后新列值正确 / Overwritten new column values");
                op.CloseFile();
            }
        }

        #endregion

        #region 辅助 / Helpers

        /// <summary>计算文件 MD5（只读）/ Computes a file MD5 hash (read-only)</summary>
        private static string FileHash(string path)
        {
            using (MD5 md5 = MD5.Create())
            using (FileStream fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read))
            {
                byte[] hash = md5.ComputeHash(fs);
                return BitConverter.ToString(hash).Replace("-", string.Empty);
            }
        }

        /// <summary>浮点近似比较 / Approximate float comparison</summary>
        private static bool Nearly(float a, float b)
        {
            return Math.Abs(a - b) < 1e-3f;
        }

        /// <summary>数组逐点近似比较 / Element-wise approximate comparison of two arrays</summary>
        private static bool Same(float[]? actual, float[] expected)
        {
            if (actual == null || actual.Length != expected.Length) return false;
            for (int i = 0; i < expected.Length; i++)
                if (!Nearly(actual[i], expected[i])) return false;
            return true;
        }

        #endregion
    }
}
