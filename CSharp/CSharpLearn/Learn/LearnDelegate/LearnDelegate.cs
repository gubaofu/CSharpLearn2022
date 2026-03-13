using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

/*
 C# 委托（Delegate）

委托（Delegate） 是一种类型安全的函数指针。
C# 中的委托（Delegate）类似于 C 或 C++ 中函数的指针。
委托，对某个方法的引用的一种类型变量。

所有的委托（Delegate）都派生自 System.Delegate 类。

应用：
用于事件处理、回调函数、LINQ 等操作。
     */

namespace CSharpLearn.Learn.LearnDelegate
{
    class LearnDelegate
    {
        // 委托，函数类型签名;
        // 声明委托, 即是声明函数类型
        public delegate int NumberChanger(int n);
        public Action<int> ValueChange;
        public Func<int, int> ValueChange2;
        
        public static void Test()
        {
            // 创建委托实例
            NumberChanger nc;
            NumberChanger nc1 = new NumberChanger(AddNum);
            NumberChanger nc2 = new NumberChanger(MultNum);

            // 使用委托对象调用方法
            nc1(25);
            Console.WriteLine("Value of Num: {0}", getNum());
            nc2(5);
            Console.WriteLine("Value of Num: {0}", getNum());

            // 委托多播
            nc = nc1;
            nc += nc2;

            nc(5);
            Console.WriteLine("Value of Num: {0}", getNum());
        }

        static int num = 10;
        public static int AddNum(int p)
        {
            num += p;
            return num;
        }

        public static int MultNum(int q)
        {
            num *= q;
            return num;
        }

        // 将委托作为参数传入
        public static int CalculateNumByDelegate(NumberChanger changer)
        {
            changer(5); 
            return num;
        }

        public static int getNum()
        {
            return num;
        }

    }
}
