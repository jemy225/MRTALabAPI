using Microsoft.Win32;
using Mrta.BaseIO.Base;
using Mrta.BaseIO.Log.Format_LAS;
using OxyPlot;
using System.Globalization;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using Mrta.NMRStudio.PlotTests;

namespace Mrta.NMRStudio.DataTests
{
    /// <summary>
    /// MRT&A Lab 磁共振技术与应用实验室
    /// LAS 2.0 读写器全功能可视化测试：文件读写、曲线查询、绘图、写入演示与契约自检。
    /// Visual full-feature test window for the LAS 2.0 reader/writer: file I/O, curve queries,
    /// depth-value plotting, write demos and contract self-checks.
    /// </summary>
    public partial class Las20OperatorTestWindow : Window
    {
        private const string SampleFolder = @"F:\AIWorkspace\临时文件存储\LAS测试样例数据\2.0";

        private static readonly OxyColor[] Palette =
        {
            OxyColors.SteelBlue, OxyColors.Red, OxyColors.Green, OxyColors.Orange,
            OxyColors.Purple, OxyColors.Teal, OxyColors.Brown, OxyColors.Magenta
        };

        private Las20Operator _Operator = new Las20Operator();
        private List<string> _CurveNames = new List<string>();
        private bool _FileOpened;

        /// <summary>曲线列表行 / One row in the curve list.</summary>
        internal sealed class CurveRow
        {
            public string Name { get; set; } = string.Empty;
            public string Unit { get; set; } = string.Empty;
            public string Description { get; set; } = string.Empty;
            public int Count { get; set; }
            public string First { get; set; } = string.Empty;
            public string Last { get; set; } = string.Empty;
            public int NullCount { get; set; }
        }

        public Las20OperatorTestWindow()
        {
            InitializeComponent();
            Log("就绪：选择 2.0 样例文件并点击“打开文件”。");
        }

        #region 通用辅助 / Shared helpers

        private string Password => PasswordBox.Text?.Trim() ?? string.Empty;

        private void Log(string message)
        {
            LogList.Items.Add(DateTime.Now.ToString("HH:mm:ss", CultureInfo.InvariantCulture) + "  " + message);
            LogList.ScrollIntoView(LogList.Items[LogList.Items.Count - 1]);
        }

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

        private void LogResult(string title, LoggingDataOperationResult result)
        {
            Log(title + "：" + (result.IsSuccess ? "成功" : "失败 - " + result.ErrorMessage));
        }

        private static string Format(float value)
        {
            return value.ToString("0.0000", CultureInfo.InvariantCulture);
        }

        private string? AskSavePath(string defaultName)
        {
            SaveFileDialog dialog = new SaveFileDialog
            {
                Filter = "LAS 2.0 文件|*.las|所有文件|*.*",
                FileName = defaultName,
                InitialDirectory = SampleFolder
            };
            return dialog.ShowDialog() == true ? dialog.FileName : null;
        }

        private string SelectedCurveName()
        {
            if (CurveCombo.SelectedItem is string selected && !string.IsNullOrWhiteSpace(selected))
            {
                return selected;
            }
            return CurveCombo.Text?.Trim() ?? string.Empty;
        }

        #endregion

        #region 文件操作 / File operations

        private void BrowseInput_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog
            {
                Filter = "LAS 文件|*.las;*.LAS|所有文件|*.*",
                FileName = InputPathBox.Text
            };
            if (dialog.ShowDialog() == true)
            {
                InputPathBox.Text = dialog.FileName;
                Open_Click(sender, e); // 选择后直接打开 / Open immediately after selection
            }
        }

