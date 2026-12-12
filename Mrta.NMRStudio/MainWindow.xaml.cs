using System.Windows;
using Mrta.NMRStudio.AlgorithmTests;
using Mrta.NMRStudio.ApplyModules;
using Mrta.NMRStudio.DataTests;
using Mrta.NMRStudio.GeneralTests;

namespace Mrta.NMRStudio
{
    /// <summary>
    /// MRT&A Lab 磁共振技术与应用实验室
    /// MainWindow.xaml 的交互逻辑。
    /// Interaction logic for MainWindow.xaml.
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        /// <summary>
        /// 打开 BaseIO 交互测试窗口（功能测试 + 属性双向同步验证）。
        /// Opens the BaseIO interactive test window (feature tests + property synchronization verification).
        /// </summary>
        private void Button_PropertySyncTest_Click(object sender, RoutedEventArgs e)
        {
            BaseIOInteractiveTestWindow window = new BaseIOInteractiveTestWindow
            {
                Owner = this,
                WindowStartupLocation = WindowStartupLocation.CenterOwner
            };
            window.Show();
        }

        /// <summary>
        /// 打开 CurveUtil 可视化测试窗口（截取 / 重采样 / 深度点插值）。
        /// Opens the CurveUtil visual test window (segment / resample / depth interpolation).
        /// </summary>
        private void Button_CurveUtilVisual_Click(object sender, RoutedEventArgs e)
        {
            CurveUtilVisualTestWindow window = new CurveUtilVisualTestWindow
            {
                Owner = this,
                WindowStartupLocation = WindowStartupLocation.CenterOwner
            };
            window.Show();
        }

        /// <summary>
        /// 打开 WISOperator 全功能可视化测试窗口。
        /// Opens the WISOperator full-feature visual test window.
        /// </summary>
        private void Button_WISOperatorTest_Click(object sender, RoutedEventArgs e)
        {
            WISOperatorTestWindow window = new WISOperatorTestWindow
            {
                Owner = this,
                WindowStartupLocation = WindowStartupLocation.CenterOwner
            };
            window.Show();
        }

        /// <summary>
        /// 打开 LAS 2.0 读写器全功能可视化测试窗口。
        /// Opens the LAS 2.0 reader/writer full-feature visual test window.
        /// </summary>
        private void Button_Las20OperatorTest_Click(object sender, RoutedEventArgs e)
        {
            Las20OperatorTestWindow window = new Las20OperatorTestWindow
            {
                Owner = this,
                WindowStartupLocation = WindowStartupLocation.CenterOwner
            };
            window.Show();
        }

        /// <summary>
        /// 打开 DLIS 读写器全功能可视化测试窗口。
        /// Opens the DLIS reader/writer full-feature visual test window.
        /// </summary>
        private void Button_DLISOperatorTest_Click(object sender, RoutedEventArgs e)
        {
            DLISOperatorTestWindow window = new DLISOperatorTestWindow
            {
                Owner = this,
                WindowStartupLocation = WindowStartupLocation.CenterOwner
            };
            window.Show();
        }

        /// <summary>
        /// 打开 ADI 只读可视化测试窗口（曲线列表与波形预览）。
        /// Opens the ADI read-only visual test window (curve list and waveform preview).
        /// </summary>
        private void Button_ADIOperatorTest_Click(object sender, RoutedEventArgs e)
        {
            ADIOperatorTestWindow window = new ADIOperatorTestWindow
            {
                Owner = this,
                WindowStartupLocation = WindowStartupLocation.CenterOwner
            };
            window.Show();
        }

        /// <summary>
        /// 打开 MRTA 格式全功能测试窗口（读写、绘图与跨格式转换）。
        /// Opens the MRTA full-feature test window (I/O, plotting and format conversion).
        /// </summary>
        private void Button_MRTAOperatorTest_Click(object sender, RoutedEventArgs e)
        {
            MRTAOperatorTestWindow window = new MRTAOperatorTestWindow
            {
                Owner = this,
                WindowStartupLocation = WindowStartupLocation.CenterOwner
            };
            window.Show();
        }

        /// <summary>
        /// 打开 DLIS / WIS / LAS 格式互转窗口。
        /// Opens the DLIS / WIS / LAS cross-format conversion window.
        /// </summary>
        private void Button_FormatConvert_Click(object sender, RoutedEventArgs e)
        {
            FormatConvertWindow window = new FormatConvertWindow
            {
                Owner = this,
                WindowStartupLocation = WindowStartupLocation.CenterOwner
            };
            window.Show();
        }

        /// <summary>
        /// 打开 SLB 回波表单（应用模块示例）。
        /// Opens the SLB echo form from the ApplyModules category.
        /// </summary>
        private void Button_SlbEchoForm_Click(object sender, RoutedEventArgs e)
        {
            SLB_EchoForm window = new SLB_EchoForm
            {
                Owner = this,
                WindowStartupLocation = WindowStartupLocation.CenterOwner
            };
            window.Show();
        }
    }
}
