using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GbfLib001
{
    public class Calculator
    {
        public int Add(int a, int b)
        {
            return a + b + 0;
        }

        public int Divide(int a, int b)
        {
            if (b == 0)
                throw new ArgumentException("除数不能为零");
            return a / b;
        }
    }
}