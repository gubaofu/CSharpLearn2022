using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CSharpLearn
{
    public partial class FormDraw : Form
    {
        public FormDraw()
        {
            InitializeComponent();
        }

        private void FormDraw_Load(object sender, EventArgs e)
        {
            //this.pictureBox1;
        }

        private void btnDraw_Click(object sender, EventArgs e)
        {
            Graphics g = this.CreateGraphics();
            Draw(g);

            Image image = new Bitmap(this.pictureBox1.Width, this.pictureBox1.Height);
            Graphics gPic = Graphics.FromImage(image);
            Draw(gPic);
            this.pictureBox1.Image = image;
        }

        private void btnTest_Click(object sender, EventArgs e)
        {
            Gbf_Lib.Gbf_Draw.Test();
        }

        private void Draw(Graphics g)
        {
            int len = 50;
            int x = 0, y = 0;

            // 绘制直线
            x = 0;
            y = 0;
            g.DrawLine(Pens.Red, x, y, len, len);

            // 绘制矩形
            x += len;
            y = 0;
            g.DrawRectangle(Pens.Red, x, y, len, len);
            // 填充矩形
            x += len;
            y = 0;
            g.FillRectangle(Brushes.Gray, x,y, len, len);

            // 绘制圆、椭圆
            x += len;
            y = 0;
            g.DrawEllipse(Pens.Red, x,y, len, len);

            x += len;
            y = 0;
            g.FillEllipse(Brushes.Gray, x,y, len, len);

            // 绘制多边形，Polygon 多边形；
            Point[] points2 = new Point[] { new Point(100, 50), new Point(150, 50), new Point(125, 75), new Point(150, 100), new Point(100, 100) };
            g.DrawPolygon(Pens.Red, points2);
            g.FillPolygon(Brushes.Gray, points2);

            // 曲线 ================================
            // 绘制弧线，arc 弧线；
            g.DrawArc(Pens.Purple, new Rectangle(10, 200, 100, 50), 0, 180);

            // 绘制曲线，curve 曲线，平滑样条曲线；
            Point[] points = new Point[] { new Point(50, 50), new Point(100, 50), new Point(100, 100) };
            g.DrawCurve(Pens.Red, points);

            // 贝塞尔曲线：使用 DrawBezier 方法绘制三次贝塞尔曲线
            g.DrawBezier(Pens.Red, new Point(10, 350), new Point(50, 400), new Point(100, 300), new Point(150, 350));
            Point[] splinePoints = { new Point(10, 350), new Point(50, 400), new Point(100, 300), new Point(150, 350) };
            g.DrawCurve(Pens.Blue, splinePoints);

            // 绘制字符串 =================================
            x = 50;
            y = 150;
            string text = "Hello World";
            Font font = new Font("Arial", 12);
            g.DrawString(text, font, Brushes.Red, x, y);

            // 绘制图片 =================================
            x = 150;
            y = 150;
            Image image = Image.FromFile("Image\\Scan.jpg");
            g.DrawImage(image, x, y, 100, 100);

            // 路径：使用 GraphicsPath 对象来创建复杂的路径，并使用 DrawPath 和 FillPath 方法绘制或填充路径。
            GraphicsPath path = new GraphicsPath();
            path.AddEllipse(new Rectangle(10, 500, 100, 50));
            path.AddRectangle(new Rectangle(120, 500, 100, 50));
            g.DrawPath(Pens.Red, path);
            g.FillPath(Brushes.LightBlue, path);

            // 剪裁区域：可以设置一个剪裁区域，限制绘图操作仅限于该区域内。
            g.SetClip(new Rectangle(10, 550, 100, 50));
            g.FillRectangle(Brushes.DarkGreen, new Rectangle(0, 550, 200, 50));
        }

    }
}
