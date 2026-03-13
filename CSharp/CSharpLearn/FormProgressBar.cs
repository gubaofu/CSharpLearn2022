using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CSharpLearn
{
    public partial class FormProgressBar : Form
    {
        public FormProgressBar()
        {
            InitializeComponent();
        }


        private void FormProgressBar_Load(object sender, EventArgs e)
        {
            // 进度条有三种样式
            pgbBlocks.Style = ProgressBarStyle.Blocks; // 一格一格前进
            pgbContinuous.Style = ProgressBarStyle.Continuous; // 连续前进
            pgbMarquee.Style = ProgressBarStyle.Marquee; // 持续滚动
        }
        private void progressBar1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (pgbMarquee.Style == ProgressBarStyle.Marquee)
            {
                pgbMarquee.Style = ProgressBarStyle.Blocks;
            }
            else
            {
                pgbMarquee.MarqueeAnimationSpeed = 10; // 设置滚动速度
                pgbMarquee.Style = ProgressBarStyle.Marquee;
            }
        }
    }
}
