using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharpLearn.Learn
{
    /* Lambda 表达式，即匿名函数
     * 
     */
    public class LearnLambda
    {
        public static void Test()
        { 
            LearnLambda obj = new LearnLambda();

        }

        /* Lambda 表达式，解决需要调用有参的函数，但只有无参的调用方式，例如：Task.Run;
         */
        public void Fun1()
        { 
            int usrId = 1;
            string msg = "Hello World";

            var task = Task.Run(() =>
            {
                DoWork(usrId, msg);
            });

            task.Wait();
        }

        static void DoWork(int userId, string workMsg)
        {
            Console.WriteLine($"id={userId}，Work={workMsg}");
            Task.Delay(1000).Wait(); // 模拟工作
        }
    }
}