        private void Open_Click(object sender, RoutedEventArgs e)
        {
            Run("OpenFile", () =>
            {
                string path = InputPathBox.Text?.Trim() ?? string.Empty;
                if (!File.Exists(path))
                {
                    Log("OpenFile：文件不存在 " + path);
                    return;
                }
                if (_FileOpened || !string.IsNullOrEmpty(_Operator.GetFileName()))
                {
                    _Operator.Dispose();
                }
                _Operator = new Las20Operator();
                LoggingDataOperationResult result = _Operator.OpenFile(path, Password);
                LogResult("OpenFile", result);
                if (result.IsFailure) return;

                _FileOpened = true;
                LoadCurves();
                Log("打开成功：" + path);
            });
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            Run("CloseFile", () =>
            {
                _Operator.Dispose();
                _FileOpened = false;
                CurveGrid.ItemsSource = null;
                CurveCombo.ItemsSource = null;
                PlotCurveList.ItemsSource = null;
                LasPlot.Model = null;
                InfoBox.Clear();
                ValueBox.Clear();
                Log("已关闭；读取状态已清空。");
            });
        }

        private void BtnConvertToMrta_Click(object sender, RoutedEventArgs e)
        {
            string source = InputPathBox.Text?.Trim() ?? string.Empty;
            if (!_FileOpened || !File.Exists(source))
            {
                Log("请先打开 LAS 文件 / Open a LAS file first");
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
            Log(result.Success
                ? "转换完成 / MRTA written: " + result.WrittenCurves + " 条曲线"
                : "转换失败 / Conversion failed: " + result.Message);
        }

        /// <summary>把当前窗口已打开的 LAS 数据转换为 MRTA；供自动化冒烟测试调用。</summary>
        internal ConversionResult ConvertToMrtaForTest(string targetPath, bool verify)
        {
            string source = InputPathBox.Text?.Trim() ?? string.Empty;
            if (!_FileOpened)
                return new ConversionResult { Message = "未打开 LAS 文件 / No LAS file is open" };
            return FormatConversionEngine.ConvertToMrta(_Operator, "LAS", source, targetPath, verify, Log);
        }

        #endregion

        #region 读取方法 / Read methods

        private void LoadCurves()
        {
            if (!_FileOpened)
            {
                Log("请先打开 LAS 文件。");
                return;
            }

            _CurveNames = _Operator.GetCurveNames();
            List<CurveRow> rows = new List<CurveRow>();
            foreach (string name in _CurveNames)
            {
                ICurve? curve = _Operator.ReadCurve(name);
                float[]? values = _Operator.ReadCurveValue(name);
                CurveRow row = new CurveRow
                {
                    Name = name,
                    Unit = curve?.Unit ?? string.Empty,
                    Description = _Operator.GetCurveDes(name),
                    Count = values?.Length ?? 0,
                    First = values != null && values.Length > 0 ? Format(values[0]) : string.Empty,
                    Last = values != null && values.Length > 0 ? Format(values[^1]) : string.Empty,
                    NullCount = values?.Count(v => v <= -999f) ?? 0
                };
                rows.Add(row);
            }

            CurveGrid.ItemsSource = rows;
            CurveCombo.ItemsSource = _CurveNames.ToList();
            PlotCurveList.ItemsSource = _CurveNames.ToList();
            if (_CurveNames.Count > 0)
            {
                CurveCombo.SelectedIndex = 0;
            }
            InfoBox.Text = BuildInfoText();
            Log("已加载曲线 " + _CurveNames.Count + " 条。");
        }

        private string BuildInfoText()
        {
            StringBuilder sb = new StringBuilder();
            string path = InputPathBox.Text?.Trim() ?? string.Empty;
            sb.AppendLine("=== 文件头原始文本（到 ~A 前，用于核对 VERS/WRAP/DLM/~W/~C）===");
            if (File.Exists(path))
            {
                foreach (string line in File.ReadAllLines(path, Encoding.UTF8))
                {
                    if (line.TrimStart().StartsWith("~A", StringComparison.OrdinalIgnoreCase)) break;
                    sb.AppendLine(line);
                }
            }
            sb.AppendLine();
            sb.AppendLine("=== API 解析汇总 ===");
            sb.AppendLine("GetFileName      : " + _Operator.GetFileName());
            sb.AppendLine("GetCurveNames    : " + string.Join(", ", _CurveNames));
            for (int i = 0; i < _CurveNames.Count; i++)
            {
                sb.AppendLine("GetCurveDes(" + i + ") : " + _Operator.GetCurveDes(i));
            }
            return sb.ToString();
        }

        private void RefreshCurves_Click(object sender, RoutedEventArgs e) => Run("刷新列表", LoadCurves);

        private void CurveGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (CurveGrid.SelectedItem is CurveRow row)
            {
                CurveCombo.SelectedItem = row.Name;
                ShowValues(row.Name);
            }
        }

