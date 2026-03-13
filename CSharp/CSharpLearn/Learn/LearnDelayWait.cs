using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace CSharpLearn.Learn
{
    /// <summary>
    /// 等待延时
    /// </summary>
    class LearnDelayWait
    {
        public LearnDelayWait()
        {

        }

        public static async void Test()
        {
            LearnDelayWait delay = new LearnDelayWait();

            ShowMsg($"LearnDelay, main begin.");

            // 阻塞
            //delay.Delay1();
            // 非阻塞
            //delay.Delay2();

            // 阻塞
            //delay.WaitFun1_1();
            //delay.WaitFun1_2(); // 推荐

            // 非阻塞，异步
            //delay.WaitFun2_1();
            //delay.WaitFun2_2();
            //delay.WaitFun2_3();
            delay.WaitFun2_4(); // 推荐

            for (int i = 0; i < 30; i++)
            {
                await Task.Delay(100);
                ShowMsg($"main run.");
            }

            ShowMsg($"LearnDelay, main end.");
        }

        /// <summary>
        /// 一个耗时任务
        /// </summary>
        /// <param name="i"></param>
        public void DoJob(int i, int time_ms)
        {
            ShowMsg($"Do job_{i} begin.");

            Thread.Sleep(time_ms);

            ShowMsg($"Do job_{i} end.");
        }

        public static void ShowMsg(string msg)
        {
            Gbf_Lib.Gbf_Debug.LogMsg(msg);
        }
        
        // 实现功能：等待 job1 完成，再做 job2；
        public void Delay1()
        {
            DoJob(11, 1000); // 傻瓜式等待，阻塞线程；

            DoJob(12, 1000);
        }

        // 实现功能：等待 job1 完成，再做 job2；
        public async void Delay2()
        {
            var task = Task.Run(() =>
            {
                DoJob(21, 1000);
            });
                        
            await task; // 异步等待任务完成，不阻塞，task 完成后，从主线程跳转回来继续执行；

            DoJob(22, 1000); // 阻塞；
        }

        // 任务超时退出
        public async void Delay3()
        {
            var delayTask = Task.Delay(1000);
            CancellationTokenSource _cancellationToken = new CancellationTokenSource();

            var task = Task.Run(async () =>
            {
                int end = 3000;
                int count = 0;
                int time_ms = 60;

                ShowMsg("Do job_3 begin.");

                while (count < end)
                {
                    ShowMsg("Do job_3 run.");
                    await Task.Delay(time_ms, _cancellationToken.Token);
                    count += time_ms;

                    if (_cancellationToken.IsCancellationRequested) break;
                }

                ShowMsg("Do job_3 end.");
            }, _cancellationToken.Token);

            if (await Task.WhenAny(task, delayTask) == delayTask)
            {// 超时退出
                _cancellationToken.Cancel(); // 终止任务
                ShowMsg("Do job_3 timeout");
            }
            else
            {// 正常退出
                ShowMsg("Do job_3 finish");
            }
        }

        // 等待 某个标志位，超时退出；轮询，阻塞；
        public void WaitFun1_1()
        {
            bool bFinished = false;

            // 模拟异步修改 flag 的线程 =======================================

            //var taskWork = Task.Run(async () =>
            //{
            //    ShowMsg("Do job_4 begin.");
            //    await Task.Delay(1000);
            //    bFinished = true;
            //    ShowMsg("Do job_4 end.");
            //});

            new Thread(() =>
            {
                ShowMsg("Do job_4 begin.");
                Thread.Sleep(1000);
                bFinished = true;
                ShowMsg("Do job_4 end.");
            }).Start();


            // 等待标准位，并超时退出 =======================================
            // 轮询，阻塞，傻瓜式
            bool bTimeout = false;  

            DateTime startTime = DateTime.Now;
            while (!bFinished)
            {
                if ((DateTime.Now - startTime).TotalMilliseconds >= 1500)
                {
                    bTimeout = true;
                    break;
                }

                Thread.Sleep(100); // 避免 CPU 占用过高
            }

            if (bTimeout)
            {// 超时退出
                ShowMsg("wait_1_1 timeout");
            }
            else
            {// 正常退出
                ShowMsg("wait_1_1 finish");
            }
        }


        // 等待 某个标志位，超时退出；
        public void WaitFun1_2()
        {
            // 使用 ManualResetEventSlim（推荐）表示信号；
            // 这是更高效、标准的做法，使用 同步原语 进行等待，并支持超时。
            ManualResetEventSlim flagSignal = new ManualResetEventSlim(false);

            // 模拟异步修改 flag 的线程 =======================================
            new Thread(() =>
            {
                ShowMsg("Do job_6 begin.");
                Thread.Sleep(1000);
                flagSignal.Set(); // 置位信号
                ShowMsg("Do job_6 end.");
            }).Start();

            // 等待标准位，并超时退出 =======================================
            bool signaled = flagSignal.Wait(TimeSpan.FromMilliseconds(1500)); // 阻塞线程

            // 优点：避免了轮询，代码简单，更高效；
            // 缺点：阻塞线程；

            if (signaled)
            {// 收到 置位 信号；
                ShowMsg("wait_1_2, 收到信号");
            }
            else
            {// 等待超时退出
                ShowMsg("wait_1_2 timeout");
            }
        }

        // 等待 某个标志位，超时退出；
        public async void WaitFun2_1()
        {
            bool bFinished = false;

            // 模拟异步修改 flag 的线程 =======================================
            new Thread(() =>
            {
                ShowMsg("Do job_5 begin.");
                Thread.Sleep(1000);
                bFinished = true;
                ShowMsg("Do job_5 end.");
            }).Start();
            
            // 等待标准位，并超时退出 =======================================
            var delayTask = Task.Delay(1500);
            CancellationTokenSource _cancellationToken = new CancellationTokenSource();

            var waitTask = Task.Run(async () =>
            {
                ShowMsg("wait_2_1 begin.");

                while (!bFinished)
                {
                    ShowMsg("wait_2_1 ...");
                    await Task.Delay(30, _cancellationToken.Token);

                    if (_cancellationToken.IsCancellationRequested) break;
                }

                ShowMsg("wait_2_1 end.");
            }, _cancellationToken.Token);

            if (await Task.WhenAny(waitTask, delayTask) == delayTask) // 不阻塞线程，等待结束后，中断返回此处继续执行
            {// 超时退出
                _cancellationToken.Cancel(); // 终止任务
                ShowMsg("wait_2_1 timeout");
            }
            else
            {// 正常退出
                ShowMsg("wait_2_1 finish");
            }
        }
        
        // 等待 某个标志位，超时退出；
        public async void WaitFun2_2()
        {
            bool bFinished = false;

            // 模拟异步修改 flag 的线程 =======================================

            //var taskWork = Task.Run(async () =>
            //{
            //    ShowMsg("Do job_4 begin.");
            //    await Task.Delay(1000);
            //    bFinished = true;
            //    ShowMsg("Do job_4 end.");
            //});

            new Thread(() =>
            {
                ShowMsg("Do job_5 begin.");
                Thread.Sleep(1000);
                bFinished = true;
                ShowMsg("Do job_5 end.");
            }).Start();


            // 等待标准位，并超时退出 =======================================
            // 使用 CancellationTokenSource 自带的定时退出功能；
            // 虽然不需要 手动设置一个定时任务，但要处理 cancel 触发抛出的异常，异常又不能跨线程，使代码更加复杂。
            CancellationTokenSource _cancellationToken = new CancellationTokenSource();
            _cancellationToken.CancelAfter(800); // 定时退出，定时到达触发是抛出 OperationCanceledException 异常

            var waitTask = Task.Run(async () =>
            {
                ShowMsg("wait_2_2 begin.");

                try
                {
                    while (!bFinished)
                    {
                        ShowMsg("wait_2_2 ...");

                        // await 会自动响应取消，并抛出 OperationCanceledException
                        await Task.Delay(30, _cancellationToken.Token);
                    }
                }
                catch (OperationCanceledException)
                {
                    ShowMsg("wait_2_2 Canceled.");
                }
                catch (Exception ex)
                {
                    ShowMsg($"wait_2_2 Error: {ex.Message}");
                }

                ShowMsg("wait_2_2 end.");
            }, _cancellationToken.Token);

            try
            {  
                // await 会自动响应取消，并抛出 OperationCanceledException
                await waitTask; // 不阻塞线程，等待结束后，中断返回此处继续执行

                // waitTask 等待结束后，中断返回继续执行
                // 正常退出
                if (!bFinished)
                {
                    ShowMsg("wait_2_2 timeout");
                }
                else
                {
                    ShowMsg("wait_2_2 finish");
                }
            }
            catch (OperationCanceledException)
            {
                ShowMsg("wait_2_2 Cancellation trigger.");
                ShowMsg("wait_2_2 timeout");
            }
            catch(Exception ex)
            {
                ShowMsg($"wait_2_2, error: {ex.Message}");
            }
            
        }


        // 等待 某个标志位，超时退出；
        public async void WaitFun2_3()
        {
            bool bFinished = false;

            // 模拟异步修改 flag 的线程 =======================================

            //var taskWork = Task.Run(async () =>
            //{
            //    ShowMsg("Do job_4 begin.");
            //    await Task.Delay(1000);
            //    bFinished = true;
            //    ShowMsg("Do job_4 end.");
            //});

            new Thread(() =>
            {
                ShowMsg("Do job_5 begin.");
                Thread.Sleep(1000);
                bFinished = true;
                ShowMsg("Do job_5 end.");
            }).Start();


            // 等待标准位，并超时退出 =======================================
            // 使用 CancellationTokenSource 自带的定时退出功能；
            // 虽然不需要 手动设置一个定时任务，但要处理 cancel 触发抛出的异常，异常又不能跨线程，使代码更加复杂。
            CancellationTokenSource _cancellationToken = new CancellationTokenSource();
            _cancellationToken.CancelAfter(500); // 定时退出，定时到达触发是抛出 OperationCanceledException 异常

            var waitTask = Task.Run(() =>
            {
                ShowMsg("wait_2_3 begin.");

                while (!bFinished)
                {
                    ShowMsg("wait_2_3 ...");

                    // await 会自动响应取消，并抛出 OperationCanceledException
                    //await Task.Delay(30, _cancellationToken.Token);
                    Thread.Sleep(30); // 换成 sleep，则此处不需要异常处理

                    if (_cancellationToken.IsCancellationRequested)
                    {
                        ShowMsg("wait_2_3 Canceled.");
                        break;
                    }
                }

                ShowMsg("wait_2_3 end.");
            }, _cancellationToken.Token);

            // ??? 该程序不会触发 Cancel，无 异常抛出，不能正确执行逻辑
            try
            {
                // await 会自动响应取消，并抛出 OperationCanceledException
                await waitTask; // 不阻塞线程，等待结束后，中断返回此处继续执行

                // waitTask 等待结束后，中断返回继续执行
                // 正常退出
                if (!bFinished)
                {
                    ShowMsg("wait_2_3 timeout");
                }
                else
                {
                    ShowMsg("wait_2_3 finish");
                }
            }
            catch (OperationCanceledException)
            {
                ShowMsg("wait_2_3 Cancellation trigger.");
                ShowMsg("wait_2_3 timeout");
            }
            catch (Exception ex)
            {
                ShowMsg($"wait_2_3, error: {ex.Message}");
            }
        }


        // 等待 某个标志位，超时退出；
        // 推荐，简化过，使用 CancellationTokenSource 定时取消；
        public async void WaitFun2_4()
        {
            bool bFinished = false;

            // 模拟异步修改 flag 的线程 =======================================
            new Thread(() =>
            {
                ShowMsg("Do job_5 begin.");
                Thread.Sleep(1000);
                bFinished = true;
                ShowMsg("Do job_5 end.");
            }).Start();


            // 等待标准位，并超时退出 =======================================
            // 使用 CancellationTokenSource 自带的定时退出功能；
            CancellationTokenSource _cancellationToken = new CancellationTokenSource();
            _cancellationToken.CancelAfter(500); // 定时退出，定时到达触发是抛出 OperationCanceledException 异常

            var waitTask = Task.Run(() =>
            {
                ShowMsg("wait_2_4 begin.");

                while (!bFinished)
                {
                    ShowMsg("wait_2_4 ...");

                    // await 会自动响应取消，并抛出 OperationCanceledException
                    //await Task.Delay(30, _cancellationToken.Token);
                    Thread.Sleep(30); // 换成 sleep，则此处不需要异常处理

                    if (_cancellationToken.IsCancellationRequested)
                    {
                        ShowMsg("wait_2_4 Canceled.");
                        break;
                    }
                }

                ShowMsg("wait_2_4 end.");
            });
            
            await waitTask; // 不阻塞线程，等待结束后，中断返回此处继续执行

            // waitTask 等待结束后，中断返回继续执行
            if (!bFinished)
            {
                ShowMsg("wait_2_4 timeout");
            }
            else
            {
                ShowMsg("wait_2_4 finish");
            }
        }
    }
}
