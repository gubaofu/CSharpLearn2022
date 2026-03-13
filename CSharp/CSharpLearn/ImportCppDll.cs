using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices; // 导入 dll，DllImport
using System.Text;
using System.Threading.Tasks;

namespace CSharpLearn
{
    class ImportCppDll
    {
        // C++ 编写的dll，不是可托管的组件，所以不能在工程中添加引用来使用，需要用 [DllImport]，动态导入dll；
        // C# 编写的dll，属于托管Com组件，可以直接在工程中添加引用，然后在代码里直接使用。

        /* 常见问题解决

"An attempt was made to load a program with an incorrect format."
平台不一致
C++ DLL 和 C# 项目必须是相同的架构（都选 x86 或 x64）

DllNotFoundException
找不到 DLL
确保DLL路径正确，且与C#项目的输出目录一致。

EntryPointNotFoundException
函数签名不对
检查函数是否正确定义为extern "C"，并使用工具（如Dependency Walker）验证导出名称。

调用约定不匹配
确保C#的CallingConvention与C++函数一致（如Cdecl或StdCall）。
         */

/* 如果在调试中要设置断点，需要再C#项目属性[Debug]中勾选“enable native code debug”
*/

        // 前提 DLL 和 EXE 在同一目录下
        // CallingConvention，调用 协定，Cdecl C/C++ 定义，
        [DllImport("CPPDLL.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern int AddNumbers(int a, int b);

        // CharSet，字符集，C#内存中都是用Unicode编码，但其他语言不一定，所以要知道字符集。
        // CharSet 属性：必须与 C++ 的字符类型一致：
        // CharSet.Ansi：对应 C++ 的 char*（多字节/ANSI）。
        // CharSet.Unicode：对应 C++ 的 wchar_t*（UTF-16，Windows 原生 Unicode）。
        [DllImport("CPPDLL.dll", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Ansi)]
        public static extern IntPtr GetString();

        [DllImport("CPPDLL.dll", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Ansi)]
        public static extern int GetStringLen(string msg);

        [DllImport("CPPDLL.dll", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Ansi)]
        public static extern IntPtr GetStringHello_old(string msg);

        [DllImport("CPPDLL.dll", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Ansi)]
        public static extern int GetStringHello(string input, StringBuilder output, int outputSize);

        // 使用 ref 是为了传递结构体指针（即 C++ 的 MyStruct* data）
        [DllImport("CPPDLL.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern void TestStruct(ref MyStruct data);

        [DllImport("CPPDLL.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern void TestStruct_NoAligned(ref NoAlignedStruct data);

        [DllImport("CPPDLL.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern void TestStruct_Aligned_1Byte(ref AlignedStruct_1Byte data);

        [DllImport("CPPDLL.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern void TestStruct_ByteArr(byte[] data);
    }
}
