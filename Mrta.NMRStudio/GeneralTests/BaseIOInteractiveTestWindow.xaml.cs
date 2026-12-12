using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Reflection;
using System.Windows;
using Mrta.BaseCommon;
using Mrta.BaseIO.Base;

namespace Mrta.NMRStudio.GeneralTests
{
    /// <summary>
    /// MRT&A Lab 磁共振技术与应用实验室
    /// BaseIO 交互测试窗口：运行功能测试，并验证 BaseCurve 属性在界面与对象之间的双向同步。
    /// Interactive BaseIO test window: runs feature tests and verifies two-way synchronization
    /// of BaseCurve properties between the UI and the object.
    /// </summary>
    /// <remarks>
    /// 2026-12-03 新增：编辑区（TwoWay）、只读镜像区（OneWay）绑定同一个 BaseCurve 实例，
    /// 通过 PropertyChanged 日志与实时一致性校验结果观察同步是否生效。
    /// Added on 2026-12-03: the editor (TwoWay) and the read-only mirror (OneWay) bind to the same
    /// BaseCurve instance; the notification log and live validation show whether synchronization works.
    /// </remarks>
    public partial class BaseIOInteractiveTestWindow : Window
    {
        private readonly BaseIOTestViewModel _viewModel;

        /// <summary>
        /// 创建窗口并初始化示例曲线与绑定数据上下文。
        /// Creates the window and initializes the sample curve and the binding data context.
        /// </summary>
        public BaseIOInteractiveTestWindow()
        {
            InitializeComponent();
            _viewModel = new BaseIOTestViewModel(CreateSampleCurve());
            DataContext = _viewModel;
            HookCurve(_viewModel.Curve);
            UpdateValidation();
        }

        /// <summary>
        /// 创建一条各项校验均通过的示例曲线。
        /// Creates a sample curve that passes all consistency checks.
        /// </summary>
        /// <returns>示例曲线 / The sample curve</returns>
        private static BaseCurve CreateSampleCurve()
        {
            return new BaseCurve("GR", "API", 1000f, 1002f, 1f, 3, 1,
                new float[] { 1f, 2f, 3f }, LoggingDataType.Curve);
        }

        /// <summary>
        /// 订阅曲线的属性变更通知。
        /// Subscribes to the curve's property-changed notifications.
        /// </summary>
        /// <param name="curve">目标曲线 / The target curve</param>
        private void HookCurve(BaseCurve curve)
        {
            curve.PropertyChanged += OnCurvePropertyChanged;
        }

        /// <summary>
        /// 取消订阅曲线的属性变更通知。
        /// Unsubscribes from the curve's property-changed notifications.
        /// </summary>
        /// <param name="curve">目标曲线 / The target curve</param>
        private void UnhookCurve(BaseCurve curve)
        {
            curve.PropertyChanged -= OnCurvePropertyChanged;
        }

        /// <summary>
        /// 属性变更时记录日志、累计通知次数并刷新一致性校验结果。
        /// Logs the notification, increments the counter and refreshes the validation result on each change.
        /// </summary>
        /// <param name="sender">事件源 / Event source</param>
        /// <param name="e">属性变更参数 / Property-changed arguments</param>
        private void OnCurvePropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            string propertyName = e.PropertyName ?? "(null)";
            string valueText;
            try
            {
                PropertyInfo? property = typeof(BaseCurve).GetProperty(propertyName);
                object? value = property?.GetValue(_viewModel.Curve);
                valueText = value switch
                {
                    null => "(null)",
                    Array array => $"{array.GetType().GetElementType()?.Name}[{array.Length}]",
                    _ => value.ToString() ?? "(null)"
                };
            }
            catch (Exception)
            {
                valueText = "(读取失败 / read failed)";
            }

            _viewModel.AddLog($"{propertyName} = {valueText}");
            _viewModel.NotificationCount++;
            UpdateValidation();
        }

        /// <summary>
        /// 刷新 ValidateConsistency 的显示结果。
        /// Refreshes the displayed ValidateConsistency result.
        /// </summary>
        private void UpdateValidation()
        {
            CurveConsistencyResult result = _viewModel.Curve.ValidateConsistency();
            if (result.IsValid)
            {
                _viewModel.ValidationText = "通过 / Valid：深度、采样点数与 Values 长度一致。";
            }
            else
            {
                _viewModel.ValidationText = "不通过 / Invalid：" + result.Errors.Count + " 项"
                    + Environment.NewLine
                    + string.Join(Environment.NewLine, result.Errors);
            }
        }

        /// <summary>
        /// 运行 12 项 BaseIO 功能测试并显示报告与汇总行。
        /// Runs the 12 BaseIO feature tests and shows the report and summary line.
        /// </summary>
        private void Button_RunTests_Click(object sender, RoutedEventArgs e)
        {
            string report = BaseIOTest.RunAll();
            _viewModel.FeatureReport = report;

            string summary = string.Empty;
            using (StringReader reader = new StringReader(report))
            {
                string? line;
                while ((line = reader.ReadLine()) != null)
                {
                    if (line.StartsWith("汇总", StringComparison.Ordinal))
                    {
                        summary = line;
                        break;
                    }
                }
            }
            _viewModel.TestSummary = summary;
        }

