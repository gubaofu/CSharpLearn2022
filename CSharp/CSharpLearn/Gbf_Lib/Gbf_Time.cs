using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace CSharpLearn.Gbf_Lib
{
    public class Gbf_Time
    {
        /* 获取高精度时间，时间精度可以达到微秒
         */
        [DllImport("kernel32.dll")]
        static extern void GetSystemTimePreciseAsFileTime(out long filetime);

        public static void Test()
        {
            int len = 100;
            int max = 1000 * 1;
            int count = 0;

           List<DateTime> datetimeList = new List<DateTime>();


            for (int i = 0; i < len; i++)
            {
                count = 0;
                for (int k = 0; k < max; k++)
                {
                    count++;
                }

                DateTime now = GetNow_PreciseUtcNow();

                datetimeList.Add(now);
            }

            for (int i = 0;i < datetimeList.Count; i++)
            {
                long tick = 0;
                if (i > 1)
                {
                    tick = (datetimeList[i] - datetimeList[i - 1]).Ticks;
                }
                Debug.Write($"tm, {i}, {datetimeList[i].ToString("HH:mm:ss - ffffff")}, {tick} \r\n");
            }
        }

        // 获取精确的时间；
        public static DateTime GetNow_PreciseUtcNow()
        {
            GetSystemTimePreciseAsFileTime(out long filetime); // 获取时间计数
            return DateTime.FromFileTimeUtc(filetime); // 转换为 Utc 标准时间；
                                                       // 做 log 时建议使用utc时间，可以做到全球统一，不会因为地区不同产生时间冲突；
                                                       // 做 UI 时间显示时，再根据具体地区，做对应的区时转换；
        }
    }
}
