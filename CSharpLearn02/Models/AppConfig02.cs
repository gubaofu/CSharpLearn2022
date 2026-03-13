using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace CSharpLearn02.Models
{
    // 用于 XmlSerializer 读写的配置类示例
    // XmlSerializer 要求，类必须是 public
    public class AppConfig02
    {
        // 固定长度数组，示例
        private const int ArraySize = 4;

        private int[] _values = new int[ArraySize];// 默认初始化为 [0,0,0,0]

        // XmlSerializer 要求，要序列化的成员必须是 public 属性或字段，并且有 get 和 set
        public string DatabaseHost { get; set; } = "localhost";

        public int Port { get; set; } = 5432;
        public bool EnableLogging { get; set; } = true;

        public AppConfig02_Array ArrayConfig { get; set; } = new AppConfig02_Array();

        // 可修改 XML 元素名称
        [XmlElement(ElementName = "EditValue2")]
        public int value2 { get; set; } = 0;

        // 这个属性用于 XML 序列化（必须 public）
        [XmlArray("Values")]
        [XmlArrayItem("Item")]
        public int[] SerializableValues
        {
            get => _values;
            set
            {
                if (value == null)
                    _values = new int[ArraySize];
                else if (value.Length >= ArraySize)
                    Array.Copy(value, _values, ArraySize); // 截断
                else
                {
                    // 不足4个：复制已有，其余补0
                    Array.Copy(value, _values, value.Length);
                    for (int i = value.Length; i < ArraySize; i++)
                        _values[i] = 0; // 或其他默认值
                }
            }
        }

        // 对外提供安全的访问（始终返回长度为4的数组副本）
        // 只能整体设置，不能单独修改某个元素
        [XmlIgnore] // 不参与序列化
        public int[] Values
        {
            get => (int[])_values.Clone(); // 防止外部修改内部数组
            set
            {
                if (value == null || value.Length != ArraySize)
                    throw new ArgumentException($"数组长度必须为 {ArraySize}");
                _values = (int[])value.Clone();
            }
        }

        // XmlSerializer 要求必须有无参构造函数；
        public AppConfig02()
        { }

        public static AppConfig02 GetTestObj()
        {
            return new AppConfig02
            {
                DatabaseHost = "192.168.1.10",
                Port = 3306,
                EnableLogging = true
            };
        }
    }

    public class AppConfig02_Array
    {
        // 固定长度数组，示例
        private const int ArraySize = 4;

        private int[] _values = new int[ArraySize];// 默认初始化为 [0,0,0,0]

        // 这个属性用于 XML 序列化（必须 public）
        [XmlArray("Values")]
        [XmlArrayItem("Item")]
        public int[] SerializableValues
        {
            get => _values;
            set
            {
                if (value == null)
                    _values = new int[ArraySize];
                else if (value.Length >= ArraySize)
                    Array.Copy(value, _values, ArraySize); // 截断
                else
                {
                    // 不足4个：复制已有，其余补0
                    Array.Copy(value, _values, value.Length);
                    for (int i = value.Length; i < ArraySize; i++)
                        _values[i] = 0; // 或其他默认值
                }
            }
        }

        // 对外提供安全的访问（始终返回长度为4的数组副本）
        // 只能整体设置，不能单独修改某个元素
        [XmlIgnore] // 不参与序列化
        public int[] Values
        {
            get => (int[])_values.Clone(); // 防止外部修改内部数组
            set
            {
                if (value == null || value.Length != ArraySize)
                    throw new ArgumentException($"数组长度必须为 {ArraySize}");
                _values = (int[])value.Clone();
            }
        }

        // XmlSerializer 要求必须有无参构造函数；
        public AppConfig02_Array()
        { }
    }
}