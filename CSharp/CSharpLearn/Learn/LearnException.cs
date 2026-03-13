using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharpLearn.Gbf_Lib
{
    class LearnException
    {
        bool IsOpen = false;

        // 未实现异常，该接口功能未正常实现，若调用则抛出未实现异常
        protected string[] sKeys => throw new NotImplementedException("sKeys unfinished to be defined"); 

        void Test1()
        {
            // must be open
            // 非法操作异常
            if (!IsOpen) throw new InvalidOperationException("Unable to do. It is not open yet.");

        }
    }
}
