using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharpLearn
{
    public class MyBase
    {
        public int a;
        public int b;
        private int c;

        public MyBase()
        {
            a = 1;
            b = 2;
        }

        public override string ToString()
        {
            return string.Format($"MyBase({a}, {b})");
        }

        /// <summary>
        /// 测试
        /// </summary>
        public void Test()
        {
            c = 3;
        }


    }
}