        private void ShowValues(string name)
        {
            float[]? values = _Operator.ReadCurveValue(name);
            if (values == null)
            {
                ValueBox.Text = "未找到曲线：" + name;
                return;
            }
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("曲线 " + name + "，共 " + values.Length + " 点；空值(≤-999) " + values.Count(v => v <= -999f) + " 点");
            int limit = Math.Min(80, values.Length);
            for (int i = 0; i < limit; i++)
            {
                sb.Append(i.ToString(CultureInfo.InvariantCulture).PadLeft(5) + " : " + Format(values[i]));
                if (i % 4 == 3) sb.AppendLine();
                else sb.Append("   ");
            }
            if (values.Length > limit) sb.AppendLine("... 仅显示前 " + limit + " 点");
            ValueBox.Text = sb.ToString();
        }

        private void ReadCurve_Click(object sender, RoutedEventArgs e)
        {
            Run("ReadCurve", () =>
            {
                string name = SelectedCurveName();
                ICurve? curve = _Operator.ReadCurve(name);
                if (curve == null)
                {
                    Log("ReadCurve(" + name + ")：null（未打开或曲线不存在）");
                    return;
                }
                LasCurve? las = curve as LasCurve;
                Log("ReadCurve(" + name + ")：Name=" + curve.Name + " Unit=" + curve.Unit
                    + " Desc=" + (las?.Description ?? string.Empty) + " ApiCode=" + (las?.ApiCode ?? string.Empty)
                    + " No=" + (las?.No.ToString(CultureInfo.InvariantCulture) ?? "-")
                    + " Top=" + Format(curve.TopDepth) + " Bottom=" + Format(curve.BottomDepth)
                    + " Step=" + Format(curve.DepthSpacing) + " Count=" + curve.DepthSampleCount);
            });
        }

        private void ReadCurveValue_Click(object sender, RoutedEventArgs e)
        {
            Run("ReadCurveValue", () =>
            {
                string name = SelectedCurveName();
                float[]? values = _Operator.ReadCurveValue(name);
                if (values == null)
                {
                    Log("ReadCurveValue(" + name + ")：null（未打开或曲线不存在）");
                    return;
                }
                Log("ReadCurveValue(" + name + ")：点数=" + values.Length
                    + " 首值=" + (values.Length > 0 ? Format(values[0]) : "-")
                    + " 末值=" + (values.Length > 0 ? Format(values[^1]) : "-")
                    + " 空值=" + values.Count(v => v <= -999f));
                ShowValues(name);
            });
        }

        private void CurveDes_Click(object sender, RoutedEventArgs e)
        {
            Run("GetCurveDes", () =>
            {
                string name = SelectedCurveName();
                int index = _CurveNames.FindIndex(n => string.Equals(n, name, StringComparison.OrdinalIgnoreCase));
                Log("GetCurveDes(\"" + name + "\")=\"" + _Operator.GetCurveDes(name)
                    + "\"; GetCurveDes(" + index + ")=\"" + _Operator.GetCurveDes(index) + "\"");
            });
        }

        private void CurveNames_Click(object sender, RoutedEventArgs e)
        {
            Run("GetCurveNames", () =>
            {
                List<string> names = _Operator.GetCurveNames();
                Log("GetCurveNames：共 " + names.Count + " 条 - " + string.Join(", ", names));
            });
        }

        private void CurvesInfo_Click(object sender, RoutedEventArgs e)
        {
            Run("GetAllCurvesInfo", () =>
            {
                Dictionary<string, LoggingDataType> info = _Operator.GetAllCurvesInfo();
                Log("GetAllCurvesInfo：共 " + info.Count + " 条 - "
                    + string.Join(", ", info.Select(p => p.Key + "=" + p.Value)));
            });
        }