        /// <summary>
        /// 从后台代码直接修改曲线属性，验证「对象 → 界面」的同步。
        /// Changes curve properties directly from code to verify source-to-UI synchronization.
        /// </summary>
        private void Button_CodeUpdate_Click(object sender, RoutedEventArgs e)
        {
            BaseCurve curve = _viewModel.Curve;
            curve.Name = curve.Name + "_code";
            curve.Unit = "CODE";
            curve.No += 1;
            curve.IsSelected = !curve.IsSelected;
        }

        /// <summary>
        /// 重置为初始示例曲线并清空通知日志。
        /// Resets to the initial sample curve and clears the notification log.
        /// </summary>
        private void Button_ResetCurve_Click(object sender, RoutedEventArgs e)
        {
            UnhookCurve(_viewModel.Curve);
            _viewModel.ReplaceCurve(CreateSampleCurve());
            HookCurve(_viewModel.Curve);
            _viewModel.ClearLog();
            _viewModel.AddLog("曲线已重置 / Curve reset");
            UpdateValidation();
        }

        /// <summary>
        /// 清空通知日志与通知计数。
        /// Clears the notification log and the notification counter.
        /// </summary>
        private void Button_ClearLog_Click(object sender, RoutedEventArgs e)
        {
            _viewModel.ClearLog();
        }
    }

    /// <summary>
    /// MRT&A Lab 磁共振技术与应用实验室
    /// 交互测试窗口的数据上下文：持有被绑定的曲线实例、通知日志与测试报告。
    /// Data context for the interactive test window: holds the bound curve instance,
    /// the notification log and the test report.
    /// </summary>
    /// <remarks>
    /// 2026-12-03 新增，继承 Mrta.BaseCommon.ObservableObject，使窗口内的 OneWay 绑定可随属性变更刷新。
    /// Added on 2026-12-03; inherits Mrta.BaseCommon.ObservableObject so OneWay bindings refresh on changes.
    /// </remarks>
    internal sealed class BaseIOTestViewModel : ObservableObject
    {
        private BaseCurve _curve;
        private string _featureReport = "点击上方按钮运行 BaseIO 功能测试 / Click the button above to run BaseIO feature tests.";
        private string _testSummary = string.Empty;
        private string _validationText = string.Empty;
        private int _notificationCount = 0;

        /// <summary>
        /// 使用指定的初始曲线创建数据上下文。
        /// Creates the data context with the specified initial curve.
        /// </summary>
        /// <param name="curve">初始曲线 / Initial curve</param>
        public BaseIOTestViewModel(BaseCurve curve)
        {
            _curve = curve;
        }

        /// <summary>
        /// 当前被编辑和观察的曲线实例（编辑区与镜像区绑定同一实例）。
        /// The curve being edited and observed (editor and mirror bind to this same instance).
        /// </summary>
        public BaseCurve Curve
        {
            get { return _curve; }
            private set { SetField(ref _curve, value); }
        }

        /// <summary>
        /// 数据类型枚举的所有取值，供 ComboBox 使用。
        /// All LoggingDataType values for the ComboBox.
        /// </summary>
        public LoggingDataType[] DataTypes { get; } = Enum.GetValues<LoggingDataType>();

        /// <summary>
        /// 通知日志（最新记录在最前）。
        /// Notification log (newest entry first).
        /// </summary>
        public ObservableCollection<string> EventLog { get; } = new ObservableCollection<string>();

        /// <summary>
        /// 功能测试报告文本。
        /// Feature test report text.
        /// </summary>
        public string FeatureReport
        {
            get { return _featureReport; }
            set { SetField(ref _featureReport, value); }
        }

        /// <summary>
        /// 功能测试汇总行。
        /// Feature test summary line.
        /// </summary>
        public string TestSummary
        {
            get { return _testSummary; }
            set { SetField(ref _testSummary, value); }
        }

        /// <summary>
        /// 一致性校验的实时结果文本。
        /// Live consistency validation result text.
        /// </summary>
        public string ValidationText
        {
            get { return _validationText; }
            set { SetField(ref _validationText, value); }
        }

        /// <summary>
        /// PropertyChanged 累计触发次数。
        /// Cumulative PropertyChanged notification count.
        /// </summary>
        public int NotificationCount
        {
            get { return _notificationCount; }
            set { SetField(ref _notificationCount, value); }
        }

        /// <summary>
        /// 追加一条带时间戳的日志记录。
        /// Appends a timestamped log entry.
        /// </summary>
        /// <param name="line">日志内容 / Log content</param>
        public void AddLog(string line)
        {
            EventLog.Insert(0, DateTime.Now.ToString("HH:mm:ss.fff") + "  " + line);
            while (EventLog.Count > 200)
            {
                EventLog.RemoveAt(EventLog.Count - 1);
            }
        }

        /// <summary>
        /// 清空日志并归零通知计数。
        /// Clears the log and resets the notification counter.
        /// </summary>
        public void ClearLog()
        {
            EventLog.Clear();
            NotificationCount = 0;
        }

        /// <summary>
        /// 替换为新的曲线实例，并通知所有绑定重新解析 Curve 路径。
        /// Replaces the curve instance and notifies bindings to re-resolve the Curve path.
        /// </summary>
        /// <param name="curve">新的曲线实例 / The new curve instance</param>
        public void ReplaceCurve(BaseCurve curve)
        {
            Curve = curve;
        }
    }
}
