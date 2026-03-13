using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharpLearn.Model
{
    [Serializable]
    public class Student
    {      
        public string Name { get; set; }
        public int Age { get; set; }
        public string Gender { get; set; }

        // 无参构造函数（XML 序列化必需）
        public Student() { }

        public Student(string name, int age, string gender)
        {
            Name = name;
            Age = age;
            Gender = gender;
        }
    }
}
