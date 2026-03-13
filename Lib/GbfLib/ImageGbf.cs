using Emgu.CV.CvEnum;
using Emgu.CV;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lib.GbfLib
{
    public class ImageGbf
    {
        // 截屏，捕获屏幕
        public static Bitmap CaptureScreen()
        {
            if (Screen.PrimaryScreen == null)
            {
                Debug.WriteLine("can not catch screen");
                throw new InvalidOperationException("can not catch screen");
            }
            Rectangle bounds = Screen.PrimaryScreen.Bounds;

            Bitmap bitmap = new Bitmap(bounds.Width, bounds.Height, System.Drawing.Imaging.PixelFormat.Format24bppRgb);
            //using (Bitmap bitmap = new Bitmap(Screen.PrimaryScreen.Bounds.Width, Screen.PrimaryScreen.Bounds.Height))
            using (Graphics g = Graphics.FromImage(bitmap))
            {
                //g.CopyFromScreen(bounds.X, bounds.Y, 0, 0, bitmap.Size);
                g.CopyFromScreen(Point.Empty, Point.Empty, bounds.Size);
                return bitmap; // 返回的 bitmap 不能被销毁
            }
        }

        // 在屏幕上匹配目标图片
        public static bool MatchImage_InScreen(Bitmap targetBmp, float matchThreshold, ref Point point)
        {
            Bitmap bitmap = CaptureScreen();
            return MatchImage(bitmap, targetBmp, matchThreshold, ref point);
        }

        // 在指定图片中匹配目标图片；
        // 返回是否匹配成功，匹配位置通过 point 返回
        // 使用 Emgu_CV包 进行图像匹配
        public static bool MatchImage(Bitmap baseBmp, Bitmap targetBmp, float matchThreshold, ref Point point)
        {
            bool bFind = false;

            if (baseBmp == null || targetBmp == null)
            {
                return false;
            }

            Mat screenMat = baseBmp.ToMat();
            Mat targetMat = targetBmp.ToMat();

            // 使用Emgu CV进行图像匹配
            using (Mat resultMat = new Mat())
            {
                // 使用模板匹配方法
                CvInvoke.MatchTemplate(screenMat, targetMat, resultMat, TemplateMatchingType.CcoeffNormed);

                // 获取最佳匹配位置
                double minVal = 0, maxVal = 0;
                Point minLoc = new Point();
                Point maxLoc = new Point();
                CvInvoke.MinMaxLoc(resultMat, ref minVal, ref maxVal, ref minLoc, ref maxLoc);

                // 如果匹配值足够大，则认为找到了图片
                if (maxVal > matchThreshold) // 0.8是一个阈值，可以根据实际情况调整
                {
                    Debug.WriteLine($"Image match，pos({maxLoc.X}, {maxLoc.Y}), matchVal={maxVal}");
                    point.X = maxLoc.X;
                    point.Y = maxLoc.Y;
                    bFind = true;
                }
                else
                {
                    Debug.WriteLine("Image not match");
                    bFind = false;
                }
            }

            return bFind;
        }
    }
}