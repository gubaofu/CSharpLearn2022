using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharpLearn.Gbf_Lib
{
    class Gbf_String
    {
        
        private void Learn()
        {
            string msg = "";
            double dValue = 1.23456789;

            // 字符串格式化 ============================================
            // 保留两位小数
            msg = dValue.ToString("0.00");
            msg = String.Format("{0:f2}", dValue);

            // 字符串 char，char数组
            msg = "A string";
            char ch = msg[3];
            char[] chs = msg.ToCharArray();

            // 转大小写
            msg = "A string";
            msg= msg.ToLower();
            msg = msg.ToUpper();

            // 删除 空格
            msg = " string ";
            msg = msg.Trim();
            msg = " string ";
            msg = msg.TrimStart();
            msg = " string ";
            msg = msg.TrimEnd();
            // 删除 其他字符
            msg = " ssstringggg ";
            msg = msg.Trim(new char[3] { ' ','s','g'});

            // 添加 空格
            msg = "string";
            msg = msg.PadLeft(10); // 在左侧添加空格，补齐长度到10
            msg = "string";
            msg = msg.PadRight(10);
            // 添加 其他字符
            msg = "string";
            msg = msg.PadLeft(10, '_');

            // 字符串分割
            msg = "A string";
            string[] strs = msg.Split(); // 用空格分割
            string[] strs2 = msg.Split(new char[2] { ' ', 'r' }); // 用其它字符分割

        }
    }
}
