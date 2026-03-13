using System;
using System.Diagnostics;
using System.Drawing;
using Emgu.CV;
using Emgu.CV.CvEnum;
using Emgu.CV.Structure;
using Emgu.CV.Util;

namespace SimulateMouseClickByImage
{
    public partial class Form1 : Form
    {
        private const string m_version = "V1.0.0";
        private bool m_bCheck = false;
        private Point m_targetPos = new Point();

        // 定时器
        private System.Timers.Timer m_timer = new System.Timers.Timer(100); // 实例化Timer类，设置间隔时间为10000毫秒；

        public Form1()
        {
            InitializeComponent();
        }

        public void TimerElapsed(object? sender, System.Timers.ElapsedEventArgs e)
        {
            m_timer.Enabled = false; // 停止定时器；
            Point mousePosition = Cursor.Position;
            lblCursorPos.BeginInvoke(new Action(() =>
            {
                lblCursorPos.Text = $"鼠标在屏幕的坐标（{mousePosition.X}, {mousePosition.Y}）";
            }));

            if (m_bCheck && CheckCondition())
            {
                SimulateMouseClick();
                m_bCheck = false;
            }
            m_timer.Enabled = true; // 重新启动定时器；
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            m_timer.Elapsed += new System.Timers.ElapsedEventHandler(TimerElapsed); // 到达时间的时候执行事件；
            m_timer.AutoReset = true; //设置是执行一次（false）还是一直执行(true)；
            m_timer.Enabled = true; // 开启时钟，执行 Timer.Elapsed 事件；

            this.Text = $"模拟鼠标点击_{m_version}";
        }

        private void btnFileScan_Click(object sender, EventArgs e)
        {
            // 打开文件对话框
            OpenFileDialog openfile = new OpenFileDialog();//定义新的文件打开位置控件

            openfile.Title = "图像";
            openfile.Filter = "Image Files(*.bmp,*.png)|*.bmp;*.png";//设置文件后缀的过滤  All files(*.*)|*.*
            openfile.FilterIndex = 1;
            openfile.Multiselect = false;
            openfile.CheckFileExists = true;
            //openfile.InitialDirectory = Environment.CurrentDirectory; // 默认文件夹

            if (openfile.ShowDialog() == DialogResult.OK)//如果有选择打开文件
            {
                txtFilePath.Text = openfile.FileName;
                // 检查文件是否存在
                if (File.Exists(txtFilePath.Text))
                {
                    // 显示图片
                    pictureBox1.Image = Image.FromFile(txtFilePath.Text);
                }
                else
                {
                    MessageBox.Show("文件不存在！");
                }
            }
        }

        private void btnBegin_Click(object sender, EventArgs e)
        {
            Debug.WriteLine("btnBegin_Click");

            if (btnBegin.Text == "开始")
            {
                btnBegin.Text = "停止";
                m_bCheck = true;
            }
            else
            {
                btnBegin.Text = "开始";
                m_bCheck = false;
            }
        }

        private bool CheckCondition()
        {
            // 检查条件
            bool flag = FindImage(ref m_targetPos);
            return flag;
        }

        private bool FindImage(ref Point point)
        {
            // 加载要查找的图片
            //string templatePath = @"path\to\your\template.png";
            string templatePath = txtFilePath.Text;
            Bitmap targetBitmap = new Bitmap(templatePath);

            bool bFind = Lib.GbfLib.ImageGbf.MatchImage_InScreen(targetBitmap, 0.8f, ref point);
            point.X += targetBitmap.Width / 2;
            point.Y += targetBitmap.Height / 2;

            return bFind;
        }

        private void SimulateMouseClick()
        {
            // 模拟鼠标点击
            //MouseClick(100, 100);
            int posX = (int)m_targetPos.X;
            int posY = (int)m_targetPos.Y;

            Lib.GbfLib.SimulateMouse.MouseClick_Left(posX, posY);
        }
    }
}