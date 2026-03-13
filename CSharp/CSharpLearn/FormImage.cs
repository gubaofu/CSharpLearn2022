using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CSharpLearn
{
    public partial class FormImage : Form
    {
        string m_filePath = ".\\Image\\Koala.jpg";

        public FormImage()
        {
            InitializeComponent();
        }

        private void FormImage_Load(object sender, EventArgs e)
        {
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            pictureBox1.Image = LoadImageFromFile(m_filePath);
        }

        private void btnDelFile_Click(object sender, EventArgs e)
        {
            File.Delete(m_filePath);

        }

        // 加载后，释放占用资源
        void LoadImage_Test(int value)
        {
            Image img;
            Bitmap bmp;

            switch (value)
            {
                case 0:
                    img = Image.FromFile(m_filePath);
                    // Image.FromFile 加载文件后，资源一直被占用
                    File.Delete(m_filePath);// System.IO.IOException: 
                                            // '文件“E:\Git\CSharpLearn\CSharpLearn\bin\Debug\Image\Koala.jpg”正由另一进程使用，因此该进程无法访问此文件。'
                    break;
                case 1:
                    img = Image.FromFile(m_filePath);
                    pictureBox1.Image = img.Clone() as Image; // 使用 clone, 但实际上是浅拷贝，仍然占用资源
                    File.Delete(m_filePath);// System.IO.IOException: 
                                            // '文件“E:\Git\CSharpLearn\CSharpLearn\bin\Debug\Image\Koala.jpg”正由另一进程使用，因此该进程无法访问此文件。'
                    break;
                case 2:
                    img = Image.FromFile(m_filePath);
                    pictureBox1.Image = img.Clone() as Image; // 使用 clone, 但实际上是浅拷贝，仍然占用资源
                    img.Dispose(); // 此处释放资源，但仍然占用资源，应该是被 pictureBox1.Image 占用

                    File.Delete(m_filePath);// System.IO.IOException: 
                                            // '文件“E:\Git\CSharpLearn\CSharpLearn\bin\Debug\Image\Koala.jpg”正由另一进程使用，因此该进程无法访问此文件。'
                    break;
                case 3:
                    img = Image.FromFile(m_filePath);
                    img.Dispose(); // 可以正确释放资源
                    File.Delete(m_filePath); // 删除文件不会报错
                    break;
                case 4:
                    img = Image.FromFile(m_filePath);
                    pictureBox1.Image = img.Clone() as Image; // 使用 clone, 但实际上是浅拷贝，仍然占用资源
                    img.Dispose(); // 此处释放资源，但仍然占用资源，应该是被 pictureBox1.Image 占用
                    pictureBox1.Dispose(); // 再释放资源，文件仍被占用，不知原因

                    File.Delete(m_filePath);// System.IO.IOException: 
                                            // '文件“E:\Git\CSharpLearn\CSharpLearn\bin\Debug\Image\Koala.jpg”正由另一进程使用，因此该进程无法访问此文件。'
                    break;
                case 5:
                    img = Image.FromFile(m_filePath);
                    pictureBox1.Image = img.Clone() as Image; // 使用 clone, 但实际上是浅拷贝，仍然占用资源
                    img.Dispose(); // 此处释放资源，但仍然占用资源，应该是被 pictureBox1.Image 占用
                    pictureBox1.Image.Dispose(); // 正确释放资源
                    pictureBox1.Image = null; // 释放资源后，需要重置为null，否则控件无法正常显示。
                    // 文件资源是被正确释放了，但图像无法保持显示

                    File.Delete(m_filePath);// 正确删除
                    break;
                case 6:
                    // 有什么方法，加载图片后，释放文件资源，仍能显示图像
                    pictureBox1.Image = LoadImageFromFile(m_filePath);
                    File.Delete(m_filePath);// 正确删除
                    break;
                case 7:
                    bmp = new Bitmap(m_filePath);
                    pictureBox1.Image = bmp.Clone() as Bitmap; // 使用 clone, 但实际上是浅拷贝，仍然占用资源
                    bmp.Dispose(); // 此处释放资源，但仍然占用资源，应该是被 pictureBox1.Image 占用
                    File.Delete(m_filePath);// System.IO.IOException: 
                                            // '文件“E:\Git\CSharpLearn\CSharpLearn\bin\Debug\Image\Koala.jpg”正由另一进程使用，因此该进程无法访问此文件。'
                    break;
                case 8:
                    bmp = new Bitmap(m_filePath);
                    pictureBox1.Image = bmp.Clone() as Bitmap; // 使用 clone, 但实际上是浅拷贝，仍然占用资源
                    bmp.Dispose(); // 此处释放资源，但仍然占用资源，应该是被 pictureBox1.Image 占用
                    pictureBox1.Image.Dispose();
                    pictureBox1.Image = null;
                    File.Delete(m_filePath);// 正确删除
                    break;
                default:
                    break;
            }
        }

        /* 在开发过程中，当多个线程使用该jpg图片时也会出现资源被占用的异常情况，这是因为Image.FromFile方法读取图片会一直占用图片资源，
         * 可将 Image.FromFile(JpgPath)换为文件流方式使用图片，代码如下
         */
        Image LoadImageFromFile(string filePath)
        {
            // 加载 文件流
            FileStream fs = new FileStream(filePath, FileMode.Open, FileAccess.Read);
            int byteLength = (int)fs.Length;
            byte[] fileBytes = new byte[byteLength];
            fs.Read(fileBytes, 0, byteLength);
            fs.Close();

            return Image.FromStream(new MemoryStream(fileBytes));
        }
        
        private void btnDebug_Click(object sender, EventArgs e)
        {
            LoadImage_Test(8);
        }

    }
}
