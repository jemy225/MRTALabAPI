using System.Windows.Controls;

namespace Mrta.NMRStudio.ApplyModules.SLB
{
    /// <summary>
    /// MRT&A Lab 磁共振技术与应用实验室
    /// SLB 公共「原理与帮助」视图：左侧模块动画演示区、右侧二维码区。
    /// 供数据解析、回波预处理及后续所有 SLB 模块复用；演示提示文字可由宿主设置。
    /// </summary>
    public partial class SlbHelpView : UserControl
    {
        public SlbHelpView()
        {
            InitializeComponent();
        }

        /// <summary>演示区提示文字（如"后期在此播放回波生成流程动画"）。</summary>
        public string DemoHint
        {
            get { return DemoHintTextBlock.Text; }
            set { DemoHintTextBlock.Text = value ?? string.Empty; }
        }
    }
}