        private void FileName_Click(object sender, RoutedEventArgs e)
        {
            Run("GetFileName", () => Log("GetFileName=\"" + _Operator.GetFileName() + "\""));
        }

        #endregion

        #region 写入方法 / Write methods

        private void SaveAs_Click(object sender, RoutedEventArgs e)
        {
            Run("另存为", () =>
            {
                if (!_FileOpened || _CurveNames.Count == 0)
                {
                    Log("另存为：请先打开含曲线的 LAS 文件。");
                    return;
                }
                string? outPath = AskSavePath("las20_saved.las");
                if (string.IsNullOrWhiteSpace(outPath)) return;

                LoggingDataOperationResult created = _Operator.CreateFile(outPath, Password);
                if (created.IsFailure)
                {
                    LogResult("另存为-CreateFile", created);
                    return;
                }

                string depthName = _CurveNames.FirstOrDefault(n =>
                    string.Equals(n, "DEPT", StringComparison.OrdinalIgnoreCase)
                    || string.Equals(n, "DEPTH", StringComparison.OrdinalIgnoreCase)) ?? _CurveNames[0];
                ICurve? depthCurve = _Operator.ReadCurve(depthName);
                float top = depthCurve?.TopDepth ?? 0f;
                float bottom = depthCurve?.BottomDepth ?? 1f;
                float step = depthCurve != null && depthCurve.DepthSpacing > 0 ? depthCurve.DepthSpacing : 0.1f;

                //同一实例先开后建，写模型会继承 WRAP；井信息字段使用样例值，空值统一 -9999。
                //The same instance inherits WRAP; well fields use sample values and -9999 for nulls.
                _Operator.SetWellSection("M", top, bottom, step, -9999f,
                    Path.GetFileNameWithoutExtension(InputPathBox.Text), string.Empty, DateTime.Now,
                    0f, 0f, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty);
                foreach (string name in _CurveNames.ToList())
                {
                    float[]? values = _Operator.ReadCurveValue(name);
                    if (values == null) continue;
                    string unit = _Operator.ReadCurve(name)?.Unit ?? "NONE";
                    _Operator.AddOneCurve(name, unit, values);
                }
                _Operator.SaveLas20();
                Log("另存为完成：" + outPath + "（" + new FileInfo(outPath).Length + " 字节）");
            });
        }

        private void NewWriteValue_Click(object sender, RoutedEventArgs e)
        {
            Run("WriteCurveValue 新建", () =>
            {
                string? outPath = AskSavePath("las20_writevalue.las");
                if (string.IsNullOrWhiteSpace(outPath)) return;

                Las20Operator op = new Las20Operator();
                LogResult("WriteCurveValue-CreateFile", op.CreateFile(outPath, Password));
                float[] depth = { 100f, 100.1f, 100.2f };
                float[] gamma = { 20f, 30f, -9999f };
                LogResult("WriteCurveValue-DEPT", op.WriteCurveValue("DEPT", "M", depth, 100f, 100.2f));
                LogResult("WriteCurveValue-GR", op.WriteCurveValue("GR", "GAPI", gamma, 100f, 100.2f));
                op.CloseFile();
                Log("写出完成：" + outPath + "（" + new FileInfo(outPath).Length + " 字节）");

                LoadWrittenFile(op, outPath);
            });
        }

