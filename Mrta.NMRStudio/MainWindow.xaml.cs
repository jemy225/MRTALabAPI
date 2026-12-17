using System.Windows;
using Mrta.NMRStudio.AlgorithmTests;
using Mrta.NMRStudio.ApplyModules;
using Mrta.NMRStudio.ApplyModules.COSL;
using Mrta.NMRStudio.ApplyModules.Lab;
using Mrta.NMRStudio.ApplyModules.LogCommon;
using Mrta.NMRStudio.ApplyModules.SLB;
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
        /// 打开 SLB-原始数据解析窗口（DLIS 扫描、勾选转储与参数配置）。
        /// Opens the SLB raw-data parse window from the ApplyModules category.
        /// </summary>
        private void Button_SlbDlisParse_Click(object sender, RoutedEventArgs e)
        {
            SLB_DlisParseWindow window = new SLB_DlisParseWindow
            {
                Owner = this,
                WindowStartupLocation = WindowStartupLocation.CenterOwner
            };
            window.Show();
        }

        /// <summary>
        /// 打开 SLB-回波预处理窗口（CMR Echo Form：设置回波生成参数）。
        /// </summary>
        private void Button_SlbEchoPro_Click(object sender, RoutedEventArgs e)
        {
            SLB_EchoProWindow window = new SLB_EchoProWindow
            {
                Owner = this,
                WindowStartupLocation = WindowStartupLocation.CenterOwner
            };
            window.Show();
        }

        /// <summary>
        /// 打开核磁测井一维 T2 谱反演窗口（单点测试调参与整井反演）。
        /// </summary>
        private void Button_T2Inversion_Click(object sender, RoutedEventArgs e)
        {
            T2InversionWindow window = new T2InversionWindow
            {
                Owner = this,
                WindowStartupLocation = WindowStartupLocation.CenterOwner
            };
            window.Show();
        }

        /// <summary>
        /// 打开 T2 谱分析窗口（孔隙度 / 束缚水饱和度 / 渗透率）。
        /// </summary>
        private void Button_T2SpectrumAnalysis_Click(object sender, RoutedEventArgs e)
        {
            T2AnalysisWindow window = new T2AnalysisWindow
            {
                Owner = this,
                WindowStartupLocation = WindowStartupLocation.CenterOwner
            };
            window.Show();
        }

        /// <summary>
        /// 打开 CFF 只读解析测试窗口（曲线 / 回波 / 转 MRTA）。
        /// </summary>
        private void Button_CFFOperatorTest_Click(object sender, RoutedEventArgs e)
        {
            CFFOperatorTestWindow window = new CFFOperatorTestWindow
            {
                Owner = this,
                WindowStartupLocation = WindowStartupLocation.CenterOwner
            };
            window.Show();
        }

        /// <summary>
        /// 打开 CIFP（CIFPlus）测井数据读写测试窗口。
        /// </summary>
        private void Button_CIFPOperatorTest_Click(object sender, RoutedEventArgs e)
        {
            CIFPOperatorTestWindow window = new CIFPOperatorTestWindow
            {
                Owner = this,
                WindowStartupLocation = WindowStartupLocation.CenterOwner
            };
            window.Show();
        }

        /// <summary>
        /// 打开纽迈（NIUMAG）pea 一维核磁数据解析测试窗口。
        /// </summary>
        private void Button_NiumagPeaTest_Click(object sender, RoutedEventArgs e)
        {
            NiumagPeaTestWindow window = new NiumagPeaTestWindow
            {
                Owner = this,
                WindowStartupLocation = WindowStartupLocation.CenterOwner
            };
            window.Show();
        }

        /// <summary>
        /// 打开实验室一维 T2 谱反演窗口（pea → MRTA → 回波回放 / T2 谱反演）。
        /// </summary>
        private void Button_Niumag2DParseTest_Click(object sender, RoutedEventArgs e)
        {
            Niumag2DParseTestWindow window = new Niumag2DParseTestWindow
            {
                Owner = this,
                WindowStartupLocation = WindowStartupLocation.CenterOwner
            };
            window.ShowDialog();
        }

        private void Button_LabT2DProcess_Click(object sender, RoutedEventArgs e)
        {
            LabT2DProcessWindow window = new LabT2DProcessWindow
            {
                Owner = this,
                WindowStartupLocation = WindowStartupLocation.CenterOwner
            };
            window.ShowDialog();
        }

        private void Button_LabT2Inversion_Click(object sender, RoutedEventArgs e)
        {
            LabT2InversionWindow window = new LabT2InversionWindow
            {
                Owner = this,
                WindowStartupLocation = WindowStartupLocation.CenterOwner
            };
            window.Show();
        }

        /// <summary>
        /// 打开 COSL-CFF 原始数据解析模块窗口。
        /// </summary>
        private void Button_COSL_CFFParse_Click(object sender, RoutedEventArgs e)
        {
            COSL_CFFParseWindow window = new COSL_CFFParseWindow
            {
                Owner = this,
                WindowStartupLocation = WindowStartupLocation.CenterOwner
            };
            window.Show();
        }

        /// <summary>
        /// 打开 COSL-回波生成模块窗口（EMRT Echo Form：逐组成形、刻度/错相校正、时深转换）。
        /// </summary>
        private void Button_COSL_EchoPro_Click(object sender, RoutedEventArgs e)
        {
            COSL_EchoProWindow window = new COSL_EchoProWindow
            {
                Owner = this,
                WindowStartupLocation = WindowStartupLocation.CenterOwner
            };
            window.Show();
        }
    }
}
