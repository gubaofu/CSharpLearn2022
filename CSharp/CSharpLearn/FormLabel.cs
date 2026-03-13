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
    public partial class FormLabel : Form
    {
        public FormLabel()
        {
            InitializeComponent();
        }

        private void FormLabel_Load(object sender, EventArgs e)
        {
            lblLink.Text = "csdn Win 百度 谷歌 YAHOO";
            // Links 可添加多个链接；指定对应的字符位置和长度；
            lblLink.Links.Add(0, 4, "http://www.csdn.net/"); // 对应"csdn"
            lblLink.Links.Add(9, 2, "http://www.baidu.com/"); // 对应"百度"
            lblLink.Links.Add(12, 2, "http://www.google.cn/");
            lblLink.Links.Add(15, 5, "http://www.yahoo.com.cn/");  
        }

        private void lblLink_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            lblLink.Links[lblLink.Links.IndexOf(e.Link)].Visited = true; // 该链接置为已经访问

            string targetUrl = e.Link.LinkData as string;
            if (string.IsNullOrEmpty(targetUrl))
                MessageBox.Show("没有链接地址！");
            else
            {
                //System.Diagnostics.Process.Start("msedge.exe", targetUrl); // 指定打开程序
                System.Diagnostics.Process.Start(targetUrl); // 使用默认程序
            }
        }
    }
}
