using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace CSharpLearn
{
    public partial class FormChild : Form
    {
        ClassData data;

        public FormChild(ClassData data)
        {
            InitializeComponent();
            this.data = data;
        }

        private void FormChild_Load(object sender, EventArgs e)
        {
            timer1.Enabled = true;
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            label1.Text = data.num.ToString();
        }
    }
}
