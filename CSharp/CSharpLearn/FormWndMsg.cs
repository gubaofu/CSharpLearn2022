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
    public partial class FormWndMsg : Form
    {
        #region Field
        private int m_countMsg = 0; 
        #endregion

        public FormWndMsg()
        {
            InitializeComponent();
        }

        private void FormWndMsg_Load(object sender, EventArgs e)
        {

        }

        #region

        /* 重写WndProc方法来处理 Windows 消息
处理 Windows 消息。 
在开发winForm时，常常要处理Windows消息，可以重写WndProc来实现。

            疑问：消息获取的范围？是整个Windows系统，还是当前进程。
            解决：发送 Wnd 消息时，需要指定目标句柄 this.Handle。所以，该窗体只能接收到发送给该窗口句柄的消息。
         * 
         */
        // 重载消息处理函数
        // Constant value was found in the "windows.h" header file. 
        private const int WM_LBUTTONDBLCLK = 0x203;//双击左键

        [System.Security.Permissions.PermissionSet(System.Security.Permissions.SecurityAction.Demand, Name = "FullTrust")]
        protected override void WndProc(ref Message m)
        {
            m_countMsg++;

            // Listen for operating system messages.
            switch (m.Msg)
            {
                // The WM_ACTIVATEAPP message occurs when the application
                // becomes the active application or becomes inactive.
                case WM_LBUTTONDBLCLK:
                    ShowMsg(string.Format("{0}:双击了左键", m_countMsg));
                    break;
            }
            base.WndProc(ref m);
        }


        private void ShowMsg(string msg)
        {
            //MessageBox.Show(msg);
            txtMsg.AppendText(msg + System.Environment.NewLine);
        }
        #endregion
    }
}
