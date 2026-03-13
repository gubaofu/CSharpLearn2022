using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharpLearn.Learn
{
    public class LearnNull
    {
        public class Data
        {
            public int m_nValue;
            public int m_count;
        }

        public static void test()
        {
            //Fun1();
            Fun2();
        }

        public static void Fun1()
        {
            uint? value = null;

            // null和任何非null值的比较结果都为false
            bool flag = value < 0;
            bool flag2 = value >= 0;
            Console.WriteLine("null < 0 为 " + flag.ToString());
            Console.WriteLine("null >= 0 为 " + flag2.ToString());
        }

        public static void Fun2()
        {
            // null 与 数值比较，结果为false
            if (null > 0)
            {
                Debug.WriteLine("null > 0, true");
            }
            else
            {
                Debug.WriteLine("null > 0, false");
            }


            // 空条件运算符
            // ?. 若为空，则短路不执行，并返回 null
            LearnNull obj = new LearnNull();
            obj._data = null;

            if (obj._data?.m_count > 0)
            {
                Debug.WriteLine("m_count > 0, true");
            }
            else
            {
                Debug.WriteLine("m_count > 0, false");
            }

            var value = obj._data?.m_count;
            if (value > 0)
            {
                Debug.WriteLine("m_count > 0, true");
            }
            else
            {
                Debug.WriteLine("m_count > 0, false");
            }

            // 空合并运算符 ??
            bool? flag = obj._data?.m_count > 0;
            if (flag == true)
            {
                Debug.WriteLine("flag, true");
            }
            else if(flag == false)
            {
                 Debug.WriteLine("flag, false");
            }
            else if(flag == null)
            {
                 Debug.WriteLine("flag, null");
            }
            else
            {
                 Debug.WriteLine("flag, unknow");
            }
        }

        #region Fields
        private Data _data;
        #endregion
    }
}
