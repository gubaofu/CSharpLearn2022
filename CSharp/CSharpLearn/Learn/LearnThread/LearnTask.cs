using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CSharpLearn.Learn.LearnThread
{
    /* Task 线程任务，实现多线程操作
     * 
     * 
     */
    public class LearnTask
    {
        public static void Test()
        {
            LearnTask learn = new LearnTask();
            //learn.Test_TaskFactory();
            learn.Test_TaskException();
        }

        #region Task 和 Thread 区别
        /* Task 和 Thread 区别：
         *  Task.Run 是高层抽象，Thread 是底层机制。
         *  Task.Run 把工作“交给线程池去执行”，不直接创建线程。
         *      它通常使用线程池中的线程，而不是“创建”新线程。
         *      Task.Run 是否创建新线程，取决于线程池的配置。
         *  new Thread(...) 是“明确创建一个新线程”。
         */

        // ✅ 1. Task.Run 到底做了什么？
        public void Fun1()
        {
            Task.Run(() =>
            {
                Console.WriteLine("Task.Run");
            });

            /* 
                ✅ 实际行为：
                Task.Run 会将你的代码（委托）提交给.NET 线程池（ThreadPool）。
                线程池从它的线程集合中选择一个空闲线程来执行这个任务。
                如果没有空闲线程，线程池可能会创建新线程（但这是线程池内部管理的，不是 Task.Run 直接创建的）。

                ✅ 特点：
                轻量级：避免频繁创建/销毁线程。
                高效：线程池线程是“工作线程”，适合短时任务。
                自动管理：线程的创建、回收、调度由.NET 运行时自动处理。
            */
        }

        // ✅ 2. new Thread(...) 做了什么？
        public void Fun2()
        {
            var thread = new Thread(() => {
                Console.WriteLine("我在新线程中运行");
            });
            thread.Start();
            /*
                ✅ 实际行为：
                明确创建一个全新的操作系统线程。
                该线程是“长生命周期”的，适合长时间运行的任务。
                需要手动管理：启动、等待、异常处理等。

                ✅ 特点：
                重量级：创建线程开销大（内存、系统资源）。
                完全控制：可以设置线程名称、优先级、堆栈大小等。
                不适合短任务：频繁创建 Thread 会导致性能问题。
            */
        }

        /*
            ✅ 什么时候用 Task.Run？
                执行短时 CPU 密集型任务（如计算、数据处理）
                在 UI 应用中避免阻塞主线程
                需要 async/await 支持
                与异步生态集成（如 CancellationToken）
            ✅ 什么时候用 Thread？
                需要长时间运行的后台线程（如监控服务）
                需要设置线程优先级、名称、堆栈大小
                需要完全控制线程生命周期
                与旧代码或特定平台交互

            记住：
                Task 是 “任务”（你要做什么）
                Thread 是 “执行者”（谁来做）
                现代 C# 编程应关注“任务”，而不是“线程”。绝大多数场景使用 Task.Run，只有特殊需求才用 Thread。
         */
        #endregion ============================================================================================================


        #region Task.Run 和 Task.Factory.StartNew 的区别 

        /*  Task.Run 和 Task.Factory.StartNew 的区别
         *      Task.Run 是 Task.Factory.StartNew 的简化版本，专为“在线程池上运行简单操作”设计。
         *      Task.Factory.StartNew 更灵活（可指定任务创建选项、调度器等），但更复杂。
         */
        public void Test_TaskFactory()
        {
            // 推荐：简单场景
            Task.Run(() => DoWork());

            // 高级场景
            var cts = new CancellationTokenSource();
            CancellationToken cancellationToken = cts.Token;

            Task.Factory.StartNew(() => DoWork(),
                cancellationToken,
                TaskCreationOptions.LongRunning,
                TaskScheduler.Default); // 可指定更多参数
        }

        #endregion ============================================================================================================

        #region Task 异常处理
        public void Test_TaskException()
        {
            // 同步执行，等待完成
            //Test_TaskException_wait(0);

            // 异步执行，不等待
            Test_TaskException_await(1); // 推荐写法
            //Test_TaskException_await2(2);

            Console.WriteLine("Test_TaskException end.");
        }

        void Test_TaskException_wait(int id)
        {
            // 使用 Task.Run
            Task task1 = Task.Run(() =>
            {
                DoWork_ThrowException(id);
            });

            try
            {
                task1.Wait(); // 等待任务完成并捕获异常
            }
            catch (InvalidOperationException ex)
            {
                // 不能直接捕获特定异常
                Console.WriteLine($"捕获到 InvalidOperationException : {ex.Message}");
            }
            catch (AggregateException ex)
            {
                // Aggregate 总数；
                // AggregateException 总数异常，包含所有内部异常
                Console.WriteLine($"捕获到 AggregateException : {ex.Message}");
                foreach (var inner in ex.InnerExceptions)
                {
                    Console.WriteLine($"捕获到异常: {inner.Message}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"捕获到其他异常: {ex.Message}");
            }
        }

        async void Test_TaskException_await(int id)
        {
            try
            {
                await Task.Run(() =>
                {
                    DoWork_ThrowException(id);
                });
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine($"捕获到 InvalidOperationException : {ex.Message}");
                // 处理特定异常
            }
            catch (Exception ex)
            {
                Console.WriteLine($"捕获到其他异常: {ex.Message}");
            }

            Console.WriteLine("程序继续执行...");
        }

        async void Test_TaskException_await2(int id)
        {
            Task task = Task.Run(() =>
            {
                DoWork_ThrowException(id);
            });

            // Test_TaskException_await2 和 Test_TaskException_await ，写法不同，但功能等价；
            try
            {
                await task;
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine($"捕获到 InvalidOperationException : {ex.Message}");
                // 处理特定异常
            }
            catch (Exception ex)
            {
                Console.WriteLine($"捕获到其他异常: {ex.Message}");
            }

            Console.WriteLine("程序继续执行...");
        }
        #endregion ============================================================================================================

        #region async 具有“传染性”
        //  async 是“传染性”的，一旦开始使用 await，调用链就可能一路向上“传染” async。那么，这个“传染”什么时候能结束？如何“终结”异步调用链？

        // 详细解析：async 是如何“传染”的？
        async Task MethodA() => await MethodB();
        async Task MethodB() => await MethodC();
        async Task MethodC() => await Task.Run(() => DoWork());
        /* 
为了 await MethodC，MethodB 必须是 async
为了 await MethodB，MethodA 必须是 async
……一路向上，直到某一层决定“终结”它
         */

        /*
async 标识的“传染”可以在以下几种方式中“终结”：
在顶层（如 Main 方法、事件处理程序、API 控制器）使用 .Wait()、.Result 或 GetAwaiter().GetResult()
通过事件驱动或回调机制“退出”调用栈
在支持 async void 的场景（如事件处理）中使用（⚠️ 谨慎使用）

但要注意：在中间层业务逻辑中，不应随意“终结”异步，否则可能导致死锁或性能问题。
 */
        // 方式一：在程序入口或顶层“终结”异步
        void Main_Fun(string[] args)
        {
            // ❌ 不推荐：可能死锁（尤其在 UI 环境）
            // MethodA().Wait();

            // ✅ 推荐：避免死锁
            MethodA().GetAwaiter().GetResult();
        }

        async Task Main_Fun2(string[] args)
        {
            await MethodA(); // ✅ 直接 await，自然终结 （C# 7.1+）
            Console.WriteLine("完成");
        }

        //  方式二：在事件处理程序中使用 async void（⚠️ 谨慎！）
        private async void Button_Click(object sender, EventArgs e)
        {
            try
            {
                //var data = await LoadDataAsync();
                //label.Text = data;

                await MethodA(); // 调用传染链的顶层
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        //方式三：通过任务启动（如 Task.Run），✅ 通常推荐做法
        // 这是一种“启动并忘记”（fire-and-forget）模式，异步操作在后台运行，不阻塞主线程。
        private void Close_async()
        {
            // 启动一个异步操作，不等待
            Task.Run(async () =>
            {
                await MethodA();
                //UpdateUI(); // 注意：可能需要调度回 UI 线程
            });
        }

        // ❌ 错误做法：在中间层同步等待
        private void Close_async_Bad()
        {
            // ❌ 危险！涉及异步操作时使用同步Wait，可能导致死锁（尤其在 ASP.NET 或 UI）
            MethodA().Wait();
        }

        #endregion ============================================================================================================

        private void DoWork(int index = 0)
        {
            Debug.WriteLine($"Work {index} ...");
            Thread.Sleep(1000); // 模拟工作
            Debug.WriteLine($"Work {index} finished.");
        }
        private void DoWork_ThrowException(int index = 0)
        {
            Debug.WriteLine($"Work {index} ...");
            Thread.Sleep(3000); // 模拟工作
            throw new InvalidOperationException($"Work {index}: Task.Run 异常");
            Thread.Sleep(1000); // 模拟工作
            Debug.WriteLine($"Work {index} finished.");
        }
    }
}
