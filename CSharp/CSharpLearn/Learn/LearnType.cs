using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace CSharpLearn.Learn
{
    public class LearnType
    {
        public static void Test()
        {
            LearnType learnType = new LearnType();

            learnType.Type_Length();
        }

        private void Type_Length()
        {
            int len = 0;
            Type type;

            len = sizeof(bool);
            Debug.WriteLine($"bool, {len}"); // size = 1;

            len = sizeof(long);
            Debug.WriteLine($"long, {len}"); // size = 4;

            len = sizeof(double);
            Debug.WriteLine($"double, {len}");

            type = typeof(double);
            len = Marshal.SizeOf(type);
            Debug.WriteLine($"Type={type.Name}, {len}");


            type = typeof(bool);
            len = Marshal.SizeOf(type);
            Debug.WriteLine($"Type={type.Name}, {len}"); // size = 4;
                                                         // 在 C# 中，调用 Marshal.SizeOf(typeof(bool)) 返回 4（而不是你预期的 1），这是有意设计的行为，原因在于：
                                                         // Marshal.SizeOf 返回的是该类型在 非托管内存（unmanaged memory） 中的布局大小，而非其在.NET 托管堆中的实际大小。
            type = typeof(short);
            len = Marshal.SizeOf(type);
            Debug.WriteLine($"Type={type.Name}, {len}");

        }

    }
}
