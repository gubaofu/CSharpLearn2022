using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CSharpLearn.Gbf_Lib
{
    public struct SlotsData
    {
        public int row; // 插槽行数
        public int col; // 插槽列数
        public int startX; // 插槽起始位置
        public int startY;
        public int gapX;   // 插槽间距
        public int gapY;
        public int sizeX; // 插槽大小
        public int sizeY;

        public int slotSelIndex; // 选中的插槽
    }

    class GbfDraw
    {
        public PictureBox picShow;
        bool isDrag = false; // 是否拖拽
        Point zoomMidPosPic = new Point(); // 缩放的中心位置，在实际图片上的
        Point zoomMidPosPicOld = new Point(); // 保存前一次的位置
        Point posBefDrag = new Point(); //拖动前的位置
        Bitmap orgBmp;
        public SlotsData slotsData;

        public GbfDraw(PictureBox pictureBox, Bitmap orgBmp, SlotsData slotsData)
        {
            picShow = pictureBox;
            zoomMidPosPic.X = 0;
            zoomMidPosPic.Y = 0;
            this.orgBmp = orgBmp;
            this.slotsData = slotsData;
        }

        public static Bitmap GetResizeBmp(Bitmap orgBm, int width, int height)
        {
            // 计算缩放倍数
            double zoom = 1;
            double temp = 0;

            zoom = (double)orgBm.Width / width;
            temp = (double)orgBm.Height / height;
            if (zoom < temp)
            {
                zoom = temp;
            }
            width = (int)(orgBm.Width / zoom);
            height = (int)(orgBm.Height / zoom);

            //新建一个bmp图片
            Bitmap bitmap = new System.Drawing.Bitmap(width, height);

            //新建一个画板
            Graphics g = System.Drawing.Graphics.FromImage(bitmap);

            //设置高质量插值法
            g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.High;

            //设置高质量,低速度呈现平滑程度
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality;

            //清空画布并以透明背景色填充
            g.Clear(Color.Transparent);

            //在指定位置并且按指定大小绘制原图片的指定部分
            g.DrawImage(orgBm, new Rectangle(0, 0, width, height), new Rectangle(0, 0, orgBm.Width, orgBm.Height), GraphicsUnit.Pixel);

            return bitmap;
        }


        /// <summary>
        /// 画插槽位置
        /// </summary>
        /// <param name="orgBmp"></param>
        /// <returns></returns>
         public static Bitmap DrawSlots(Bitmap orgBmp, SlotsData slotsData)
        {
            Pen penNotSel = new Pen(Color.Yellow, 2);
            Pen penSel = new Pen(Color.Red, 2);
            Pen curPen;
            Brush brushNotSel = Brushes.Yellow;
            Brush brushSel = Brushes.Red;
            Brush curBrush;
            Bitmap bm = new Bitmap(orgBmp);
            Graphics g = Graphics.FromImage(bm);  //新建画图工具
            Font font;  //字体  
            int x, y;
            string msg;
            SizeF size;

            int slotsCount = slotsData.row * slotsData.col;
            Rectangle[] slotRects = new Rectangle[slotsCount];

            if (slotsData.sizeX == 0 || slotsData.sizeY == 0)
            {
                return bm;
            }
            // 计算插槽区域
            for (int i = 0; i < slotsData.row; i++)
            {
                for (int j = 0; j < slotsData.col; j++)
                {
                    x = (slotsData.startX + (slotsData.sizeX + slotsData.gapX) * j)*orgBmp.Width /100;
                    y = (slotsData.startY + (slotsData.sizeY + slotsData.gapY) * i)*orgBmp.Height/100;
                    slotRects[i * slotsData.col + j] = new Rectangle(x, y, slotsData.sizeX * orgBmp.Width / 100, slotsData.sizeY * orgBmp.Height / 100);
                }
            }

            // 画插槽区域
            font = new Font("宋体", slotsData.sizeY * orgBmp.Height / 110);   
            for (int i = 0; i < slotsCount; i++)
            {

                if (slotsData.slotSelIndex == i + 1)
                {
                    curPen = penSel;
                    curBrush = brushSel;
                }
                else
                {
                    curPen = penNotSel;
                    curBrush = brushNotSel;
                }
                g.DrawRectangle(curPen, slotRects[i]);
                msg = (i + 1).ToString();
                size = g.MeasureString(msg, font);
                x = slotRects[i].X + (slotRects[i].Width - (int)size.Width) / 2;
                y = slotRects[i].Y + (slotRects[i].Height - (int)size.Height) / 2;
                g.DrawString(msg, font, curBrush, x, y);
            }

            return bm;
        }

        public void Draw()
        {
            picShow.Image.Dispose();
            picShow.Image = DrawSlots(orgBmp, slotsData);
        }

        #region  鼠标操作

        // 鼠标拖拽 画的图像
        public void picBoxShow_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                isDrag = true;
                zoomMidPosPicOld = zoomMidPosPic;
                posBefDrag = e.Location;
            }
        }

        public void picBoxShow_MouseUp(object sender, MouseEventArgs e)
        {
            if (isDrag)
            {
                isDrag = false;
                //zoomMidPosPic
            }
        }

        public void picBoxShow_MouseMove(object sender, MouseEventArgs e)
        {
            if (isDrag)
            {
                zoomMidPosPic.X = zoomMidPosPicOld.X + e.Location.X - posBefDrag.X;
                zoomMidPosPic.Y = zoomMidPosPicOld.Y + e.Location.Y - posBefDrag.Y;
                Draw();
            }
        }
        #endregion
    }
}
