using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;
using Mrta.BaseAL.CoreLab;
using Mrta.BaseIO.Base;
using Mrta.BaseIO.Lab.NIUMAG;
using Mrta.BaseIO.MRTAIO;
using Mrta.BasePar.Echo;
using Mrta.BasePar.Inversion.NMR2D;
using Mrta.NMRStudio.PlotTests;

namespace Mrta.NMRStudio.ApplyModules.Lab
{
    /// <summary>
    /// MRT&amp;A Lab 磁共振技术与应用实验室
    /// 二维核磁实验数据处理窗口：加载原始数据或 MRTA 结果 → 参数编辑 → 二维反演 →
    /// 回波拟合与二维谱双标签显示；结果可保存/恢复到 MRTA。
    /// </summary>
    /// <remarks>2026-12-16 重构。反演算法 T2T1Inversion；MRTA 存取 MrtaT2DResultStore。</remarks>
    public partial class LabT2DProcessWindow : Window
    {
        private UserPars_NMR2D_Invresion_T2T1? _model;
        private bool _isIR;
        private bool _inverted;
        private bool _isMrtaSource;
        private string _currentPath = string.Empty;

        public LabT2DProcessWindow()
        {
            InitializeComponent();
            EchoView.Mode = NMR2DHeatMapView.ViewMode.EchoCurve;   // 回波页：主图独占，无说明区
            MapView.Mode = NMR2DHeatMapView.ViewMode.Spectrum;     // 图谱页：主谱左下 + 双投影 + 信息右上
        }

        private void DataTypeComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // InitializeComponent 期间 SelectedIndex=0 触发，此时其它控件尚未生成
            if (DataPathTextBox == null || EchoView == null || MapView == null || StatusTextBlock == null) return;
            _isIR = DataTypeComboBox.SelectedIndex == 1;
            DataFileLabel.Text = _isIR ? "ircp 文件" : "srcp 文件";
            ResetState();
            StatusTextBlock.Text = "已切换：" + (DataTypeComboBox.SelectedItem as ComboBoxItem)?.Content;
        }

        private void ResetState()
        {
            DataPathTextBox.Text = string.Empty;
            _model = null; _inverted = false; _isMrtaSource = false; _currentPath = string.Empty;
            EchoView.Clear(); MapView.Clear();
            EchoDataGrid.ItemsSource = null;
            ResultTextBlock.Text = "尚未反演。";
        }

