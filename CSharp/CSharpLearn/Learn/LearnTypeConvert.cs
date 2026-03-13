using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharpLearn.Learn
{
    class LearnTypeConvert
    {
        private enum ErrEnum
        {
            noError = 0,
            err1,
            err2,
            unKnowErr = 999
        }

        public static void Test()
        {
            ErrEnum err = ErrEnum.noError;
            
            err = (ErrEnum)2;
            System.Console.WriteLine($"err={err}");
            err = (ErrEnum)10; // 未定义的枚举值，直接显示数字
            System.Console.WriteLine($"err={err}");
                       
            err = (ErrEnum)Enum.ToObject(typeof(ErrEnum), 11); // 未定义的枚举值，直接显示数字
            System.Console.WriteLine($"err={err}");

            // 枚举类型强制转换
            byte byteValue = (byte)err; // 会报"强制转换错误"异常
            byte byteValue2 = (byte)(int)err; // 需要使用 int 作为中转。
        }

        public void Convert1()
        {
            int value = 5;
            ErrEnum err;

            if (Enum.IsDefined(typeof(ErrEnum), value))
            {
                err = (ErrEnum)value;
                Console.WriteLine(err);
            }
            else
            {
                Console.WriteLine("值不是枚举的有效成员");
            }
        }

        public void Convert2()
        {
            int value = 5;

            if (Enum.TryParse(value.ToString(), out ErrEnum err))
            {
                Console.WriteLine(err); // Green
            }
            else
            {
                Console.WriteLine("转换失败");
            }
        }

        public void Convert3()
        {
            // 使用
            ErrEnum err = ToEnum<ErrEnum>(2);
            Console.WriteLine(err);
        }

        public static T ToEnum<T>(int value) where T : struct, Enum
        {
            if (Enum.IsDefined(typeof(T), value))
            {
                return (T)(object)value;
            }
            else
            {
                throw new ArgumentException($"值 {value} 不是 {typeof(T)} 的有效枚举值");
            }
        }

    }
}
