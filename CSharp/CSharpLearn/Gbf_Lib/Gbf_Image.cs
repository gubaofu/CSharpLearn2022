using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace CSharpLearn.Gbf_Lib
{
    public class Gbf_Image
    {
        public static void Test()
        {
            Bitmap bmp = new Bitmap("Image\\Test.png");

            TraverseBitmap(bmp);
            BitmapToByteArrayTest();

            bmp.Dispose();
        }

        public static Image LoadImageFromFile(string filePath)
        {
            // 加载 文件流
            FileStream fs = new FileStream(filePath, FileMode.Open, FileAccess.Read);
            int byteLength = (int)fs.Length;
            byte[] fileBytes = new byte[byteLength];
            fs.Read(fileBytes, 0, byteLength);
            fs.Close();

            return Image.FromStream(new MemoryStream(fileBytes));
        }

        public static void TraverseBitmap(Bitmap bitmap)
        {
            // 锁定位图以获取它的数据
            Rectangle rect = new Rectangle(0, 0, bitmap.Width, bitmap.Height);
            BitmapData bmpData = bitmap.LockBits(rect, ImageLockMode.ReadWrite, bitmap.PixelFormat);

            // 获取图像的第一行的地址
            IntPtr ptr = bmpData.Scan0;

            // 定义一个字节数组来保存图像数据
            int bytes = Math.Abs(bmpData.Stride) * bitmap.Height;
            byte[] rgbValues = new byte[bytes];

            // 将图像数据复制到字节数组中
            Marshal.Copy(ptr, rgbValues, 0, bytes);

            // 遍历图像数据
            for (int y = 0; y < bitmap.Height; y++)
            {
                for (int x = 0; x < bitmap.Width; x++)
                {
                    // 计算当前像素在数组中的索引位置
                    // 注意: 这里假设的是24位每像素格式。如果使用其他格式，计算方式会有所不同。
                    int pixelOffset = (y * bmpData.Stride) + (x * 3); // 3代表RGB三色通道

                    // 根据需要处理每个像素的数据
                    // 下面的例子只是简单地打印出每个像素的蓝色、绿色和红色分量
                    byte blue = rgbValues[pixelOffset];
                    byte green = rgbValues[pixelOffset + 1];
                    byte red = rgbValues[pixelOffset + 2];
                }
            }

            // 解锁位图
            bitmap.UnlockBits(bmpData);
        }

        public static byte[] BitmapToByteArray(Bitmap bitmap, ImageFormat format)
        {
            if (bitmap == null)
                return null;

            // 使用MemoryStream存储图像数据
            using (MemoryStream ms = new MemoryStream())
            {
                // 将Bitmap保存为指定格式到MemoryStream中
                bitmap.Save(ms, format);

                // 将MemoryStream中的数据转换为byte数组并返回
                return ms.ToArray();
            }
        }

        public static void BitmapToByteArrayTest()
        {
            // 使用示例
            // 假设bitmap是你之前创建或加载的Bitmap对象
            Bitmap bitmap = new Bitmap("Image\\Test.png"); // 或者使用任何方式获取的Bitmap对象
            byte[] byteArray = BitmapToByteArray(bitmap, ImageFormat.Png); // 也可以根据需要选择其他格式，如Jpeg

            // 确保在完成操作后释放bitmap资源
            bitmap.Dispose();
        }
    }
}
