using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices; // 导入dll
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CSharpLearn
{
    public partial class FormCppDll : Form
    {
        public FormCppDll()
        {
            InitializeComponent();
        }

        private void FormCppDll_Load(object sender, EventArgs e)
        {
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int value = ImportCppDll.AddNumbers(12, 34);
            Debug.WriteLine(value.ToString());

            TestString();
            TestStruct();
        }

        private void TestString()
        {
            // 字符串传递，直接使用 string，但要注意字符编码；

            int len = ImportCppDll.GetStringLen("hello!");
            Debug.WriteLine(len.ToString());

            IntPtr intPtr = ImportCppDll.GetString();
            string msg = Marshal.PtrToStringAnsi(intPtr);
            Debug.WriteLine(msg);

            // 字符串返回 ===========================
            intPtr = ImportCppDll.GetStringHello_old("C#.");
            msg = Marshal.PtrToStringAnsi(intPtr);
            Debug.WriteLine(msg); // 功能不能达到预期；

            // 字符串返回
            StringBuilder output = new StringBuilder(256); // 预分配缓冲区
            ImportCppDll.GetStringHello("C#.", output, output.Capacity);
            Debug.WriteLine(output.ToString());
        }

        private void TestStruct()
        {
            // Struct 传递 ============================
            MyStruct data = new MyStruct();
            data.id = 1;
            data.value = 2.0f;
            data.name = "C#.";
            data.addr = "ImportCppDll.cs";
            ImportCppDll.TestStruct(ref data);

            var data2 = new NoAlignedStruct();
            data2.data1 = 1;
            data2.data2 = new byte[] { 2, 3 };
            data2.data3 = new byte[] { 4, 5, 6 };
            data2.data4 = new byte[] { 7, 8, 9, 10 };
            data2.count = 11;
            ImportCppDll.TestStruct_NoAligned(ref data2);

            var data3 = new AlignedStruct_1Byte();
            data3.data1 = 1;
            data3.data2 = new byte[] { 2, 3 };
            data3.data3 = new byte[] { 4, 5, 6 };
            data3.data4 = new byte[] { 7, 8, 9, 10 };
            data3.count = 11;
            ImportCppDll.TestStruct_Aligned_1Byte(ref data3);

            var data4 = new NoAlignedStruct();
            data4.data1 = 1;
            data4.data2 = new byte[] { 2, 3 };
            data4.data3 = new byte[] { 4, 5, 6 };
            data4.data4 = new byte[] { 7, 8, 9, 10 };
            data4.count = 11;

            // 如果遇到无法处理的情况，则可转为 byte[] 使用内存交互；
            // strut 转为 byte[]
            //得到结构体大小
            int size = Marshal.SizeOf(data4);
            byte[] bytes = new byte[size];
            //分配结构体大小的内存空间
            IntPtr structPtr = Marshal.AllocHGlobal(size);
            Marshal.StructureToPtr(data4, structPtr, true); // 将 结构体 转 字节数组
            //从内存空间拷到byte数组
            Marshal.Copy(structPtr, bytes, 0, size);
            //释放内存空间
            Marshal.FreeHGlobal(structPtr);

            ImportCppDll.TestStruct_ByteArr(bytes);

            // 查看1字节对齐的结构体内存数值 =================
            size = Marshal.SizeOf(data3);
            //分配结构体大小的内存空间
            structPtr = Marshal.AllocHGlobal(size);
            Marshal.StructureToPtr(data3, structPtr, true); // 将 结构体 转 字节数组
        }

        private void button2_Click(object sender, EventArgs e)
        {
        }
    }
}