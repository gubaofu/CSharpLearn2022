using CSharpLearn.Gbf_Lib;
using CSharpLearn.Learn;
using CSharpLearn.Learn.LearnSerialization;
using CSharpLearn.Learn.LearnThread;
using CSharpLearn.LearnLinq;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace CSharpLearn
{
    public partial class Form1 : Form
    {
        ClassData data =  ClassData.CreateFrame(123);
        public Form1()
        {
            InitializeComponent();
        }

        private void FormMain_Load(object sender, EventArgs e)
        {

        }

        private void DebugFun()
        {
            int a, b, c;

            a = 1;
            b = 2;
            c = a + b;

            Debug.WriteLine("a + b = " + c);

            MyBase obj = new MyBase();
            Debug.WriteLine(obj.ToString());
            Debug.WriteLine(obj);
            Debug.WriteLine(obj.GetType());
        }

        private void button1_Click(object sender, EventArgs e)
        {
            data.num = 333;
            Gbf_Lib.Gbf_OperatorPrecedence.Test();
        }

        private void btnChildForm_Click(object sender, EventArgs e)
        {
            FormChild formChild = new FormChild(data);
            formChild.Show();
        }

        private void txtKey_KeyPress(object sender, KeyPressEventArgs e)
        {
            //判断按键是不是要输入的类型。
            // 数字 '0'-'9'；小数点 '.'；
            // 退格 8；回车 13
            if ((e.KeyChar < '0' || e.KeyChar > '9') && e.KeyChar != '.' 
                && e.KeyChar != 8 && e.KeyChar != 13)
            {
                e.Handled = true;
                return;
            }

            TextBox txt = (TextBox)sender;
            //小数点的处理
            if (e.KeyChar == '.')
            {
                if (txt.Text.Length <= 0)
                {// 小数点不能在开头
                    e.Handled = true;
                    return;
                }
                if (txt.Text.IndexOf('.') > 0)
                {// 只能有一个小数点
                    e.Handled = true;
                    return;
                }
            }

            if (e.KeyChar == 13)
            {
                txtMsg.Text = txtKey.Text;
            }
        }

        private void txtKey_KeyDown(object sender, KeyEventArgs e)
        {
                //判断按键是不是要输入的类型。
                // 数字 '0'-'9'；小数点 '.'；
                // 退格 8；回车 13
                // Ctrl+C, Ctrl+V
                if (! (e.KeyData == (Keys.Control | Keys.V)))
                {
                    e.Handled = true;
                    return;
                }
        }

        /* KeyDown 
         * KeyDown 中才能捕获组合键
        */
        private void txtNumber_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyData == (Keys.Control | Keys.C))
            {// Ctrl+c 复制
                Clipboard.SetText(((TextBox)sender).SelectedText);
            }
            else if (e.KeyData == (Keys.Control | Keys.V))
            {// Ctrl+v 粘贴
                if (Clipboard.ContainsText())
                {
                    try
                    {
                        Convert.ToInt64(Clipboard.GetText());  //检查是否数字，不是数字则产生异常
                        
                        ((TextBox)sender).SelectedText = Clipboard.GetText().Trim(); //Ctrl+V 粘贴  
                                                                                     // 补充：
                                                                                     //TextBox.ShortcutsEnabled为false  禁止右键和Ctrl+v
                        if (((TextBox)sender).TextLength > 10)
                        {
                            ((TextBox)sender).Text = ((TextBox)sender).Text.Remove(10); //TextBox最大长度为10  移除多余的
                        }
                    }
                    catch (Exception)
                    {
                        e.Handled = true;
                        //throw;
                    }
                }
            }
        }
        /* KeyPress
         * 只能捕获单键，不能捕获组合键。
         */
        private void txtNumber_KeyPress(object sender, KeyPressEventArgs e)
        {
            //只允许输入数字，粘贴数字
            if (!(Char.IsNumber(e.KeyChar) || e.KeyChar == (char)8))
            {
                e.Handled = true;
            }
        }


        private void btnPrograssBar_Click(object sender, EventArgs e)
        {
            FormProgressBar frm = new FormProgressBar();
            frm.Show();
        }

        private void btnLargeFile_Click(object sender, EventArgs e)
        {
            FormFileLarge form = new FormFileLarge();
            form.Show();
        }

        private void btnSystem_Click(object sender, EventArgs e)
        {
            FormSystem form = new FormSystem();
            form.Show();
        }

        private void btnFontAndColor_Click(object sender, EventArgs e)
        {
            FormFontAndColor form = new FormFontAndColor();
            form.Show();
        }

        private void btnTracePoint_Click(object sender, EventArgs e)
        {
            int a, b, c;
            a = 1;
            b = 2;
            // 测试“跟踪点”，输出调试信息
            // $FUNCTION 函数名，$CALLER 调用者名
            c = a + b;
        }

        private void btnTest_Click(object sender, EventArgs e)
        {
            //LearnFileLarge.Test();
            //LearnDelayWait.Test();
            //DebugFun();
            //GbfLinq.();
            //Gbf_Lib.Log.Gbf_LogMultiThreads2.Test();
            //LearnBinaryFormatter.Test();

            //ErrCodeHandling.Handling(ErrCode.Ok);
            LearnType.Test();
        }

        private void btnLabel_Click(object sender, EventArgs e)
        {
            FormLabel form = new FormLabel();
            form.Show();
        }

        private void btnTextBox_Click(object sender, EventArgs e)
        {
            FormTextBox form = new FormTextBox();
            form.Show();
        }

        private void btnRadioButton_Click(object sender, EventArgs e)
        {
            FormRadioButton form = new  FormRadioButton();
            form.Show();
        }

        private void btnListBox_Click(object sender, EventArgs e)
        {
            FormListBox form = new FormListBox();
            form.Show();
        }

        private void btnListView_Click(object sender, EventArgs e)
        {
            FormListView form = new FormListView();
            form.Show();
        }

        private void btnTabControl_Click(object sender, EventArgs e)
        {
            FormTabControl form = new FormTabControl();
            form.Show();
        }

        private void btnMenu_Click(object sender, EventArgs e)
        {
            FormMenu form = new FormMenu();
            form.Show();
        }

        private void btnMDI_Click(object sender, EventArgs e)
        {
            FormMDI form = new FormMDI();
            form.Show();
        }

        private void btnUsrControl_Click(object sender, EventArgs e)
        {
            FormUsrControl form = new  FormUsrControl();
            form.Show();
        }

        private void btnDataGridView_Click(object sender, EventArgs e)
        {
            FormDataGridView form = new FormDataGridView();
            form.Show();
        }

        private void btnGroupBox_Click(object sender, EventArgs e)
        {
            FormGroupBox form = new FormGroupBox();
            form.Show();
        }

        private void btnFile_Click(object sender, EventArgs e)
        {
            FormFile form = new FormFile();
            form.Show();
        }

        private void btnWndMsg_Click(object sender, EventArgs e)
        {
            var form = new FormWndMsg();
            form.Show();
        }

        private void btnImage_Click(object sender, EventArgs e)
        {
            var form = new FormImage();
            form.Show();
        }

        private void btnSpark_Click(object sender, EventArgs e)
        {
            var form = new FormSpark();
            form.Show();
        }

        private void btnThreadPool_Click(object sender, EventArgs e)
        {
            ThreadPoolLearn.Test();
        }

        private void btnCppDll_Click(object sender, EventArgs e)
        {
            var form = new FormCppDll();
            form.Show();
        }

        private void btnDraw_Click(object sender, EventArgs e)
        {
            var form = new FormDraw();
            form.Show();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            nudCount.Value += 1;
        }

        private void btnTestForm_Click(object sender, EventArgs e)
        {
            var form = new FormEventHandle();
            form.ShowDialog();
        }
    }
}
