using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Diagnostics;
using CSharpLearn.Gbf_Lib.Log;

/*
统计程序运行时间

方法 1: 使用 Stopwatch 类
Stopwatch 类提供了启动、停止和读取计时器的方法；
可以用来测量执行一个或多个操作所需的时间。
它是高分辨率的，并且非常适合用于性能测试。

方法 2: 记录开始时间和结束时间
使用 DateTime.Now 或者更精确的 DateTimeOffset.UtcNow 来记录开始时间和结束时间，然后计算它们之间的差异。
然而，这种方法不如 Stopwatch 准确，特别是在需要高精度计时的情况下。

通常推荐使用 Stopwatch 类来进行计时，因为它提供更高的精度并且不受系统时钟调整的影响。
DateTime 和 DateTimeOffset 受到系统时钟变化的影响，因此不适合于精确计时。

*/
namespace CSharpLearn.Gbf_Lib
{
	class Gbf_DebugTime
	{
		private static bool bDebug = true;
		private static Stopwatch stpwth = new Stopwatch();

        public static void Test()
        {
            Test_Stopwatch();
            Test_DateTimeOffset();
            Test_DateTime();
        }

        private static void Test_Stopwatch()
        {
            // 创建并启动计时器
            Stopwatch stopwatch = new Stopwatch();
            stopwatch.Start();

            // 要计时的代码段
            DoWork();

            // 停止计时器
            stopwatch.Stop();

            // 输出运行时间
            Console.WriteLine($"Test_Stopwatch: {stopwatch.ElapsedMilliseconds} mm"); // 返回整数个毫秒
            Console.WriteLine($"Test_Stopwatch: {stopwatch.Elapsed.TotalMilliseconds} mm");
            // Elapsed 属性返回一个 TimeSpan 对象，表示从调用 Start 到调用 Stop 的总时间。
            // 可以使用 TotalSeconds, TotalMilliseconds 等属性来获取不同单位的时间间隔。
        }
        
        private static void Test_DateTimeOffset()
        {
            // 记录开始时间
            DateTimeOffset startTime = DateTimeOffset.UtcNow;

            // 要计时的代码段
            DoWork();

            // 记录结束时间
            DateTimeOffset endTime = DateTimeOffset.UtcNow;

            // 计算并输出运行时间
            TimeSpan elapsedTime = endTime - startTime;
            Console.WriteLine($"Test_DateTimeOffset: {elapsedTime.TotalMilliseconds} mm");
        }


        private static void Test_DateTime()
        {
            // 记录开始时间
            //DateTime startTime = DateTime.Now;
            DateTime startTime = DateTime.UtcNow;
            // Now 和 UtcNow 区别，参见 LearnTimeDate.cs

            // 要计时的代码段
            DoWork();

            // 记录结束时间
            DateTime endTime = DateTime.UtcNow;

            // 计算并输出运行时间
            TimeSpan elapsedTime = endTime - startTime;
            Console.WriteLine($"Test_DateTime: {elapsedTime.TotalMilliseconds} mm");
        }

        private static void DoWork()
        {
            int count = 0;
            int value1 = 1;
            int value2 = 1;

            for (int i = 0; i < 1000 * 1000 * 100; i++)
            {
                // 模拟工作负载
                count++;
                value1 = value1 + i;
                value2 = value2 * (i + 1);
            }
        }

        // 启动
        public static void TimeStart()
		{
			if (!bDebug) return; 

			stpwth.Restart();
		}

        // 记录
		public static TimeSpan TimeRecord(string msg = "")
		{
			if (!bDebug) return TimeSpan.Zero;
			
			Gbf_Log.WriteLogDebug(msg + ",time_elapsed," + stpwth.Elapsed.TotalMilliseconds.ToString());
			return stpwth.Elapsed;
		}

        // 停止
		public static TimeSpan TimeStop(string msg = "")
		{
			if (!bDebug) return TimeSpan.Zero;

			stpwth.Stop();
			Gbf_Log.WriteLogDebug(msg + ",time_total,"+ stpwth.Elapsed.TotalMilliseconds.ToString());
			return stpwth.Elapsed;
		}

		//  StackTrace st = new StackTrace(new StackFrame(true));
		//  Console.WriteLine(" Stack trace for current level: {0}", st.ToString());

		//	StackFrame sf = st.GetFrame(0);
		//  Console.WriteLine(" File: {0}", sf.GetFileName());
		//	Console.WriteLine(" Method: {0}", sf.GetMethod().Name);
		//	Console.WriteLine(" Line Number: {0}", sf.GetFileLineNumber());
		//	Console.WriteLine(" Column Number: {0}", sf.GetFileColumnNumber());
	}
}
