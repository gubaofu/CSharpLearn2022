using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharpLearn02.Models
{
    public class Student
    {
        public string Name { get; set; } = string.Empty;
        public int Age { get; set; }
        public string Id { get; set; } = Guid.NewGuid().ToString(); // 唯一标识（用于编辑/删除）
        public string Email { get; set; } = string.Empty;
    }
}