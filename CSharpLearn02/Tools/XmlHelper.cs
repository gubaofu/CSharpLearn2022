using CSharpLearn02.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Serialization;

namespace CSharpLearn02.Tools
{
    public class XmlHelper
    {
        // C# 提供了多种方式处理 XML，最常用的是：
        // System.Xml.Serialization.XmlSerializer（推荐用于，对象 <-> XML）
        // XDocument / XmlDocument（适合手动构建或解析复杂 XML）
        //
        // 如果你希望支持更复杂的结构（如列表、嵌套对象），XmlSerializer 也能处理，只需确保类型正确并加上 [XmlArray]、[XmlElement] 等特性。

        public static void TestDemo()
        {
            string filePath = "config.xml";
            AppConfig02 obj = AppConfig02.GetTestObj();

            // 创建序列化器
            var serializer = new XmlSerializer(typeof(AppConfig02));

            // 写入文件
            using (var writer = new StreamWriter(filePath))
            {
                serializer.Serialize(writer, obj);
            }

            // 读取文件
            using (var reader = new StreamReader(filePath))
            {
                var objRd = (AppConfig02?)serializer.Deserialize(reader);

                if (objRd != null)
                {
                    Console.WriteLine($"Host: {objRd.DatabaseHost}");
                    Console.WriteLine($"Port: {objRd.Port}");
                    Console.WriteLine($"Logging: {objRd.EnableLogging}");
                }
            }
        }

        public static AppConfig02 LoadConfig(string filePath)
        {
            if (!File.Exists(filePath))
            {
                // 文件不存在，返回默认配置
                return new AppConfig02();
            }

            try
            {
                var serializer = new XmlSerializer(typeof(AppConfig02));
                using var reader = new StreamReader(filePath);
                var config = serializer.Deserialize(reader) as AppConfig02;
                return config ?? new AppConfig02(); // 若反序列化失败，返回默认值，防止返回 null
            }
            catch (Exception ex)
            {
                Console.WriteLine($"XmlHelper.LoadConfig: {ex.Message}");
                return new AppConfig02(); // 返回默认
            }
        }

        public static void SaveConfig(AppConfig02 config, string filePath)
        {
            try
            {
                var serializer = new XmlSerializer(typeof(AppConfig02));
                using var writer = new StreamWriter(filePath);
                serializer.Serialize(writer, config);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"XmlHelper.SaveConfig: {ex.Message}");
            }
        }

        public static void SaveToXml<T>(ObservableCollection<T> collection, string filePath)
        {
            var list = new List<T>(collection);

            SaveToXml(list, filePath);
        }

        public static void SaveToXml<T>(List<T> list, string filePath)
        {
            var serializer = new XmlSerializer(typeof(List<T>));

            using (var writer = new StreamWriter(filePath))
            {
                serializer.Serialize(writer, list);
            }
        }

        public static ObservableCollection<T> LoadFromXml<T>(string filePath)
        {
            var list = LoadList_FromXml<T>(filePath);

            return new ObservableCollection<T>(list);
        }

        public static List<T> LoadList_FromXml<T>(string filePath)
        {
            if (!File.Exists(filePath)) return new List<T>();

            var serializer = new XmlSerializer(typeof(List<T>));

            using (var reader = new StreamReader(filePath))
            {
                var list = (List<T>)(serializer.Deserialize(reader) ?? new List<T>());
                return list;
            }
        }
    }
}