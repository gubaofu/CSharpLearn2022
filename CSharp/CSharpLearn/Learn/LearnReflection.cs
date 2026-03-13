using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharpLearn.Learn
{
    class LearnReflection
    {
        public static void Test()
        {
            Test_Reflection();
        }

        /* 使用 Reflection反射，可以获得类或方法上的 Attribute特性
         * 使用 Reflection反射，可以遍历 类的方法名
         */
        private static void Test_Reflection()
        {
            // 测试 LearnAttribute.Rectangle 类
            LearnAttribute.Rectangle r = new LearnAttribute.Rectangle(4.5, 7.5);
            r.Display();

            // 测试反射
            Type type = typeof(LearnAttribute.Rectangle);

            // 使用反射的功能，GetCustomAttributes，获取 Rectangle 上的特性 ======================
            // 方法一：
            System.Reflection.MemberInfo info = type; // type 继承  System.Reflection.MemberInfo
            foreach (object attribute in info.GetCustomAttributes(true))
            {
                // GetCustomAttributes 参数 inherit，表示是否查找继承链上的属性
                Console.WriteLine($"MemberInfo  get attribute, {attribute}"); // 显示 Attribute 类名

                LearnAttribute.MyAttr_DeBugInfo dbi = (LearnAttribute.MyAttr_DeBugInfo)attribute;
                if (null != dbi)
                {
                    dbi.WriteInfo();
                }
            }
            
            // 方法二：
            foreach (object attribute in type.GetCustomAttributes(true))
            {
                Console.WriteLine($"type get attribute, {attribute}"); // 显示 Attribute 类名

                LearnAttribute.MyAttr_DeBugInfo dbi = (LearnAttribute.MyAttr_DeBugInfo)attribute;
                if (null != dbi)
                {
                    dbi.WriteInfo();
                }
            }

            // 用反射功能，GetMethods，遍历类型中的方法 ==================
            foreach (System.Reflection.MethodInfo m in type.GetMethods())
            {
                Console.WriteLine($"MethodInfo, {m}");

                // 获得方法上的特性
                foreach (object a in m.GetCustomAttributes(true))
                {
                    LearnAttribute.MyAttr_DeBugInfo dbi = a as LearnAttribute.MyAttr_DeBugInfo;
                    if (null != dbi)
                    {
                        dbi.WriteInfo();
                    }
                }
            }
        }

        public interface IMediaFormat
        {
            string Extension { get; }
            Decoder GetDecoder();
        }

    }
}



namespace TestSpace
{
    public class TestClass
    {
        private string _value;
        public TestClass()
        {
        }
        public TestClass(string value)
        {
            _value = value;
        }
        public string GetValue(string prefix)
        {
            if (_value == null)
                return "NULL";
            else
                return prefix + "  :  " + _value;
        }
        public string Value
        {
            get
            {
                if (_value == null)
                    return "NULL";
                else
                    return _value;
            }
            set => _value = value;
        }
    }
}






