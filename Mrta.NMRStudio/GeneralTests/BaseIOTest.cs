using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Mrta.BaseIO.Base;

namespace Mrta.NMRStudio.GeneralTests
{
    /// <summary>
    /// MRT&A Lab 磁共振技术与应用实验室
    /// BaseIO 功能测试实例：覆盖数据模型、一致性校验、属性通知、格式枚举、二进制工具与操作结果类型。
    /// BaseIO feature test sample: covers data models, consistency validation, property notification,
    /// format enums, binary utilities and the operation result type.
    /// </summary>
    /// <remarks>
    /// 2026-12-03 新增，作为 Mrta.NMRStudio 中测试 BaseIO 现有功能的示例。
    /// Added on 2026-12-03 as a sample for testing the current BaseIO features in Mrta.NMRStudio.
    /// 说明 / Notes:
    /// 1. ITable 与 ILoggingDataBaseOperator 目前只有接口契约、没有实现类，因此只做编译期引用检查，不做运行时读写测试。
    ///    ITable and ILoggingDataBaseOperator are interface-only contracts without implementations,
    ///    so they are referenced at compile time but not exercised at runtime.
    /// 2. ParseDateTime（MMDDYYYY）与 FormatDateTime（DDMMYYYY）布局不互逆，属已知问题，测试中单独标注。
    ///    ParseDateTime (MMDDYYYY) and FormatDateTime (DDMMYYYY) are not mutually inverse; this is a known issue and is noted separately.
    /// </remarks>
    internal static class BaseIOTest
    {
        /// <summary>
        /// 运行全部测试项，返回可直接显示的文本报告。
        /// Runs all test cases and returns a displayable text report.
        /// </summary>
        /// <returns>逐项结果与汇总 / Per-case results and a summary</returns>
        public static string RunAll()
        {
            List<string> report = new List<string>();
            int passed = 0;
            int failed = 0;

            report.Add("BaseIO 功能测试 / BaseIO feature tests");
            report.Add("时间 / Time: " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
            report.Add(new string('-', 60));

            void Run(string name, Action test)
            {
                try
                {
                    test();
                    report.Add("[通过 / PASS] " + name);
                    passed++;
                }
                catch (Exception ex)
                {
                    report.Add("[失败 / FAIL] " + name + "：" + ex.Message);
                    failed++;
                }
            }

            void Check(bool condition, string message)
            {
                if (!condition)
                {
                    throw new InvalidOperationException(message);
                }
            }

            // 1. 一维曲线
            Run("一维曲线构造与一致性校验 / Curve construction and validation", () =>
            {
                BaseCurve curve = new BaseCurve("GR", "API", 1000f, 1002f, 1f, 3, 1,
                    new float[] { 1f, 2f, 3f }, LoggingDataType.Curve);
                Check(curve.Name == "GR" && curve.DataType == LoggingDataType.Curve,
                    "元数据不正确 / Metadata mismatch");
                Check(curve.ValidateConsistency().IsValid,
                    "合法曲线应通过校验 / A valid curve should pass validation");
            });

            // 2. 校验能捕获错误
            Run("一致性校验捕获长度错误 / Validation detects a wrong Values length", () =>
            {
                BaseCurve bad = new BaseCurve("GR", "API", 1000f, 1002f, 1f, 3, 1,
                    new float[] { 1f, 2f }, LoggingDataType.Curve);
                CurveConsistencyResult result = bad.ValidateConsistency();
                Check(!result.IsValid, "错误数据不应通过校验 / Invalid data should not pass");
                Check(result.Errors.Count > 0, "应包含错误信息 / Errors should be reported");
            });

            // 3. Wave 二维展平
            Run("波形曲线二维展平 / Wave flattening (depth x time)", () =>
            {
                BaseCurve wave = new BaseCurve("WAVE", "mV", 1000f, 1001f, 1f, 2, 3,
                    new float[6], LoggingDataType.Wave);
                wave.TimeBegin = 1f;
                wave.TimeSpacing = 0.5f;
                Check(wave.ValidateConsistency().IsValid,
                    "合法波形应通过校验 / A valid wave should pass");
                Check(wave.Values.LongLength == (long)wave.DepthSampleCount * wave.TimeSampleCount,
                    "Values 长度应为 DepthSampleCount x TimeSampleCount / Wrong flattened length");
            });

            // 4. Array 三维展平与索引公式
            Run("阵列曲线三维展平与索引 / Array flattening and index formula", () =>
            {
                const int depthCount = 2;
                const int probeCount = 2;
                const int timeCount = 3;
                float[] values = new float[depthCount * probeCount * timeCount];
                for (int d = 0; d < depthCount; d++)
                {
                    for (int a = 0; a < probeCount; a++)
                    {
                        for (int t = 0; t < timeCount; t++)
                        {
                            values[d * probeCount * timeCount + a * timeCount + t] = d * 100 + a * 10 + t;
                        }
                    }
                }

                BaseCurve array = new BaseCurve("ARRAY", "mV", 1000f, 1001f, 1f, depthCount, timeCount,
                    values, LoggingDataType.Array);
                array.ArrayCount = probeCount;
                array.TimeBegin = 1f;
                array.TimeSpacing = 0.5f;

                Check(array.ValidateConsistency().IsValid,
                    "合法阵列应通过校验 / A valid array should pass");
                int index = 1 * probeCount * timeCount + 1 * timeCount + 2; // depth=1, probe=1, time=2
                Check(values[index] == 112f,
                    "深度→探头→时间索引公式不符 / Flattened index formula mismatch");
            });

            // 5. 属性通知
            Run("SetField 仅在值变化时通知 / SetField raises notifications only on change", () =>
            {
                BaseCurve curve = new BaseCurve();
                int count = 0;
                curve.PropertyChanged += (sender, e) =>
                {
                    if (e.PropertyName == nameof(BaseCurve.Name))
                    {
                        count++;
                    }
                };
                curve.Name = "A";
                curve.Name = "A";
                curve.Name = "B";
                Check(count == 2,
                    $"通知次数应为 2，实际为 {count} / Expected 2 notifications, got {count}");
            });

            // 6. 格式枚举
            Run("格式与扩展名互转 / Format and extension conversion", () =>
            {
                Check(LoggingDataFormat.WIS.GetExtension() == "wis",
                    "WIS 扩展名错误 / Wrong WIS extension");
                Check(LoggingDataFormat.DLIS.GetExtension() == "dlis",
                    "DLIS 扩展名错误 / Wrong DLIS extension");
                Check(LoggingDataFormatExtensions.ParseExtension(".LAS") == LoggingDataFormat.LAS,
                    "带点号大写扩展名解析错误 / Failed to parse .LAS");
                Check(LoggingDataFormat.MRTA.GetExtension() == "mrta",
                    "MRTA 扩展名错误 / Wrong MRTA extension");
                Check(LoggingDataFormatExtensions.ParseExtension(".MRTA") == LoggingDataFormat.MRTA,
                    "带点号大写 MRTA 扩展名解析错误 / Failed to parse .MRTA");
                Check(LoggingDataFormatExtensions.ParseExtension("unknown") == LoggingDataFormat.None,
                    "未知扩展名应返回 None / Unknown extension should map to None");
                Check(LoggingDataFormat.None.GetExtension() == string.Empty,
                    "None 应返回空扩展名 / None should return an empty extension");
            });

            // 7. 字节序
            Run("ReverseBytes 不修改输入数组 / ReverseBytes leaves the input untouched", () =>
            {
                BinaryOperator op = new BinaryOperator();
                byte[] input = { 1, 2, 3, 4 };
                byte[] reversed = op.ReverseBytes(input);
                Check(input[0] == 1 && input[3] == 4,
                    "输入数组被修改 / Input array was modified");
                Check(reversed[0] == 4 && reversed[1] == 3 && reversed[2] == 2 && reversed[3] == 1,
                    "4 字节反转结果错误 / Wrong 4-byte reversal");
                byte[] two = op.ReverseBytes(new byte[] { 1, 2 });
                Check(two[0] == 2 && two[1] == 1,
                    "2 字节反转结果错误 / Wrong 2-byte reversal");
            });

            // 8. 数值编码往返
            Run("数值编码与解析往返 / Numeric encode and parse round-trip", () =>
            {
                BinaryOperator op = new BinaryOperator();
                byte[] bytes = op.GetBytesFromValue(123456789, false);
                object value = op.ReadDataFromBytes(bytes, "int", false);
                Check(value is int i && i == 123456789,
                    "int 往返失败 / int round-trip failed");

                byte[] swapped = op.GetBytesFromValue(123456789, true);
                object restored = op.ReadDataFromBytes(swapped, "int", true);
                Check(restored is int j && j == 123456789,
                    "交换字节序后往返失败 / Round-trip with byte swapping failed");

                byte[] floats = op.GetBytesFromValue(1.25f, false);
                object single = op.ReadDataFromBytes(floats, "float", false);
                Check(single is float f && Math.Abs(f - 1.25f) < 1e-6,
                    "float 往返失败 / float round-trip failed");
            });

            // 9. 文件读取 + 流保持打开
            Run("ReadBinaryData 读取文件且不关闭调用方流 / ReadBinaryData keeps the caller stream open", () =>
            {
                BinaryOperator op = new BinaryOperator();
                string path = Path.GetTempFileName();
                try
                {
                    byte[] bytes = op.GetBytesFromValue(42, false);
                    File.WriteAllBytes(path, bytes);
                    object[] fromPath = op.ReadBinaryData(path, 0, bytes.Length, "int", 4, false);
                    Check(fromPath.Length == 1 && fromPath[0] is int k && k == 42,
                        "文件路径重载读取结果错误 / Wrong result from the file-path overload");

                    using FileStream fs = File.OpenRead(path);
                    object[] fromStream = op.ReadBinaryData(fs, 0, bytes.Length, "int", 4, false);
                    Check(fromStream.Length == 1 && fromStream[0] is int m && m == 42,
                        "流重载读取结果错误 / Wrong result from the stream overload");
                    Check(fs.CanRead,
                        "调用方流被关闭 / The caller stream was closed");
                }
                finally
                {
                    if (File.Exists(path))
                    {
                        File.Delete(path);
                    }
                }
            });

            // 10. 日期转换（含已知问题说明）
            Run("日期解析与字节编码 / Date parsing and byte encoding", () =>
            {
                BinaryOperator op = new BinaryOperator();
                DateTime parsed = op.ParseDateTime("12102010");
                Check(parsed.Year == 2010 && parsed.Month == 12 && parsed.Day == 10,
                    "MMDDYYYY 解析错误 / MMDDYYYY parsing failed");
                DateTime shortInput = op.ParseDateTime("1210");
                Check(shortInput == default,
                    "短字符串应返回默认日期 / A short string should return the default date");

                byte[] encoded = op.FormatDateTime(new DateTime(2010, 12, 10));
                string text = Encoding.ASCII.GetString(encoded);
                Check(text == "10122010",
                    "字节布局应为 DDMMYYYY / Byte layout should be DDMMYYYY");
                report.Add("       [已知问题 / Known issue] ParseDateTime 按 MMDDYYYY、FormatDateTime 按 DDMMYYYY，两者不互逆。");
                report.Add("       ParseDateTime uses MMDDYYYY while FormatDateTime writes DDMMYYYY; they are not inverse.");
            });

            // 11. 操作结果
            Run("LoggingDataOperationResult 成功与失败 / Operation result success and failure", () =>
            {
                LoggingDataOperationResult ok = new LoggingDataOperationResult(true);
                LoggingDataOperationResult fail = new LoggingDataOperationResult(false, "写入失败 / write failed");
                Check(ok.IsSuccess && !ok.IsFailure && ok.ErrorMessage == null,
                    "成功结果不正确 / Wrong success result");
                Check(fail.IsFailure && fail.ErrorMessage == "写入失败 / write failed",
                    "失败结果不正确 / Wrong failure result");
            });

            // 12. 接口契约（编译期引用）
            Run("接口契约可引用（无运行时实现）/ Interface contracts are referenceable (no runtime implementation)", () =>
            {
                Check(typeof(ICurve).IsInterface,
                    "ICurve 应为接口 / ICurve should be an interface");
                Check(typeof(IWave).IsInterface && typeof(IArray).IsInterface,
                    "IWave/IArray 应为接口 / IWave/IArray should be interfaces");
                Check(typeof(ITable).IsInterface,
                    "ITable 应为接口 / ITable should be an interface");
                Check(typeof(ILoggingDataBaseOperator).IsInterface,
                    "ILoggingDataBaseOperator 应为接口 / ILoggingDataBaseOperator should be an interface");
            });

            report.Add(new string('-', 60));
            report.Add($"汇总 / Summary：通过 {passed}，失败 {failed}，共 {passed + failed} / passed {passed}, failed {failed}, total {passed + failed}");
            return string.Join(Environment.NewLine, report);
        }
    }
}
