using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharpLearn.Model
{
    internal class Person
    {
        private string _name;
        public string Name => _name;
        private int _age;
        public int Age => _age;
        private Person _child;
        public Person Child => _child;
    }
}
