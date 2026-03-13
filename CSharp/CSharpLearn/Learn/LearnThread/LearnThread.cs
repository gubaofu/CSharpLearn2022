using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharpLearn.Learn.LearnThread
{
    class LearnThread
    {
        void Test_Sleep()
        {
            global::System.Threading.Thread.Sleep(1000); // 阻塞执行  
        }

        /* 使用 async 和 await 实现异步执行
         */

        void Test_Delay0()
        {
            //The awat perator can only be used within an async method.
            //Consider marking this method with the 'async'modfier and changing its return type to Task.

            //await Task.Delay(10); // 异步执行
        }
        async void Test_Delay()
        {
            await Task.Delay(10); // 异步执行
        }

        async Task Test_DelayAsync()
        {
            await Task.Delay(10); // 异步执行
        }

        public static async Task TestAsync()
        {
            Console.WriteLine($"TestAsync, Method1");
            Method1(); // 非阻塞，异步执行，主程序不等待，继续运行，此处执行类似于中断

            Console.WriteLine($"TestAsync, Method2");
            Method2(); // 调用线程阻塞

            await Method3(); // 等待异步任务执行完成。
            Method2(); // 调用线程不阻塞可继续处理其他任务，但当前函数等待阻塞，等await结束后调用线程返回继续执行剩余语句

            // 带返回值
            Task<int> task = Method4();  // 异步任务，主程序继续执行
            Method2();
            int count = await task; // 等待异步任务执行结束，获取最后结果。
            Console.WriteLine("Total count is " + count);
        }

        static async Task Method1()
        {
            Console.WriteLine($" Method 1, begin");
            await Task.Run(() =>
            {
                for (int i = 0; i < 100; i++)
                {
                    Console.WriteLine($" Method 1, count={i}");
                }
            });
            Console.WriteLine($" Method 1, end");
        }


        static void Method2()
        {
            for (int i = 0; i < 25; i++)
            {
                Console.WriteLine($" Method 2, count={i}");
            }
        }

        static async Task Method3()
        {
            await Task.Run(() =>
            {
                for (int i = 0; i < 25; i++)
                {
                    Console.WriteLine($" Method 3, count={i}");
                }
            });
        }

        public static async Task<int> Method4()
        {
            int count = 0;
            await Task.Run(() =>
            {
                for (int i = 0; i < 25; i++)
                {
                    Console.WriteLine(" Method 4");
                    count += 1;
                }
            });
            return count;
        }
    }

}
