using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;

namespace Mrta.NMRStudio.DataTests
{
    /// <summary>
    /// MRT&A Lab 磁共振技术与应用实验室
    /// DLIS / WIS / LAS 格式互转可视化窗口：加载源文件 → 勾选曲线与参数 → 选择目标格式与输出文件 → 转换。
    /// Visual window for cross-format conversion: load a source file, select curves and Flow parameters,
    /// choose a target format and output path, then convert.
    /// </summary>
    /// <remarks>
    /// 2026-12-05 新增。转换逻辑位于 FormatConversionEngine，窗口只负责交互与展示。
    /// Added on 2026-12-05; conversion logic lives in FormatConversionEngine, this window only handles UI.
    /// </remarks>
    public partial class FormatConvertWindow : Window
    {
        /// <summary>自动化测试时禁止弹出文件对话框与消息框 / Suppresses dialogs during automated tests</summary>
        internal static bool SuppressDialogs = false;

        private readonly FormatConversionEngine _Engine = new FormatConversionEngine();
        private readonly ObservableCollection<ConvertItem> _CurveRows = new ObservableCollection<ConvertItem>();
        private readonly ObservableCollection<ConvertItem> _FlowRows = new ObservableCollection<ConvertItem>();
        private bool _AutoTargetPath = true;
        private bool _SettingTargetPath = false;
        private bool _Converting = false;

        public FormatConvertWindow()
        {
            InitializeComponent();
            CurveGrid.ItemsSource = _CurveRows;
            FlowGrid.ItemsSource = _FlowRows;
            RefreshCapability();
            AppendLog("格式互转窗口已就绪：支持 DLIS / WIS / LAS 任意互转。");
        }

        protected override void OnClosed(EventArgs e)
        {
            _Engine.Dispose();
            base.OnClosed(e);
        }

        private string GetTargetFormat()
        {
            object? value = TargetFormatComboBox.SelectedValue;
            return (value?.ToString() ?? "DLIS").ToUpperInvariant();
        }

        private void RefreshCapability()
        {
            if (CapabilityTextBlock == null || TargetFormatComboBox == null) return;
            string format = GetTargetFormat();
            CapabilityTextBlock.Text = FormatConversionEngine.CapabilityText(format);
            _Engine.RefreshSupport(format);
            if (_AutoTargetPath) BuildAutoTargetPath(format);
        }

        private void BuildAutoTargetPath(string format)
        {
            if (TargetPathTextBox == null) return;
            if (string.IsNullOrEmpty(_Engine.SourcePath))
            {
                SetTargetPath(string.Empty);
                return;
            }
            string dir = Path.GetDirectoryName(_Engine.SourcePath) ?? Path.GetTempPath();
            string stem = Path.GetFileNameWithoutExtension(_Engine.SourcePath) + "_转换";
            SetTargetPath(Path.Combine(dir, stem + FormatConversionEngine.ExtensionOf(format)));
        }

        private void SetTargetPath(string path)
        {
            _SettingTargetPath = true;
            TargetPathTextBox.Text = path;
            _SettingTargetPath = false;
        }

        private static string FilterFor(string format)
        {
            switch (format)
            {
                case "WIS": return "WIS 文件|*.wis";
                case "LAS": return "LAS 文件|*.las";
                default: return "DLIS 文件|*.dlis";
            }
        }

