using CSharpLearn02.Models;
using CSharpLearn02.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Xml;

namespace CSharpLearn02.Services.Implementations
{
    public class JsonFileService : IFileService
    {
        // 使用 System.Text.Json（.NET Core 内置），无需额外 NuGet 包。
        // 推荐使用 System.Text.Json（.NET Core 3.0+ / .NET 5+ 内置）;
        // 若是.Net Framework，则使用第三方库，如 Newtonsoft.Json（Json.NET）。

        private readonly JsonSerializerOptions _options = new()
        {
            WriteIndented = true, // 让生成的 JSON 文本具有可读的缩进格式（美化输出），而不是紧凑的一行。
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase // 命名格式，使用驼峰命名法
        };

        public static void TestDemo()
        {
            string filePath = "config.json";
            Classroom obj = Classroom.GetTestObj();

            // 序列化并写入文件
            string json = JsonSerializer.Serialize(obj, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(filePath, json);

            // 从文件读取并反序列化
            string jsonRd = File.ReadAllText(filePath);
            Classroom? loadedConfig = JsonSerializer.Deserialize<Classroom>(jsonRd);

            if (loadedConfig != null)
            {
                Console.WriteLine($"ClassName: {loadedConfig.ClassName}");
                Console.WriteLine($"StudentCount: {loadedConfig.StudentCount}");
            }
        }

        public Classroom LoadClassroom(string filePath)
        {
            if (!File.Exists(filePath))
            {
                return new Classroom();
            }

            var json = File.ReadAllText(filePath);
            // Json 序列化器，反序列化，将 Json 字符串转为对象
            // 如果反序列化失败，返回一个新的 Classroom 对象，避免返回 null。
            return JsonSerializer.Deserialize<Classroom>(json, _options) ?? new Classroom();
        }

        public void SaveClassroom(Classroom classroom, string filePath)
        {
            // Json 序列化器，序列化，将对象转为 Json 字符串
            var json = JsonSerializer.Serialize(classroom, _options);
            Directory.CreateDirectory(Path.GetDirectoryName(filePath)!);
            File.WriteAllText(filePath, json);
        }
    }
}