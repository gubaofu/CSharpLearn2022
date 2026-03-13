using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharpLearn.Learn
{
    public class LearnTimeDate
    {
        void Test_Sleep()
        {
            global::System.Threading.Thread.Sleep(1000); // 阻塞执行  
        }

        async void Test_Delay()
        {
            await Task.Delay(10); // 异步执行
        }

        /*
DateTime 时间精度
        DateTime 的最小单位是 1 tick = 100 纳秒；
            1 微秒 = 10 ticks
            1 毫秒 = 10,000 ticks

        DateTime 没有直接显示微秒的字符串格式，需通过 Ticks 手动提取微秒！
            // 获取当前秒内的微秒（更常用）
            微秒, micro-seconds = (now.Ticks % 10_000) / 10; // 1 微秒 = 10 ticks；
         */

        public static void Test_GetTime()
        {
            string msg;
            string[] txt = new string[128];
            int cnt = 0;

            // 获取当前时间，精度 ms
            System.DateTime dt = System.DateTime.Now; // 获取当地时区时间
            System.DateTime dt_utc = System.DateTime.UtcNow; // 获得世界标准时间
            /* DateTime.Now:
             * 返回本地计算机的当前日期和时间。这个值依赖于系统的时区配置,包含了系统的夏令时（DST）调整；
             * DateTime.UtcNow:
             * 返回协调世界时（UTC, Universal Time Coordinated），这是一个全球标准的时间基准，不受本地时区或夏令时的影响。
             */

            Debug.WriteLine($"dt.kind = {dt.Kind}");
            Debug.WriteLine($"dt2.kind = {dt_utc.Kind}");
            /*DateTime.Now 对象的 Kind 属性被设置为 DateTimeKind.Local，表示这是一个本地时间。
             *DateTime.UtcNow 对象的 Kind 属性被设置为 DateTimeKind.Utc，表示这是一个 UTC 时间。
            */

            /* local 与 utc 转换
             * DateTime.Now 和 DateTime.UtcNow 的 Kind 属性不同，在进行时间转换时，.NET 框架会根据 Kind 属性来决定如何处理这些时间值。
             */
            DateTime utcTime = dt.ToUniversalTime();
            DateTime localTime = dt_utc.ToLocalTime();
            
            // 

            // 显示时间格式 ========================================================================================

            // ToString =================================
            // 日期类自定义方法，转换为字符串
            txt[cnt++] = dt.ToString(); // 2023/10/21 10:59:49 
            txt[cnt++] = dt.ToLongDateString();//2005年11月5日  
            txt[cnt++] = dt.ToShortDateString();//2005-11-5 
            txt[cnt++] = dt.ToLongTimeString();//13:21:25  
            txt[cnt++] = dt.ToShortTimeString();//13:21   

            txt[cnt++] = dt.ToString("yyyy年MM月dd日 HH:mm:ss.ffff");//2005年11月5日 13:45:56.1234
                                                                  // 月 M大写，分 m小写。“月”比“分”大，所以大写。
                                                                  // 时 H大写
                                                                  // 其他默认 小写\
            txt[cnt++] = dt.ToString("yyyy-MM-dd"); //2005-11-5，其他格式 以此类推……

            // 预定义的时间格式
            txt[cnt++] = dt.GetDateTimeFormats('f')[0].ToString();//2005年11月5日 14:06  
            txt[cnt++] = dt.GetDateTimeFormats('g')[0].ToString();//2005-11-5 14:06  

            txt[cnt++] = dt.GetDateTimeFormats('D')[0].ToString();//2005年11月5日  
            txt[cnt++] = dt.GetDateTimeFormats('D')[1].ToString();//2005 11 05  
            txt[cnt++] = dt.GetDateTimeFormats('D')[2].ToString();//星期六 2005 11 05  
            txt[cnt++] = dt.GetDateTimeFormats('D')[3].ToString();//星期六 2005年11月5日  

            txt[cnt++] = dt.GetDateTimeFormats('t')[0].ToString();//14:06  

            txt[cnt++] = dt.GetDateTimeFormats('y')[0].ToString();//2005年11月  
            txt[cnt++] = dt.GetDateTimeFormats('M')[0].ToString();//11月5日  

            txt[cnt++] = dt.GetDateTimeFormats('r')[0].ToString();//Sat, 05 Nov 2005 14:06:25 GMT
            txt[cnt++] = dt.GetDateTimeFormats('s')[0].ToString();//2005-11-05T14:06:25  

            // string.Format =================================
            // string 类对日期的特殊处理
            cnt = 0;
            txt[cnt++] = string.Format("{0:yyyyMMddHHmmssffff}", dt); // 202310211059492231 格式类似 ToString
            txt[cnt++] = string.Format("{0:yyyyMMdd}", dt); // 20231021，其他以此类推……
            // 常用格式
            txt[cnt++] = string.Format("{0}", dt);// 2005-11-5 14:23:23

            txt[cnt++] = string.Format("{0:f}", dt);// 2005年11月5日 14:23  
            txt[cnt++] = string.Format("{0:F}", dt);// 2005年11月5日 14:23:23  
            txt[cnt++] = string.Format("{0:g}", dt);// 2023/10/21 10:59 
            txt[cnt++] = string.Format("{0:G}", dt);// 2023/10/21 10:59:49

            txt[cnt++] = string.Format("{0:d}", dt);// 2005-11-5
            txt[cnt++] = string.Format("{0:D}", dt);// 2005年11月5日  
            txt[cnt++] = string.Format("{0:t}", dt);//14:23  
            txt[cnt++] = string.Format("{0:T}", dt);//14:23:23  

            txt[cnt++] = string.Format("{0:Y}", dt);// 2005年11月  
            txt[cnt++] = string.Format("{0:M}", dt);//11月5日  

            txt[cnt++] = string.Format("{0:R}", dt);//Sat, 05 Nov 2005 14:23:23 GMT  
            txt[cnt++] = string.Format("{0:s}", dt);//2005-11-05T14:23:23  

            txt[cnt++] = string.Format("{0:u}", dt);//2005-11-05 14:23:23Z  
            txt[cnt++] = string.Format("{0:U}", dt);//2005年11月5日 6:23:23  // 差8个小时时差


            // 格式化
            int us = (int)(dt.Ticks % 10000) / 10; // 微秒
            txt[cnt++] = $"当前时间（含微秒）: {dt:yyyy-MM-dd HH:mm:ss.ffffff}.{us:D6}";

            // 时间信息，变量值 ========================================================================================
            //1.2 取当前年
            int 年 = dt.Year;
            //1.3 取当前月
            int 月 = dt.Month;
            //1.4 取当前日
            int 日 = dt.Day;
            //1.5 取当前时
            int 时 = dt.Hour;
            //1.6 取当前分
            int 分 = dt.Minute;
            //1.7 取当前秒
            int 秒 = dt.Second;
            //1.8 取当前毫秒
            int 毫秒 = dt.Millisecond; // 0-999 ms


            txt[cnt++] = dt.Date.ToString();//2005-11-5 0:00:00  
            txt[cnt++] = dt.TimeOfDay.ToString();//13:30:28.4412864  

            txt[cnt++] = dt.DayOfWeek.ToString();//Saturday  
            txt[cnt++] = dt.DayOfYear.ToString();//309  
            txt[cnt++] = dt.Ticks.ToString();//632667942284412864  

            txt[cnt++] = dt.ToFileTime().ToString();//127756416859912816  
            txt[cnt++] = dt.ToFileTimeUtc().ToString();//127756704859912816  
                                                       /* DateTime.ToFileTime() 将当前DateTime对象的值转换为Windows文件时间
                                                        可以获得当前时间的长整型数字，这个数字应该是由年精确到微秒(或许更多)的，
            应用：
                所以用它作文件名的话几乎不会重复，
                如果是多用户同时操作的程序(比如网站)可以考虑加上用户的IP或编号、用户名做尾缀，或者增加一个多为的随机数，或者以文件的字节数作为尾缀，都是比较可靠的做法。

            UTC 时间：Universal Time Coordinated，协调世界时。
                通俗的理解为，这个时间是全世界通用的基准时间，即全世界都公用的一个时间。
                UTC时间实际上反映了一种约定，即为全世界所认可的一个统一时间，而不是某特定地区的时间。
                                                        */

            txt[cnt++] = dt.ToLocalTime().ToString(); // 2005-11-5 21:21:25，转为当地时区时间，
            txt[cnt++] = dt.ToUniversalTime().ToString(); // 2005-11-5 5:21:25，转为世界标准UTC时间
            
            txt[cnt++] = dt.ToOADate().ToString();//38661.5565508218  
                                                  /* 一个双精度浮点数，它包含与此实例的值等效的 OLE 自动化日期。
                                                   * OLE 自动化日期作为浮点数实现，
                                                   * 其整型分量是 1899 年 12 月 30 日午夜前后的天数，
                                                   * 其小数部分表示当天除以 24 的时间。
                                                   * 例如，
                                                   1899 年 12 月 31 日午夜表示 1.0;
                                                   上午 6，1900 年 1 月 1 日以 2.25 表示：
                                                   午夜，1899 年 12 月 29 日以 -1.0 表示：
                                                   6 A.M.， 1899 年 12 月 29 日由 -1.25 表示。

                                      基本 OLE 自动化日期为 1899 年 12 月 30 日午夜。
                                      最低 OLE 自动化日期为午夜，1 月 1 日 0100 年 1 月 1 日。
                                      最大 OLE 自动化日期与 DateTime.MaxValue9999 年 12 月 31 日的最后一刻相同。
                                                   */
                       
            txt[cnt++] = dt.AddYears(1).ToString();//2006-11-5 13:47:04  
            txt[cnt++] = dt.AddMonths(1).ToString();//2005-12-5 13:47:04  
            txt[cnt++] = dt.AddDays(1.1).ToString();//2005-11-6 16:11:04  

            txt[cnt++] = dt.AddHours(1.1).ToString();//2005-11-5 14:53:04   
            txt[cnt++] = dt.AddMinutes(1.1).ToString();//2005-11-5 13:48:10  
            txt[cnt++] = dt.AddSeconds(1.1).ToString();//2005-11-5 13:47:05  

            txt[cnt++] = dt.AddMilliseconds(1.1).ToString();//2005-11-5 13:47:04 
            txt[cnt++] = dt.AddTicks(1000).ToString();//2005-11-5 13:47:04  
        }
    }
}
