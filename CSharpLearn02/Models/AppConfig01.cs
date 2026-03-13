using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharpLearn02.Models
{
    public class AppConfig01
    {
        public string DatabaseHost { get; set; } = "localhost";
        public int Port { get; set; } = 5432;
        public bool EnableLogging { get; set; } = true;

        public static AppConfig01 GetTestObj()
        {
            return new AppConfig01
            {
                DatabaseHost = "192.168.1.10",
                Port = 3306,
                EnableLogging = true
            };
        }
    }
}