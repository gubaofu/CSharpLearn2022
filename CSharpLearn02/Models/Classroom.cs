using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharpLearn02.Models
{
    public class Classroom
    {
        public string ClassName { get; set; } = "默认班级";

        //public List<Student> Students { get; set; } = new();
        // 用 ObservableCollection 代替 List，能自动通知 UI 列表变化。
        public ObservableCollection<Student> Students { get; set; } = new();

        // 学生数量（只读，绑定用）
        public int StudentCount => Students.Count;

        public static Classroom GetTestObj()
        {
            Classroom obj = new Classroom
            {
                ClassName = "测试班级",
                Students = new ObservableCollection<Student>
                {
                    new Student { Name = "张三1", Age = 20, Email = "xxx.qq.com"},
                    new Student { Name = "张三2", Age = 20, Email = "xxx.qq.com"},
                    new Student { Name = "张三3", Age = 20, Email = "xxx.qq.com"}
                    }
            };
            return obj;
        }
    }
}