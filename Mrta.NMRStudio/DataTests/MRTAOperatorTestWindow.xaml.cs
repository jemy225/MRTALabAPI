using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;
using Mrta.BaseIO.Base;
using Mrta.BaseIO.MRTAIO;
using OxyPlot;
using OxyPlot.Axes;
using OxyPlot.Series;

namespace Mrta.NMRStudio.DataTests
{
    /// <summary>
    /// MRT&A Lab 磁共振技术与应用实验室
    /// MRTA 格式全功能测试界面：文件读写、场景标记、各类型数据绘图与跨格式转换。
    /// Visual test window for MRTA: file I/O, scene markers, plotting all data types and format conversion.
    /// </summary>
    public partial class MRTAOperatorTestWindow : Window
    {
        private const int MaxPlotRows = 5000;
        private const int MaxHeatDepth = 256;
        private const int MaxHeatSlices = 256;

        private MRTAOperator? _operator;
        private MrtaExperimentStore? _experimentStore;
        private List<ExperimentRow> _experiments = new List<ExperimentRow>();
        private List<MrtaRecordInfo> _records = new List<MrtaRecordInfo>();
        private List<MrtaRecordInfo> _curveRecords = new List<MrtaRecordInfo>();
        private CurrentCurve? _current;
        private bool _suppressCurveSelect;

        /// <summary>创建测试窗口 / Creates the test window.</summary>
        public MRTAOperatorTestWindow()
        {
            InitializeComponent();
            string docs = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            WriteTargetTextBox.Text = Path.Combine(docs, "MRTA写测试.mrta");
            TargetPathTextBox.Text = Path.Combine(docs, "MRTA转换.dlis");
            UpdateCapability();
            Log("MRTA 测试窗口就绪；请先打开已有 .mrta 文件或新建文件。");
        }

        /// <summary>当前绘图模型，供自动化冒烟测试读取 / Plot model exposed for smoke tests.</summary>
        public PlotModel? PlotModelForTest { get { return CurvePlot.Model; } }

        /// <summary>当前记录数，供自动化冒烟测试读取 / Record count exposed for smoke tests.</summary>
        public int RecordCountForTest { get { return _records.Count; } }

        #region 文件与场景 / File and scene

        private string Password
        {
            get
            {
                string value = PasswordTextBox.Text == null ? string.Empty : PasswordTextBox.Text.Trim();
                return value.Length == 0 ? "mrtalab2020" : value;
            }
        }

        private void BtnSelectFile_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog
            {
                Filter = "MRTA 文件 (*.mrta)|*.mrta|所有文件 (*.*)|*.*",
                FileName = FilePathTextBox.Text
            };
            if (dialog.ShowDialog() == true)
            {
                FilePathTextBox.Text = dialog.FileName;
                OpenForTest(dialog.FileName); // 选择后直接打开 / Open immediately after selection
            }
        }

        private void BtnOpenFile_Click(object sender, RoutedEventArgs e)
        {
            OpenForTest(FilePathTextBox.Text);
        }

        /// <summary>打开文件并刷新全部列表；供自动化测试调用 / Opens a file and refreshes all lists.</summary>
        public bool OpenForTest(string path)
        {
            if (string.IsNullOrWhiteSpace(path) || !File.Exists(path))
            {
                Log("文件不存在 / File not found: " + path);
                return false;
            }
            MRTAOperator op = new MRTAOperator();
            LoggingDataOperationResult result = op.OpenFile(path, Password);
            if (result.IsFailure)
            {
                Log("打开失败 / Open failed: " + result.ErrorMessage);
                op.Dispose();
                return false;
            }
            _operator?.Dispose();
            _operator = op;
            FilePathTextBox.Text = path;

            // 自动判别场景：文件头 SceneKind + 记录特征兜底，实验场景用实验接口打开
            bool isExperiment = DetectExperimentScene(op);
            if (isExperiment && !OpenExperiments(path))
            {
                // 实验接口打开失败时回退到通用记录视图，保证文件仍可查看
                isExperiment = false;
            }

            StatusTextBlock.Text = "已打开 / Opened: " + Path.GetFileName(path)
                + (isExperiment ? "（实验场景 / Experiment scene）" : string.Empty);
            RefreshAll();
            if (isExperiment)
            {
                MainTab.SelectedItem = ExperimentTab;
                Log("已按实验场景打开 / Opened as experiment file: " + path + "（实验 " + _experiments.Count + " 个）");
            }
            else
            {
                MainTab.SelectedIndex = 0;
                Log("已打开 MRTA 文件 / Opened: " + path + "（记录 " + _records.Count + " 条）");
            }
            return true;
        }

        /// <summary>
        /// 判别文件是否为实验场景：优先文件头 SceneKind，未标记时用 Experiments 目录 Flow 兜底。
        /// </summary>
        private static bool DetectExperimentScene(MRTAOperator op)
        {
            MrtaSceneKind kind = op.GetSceneInfo().Kind;
            // 实验场景标记：以文件头为准
            if (kind == MrtaSceneKind.LabNmMeasurement || kind == MrtaSceneKind.SimulationNmMeasurement)
                return true;
            if (kind != MrtaSceneKind.GeneralLogging && kind != MrtaSceneKind.Custom)
                return false;
            // 文件头未明确标记实验时，用多实验目录 Flow 兜底判别
            return op.GetRecordInfos().Any(r => r.RecordType == MrtaRecordType.Flow
                && string.Equals(r.Name, MrtaExperimentStore.CatalogFlowName, StringComparison.OrdinalIgnoreCase));
        }

        private void UpdateSceneStatus()
        {
            if (_operator == null)
            {
                SceneStatusTextBlock.Text = "场景：未打开文件 / Scene: no file";
                return;
            }
            MrtaSceneInfo scene = _operator.GetSceneInfo();
            SceneStatusTextBlock.Text = "场景 / Scene: " + scene.Kind + " | " + scene.Name
                + (string.IsNullOrWhiteSpace(scene.Metadata) ? string.Empty : " | " + scene.Metadata);
            SceneNameTextBox.Text = scene.Name;
            SetSceneCombo(scene.Kind);
        }

