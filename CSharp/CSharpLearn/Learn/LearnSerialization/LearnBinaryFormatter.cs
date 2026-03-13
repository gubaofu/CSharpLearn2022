using CSharpLearn.Model;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms.VisualStyles;

namespace CSharpLearn.Learn.LearnSerialization
{
    public class LearnBinaryFormatter
    {
        public static void Test()
        {
            // BinaryFormatter 序列化和反序列化
            // 注意：BinaryFormatter 已被标记为过时，不推荐用于新开发。建议使用更安全的替代方案，如 System.Text.Json 或 Newtonsoft.Json 进行序列化。

            string fileName = "Products_Binary.bin";

            try
            {
                // Create products.
                List<Product> products = Product.GetDataForTest();

                Console.WriteLine("Products to save:");
                foreach (Product product in products)
                {
                    Console.WriteLine(product);
                }
                Console.WriteLine();

                // Get serializer.
                IFormatter serializer = new BinaryFormatter();

                // Serialize products.
                FileStream saveFile = new FileStream(fileName, FileMode.Create, FileAccess.Write);
                serializer.Serialize(saveFile, products);
                saveFile.Close();

                // Deserialize products.
                FileStream loadFile = new FileStream(fileName, FileMode.Open, FileAccess.Read);
                List<Product> savedProducts = serializer.Deserialize(loadFile) as List<Product>;
                loadFile.Close();

                Console.WriteLine("Products loaded:");
                foreach (Product product in savedProducts)
                {
                    Console.WriteLine(product);
                }
            }
            catch (SerializationException e)
            {
                Console.WriteLine("A serialization exception has been thrown!");
                Console.WriteLine(e.Message);
            }
            catch (IOException e)
            {
                Console.WriteLine("An IO exception has been thrown!");
                Console.WriteLine(e.ToString());
            }
        }

    }
}
