using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharpLearn.Learn
{
    class LearnFile
    {
        string filePath = "C:\\test.txt";

        /*
         C#中的流

string filePath = "C:\\test.txt";
// 文件流
FileStream fileStream = new FileStream(filePath,FileMode.Create,  FileAccess.ReadWrite, FileShare.ReadWrite);
// 文本读写
StreamReader streamReader = new StreamReader(fileStream);
StreamWriter streamWriter = new StreamWriter(fileStream);
// 二进制读写
BinaryReader binaryReader = new BinaryReader(fileStream);
BinaryWriter binaryWriter = new BinaryWriter(fileStream);
// 内存流
MemoryStream memoryStream = new MemoryStream();
binaryReader = new BinaryReader(fileStream);
binaryWriter = new BinaryWriter(fileStream);
         */

        void Learn_Stream()
        {

            // C# 中的流
            // 文件流
            FileStream fileStream = new FileStream(filePath, FileMode.Create, FileAccess.ReadWrite, FileShare.ReadWrite);

            // 文本读写
            StreamReader streamReader = new StreamReader(fileStream);
            StreamWriter streamWriter = new StreamWriter(fileStream);

            // 二进制读写
            BinaryReader binaryReader = new BinaryReader(fileStream);
            BinaryWriter binaryWriter = new BinaryWriter(fileStream);

            // 内存流
            MemoryStream memoryStream = new MemoryStream();
            binaryReader = new BinaryReader(fileStream);
            binaryWriter = new BinaryWriter(fileStream);
        }


        // 写文件，文本文件
        void FileWrite_Text()
        {
            string[] names = new string[] { "Zara Ali", "Nuha Ali" };

            try
            {
                using (StreamWriter sw = new StreamWriter("names.txt"))
                {
                    foreach (string s in names)
                    {
                        sw.WriteLine(s);

                    }
                }
            }
            catch (Exception e)
            {
                // 向用户显示出错消息
                Console.WriteLine("The file could not be write:");
                Console.WriteLine(e.Message);
            }
        }

        // 读文件，文本文件
        void FileRead_Text()
        {
            try
            {
                // 创建一个 StreamReader 的实例来读取文件 
                // using 语句也能关闭 StreamReader
                using (StreamReader sr = new StreamReader("c:/jamaica.txt", Encoding.UTF8))
                {
                    string line;

                    // 从文件读取并显示行，直到文件的末尾 
                    while ((line = sr.ReadLine()) != null)
                    {
                        Console.WriteLine(line);
                    }
                }
            }
            catch (Exception e)
            {
                // 向用户显示出错消息
                Console.WriteLine("The file could not be read:");
                Console.WriteLine(e.Message);
            }
        }

        // 文件读写，按字节
        void FileWrite_Byte_old()
        {
            FileStream fs;
            byte[] buf;
            long bufLen;

            // 创建文件
            try
            {
                fs = new FileStream(filePath, FileMode.Create);
            }
            catch (IOException e)
            {
                Console.WriteLine(e.Message + "\n Cannot create file.");
                return;
            }

            // 写入文件
            try
            {
                bufLen = 128;
                buf = new byte[bufLen];
                for (int i = 0; i < bufLen; i++)
                {
                    buf[i] = (byte)i;
                }
                fs.Write(buf, 0, (int)bufLen);
            }
            catch (IOException e)
            {
                Console.WriteLine(e.Message + "\n Cannot write to file.");
            }

            // 需要手动关闭
            fs.Close();
        }

        void FileWrite_Byte()
        {
            byte[] buf;
            long bufLen;

            // using 语句也能关闭 FileStream
            try
            {
                using (FileStream fs = new FileStream(filePath, FileMode.Create))
                {
                    bufLen = 128;
                    buf = new byte[bufLen];
                    for (int i = 0; i < bufLen; i++)
                    {
                        buf[i] = (byte)i;
                    }
                    fs.Write(buf, 0, (int)bufLen);
                }
            }
            catch (IOException e)
            {
                // 向用户显示出错消息
                Console.WriteLine("The file could not be write:");
                Console.WriteLine(e.Message);
            }
        }

        void FileRead_Byte_old()
        {
            FileStream fs;
            byte[] buf;
            long bufLen;

            // 创建文件
            try
            {
                fs = new FileStream(filePath, FileMode.Open);
            }
            catch (IOException e)
            {
                Console.WriteLine(e.Message + "\n Cannot open file.");
                return;
            }

            // 写入文件
            try
            {
                bufLen = fs.Length;
                buf = new byte[bufLen];
                fs.Read(buf, 0, (int)bufLen);
            }
            catch (IOException e)
            {
                Console.WriteLine(e.Message + "\n Cannot read to file.");
            }

            // 需要手动关闭
            fs.Close();
        }

        void FileRead_Byte()
        {
            byte[] buf;
            long bufLen;

            // using 语句也能关闭 FileStream
            try
            {
                using (FileStream fs = new FileStream(filePath, FileMode.Open))
                {
                    bufLen = fs.Length;
                    buf = new byte[bufLen];
                    fs.Read(buf, 0, (int)bufLen);
                }
            }
            catch (IOException e)
            {
                // 向用户显示出错消息
                Console.WriteLine(e.Message + "\n Cannot open file.");
                Console.WriteLine(e.Message);
            }
        }

        // 文件读写，二进制文件
        void FileWrite_Binary()
        {
            BinaryWriter bw;
            BinaryReader br;
            int i = 25;
            double d = 3.14157;
            bool b = true;
            string s = "I am happy";

            // 创建文件
            try
            {
                bw = new BinaryWriter(new FileStream(filePath, FileMode.Create));
            }
            catch (IOException e)
            {
                Console.WriteLine(e.Message + "\n Cannot create file.");
                return;
            }

            // 写入文件
            try
            {
                bw.Write(i);
                bw.Write(d);
                bw.Write(b);
                bw.Write(s);
            }
            catch (IOException e)
            {
                Console.WriteLine(e.Message + "\n Cannot write to file.");
            }

            // 需要手动关闭
            bw.Close();
        }

        // 文件读写，二进制文件
        void FileRead_Binary()
        {
            BinaryReader br;

            // 读取文件
            try
            {
                br = new BinaryReader(new FileStream("mydata", FileMode.Open));
            }
            catch (IOException e)
            {
                Console.WriteLine(e.Message + "\n Cannot open file.");
                return;
            }
            try
            {
                int i;
                double d;
                bool b;
                string s;

                i = br.ReadInt32();
                Console.WriteLine("Integer data: {0}", i);
                d = br.ReadDouble();
                Console.WriteLine("Double data: {0}", d);
                b = br.ReadBoolean();
                Console.WriteLine("Boolean data: {0}", b);
                s = br.ReadString();
                Console.WriteLine("String data: {0}", s);
            }
            catch (IOException e)
            {
                Console.WriteLine(e.Message + "\n Cannot read from file.");
                return;
            }

            // 需要手动关闭
            br.Close();
        }

    }
}