        /// <summary>把文件场景同步到顶部场景下拉框，使判别结果在既有控件上可见 / Syncs file scene to the combo.</summary>
        private void SetSceneCombo(MrtaSceneKind kind)
        {
            int index = kind switch
            {
                MrtaSceneKind.LabNmMeasurement => 1,
                MrtaSceneKind.SimulationNmMeasurement => 2,
                MrtaSceneKind.FieldNmScan => 3,
                MrtaSceneKind.Custom => 4,
                _ => 0
            };
            if (SceneComboBox.SelectedIndex != index) SceneComboBox.SelectedIndex = index;
        }

        private void RefreshAll()
        {
            RefreshRecords();
            RefreshCurveList();
            RefreshFlows();
            UpdateSceneStatus();
        }

        #region 实验场景 / Experiment scene

        /// <summary>用实验接口打开文件并填充多实验列表 / Opens file via experiment store.</summary>
        private bool OpenExperiments(string path)
        {
            MrtaExperimentStore? store = null;
            try
            {
                store = new MrtaExperimentStore();
                LoggingDataOperationResult opened = store.OpenFile(path);
                if (opened.IsFailure)
                {
                    Log("实验接口打开失败 / Experiment open failed: " + opened.ErrorMessage);
                    store.Dispose();
                    return false;
                }
                _experimentStore?.Dispose();
                _experimentStore = store;
                RefreshExperiments();
                return true;
            }
            catch (Exception ex)
            {
                Log("实验接口打开异常 / Experiment open exception: " + ex.Message);
                store?.Dispose();
                return false;
            }
        }

        private void RefreshExperiments()
        {
            _experiments.Clear();
            ExperimentGrid.ItemsSource = null;
            if (_experimentStore == null)
            {
                ExperimentDetailTextBox.Text = "当前文件不是实验场景 / Not an experiment file";
                return;
            }
            foreach (MrtaExperimentEntry entry in _experimentStore.ListExperiments())
            {
                MrtaExperimentData? data = _experimentStore.ReadExperiment(entry.Id);
                _experiments.Add(new ExperimentRow(entry, data));
            }
            ExperimentGrid.ItemsSource = _experiments;
            ExperimentDetailTextBox.Text = "实验 " + _experiments.Count + " 个；双击行读取详情 / "
                + _experiments.Count + " experiments; double-click for details";
        }

        private void BtnRefreshExperiments_Click(object sender, RoutedEventArgs e)
        {
            RefreshExperiments();
        }

