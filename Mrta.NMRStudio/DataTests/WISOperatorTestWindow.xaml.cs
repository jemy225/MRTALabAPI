using Microsoft.Win32;
using Mrta.BaseIO.Base;
using Mrta.BaseIO.Log.Format_WIS;
using OxyPlot;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using Mrta.NMRStudio.PlotTests;

namespace Mrta.NMRStudio.DataTests
{
    /// <summary>
    /// MRT&A Lab 磁共振技术与应用实验室
    /// WISOperator 全功能可视化测试窗口：文件头、曲线信息、曲线/波值、Flow、Array/Table 与底层方法。
    /// Visual test window for WISOperator: header, curve metadata, curve/wave values, Flow,
    /// Array/Table stubs and low-level methods.
    /// </summary>
    /// <remarks>
    /// 2026-12-03 新增。WISOperator 内部 WisHeader 未公开，文件头编辑通过反射绑定真实 WisHeader 实例，
    /// 界面修改直接落到该实例，并借助其 INotifyPropertyChanged 通知实现界面双向同步。
    /// Added on 2026-12-03. The internal WisHeader is bound by reflection so UI edits affect the same
    /// instance and its INotifyPropertyChanged notifications drive UI synchronization.
    /// </remarks>
    public partial class WISOperatorTestWindow : Window
    {
        private readonly WISOperator _operator = new WISOperator();
        private readonly WISOperatorTestViewModel _viewModel = new WISOperatorTestViewModel();
        private readonly CurveChart _chart;

        private float[]? _currentValues;
        private WisCurve? _currentWisCurve;
        private int _currentTimeSampleCount = 1;

        // 二维/阵列矩阵预览上下文：matrixValues 为可编辑的展平副本，matrixTable 与 DataGrid 双向绑定。
        // 2-D/array matrix preview context: matrixValues is the editable flattened copy, matrixTable binds to the grid.
        private enum MatrixKind { None, Curve, Wave, Array }
        private sealed class MatrixContext
        {
            public MatrixKind Kind = MatrixKind.None;
            public float[] Values = Array.Empty<float>();
            public int DepthCount;
            public int SliceCount;
            public int ArrayCount = 1;
            public int TimeCount = 1;
            public float TopDepth;
            public float DepthSpacing = 1f;
            public readonly DataTable Table = new DataTable();
        }
        private readonly MatrixContext _matrix = new MatrixContext();
        private readonly MatrixContext _arrayMatrix = new MatrixContext();
        private readonly CurveChart _arrayHeatChart;
        private readonly CurveChart _arrayWaveChart;

        /// <summary>创建窗口并初始化 ViewModel、文件头绑定与绘图对象 / Creates the window and initializes bindings.</summary>
        public WISOperatorTestWindow()
        {
            InitializeComponent();
            DataContext = _viewModel;
            _chart = new CurveChart(CurvePlot);
            _arrayHeatChart = new CurveChart(ArrayPlot);
            _arrayWaveChart = new CurveChart(ArrayWaveformPlot);

            // NuGet 包经 .NET Reactor 混淆后私有字段 wisHead 会改名为随机串，
            // 因此按字段类型定位 WisHeader，兼容混淆包与本地未混淆项目。
            FieldInfo headerField = typeof(WISOperator)
                .GetFields(BindingFlags.NonPublic | BindingFlags.Instance)
                .First(f => f.FieldType == typeof(WisHeader));
            object header = headerField.GetValue(_operator)!;
            WisHeaderBinding headerBinding = new WisHeaderBinding(header);
            headerBinding.PropertyChanged += OnHeaderPropertyChanged;
            _viewModel.SetHeader(headerBinding);

            _viewModel.AddLog("WISOperator 测试窗口已初始化 / Test window initialized");
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            UpdateCurvePropertySummary();
            UpdateCurveValueSummary();
        }

        private void Window_Closing(object? sender, CancelEventArgs e)
        {
            if (_viewModel.Header != null)
            {
                _viewModel.Header.PropertyChanged -= OnHeaderPropertyChanged;
                _viewModel.Header.Dispose();
            }
            _operator.Dispose();
        }

        #region 通用辅助 / General helpers

        private bool HasOpenFile()
        {
            return !string.IsNullOrEmpty(_operator.GetFileName());
        }

        private string GetPassword()
        {
            return PasswordTextBox.Text ?? string.Empty;
        }

        private void Run(string action, Action body)
        {
            try
            {
                body();
            }
            catch (Exception ex)
            {
                SetStatus(action + " 异常 / Exception: " + ex.Message);
            }
        }

        private void SetStatus(string text)
        {
            _viewModel.StatusText = text;
            _viewModel.AddLog(text);
        }

        private void Report(string action, LoggingDataOperationResult result)
        {
            SetStatus(result.IsSuccess
                ? action + " 成功 / Succeeded"
                : action + " 失败 / Failed: " + result.ErrorMessage);
        }

        private void ReportCount(string action, int count)
        {
            SetStatus(count > 0
                ? action + " 成功 / Succeeded，返回 " + count
                : action + " 失败 / Failed，返回 0");
        }

        private static string GetPropertyValueText(object? target, string? name)
        {
            if (target == null || string.IsNullOrEmpty(name)) return "(null)";
            PropertyInfo? property = target.GetType().GetProperty(name);
            if (property == null) return "(unknown)";
            object? value = property.GetValue(target);
            return value switch
            {
                null => "(null)",
                Array array => array.GetType().GetElementType()?.Name + "[" + array.Length + "]",
                _ => Convert.ToString(value, CultureInfo.InvariantCulture) ?? "(null)"
            };
        }

        private void OnHeaderPropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            _viewModel.NotificationCount++;
            _viewModel.AddLog("Header." + e.PropertyName + " = " + GetPropertyValueText(sender, e.PropertyName));
        }

