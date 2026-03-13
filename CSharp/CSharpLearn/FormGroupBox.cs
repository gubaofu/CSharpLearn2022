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
    public partial class FormGroupBox : Form
    {
        public FormGroupBox()
        {
            InitializeComponent();
        }

        // 绘制组框
        private void groupBox2_Paint(object sender, PaintEventArgs e)
        {
            //背景颜色
            e.Graphics.Clear(System.Drawing.SystemColors.Control);

            SizeF fontSize = e.Graphics.MeasureString(groupBox2.Text, groupBox2.Font);
            //背景颜色
            e.Graphics.DrawString(groupBox2.Text, groupBox2.Font, Brushes.Black, (groupBox2.Width - fontSize.Width) / 2, 1);
            e.Graphics.DrawLine(Pens.CornflowerBlue, 1, 7, (groupBox2.Width - fontSize.Width) / 2, 7);
            e.Graphics.DrawLine(Pens.CornflowerBlue, (groupBox2.Width + fontSize.Width) / 2 - 4, 7, groupBox2.Width - 2, 7);

            e.Graphics.DrawLine(Pens.CornflowerBlue, 1, 7, 1, groupBox2.Height - 2);
            e.Graphics.DrawLine(Pens.CornflowerBlue, 1, groupBox2.Height - 2, groupBox2.Width - 2, groupBox2.Height - 2);
            e.Graphics.DrawLine(Pens.CornflowerBlue, groupBox2.Width - 2, 7, groupBox2.Width - 2, groupBox2.Height - 2);
        }

        private void FormGroupBox_Load(object sender, EventArgs e)
        {

        }
    }
}
