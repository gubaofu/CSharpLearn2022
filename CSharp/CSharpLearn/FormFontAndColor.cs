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
    public partial class FormFontAndColor : Form
    {
        string msg = "";
        public FormFontAndColor()
        {
            InitializeComponent();
        }

        private void btnFont_Click(object sender, EventArgs e)
        {
            // 字体窗口
            FontDialog fd = new FontDialog();

            if (fd.ShowDialog() == DialogResult.OK)
            {
                // 更新文本框内容的字体
                textBox1.Font = fd.Font;
                ShowMsg();
            }
        }

        private void btnColor_Click(object sender, EventArgs e)
        {
            // 颜色窗口
            ColorDialog cd = new ColorDialog();

            if (cd.ShowDialog() == DialogResult.OK)
            {
                // 更新文本框内容的颜色
                textBox1.ForeColor = cd.Color;
                ShowMsg();
            }
        }

        private void ShowMsg()
        {
            textBox1.Text = "字体：" + textBox1.Font.ToString() + Environment.NewLine + "颜色:" + textBox1.ForeColor.ToString();
        }
    }
}