        private void BtnBrowse_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog
            {
                Title = "选择二维核磁原始数据",
                Filter = _isIR ? "ircp 文件 (*.ircp)|*.ircp|所有文件 (*.*)|*.*"
                               : "srcp 文件 (*.srcp)|*.srcp|所有文件 (*.*)|*.*"
            };
            if (dlg.ShowDialog() == true)
            {
                DataPathTextBox.Text = dlg.FileName;
                LoadRawData(dlg.FileName);
            }
        }

        private void BtnBrowseMrta_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog
            {
                Title = "加载 MRTA 二维反演结果",
                Filter = "MRTA 工区 (*.mrta)|*.mrta|所有文件 (*.*)|*.*"
            };
            if (dlg.ShowDialog() == true) LoadMrtaResult(dlg.FileName);
        }

        /// <summary>加载原始数据并显示回波曲线 / Loads raw data and plots echoes.</summary>
        private void LoadRawData(string path)
        {
            try
            {
                if (_isIR)
                {
                    var ir = NiumagT2T1IO.ReadAsIr2D(path);
                    _model = ir;
                    StatusTextBlock.Text = string.Format(CultureInfo.InvariantCulture,
                        "IR 数据已加载：{0} 组 × {1} 点。", ir.EchoList.Count, ir.EchoList[0].NoE);
                }
                else
                {
                    var sr = NiumagT2T1IO.ReadAsSr2D(path);
                    _model = sr;
                    StatusTextBlock.Text = string.Format(CultureInfo.InvariantCulture,
                        "SR 数据已加载：{0} 组 × {1} 点。", sr.EchoList.Count, sr.EchoList[0].NoE);
                }
                _currentPath = path;
                _inverted = false;
                _isMrtaSource = false;
                ResultTextBlock.Text = "尚未反演。";
                // 新加载的原始数据：统一默认布点 64（反演布点 16）、边界 0.01~10000、起始时间 0.1ms
                _model.T2Min = 0.01f; _model.T2Max = 10000f;
                _model.T1Min = 0.01f; _model.T1Max = 10000f;
                _model.T2NoCount = 64; _model.T2NoC = 16;
                _model.T1NoCount = 64; _model.T1NoC = 16;
                if (_model.StartEchoTime_ALL <= 0) _model.StartEchoTime_ALL = 0.1;
                foreach (EchoPars echo in _model.EchoList) echo.EchoStartTime = 0.1f;
                SyncParamsFromModel();     // 模型参数 → 界面
                EchoDataGrid.ItemsSource = _model.EchoList;
                PlotEchoes();              // 加载后显示回波曲线
            }
            catch (Exception ex)
            {
                StatusTextBlock.Text = "加载失败：" + ex.Message;
                MessageBox.Show(ex.ToString(), "加载失败", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>加载 MRTA 结果：恢复回波、二维谱、参数 / Loads MRTA result.</summary>
        private void LoadMrtaResult(string path)
        {
            try
            {
                MrtaT2DResultStore store = new MrtaT2DResultStore();
                UserPars_NMR2D_Invresion_T2T1? model = store.Load(path, out bool isIR, out string message);
                if (model == null)
                {
                    MessageBox.Show(message, "加载失败", MessageBoxButton.OK, MessageBoxImage.Error);
                    StatusTextBlock.Text = message;
                    return;
                }
                _model = model;
                _isIR = isIR;
                DataTypeComboBox.SelectedIndex = isIR ? 1 : 0;
                DataFileLabel.Text = isIR ? "ircp 文件" : "srcp 文件";
                DataPathTextBox.Text = path;
                _currentPath = path;
                _isMrtaSource = true;
                _inverted = model.Map2D_Data != null && model.Map2D_Data.Length > 0;
                SyncParamsFromModel();
                EchoDataGrid.ItemsSource = model.EchoList;
                PlotEchoes();
                if (_inverted) PlotSpectrum();
                ResultTextBlock.Text = message;
                StatusTextBlock.Text = "MRTA 结果已加载：" + message;
            }
            catch (Exception ex)
            {
                StatusTextBlock.Text = "加载 MRTA 失败：" + ex.Message;
                MessageBox.Show(ex.ToString(), "加载失败", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>模型参数同步到界面 / Syncs model parameters to UI.</summary>
        private void SyncParamsFromModel()
        {
            if (_model == null) return;
            T2MinTextBox.Text = Num(_model.T2Min);
            T2MaxTextBox.Text = Num(_model.T2Max);
            // 布点数（用户可改）与反演布点（=布点数/4，自动）统一口径
            int t2Bins = _model.T2NoCount > 0 ? _model.T2NoCount : Math.Max(4, _model.T2NoC * 4);
            int t1Bins = _model.T1NoCount > 0 ? _model.T1NoCount : Math.Max(4, _model.T1NoC * 4);
            T2NoCountTextBox.Text = t2Bins.ToString(CultureInfo.InvariantCulture);
            T2NoCTextBox.Text = Math.Max(1, t2Bins / 4).ToString(CultureInfo.InvariantCulture);
            T1MinTextBox.Text = Num(_model.T1Min);
            T1MaxTextBox.Text = Num(_model.T1Max);
            T1NoCountTextBox.Text = t1Bins.ToString(CultureInfo.InvariantCulture);
            T1NoCTextBox.Text = Math.Max(1, t1Bins / 4).ToString(CultureInfo.InvariantCulture);
            AlfaTextBox.Text = Num(_model.Alfa);
            IsReSampleCheckBox.IsChecked = _model.IsReSample_ALL;
            ReSampleNoTextBox.Text = _model.ReSampleNo_ALL.ToString(CultureInfo.InvariantCulture);
            ReSampleAllTextBox.Text = _model.ReSampleNo_ALL.ToString(CultureInfo.InvariantCulture);
            StartEchoTimeTextBox.Text = Num((float)(_model.StartEchoTime_ALL > 0 ? _model.StartEchoTime_ALL : 0.1));
        }

        /// <summary>界面参数写入模型 / Applies UI parameters to model.</summary>
        private void ApplyParamsToModel()
        {
            if (_model == null) return;
            _model.T2Min = PF(T2MinTextBox.Text, _model.T2Min);
            _model.T2Max = PF(T2MaxTextBox.Text, _model.T2Max);
            _model.T2NoCount = PI(T2NoCountTextBox.Text, _model.T2NoCount);
            _model.T2NoC = Math.Max(1, _model.T2NoCount / 4);   // 反演布点自动 = 布点数/4
            _model.T1Min = PF(T1MinTextBox.Text, _model.T1Min);
            _model.T1Max = PF(T1MaxTextBox.Text, _model.T1Max);
            _model.T1NoCount = PI(T1NoCountTextBox.Text, _model.T1NoCount);
            _model.T1NoC = Math.Max(1, _model.T1NoCount / 4);
            _model.Alfa = PF(AlfaTextBox.Text, _model.Alfa);
            _model.IsReSample_ALL = IsReSampleCheckBox.IsChecked == true;
            _model.ReSampleNo_ALL = PI(ReSampleNoTextBox.Text, _model.ReSampleNo_ALL);
            _model.StartEchoTime_ALL = PD(StartEchoTimeTextBox.Text, _model.StartEchoTime_ALL);
            EchoDataGrid.CommitEdit(DataGridEditingUnit.Row, true);
        }

        /// <summary>布点数变化时自动计算反演布点数（反演布点 = 布点数 / 4）。</summary>
        private void BinCountTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (T2NoCTextBox == null || T1NoCTextBox == null ||
                T2NoCountTextBox == null || T1NoCountTextBox == null) return;
            int t2 = PI(T2NoCountTextBox.Text, 64);
            int t1 = PI(T1NoCountTextBox.Text, 64);
            T2NoCTextBox.Text = Math.Max(1, t2 / 4).ToString(CultureInfo.InvariantCulture);
            T1NoCTextBox.Text = Math.Max(1, t1 / 4).ToString(CultureInfo.InvariantCulture);
        }

        private void BtnSetAllStart_Click(object sender, RoutedEventArgs e)
        {
            if (_model?.EchoList == null) return;
            float t = PF(StartEchoTimeTextBox.Text, 0.1f);
            int re = PI(ReSampleAllTextBox.Text, 100);
            // 全置：所有回波的起始反演时间 + 重采样点数统一设定
            foreach (EchoPars echo in _model.EchoList)
            {
                echo.EchoStartTime = t;
                echo.ReSampleNo = re;
            }
            _model.IsReSample_ALL = true;
            IsReSampleCheckBox.IsChecked = true;
            ReSampleNoTextBox.Text = re.ToString(CultureInfo.InvariantCulture);
            EchoDataGrid.ItemsSource = null;
            EchoDataGrid.ItemsSource = _model.EchoList;
            StatusTextBlock.Text = string.Format(CultureInfo.InvariantCulture,
                "已把所有回波的起始反演时间全置为 {0} ms、重采样点数全置为 {1}", t, re);
        }

        private void BtnInvert_Click(object sender, RoutedEventArgs e)
        {
            if (_model == null)
            {
                MessageBox.Show("请先选择并加载数据。", "提示", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            ApplyParamsToModel();
            Stopwatch sw = Stopwatch.StartNew();
            try
            {
                if (_model is UserPars_NMR2D_Invresion_T2T1_SR sr)
                    T2T1Inversion.Inversion(sr);
                else if (_model is UserPars_NMR2D_Invresion_T2T1_IR ir)
                    T2T1Inversion.Inversion(ir);
                else
                    throw new InvalidOperationException("不支持的模型类型：" + _model.GetType().Name);
                sw.Stop();
                _inverted = true;
                ResultTextBlock.Text = string.Format(CultureInfo.InvariantCulture,
                    "反演完成：{0} ms\n谱 {1} 点（T1={2} × T2={3}）",
                    sw.ElapsedMilliseconds, _model.Map2D_Data?.Length ?? 0, _model.T1NoCount, _model.T2NoCount);
                StatusTextBlock.Text = "二维反演完成，回波拟合与二维谱已更新。";
                PlotEchoes();      // 叠加拟合回波
                PlotSpectrum();    // 二维谱
                EchoView.Refresh();
                MapView.Refresh();
            }
            catch (Exception ex)
            {
                sw.Stop();
                StatusTextBlock.Text = "反演失败：" + ex.GetType().Name + " - " + ex.Message;
                MessageBox.Show(ex.ToString(), "反演失败", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>绘制回波曲线（原始 + 拟合）/ Plots echoes with optional fit.</summary>
        private void PlotEchoes()
        {
            if (_model?.EchoList == null || _model.EchoList.Count == 0) return;
            bool xLog = XLogCheckBox.IsChecked == true;
            bool yLog = YLogCheckBox.IsChecked == true;
            bool showFit = ShowFitCheckBox.IsChecked == true && _inverted;
            string title = (_isIR ? "IR-CPMG" : "SR-CPMG") +
                (showFit ? " 原始回波 vs 拟合回波" : " 原始回波曲线");
            ApplyBounds(EchoView);
            var curves = new List<NMR2DHeatMapView.EchoCurve>();
            foreach (EchoPars e in _model.EchoList)
            {
                if (e.EchoTime == null || e.EchoAmp == null) continue;
                curves.Add(new NMR2DHeatMapView.EchoCurve
                {
                    Legend = e.Name ?? "TI",
                    X = e.EchoTime.Select(t => (double)t).ToArray(),
                    Y = e.EchoAmp.Select(a => (double)a).ToArray()
                });
                if (showFit && e.EchoFit != null && e.EchoFit.Length > 0)
                    curves.Add(new NMR2DHeatMapView.EchoCurve
                    {
                        Legend = (e.Name ?? "TI") + "-fit",
                        X = e.EchoTime.Select(t => (double)t).ToArray(),
                        Y = e.EchoFit.Select(a => (double)a).ToArray(),
                        IsFit = true
                    });
            }
            EchoView.PlotEchoCurves(curves, title, "回波时间 (ms)", "幅度 (a.u.)", xLog, yLog);
        }

        /// <summary>绘制二维反演谱 / Plots 2D spectrum.</summary>
        private void PlotSpectrum()
        {
            if (_model?.Map2D_Data == null || _model.Map2D_Data.Length == 0) return;
            int rows = _model.T1NoCount > 0 ? _model.T1NoCount : 64;
            int cols = _model.T2NoCount > 0 ? _model.T2NoCount : 64;
            if ((long)rows * cols != _model.Map2D_Data.Length) { rows = 64; cols = _model.Map2D_Data.Length / 64; }
            double[,] matrix = new double[rows, cols];
            for (int i = 0; i < rows; i++)
                for (int j = 0; j < cols; j++) matrix[i, j] = _model.Map2D_Data[i * cols + j];
            // 轴按 T2/T1 布点范围对数生成（反演结果里的 *ScaleResult 可能为空/全0，不可依赖）
            double[] x = LogAxis(_model.T2Min, _model.T2Max, cols);
            double[] y = LogAxis(_model.T1Min, _model.T1Max, rows);
            ApplyBounds(MapView);
            MapView.PlotData(x, y, matrix, "T2 (ms)", "T1 (ms)");
            MapView.SetInfo(string.Format(CultureInfo.InvariantCulture,
                "{0} 二维反演谱\nT1 {1} 点 × T2 {2} 点\n幅度 [{3:F3}, {4:F3}]",
                _isIR ? "IR-CPMG" : "SR-CPMG", rows, cols,
                _model.Map2D_Data.Min(), _model.Map2D_Data.Max()));
        }

        private void ApplyBounds(NMR2DHeatMapView view)
        {
            double? xmin = PN(PlotXMinTextBox.Text), xmax = PN(PlotXMaxTextBox.Text);
            double? ymin = PN(PlotYMinTextBox.Text), ymax = PN(PlotYMaxTextBox.Text);
            view.SetBounds(xmin, xmax, ymin, ymax);
        }

        private void PlotOption_Click(object sender, RoutedEventArgs e)
        {
            if (_model == null) return;
            PlotEchoes();
        }

        /// <summary>Tab 切换时强制对应视图重绘（WPF TabControl 首次激活才会布局）。</summary>
        private void PlotTabControl_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (PlotTabControl == null || MapView == null || EchoView == null) return;
            if (PlotTabControl.SelectedIndex == 1) MapView.Refresh();   // 切到二维谱页
            else EchoView.Refresh();
        }

        private void BtnApplyBounds_Click(object sender, RoutedEventArgs e)
        {
            if (_model == null) return;
            ApplyBounds(EchoView); ApplyBounds(MapView);
            PlotEchoes();
            if (_inverted) PlotSpectrum();
            StatusTextBlock.Text = "绘图边界已应用。";
        }

        private void BtnSaveResult_Click(object sender, RoutedEventArgs e)
        {
            if (_model == null)
            {
                MessageBox.Show("请先加载或反演数据。", "提示", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            SaveFileDialog dlg = new SaveFileDialog
            {
                Title = "保存二维反演结果（MRTA）",
                Filter = "MRTA 工区 (*.mrta)|*.mrta|所有文件 (*.*)|*.*",
                FileName = string.IsNullOrEmpty(_currentPath) ? "2D_Inversion.mrta"
                    : Path.GetFileNameWithoutExtension(_currentPath) + (Path.GetExtension(_currentPath).Equals(".mrta", StringComparison.OrdinalIgnoreCase) ? "" : "_result.mrta")
            };
            if (dlg.ShowDialog() != true) return;
            try
            {
                MrtaT2DResultStore store = new MrtaT2DResultStore();
                LoggingDataOperationResult result = _model is UserPars_NMR2D_Invresion_T2T1_IR ir
                    ? store.Save(dlg.FileName, ir)
                    : store.Save(dlg.FileName, (UserPars_NMR2D_Invresion_T2T1_SR)_model);
                if (result.IsFailure) throw new Exception(result.ErrorMessage);
                _currentPath = dlg.FileName;
                _isMrtaSource = true;
                StatusTextBlock.Text = "结果已保存到 MRTA：" + dlg.FileName;
                ResultTextBlock.Text += "\n已保存：" + Path.GetFileName(dlg.FileName);
            }
            catch (Exception ex)
            {
                StatusTextBlock.Text = "保存失败：" + ex.Message;
                MessageBox.Show(ex.ToString(), "保存失败", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>按 min~max 生成 n 个对数布点轴 / Builds a log-spaced axis.</summary>
        private static double[] LogAxis(double min, double max, int n)
        {
            if (n <= 0) return Array.Empty<double>();
            double lo = min > 0 ? min : 0.01;
            double hi = max > lo ? max : lo * 1000;
            double[] axis = new double[n];
            if (n == 1) { axis[0] = lo; return axis; }
            double l0 = Math.Log10(lo), l1 = Math.Log10(hi);
            for (int i = 0; i < n; i++) axis[i] = Math.Pow(10, l0 + (l1 - l0) * i / (n - 1));
            return axis;
        }

        /// <summary>界面数值显示：小数保留两位 / Formats a number for UI (2 decimals).</summary>
        private static string Num(double v) => v.ToString("F2", CultureInfo.InvariantCulture);
        private static float PF(string? s, float fallback)
            => float.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out float v) ? v : fallback;
        private static double PD(string? s, double fallback)
            => double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out double v) ? v : fallback;
        private static int PI(string? s, int fallback)
            => int.TryParse(s, NumberStyles.Integer, CultureInfo.InvariantCulture, out int v) && v > 0 ? v : fallback;
        private static double? PN(string? s)
            => string.IsNullOrWhiteSpace(s) ? (double?)null
             : double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out double v) ? v : (double?)null;
    }
}
