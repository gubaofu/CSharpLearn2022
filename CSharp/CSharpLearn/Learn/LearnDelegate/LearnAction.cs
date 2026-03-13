using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace CSharpLearn.Learn.LearnDelegate
{
    /* Action 预定义的委托
     */
    public class LearnAction
    {
        // Action 和 Func
        // 都是预定义的委托
        //  Action 无返回值
        //  Func 有返回值
        public event Action<int> m_action1;
        public event Func<int, int> m_fun2;

        public void Test()
        {
            m_action1 += DoWork;

            Debug.WriteLine("begin");

            // Invoke，翻译：调用，引用；
            m_action1.Invoke(1); // Action.Invoke 同步调用 关联的方法，不涉及线程调度，它只是普通方法调用;
                                 // 因为UI控件只能在UI线程上操作，如果你在非UI线程上调用 Action.Invoke 来更新UI控件，则是跨线程操作，会抛出跨线程异常。
            m_action1(2); // Action.Invoke() 简写形式；

            Debug.WriteLine("Step 1");

            // BeginInvoke, 异步调用，将委托交给线程池异步执行，不阻塞当前线程。
            /*  参数：
             *      callback 为调用函数执行完成后，返回继续执行的函数；
             *      object 为回调函数的参数。
             *  返回值：返回一个 IAsyncResult，可用于检查执行状态或等待完成。
             *  必须调用 EndInvoke：用于释放资源、获取异常或返回值（尽管 Action 无返回值，但仍建议调用）。
             *  
             *  注意：
             *      BeginInvoke/EndInvoke 是 .NET 的传统异步编程模型（APM），现已不推荐用于新项目。
             *      现代 C# 推荐使用 async/await + Task.Run 实现异步：
             */
            // 异步调用，不阻塞当前线程
            m_action1.BeginInvoke(3, result =>
            {
                // 回调：任务完成后执行
                Console.WriteLine("回调：任务已结束");

                //m_action1.EndInvoke(result); // 必须调用 EndInvoke
                /* 即使 Action 没有返回值，也建议在 BeginInvoke 后调用 EndInvoke，原因包括：
                 *  释放异步调用的资源。
                 *  捕获并处理可能抛出的异常（异常不会自动抛出到主线程）。
                 *  确保异步操作完全结束。
                 */
                try
                {
                    m_action1.EndInvoke(result); // 必须调用 EndInvoke
                }
                catch (Exception ex)
                {
                    Console.WriteLine("异步方法中发生异常：" + ex.Message);
                }

            }, null);

            Debug.WriteLine("Step 2");

            Debug.WriteLine("end");
        }

        public void DoWork(int id)
        {
            Debug.WriteLine($"id={id}, DoWork, begin, thread id {Thread.CurrentThread.ManagedThreadId}");
            Thread.Sleep(3000);
            Debug.WriteLine($"id={id}, DoWork, end, thread id {Thread.CurrentThread.ManagedThreadId}");
        }

        public void Learn_Invoke()
        {
            // action.invoke 和 control.invoke 区别
            /* 只是名字相同，但它们的功能、用途和所属的上下文完全不同，以下是两者的主要区别：
             */

            /* action.invoke
             *      是所有委托类型（包括 Action）都具有的方法；
             *      用于同步调用该委托所关联的方法。
             *      参数：Action 类型声明的参数；
             */
            Action<string> action = name => Console.WriteLine($"Hello, {name}");
            action.Invoke("Alice"); // 输出: Hello, Alice
            action("Alice"); // 等价 action.Invoke("Alice")；

            /*  Control.Invoke
             *      是 Windows Forms 中 System.Windows.Forms.Control 类的一个方法。
             *      用于在创建该控件的线程上（通常是UI线程）执行委托。
             *      作用：实现跨线程安全地访问UI控件。
             *      参数：一个委托函数；
             *      是同步调用，调用线程会等待UI线程执行完委托后再继续。
             *      使用场景：当你在后台线程（如 Task、Thread）中需要更新界面控件时，必须使用 Control.Invoke 或 Control.BeginInvoke。
             *      
             *      Control.BeginInvoke 是 Control.Invoke 的异步版本，不会阻塞调用线程。
             *      在 WPF 中，对应的是 Dispatcher.Invoke。
             */
            UpdateLabel("lableNew");

            /* action.invoke 和 control.invoke 的联系
             * Action.Invoke() 可以在任何线程调用，但不能直接用于更新UI；而 Control.Invoke() 的存在正是为了解决这个问题。
             *      在后台线程中 Action 触发，Action 关联了UI更新函数，则需要使用 Control.Invoke() 驱动UI线程来执行UI控件更新。
             * Action.Invoke()：“执行一个方法”
             * Control.Invoke()：“让UI线程去执行一个方法”
             */
        }

        System.Windows.Forms.Label m_label1 = new System.Windows.Forms.Label();
        private void UpdateLabel(string text)
        {
            if (m_label1.InvokeRequired)
            {// 是否需要跨线程调用
                // 需要跨线程，使用 Invoke 封送回UI线程
                //m_label1.Invoke(new Action(() => m_label1.Text = text)); // 同步调用
                //m_label1.BeginInvoke(new Action(() => m_label1.Text = text)); // 异步调用

                try
                {
                    // 递归法
                    m_label1.Invoke(new Action<string>(UpdateLabel), text); // 同步调用
                    m_label1.BeginInvoke(new Action<string>(UpdateLabel), text); // 异步调用
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }
            else
            {
                // 同一线程，直接更新
                m_label1.Text = text;
            }
        }
    }
}
