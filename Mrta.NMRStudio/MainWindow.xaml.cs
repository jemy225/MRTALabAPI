using Microsoft.Win32;
using System.Windows;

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

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "PEA|*.pea";
            if (ofd.ShowDialog() == true)
            {
                string filePath = ofd.FileName;

                //Mrta.NMRPars.EchoPars labdata = Geoilog.LabDataIO.NiumagPeaReader.ReadPea_CPMG(filePath);
                //MessageBox.Show(labdata.EchoAmp.First().ToString());
            }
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
    }
}
