using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace CSharpLearn
{
    public class StructType
    {
    }

    // LayoutKind.Sequential 作用：
    /* 如果一个 struct 没有标记 StructLayout，或者指定为 LayoutKind.Auto，CLR（运行时）时，
     * 会自动 重排字段顺序 以节省内存（交换字段位置、字段对齐和填充优化），这种重排是为了提高性能，但会导致内存布局与 C/C++ 结构体不一致。
     * 
     * 使用 LayoutKind.Sequential 的作用：字段严格按照声明顺序排列（不能自动交换字段顺序），内存布局可预测，这样就能与 C/C++ 结构体顺序一致；
     * 
     * CharSet 作用：当结构体包含字符串（如 ByValTStr）时，还应指定字符集。CharSet.Ansi：对应 C++ 中 ANSI 字符串（char*）
     */
    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Ansi)]
    public struct MyStruct
    {
        public int id;
        public float value;

        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
        public string name;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)]
        public string addr;

        // MarshalAs 作用
        /* MarshalAs 是 C# 与非托管世界沟通的“翻译官”，它确保数据在两种不同内存管理和类型系统之间能够正确、安全地传递。
         * 在 C# 中，MarshalAs 特性，用于控制 非托管代码（Unmanaged Code）与托管代码（Managed Code）之间数据类型的封送（Marshaling）过程。
         * 简单来说，当你通过 P/Invoke 调用 Windows API、使用 COM 互操作，或者与非托管 DLL 交互时，.NET 运行时需要知道如何将托管类型（如 string、int[]、bool 等）转换为非托管类型（如 char*、int*、BOOL 等），反之亦然。
         * MarshalAs 特性就是用来明确指定这种 转换方式 的。
         * 
         * 处理复杂数据结构：如数组、字符串、结构体、委托等在托管和非托管之间传递时，需要明确其布局和格式。    
         * 虽然 .NET 有默认的封送机制，但在涉及底层 API 调用时，显式使用 MarshalAs 可以避免很多潜在的兼容性问题。
         */
        // 示例
        // 字符串 封送
        [MarshalAs(UnmanagedType.LPStr)]
        string lpText_ansi; // 指定使用 ANSI 字符串（char*）
        [MarshalAs(UnmanagedType.LPWStr)]
        string lpText_unicode; // 指定使用 Unicode 字符串（wchar_t*）
        [MarshalAs(UnmanagedType.LPTStr)]
        string lpText; // 指定使用 TStr（即根据 CharSet 决定是 ANSI 还是 Unicode）
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 10)]
        public int[] Points; // 指定数组大小为10；
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
        public string name2; // ByVal：表示数据是“按值传递”的，即数据直接内联存储在结构体内部，而不是通过指针引用。
                             // TStr：表示“类型字符串”（Type String），它的实际编码格式取决于 StructLayout 的 CharSet 属性；
                             // SizeConst, 指定字符串的固定大小；
                             // ByValTStr：组合起来就是内联的、固定长度的、null 结尾的字符串。
    }

    // 非内存对齐结构体，不内存对齐的数据；
    // 在C++中自动内存对齐，char 按1字节对齐，int按4字节对齐，float按4字节对齐，double按8字节对齐
    // 建议：应该避免使用非内存对齐的数据，不同的平台自动对齐规则可能不同；
    [StructLayout(LayoutKind.Sequential)]
    public struct NoAlignedStruct
    {
        public byte data1;

        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)]
        public byte[] data2;

        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 3)]
        public byte[] data3;

        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
        public byte[] data4;

        public int count;
    }

    // 强制1字节对齐
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct AlignedStruct_1Byte
    {
        // 不内存对齐的数据；建议：应该避免使用非内存对齐的数据
        public byte data1;

        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)]
        public byte[] data2;

        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 3)]
        public byte[] data3;

        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
        public byte[] data4;

        public int count;
    }
}
