using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace CSharpLearn.Gbf_Lib
{
    class Gbf_Marshal
    {
        /// <summary>
        /// 结构体转byte数组
        /// </summary>
        /// <param name="struvtObj">要转换的结构体</param>
        /// <returns>转换后的数组</returns>
        public static byte[] StructToBytes(object struvtObj)
        {
            // 思路 
            // object -Marshal-> IntPrt
            // IntPrt -Marshal-> byte[]

            int size = Marshal.SizeOf(struvtObj); //得到结构体大小            
            byte[] bytes = new byte[size]; //创建byte数组            
            IntPtr structPtr = Marshal.AllocHGlobal(size); //分配内存

            try
            {
                Marshal.StructureToPtr(struvtObj, structPtr, true); // 将 结构体 转 字节数组
                                                                    //从内存空间拷到byte数组
                Marshal.Copy(structPtr, bytes, 0, size);
            }
            finally
            {
                // 释放内存
                Marshal.FreeHGlobal(structPtr);
            }
            
            //返回byte数组
            return bytes;
        }

        /// <summary>
        /// 将 字节数组 转 结构体。
        /// </summary>
        /// <param name="bytes"></param>
        /// <param name="type"></param>
        /// <returns></returns>
        public static object BytesToStruct(byte[] bytes, Type type)
        {
            // 思路 
            // byte[] -Marshal-> IntPrt
            // IntPrt -Marshal-> object

            // 分配内存
            int size = Marshal.SizeOf(type); //得到结构体大小
            IntPtr ptr = Marshal.AllocHGlobal(size);

            try
            {
                // 将字节数组复制到内存中
                Marshal.Copy(bytes, 0, ptr, size);

                // 将内存区域的句柄转换为对象引用
                return Marshal.PtrToStructure(ptr, type); // 将 字节数组 转 结构体
            }
            finally
            {
                // 释放内存
                Marshal.FreeHGlobal(ptr);
            }
        }
    }
}
