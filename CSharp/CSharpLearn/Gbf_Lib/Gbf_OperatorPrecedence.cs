using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharpLearn.Gbf_Lib
{
    /* 运算符 优先级
     * 
     */
    class Gbf_OperatorPrecedence
    {
        public static void Test()
        {
            FunPlus();
        }

        private static void FunPlusPlus()
        {
            int temp = 0;
            int val = 5;
            temp = 1 * val++ + 2 * val++;
            // temp = 17, val = 7;
            // 则上式等价于：
            val = 5;
            int temp1 = val++;
            int temp2 = val++;
            temp = 1 * temp1 + 2 * temp2;
            // “后缀++”优先级高于“*”，

            int val2 = val;
        }

        private static void FunPlus()
        {
            int temp = 0;
            int v1, v2;

            // 2个“+”
            v1 = 5;
            v2 = 10;
            temp = v1 + +v2;

            // 3个“+”
            v1 = 5;
            v2 = 10;
            temp = v1++ + v2; // v1先用后加1

            v1 = 5;
            v2 = 10;
            temp = v1 + (++v2);// v2先加1后用

            // 4个“+”
            v1 = 5;
            v2 = 10;
            temp = v1++ + +v2;

            // 5个“+”
            v1 = 5;
            v2 = 10;
            temp = v1++ + ++v2;
        }
    }
}