        /// <summary>加载源文件（自动化测试可直接调用）/ Loads a source file (callable from automated tests)</summary>
        internal void LoadSource(string path)
        {
            try
            {
                _Engine.Load(path, AppendLog);
                SourcePathTextBox.Text = path;
                SourceFormatTextBlock.Text = _Engine.SourceFormat;

                _CurveRows.Clear();
                foreach (ConvertItem item in _Engine.Curves) _CurveRows.Add(item);
                _FlowRows.Clear();
                foreach (ConvertItem item in _Engine.Flows) _FlowRows.Add(item);

                CurveCountTextBlock.Text = "曲线 " + _CurveRows.Count + " 条";
                FlowCountTextBlock.Text = "参数 " + _FlowRows.Count + " 项";
                string nativeUnit = _Engine.Curves.Count > 0 ? _Engine.Curves[0].SourceDepthUnit : "m";
                SourceInfoTextBlock.Text = "源格式 " + _Engine.SourceFormat
                    + " ｜ 曲线 " + _CurveRows.Count + " 条（波形 "
                    + _Engine.Curves.Count(i => i.DataType == Mrta.BaseIO.Base.LoggingDataType.Wave) + "，阵列 "
                    + _Engine.Curves.Count(i => i.DataType == Mrta.BaseIO.Base.LoggingDataType.Array) + "）"
                    + " ｜ 参数 " + _FlowRows.Count + " 项 ｜ 原始深度单位 " + nativeUnit
                    + "（读出已统一换算为米）";

                _AutoTargetPath = true;
                RefreshCapability();
                ResultTextBlock.Text = string.Empty;
                StatusTextBlock.Text = "源文件已加载 / Source loaded";
                AppendLog("源文件加载完成，请勾选曲线与参数。");
            }
            catch (Exception ex)
            {
                AppendLog("加载失败 / Load failed：" + ex.Message);
                StatusTextBlock.Text = "加载失败";
                if (!SuppressDialogs)
                    MessageBox.Show(this, "加载源文件失败：\r\n" + ex.Message, "格式互转",
                        MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>同步执行转换（自动化测试可直接调用）/ Runs a conversion synchronously (callable from tests)</summary>
        internal ConversionResult RunConvert(string targetFormat, string targetPath, bool verify)
        {
            ConversionResult result = _Engine.Convert(targetFormat, targetPath, verify, AppendLog);
            ResultTextBlock.Text = result.Message;
            StatusTextBlock.Text = result.Success ? "转换完成 / Done" : "转换结束，请查看日志";
            return result;
        }

        /// <summary>只勾选前 N 条曲线与参数，便于大文件批量测试 / Selects only the first N items</summary>
        internal void SelectFirstItems(int maxCurves, int maxFlows)
        {
            for (int i = 0; i < _CurveRows.Count; i++) _CurveRows[i].Selected = i < maxCurves;
            for (int i = 0; i < _FlowRows.Count; i++) _FlowRows[i].Selected = i < maxFlows;
        }

        private void AppendLog(string text)
        {
            if (Dispatcher.CheckAccess()) AppendLogCore(text);
            else Dispatcher.Invoke(() => AppendLogCore(text));
        }

        private void AppendLogCore(string text)
        {
            if (LogTextBox == null) return;
            LogTextBox.AppendText(DateTime.Now.ToString("HH:mm:ss") + "  " + text + Environment.NewLine);
            LogTextBox.ScrollToEnd();
        }

        private void BtnOpenSource_Click(object sender, RoutedEventArgs e)
        {
            string path;
            if (SuppressDialogs && !string.IsNullOrWhiteSpace(SourcePathTextBox.Text))
            {
                path = SourcePathTextBox.Text;
            }
            else
            {
                OpenFileDialog ofd = new OpenFileDialog
                {
                    Filter = "测井数据|*.dlis;*.wis;*.las|DLIS|*.dlis|WIS|*.wis|LAS|*.las|全部文件|*.*",
                    Title = "选择源数据文件 / Select source file"
                };
                if (ofd.ShowDialog(this) != true) return;
                path = ofd.FileName;
            }
            LoadSource(path);
        }

        private void BtnBrowseTarget_Click(object sender, RoutedEventArgs e)
        {
            string format = GetTargetFormat();
            SaveFileDialog sfd = new SaveFileDialog
            {
                Filter = FilterFor(format),
                DefaultExt = FormatConversionEngine.ExtensionOf(format),
                FileName = TargetPathTextBox.Text,
                OverwritePrompt = true,
                Title = "选择输出文件 / Select output file"
            };
            if (sfd.ShowDialog(this) == true)
            {
                _AutoTargetPath = false;
                SetTargetPath(sfd.FileName);
            }
        }

        private async void BtnConvert_Click(object sender, RoutedEventArgs e)
        {
            if (_Converting) return;
            string targetPath = TargetPathTextBox.Text.Trim();
            if (string.IsNullOrWhiteSpace(targetPath))
            {
                if (!SuppressDialogs)
                    MessageBox.Show(this, "请先指定目标文件。", "格式互转",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string format = GetTargetFormat();
            bool verify = VerifyCheckBox.IsChecked == true;
            _Converting = true;
            BtnConvert.IsEnabled = false;
            BtnOpenSource.IsEnabled = false;
            StatusTextBlock.Text = "正在转换 / Converting...";
            try
            {
                ConversionResult result = await Task.Run(
                    () => _Engine.Convert(format, targetPath, verify, AppendLog));
                ResultTextBlock.Text = result.Message;
                StatusTextBlock.Text = result.Success ? "转换完成 / Done" : "转换结束，请查看日志";
            }
            finally
            {
                _Converting = false;
                BtnConvert.IsEnabled = true;
                BtnOpenSource.IsEnabled = true;
            }
        }

        private void BtnSelectAllCurves_Click(object sender, RoutedEventArgs e)
        {
            foreach (ConvertItem row in _CurveRows) row.Selected = true;
        }

        private void BtnClearCurves_Click(object sender, RoutedEventArgs e)
        {
            foreach (ConvertItem row in _CurveRows) row.Selected = false;
        }

        private void BtnSelectAllFlows_Click(object sender, RoutedEventArgs e)
        {
            foreach (ConvertItem row in _FlowRows) row.Selected = true;
        }

        private void BtnClearFlows_Click(object sender, RoutedEventArgs e)
        {
            foreach (ConvertItem row in _FlowRows) row.Selected = false;
        }

        private void TargetFormatComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            RefreshCapability();
        }

        private void TargetPathTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (_SettingTargetPath) return;
            _AutoTargetPath = false;
        }

        private void FlowGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (FlowPreviewTextBox == null || FlowGrid == null) return;
            if (FlowGrid.SelectedItem is ConvertItem item)
                FlowPreviewTextBox.Text = _Engine.PreviewFlow(item.Name) ?? "(空 / empty)";
            else
                FlowPreviewTextBox.Text = string.Empty;
        }

        private void BtnClearLog_Click(object sender, RoutedEventArgs e)
        {
            LogTextBox.Clear();
        }
    }
}
