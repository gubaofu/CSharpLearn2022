using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace CSharpLearn.Learn
{
    class LearnMarshal
    {
        // Marshal 作用
        /* 主要用于在托管代码（Managed Code）和非托管代码（Unmanaged Code）之间进行互操作（Interop）。
         * Marshal 类是 System.Runtime.InteropServices 命名空间中的一个核心类
         * 简单来说，Marshal 类的作用就是“桥梁”，让C#等托管语言能够 调用C/C++编写的DLL、操作系统API（如Windows API），或者与底层内存直接交互。
         * 
         * 主要作用和常见应用场景：
         *  内存管理;
         *  结构体与指针的转换;
         *  字符串转换;
         *  调用非托管函数（P/Invoke辅助）
         *  获取函数指针和委托转换;
         *  与其他COM/Win32 API交互;
         *  
         *  注意：
         *      不当使用可能导致内存泄漏、访问冲突或程序崩溃。
         *      在现代C#开发中，应尽量避免直接使用 Marshal，优先使用安全的P/Invoke声明或更高层次的抽象。
         *      但在需要高性能或与底层系统深度集成时，Marshal 是不可或缺的工具。
         */

        public void Test_Memory()
        {
            /* 1. 内存管理：对 非托管内存 的直接操作能力：
            分配内存：Marshal.AllocHGlobal()、Marshal.AllocCoTaskMem() 用于在非托管堆上分配内存。
            释放内存：Marshal.FreeHGlobal()、Marshal.FreeCoTaskMem() 用于释放通过上述方法分配的内存。
            等同于C 语言中的 malloc()、free()。
            注意：使用 AllocHGlobal 等方法分配的内存必须手动释放，否则会造成内存泄漏。

            复制数据：Marshal.Copy() 可以在托管数组和非托管内存块之间复制数据。
             */

           
            IntPtr ptr = Marshal.AllocHGlobal(100);  // 分配100字节的非托管内存
            try
            {
                // 向内存写入数据
                Marshal.WriteInt32(ptr, 42);

                // 读取数据
                int value = Marshal.ReadInt32(ptr);
                Console.WriteLine(value); // 输出: 42
            }
            finally
            {
                // 必须释放内存
                Marshal.FreeHGlobal(ptr);
            }
        }

        public void Test_StructPtr()
        {
            /* 2. 结构体与指针的转换：
             * 当调用非托管API时，常常需要将C#中的结构体传递给非托管函数。Marshal 提供了相关方法：
                结构体转指针：Marshal.StructureToPtr() 将托管结构体的内容复制到非托管内存中。
                指针转结构体：Marshal.PtrToStructure() 从非托管内存中读取数据并填充到托管结构体中。
                获取结构体大小：Marshal.SizeOf<T>() 获取 托管类型 在 非托管内存中 占用的字节数。
             */
        }

        public void Test_String()
        {
            /* 3. 字符串转换：
             * 在 C#托管字符串（string）和 非托管字符串（如 char* 或 wchar_t*）之间进行转换：
                C#字符串 转 非托管字符串：Marshal.StringToHGlobalAnsi()、Marshal.StringToHGlobalUni()
                从非托管指针读取C#字符串：Marshal.PtrToStringAnsi()、Marshal.PtrToStringUni()
             */
        }

        public void Test_PInvoke()
        {
            /* 4. 调用非托管函数（P/Invoke辅助）：
             * P/Invoke 是一种调用非托管代码的方式，使 C#代码 有调用 非托管函数 的能力，主要通过 [DllImport] 特性完成。
                P/Invoke（全称 Platform Invocation Services，平台调用服务）是 .NET 框架提供的一项技术，
                它允许托管代码（如 C#、VB.NET 编写的程序）调用非托管代码中的函数，特别是 Windows API 或其他用 C/C++ 等语言编写的 动态链接库（DLL） 中的函数。
                简单来说，P/Invoke 就是 .NET 程序“走出”托管环境，去调用操作系统或其他原生库功能的桥梁。
             * Marshal 为 P/Invoke 提供了一些方法，用于简化 P/Invoke 调用。
                获取函数指针：Marshal.GetFunctionPointerForDelegate() 获取指定委托的函数指针。
                获取类型大小：Marshal.SizeOf<T>() 获取托管类型在非托管内存中的大小。
                获取字段偏移量：Marshal.OffsetOf<T>(string fieldName) 获取字段相对于结构体的偏移量。
             */
        }

        public void Test_GetFunctionPointerForDelegate()
        {
            /* 5. 获取函数指针和委托转换
             * Marshal.GetFunctionPointerForDelegate()：将托管委托（Delegate）转换 为非托管函数指针，常用于将C#方法作为回调函数传递给非托管代码。
             * Marshal.GetDelegateForFunctionPointer()：将非托管函数指针 转换为 托管委托，用于调用通过指针获取的函数。
             */
        }

        public void Test_Other()
        {
            /* 6. 与其他COM/Win32 API交互
             * Marshal 类提供了大量与COM对象、Windows句柄（Handle）、异常处理等相关的工具方法，例如：
                Marshal.GetHRForException()：将 .NET异常 转换为 COM 的 HRESULT。
                Marshal.ThrowExceptionForHR()：根据 HRESULT 抛出相应的 .NET异常。
                Marshal.ReadInt32() / Marshal.WriteInt32()：从指定 内存地址 读取或写入32位整数。
             */
        }
    }
}
