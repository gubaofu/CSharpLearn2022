using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

/* 多线程，异步编程
 * 异步函数，非阻塞，允许程序 在等待长时间运行的任务（如网络请求、文件I/O等）完成时，继续执行其他任务。
 * 
 * 异步函数，编写非阻塞代码： 
 *      使用 async 关键字来声明异步函数，async 异步等待。
 *      返回值，通常返回一个 Task 或 Task<T> 对象，其中 T 是返回的数据类型。
 *      使用 Task.Run() 方法来执行异步操作。
 *      使用 await 关键字来等待异步操作完成。
 *      使用 CancellationToken 来取消异步操作。
 *      
 */

namespace CSharpLearn.Learn.LearnThread
{
    class LearnThread_Async
    {
        public static async void Test()
        {
            LogMsg("Test, begin");

            DoWorkAsync();

            var task = DoWorkAsync2();
            task.Wait();
            var result = task.Result; // 获取 Task 操作的结果

            //CancellationToken cancellation = new CancellationToken(true);
            //DoWorkAsync_Cancel(cancellation);

            LogMsg("Test, end");
        }

        /* 1. 声明异步方法，async
         * 定义一个异步方法，要在方法签名前加上 async 关键字；
         * 返回值类型是 Task 或 Task<T>，其中 T 是你要返回的数据类型。
         * 或使用 void 表示没有返回值，但这是不推荐的做法。
         * 若不需要返回值，应该设置返回类型为 Task；
         * 唯一的例外情况是 事件处理程序，因为它们必须返回 void。
         */
        public static async Task DoWorkAsync()
        {
            LogMsg("DoWorkAsync, start");

            // 无 await 部分，同步执行
            DoWork(1);
            LogMsg("DoWorkAsync, step1 finished.");

            var task2 = Task.Run(() => DoWork(2));
            task2.Wait(); // task 异步执行，但同步等待，主线程阻塞。
            LogMsg("DoWorkAsync, step2 finished.");
                        
            var task3 = Task.Run(() => DoWork(3));
            await task3; // await，异步等待，主线程跳出当前函数继续执行；
                         // await 部分才是真正的异步执行；

            // 当 await 异步认为执行完成后，主线程会返回这里，再继续执行当前函数的剩余代码
            LogMsg("DoWorkAsync, step3 finished");
        }

        // 需要返回值，设置返回类型为 Task<T>
        public static async Task<int> DoWorkAsync2()
        {
            int err = 0;
            int result = 0;

            LogMsg("DoWorkAsync2, start");

            // 异步操作代码，最终返回 DoWork 的结果
            result = await Task.Run(()=>DoWork(21)); // 或 task.Result
            LogMsg($"DoWorkAsync2, value={result}");

            return err;
        }

        /* 2. 使用 await 关键字
         * await 异步等待，用于等待一个 Task 或 Task<T> 完成，且不阻塞当前线程，会直接跳过当前函数的代码，跳出函数继续执行。
         * 一旦 await 的任务完成，控制会返回到该方法中，再继续执行后续代码。
         */
        public static async Task<string> DoWorkAsync3()
        {
           int err = await DoWorkAsync2();

            // 假设解析 JSON 数据并返回整数结果
            return $"Err={err}";
        }

        /* 3. 异常处理
         * 在异步方法中同样需要考虑异常处理。你可以像同步代码一样使用 try-catch 块来捕获异常。
         */
        public static async Task<int> DoWorkAsync4()
        {
            try
            {
                await Task.Run(()=>DoWork(41));
                return 1;
            }
            catch (Exception e)
            {
                Console.WriteLine($"error: {e.Message}");
                throw; // 或者你可以选择返回默认值或采取其他措施
            }
        }

        /* 4. 取消支持
         * 取消异步操作，推荐使用 CancellationToken，并在适当的地方检查它是否已触发取消请求。
         * 
         * CancellationToken 和 普通bool变量，用于取消Task操作的区别：
         *      CancellationToken 是线程安全的，而且功能更丰富，是推荐标准；
         *      推荐使用 CancellationToken，普通 bool 仅适用于极简单的测试或内部小范围场景。
         *      普通 bool 变量用于多线性是不安全的，多线程中会存在变量缓存副本；需要 volatile 修饰保证内存唯一，从而保证线程安全。
         *      注：volatile 参见 LearnThreadVolatile。
         */
        public static  async Task<int> DoWorkAsync_Cancel(CancellationToken cancellationToken)
        {
            int value = 0;
            for (int i = 0; i < 10; i++)
            {
                if (cancellationToken.IsCancellationRequested)
                { // 通过 取消标志 判断任务是否被取消
                    break;
                }
                value += await Task.Run(()=>DoWork(51 + i));
            }
            return value;
        }

