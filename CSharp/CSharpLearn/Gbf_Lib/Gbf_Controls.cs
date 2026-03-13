using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CSharpLearn.Gbf_Lib
{
	class Gbf_Controls
	{
		private static int m_count = 0;


        public static void Init_Combox(ref ComboBox cmb, Type type)
        {
            cmb.Items.Clear();
            foreach (var item in Enum.GetValues(type))
            {
                cmb.Items.Add(item);
            }
            //cmb.Items.AddRange(Enum.GetValues(type));

            //cmb.SelectedIndex = 0;
        }

		public static void ComboBox_SetSelected(ComboBox cmb, int index)
		{
			if (index <0 && index >= cmb.Items.Count)
			{
				return;
			}
			cmb.SelectedIndex = index;
        }

        public static void NumericUpDown_Init(NumericUpDown nud, int decimals, double increment, double min = 0, double max = 100, double value = 0)
        {
            nud.DecimalPlaces = decimals;
            nud.Increment = (decimal)increment;
            nud.Minimum = (decimal)min;
            nud.Maximum = (decimal)max;
            NumericUpDown_SetValueAndClamp(nud, value);
        }

        public static void NumericUpDown_SetValueAndClamp(NumericUpDown nud, double value)
        {
            decimal v = (decimal)value;
            if (v < nud.Minimum)
            {
                v = nud.Minimum;
            }
            if (v > nud.Maximum)
            {
                v = nud.Maximum;
            }
            nud.Value = v;
        }

        public static PictureBox NewPictureBox(Bitmap bmp)
		{
			PictureBox picBox = new PictureBox();
			picBox.Tag = 
			picBox.Size = new Size(100, 100);
			picBox.BackColor = Color.Silver;
			picBox.SizeMode = PictureBoxSizeMode.Zoom;  // 图片自适应
			picBox.Image = bmp;
			picBox.BorderStyle = BorderStyle.FixedSingle;

			return picBox;
		}

		public static PictureBox NewPictureBox(string bmpFilePath)
		{
			Image img = Image.FromFile(bmpFilePath);
			PictureBox picBox = NewPictureBox(new Bitmap(img));
			img.Dispose();  //img需要销毁，否则文件bmpFilePath会一直被占用
			return picBox;
		}

		public static Panel NewPanel(PictureBox pic, string tag)
		{
			Panel panel = new Panel();
			Label lbl = new Label();

			panel.Size = new Size(pic.Width + 20, pic.Height + 30);
			panel.BackColor = Color.Silver;
			panel.Controls.Add(pic);
			panel.Controls.Add(lbl);

			pic.Enabled = false;
			pic.Left = (panel.Width - pic.Width) / 2;
			pic.Top = 5;

			lbl.Enabled = false;
			lbl.Text = tag;
			lbl.Dock = DockStyle.Bottom;
			lbl.AutoSize = false;
			lbl.TextAlign = ContentAlignment.MiddleCenter;

			return panel;
		}
		public static Panel NewPanel(Bitmap bmp, string tag)
		{
			return NewPanel(NewPictureBox(bmp), tag);
		}
		public static Panel NewPanel(string bmpFilePath, string tag)
		{
			return NewPanel(NewPictureBox(bmpFilePath), tag);
		}
	}
}
