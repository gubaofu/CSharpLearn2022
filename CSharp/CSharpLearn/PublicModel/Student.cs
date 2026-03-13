using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharpLearn.PublicModel
{
    class Student
    {
        private int m_id; // 学号
        private string m_name; // 姓名
        private string m_gender; // 性别
        private int m_age; // 年龄
        private string m_className; // 班级

        public Student(int id, string name, string gender, int age, string className)
        {
            Id = id;
            Name = name;
            Gender = gender;
            Age = age;
            ClassName = className;
        }

        public int Id { get => m_id; set => m_id = value; }
        public string Name { get => m_name; set => m_name = value; }
        public string Gender { get => m_gender; set => m_gender = value; }
        public int Age { get => m_age; set => m_age = value; }
        public string ClassName { get => m_className; set => m_className = value; }
    }
}
