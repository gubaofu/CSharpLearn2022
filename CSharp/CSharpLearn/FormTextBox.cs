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
    public partial class FormTextBox : Form
    {
        public FormTextBox()
        {
            InitializeComponent();

            btnOk.Enabled = false;
            // 点击 btnHelp 不会引发其它控件的 Validating 事件
            btnHelp.CausesValidation = false;
            // 年龄字符长度最大为3
            txtAge.MaxLength = 3;
        }
        private void FormTextBox_Load(object sender, EventArgs e)
        {

        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            string msg;
            /* 有效性检查：
             * 用户名不能为空
             * 用户年龄必须是一个大于等于0的数字
             * 职业必须是程序员，Occupation Programmer，
             * 地址不能为空。
             */
            ValidateOk();
            if (!btnOk.Enabled)
            {
                return;
            }
            
            msg = "Name: " + txtName.Text + "\r\n";
            msg += "Address: " + txtAddress.Text + "\r\n";
            msg += "Occupation: " + txtOccupation.Text + "\r\n";
            msg += "Age: " + txtAge.Text;

            txtOutput.Text = msg;
        }

        private void btnHelp_Click(object sender, EventArgs e)
        {
            string msg;
            msg = "Name: Your name\r\n";
            msg += "Address: Your Address\r\n";
            msg += "Occupation: Only allowed value is 'Programmer'\r\n";
            msg += "Age: Your age";

            txtOutput.Text = msg;
        }

        private void txtEmpty_Validating(object sender, CancelEventArgs e)
        {
            TextBox tb = (TextBox)sender;
            string msg = tb.Text.Trim();

            // 通过背景色来提示检查结果
            if (msg.Length != 0)
            {
                tb.BackColor = System.Drawing.SystemColors.Window;
            }
            else
            {
                tb.BackColor = Color.Red;
            }
        }

        private void txtOccupation_Validating(object sender, CancelEventArgs e)
        {
            TextBox tb = (TextBox)sender;

            if (tb.Text == "Programmer" || tb.Text.Length ==0)
            {
                tb.BackColor = System.Drawing.SystemColors.Window;
            }
            else
            {
                tb.BackColor = Color.Red;
            }
            ValidateOk();
        }

        private void txtAge_KeyPress(object sender, KeyPressEventArgs e)
        {
            // 0-9数字或退格
            // 8 退格backspace
            if (!((e.KeyChar >= '0' && e.KeyChar <= '9') || e.KeyChar == 8))
            {// 不满足要求，则忽略。
                e.Handled = true;
            }
        }


        void ValidateOk()
        {
            bool flag = txtName.BackColor != Color.Red &&
                txtAddress.BackColor != Color.Red &&
                txtOccupation.BackColor != Color.Red &&
                txtAge.BackColor != Color.Red;
            btnOk.Enabled = flag;
        }

        // 富文本 ============================================================================
        private void btnBold_Click(object sender, EventArgs e)
        {
            Font oldFont, newFont;

            oldFont = richTextBox1.SelectionFont;
            if (oldFont.Bold)
            {
                newFont = new Font(oldFont, oldFont.Style & ~FontStyle.Bold); // 一位表示一个属性，位取反
            }
            else
            {
                newFont = new Font(oldFont, oldFont.Style | FontStyle.Bold);
            }

            richTextBox1.SelectionFont = newFont;
            richTextBox1.Focus();// 把焦点返还给richTextBox1
        }

        private void btnItalic_Click(object sender, EventArgs e)
        {
            Font oldFont, newFont;

            oldFont = richTextBox1.SelectionFont;
            if (oldFont.Italic)
            {
                newFont = new Font(oldFont, oldFont.Style & ~FontStyle.Italic); // 一位表示一个属性，位取反
            }
            else
            {
                newFont = new Font(oldFont, oldFont.Style | FontStyle.Italic);
            }

            richTextBox1.SelectionFont = newFont;
            richTextBox1.Focus();// 把焦点返还给richTextBox1
        }

        private void btnUnderline_Click(object sender, EventArgs e)
        {
            Font oldFont, newFont;

            oldFont = richTextBox1.SelectionFont;
            if (oldFont.Underline)
            {
                newFont = new Font(oldFont, oldFont.Style & ~FontStyle.Underline); // 一位表示一个属性，位取反
            }
            else
            {
                newFont = new Font(oldFont, oldFont.Style | FontStyle.Underline);
            }

            richTextBox1.SelectionFont = newFont;
            richTextBox1.Focus();// 把焦点返还给richTextBox1
        }

        private void btnCenter_Click(object sender, EventArgs e)
        {
            if (richTextBox1.SelectionAlignment == HorizontalAlignment.Center)
            {
                richTextBox1.SelectionAlignment = HorizontalAlignment.Left;
            }
            else
            {
                richTextBox1.SelectionAlignment = HorizontalAlignment.Center;
            }
            richTextBox1.Focus();// 把焦点返还给richTextBox1
        }

        private void txtFontSize_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((e.KeyChar <'0' || e.KeyChar > '9') &&
                e.KeyChar != 8 && // 8 退格
                e.KeyChar != 13)  // 13 回车
            {
                e.Handled = true;
            }
            else if (e.KeyChar == 13)
            {
                TextBox txt = (TextBox)sender;
                if (txt.Text.Length > 0)
                {
                    ApplyTextSize(txt.Text);
                }
                e.Handled = true;
                richTextBox1.Focus();
            }
        }

        private void txtFontSize_Validated(object sender, EventArgs e)
        {
            TextBox txt = (TextBox)sender;
            ApplyTextSize(txt.Text);
            richTextBox1.Focus();
        }

        private void ApplyTextSize(string fontSize)
        {
            float newSize = Convert.ToSingle(fontSize);
            FontFamily curFontFamily;
            Font newFont;

            curFontFamily = richTextBox1.SelectionFont.FontFamily;
            newFont = new Font(curFontFamily, newSize);
            richTextBox1.SelectionFont = newFont;
        }

        // 连接处理
        private void richTextBox1_LinkClicked(object sender, LinkClickedEventArgs e)
        {
            System.Diagnostics.Process.Start(e.LinkText);
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            try
            {
                richTextBox1.LoadFile("Test.rtf");
            }
            catch (Exception)
            {

                MessageBox.Show("No file to load");
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                richTextBox1.SaveFile("Test.rtf");
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message);
            }
        }
    }
}
