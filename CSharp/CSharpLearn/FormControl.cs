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
    public partial class FormControl : Form
    {
        public FormControl()
        {
            InitializeComponent();
        }

        private void btnProofMultiClick_Click(object sender, EventArgs e)
        {
            Control control = (Control)sender;
            control.Enabled = false;

            // TODO：功能处理

            System.Threading.Thread.Sleep(500);
            control.Enabled = true;
        }
    }
}