        private void OnSelectedCurvePropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            _viewModel.NotificationCount++;
            _viewModel.AddLog("Curve." + e.PropertyName + " = " + GetPropertyValueText(sender, e.PropertyName));
            UpdateCurvePropertySummary();
            if (e.PropertyName == nameof(BaseCurve.TimeSampleCount))
            {
                _currentTimeSampleCount = Math.Max(1, _viewModel.SelectedCurve?.TimeSampleCount ?? 1);
                RefreshValueRows();
            }
        }

        private static float[] ParseFloatArray(string? text)
        {
            if (string.IsNullOrWhiteSpace(text)) return Array.Empty<float>();
            string[] parts = text.Split(new[] { ',', ';', ' ', '\r', '\n', '\t' }, StringSplitOptions.RemoveEmptyEntries);
            List<float> values = new List<float>();
            foreach (string part in parts)
            {
                if (float.TryParse(part, NumberStyles.Float, CultureInfo.InvariantCulture, out float value))
                {
                    values.Add(value);
                }
            }
            return values.ToArray();
        }

        private static int ParseInt(TextBox box, int fallback = 0)
        {
            return int.TryParse(box.Text, NumberStyles.Integer, CultureInfo.InvariantCulture, out int value)
                ? value
                : fallback;
        }

        private static float ParseFloat(TextBox box, float fallback = 0f)
        {
            return float.TryParse(box.Text, NumberStyles.Float, CultureInfo.InvariantCulture, out float value)
                ? value
                : fallback;
        }

        private static string ToHexPreview(byte[] bytes, int maxLength)
        {
            if (bytes == null || bytes.Length == 0) return "(空 / empty)";
            int count = Math.Min(bytes.Length, maxLength);
            string text = BitConverter.ToString(bytes, 0, count);
            return bytes.Length > count
                ? text + " ...（共 " + bytes.Length + " 字节 / bytes）"
                : text + "（共 " + bytes.Length + " 字节 / bytes）";
        }

        private bool IsWaveCurve(string name)
        {
            KeyValuePair<string, LoggingDataType> match = _operator.GetAllCurvesInfo()
                .FirstOrDefault(item => item.Key.Equals(name, StringComparison.OrdinalIgnoreCase));
            return match.Key != null && match.Value == LoggingDataType.Wave;
        }

        private static string DescribeCurve(IWave curve)
        {
            return curve.Name + " | " + curve.Unit + " | DataType=" + curve.DataType
                + " | Top=" + curve.TopDepth.ToString("F3", CultureInfo.InvariantCulture)
                + " Bottom=" + curve.BottomDepth.ToString("F3", CultureInfo.InvariantCulture)
                + " Spacing=" + curve.DepthSpacing.ToString("F3", CultureInfo.InvariantCulture)
                + " DepthCount=" + curve.DepthSampleCount
                + " TimeCount=" + curve.TimeSampleCount
                + " Values=" + (curve.Values?.Length ?? 0);
        }

        #endregion

        #region 文件操作 / File operations

        private void BtnSelectFile_Click(object sender, RoutedEventArgs e)
        {
            Run("选择文件", () =>
            {
                OpenFileDialog dialog = new OpenFileDialog
                {
                    Filter = "WIS 文件|*.wis;*.WIS|所有文件|*.*",
                    CheckFileExists = true
                };
                if (dialog.ShowDialog() == true)
                {
                    FilePathTextBox.Text = dialog.FileName;
                    BtnOpenFile_Click(sender, e); // 选择后直接打开 / Open immediately after selection
                }
            });
        }

        private void BtnOpenFile_Click(object sender, RoutedEventArgs e)
        {
            Run("打开文件", () =>
            {
                if (string.IsNullOrWhiteSpace(FilePathTextBox.Text))
                {
                    SetStatus("请先选择 WIS 文件 / Select a WIS file first");
                    return;
                }
                if (HasOpenFile())
                {
                    _operator.CloseFile();
                }
                LoggingDataOperationResult result = _operator.OpenFile(FilePathTextBox.Text, GetPassword());
                Report("OpenFile", result);
                if (result.IsSuccess)
                {
                    RefreshAllCore();
                }
            });
        }

        private void BtnCreateFile_Click(object sender, RoutedEventArgs e)
        {
            Run("新建文件", () =>
            {
                SaveFileDialog dialog = new SaveFileDialog
                {
                    Filter = "WIS 文件|*.wis|所有文件|*.*",
                    DefaultExt = ".wis",
                    OverwritePrompt = true
                };
                if (dialog.ShowDialog() != true) return;
                if (HasOpenFile())
                {
                    _operator.CloseFile();
                }
                LoggingDataOperationResult result = _operator.CreateFile(dialog.FileName, GetPassword());
                Report("CreateFile", result);
                if (result.IsSuccess)
                {
                    FilePathTextBox.Text = dialog.FileName;
                    _operator.WriteWisHeader();
                    RefreshAllCore();
                }
            });
        }

        private void BtnCloseFile_Click(object sender, RoutedEventArgs e)
        {
            Run("关闭文件", () =>
            {
                _operator.CloseFile();
                SetStatus("CloseFile 完成 / Closed");
                RefreshAllCore();
            });
        }

        private void BtnConvertToMrta_Click(object sender, RoutedEventArgs e)
        {
            string source = FilePathTextBox.Text?.Trim() ?? string.Empty;
            if (!HasOpenFile() || !File.Exists(source))
            {
                SetStatus("请先打开 WIS 文件 / Open a WIS file first");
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
            SetStatus(result.Success
                ? "转换完成 / MRTA written: " + result.WrittenCurves + " 条曲线、" + result.WrittenFlows + " 项参数"
                : "转换异常 / Conversion failed: " + result.Message);
        }

        /// <summary>把当前窗口已打开的 WIS 数据转换为 MRTA；供自动化冒烟测试调用。</summary>
        internal ConversionResult ConvertToMrtaForTest(string targetPath, bool verify)
        {
            string source = FilePathTextBox.Text?.Trim() ?? string.Empty;
            return FormatConversionEngine.ConvertToMrta(_operator, "WIS", source, targetPath, verify, SetStatus);
        }

        private void BtnRefreshAll_Click(object sender, RoutedEventArgs e)
        {
            Run("刷新全部", RefreshAllCore);
        }

        private void RefreshAllCore()
        {
            RefreshCurveInfoCore();
            RefreshFlowNamesCore();
            UpdateCurvePropertySummary();
            UpdateCurveValueSummary();
            SetStatus(HasOpenFile()
                ? "当前文件 / Current: " + _operator.GetFileName()
                : "尚未打开文件 / No file opened");
        }

        #endregion

        #region 文件头 / File header

        private void BtnRefreshHeader_Click(object sender, RoutedEventArgs e)
        {
            Run("读取文件头", () =>
            {
                if (!HasOpenFile())
                {
                    SetStatus("请先打开文件 / Open a file first");
                    return;
                }
                _operator.ReadWisHeader();
                SetStatus("ReadWisHeader 完成，界面已同步 / Header loaded and synchronized");
            });
        }

        private void BtnWriteHeader_Click(object sender, RoutedEventArgs e)
        {
            Run("写回文件头", () =>
            {
                if (!HasOpenFile())
                {
                    SetStatus("请先打开文件 / Open a file first");
                    return;
                }
                _operator.WriteWisHeader();
                SetStatus("WriteWisHeader 完成 / Header written");
            });
        }

        private void BtnNewHeader_Click(object sender, RoutedEventArgs e)
        {
            Run("初始化新文件头", () =>
            {
                _operator.SetNewWisHeader();
                SetStatus("SetNewWisHeader 完成，尚未写盘 / Header initialized in memory");
            });
        }

        private void BtnHeaderCodeChange_Click(object sender, RoutedEventArgs e)
        {
            Run("代码改文件头属性", () =>
            {
                if (_viewModel.Header == null) return;
                _viewModel.Header.MachineType = (short)(_viewModel.Header.MachineType + 1);
                _viewModel.Header.CreationTime += 1;
                SetStatus("已从代码修改 MachineType/CreationTime，观察镜像与日志 / Changed from code");
            });
        }

        #endregion

        #region 曲线信息 / Curve information

        private void BtnRefreshCurveInfo_Click(object sender, RoutedEventArgs e)
        {
            Run("刷新曲线信息", RefreshCurveInfoCore);
        }

        private void RefreshCurveInfoCore()
        {
            _viewModel.CurveInfos.Clear();
            _viewModel.CurveNames.Clear();

            List<string> names = _operator.GetCurveNames();
            Dictionary<string, LoggingDataType> types = _operator.GetAllCurvesInfo();
            Dictionary<string, BaseCurve> dictionary = _operator.GetAllCurvesNullValuesDictionary();
            List<BaseCurve> list = _operator.GetAllCurvesNullValuesList();

            foreach (string name in names)
            {
                _viewModel.CurveNames.Add(name);
            }
            foreach (BaseCurve curve in list)
            {
                if (curve is WisCurve wisCurve)
                {
                    _viewModel.CurveInfos.Add(new CurveInfoRow(wisCurve));
                }
            }

            CurveInfoSummary.Text = "GetCurveNames=" + names.Count
                + "，GetAllCurvesInfo=" + types.Count
                + "，Dictionary=" + dictionary.Count
                + "，List=" + list.Count;
            _viewModel.AddLog("曲线信息已刷新 / Curve metadata refreshed: " + list.Count);
        }

        private void CurveInfoDataGrid_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            if (CurveInfoDataGrid.SelectedItem is not CurveInfoRow row) return;
            CurveNameComboBox.Text = row.Name;
            LowNameTextBox.Text = row.Name;
        }

        private void BtnWriteCurveMeta_Click(object sender, RoutedEventArgs e)
        {
            Run("写回曲线元数据", () =>
            {
                if (CurveInfoDataGrid.SelectedItem is not CurveInfoRow row)
                {
                    SetStatus("请先选择一行曲线信息 / Select a curve row first");
                    return;
                }
                int timeSamples = Math.Max(1, row.TimeSampleCount);
                int id = _operator.SetNewOrUpdateChanObjEntry(
                    row.Name, row.Unit, row.RepCode, row.TopDepth, row.BottomDepth,
                    row.DepthSpacing, timeSamples, row.DepthSampleCount,
                    row.TimeBegin, row.TimeSpacing, CurveDepthUnitTextBox.Text);
                if (id <= 0)
                {
                    SetStatus("写回曲线元数据失败 / Failed to update channel entry");
                    return;
                }
                _operator.WriteChannelEntry(id);
                _operator.WriteWisHeader();
                SetStatus("曲线元数据已写回 / Channel metadata written, object id=" + id);
                RefreshCurveInfoCore();
            });
        }

        #endregion

        #region 曲线与波值 / Curve and wave values

        private void BtnReadCurve_Click(object sender, RoutedEventArgs e)
        {
            Run("读取曲线/波", () =>
            {
                string name = CurveNameComboBox.Text?.Trim() ?? string.Empty;
                if (string.IsNullOrEmpty(name))
                {
                    SetStatus("请输入曲线名称 / Enter a curve name");
                    return;
                }
                KeyValuePair<string, LoggingDataType> match = _operator.GetAllCurvesInfo()
                    .FirstOrDefault(item => item.Key.Equals(name, StringComparison.OrdinalIgnoreCase));
                if (match.Key != null)
                {
                    name = match.Key;
                    CurveNameComboBox.Text = name;
                }
                bool isWave = match.Key != null && match.Value == LoggingDataType.Wave;
                BaseCurve? curve = isWave
                    ? _operator.ReadWave(name) as BaseCurve
                    : _operator.ReadCurve(name) as BaseCurve;
                if (curve == null)
                {
                    SetStatus("未找到曲线 / Curve not found: " + name);
                    return;
                }
                float[] values = curve.Values ?? Array.Empty<float>();
                SetCurrentCurve(curve, values);
                SetStatus((isWave ? "ReadWave " : "ReadCurve ") + name + " 完成 / Loaded");
            });
        }

        private void BtnReadValuesOnly_Click(object sender, RoutedEventArgs e)
        {
            Run("仅读数值", () =>
            {
                string name = CurveNameComboBox.Text?.Trim() ?? string.Empty;
                if (string.IsNullOrEmpty(name))
                {
                    SetStatus("请输入曲线名称 / Enter a curve name");
                    return;
                }
                bool isWave = IsWaveCurve(name);
                BaseCurve? meta = isWave
                    ? _operator.ReadWave(name) as BaseCurve
                    : _operator.ReadCurve(name) as BaseCurve;
                if (meta == null)
                {
                    SetStatus("未找到曲线 / Curve not found: " + name);
                    return;
                }
                float[]? values = isWave ? _operator.ReadWaveValue(name) : _operator.ReadCurveValue(name);
                SetCurrentCurve(meta, values ?? Array.Empty<float>());
                SetStatus((isWave ? "ReadWaveValue " : "ReadCurveValue ") + name + " 完成 / Loaded");
            });
        }

        private void SetCurrentCurve(BaseCurve curve, float[] values)
        {
            if (_viewModel.SelectedCurve != null)
            {
                _viewModel.SelectedCurve.PropertyChanged -= OnSelectedCurvePropertyChanged;
            }
            _viewModel.SetSelectedCurve(curve);
            curve.PropertyChanged += OnSelectedCurvePropertyChanged;

            _currentWisCurve = curve as WisCurve;
            _currentValues = values.ToArray();
            _currentTimeSampleCount = Math.Max(1, curve.TimeSampleCount);
            RepCodeTextBox.Text = _currentWisCurve?.RepCode.ToString(CultureInfo.InvariantCulture) ?? "-";

            RefreshVisibleView();
            UpdateCurvePropertySummary();
            UpdateCurveValueSummary();
        }

        /// <summary>按当前显示模式刷新曲线页：一维曲线、热力图或波形叠图。</summary>
        private void RefreshVisibleView()
        {
            int mode = ViewModeComboBox?.SelectedIndex ?? 0;
            if (mode == 0)
            {
                RefreshValueRows();
                return;
            }
            RefreshMatrixView();
        }

        private void ViewModeComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ViewModeComboBox == null || ValueDataGrid == null || MatrixDataGrid == null) return;
            bool matrixMode = ViewModeComboBox.SelectedIndex > 0;
            ValueDataGrid.Visibility = matrixMode ? Visibility.Collapsed : Visibility.Visible;
            MatrixDataGrid.Visibility = matrixMode ? Visibility.Visible : Visibility.Collapsed;
            RefreshVisibleView();
            UpdateCurveValueSummary();
        }

        private void BtnApplySlice_Click(object sender, RoutedEventArgs e)
        {
            Run("应用切片", () =>
            {
                RefreshVisibleView();
                UpdateCurveValueSummary();
                SetStatus("时间片已应用 / Time slice applied");
            });
        }

        private void BtnWriteValues_Click(object sender, RoutedEventArgs e)
        {
            Run("写回数值", () =>
            {
                BaseCurve? curve = _viewModel.SelectedCurve;
                if (curve == null || _currentValues == null)
                {
                    SetStatus("请先读取曲线 / Read a curve first");
                    return;
                }
                LoggingDataOperationResult result;
                if (IsWaveCurve(curve.Name))
                {
                    result = _operator.WriteWaveValue(curve.Name, curve.Unit, _currentValues,
                        Math.Max(1, curve.TimeSampleCount), curve.TopDepth, curve.BottomDepth,
                        curve.TimeBegin, curve.TimeSpacing);
                }
                else
                {
                    result = _operator.WriteCurveValue(curve.Name, curve.Unit, _currentValues,
                        curve.TopDepth, curve.BottomDepth);
                }
                Report("写回数值 / Write values", result);
                if (result.IsSuccess)
                {
                    RefreshCurveInfoCore();
                }
            });
        }

        private void BtnWriteCurveObject_Click(object sender, RoutedEventArgs e)
        {
            Run("WriteCurve", () =>
            {
                if (_viewModel.SelectedCurve is not ICurve curve)
                {
                    SetStatus("请先读取一维曲线 / Read a curve first");
                    return;
                }
                Report("WriteCurve", _operator.WriteCurve(curve));
            });
        }

        private void BtnWriteWaveObject_Click(object sender, RoutedEventArgs e)
        {
            Run("WriteWave", () =>
            {
                if (_viewModel.SelectedCurve is not IWave wave)
                {
                    SetStatus("请先读取波形曲线 / Read a wave first");
                    return;
                }
                Report("WriteWave", _operator.WriteWave(wave));
            });
        }

        private int CurrentTimeIndex()
        {
            int timeCount = Math.Max(1, _currentTimeSampleCount);
            int index = ParseInt(TimeIndexTextBox, 0);
            return Math.Min(Math.Max(index, 0), timeCount - 1);
        }

        private void RefreshValueRows()
        {
            _viewModel.ValueRows.Clear();
            BaseCurve? curve = _viewModel.SelectedCurve;
            if (curve == null || _currentValues == null || _currentValues.Length == 0)
            {
                DrawCurrentSlice();
                return;
            }

            int timeCount = Math.Max(1, curve.TimeSampleCount);
            int timeIndex = CurrentTimeIndex();
            int availableDepthCount = _currentValues.Length / timeCount;
            int depthCount = curve.DepthSampleCount > 0
                ? Math.Min(curve.DepthSampleCount, availableDepthCount)
                : availableDepthCount;
            float top = curve.TopDepth;
            float spacing = curve.DepthSpacing;
            if (spacing <= 0 && depthCount > 1 && curve.BottomDepth >= top)
            {
                spacing = (curve.BottomDepth - top) / (depthCount - 1);
            }
            if (spacing <= 0) spacing = 1f;

            for (int i = 0; i < depthCount; i++)
            {
                int depthIndex = i;
                double depth = top + i * spacing;
                float value = _currentValues[depthIndex * timeCount + timeIndex];
                _viewModel.ValueRows.Add(new ValueRow(i, depth, value, changed =>
                {
                    int offset = depthIndex * timeCount + timeIndex;
                    if (_currentValues != null && offset < _currentValues.Length)
                    {
                        _currentValues[offset] = changed;
                    }
                }));
            }
            DrawCurrentSlice();
        }

        private void DrawCurrentSlice()
        {
            BaseCurve? curve = _viewModel.SelectedCurve;
            if (curve == null || _currentValues == null || _currentValues.Length == 0)
            {
                _chart.Draw(Array.Empty<CurveChart.Series>(), ChkShowMarkers.IsChecked == true);
                return;
            }

            int timeCount = Math.Max(1, curve.TimeSampleCount);
            int timeIndex = CurrentTimeIndex();
            int availableDepthCount = _currentValues.Length / timeCount;
            int depthCount = curve.DepthSampleCount > 0
                ? Math.Min(curve.DepthSampleCount, availableDepthCount)
                : availableDepthCount;

            float[] values = new float[depthCount];
            float[] depths = new float[depthCount];
            float spacing = curve.DepthSpacing > 0 ? curve.DepthSpacing : 1f;
            for (int i = 0; i < depthCount; i++)
            {
                values[i] = _currentValues[i * timeCount + timeIndex];
                depths[i] = curve.TopDepth + i * spacing;
            }

            _chart.Draw(new[]
            {
                new CurveChart.Series
                {
                    Name = curve.Name + " (t=" + timeIndex + ")",
                    X = values,
                    Y = depths,
                    Color = OxyColors.SteelBlue
                }
            }, ChkShowMarkers.IsChecked == true);
        }

        private void UpdateCurvePropertySummary()
        {
            BaseCurve? curve = _viewModel.SelectedCurve;
            CurvePropertySummary.Text = curve == null
                ? "未读取 / Not loaded"
                : DescribeCurve(curve);
        }

        private void UpdateCurveValueSummary()
        {
            BaseCurve? curve = _viewModel.SelectedCurve;
            int mode = ViewModeComboBox?.SelectedIndex ?? 0;
            string modeText = mode == 1 ? "热力图 / HeatMap（横轴切片，纵轴深度，颜色数值）"
                : mode == 2 ? "波形叠图 / Waveform（横轴数值，纵轴深度）"
                : "一维曲线（横轴数值，纵轴深度）";
            CurveValueSummary.Text = curve == null
                ? modeText
                : "展平长度=" + (_currentValues?.Length ?? 0)
                  + "，深度点数=" + curve.DepthSampleCount
                  + "，时间采样=" + curve.TimeSampleCount
                  + "，当前时间片=" + CurrentTimeIndex()
                  + "，探头序号=" + Math.Min(ParseInt(ProbeIndexTextBox, 0), Math.Max(0, _matrix.ArrayCount - 1))
                  + "  /  " + modeText;
        }

        #endregion

        #region 二维/阵列矩阵显示 / 2-D and array matrix display

        /// <summary>
        /// 刷新二维矩阵视图：一维曲线按展平契约还原为「深度 × 时间片（×探头）」矩阵，
        /// 同时生成二维表与热力图/波形叠图。
        /// Refreshes the matrix view by reshaping the flattened values into depth × (probe × time) matrix.
        /// </summary>
        private void RefreshMatrixView()
        {
            BaseCurve? curve = _viewModel.SelectedCurve;
            if (curve == null || _currentValues == null || _currentValues.Length == 0)
            {
                _matrix.Kind = MatrixKind.None;
                _matrix.Table.Clear();
                _matrix.Table.Columns.Clear();
                MatrixDataGrid.ItemsSource = null;
                _chart.Draw(Array.Empty<CurveChart.Series>(), ChkShowMarkers.IsChecked == true);
                return;
            }

            int timeCount = Math.Max(1, curve.TimeSampleCount);
            int arrayCount = curve is IArray array ? Math.Max(1, array.ArrayCount) : 1;
            MatrixKind kind = curve.DataType == LoggingDataType.Array
                ? MatrixKind.Array
                : timeCount > 1 ? MatrixKind.Wave : MatrixKind.Curve;

            if (kind == MatrixKind.Curve)
            {
                // 一维曲线也以单列二维表展示，便于统一查看。
                arrayCount = 1;
                timeCount = 1;
            }

            BuildMatrixContext(_matrix, kind, _currentValues, curve.DepthSampleCount,
                arrayCount, timeCount, curve.TopDepth, curve.DepthSpacing, "Value");

            int mode = ViewModeComboBox?.SelectedIndex ?? 0;
            double[,] data = BuildMatrixData(_matrix);
            if (mode == 1)
            {
                _chart.DrawHeatMap(data, false, "探头×时间 Slice", "深度 Depth (m)");
            }
            else
            {
                DrawMatrixWaveforms(_chart, data, _matrix);
            }
        }

        /// <summary>构造矩阵上下文与二维表（行=深度，列=时间片或探头×时间）。</summary>
        private void BuildMatrixContext(MatrixContext context, MatrixKind kind, float[] values,
            int depthCountHint, int arrayCount, int timeCount, float topDepth, float depthSpacing,
            string valueColumnPrefix)
        {
            context.Kind = kind;
            context.Values = values;
            context.ArrayCount = arrayCount;
            context.TimeCount = timeCount;
            context.SliceCount = arrayCount * timeCount;
            int availableDepth = context.SliceCount > 0 ? values.Length / context.SliceCount : 0;
            context.DepthCount = depthCountHint > 0
                ? Math.Min(depthCountHint, availableDepth)
                : availableDepth;
            context.TopDepth = topDepth;
            context.DepthSpacing = depthSpacing > 0 ? depthSpacing : 1f;

            DataTable table = context.Table;
            table.Clear();
            table.Columns.Clear();
            table.Columns.Add("Depth(m)", typeof(double));
            for (int s = 0; s < context.SliceCount; s++)
            {
                string header = kind == MatrixKind.Array
                    ? "P" + (s / timeCount) + "T" + (s % timeCount)
                    : valueColumnPrefix + s;
                table.Columns.Add(header, typeof(double));
            }
            for (int d = 0; d < context.DepthCount; d++)
            {
                object[] row = new object[context.SliceCount + 1];
                row[0] = context.TopDepth + d * context.DepthSpacing;
                for (int s = 0; s < context.SliceCount; s++)
                {
                    int offset = d * context.SliceCount + s;
                    row[s + 1] = offset < values.Length ? values[offset] : (double)float.NaN;
                }
                table.Rows.Add(row);
            }
            if (ReferenceEquals(context, _matrix))
            {
                MatrixDataGrid.ItemsSource = table.DefaultView;
            }
            else
            {
                ArrayMatrixDataGrid.ItemsSource = table.DefaultView;
            }
        }

        /// <summary>从展平数组还原二维矩阵（行=深度，列=时间片/探头）。</summary>
        private static double[,] BuildMatrixData(MatrixContext context)
        {
            double[,] data = new double[Math.Max(0, context.DepthCount), Math.Max(0, context.SliceCount)];
            for (int d = 0; d < context.DepthCount; d++)
            {
                for (int s = 0; s < context.SliceCount; s++)
                {
                    int offset = d * context.SliceCount + s;
                    data[d, s] = offset < context.Values.Length ? context.Values[offset] : float.NaN;
                }
            }
            return data;
        }

        /// <summary>波形叠图：每条曲线为一个时间片/探头，横轴为数值、纵轴为深度。</summary>
        private void DrawMatrixWaveforms(CurveChart chart, double[,] data, MatrixContext context)
        {
            List<CurveChart.Series> series = new List<CurveChart.Series>();
            OxyColor[] palette = { OxyColors.SteelBlue, OxyColors.OrangeRed, OxyColors.SeaGreen,
                OxyColors.MediumPurple, OxyColors.Goldenrod, OxyColors.Teal, OxyColors.Crimson, OxyColors.DodgerBlue };
            int depthCount = data.GetLength(0);
            int sliceCount = data.GetLength(1);
            float[] depths = new float[depthCount];
            for (int d = 0; d < depthCount; d++)
            {
                depths[d] = context.TopDepth + d * context.DepthSpacing;
            }
            for (int s = 0; s < sliceCount; s++)
            {
                float[] values = new float[depthCount];
                for (int d = 0; d < depthCount; d++)
                {
                    values[d] = double.IsNaN(data[d, s]) ? float.NaN : (float)data[d, s];
                }
                string name = context.Kind == MatrixKind.Array
                    ? "P" + (s / context.TimeCount) + "T" + (s % context.TimeCount)
                    : "T" + s;
                series.Add(new CurveChart.Series
                {
                    Name = name,
                    X = values,
                    Y = depths,
                    Color = palette[s % palette.Length],
                    ShowLine = true,
                    Thickness = 1.4
                });
            }
            chart.Draw(series, ChkShowMarkers.IsChecked == true && sliceCount <= 4,
                "数值 Value", "深度 Depth (m)");
        }

        private void MatrixDataGrid_CellEditEnding(object sender, DataGridCellEditEndingEventArgs e)
        {
            CommitMatrixCellEdit(_matrix, e);
        }

        private void ArrayMatrixDataGrid_CellEditEnding(object sender, DataGridCellEditEndingEventArgs e)
        {
            CommitMatrixCellEdit(_arrayMatrix, e);
        }

        /// <summary>把二维表单元格的编辑写回展平数组，并同步刷新图形。</summary>
        private void CommitMatrixCellEdit(MatrixContext context, DataGridCellEditEndingEventArgs e)
        {
            if (e.EditAction != DataGridEditAction.Commit || context.Kind == MatrixKind.None) return;
            int depthIndex = e.Row.GetIndex();
            int columnIndex = e.Column.DisplayIndex; // 第 0 列为深度列
            if (columnIndex < 1 || columnIndex > context.SliceCount) return;
            TextBox? box = e.EditingElement as TextBox;
            if (box == null) return;
            if (!float.TryParse(box.Text, NumberStyles.Float, CultureInfo.InvariantCulture, out float value)) return;
            int slice = columnIndex - 1;
            int offset = depthIndex * context.SliceCount + slice;
            if (offset >= context.Values.Length) return;

            context.Values[offset] = value;
            context.Table.Rows[depthIndex][columnIndex] = value;

            if (ReferenceEquals(context, _matrix))
            {
                int mode = ViewModeComboBox?.SelectedIndex ?? 0;
                double[,] data = BuildMatrixData(_matrix);
                if (mode == 1) _chart.DrawHeatMap(data, false, "探头×时间 Slice", "深度 Depth (m)");
                else DrawMatrixWaveforms(_chart, data, _matrix);
            }
            else
            {
                double[,] data = BuildMatrixData(_arrayMatrix);
                _arrayHeatChart.DrawHeatMap(data, false, "探头×时间 Probe×Time", "深度 Depth (m)");
                DrawMatrixWaveforms(_arrayWaveChart, data, _arrayMatrix);
            }
            SetStatus("二维表单元格已写回展平数组 / Matrix cell written back to flattened array");
        }

        #endregion

        #region Flow 字符串流 / Flow text streams

        private void BtnRefreshFlows_Click(object sender, RoutedEventArgs e)
        {
            Run("刷新 Flow 列表", RefreshFlowNamesCore);
        }

        private void RefreshFlowNamesCore()
        {
            _viewModel.FlowNames.Clear();
            foreach (string name in _operator.GetFlowNameList())
            {
                _viewModel.FlowNames.Add(name);
            }
            _viewModel.AddLog("Flow 列表已刷新 / Flow names refreshed: " + _viewModel.FlowNames.Count);
        }

        private void FlowListBox_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            if (FlowListBox.SelectedItem is not string name) return;
            FlowNameTextBox.Text = name;
            ReadFlowIntoUI(name);
        }

        private void BtnReadFlow_Click(object sender, RoutedEventArgs e)
        {
            Run("读取 Flow", () => ReadFlowIntoUI(FlowNameTextBox.Text?.Trim() ?? string.Empty));
        }

        private void ReadFlowIntoUI(string name)
        {
            if (string.IsNullOrEmpty(name))
            {
                SetStatus("请输入 Flow 名称 / Enter a Flow name");
                return;
            }
            string content = _operator.ReadFlow(name) ?? string.Empty;
            FlowContentTextBox.Text = content;
            string buffer = string.Empty;
            int length = 0;
            int id = _operator.ReadStream(name, ref buffer, ref length);
            FlowSummary.Text = "ReadFlow 长度=" + content.Length
                + " 字符；ReadStream 对象编号=" + id
                + "，字节长度=" + length;
            SetStatus("Flow 已读取 / Flow loaded: " + name);
        }

        private void BtnWriteFlow_Click(object sender, RoutedEventArgs e)
        {
            Run("更新 Flow", () =>
            {
                string name = FlowNameTextBox.Text?.Trim() ?? string.Empty;
                if (string.IsNullOrEmpty(name))
                {
                    SetStatus("请输入 Flow 名称 / Enter a Flow name");
                    return;
                }
                LoggingDataOperationResult result = _operator.WriteFlow(name, FlowContentTextBox.Text);
                Report("WriteFlow", result);
                if (result.IsSuccess)
                {
                    _operator.WriteWisHeader();
                    RefreshFlowNamesCore();
                }
            });
        }

        private void BtnReadStreamLow_Click(object sender, RoutedEventArgs e)
        {
            Run("底层 ReadStream", () =>
            {
                string name = FlowNameTextBox.Text?.Trim() ?? string.Empty;
                string buffer = string.Empty;
                int length = 0;
                int id = _operator.ReadStream(name, ref buffer, ref length);
                FlowContentTextBox.Text = buffer;
                FlowSummary.Text = "对象编号=" + id + "，字节长度=" + length;
                ReportCount("ReadStream", id);
            });
        }

        private void BtnWriteStreamLow_Click(object sender, RoutedEventArgs e)
        {
            Run("底层 WriteStream", () =>
            {
                string name = FlowNameTextBox.Text?.Trim() ?? string.Empty;
                int subAttr = ParseInt(FlowSubAttrTextBox, 1);
                string content = FlowContentTextBox.Text ?? string.Empty;
                int bytes = Encoding.UTF8.GetByteCount(content);
                int written = _operator.WriteStream(name, content, bytes, subAttr);
                ReportCount("WriteStream", written);
                if (written > 0)
                {
                    _operator.WriteWisHeader();
                    RefreshFlowNamesCore();
                }
            });
        }

        private void BtnReadFlowBytesByName_Click(object sender, RoutedEventArgs e)
        {
            Run("按名称读 Flow 字节", () =>
            {
                int id = _operator.ReadStreamBytes(FlowNameTextBox.Text?.Trim() ?? string.Empty,
                    out byte[] bytes, out int length);
                FlowBytesTextBox.Text = ToHexPreview(bytes, 1024);
                FlowSummary.Text = "对象编号=" + id + "，声明长度=" + length + "，实际读取=" + bytes.Length;
                ReportCount("ReadStreamBytes(name)", id);
            });
        }

        private void BtnReadFlowBytesByIndex_Click(object sender, RoutedEventArgs e)
        {
            Run("按编号读 Flow 字节", () =>
            {
                int objectIndex = ParseInt(FlowObjectIndexTextBox, 0);
                int id = _operator.ReadStreamBytes(objectIndex, out byte[] bytes, out int length);
                FlowBytesTextBox.Text = ToHexPreview(bytes, 1024);
                FlowSummary.Text = "输入对象编号(0基)=" + objectIndex + "，返回对象编号(1基)=" + id
                    + "，声明长度=" + length + "，实际读取=" + bytes.Length;
                ReportCount("ReadStreamBytes(index)", id);
            });
        }

        #endregion

        #region Array 与 Table（当前为未实现桩） / Array and Table stubs

        private void SetArrayResult(string action, LoggingDataOperationResult result)
        {
            ArrayTableResultTextBox.Text = action + ": " + (result.IsSuccess
                ? "成功 / Succeeded"
                : "失败 / Failed: " + result.ErrorMessage);
            Report(action, result);
        }

        private void BtnReadArray_Click(object sender, RoutedEventArgs e)
        {
            Run("ReadArray", () =>
            {
                IArray? array = _operator.ReadArray(ArrayNameTextBox.Text?.Trim() ?? string.Empty);
                ArrayTableResultTextBox.Text = array == null
                    ? "ReadArray 返回 null（未实现）/ returned null (not implemented)"
                    : DescribeCurve(array);
                if (array != null)
                {
                    BuildMatrixContext(_arrayMatrix, MatrixKind.Array, array.Values,
                        array.DepthSampleCount, Math.Max(1, array.ArrayCount),
                        Math.Max(1, array.TimeSampleCount), array.TopDepth, array.DepthSpacing, "T");
                    RefreshArrayCharts();
                }
            });
        }

        private void BtnReadArrayValue_Click(object sender, RoutedEventArgs e)
        {
            Run("ReadArrayValue", () =>
            {
                float[]? values = _operator.ReadArrayValue(ArrayNameTextBox.Text?.Trim() ?? string.Empty);
                ArrayTableResultTextBox.Text = values == null
                    ? "ReadArrayValue 返回 null（未实现）/ returned null (not implemented)"
                    : "长度 / Length=" + values.Length;
                if (values != null && values.Length > 0)
                {
                    BuildArrayMatrixFromInputs(values);
                }
            });
        }

        private void BtnWriteArray_Click(object sender, RoutedEventArgs e)
        {
            Run("WriteArray", () =>
            {
                float[] values = ParseFloatArray(ArrayValuesTextBox.Text);
                int arrayCount = Math.Max(1, ParseInt(ArrayCountTextBox, 1));
                int timeCount = Math.Max(1, ParseInt(ArrayTimeCountTextBox, 1));
                int depthCount = values.Length / (arrayCount * timeCount);
                if (depthCount < 1)
                {
                    SetArrayResult("WriteArray", new LoggingDataOperationResult(false, "数值长度不足以构成阵列 / Not enough values"));
                    return;
                }
                float top = ParseFloat(ArrayTopTextBox);
                float bottom = ParseFloat(ArrayBottomTextBox, 9);
                float spacing = depthCount > 1 ? (bottom - top) / (depthCount - 1) : 1f;
                BaseCurve array = new BaseCurve(ArrayNameTextBox.Text?.Trim() ?? string.Empty,
                    ArrayUnitTextBox.Text, top, bottom, spacing, depthCount, timeCount,
                    values, LoggingDataType.Array)
                {
                    ArrayCount = arrayCount
                };
                SetArrayResult("WriteArray", _operator.WriteArray(array));
            });
        }

        private void BtnWriteArrayValue_Click(object sender, RoutedEventArgs e)
        {
            Run("WriteArrayValue", () =>
            {
                SetArrayResult("WriteArrayValue", _operator.WriteArrayValue(
                    ArrayNameTextBox.Text?.Trim() ?? string.Empty,
                    ArrayUnitTextBox.Text,
                    ParseFloatArray(ArrayValuesTextBox.Text),
                    Math.Max(1, ParseInt(ArrayCountTextBox, 1)),
                    Math.Max(1, ParseInt(ArrayTimeCountTextBox, 1)),
                    ParseFloat(ArrayTopTextBox),
                    ParseFloat(ArrayBottomTextBox, 9)));
            });
        }

        private void BtnReadTable_Click(object sender, RoutedEventArgs e)
        {
            Run("ReadTable", () =>
            {
                ITable? table = _operator.ReadTable(ArrayNameTextBox.Text?.Trim() ?? string.Empty);
                ArrayTableResultTextBox.Text = table == null
                    ? "ReadTable 返回 null（未实现）/ returned null (not implemented)"
                    : table.Name + " 列数 / Columns=" + table.Columns.Count;
            });
        }

        private void BtnWriteTable_Click(object sender, RoutedEventArgs e)
        {
            Run("WriteTable", () =>
            {
                float[] values = ParseFloatArray(ArrayValuesTextBox.Text);
                TestTable table = new TestTable(
                    ArrayNameTextBox.Text?.Trim() ?? string.Empty,
                    new[] { "Depth", "Value" },
                    new[]
                    {
                        Enumerable.Range(0, values.Length).Select(i => (float)i).ToArray(),
                        values
                    });
                SetArrayResult("WriteTable", _operator.WriteTable(table));
            });
        }

        /// <summary>用界面上的探头数、时间采样数与数值构造阵列二维预览。</summary>
        private void BtnPreviewArray_Click(object sender, RoutedEventArgs e)
        {
            Run("本地二维预览", () =>
            {
                BuildArrayMatrixFromInputs(ParseFloatArray(ArrayValuesTextBox.Text));
                ArrayTableResultTextBox.Text = "本地二维预览 / Local 2-D preview：深度点数="
                    + _arrayMatrix.DepthCount + "，探头=" + _arrayMatrix.ArrayCount
                    + "，时间采样=" + _arrayMatrix.TimeCount;
                SetStatus("阵列二维预览已生成 / Array 2-D preview generated");
            });
        }

        private void BuildArrayMatrixFromInputs(float[] values)
        {
            int arrayCount = Math.Max(1, ParseInt(ArrayCountTextBox, 1));
            int timeCount = Math.Max(1, ParseInt(ArrayTimeCountTextBox, 1));
            float top = ParseFloat(ArrayTopTextBox);
            float bottom = ParseFloat(ArrayBottomTextBox, 9);
            int sliceCount = arrayCount * timeCount;
            int depthCount = sliceCount > 0 ? values.Length / sliceCount : 0;
            float spacing = depthCount > 1 ? (bottom - top) / (depthCount - 1) : 1f;
            BuildMatrixContext(_arrayMatrix, MatrixKind.Array, values, depthCount,
                arrayCount, timeCount, top, spacing, "T");
            RefreshArrayCharts();
        }

        private void RefreshArrayCharts()
        {
            double[,] data = BuildMatrixData(_arrayMatrix);
            _arrayHeatChart.DrawHeatMap(data, false, "探头×时间 Probe×Time", "深度 Depth (m)");
            DrawMatrixWaveforms(_arrayWaveChart, data, _arrayMatrix);
        }

        #endregion

        #region 底层方法 / Low-level methods

        private void BtnGetObjId_Click(object sender, RoutedEventArgs e)
        {
            Run("GetObjId", () =>
            {
                int id = _operator.GetObjId(LowNameTextBox.Text?.Trim() ?? string.Empty);
                LowLevelResultTextBox.Text = "GetObjId(1基)=" + id;
                SetStatus("GetObjId=" + id);
            });
        }

        private void BtnLenWisCode_Click(object sender, RoutedEventArgs e)
        {
            Run("LenWisCode", () =>
            {
                int code = ParseInt(LowRepCodeTextBox, 4);
                int length = _operator.LenWisCode(code);
                LowLevelResultTextBox.Text = "LenWisCode(" + code + ")=" + length;
                SetStatus("LenWisCode=" + length);
            });
        }

        private void BtnGetChannelAttr_Click(object sender, RoutedEventArgs e)
        {
            Run("GetChannelAttr", () =>
            {
                int id = _operator.GetChannelAttr(LowNameTextBox.Text?.Trim() ?? string.Empty,
                    out float top, out float bottom, out float spacing,
                    out int timeCount, out int depthCount,
                    out float timeBegin, out float timeSpacing);
                LowLevelResultTextBox.Text = "对象编号=" + id
                    + Environment.NewLine + "Top=" + top.ToString("F3", CultureInfo.InvariantCulture)
                    + "，Bottom=" + bottom.ToString("F3", CultureInfo.InvariantCulture)
                    + "，Spacing=" + spacing.ToString("F3", CultureInfo.InvariantCulture)
                    + Environment.NewLine + "TimeCount=" + timeCount
                    + "，DepthCount=" + depthCount
                    + "，TimeBegin=" + timeBegin.ToString("F3", CultureInfo.InvariantCulture)
                    + "，TimeSpacing=" + timeSpacing.ToString("F3", CultureInfo.InvariantCulture);
                SetStatus("GetChannelAttr 完成 / Completed");
            });
        }

        private void BtnReadObjectEntry_Click(object sender, RoutedEventArgs e)
        {
            Run("ReadObjectEntry", () =>
            {
                _operator.ReadObjectEntry();
                LowLevelResultTextBox.Text = "ReadObjectEntry 完成 / Completed";
                SetStatus("ReadObjectEntry 完成 / Completed");
            });
        }

        private void BtnWriteObjectEntry_Click(object sender, RoutedEventArgs e)
        {
            Run("WriteObjectEntry", () =>
            {
                int id = ParseInt(LowObjectIdTextBox, 1);
                _operator.WriteObjectEntry(id);
                LowLevelResultTextBox.Text = "WriteObjectEntry(" + id + ") 完成 / Completed";
                SetStatus("WriteObjectEntry 完成 / Completed");
            });
        }

        private void BtnReadChannelEntry_Click(object sender, RoutedEventArgs e)
        {
            Run("ReadChannelEntry", () =>
            {
                _operator.ReadChannelEntry();
                LowLevelResultTextBox.Text = "ReadChannelEntry 完成 / Completed";
                SetStatus("ReadChannelEntry 完成 / Completed");
            });
        }

        private void BtnWriteChannelEntry_Click(object sender, RoutedEventArgs e)
        {
            Run("WriteChannelEntry", () =>
            {
                int id = ParseInt(LowObjectIdTextBox, 1);
                _operator.WriteChannelEntry(id);
                LowLevelResultTextBox.Text = "WriteChannelEntry(" + id + ") 完成 / Completed";
                SetStatus("WriteChannelEntry 完成 / Completed");
            });
        }

        private void BtnReadChannelValue_Click(object sender, RoutedEventArgs e)
        {
            Run("ReadChannelValue", () =>
            {
                string name = LowNameTextBox.Text?.Trim() ?? string.Empty;
                _operator.GetChannelAttr(name, out _, out _, out _, out _, out int depthCount);
                float[] values = new float[Math.Max(1, depthCount)];
                int num = 0;
                int result = _operator.ReadChannelValue(name, 1, values.Length, ref values, ref num);
                LowLevelResultTextBox.Text = "返回=" + result + "，读取点数=" + num
                    + Environment.NewLine + string.Join(", ", values.Take(Math.Min(20, num)).Select(v => v.ToString("F3", CultureInfo.InvariantCulture)));
                ReportCount("ReadChannelValue", result);
            });
        }

        private void BtnReadChannelBytes_Click(object sender, RoutedEventArgs e)
        {
            Run("ReadChannelBytes", () =>
            {
                string name = LowNameTextBox.Text?.Trim() ?? string.Empty;
                _operator.GetChannelAttr(name, out _, out _, out _, out int timeCount, out int depthCount);
                byte[] bytes = new byte[Math.Max(4, depthCount * Math.Max(1, timeCount) * 4)];
                int num = 0;
                int result = _operator.ReadChannelBytes(name, 1, depthCount, ref bytes, ref num);
                LowLevelResultTextBox.Text = "返回=" + result + "，读取字节=" + num
                    + Environment.NewLine + ToHexPreview(bytes.Take(num).ToArray(), 512);
                ReportCount("ReadChannelBytes", result);
            });
        }

        private void BtnWriteChannelValue_Click(object sender, RoutedEventArgs e)
        {
            Run("WriteChannelValue", () =>
            {
                float[] values = ParseFloatArray(LowValuesTextBox.Text);
                int written = _operator.WriteChannelValue(LowNameTextBox.Text?.Trim() ?? string.Empty,
                    values, values.Length, 0, 1);
                ReportCount("WriteChannelValue", written);
                LowLevelResultTextBox.Text = "WriteChannelValue 返回=" + written;
            });
        }

        private void BtnWriteChannelAtOffset_Click(object sender, RoutedEventArgs e)
        {
            Run("按点偏移写值", () =>
            {
                float[] values = ParseFloatArray(LowValuesTextBox.Text);
                int offset = ParseInt(LowOffsetTextBox, 0);
                int written = _operator.WriteChannelValueToDataPointOffset(
                    LowNameTextBox.Text?.Trim() ?? string.Empty, values, values.Length, offset);
                ReportCount("WriteChannelValueToDataPointOffset", written);
                LowLevelResultTextBox.Text = "按点偏移写值返回=" + written + "，偏移=" + offset;
            });
        }

        private void BtnWriteChannelBytes_Click(object sender, RoutedEventArgs e)
        {
            Run("按字节偏移写字节", () =>
            {
                float[] values = ParseFloatArray(LowValuesTextBox.Text);
                byte[] bytes = values.SelectMany(BitConverter.GetBytes).ToArray();
                int offset = ParseInt(LowOffsetTextBox, 0);
                int written = _operator.WriteChannelBytesToByteOffset(
                    LowNameTextBox.Text?.Trim() ?? string.Empty, bytes, bytes.Length, offset);
                ReportCount("WriteChannelBytesToByteOffset", written);
                LowLevelResultTextBox.Text = "按字节偏移写字节返回=" + written + "，偏移=" + offset;
            });
        }

        private void BtnSetDepthUnit_Click(object sender, RoutedEventArgs e)
        {
            Run("SetCurveDepthUnit", () =>
            {
                _operator.SetCurveDepthUnit(LowNameTextBox.Text?.Trim() ?? string.Empty,
                    LowDepthUnitTextBox.Text, 1f);
                LowLevelResultTextBox.Text = "SetCurveDepthUnit 完成 / Completed";
                SetStatus("SetCurveDepthUnit 完成 / Completed");
            });
        }

        private void BtnDeleteCurve_Click(object sender, RoutedEventArgs e)
        {
            Run("DeleteCurve", () =>
            {
                bool deleted = _operator.DeleteCurve(LowNameTextBox.Text?.Trim() ?? string.Empty);
                LowLevelResultTextBox.Text = "DeleteCurve 返回=" + deleted;
                SetStatus(deleted ? "DeleteCurve 成功 / Succeeded" : "DeleteCurve 失败 / Failed");
                if (deleted)
                {
                    RefreshCurveInfoCore();
                }
            });
        }

        private void BtnClearLog_Click(object sender, RoutedEventArgs e)
        {
            _viewModel.ClearLog();
        }

        #endregion
    }
}
