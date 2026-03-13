using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Management;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace CSharpLearn.Gbf_Lib
{
    //定义内存的信息结构 
    [StructLayout(LayoutKind.Sequential)]
    public struct MEMORY_INFO
    {
        public uint dwLength;
        public uint dwMemoryLoad; // 内存正在使用
        public uint dwTotalPhys; // 物理内存
        public uint dwAvailPhys; // 可用内存
        public uint dwTotalPageFile;  // 交换文件总大小
        public uint dwAvailPageFile;  // 尚可交换文件大小
        public uint dwTotalVirtual;  // 总虚拟内存
        public uint dwAvailVirtual;  // 未用虚拟内存
    }

    /// <summary>
    /// 文件大小单位，包括从B至PB共六个单位。
    /// </summary>
    public enum FileSizeUnit
    {
        B,
        KB,
        MB,
        GB,
        TB,
        PB
    }

    public class Gbf_System
    {
        #region CPU Info
        public static float GetCPUUse()
        {
            float value; // CPU使用率

            //第一步，创建性能监视器对象，初始化CPU计数器
            PerformanceCounter pcCpuLoad = new PerformanceCounter("Processor", "% Processor Time", "_Total");

            // 第二步，获取CPU使用情况： 
            pcCpuLoad.MachineName = ".";
            value = pcCpuLoad.NextValue();
            
            return value;
        }

        public static int CPUCount { get => Environment.ProcessorCount; }

        #endregion


        #region 获得总物理内存、可用物理内存大小

        // 基于win32 API 实现 =====================================================================================

        //[DllImport("kernel32.dll ")]//调用系统DLL
        [DllImport("kernel32")]
        private static extern void GlobalMemoryStatus(ref MEMORY_INFO meminfo);

        // 弃用
        // 测试结果：系统有8G的物理内存，只获取到4G，并且可用内存为0，与事实不符。
        private static long GetMemoryUse()
        {
            // 获取系统中每个进程的信息
            // 每个进程都有独占的内存量，总和就是已用内存

            // 获得内存的占用大小
            long total = 0;

            Process[] processes = Process.GetProcesses();
            Process instance;

            total = 0;
            for (int i = 0; i < processes.Length; i++)
            {
                instance = processes[i];
                // instance.ProcessName;  // 进程名
                // instance.PrivateMemorySize64;  // 进程占用内存
                // instance.BasePriority   // 进程优先级

                total += instance.PrivateMemorySize64;
            }

            return total;
        }

        // 基于 System.Memanement.ManagementClass 实现 ============================================================================
        // 这个类是对硬件信息WMI的具体封装，具体相关内容可以参见 Windows Management Instrumentation。

        /// <summary>
        /// 获得物理内存的总大小，单位 (Byte)，如果获取失败，返回 -1.
        /// </summary>
        /// <returns></returns>
        public static long GetTotalPhysicalMemory()
        {
            long capacity = 0;
            try
            {
                // 使用 ManagementObject ，需要添加系统中的 System.Management 类库的引用
                foreach (ManagementObject mo1 in new ManagementClass("Win32_PhysicalMemory").GetInstances())
                {
                    capacity += long.Parse(mo1.Properties["Capacity"].Value.ToString());
                }

                // 方法2
                //获得物理内存
                //ManagementClass mc = new ManagementClass("Win32_ComputerSystem");
                //ManagementObjectCollection moc = mc.GetInstances();
                //foreach (ManagementObject mo in moc)
                //{
                //    if (mo["TotalPhysicalMemory"] != null)
                //    {
                //        capacity = long.Parse(mo["TotalPhysicalMemory"].ToString());
                //    }
                //}
                
            }
            catch (Exception ex)
            {
                capacity = -1;
                Console.WriteLine(ex.Message);
            }
            return capacity;
        }


        /// <summary>
        /// 获得可用物理内存的大小，单位 (Byte)，如果获取失败，返回 -1.
        /// </summary>
        /// <returns></returns>
        public static long GetAvailablePhysicalMemory()
        {
            long capacity = 0;
            try
            {
                foreach (ManagementObject mo1 in new ManagementClass("Win32_PerfFormattedData_PerfOS_Memory").GetInstances())
                {
                    capacity += long.Parse(mo1.Properties["AvailableBytes"].Value.ToString());
                }
                
                // 实现一
                //ManagementObjectSearcher mos = new ManagementObjectSearcher("SELECT * FROM Win32_PerfRawData_PerfOS_Memory");
                //foreach (ManagementObject mo in mos.Get())
                //{
                //    capacity = long.Parse(mo["Availablebytes"].ToString());
                //}

                // 实现二
                //ManagementClass mos2 = new ManagementClass("Win32_OperatingSystem");
                //foreach (ManagementObject mo in mos2.GetInstances())
                //{
                //    if (mo["FreePhysicalMemory"] != null)
                //    {
                //        capacity = long.Parse(mo["FreePhysicalMemory"].ToString());
                //    }
                //}
            }
            catch (Exception ex)
            {
                capacity = -1;
                Console.WriteLine(ex.Message);
            }
            return capacity;
        }

        /// <summary>
        /// 获得已用内存大小
        /// </summary>
        /// <returns></returns>
        public static long GetMemoryUsed()
        {
            long totalPhysicalMemory =GetTotalPhysicalMemory();
            long availableMemory = GetAvailablePhysicalMemory();
            return totalPhysicalMemory - availableMemory;
        }

        /// <summary>
        /// 根据指定的文件大小单位，对输入的文件大小（字节表示）进行转换。
        /// </summary>
        /// <param name="filesize">文件文件大小，单位为字节。</param>
        /// <param name="targetUnit">目标单位。</param>
        /// <returns></returns>
        public static double ToFileFormat(long filesize, FileSizeUnit targetUnit = FileSizeUnit.MB)
        {
            double size = -1;
            switch (targetUnit)
            {
                case FileSizeUnit.B:
                    size = filesize;
                    break;
                case FileSizeUnit.KB:
                    size = filesize / 1024.0;
                    break;
                case FileSizeUnit.MB:
                    size = filesize / 1024.0 / 1024;
                    break;
                case FileSizeUnit.GB:
                    size = filesize / 1024.0 / 1024 / 1024;
                    break;
                case FileSizeUnit.TB:
                    size = filesize / 1024.0 / 1024 / 1024 / 1024;
                    break;
                case FileSizeUnit.PB:
                    size = filesize / 1024.0 / 1024 / 1024 / 1024 / 1024;
                    break;
                default:
                    size = -1;
                    break;
            }
            return size;
        }

        #endregion

        #region 测试用例
        private void testFun()
        {
            string msg = "";

            //调用GlobalMemoryStatus函数获取内存的相关信息 
            MEMORY_INFO MemInfo = new MEMORY_INFO();
            GlobalMemoryStatus(ref MemInfo);

            msg += MemInfo.dwMemoryLoad.ToString() + "%的内存正在使用" + Environment.NewLine;
            msg += "共有物理内存" + MemInfo.dwTotalPhys.ToString() + "字节" + Environment.NewLine;
            msg += "可使用的物理内存有" + MemInfo.dwAvailPhys.ToString() + "字节" + Environment.NewLine;
            msg += "交换文件总大小为" + MemInfo.dwTotalPageFile.ToString() + "字节" + Environment.NewLine;
            msg += "尚可交换文件大小为" + MemInfo.dwAvailPageFile.ToString() + "字节" + Environment.NewLine;
            msg += "总虚拟内存有" + MemInfo.dwTotalVirtual.ToString() + "字节" + Environment.NewLine;
            msg += "未用虚拟内存有" + MemInfo.dwAvailVirtual.ToString() + "字节" + Environment.NewLine;

            // 测试结果：系统有8G的物理内存，只获取到4G，并且可用内存为0，与事实不符。
        }

        private void TestFun2()
        {
            long total = GetTotalPhysicalMemory();
            long free = GetAvailablePhysicalMemory();
            long used = total - free;

            Console.WriteLine("Total memory: {0} bytes, {1} GB.", total, ToFileFormat(total, FileSizeUnit.GB).ToString("0.00"));
            Console.WriteLine("Used memory: {0} bytes, {1} MB.", used, ToFileFormat(used).ToString("0.00"));
            Console.WriteLine("Free memory: {0} bytes, {1} KB.", free, ToFileFormat(free, FileSizeUnit.KB).ToString("0.00"));
        }
        #endregion
    }

    ///  
    /// 系统信息类 - 获取CPU、内存、磁盘、进程信息 
    ///  
    public class SystemInfo
    {
     

    }

}
