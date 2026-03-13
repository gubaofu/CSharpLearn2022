using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace CSharpLearn.Gbf_Lib
{
    class Gbf_Debug
    {

        // 模拟一段耗时操作
        public static long DoWork_count(long len)
        {
            long count = 0;

            LogMsg("DoWork_count begin");

            for (long i = 0; i < len; i++)
            {
                count++;
            }

            LogMsg("DoWork_count end");
            return count;
        }

        public static int DoWork_sleep(int mm)
        {
            int count = 0;            
            LogMsg("DoWork_sleep begin");
            //Task.Delay(mm).Wait();
            Thread.Sleep(mm);
            LogMsg("DoWork_sleep end");
            return count;
        }

        public static void LogMsg(string msg)
        {
            Debug.WriteLine($"{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff")}, thread_{Thread.CurrentThread.ManagedThreadId}, {msg}");
        }
    }
}