        private void NewWriteCurve_Click(object sender, RoutedEventArgs e)
        {
            Run("WriteCurve 新建", () =>
            {
                string? outPath = AskSavePath("las20_writecurve.las");
                if (string.IsNullOrWhiteSpace(outPath)) return;

                Las20Operator op = new Las20Operator();
                LogResult("WriteCurve-CreateFile", op.CreateFile(outPath, Password));
                BaseCurve depth = new BaseCurve
                {
                    Name = "DEPT", Unit = "M", TopDepth = 200f, BottomDepth = 200.2f,
                    DepthSpacing = 0.1f, DepthSampleCount = 3,
                    Values = new[] { 200f, 200.1f, 200.2f }, DataType = LoggingDataType.Curve
                };
                BaseCurve gamma = new BaseCurve
                {
                    Name = "GR", Unit = "GAPI", TopDepth = 200f, BottomDepth = 200.2f,
                    DepthSpacing = 0.1f, DepthSampleCount = 3,
                    Values = new[] { 45f, 55f, -9999f }, DataType = LoggingDataType.Curve
                };
                LogResult("WriteCurve-DEPT", op.WriteCurve(depth));
                LogResult("WriteCurve-GR", op.WriteCurve(gamma));
                op.CloseFile();
                Log("写出完成：" + outPath + "（" + new FileInfo(outPath).Length + " 字节）");

                LoadWrittenFile(op, outPath);
            });
        }

        private void LoadWrittenFile(Las20Operator op, string path)
        {
            if (_FileOpened || !string.IsNullOrEmpty(_Operator.GetFileName()))
            {
                _Operator.Dispose();
            }
            LoggingDataOperationResult reopened = op.OpenFile(path, Password);
            LogResult("写回读验证 OpenFile", reopened);
            if (reopened.IsFailure) return;

            _Operator = op;
            _FileOpened = true;
            InputPathBox.Text = path;
            LoadCurves();
        }

        #endregion

        #region 绘图 / Plot

        private void DrawPlot_Click(object sender, RoutedEventArgs e)
        {
            Run("绘制曲线", () =>
            {
                List<string> selected = PlotCurveList.SelectedItems.Cast<string>().ToList();
                if (selected.Count == 0) selected = _CurveNames.ToList();
                if (!_FileOpened || selected.Count == 0)
                {
                    Log("绘图：没有可绘制的曲线。");
                    return;
                }

                List<CurveChart.Series> series = new List<CurveChart.Series>();
                int color = 0;
                foreach (string name in selected)
                {
                    ICurve? curve = _Operator.ReadCurve(name);
                    if (curve?.Values == null || curve.Values.Length == 0) continue;
                    int count = curve.Values.Length;
                    float[] xs = new float[count];
                    float[] ys = new float[count];
                    float top = curve.TopDepth;
                    float step = Math.Abs(curve.DepthSpacing) > 0.000001f ? curve.DepthSpacing : 0.1f;
                    for (int i = 0; i < count; i++)
                    {
                        xs[i] = curve.Values[i] <= -999f ? -9001f : curve.Values[i];
                        ys[i] = top + i * step;
                    }
                    series.Add(new CurveChart.Series
                    {
                        Name = name,
                        X = xs,
                        Y = ys,
                        Color = Palette[color++ % Palette.Length]
                    });
                }
                new CurveChart(LasPlot).Draw(series, ShowMarkers.IsChecked == true);
                Log("已绘制 " + series.Count + " 条曲线（X=数值，Y=深度）。");
            });
        }

        #endregion

        #region 契约自检 / Contract self-check