        private void ExperimentGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ExperimentGrid.SelectedItem is not ExperimentRow row) return;
            ShowExperimentDetail(row);
        }

        private void ExperimentGrid_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (ExperimentGrid.SelectedItem is ExperimentRow row) ShowExperimentDetail(row);
        }

        private void ShowExperimentDetail(ExperimentRow row)
        {
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            sb.AppendLine("实验 / Experiment: " + row.Id + " | " + row.Name);
            sb.AppendLine("场景 / Scene: " + row.SceneText + " | 创建 / Created: " + row.CreatedUtc);
            sb.AppendLine("备注 / Note: " + row.Note);
            sb.AppendLine("样品号 / SampleNo: " + row.SampleNo + " | 样品深度 / Depth: " + row.SampleDepth.ToString("F3", CultureInfo.InvariantCulture));
            sb.AppendLine("岩性 / Lithology: " + row.Lithology);
            sb.AppendLine("Te=" + row.Te.ToString("F4", CultureInfo.InvariantCulture)
                + " Tw=" + row.Tw.ToString("F4", CultureInfo.InvariantCulture)
                + " 回波数 / EchoCount=" + row.EchoCount);
            sb.AppendLine("回波点数 / Echo samples: " + row.EchoSamples
                + " | T2 谱点数 / T2 samples: " + row.SpectrumCount);
            ExperimentDetailTextBox.Text = sb.ToString();
        }

        /// <summary>实验列表行模型 / Experiment list row view model.</summary>
        private sealed class ExperimentRow
        {
            public string Id { get; } = string.Empty;
            public string Name { get; } = string.Empty;
            public string SceneText { get; } = string.Empty;
            public string SampleNo { get; } = string.Empty;
            public string Lithology { get; } = string.Empty;
            public float SampleDepth { get; }
            public float Te { get; }
            public float Tw { get; }
            public int EchoCount { get; }
            public string Note { get; } = string.Empty;
            public int EchoSamples { get; }
            public int SpectrumCount { get; }
            public string CreatedUtc { get; } = string.Empty;

            public ExperimentRow(MrtaExperimentEntry entry, MrtaExperimentData? data)
            {
                Id = entry.Id;
                Name = entry.Name;
                SceneText = entry.Scene.ToString();
                CreatedUtc = entry.CreatedUtc;
                Note = entry.Note;
                if (data == null) return;
                SampleNo = data.SampleInfo?.SampleNo ?? string.Empty;
                Lithology = data.SampleInfo?.Lithology ?? string.Empty;
                SampleDepth = data.SampleInfo?.Depth ?? 0f;
                Te = data.EchoParameters?.Te ?? 0f;
                Tw = data.EchoParameters?.Tw ?? 0f;
                EchoCount = data.EchoParameters?.EchoCount ?? 0;
                EchoSamples = data.EchoValues?.Length ?? 0;
                SpectrumCount = data.T2Spectrum?.Length ?? 0;
            }
        }

        #endregion

        #endregion

        #region 数据总览 / Record overview

        private void BtnRefreshRecords_Click(object sender, RoutedEventArgs e)
        {
            RefreshRecords();
        }

        private void RefreshRecords()
        {
            if (_operator == null)
            {
                _records.Clear();
                _curveRecords.Clear();
                RecordGrid.ItemsSource = null;
                RecordDetailTextBox.Text = "请先打开或新建 MRTA 文件 / Open or create a file first";
                return;
            }
            _records = _operator.GetRecordInfos();
            List<RecordRow> rows = new List<RecordRow>();
            _curveRecords.Clear();
            foreach (MrtaRecordInfo info in _records)
            {
                rows.Add(new RecordRow(info));
                if (info.RecordType == MrtaRecordType.Curve
                    || info.RecordType == MrtaRecordType.Wave
                    || info.RecordType == MrtaRecordType.Array)
                    _curveRecords.Add(info);
            }
            RecordGrid.ItemsSource = rows;
            RecordDetailTextBox.Text = "记录 " + rows.Count + " 条；双击行读取 / "
                + rows.Count + " records; double-click a row to read";
            RefreshCurveList();
        }

        private void RecordGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (RecordGrid.SelectedItem is not RecordRow row) return;
            MrtaRecordInfo? info = _records.FirstOrDefault(r => string.Equals(r.Name, row.Name, StringComparison.Ordinal)
                && r.RecordType == row.Type);
            if (info == null) return;
            StringBuilder text = new StringBuilder();
            text.AppendLine("名称 / Name: " + info.Name);
            text.AppendLine("记录类型 / Record type: " + info.RecordType + "；数据类型 / Data type: " + info.DataType);
            text.AppendLine("场景 / Scene: " + info.SceneTag + "；深度模式 / Depth mode: " + info.DepthMode
                + "；压缩 / Compression: " + info.Compression);
            text.AppendLine("维度 / Dimensions: 深度 " + info.DepthSampleCount + " × 时间 " + info.TimeSampleCount
                + " × 阵列 " + info.ArrayCount + "；采样点 / Values: " + info.ValueCount);
            text.AppendLine("深度 / Depth: " + info.TopDepth.ToString("F3", CultureInfo.InvariantCulture) + " ~ "
                + info.BottomDepth.ToString("F3", CultureInfo.InvariantCulture)
                + " m；间距 / Spacing: " + info.DepthSpacing.ToString("F4", CultureInfo.InvariantCulture));
            text.AppendLine("时间 / Time: begin " + info.TimeBegin.ToString("F3", CultureInfo.InvariantCulture)
                + "，spacing " + info.TimeSpacing.ToString("F3", CultureInfo.InvariantCulture));
            text.AppendLine("数据块 / Payload: offset " + info.DataOffset + "，compressed " + info.DataLength
                + "，raw " + info.RawLength + "，CRC32 " + info.Crc32.ToString("X8"));
            if (info.ColumnNames.Count > 0)
                text.AppendLine("表格列 / Columns: " + string.Join(", ", info.ColumnNames));
            if (info.Tags.Count > 0)
                foreach (KeyValuePair<string, string> tag in info.Tags)
                    text.AppendLine("标签 / Tag: " + tag.Key + " = " + tag.Value);
            RecordDetailTextBox.Text = text.ToString();
        }

        private void RecordGrid_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            BtnReadSelected_Click(sender, e);
        }

        private void BtnReadSelected_Click(object sender, RoutedEventArgs e)
        {
            if (_operator == null) { Log("请先打开 MRTA 文件 / Open a file first"); return; }
            if (RecordGrid.SelectedItem is not RecordRow row)
            {
                Log("请先选中一条记录 / Select a record first");
                return;
            }
            MrtaRecordInfo? info = _records.FirstOrDefault(r => string.Equals(r.Name, row.Name, StringComparison.Ordinal)
                && r.RecordType == row.Type);
            if (info != null) ReadRecord(info);
        }

        private void ReadRecord(MrtaRecordInfo info)
        {
            try
            {
                switch (info.RecordType)
                {
                    case MrtaRecordType.Curve:
                    case MrtaRecordType.Wave:
                    case MrtaRecordType.Array:
                        LoadCurveForPlot(info);
                        SelectCurveInList(info.Name);
                        MainTab.SelectedIndex = 1;
                        break;
                    case MrtaRecordType.Table:
                        ShowTable(info);
                        break;
                    case MrtaRecordType.Flow:
                        FlowNameTextBox.Text = info.Name;
                        FlowContentTextBox.Text = _operator!.ReadFlow(info.Name) ?? string.Empty;
                        MainTab.SelectedIndex = 3;
                        break;
                    case MrtaRecordType.SceneMetadata:
                        MetaNameTextBox.Text = info.Name;
                        MetaContentTextBox.Text = _operator!.ReadSceneMetadata(info.Name) ?? string.Empty;
                        MainTab.SelectedIndex = 3;
                        break;
                    case MrtaRecordType.CustomBinary:
                        byte[]? bytes = _operator!.ReadCustomBinary(info.Name);
                        RecordDetailTextBox.Text = "自定义二进制 / Custom binary: " + info.Name
                            + "，长度 " + (bytes == null ? 0 : bytes.Length) + " 字节"
                            + Environment.NewLine + HexPreview(bytes);
                        MainTab.SelectedIndex = 0;
                        break;
                    default:
                        Log("暂不支持读取该记录类型 / Unsupported record type: " + info.RecordType);
                        break;
                }
                Log("已读取 / Read: " + info.Name + " (" + info.RecordType + ")");
            }
            catch (Exception ex)
            {
                Log("读取异常 / Read error " + info.Name + ": " + ex.Message);
            }
        }

        private static string HexPreview(byte[]? bytes)
        {
            if (bytes == null || bytes.Length == 0) return "(空 / empty)";
            int count = Math.Min(160, bytes.Length);
            StringBuilder text = new StringBuilder();
            for (int i = 0; i < count; i++)
            {
                if (i > 0 && i % 16 == 0) text.AppendLine();
                text.Append(bytes[i].ToString("X2", CultureInfo.InvariantCulture)).Append(' ');
            }
            if (bytes.Length > count) text.AppendLine().Append("...（截断 / truncated）");
            return text.ToString();
        }

        private void ShowTable(MrtaRecordInfo info)
        {
            ITable? table = _operator!.ReadTable(info.Name);
            if (table == null) { Log("表格读取失败 / Table not found: " + info.Name); return; }
            List<ValueRow> rows = new List<ValueRow>();
            int rowCount = table.Columns.Count == 0 ? 0 : table.Columns[0].Length;
            for (int r = 0; r < rowCount && rows.Count < MaxPlotRows; r++)
            {
                float depth = table.Columns[0].Length > r ? table.Columns[0][r] : 0f;
                for (int c = 0; c < table.Columns.Count; c++)
                {
                    float value = table.Columns[c].Length > r ? table.Columns[c][r] : 0f;
                    rows.Add(new ValueRow(rows.Count, depth, c,
                        value.ToString("G6", CultureInfo.InvariantCulture)));
                }
            }
            ValueGrid.ItemsSource = rows;
            PlotSummaryTextBlock.Text = info.Name + " 表格：列名 " + string.Join(", ", table.ColumnNames)
                + "，行数 " + rowCount + "；Slice 列对应列序号";
            _current = null;
            MainTab.SelectedIndex = 1;
        }

        #endregion

        #region 绘图 / Plotting

        private void RefreshCurveList()
        {
            string filter = CurveFilterTextBox.Text == null ? string.Empty : CurveFilterTextBox.Text.Trim();
            List<MrtaRecordInfo> source = _curveRecords;
            if (filter.Length > 0)
                source = source.Where(r => r.Name.IndexOf(filter, StringComparison.OrdinalIgnoreCase) >= 0
                    || r.RecordType.ToString().IndexOf(filter, StringComparison.OrdinalIgnoreCase) >= 0).ToList();
            object? selected = CurveListBox.SelectedItem;
            CurveListBox.ItemsSource = source;
            if (selected != null && source.Contains(selected)) CurveListBox.SelectedItem = selected;
        }

        private void CurveFilterTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            RefreshCurveList();
        }

        private void SelectCurveInList(string name)
        {
            MrtaRecordInfo? info = CurveListBox.Items.OfType<MrtaRecordInfo>()
                .FirstOrDefault(r => string.Equals(r.Name, name, StringComparison.OrdinalIgnoreCase));
            if (info == null) return;
            _suppressCurveSelect = true;
            CurveListBox.SelectedItem = info;
            CurveListBox.ScrollIntoView(info);
            _suppressCurveSelect = false;
        }

        private void CurveListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (_suppressCurveSelect || CurveListBox.SelectedItem is not MrtaRecordInfo info) return;
            LoadCurveForPlot(info);
        }

        private void LoadCurveForPlot(MrtaRecordInfo info)
        {
            if (_operator == null) return;
            ICurve? curve;
            switch (info.RecordType)
            {
                case MrtaRecordType.Wave: curve = _operator.ReadWave(info.Name); break;
                case MrtaRecordType.Array: curve = _operator.ReadArray(info.Name); break;
                default: curve = _operator.ReadCurve(info.Name); break;
            }
            if (curve == null || curve.Values == null)
            {
                Log("曲线读取失败 / Curve not found: " + info.Name);
                return;
            }
            float[]? depths = info.RecordType == MrtaRecordType.Wave
                ? _operator.ReadWaveDepths(info.Name)
                : _operator.ReadCurveDepths(info.Name);
            if (depths == null || depths.Length != curve.DepthSampleCount)
                depths = BuildDepths(curve.TopDepth, curve.DepthSpacing, curve.DepthSampleCount);
            IWave? wave = curve as IWave;
            int slices = wave != null && wave.TimeSampleCount > 0 ? wave.TimeSampleCount : 1;
            if (curve is IArray array && array.ArrayCount > 1) slices *= array.ArrayCount;
            _current = new CurrentCurve
            {
                Name = curve.Name,
                Unit = curve.Unit,
                Values = curve.Values,
                Depths = depths,
                DepthCount = curve.DepthSampleCount,
                Slices = slices,
                TimeBegin = wave == null ? 1f : wave.TimeBegin,
                TimeSpacing = wave == null ? 1f : wave.TimeSpacing,
                RecordType = info.RecordType,
                SceneTag = info.SceneTag
            };
            SliceIndexTextBox.Text = "0";
            DrawCurrent();
        }

        private static float[] BuildDepths(float top, float spacing, int count)
        {
            float[] depths = new float[Math.Max(0, count)];
            for (int i = 0; i < depths.Length; i++) depths[i] = top + i * spacing;
            return depths;
        }

        private void BtnDraw_Click(object sender, RoutedEventArgs e)
        {
            if (_current == null)
            {
                Log("请先选择曲线 / Select a curve first");
                return;
            }
            DrawCurrent();
        }

        private void DrawCurrent()
        {
            if (_current == null) return;
            if (ViewModeComboBox.SelectedIndex == 1 && _current.Slices > 1) DrawHeatMap();
            else DrawLine();
        }

        private void DrawLine()
        {
            CurrentCurve c = _current!;
            int slice = ParseInt(SliceIndexTextBox.Text, 0);
            if (slice < 0 || slice >= c.Slices) slice = 0;
            LineSeries series = new LineSeries { Title = c.Name + " [slice " + slice + "]" };
            int invalid = 0;
            int step = Math.Max(1, (int)Math.Ceiling(c.DepthCount / (double)MaxPlotRows));
            for (int d = 0; d < c.DepthCount; d += step)
            {
                int index = d * c.Slices + slice;
                if (index >= c.Values.Length) break;
                float value = c.Values[index];
                if (!IsPlotValue(value)) { invalid++; continue; }
                series.Points.Add(new DataPoint(value, c.Depths[d]));
            }
            PlotModel model = new PlotModel { Title = c.Name + " | " + c.RecordType + " | " + c.SceneTag };
            model.Axes.Add(new LinearAxis { Position = AxisPosition.Bottom, Title = "数值 / Value (" + c.Unit + ")" });
            model.Axes.Add(new LinearAxis { Position = AxisPosition.Left, Title = "深度 / Depth (m)",
                Minimum = c.Depths.Length > 0 ? c.Depths[0] : 0,
                Maximum = c.Depths.Length > 0 ? c.Depths[c.Depths.Length - 1] : 1,
                StartPosition = 1, EndPosition = 0 });
            model.Series.Add(series);
            CurvePlot.Model = model;
            FillValueGrid(slice);
            PlotSummaryTextBlock.Text = c.Name + " | 一维曲线 | 深度 " + c.DepthCount + " 点 × 切片 "
                + c.Slices + " | 绘制 " + series.Points.Count + " 点，跳过 " + invalid
                + " | 时间 " + c.TimeBegin.ToString("G4", CultureInfo.InvariantCulture) + " + n×"
                + c.TimeSpacing.ToString("G4", CultureInfo.InvariantCulture);
        }

        private void DrawHeatMap()
        {
            CurrentCurve c = _current!;
            int depthStep = Math.Max(1, (int)Math.Ceiling(c.DepthCount / (double)MaxHeatDepth));
            int sliceStep = Math.Max(1, (int)Math.Ceiling(c.Slices / (double)MaxHeatSlices));
            int shownDepth = (c.DepthCount + depthStep - 1) / depthStep;
            int shownSlices = (c.Slices + sliceStep - 1) / sliceStep;
            double[,] data = new double[shownSlices, shownDepth];
            List<double> valid = new List<double>();
            int invalid = 0;
            for (int d = 0; d < shownDepth; d++)
            {
                int srcDepth = Math.Min(c.DepthCount - 1, d * depthStep);
                for (int s = 0; s < shownSlices; s++)
                {
                    int srcSlice = Math.Min(c.Slices - 1, s * sliceStep);
                    int src = srcDepth * c.Slices + srcSlice;
                    float value = src < c.Values.Length ? c.Values[src] : float.NaN;
                    if (IsPlotValue(value)) { data[s, d] = value; valid.Add(value); }
                    else { data[s, d] = double.NaN; invalid++; }
                }
            }
            double min = 0, max = 1;
            if (valid.Count > 0)
            {
                valid.Sort();
                min = valid[Math.Min(valid.Count - 1, (int)(0.02 * (valid.Count - 1)))];
                max = valid[Math.Max(0, (int)(0.98 * (valid.Count - 1)))];
                if (max - min < 1e-9) { min -= 1; max += 1; }
            }
            double y0 = c.Depths.Length > 0 ? c.Depths[0] : 0;
            double y1 = c.Depths.Length > 0
                ? c.Depths[Math.Min(c.Depths.Length - 1, (shownDepth - 1) * depthStep)] : 1;
            if (y1 - y0 < 1e-9) y1 = y0 + 1;
            PlotModel model = new PlotModel { Title = c.Name + " | 热力图 HeatMap | " + c.SceneTag };
            model.Axes.Add(new LinearAxis { Position = AxisPosition.Bottom, Title = "切片 / Slice（步长 " + sliceStep + "）" });
            model.Axes.Add(new LinearAxis { Position = AxisPosition.Left, Title = "深度 / Depth (m)",
                Minimum = y0, Maximum = y1, StartPosition = 1, EndPosition = 0 });
            model.Axes.Add(new LinearColorAxis { Position = AxisPosition.Right,
                Title = "数值 / Value (" + c.Unit + ")", Palette = OxyPalettes.Jet(128),
                Minimum = min, Maximum = max });
            model.Series.Add(new HeatMapSeries
            {
                X0 = 0, X1 = shownSlices - 1, Y0 = y0, Y1 = y1,
                Data = data, Interpolate = true
            });
            CurvePlot.Model = model;
            FillValueGrid(-1);
            PlotSummaryTextBlock.Text = c.Name + " | 热力图 " + shownDepth + " 深度点 × " + shownSlices
                + " 切片（原 " + c.DepthCount + " × " + c.Slices + "）| 色彩 " + min.ToString("G4", CultureInfo.InvariantCulture)
                + "~" + max.ToString("G4", CultureInfo.InvariantCulture) + " | 跳过 " + invalid;
            Log("热力图 / HeatMap: " + c.Name + "，" + shownDepth + "×" + shownSlices
                + "，跳过 " + invalid + " 个空值/非法值");
        }

        private void FillValueGrid(int slice)
        {
            CurrentCurve c = _current!;
            List<ValueRow> rows = new List<ValueRow>();
            int step = Math.Max(1, (int)Math.Ceiling(c.DepthCount / (double)MaxPlotRows));
            for (int d = 0; d < c.DepthCount; d += step)
            {
                if (slice >= 0)
                {
                    int index = d * c.Slices + slice;
                    if (index >= c.Values.Length) break;
                    rows.Add(new ValueRow(rows.Count, c.Depths[d], slice,
                        c.Values[index].ToString("G6", CultureInfo.InvariantCulture)));
                }
                else
                {
                    for (int s = 0; s < c.Slices && rows.Count < MaxPlotRows; s++)
                    {
                        int index = d * c.Slices + s;
                        if (index >= c.Values.Length) break;
                        rows.Add(new ValueRow(rows.Count, c.Depths[d], s,
                            c.Values[index].ToString("G6", CultureInfo.InvariantCulture)));
                    }
                }
            }
            ValueGrid.ItemsSource = rows;
        }

        private static bool IsPlotValue(float value)
        {
            return !float.IsNaN(value) && !float.IsInfinity(value)
                && value > -9999f && Math.Abs(value) < 1e12f;
        }

        #endregion

        #region 写入 / Writing

        private void BtnWriteDemo_Click(object sender, RoutedEventArgs e)
        {
            string path = WriteTargetTextBox.Text;
            if (string.IsNullOrWhiteSpace(path))
            {
                SaveFileDialog dialog = new SaveFileDialog { Filter = "MRTA 文件 (*.mrta)|*.mrta", FileName = "MRTA写测试.mrta" };
                if (dialog.ShowDialog() != true) return;
                path = dialog.FileName;
                WriteTargetTextBox.Text = path;
            }
            string summary = WriteDemoForTest(path);
            WriteResultTextBox.Text = summary;
            if (File.Exists(path)) OpenForTest(path);
            Log("演示文件写入完成 / Demo file written: " + path);
        }

        /// <summary>
        /// 写入覆盖一维/二维/阵列/表格/Flow/场景元数据/显式深度/二进制的演示文件，并回读统计。
        /// Writes a demo MRTA file covering all record types and scene markers, then reopens it for statistics.
        /// </summary>
        public string WriteDemoForTest(string path)
        {
            StringBuilder result = new StringBuilder();
            if (string.IsNullOrWhiteSpace(path)) return "目标文件名不能为空 / Target path is empty";
            string? dir = Path.GetDirectoryName(Path.GetFullPath(path));
            if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir)) Directory.CreateDirectory(dir);

            using (MRTAOperator op = new MRTAOperator())
            {
                LoggingDataOperationResult created = op.CreateFile(path, Password);
                if (created.IsFailure) return "创建失败 / Create failed: " + created.ErrorMessage;

                // 场景 1：常规测井，一维曲线
                op.SetSceneInfo(MrtaSceneKind.GeneralLogging, "常规测井演示", "一维曲线与二维波形");
                float[] depths = new float[40];
                float[] gamma = new float[40];
                for (int i = 0; i < depths.Length; i++)
                {
                    depths[i] = 1000f + 0.25f * i;
                    gamma[i] = 60f + 18f * (float)Math.Sin(i * 0.35);
                }
                Append(op.WriteCurve(new BaseCurve("GR", "API", 1000f, 1009.75f, 0.25f, 40, 1,
                    gamma, LoggingDataType.Curve, "m")), result, "一维曲线 GR");
                Append(op.WriteCurveValue("RES", "ohm.m", gamma.Select(v => v / 10f).ToArray(),
                    1000f, 1009.75f), result, "一维曲线 RES");

                float[] waveValues = new float[24 * 16];
                for (int d = 0; d < 24; d++)
                    for (int t = 0; t < 16; t++)
                        waveValues[d * 16 + t] = 200f * (float)Math.Exp(-t / 5.0) * (1f + 0.1f * (float)Math.Sin(d));
                BaseCurve wave = new BaseCurve("T2Dist", "ms", 1000f, 1011.5f, 0.5f, 24, 16,
                    waveValues, LoggingDataType.Wave, "m") { TimeBegin = 0.5f, TimeSpacing = 0.5f };
                Append(op.WriteWave(wave), result, "二维波形 T2Dist (24×16)");

                float[] arrayValues = new float[12 * 2 * 8];
                for (int i = 0; i < arrayValues.Length; i++) arrayValues[i] = (float)Math.Sin(i * 0.21) * 50f;
                BaseCurve array = new BaseCurve("ARRAY", "mV", 1000f, 1011f, 1f, 12, 8,
                    arrayValues, LoggingDataType.Array, "m") { ArrayCount = 2, TimeBegin = 0.2f, TimeSpacing = 0.4f };
                Append(op.WriteArray(array), result, "阵列 ARRAY (12×2×8)");

                float[] indexColumn = Enumerable.Range(0, 40).Select(i => (float)i).ToArray();
                Append(op.WriteTable(new MrtaTable("TAB", new[] { "Index", "GR" },
                    new[] { indexColumn, gamma })), result, "数值表 TAB");

                Append(op.WriteFlow("PARAMS", "Scanner=MRTA-Lab\nTR=200ms\nTE=0.5ms"), result, "流参数 PARAMS");

                // 场景 2：实验室核磁测量
                op.SetSceneInfo(MrtaSceneKind.LabNmMeasurement, "实验室核磁", "Hamilton 交流receiver");
                Append(op.WriteSceneMetadata("ACQ", "TR=200ms; TE=0.5ms; NS=32"), result, "场景元数据 ACQ");

                // 场景 3：模拟仿真核磁，显式深度一维曲线
                op.SetSceneInfo(MrtaSceneKind.SimulationNmMeasurement, "仿真核磁", "非等间距深度");
                float[] simDepths = { 1000f, 1000.2f, 1000.7f, 1001.5f, 1002.6f, 1004f };
                float[] simValues = { 12f, 15f, 19f, 17f, 25f, 30f };
                Append(op.WriteCurveWithDepths("SIM_T2", "ms", simDepths, simValues, "m"),
                    result, "显式深度曲线 SIM_T2");

                // 场景 4：井场核磁扫描，显式深度二维曲线
                op.SetSceneInfo(MrtaSceneKind.FieldNmScan, "井场扫描", "井场回波串");
                float[] scanDepths = { 1200f, 1200.4f, 1201.1f, 1202f, 1203.2f };
                float[] scanValues = new float[5 * 8];
                for (int i = 0; i < scanValues.Length; i++) scanValues[i] = 100f - i * 3f;
                Append(op.WriteWaveWithDepths("SCAN_ECHO", "mV", scanDepths, scanValues, 8,
                    0.1f, 0.5f, "m"), result, "显式深度波形 SCAN_ECHO (5×8)");

                Append(op.WriteCustomBinary("RAW_ECHO", Encoding.UTF8.GetBytes("MRT&A Lab raw echo block")),
                    result, "自定义二进制 RAW_ECHO");

                op.SetSceneInfo(MrtaSceneKind.GeneralLogging, "MRTA 演示文件", "覆盖四类场景记录");
                op.CloseFile();
            }

            using (MRTAOperator verify = new MRTAOperator())
            {
                LoggingDataOperationResult opened = verify.OpenFile(path, Password);
                if (opened.IsFailure) return result + "回读失败 / Reopen failed: " + opened.ErrorMessage;
                List<MrtaRecordInfo> infos = verify.GetRecordInfos();
                result.AppendLine("回读记录 / Records: " + infos.Count);
                foreach (IGrouping<MrtaRecordType, MrtaRecordInfo> group in infos.GroupBy(i => i.RecordType))
                    result.AppendLine("  " + group.Key + ": " + group.Count() + " 条");
                result.AppendLine("场景 / Scenes: " + string.Join(", ",
                    infos.Select(i => i.SceneTag.ToString()).Distinct()));
                result.AppendLine("文件长度 / File length: " + new FileInfo(path).Length + " 字节");
            }
            return result.ToString();
        }

        private void BtnVerifyDemo_Click(object sender, RoutedEventArgs e)
        {
            string path = WriteTargetTextBox.Text;
            if (string.IsNullOrWhiteSpace(path) || !File.Exists(path))
            {
                Log("演示文件不存在 / Demo file not found: " + path);
                return;
            }
            using MRTAOperator op = new MRTAOperator();
            LoggingDataOperationResult opened = op.OpenFile(path, Password);
            if (opened.IsFailure) { Log("回读失败 / Reopen failed: " + opened.ErrorMessage); return; }
            List<MrtaRecordInfo> infos = op.GetRecordInfos();
            StringBuilder text = new StringBuilder();
            text.AppendLine("回读验证 / Reopen verification: " + path);
            text.AppendLine("记录数 / Records: " + infos.Count);
            foreach (MrtaRecordInfo info in infos)
                text.AppendLine("  " + info.Name + " | " + info.RecordType + " | " + info.SceneTag
                    + " | " + info.DepthSampleCount + "×" + info.TimeSampleCount
                    + " | 深度模式 " + info.DepthMode);
            WriteResultTextBox.Text = text.ToString();
            Log("回读验证完成 / Verification done: " + infos.Count + " 条记录");
        }

        private void BtnCommitWrite_Click(object sender, RoutedEventArgs e)
        {
            if (_operator == null) { Log("请先打开或新建 MRTA 文件 / Open or create a file first"); return; }
            string name = WriteNameTextBox.Text?.Trim() ?? string.Empty;
            if (name.Length == 0) { Log("请填写写入名称 / Enter a record name"); return; }
            int count = Math.Max(1, ParseInt(WriteCountTextBox.Text, 32));
            int slices = Math.Max(1, ParseInt(WriteSliceTextBox.Text, 4));
            float top = ParseFloat(WriteTopTextBox.Text, 1000f);
            float bottom = ParseFloat(WriteBottomTextBox.Text, top + count - 1);
            string unit = WriteUnitTextBox.Text ?? string.Empty;
            string text = WriteTextTextBox.Text ?? string.Empty;
            float[] values = new float[count];
            for (int i = 0; i < values.Length; i++) values[i] = 50f + 20f * (float)Math.Sin(i * 0.4);

            LoggingDataOperationResult result;
            switch (WriteTypeComboBox.SelectedIndex)
            {
                case 1: // 二维波形
                    float[] wave = new float[count * slices];
                    for (int i = 0; i < wave.Length; i++) wave[i] = values[i / slices] + i % slices;
                    result = _operator.WriteWaveValue(name, unit, wave, slices, top, bottom);
                    break;
                case 2: // 阵列
                    float[] array = new float[count * slices];
                    for (int i = 0; i < array.Length; i++) array[i] = values[i / slices] - i % slices;
                    result = _operator.WriteArrayValue(name, unit, array, 2, slices, top, bottom);
                    break;
                case 3: // 数值表
                    float[] indices = Enumerable.Range(0, count).Select(i => (float)i).ToArray();
                    result = _operator.WriteTable(new MrtaTable(name, new[] { "Index", "Value" },
                        new[] { indices, values }));
                    break;
                case 4: result = _operator.WriteFlow(name, text); break;
                case 5: result = _operator.WriteSceneMetadata(name, text); break;
                case 6: // 显式深度曲线
                    float[] depths = new float[count];
                    for (int i = 0; i < depths.Length; i++) depths[i] = top + i + (i > 0 ? 0.1f * i : 0f);
                    result = _operator.WriteCurveWithDepths(name, unit, depths, values, "m");
                    break;
                case 7: result = _operator.WriteCustomBinary(name, Encoding.UTF8.GetBytes(text)); break;
                default: result = _operator.WriteCurveValue(name, unit, values, top, bottom); break;
            }
            if (result.IsFailure) { Log("写入失败 / Write failed: " + result.ErrorMessage); return; }
            string path = _operator.GetFileName();
            _operator.CloseFile();
            _operator = null;
            Log("已写入并落盘 / Written: " + name);
            if (File.Exists(path)) OpenForTest(path);
        }

        private static void Append(LoggingDataOperationResult result, StringBuilder text, string label)
        {
            text.AppendLine((result.IsFailure ? "失败 FAIL " : "成功 PASS ") + label
                + (result.IsFailure ? "：" + result.ErrorMessage : string.Empty));
        }

        #endregion

        #region 场景与流 / Scene and Flow

        private void BtnRefreshFlow_Click(object sender, RoutedEventArgs e)
        {
            RefreshFlows();
        }

        private void RefreshFlows()
        {
            if (_operator == null) { FlowListBox.ItemsSource = null; return; }
            List<string> flows = _operator.GetFlowNameList();
            FlowListBox.ItemsSource = flows;
            Log("流参数 / Flows: " + flows.Count + " 项");
        }

        private void FlowListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (_operator == null || FlowListBox.SelectedItem is not string name) return;
            FlowNameTextBox.Text = name;
            FlowContentTextBox.Text = _operator.ReadFlow(name) ?? string.Empty;
        }

        private void BtnReadFlow_Click(object sender, RoutedEventArgs e)
        {
            if (_operator == null) { Log("请先打开 MRTA 文件 / Open a file first"); return; }
            string name = FlowNameTextBox.Text?.Trim() ?? string.Empty;
            string? content = _operator.ReadFlow(name);
            FlowContentTextBox.Text = content ?? string.Empty;
            Log(content == null ? "流不存在 / Flow not found: " + name : "已读取流 / Read flow: " + name);
        }

        private void BtnWriteFlow_Click(object sender, RoutedEventArgs e)
        {
            if (_operator == null) { Log("请先打开 MRTA 文件 / Open a file first"); return; }
            string name = FlowNameTextBox.Text?.Trim() ?? string.Empty;
            LoggingDataOperationResult result = _operator.WriteFlow(name, FlowContentTextBox.Text ?? string.Empty);
            Log(result.IsFailure ? "写入流失败 / Flow write failed: " + result.ErrorMessage
                : "已写入流 / Flow written: " + name + "（关闭文件后落盘）");
            if (!result.IsFailure) RefreshFlows();
        }

        private void BtnReadMeta_Click(object sender, RoutedEventArgs e)
        {
            if (_operator == null) { Log("请先打开 MRTA 文件 / Open a file first"); return; }
            string name = MetaNameTextBox.Text?.Trim() ?? string.Empty;
            string? content = _operator.ReadSceneMetadata(name);
            MetaContentTextBox.Text = content ?? string.Empty;
            Log(content == null ? "元数据不存在 / Metadata not found: " + name
                : "已读取元数据 / Read metadata: " + name);
        }

        private void BtnWriteMeta_Click(object sender, RoutedEventArgs e)
        {
            if (_operator == null) { Log("请先打开 MRTA 文件 / Open a file first"); return; }
            string name = MetaNameTextBox.Text?.Trim() ?? string.Empty;
            LoggingDataOperationResult result = _operator.WriteSceneMetadata(name, MetaContentTextBox.Text ?? string.Empty);
            Log(result.IsFailure ? "写入元数据失败 / Metadata write failed: " + result.ErrorMessage
                : "已写入元数据 / Metadata written: " + name + "（关闭文件后落盘）");
        }

        #endregion

        #region 格式转换 / Format conversion

        private void TargetFormatComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateCapability();
        }

        private void UpdateCapability()
        {
            if (CapabilityTextBlock == null || TargetFormatComboBox == null) return;
            string format = (TargetFormatComboBox.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "DLIS";
            CapabilityTextBlock.Text = FormatConversionEngine.CapabilityText(format);
        }

        private void BtnSelectTarget_Click(object sender, RoutedEventArgs e)
        {
            string format = (TargetFormatComboBox.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "DLIS";
            SaveFileDialog dialog = new SaveFileDialog
            {
                Filter = format + " 文件 (*." + format.ToLowerInvariant() + ")|*." + format.ToLowerInvariant(),
                FileName = string.IsNullOrWhiteSpace(TargetPathTextBox.Text) ? "MRTA转换." + format.ToLowerInvariant() : TargetPathTextBox.Text
            };
            if (dialog.ShowDialog() == true) TargetPathTextBox.Text = dialog.FileName;
        }

        private void BtnConvert_Click(object sender, RoutedEventArgs e)
        {
            string format = (TargetFormatComboBox.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "DLIS";
            string target = TargetPathTextBox.Text;
            if (string.IsNullOrWhiteSpace(target))
            {
                Log("请先选择目标文件 / Select a target file first");
                return;
            }
            ConversionResult result = ConvertForTest(format, target, ChkVerify.IsChecked == true);
            ConvertResultTextBox.Text = "成功 / Success: " + result.Success + Environment.NewLine
                + result.Message + Environment.NewLine
                + "曲线 / Curves: 写入 " + result.WrittenCurves + "，跳过 " + result.SkippedCurves
                + "，空 " + result.EmptyCurves + "，失败 " + result.FailedCurves + Environment.NewLine
                + "参数 / Flows: 写入 " + result.WrittenFlows + "，跳过 " + result.SkippedFlows
                + "，失败 " + result.FailedFlows + Environment.NewLine
                + "采样点 / Points: " + result.WrittenPoints + "；回读校验 / Verified: " + result.Verified;
        }

        /// <summary>以当前 MRTA 文件为源转换到目标格式；供自动化冒烟测试调用 / Converts the open MRTA file.</summary>
        internal ConversionResult ConvertForTest(string targetFormat, string targetPath, bool verify)
        {
            if (_operator == null)
            {
                Log("请先打开 MRTA 文件 / Open an MRTA file first");
                return new ConversionResult { Message = "未打开 MRTA 文件 / No MRTA file is open" };
            }
            string source = FilePathTextBox.Text;
            using FormatConversionEngine engine = new FormatConversionEngine();
            engine.Load(source, Log);
            engine.RefreshSupport(targetFormat);
            ConversionResult result = engine.Convert(targetFormat, targetPath, verify, Log);
            Log("转换结束 / Conversion: " + result.Message);
            return result;
        }

        private void BtnOpenConverter_Click(object sender, RoutedEventArgs e)
        {
            FormatConvertWindow window = new FormatConvertWindow
            {
                Owner = this,
                WindowStartupLocation = WindowStartupLocation.CenterOwner
            };
            window.Show();
        }

        #endregion

        #region 日志与工具 / Log and helpers

        private void Log(string message)
        {
            LogList.Items.Insert(0, "[" + DateTime.Now.ToString("HH:mm:ss") + "] " + message);
            while (LogList.Items.Count > 500) LogList.Items.RemoveAt(LogList.Items.Count - 1);
        }

        private void BtnClearLog_Click(object sender, RoutedEventArgs e)
        {
            LogList.Items.Clear();
        }

        private static int ParseInt(string? text, int fallback)
        {
            return int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out int value) ? value : fallback;
        }

        private static float ParseFloat(string? text, float fallback)
        {
            return float.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out float value) ? value : fallback;
        }

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            _operator?.Dispose();
            _operator = null;
            _experimentStore?.Dispose();
            _experimentStore = null;
        }

        #endregion

        /// <summary>
        /// MRT&A Lab 磁共振技术与应用实验室
        /// 记录列表展示行 / Display row for the record overview grid.
        /// </summary>
        private sealed class RecordRow
        {
            public RecordRow(MrtaRecordInfo info)
            {
                Name = info.Name;
                Type = info.RecordType;
                RecordTypeText = info.RecordType.ToString();
                DataTypeText = info.DataType.ToString();
                SceneText = info.SceneTag.ToString();
                DepthModeText = info.DepthMode.ToString();
                CompressionText = info.Compression.ToString();
                Unit = info.Unit;
                TopDepth = info.TopDepth;
                BottomDepth = info.BottomDepth;
                DepthSampleCount = info.DepthSampleCount;
                TimeSampleCount = info.TimeSampleCount;
                ArrayCount = info.ArrayCount;
                ValueCount = info.ValueCount;
            }

            public string Name { get; }
            public MrtaRecordType Type { get; }
            public string RecordTypeText { get; }
            public string DataTypeText { get; }
            public string SceneText { get; }
            public string DepthModeText { get; }
            public string CompressionText { get; }
            public string Unit { get; }
            public float TopDepth { get; }
            public float BottomDepth { get; }
            public int DepthSampleCount { get; }
            public int TimeSampleCount { get; }
            public int ArrayCount { get; }
            public int ValueCount { get; }
        }

        /// <summary>
        /// MRT&A Lab 磁共振技术与应用实验室
        /// 数值表展示行 / Display row for the value grid.
        /// </summary>
        private sealed class ValueRow
        {
            public ValueRow(int index, double depth, int slice, string valueText)
            {
                Index = index;
                Depth = depth;
                Slice = slice;
                ValueText = valueText;
            }

            public int Index { get; }
            public double Depth { get; }
            public int Slice { get; }
            public string ValueText { get; }
        }

        /// <summary>
        /// MRT&A Lab 磁共振技术与应用实验室
        /// 当前曲线的展平快照 / Flattened snapshot of the currently selected curve.
        /// </summary>
        private sealed class CurrentCurve
        {
            public string Name { get; set; } = string.Empty;
            public string Unit { get; set; } = string.Empty;
            public float[] Values { get; set; } = Array.Empty<float>();
            public float[] Depths { get; set; } = Array.Empty<float>();
            public int DepthCount { get; set; }
            public int Slices { get; set; } = 1;
            public float TimeBegin { get; set; }
            public float TimeSpacing { get; set; }
            public MrtaRecordType RecordType { get; set; }
            public MrtaSceneKind SceneTag { get; set; }
        }
    }
}
