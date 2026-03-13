using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Lib.GbfLib
{
    // 模拟鼠标点击
    // 使用 user32.dll 中的 mouse_event 方法来模拟鼠标点击事件
    public class SimulateMouse
    {
        // 定义鼠标事件的常量
        private const int MOUSEEVENTF_LEFTDOWN = 0x02;

        private const int MOUSEEVENTF_LEFTUP = 0x04;

        private const int MOUSEEVENTF_RIGHTDOWN = 0x08;

        private const int MOUSEEVENTF_RIGHTUP = 0x10;

        // 引入user32.dll库中的mouse_event方法
        [DllImport("user32.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.StdCall)]
        public static extern void mouse_event(uint dwFlags, uint dx, uint dy, uint cButtons, uint dwExtraInfo);

        // method to simulate mouse click at given coordinates
        public static void MouseClick_Left(int x, int y)
        {
            // 将鼠标移动到指定位置
            Cursor.Position = new System.Drawing.Point(x, y);

            // 模拟鼠标左键按下
            mouse_event(MOUSEEVENTF_LEFTDOWN, (uint)x, (uint)y, 0, 0);
            // 模拟鼠标左键释放
            mouse_event(MOUSEEVENTF_LEFTUP, (uint)x, (uint)y, 0, 0);

            // simulate mouse click at given coordinates
            Console.WriteLine("Mouse left click at ({0}, {1})", x, y);
        }

        public static void MouseClick_Right(int x, int y)
        {
            // 将鼠标移动到指定位置
            Cursor.Position = new System.Drawing.Point(x, y);

            // 模拟鼠标右键按下
            mouse_event(MOUSEEVENTF_RIGHTDOWN, (uint)x, (uint)y, 0, 0);
            // 模拟鼠标右键释放
            mouse_event(MOUSEEVENTF_RIGHTUP, (uint)x, (uint)y, 0, 0);

            // simulate mouse click at given coordinates
            Console.WriteLine("Mouse right click at ({0}, {1})", x, y);
        }
    }
}