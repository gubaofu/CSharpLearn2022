using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace CSharpLearn
{
    class ThreadPoolLearn
    {
        public static void Test()
        {
            Console.WriteLine($"Test, thread_{Thread.CurrentThread.ManagedThreadId}, begin.");

            //Test_ThreadPool_QueueUserWorkItem();

            //Test_Task();

            //Test_SetMinMaxThreads();
            Test_ManualResetEvent();

            Console.WriteLine($"Test, thread_{Thread.CurrentThread.ManagedThreadId}, end.");
        }


        private static void Test_Task()
        {
            Console.WriteLine($"Test_Task, thread_{Thread.CurrentThread.ManagedThreadId}, begin.");
            Test_TaskAsync(); // async 异步调用，但 Test_TaskAsync 仍工作在主线程；
                              // 但当 await 等待时，Test_TaskAsync 会被阻塞，但不会阻塞 Test_Task，主线程会切换到 Test_Task 继续执行下一条命令.
                              // 等待 await 结束后，主线线程又会中断 Test_Task 的任务，切换到 Test_TaskAsync 执行完后续任务，最后再切换到 Test_Task 完成后续任务。
                              // 相当于，await 等待结束后，有个中断调用。
            for (int i = 0; i < 30; i++)
            {
                Console.WriteLine($"Test_Task, thread_{Thread.CurrentThread.ManagedThreadId}, continue.");
                Thread.Sleep(100);
            }
        }

        // 1. ThreadPool.QueueUserWorkItem：这是最常用的方法之一，用于将工作项添加到线程池队列中。
        private static void Test_ThreadPool_QueueUserWorkItem()
        {
            // 将一个工作项添加到线程池队列中
            ThreadPool.QueueUserWorkItem(new WaitCallback(DoWork));

            Console.WriteLine("Test_ThreadPool_QueueUserWorkItem, Main thread is continuing.");
            // 等待一段时间以确保工作项有时间完成
            Thread.Sleep(2000);
            Console.WriteLine("Test_ThreadPool_QueueUserWorkItem, Main thread ends.");
        }

        //2. Task 和 Task.Run：虽然不是严格意义上的线程池API，但它们内部使用了线程池来调度任务。
        // Task 提供了线程更高级别的抽象。
        // 在现代C#编程 ，推荐使用Task类来进行异步操作。
        // 现代C#编程中推荐使用 async 和 await 关键字，它们内部会利用线程池的完成端口线程来处理I/O操作，从而提高效率并简化代码。
        private static async void Test_TaskAsync()
        {
            Console.WriteLine($"Test_TaskAsync, thread_{Thread.CurrentThread.ManagedThreadId}, begin.");

            // 使用 Task.Run 将工作项添加到线程池队列中
            Task task = Task.Run(() => DoWork_Task());
            Console.WriteLine($"Test_TaskAsync, thread_{Thread.CurrentThread.ManagedThreadId}, continuing.");

            // 等待一段时间，模拟执行一些操作
            Thread.Sleep(500);

            // 等待任务完成
            Console.WriteLine($"Test_TaskAsync, thread_{Thread.CurrentThread.ManagedThreadId}, wait.");
            await task;
            Console.WriteLine($"Test_TaskAsync, thread_{Thread.CurrentThread.ManagedThreadId}, ends.");
        }


        // 使用 ThreadPool.SetMaxThreads 和 ThreadPool.SetMinThreads 方法来设置线程池的最大和最小工作线程数。
        // 这可以帮助你控制线程池的行为，尤其是在高负载情况下。
        private static void Test_SetMinMaxThreads()
        {
            int workerThreads, completionPortThreads;

            ThreadPool.GetAvailableThreads(out workerThreads, out completionPortThreads);
            Console.WriteLine($"Initial available worker threads: {workerThreads}");
            // 监控和调试：使用 ThreadPool.GetAvailableThreads 和 ThreadPool.GetMaxThreads 方法可以帮助你监控当前线程池的状态。
            /*
workerThreads 和 completionPortThreads 是两种不同类型的线程，它们各自负责不同类型的任务。

1. Worker Threads（工作线程）
定义：工作线程用于执行通过 ThreadPool.QueueUserWorkItem 或其他类似方法提交给线程池的工作项。
    这些工作项可以是任何类型的任务，例如计算密集型操作、文件I/O等。
特点：
•  任务类型：适用于需要在线程上执行的任意代码块。
•  用途广泛：可以处理从简单的委托调用到复杂的异步操作等各种任务。
•  数量管理：可以通过 ThreadPool.SetMinThreads 和 ThreadPool.SetMaxThreads 来设置最小和最大工作线程数，以控制线程池的行为。
示例场景：
•  执行后台计算任务。
•  处理来自UI事件或定时器触发的任务。
•  执行数据库查询或其他耗时操作。

2. Completion Port Threads（完成端口线程）
定义：完成端口线程主要用于处理I/O操作，特别是基于Windows I/O完成端口机制的操作。
    这类线程通常与异步I/O请求相关联，当I/O操作完成时，系统会自动将结果排队，并由完成端口线程处理这些完成通知。
特点：
•  任务类型：专门用于处理I/O完成事件，如网络通信、文件读写等异步I/O操作。
•  高效性：因为它们直接与操作系统内核的I/O完成端口机制交互，所以非常高效。
•  数量管理：同样可以通过 ThreadPool.SetMinThreads 和 ThreadPool.SetMaxThreads 来调整，但通常是针对特定的I/O操作进行优化。
示例场景：
•  处理网络连接和数据传输。
•  异步文件读写操作。
•  使用 Begin/End 模式进行异步操作，如 BeginRead 和 EndRead 方法。

区别总结
| 特性    | Worker Threads (工作线程)           | Completion Port Threads (完成端口线程) |
| 主要用途 | 执行各种类型的任务 | 处理I/O完成事件  |
| 任务来源 | ThreadPool.QueueUserWorkItem 等     | Windows I/O完成端口机制 |
| 适用场景 | 计算密集型任务、UI事件处理等           | 网络通信、文件读写等I/O操作 |
| 性能特点 | 通用性强，适合多种任务                | 针对I/O操作进行了优化，更高效 |
             */

            // 设置最小和最大工作线程数
            ThreadPool.SetMinThreads(5, 5);
            ThreadPool.SetMaxThreads(100, 100);
            // 线程池配置：根据应用程序的需求，合理设置 workerThreads 和 completionPortThreads 的最小和最大值。
            // 过多的工作线程可能导致上下文切换开销增加，而过少则可能限制并发能力。

            // 添加多个工作项到线程池队列中
            for (int i = 0; i < 10; i++)
            {
                ThreadPool.QueueUserWorkItem(DoWork);
            }

            // 等待一段时间以确保工作项有时间完成
            Thread.Sleep(3000);
            ThreadPool.GetAvailableThreads(out workerThreads, out completionPortThreads);
            Console.WriteLine($"Final available worker threads: {workerThreads}");
        }

        // 4. 使用 WaitHandle 同步线程池任务
        // 如果你需要同步多个线程池任务，可以使用 ManualResetEvent 或 AutoResetEvent 来实现。
        private static void Test_ManualResetEvent()
        {
            ManualResetEvent mre = new ManualResetEvent(false);

            Console.WriteLine("Test_ManualResetEvent, Main thread begin.");

            // 将一个工作项添加到线程池队列中，并传递状态对象
            ThreadPool.QueueUserWorkItem(state =>
            {
                DoWork(state);
                mre.Set(); // 通知主线程工作已完成
            }, null);

            Console.WriteLine("Test_ManualResetEvent, Main thread wait.");
            // 等待工作项完成
            mre.WaitOne();
            Console.WriteLine("Test_ManualResetEvent, Main thread ends.");
        }

        private static void DoWork(object state)
        {
            Console.WriteLine($"DoWork, Thread {Thread.CurrentThread.ManagedThreadId} begin.");
            Thread.Sleep(1000); // 模拟一些耗时操作
            Console.WriteLine($"DoWork, Thread {Thread.CurrentThread.ManagedThreadId} end.");
        }

        private static void DoWork_Task()
        {
            Console.WriteLine($"DoWork_Task, thread {Thread.CurrentThread.ManagedThreadId}, begin.");
            Thread.Sleep(1000); // 模拟一些耗时操作
            Console.WriteLine($"DoWork_Task, thread {Thread.CurrentThread.ManagedThreadId}, end.");
        }
    }
}
