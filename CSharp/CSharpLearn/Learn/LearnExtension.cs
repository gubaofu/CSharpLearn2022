using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharpLearn.Learn
{
    // 扩展方法
    public static class LearnExtension
    {
        public static void Test()
        {
            int a = 1;
            
            Console.WriteLine(a.GbfToString()); // 在自动补全提示中，可以看到扩展方法 GbfToString()
        }

        /* 扩展方法
         * 静态函数，this 声明，object 扩展目标类型，即给 object 类型 添加扩展方法；
         * 本质是使用静态函数处理该类型的对象，但在使用形式上可以作为类型中的方法；
         */
        public static string GbfToString(this object obj)
        { 
            return "gbf_" + obj.ToString();
        }

    }
}