        private void SelfCheck_Click(object sender, RoutedEventArgs e)
        {
            Run("契约自检", () =>
            {
                Log("--- 契约自检开始 ---");
                Las20Operator check = new Las20Operator();

                CheckResult("错误密钥 OpenFile", check.OpenFile(InputPathBox.Text, "wrong-password"));
                CheckResult("不存在文件 OpenFile", check.OpenFile(Path.Combine(SampleFolder, "__missing__.las"), Password));
                CheckResult("流打开 OpenFile(Stream)", check.OpenFile(Stream.Null, Password));
                CheckResult("流创建 CreateFile(Stream)", check.CreateFile(Stream.Null, Password));
                CheckResult("未打开 WriteCurveValue", check.WriteCurveValue("X", "", new[] { 1f }, 0f, 1f));
                CheckResult("未打开 WriteCurve", check.WriteCurve(new BaseCurve { Name = "X" }));
                Log("未打开 ReadCurveValue(\"X\") = " + (check.ReadCurveValue("X") == null ? "null（预期）" : "非 null（异常）"));
                Log("未打开 ReadCurve(\"X\") = " + (check.ReadCurve("X") == null ? "null（预期）" : "非 null（异常）"));
                Log("未打开 GetCurveNames 条数 = " + check.GetCurveNames().Count + "（预期 0）");
                check.Dispose();

                string path = InputPathBox.Text?.Trim() ?? string.Empty;
                if (File.Exists(path))
                {
                    Las20Operator opened = new Las20Operator();
                    CheckResult("自检打开文件", opened.OpenFile(path, Password));
                    CheckResult("重复打开 OpenFile", opened.OpenFile(path, Password));
                    Log("越界 GetCurveDes(9999)=\"" + opened.GetCurveDes(9999) + "\"（预期空串）");
                    Log("未知曲线 GetCurveDes(\"__none__\")=\"" + opened.GetCurveDes("__none__") + "\"（预期空串）");
                    List<BaseCurve> openedFrames = opened.GetAllCurvesNullValuesList();
                    Log("打开文件 GetAllCurvesNullValuesList 条数 = " + openedFrames.Count
                        + "，DepthUnit = " + (openedFrames.Count > 0 ? openedFrames[0].DepthUnit : "m")
                        + "（深度统一为米 / depths normalized to metres）");
                    opened.Dispose();
                }

                ExpectNotImplemented("ReadStream", () => check.ReadStream("X"));
                ExpectNotImplemented("WriteStream", () => check.WriteStream("X", "Y"));
                ExpectNotImplemented("GetStreamNameList", () => check.GetStreamNameList());
                // 2026-12-05 起 LAS 支持框架曲线查询；未打开文件时按契约返回空集合。
                // LAS now supports framework queries; an unopened file returns empty collections per contract.
                Dictionary<string, BaseCurve> frameworks = check.GetAllCurvesNullValuesDictionary();
                List<BaseCurve> frameworkList = check.GetAllCurvesNullValuesList();
                Log("未打开 GetAllCurvesNullValuesDictionary 条数 = " + frameworks.Count + "（预期 0）");
                Log("未打开 GetAllCurvesNullValuesList 条数 = " + frameworkList.Count + "（预期 0）");
                ExpectNotImplemented("ReadWave", () => check.ReadWave("X"));
                ExpectNotImplemented("ReadWaveValue", () => check.ReadWaveValue("X"));
                ExpectNotImplemented("WriteWave", () => check.WriteWave(new BaseCurve()));
                ExpectNotImplemented("WriteWaveValue", () => check.WriteWaveValue("X", "", new[] { 1f }, 1, 0f, 1f));
                ExpectNotImplemented("ReadArray", () => check.ReadArray("X"));
                ExpectNotImplemented("ReadArrayValue", () => check.ReadArrayValue("X"));
                ExpectNotImplemented("WriteArray", () => check.WriteArray(new BaseCurve()));
                ExpectNotImplemented("WriteArrayValue", () => check.WriteArrayValue("X", "", new[] { 1f }, 1, 1, 0f, 1f));
                ExpectNotImplemented("ReadTable", () => check.ReadTable("X"));
                ExpectNotImplemented("WriteTable", () => check.WriteTable(null!));
                ExpectNotImplemented("GetOtherInformation", () => check.GetOtherInformation());
                Log("--- 契约自检结束 ---");
            });
        }

        private void CheckResult(string title, LoggingDataOperationResult result)
        {
            Log(title + "：" + (result.IsFailure ? "按预期失败 - " + result.ErrorMessage : "成功（请确认是否符合预期）"));
        }

        private void ExpectNotImplemented(string title, Action action)
        {
            try
            {
                action();
                Log(title + "：未抛异常（异常）");
            }
            catch (NotImplementedException ex)
            {
                Log(title + "：按预期抛出 NotImplementedException - " + ex.Message);
            }
            catch (Exception ex)
            {
                Log(title + "：异常类型错误 " + ex.GetType().Name + " - " + ex.Message);
            }
        }

        private void ClearLog_Click(object sender, RoutedEventArgs e) => LogList.Items.Clear();

        #endregion
    }
}
