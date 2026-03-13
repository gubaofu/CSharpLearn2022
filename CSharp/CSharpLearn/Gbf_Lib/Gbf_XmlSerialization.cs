using CSharpLearn.Properties;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Serialization;

namespace CSharpLearn.Gbf_Lib
{
    public class Gbf_XmlSerialization
    {
        static string m_filePath = ".\\settingTest.xml";

        public static void Test()
        {
            Department department = new Department();

            ClassRoom classRoom = new ClassRoom();
            classRoom.teacherId = 12;
            classRoom.studentNum = 100;

            Serialize(classRoom, m_filePath);

            //ClassRoom classRoomRead = (ClassRoom)Deserialize();
            ClassRoom newObj;
            Deserialize(out newObj, m_filePath);


            string msg = SerializeXml(classRoom);
        }

        [XmlRoot("department")]
        public class Department
        {
            public string DeptName { get; set; } = "研发部";

            [XmlAttribute("timestamp")]
            public int Timestamp = 10;
        }

        [Serializable]
        public struct ClassRoom
        {
            public int teacherId;
            public int studentNum;

            public Type GetType()
            {
                return typeof(ClassRoom);
            }
        }

        // 将数据 序列化 保存和加载 =============================================
        public static void Serialize_old1(object data)
        {
            XmlSerializer xmlSeri = new XmlSerializer(data.GetType());

            XmlSerializerNamespaces ns = new XmlSerializerNamespaces();
            ns.Add("", "");//把命名空间设置为空，这样就没有命名空间了

            XmlWriterSettings settings = new XmlWriterSettings();
            //去除xml声明
            settings.OmitXmlDeclaration = true;
            settings.Encoding = Encoding.Default;
            settings.ConformanceLevel = ConformanceLevel.Auto;
            settings.Indent = true;
            settings.IndentChars = "  ";

            // 其他参数保存：
            using (StreamWriter writer = new StreamWriter(m_filePath))
            {
                using (var xmlWriter = XmlWriter.Create(writer, settings))
                {
                    xmlSeri.Serialize(xmlWriter, data, ns);
                }
            }
        }


        public static void Serialize_v20251027(object data)
        {
            XmlSerializer xmlSeri = new XmlSerializer(data.GetType());
            FileStream fs = new FileStream(m_filePath, FileMode.Create);
            xmlSeri.Serialize(fs, data);
            fs.Close();
        }

        public static object Deserialize_v202510277()
        {
            if (!File.Exists(m_filePath))
            {
                return null;
            }

            XmlSerializer pXmlSerialize = new XmlSerializer(typeof(ClassRoom));
            FileStream fs = new FileStream(m_filePath, FileMode.Open);

           object data = (ClassRoom)pXmlSerialize.Deserialize(fs);

            fs.Close();

            return data;
        }


        private static void Serialize<T>(T obj, string filePath)
        {
            var xmlSeri = new XmlSerializer(typeof(T));

            //FileStream fs = new FileStream(m_filePath, FileMode.Create);
            //xmlSeri.Serialize(fs, obj);
            //fs.Close();

            using (var writer = new StreamWriter(filePath))
            {
                xmlSeri.Serialize(writer, obj);
            }
        }

        private static void Deserialize<T>(out T obj, string filePath)
        {
            if (!File.Exists(filePath))
            {
                //obj = default(T);
                //return;

                throw new FileNotFoundException($"File Not Found: {filePath}");
            }

            var xmlSeri = new XmlSerializer(typeof(T));

            //FileStream fs = new FileStream(filePath, FileMode.Open);
            //obj = (T)xmlSeri.Deserialize(fs);
            //fs.Close();

            using (var reader = new StreamReader(filePath))
            {
                obj = (T)xmlSeri.Deserialize(reader);
            }
        }

        // 以字符串形式返回
        public static string SerializeXml(object data)
        {
            using (StringWriter sw = new StringWriter())
            {
                XmlSerializer xz = new XmlSerializer(data.GetType());
                xz.Serialize(sw, data);
                return sw.ToString();
            }
        }

        // 以 数据流 形式返回
        public static MemoryStream SerializeXml_Stream(object data)
        {
            MemoryStream ms = new MemoryStream();
            StreamWriter sw = new StreamWriter(ms, Encoding.GetEncoding("GB2312"));
            XmlSerializer xz = new XmlSerializer(data.GetType());
            xz.Serialize(sw, data);
            return ms;
        }
    }
}
