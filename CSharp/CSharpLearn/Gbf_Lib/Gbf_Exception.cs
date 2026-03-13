using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CSharpLearn.Gbf_Lib
{
    public class Gbf_Exception: Exception
    { 
        // 错误码属性
        public int ErrorCode { get; }

        // 无参构造函数
        public Gbf_Exception() : base()
        {
            ErrorCode = 0;
        }

        // 只有错误码的构造函数
        public Gbf_Exception(int errorCode) : base()
        {
            ErrorCode = errorCode;
        }

        // 只有消息的构造函数
        public Gbf_Exception(string message) : base(message)
        {
            ErrorCode = 0;
        }

        // 错误码 + 消息
        public Gbf_Exception(int errorCode, string message) : base(message)
        {
            ErrorCode = errorCode;
        }

        // 错误码 + 消息 + 内部异常（用于包装其他异常）
        public Gbf_Exception(int errorCode, string message, Exception innerException)
            : base(message, innerException)
        {
            ErrorCode = errorCode;
        }

        // 可选：重写 ToString() 以包含错误码
        public override string ToString()
        {
            return $"[{nameof(Gbf_Exception)}] ErrorCode: {ErrorCode}, Message: {Message}, StackTrace: {StackTrace}";
        }

        #region Test =================================================
        public static void Test()
        {
            try
            {
                ProcessUserInput("");
            }
            catch (Gbf_Exception ex)
            {
                Console.WriteLine($"捕获异常：");
                Console.WriteLine($"错误码: {ex.ErrorCode}");
                Console.WriteLine($"消息: {ex.Message}");
                Console.WriteLine($"详细信息: {ex}");
            }
        }

        private static void ProcessUserInput(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
            {
                throw new Gbf_Exception(1001, "用户输入不能为空。");
            }

            if (input.Length < 3)
            {
                throw new Gbf_Exception(1002, "输入长度不能少于3个字符。", new ArgumentException("Too short"));
            }

            Console.WriteLine($"输入: {input}");
        }
        #endregion
    }
}
