using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace CSharpLearn.Learn.LearnThread
{
    /* volatile（易变的）作用
     * volatile 声明，表示该变量在内存中只有一份，则可以在多线程中被并发修改。
     * 它的主要作用是确保变量的读写操作具有“可见性”和“有序性”，防止编译器和处理器进行某些优化 导致并发错误。
     */
    public class LearnThreadVolatile
    {
        private bool m_bStop_old = false; // 多线程不安全，在多线程中可能存在多个缓存副本；
        private volatile bool m_bStop = false; // 可用于多线程；

        public static void Test()
        { 
            LearnThreadVolatile obj = new LearnThreadVolatile();

        }

        /* 使用 volatile 修饰的类型是有限制的
         * 只有 读写是原子的类型，才可以使用 volatile 声明：
         * sbyte, byte, short, ushort, int, uint, char, float, bool
         * 引用类型（如 string, object, 类实例等）
         * enum 类型（基于上述整型）
         * IntPtr, UIntPtr
         * 
         * ❌ 不能修饰：double, long, ulong，因为它们的读写不是原子的；
         * 非原子读写的类型，若需要多线程读写，则必须使用锁（lock）来保证线程安全。
         * 
         * volatile 和 lock 对比：
         *  volatile 轻量级，性能更高，适用于简单变量，例如，标志位；
         *  lock 开销较大，性能较低，适用于复杂场景。
         */
        volatile int m_value = 0;
        //volatile double m_value2 = 0; // double 不能使用 volatile


        public void Fun_Type()
        {
           
        }
    }
}