        /*5. 避免使用 void 返回类型
         * 尽量不要将异步方法声明为 void，因为这会导致 无法捕捉可能发生的异常，也不便于调用方跟踪任务的状态。
         * 唯一的例外情况是 事件处理程序，因为它们必须返回 void。
         */
        private async void Button_Click(object sender, EventArgs e)
        {
            try
            {
                int result = await DoWorkAsync2();
                Console.WriteLine($"Fetched data: {result}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching data: {ex.Message}");
            }
        }

        /* 6. 组合多个异步操作
         * 如果你有多个独立的异步操作，可以使用 Task.WhenAll 来并发执行它们，并等待所有任务完成。
         */
        public async Task DoWorkAsync_All()
        {
            Task<int> task1 = Task.Run(() => DoWork(61));
            Task<int> task2 = Task.Run(() => DoWork(62));

            // 同步等待
            //Task.WaitAll(task1, task2); 

            // 异步等待 所有任务完成
            await Task.WhenAll(task1, task2);

            // 获取结果
            int result1 = await task1;
            int result2 = await task2;

            Console.WriteLine($"Results: {result1}, {result2}");
        }

        /// <summary>
        /// 模拟一个耗时操作
        /// </summary>
        /// <returns></returns>
        public static int DoWork(int id)
        {
            int value = 0;

            Debug.WriteLine($"id={id}, DoWork, begin, thread id {System.Threading.Thread.CurrentThread.ManagedThreadId}");

            for (int i = 0; i < 1000*1000*1000; i++)
            {
                value = value + i;
            }
            Debug.WriteLine($"id={id}, DoWork, end, thread id {System.Threading.Thread.CurrentThread.ManagedThreadId}");
            return id + 1000;
        }       
        
        public static async Task DoWorkAsync(int id, CancellationToken cancellationToken)
        {
            LogMsg($"DoWorkAsync, start, id={id}");
            for (int i = 0; i < 10; i++)
            {
                if (cancellationToken.IsCancellationRequested)
                {
                    break;
                }
                //Thread.Sleep(1000); // 注意：异步函数，不能使用 Thread.Sleep ；首先与异步函数设计初衷不符；其次，Thread.Sleep 会导致线程阻塞，并且不能使用类似 CancellationToken 的方式取消；
                await Task.Delay(1000, cancellationToken); // 在异步函数中，实现延时必须使用 Task.Delay ；
                if (cancellationToken.IsCancellationRequested)
                LogMsg($"DoWorkAsync, delay, i={i}, id={id}");
            }
            LogMsg($"DoWorkAsync, end, id={id}");
        }

        // task.run的函数中，使用 await task.delay 和 thread.sleep 哪个好
        // 推荐使用 Task.Delay，等待不占用CPU资源；
        // thread.sleep 会阻塞后台线程，虽然在等待，但仍占用CPU资源，浪费系统资源；
        public static void Test_TaskDelay_ThreadSleep()
        {
            // 推荐使用 Task.Delay
            Task.Run(async () =>
            {
                Console.WriteLine("开始");

                // 非阻塞等待，线程可被释放（虽然在 Task.Run 中意义有限）
                await Task.Delay(2000);

                Console.WriteLine("2秒后继续");
            });

            // 可以使用 Thread.Sleep，但不推荐
            Task.Run(() =>
            {
                Console.WriteLine("开始");

                // ⚠ 可以用，但会阻塞后台线程，占用CPU资源；
                // 浪费线程资源：线程池线程被阻塞 2 秒，无法处理其他任务。
                // 高并发时可能导致线程池饥饿（thread pool starvation）。
                System.Threading.Thread.Sleep(2000);

                Console.WriteLine("2秒后继续");
            });

            // 最佳实践
            Test_TaskDelay_ThreadSleep_Best();
        }

        // 最佳实践
        public static async void Test_TaskDelay_ThreadSleep_Best()
        {            
            var cts = new CancellationTokenSource(); // 取消 Task 使用 CancellationToken；
            cts.CancelAfter(1000); // 1秒后取消，取消 Task 通过异常捕获；

            try
            {// 捕获异常
                // 异步等待 执行任务
                await Task.Run(async () =>
                {
                    Console.WriteLine("开始");
                    await Task.Delay(5000, cts.Token); // CancellationToken 触发取消时，会抛出 OperationCanceledException 异常；
                    Console.WriteLine("完成");
                });
            }
            catch (OperationCanceledException)
            { 
                // 取消 Task 通过异常捕获
                Console.WriteLine("任务被取消");
            }
        }

        public static void LogMsg(string msg)
        {
            Debug.WriteLine($"{msg}, thread id {System.Threading.Thread.CurrentThread.ManagedThreadId}");
        }
    }
}
