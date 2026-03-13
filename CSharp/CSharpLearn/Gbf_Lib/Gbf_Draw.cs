using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CSharpLearn.Gbf_Lib
{
	class Gbf_Draw
	{
		public static void Test()
		{
			CreateBitmapFromStringTest();
		}

		/// <summary>
		/// 图片裁剪，生成新图，保存在同一目录下,名字加_new，格式1.png 新图1_new.png
		/// </summary>
		/// <param name="picPath">要修改图片完整路径</param>
		/// <param name="x">修改起点x坐标</param>
		/// <param name="y">修改起点y坐标</param>
		/// <param name="width">新图宽度</param>
		/// <param name="height">新图高度</param>
		public static void caijianpic(String picPath, int x, int y, int width, int height)
		{
			//图片路径
			String oldPath = picPath;
			//新图片路径
			String newPath = System.IO.Path.GetExtension(oldPath);
			//计算新的文件名，在旧文件名后加_new
			newPath = oldPath.Substring(0, oldPath.Length - newPath.Length) + "_new" + newPath;
			//定义截取矩形
			System.Drawing.Rectangle cropArea = new System.Drawing.Rectangle(x, y, width, height);
			//要截取的区域大小
			//加载图片
			System.Drawing.Image img = System.Drawing.Image.FromStream(new System.IO.MemoryStream(System.IO.File.ReadAllBytes(oldPath)));
			//判断超出的位置否
			if ((img.Width < x + width) || img.Height < y + height)
			{
				MessageBox.Show("裁剪尺寸超出原有尺寸！");
				img.Dispose();
				return;
			}
			//定义Bitmap对象
			System.Drawing.Bitmap bmpImage = new System.Drawing.Bitmap(img);
			//进行裁剪
			System.Drawing.Bitmap bmpCrop = bmpImage.Clone(cropArea, bmpImage.PixelFormat); // ***核心代码
																							//保存成新文件
			bmpCrop.Save(newPath);
			//释放对象
			img.Dispose();
			bmpCrop.Dispose();
		}
		/// <summary>
		/// 调用此函数后使此两种图片合并，类似相册，有个
		/// 背景图，中间贴自己的目标图片
		/// </summary>
		/// <param name="sourceImg">粘贴的源图片</param>
		/// <param name="destImg">粘贴的目标图片</param>
		public static Image CombinImage(string sourceImg, string destImg)
		{
			Image imgBack = System.Drawing.Image.FromFile(sourceImg); //相框图片 
			Image img = System.Drawing.Image.FromFile(destImg); //照片图片
																//从指定的System.Drawing.Image创建新的System.Drawing.Graphics       
			Graphics g = Graphics.FromImage(imgBack);
			//g.DrawImage(imgBack, 0, 0, 148, 124); // g.DrawImage(imgBack, 0, 0, 相框宽, 相框高);
			g.FillRectangle(System.Drawing.Brushes.Black, -50, -50, (int)212, ((int)203));//相片四周刷一层黑色边框，这里没有，需要调尺寸																			  
																						  //g.DrawImage(img, 照片与相框的左边距, 照片与相框的上边距, 照片宽, 照片高);
			g.DrawImage(img, -50, -50, 212, 203);
			GC.Collect();
			string saveImagePath = sourceImg.Substring(sourceImg.LastIndexOf(".")) + "_new.png";
			//save new image to file system.
			imgBack.Save(saveImagePath, ImageFormat.Png);
			return imgBack;
		}
		/// <summary>
		/// 图片复制拼接排列
		/// </summary>
		/// <param name="srcBmp">原始图像</param>
		/// <param name="pieceX">X方向个数</param>
		/// <param name="pieceY">Y方向个数</param>
		/// <param name="gapX">X方向间距</param>
		/// <param name="gapY">Y方向间距</param>
		/// <returns></returns>
		public static Bitmap PieceBmp(Bitmap srcBmp, int pieceX, int pieceY, int gapX, int gapY)
		{
			if (srcBmp == null)
			{
				return null;
			}
			if (pieceX < 1 || pieceY < 1 )
			{
				return srcBmp;
			}

			var width = srcBmp.Width * pieceX + gapX*(pieceX -1);
			var height = srcBmp.Height *pieceY + gapY*(pieceY -1);

			Bitmap newBmp = new Bitmap(width, height);	// 初始化画布(最终的拼图画布)并设置宽高
			Graphics g = Graphics.FromImage(newBmp);	// 初始化画板
			// 将画布涂为白色
			g.FillRectangle(Brushes.White, new Rectangle(0, 0, width, height));

			for (int x = 0; x < pieceX; x++)
			{
				for (int y = 0; y < pieceY; y++)
				{
					g.DrawImage(srcBmp, x *(srcBmp.Width + gapX), y *(srcBmp.Height + gapY), srcBmp.Width, srcBmp.Height);
				}
			}
			return newBmp;
		}

        public static Bitmap CreateBitmapFromString(string text, Font font, Color backgroundColor, Color textColor)
        {
            // 创建一个临时的Graphics对象，用于测量文本尺寸
            Graphics tmpGraphics = Graphics.FromImage(new Bitmap(1, 1));
            SizeF textSize = tmpGraphics.MeasureString(text, font);// 测量文本的尺寸

            // 创建一个具有适当尺寸的Bitmap对象
            Bitmap bitmap = new Bitmap((int)textSize.Width + 2, (int)textSize.Height + 2); // 添加额外的填充

            // 从新创建的Bitmap对象获取Graphics对象
            using (Graphics graphics = Graphics.FromImage(bitmap))
            {
                // 填充背景颜色
                graphics.Clear(backgroundColor);

                // 设置文字颜色
                Brush textBrush = new SolidBrush(textColor);

                // 定义文本输出的位置
                PointF point = new PointF(1, 1); // 考虑到之前添加的填充

                // 在Bitmap上绘制字符串
                graphics.DrawString(text, font, textBrush, point);

                // 释放资源
                textBrush.Dispose();
            }

            return bitmap;
        }

		public static void CreateBitmapFromStringTest()
		{
			// 使用示例
            string text = "Hello, World!";
            Font font = new Font("Arial", 16);
            Color backgroundColor = Color.LightBlue;
            Color textColor = Color.Red;

            Bitmap bitmap = CreateBitmapFromString(text, font, backgroundColor, textColor);
            // 将bitmap保存为文件或进行其他操作
            bitmap.Save("output.png", ImageFormat.Png);
        }
    }
}
