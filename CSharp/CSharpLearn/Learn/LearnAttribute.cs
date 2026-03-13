#define CONDITION_1
//#define CONDITION_2

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

/*
特性（Attribute）是用于声明性标签。
声明性标签，是通过放置在元素前的方括号（[ ]）来描述。 

.Net 框架提供了两种类型的特性：预定义特性 和 自定义特性。

.Net 框架提供了三种预定义特性：
* AttributeUsage, 自定义特性
* Conditional, 条件编译
* Obsolete, 标记丢弃；




     */

namespace CSharpLearn.Learn
{
    class LearnAttribute
    {
        public static void Test()
        {
            Test_Conditional();
            Test_Obsolete();
        }

        #region Conditional 条件编译 ===========================
        /*
Conditional，和“#define”结合使用，可以实现条件编译。
Conditional，标记 条件方法，其执行依赖于指定的预处理标识符。
             */
        public static void Test_Conditional()
        {
            Console.WriteLine("In Main function.");

            Logger.Fun1("do 1");
            Logger.Fun2("do 2");
        }
        
        public class Logger
        {
            [Conditional("CONDITION_1")]
            public static void Fun1(string message)
            {
                Console.WriteLine($"[CONDITION_1] {message}");
            }


            [Conditional("CONDITION_2")]
            public static void Fun2(string message)
            {
                Console.WriteLine($"[CONDITION_2] {message}");
            }
        }
        #endregion

        #region Obsolete 标记淘汰 ==============================================

        /*
[Obsolete( message, iserror)]
参数：
message，是一个字符串，描述淘汰原因，以及该用什么代替。
iserror，是一个布尔值。如果该值为 true，编译器应把该项目的使用当作一个错误。默认值是 false（编译器生成一个警告）。
             */

        public static void Test_Obsolete()
        {
            Console.WriteLine("In Main function.");

            OldMethod1();
            //OldMethod2();
            NewMethod();
        }

        [Obsolete("Don't use OldMethod1, use NewMethod instead")]
        static void OldMethod1()
        {
            Console.WriteLine("It is the old method 1");
        }

        [Obsolete("Don't use OldMethod2, use NewMethod instead", true)]
        static void OldMethod2()
        {
            Console.WriteLine("It is the old method 2");
        }

        static void NewMethod()
        {
            Console.WriteLine("It is the new method");
        }
        #endregion

        #region 自定义特性 =========================================

        // 自定义一个特性，继承 System.Attribute，并使用特性 AttributeUsage
        // 特性本质也是一个类，只是可用于声明标签。
        // 示例：一个自定义特性 MyAttr_DeBugInfo 被赋给类及其成员
        [AttributeUsage(AttributeTargets.Class | AttributeTargets.Constructor | AttributeTargets.Field | AttributeTargets.Method | AttributeTargets.Property,
            AllowMultiple = true)]
        public class MyAttr_DeBugInfo : System.Attribute
        {
            private int bugNo; // bug 编号
            private string developer; // 开发者
            private string lastReview; // 最新 review 时间
            public string message; // 补充信息

            public MyAttr_DeBugInfo(int bg, string dev, string d)
            {
                this.bugNo = bg;
                this.developer = dev;
                this.lastReview = d;
            }

            public int BugNo { get => bugNo; }
            public string Developer { get => developer; }
            public string LastReview { get => lastReview; }
            public string Message { get => message; set => message = value; }

            public void WriteInfo()
            {
                Console.WriteLine("Bug no: {0}", BugNo);
                Console.WriteLine("Developer: {0}", Developer);
                Console.WriteLine("Last Reviewed: {0}", LastReview);
                Console.WriteLine("Remarks: {0}", Message);
            }
        }


        // 应用自定义特性
        //通过把特性放置在紧接着它的目标之前，来应用该特性：
        [MyAttr_DeBugInfo(45, "Zara Ali", "12/8/2012", Message = "Return type mismatch")]
        [MyAttr_DeBugInfo(49, "Nuha Ali", "10/10/2012", Message = "Unused variable")]
        public class Rectangle
        {
            protected double length;
            protected double width;
            public Rectangle(double l, double w)
            {
                length = l;
                width = w;
            }

            [MyAttr_DeBugInfo(55, "Zara Ali", "19/10/2012", Message = "Return type mismatch")]
            public double GetArea()
            {
                return length * width;
            }

            [MyAttr_DeBugInfo(56, "Zara Ali", "19/10/2012")]
            public void Display()
            {
                Console.WriteLine("Length: {0}", length);
                Console.WriteLine("Width: {0}", width);
                Console.WriteLine("Area: {0}", GetArea());
            }
        }

        /*  
访问特性
特性的最终作用：通过 Reflection(反射) 来访问特性中的信息。
可以用 Reflection 反射类对象 来检索特性信息。
        参见：LearnReflection
         */
        #endregion

    }
}
