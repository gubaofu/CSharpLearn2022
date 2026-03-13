using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharpLearn
{
    internal class MyClass: MyBase
    {
        
        public override string ToString()
        {
            return string.Format($"MyClass({a}, {b})");
        }
    }
}
