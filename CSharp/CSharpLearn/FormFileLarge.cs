using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using System.Runtime.InteropServices;

namespace CSharpLearn
{
    public partial class FormFileLarge : Form
    {
        public FormFileLarge()
        {
            InitializeComponent();
        }

        private void btnCreateLargeFile_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "Data Files(*.large)|*.large";//设置文件后缀的过滤  All files(*.*)|*.*
            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                CreateLargeFile(saveFileDialog.FileName);
                MessageBox.Show("OK");
            }
        }

        private void btnReadLargeFile_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Data Files(*.large)|*.large";//设置文件后缀的过滤  All files(*.*)|*.*
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                ReadLargeFile(openFileDialog.FileName);
            }
        }

        private void btnMomory_Click(object sender, EventArgs e)
        {
            // 释放内存测试
            for (int i = 0; i < 3; i++)
            {
                //FastReleaseMemory();
                BadWayToNewMemory();
            }

            //// 转换测试
            //Ptr2Array();
        }

        // 功能函数 ====================================================================================================================
        void CreateLargeFile(string filePath)
        {
            // StreamWriter 处理文本文件
            //using (StreamWriter sw = new StreamWriter(filePath))
            //{

            //}

            using (BinaryWriter bw = new BinaryWriter(new FileStream(filePath, FileMode.Create)))
            {// 使用using，用完自动释放资源
             //   用途：清理非托管资源，不受GC控制的资源。Using结束后会隐式的调用Disposable方法

                int sizeMB = 1024 * 10;// 10G文件

                // 创建1M空间
                byte[] buf = new byte[1024 * 1024];
                for (int i = 0; i < buf.Length; i++)
                {
                    buf[i] = (byte)i;
                }

                for (int i = 0; i < sizeMB; i++)
                {
                    bw.Write(buf);
                }
                bw.Flush();
                bw.Close();
            }
        }
        
        void ReadLargeFile(string filePath)
        {
            byte[] buf;
            int bufSize = 1024 * 1024 * 64;
            byte[] bufData = new byte[bufSize];
            long readCount = 0;  // 记录读取字节数
            using (FileStream fileStream = new FileStream(filePath, FileMode.Open))
            {
                long fileSize = fileStream.Length;

                // 使用 FileStream 读文件流
                //fileStream.Read(bufData, 0, bufData.Length);

                // StreamReader 读字符

                // 使用 BinaryReader 读二进制
                using (BinaryReader br = new BinaryReader(fileStream))
                {
                    // ReadBytes 使用知识点：
                    // 参数为 int，必须为非负数，否则报异常。
                    // 最大读取 2^31 - 1 个字节数据，即 (2 GB - 1B)。
                    int size = (int)(1024L * 1024 * 1024 * 2 - 1);
                    /* 当读文件大小超出系统内存时，系统报异常：
                       System.OutOfMemoryException:“Exception of type 'System.OutOfMemoryException' was thrown.”
                       内存溢出异常
                    */

                    // 系统自动分配内存
                    //buf = br.ReadBytes(size);

                    // 自己分配内存
                    DateTime startTime = DateTime.Now;
                    for (int i = 0; i < fileSize / bufData.Length; i++)
                    {
                        br.Read(bufData, 0, bufData.Length);
                        readCount += bufData.Length;
                    }
                    var timeLen =  DateTime.Now - startTime;
                    Console.WriteLine(timeLen.TotalMilliseconds.ToString());
                }
            }
            
        }

        /// <summary>
        /// 分配内存的坏方法
        /// </summary>
        void BadWayToNewMemory()
        {
            int bufSize = 1024 * 1024 * 64;
            byte[] bufData = new byte[bufSize];
            // 函数退出时，不会立即释放内存。因为内存回收由GC在某时刻自动实现。
            // 重复调用时，会重复申请内存，进程将占用大量内存。

            System.Threading.Thread.Sleep(2000);
        }


        /// <summary>
        /// 快速释放大数组内存
        /// </summary>
        void FastReleaseMemory()
        {
            int size = 1024 * 1024 * 16;//长度
            IntPtr buffer = Marshal.AllocHGlobal(sizeof(int) * size);
            System.Threading.Thread.Sleep(2000);
            Marshal.FreeHGlobal(buffer); // 立即释放内存
            System.Threading.Thread.Sleep(2000);
        }

        /// <summary>
        /// Marshal 分配内存的操作
        /// </summary>
        void MarshalAllocMemory()
        { 
            // 使用 Marshal（元帅，提纲）
            /* Marshal 是一个提供 COM 互操作的方法的类。
             * 命名空间 System.Runtime.InteropServices，运行时 互操作服务
             * Marshal 申请内存类似 C 语言中申请内存。
             */
            int size = 1024 * 1024 * 64;//长度
            IntPtr buffer = Marshal.AllocHGlobal(sizeof(int) * size);
            //Marshal分配空间不会初始化，和 C 语言相同。
            // 使用 new byte[100] 会自动初始化。
            // 用完要手动释放  Marshal.FreeHGlobal(buffer);

            // 第 k 个元素修改
            /* 数组读写使用的两个方法: StructureToPtr 和 PtrToStructure 。
             * StructureToPtr 是从指定类型写到指针，
             * PtrToStructure 就是从指针指向的地方开始读数据，读指定类型的数据。
             * 所以可以从 Marshal 把一个类型使用另一个类型来读取。实现类似 C 语言中的Union。
             * 但是一般需要读取的类型都需要是确定类型大小的，如 char 可以、string 不可以。
             * StructureToPtr 是对指定指针写入指定的类型，同样也是需要确定这个类型的大小，如可以写入 char 但是不可以写入 string。
             */
            int k = 3;
            IntPtr ptr; // 位置指针
            int val; // 值

            ptr = buffer + k * sizeof(int);
            val = Marshal.PtrToStructure<int>(ptr);
            Console.WriteLine("val = " + val); // 这时的值是不确定。因为Marshal分配空间不会初始化，和 C 语言相同。

            val = 123;
            Marshal.StructureToPtr(val, ptr, false);

            val = Marshal.PtrToStructure<int>(ptr);
            Console.WriteLine("val = " + val);

            //遍历
            Console.WriteLine("遍历");
            for (int i = 0; i < 10; i++)
            {
                ptr = buffer + i * sizeof(int);
                Console.WriteLine(Marshal.PtrToStructure<int>(ptr));
            }

            /* 
             * 使用 Marshal 是比较安全，因为 ms（微软）做了很多处理，但是也会让程序闪退，如下面的代码
             */
            try
            {
                ptr = buffer + (size * 10) * sizeof(int);
                val = Marshal.PtrToStructure<int>(ptr);
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }

            /* 会出现异常 System.AccessViolationException，这个异常是无法 catch 的，所以使用的时候最好封装一下
             *      “System.AccessViolationException”类型的未经处理的异常在 未知模块
             *      尝试读取或写入受保护的内存。这通常指示其他内存已损坏
             * 
             * 如果需要 catch 那么请在 app.config 添加下面的代码：
                    <?xml version="1.0" encoding="utf-8" ?>
                    <configuration>
                        <runtime>
                            <legacyCorruptedStateExceptionsPolicy enabled="true" />
                        </runtime>
                    </configuration>
             * 然后在 Main 函数添加 HandleProcessCorruptedStateExceptions ，请看代码：
                    [HandleProcessCorruptedStateExceptions]
                    static void Main(string[] args)
                    {
                        AppDomain.CurrentDomain.UnhandledException += CurrentDomain_UnhandledException;

                        for (int i = 0; i < 100000; i++)
                        {
                            try
                            {
                                Foo();
                            }
                            catch (Exception e)
                            {
                                Console.WriteLine(e);
                            }
                        }
                    }
                    这时可以看到进入 UnhandledException ，但是无法接住，软件还是会崩溃
             */

            // 释放内存
            /* 因为这个申请是没有经过管理的，所以要手动释放。如果没有手动释放，那么就出现内存泄露。
             * 释放速度很快
             */
            Marshal.FreeHGlobal(buffer);
        }

        void Ptr2Array()
        {
            int size = 1024 * 1024 * 4;
            byte[] buf = new byte[size];
            IntPtr bufMarshal = Marshal.AllocHGlobal(size);
            IntPtr ptr;

            Marshal.Copy(bufMarshal, buf, 0, buf.Length); // 从指针 IntPtr 拷贝到数组
            for (int i = 0; i < 10; i++)
            {
                Console.WriteLine(buf[i]); // 打印
                buf[i] = (byte)i; // 改写
            }

            Marshal.Copy(buf, 0, bufMarshal, size); // 从 数组拷贝到指针 IntPtr
            for (int i = 0; i < 15; i++)
            {
                ptr = bufMarshal + i;
                Console.WriteLine(Marshal.PtrToStructure<byte>(ptr)); // 打印
            }

            Marshal.FreeHGlobal(bufMarshal);


            // 数组转 IntPtr ==============================
            // 最简单的方法
            unsafe
            {
                fixed (byte* pointer = buf)
                {
                    ptr = new IntPtr(pointer);
                }
            }
            // 略纠结的办法
            // 用这种方法需要维持buf的引用 否则会被gc回收。
            IntPtr pArray = Marshal.UnsafeAddrOfPinnedArrayElement(buf, 0);
        }
    }

}
