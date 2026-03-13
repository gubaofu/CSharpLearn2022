using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CSharpLearn.Learn.LearnIO
{
    public class LearnCompress
    {
        public static void Test()
        {
            string fileName = "LearnCompress01.dat";

            string dataWrite = "Hello, gbf";
            StringBuilder stringBuilder = new StringBuilder(dataWrite.Length * 100);
            for (int i = 0; i < 100; i++)
            {
                stringBuilder.Append(dataWrite);
            }
            SaveCompress(fileName, stringBuilder.ToString());

            string data = LoadCompress(fileName);
            string dataSingle = data.Substring(0, data.Length / 100);
            Debug.WriteLine(dataSingle);
        }

        private static void SaveCompress(string fileName, string data)
        {
            FileStream fileStream = new FileStream(fileName, FileMode.Create, FileAccess.Write);
            GZipStream gZipStream = new GZipStream(fileStream, CompressionMode.Compress);
            StreamWriter writer = new StreamWriter(gZipStream);
            writer.Write(data);
            gZipStream.Close();
        }

        private static string LoadCompress(string fileName)
        {
            FileStream fileStream  = new FileStream(fileName, FileMode.Open, FileAccess.Read);
            GZipStream gZipStream = new GZipStream(fileStream, CompressionMode.Decompress);
            StreamReader reader = new StreamReader(gZipStream);
            string data = reader.ReadToEnd();
            reader.Close();
            return data;
        }

    }
}
