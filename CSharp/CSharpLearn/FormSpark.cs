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
    public partial class FormSpark : Form
    {
        private Timer timer = new Timer();
        public delegate void ChangColor(Color c);

        public FormSpark()
        {
            InitializeComponent();
        }

        private void FormSpark_Load(object sender, EventArgs e)
        {
            timer.Enabled = true;
            timer.Interval = 500;
            timer.Tick += new EventHandler(timer_Tick);
        }
        
        void timer_Tick(object sender, EventArgs e)
        {

            if (button1.BackColor == Color.Transparent)
            {
                button1.BackColor = Color.Green;
            }
            else
            {
                button1.BackColor = (Color.Transparent);
            }
        }

        private void FormSpark_FormClosing(object sender, FormClosingEventArgs e)
        {
            this.timer.Enabled = false;
            this.timer.Dispose();
        }
    }
}
