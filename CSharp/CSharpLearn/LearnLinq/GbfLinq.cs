using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharpLearn.LearnLinq
{
    public class GbfLinq
    {
        public static void Test()
        { 
            GbfLinq obj = new GbfLinq();

            obj.LinqQuery();
            obj.LinqFunction();
            obj.LinqQuerySort();
            obj.LinqFunctionSort();
            obj.LinqLotsOfNumbers();
            obj.LinqLotsOfNumbers_Math ();

            GbfLinqComplexObjects complexObj = new GbfLinqComplexObjects();
            complexObj.LinqComplexObjects();
            complexObj.LinqQueryProjection();
            complexObj.LinqQueryProjectionFun();
        }

        // Linq 查询语法
        public void LinqQuery()
        {
            string[] names = { "Alonso", "Zheng", "Smith", "Jones", "Smythe", "Small", "Ruiz", "Hsieh",
            "Jorgenson"};

            var queryResults = from n in names  // 查询范围
                               where n.StartsWith("S")  // 条件，true 选择结果
                               select n; // 选择结果

            // 延迟执行
            // Linq 查询语句只是保存了一个查询计划，并没有实际执行查询；
            // 仅当访问查询结果时，才会执行查询。
            Console.WriteLine("Names beginning with S:");
            foreach (var item in queryResults)
            {
                Console.WriteLine(item);
            }
        }

        // Linq 方法语法
        public void LinqFunction()
        {
            string[] names = { "Alonso", "Zheng", "Smith", "Jones", "Smythe", "Small", "Ruiz", "Hsieh",
            "Jorgenson"};

            var queryResults = names.Where(n => n.StartsWith("s"));
            // 解释：
            // Linq 方法语法，需要传入一个方法或函数；
            // 将lambda表达式（n => n.StartsWith("s")）编译成匿名方法，传给Where扩展方法。

            foreach (var item in queryResults)
            {
                Console.WriteLine(item);
            }
        }

        // Linq 排序结果
        public void LinqQuerySort()
        {
            string[] names = { "Alonso", "Zheng", "Smith", "Jones", "Smythe", "Small", "Ruiz", "Hsieh",
            "Jorgenson"};

            var queryResults = from n in names
                               where n.StartsWith("S")
                               orderby n  // 排序，默认 升序
                               select n;

            Console.WriteLine("升序：");
            foreach (var item in queryResults)
            {
                Console.WriteLine(item);
            }

            var queryResults2 = from n in names
                               where n.StartsWith("S")
                               orderby n descending // 排序，声明 降序
                               select n;

            Console.WriteLine("降序：");
            foreach (var item in queryResults2)
            {
                Console.WriteLine(item);
            }

            var queryResults3 = from n in names
                                where n.StartsWith("S")
                                orderby n.Substring(n.Length - 1) // 按最后一个字符排序
                                select n;

            Console.WriteLine("按最后一个字符排序：");
            foreach (var item in queryResults3)
            {
                Console.WriteLine(item);
            }

        }

        // Linq 方法语法
        public void LinqFunctionSort()
        {
            string[] names = { "Alonso", "Zheng", "Smith", "Jones", "Smythe", "Small", "Ruiz", "Hsieh",
            "Jorgenson"};

            var queryResults = names.OrderBy(n => n).Where(n => n.StartsWith("s"));

            foreach (var item in queryResults)
            {
                Console.WriteLine(item);
            }
        }

        public void LinqLotsOfNumbers()
        {
            int[] numbers = generateLotsOfNumbers(12345678);

            Console.WriteLine("Numbers less than 1000:");

            var queryResults =
                from n in numbers
                where n < 1000
                select n;

            foreach (var item in queryResults)
            {
                Console.WriteLine(item);
            }
        }

        private void LinqLotsOfNumbers_Math()
        {

            int[] numbers = generateLotsOfNumbers(12345678);

            Console.WriteLine("Numeric Aggregates");

            var queryResults =
                from n in numbers
                where n > 1000
                select n
               ;

            Console.WriteLine("Count of Numbers > 1000");
            Console.WriteLine(queryResults.Count());

            Console.WriteLine("Max of Numbers > 1000");
            Console.WriteLine(queryResults.Max());

            Console.WriteLine("Min of Numbers > 1000");
            Console.WriteLine(queryResults.Min());

            Console.WriteLine("Average of Numbers > 1000");
            Console.WriteLine(queryResults.Average());

            Console.WriteLine("Sum of Numbers > 1000");
            //Console.WriteLine(queryResults.Sum()); // 无参版本，会发生溢出异常；因为 n 为 int，最大2^32；
            Console.WriteLine(queryResults.Sum(n => (long)n)); // 需要将 n 转换为 long，64位，不会发生溢出。

            Console.Write("Program finished, press Enter/Return to continue:");
            Console.ReadLine();
        }

        private static int[] generateLotsOfNumbers(int count)
        {
            Random generator = new Random(0);
            int[] result = new int[count];
            for (int i = 0; i < count; i++)
            {
                result[i] = generator.Next();
                //Console.WriteLine(i + " " + result[i]);
            }
            return result;
        }

    }
}
