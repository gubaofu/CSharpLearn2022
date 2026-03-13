using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharpLearn.Learn.LearnString
{
    public class LearnChar
    {
        public void Test()
        { 
        }

        #region C#，检查byte是否是字母数字

        // 检查byte是否是字母数字
        public static bool CheckLetterOrDigit(byte value)
        {
            if (value <= 255 && char.IsLetterOrDigit((char)value))
            {
                return true;
            }
            else
            {
                return false;
            }

            // 问题： char.IsLetterOrDigit，检查值为255，也是true；
            /* 在 .NET 中，char.IsLetterOrDigit(char c) 是基于 Unicode（UTF-16）标准实现的。
             * 而 (char)255 在 Unicode 中表示字符 ÿ（小写 Y 横线变音符），它属于 Unicode 字母类别，因此被认为是字母。
             */

            // 若仅检测 ASCII 字符，则使用以下代码：
            if (value > 127)
            {
               return false;
            }
            return char.IsLetterOrDigit((char)value);
        }
        #endregion =======================================================================================================
    }
}
