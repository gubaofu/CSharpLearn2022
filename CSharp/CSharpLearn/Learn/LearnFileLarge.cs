
using CSharpLearn.Gbf_Lib;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.IO.MemoryMappedFiles;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

/*
C#怎么快速读取100G文件
读取100GB的大文件,可能会遇到性能瓶颈、内存不足的问题。
为了高效地处理大文件，你需要采取一些优化措施。以下是几种策略和技术，可以帮助你快速读取大型文件：

     */
namespace CSharpLearn.Learn
{
    class LearnFileLarge
    {
        static string m_filePath = @"Test\largefile.txt";

        public static void Test()
        {
            Stopwatch stopwatch = new Stopwatch();

            stopwatch.Start();
            Fun1();
            stopwatch.Stop();
            Gbf_Debug.LogMsg($"Fun1, elapsed={stopwatch.Elapsed.TotalMilliseconds} mm");
            
            stopwatch.Restart();
            Fun2();
            stopwatch.Stop();
            Gbf_Debug.LogMsg($"Fun2, elapsed={stopwatch.Elapsed.TotalMilliseconds} mm");
        }

        // 1. 使用 FileStream 和 缓冲读取
        // FileStream 可以更高效地读取大文件，因为它提供了对底层操作系统文件API的直接访问，并且允许你控制缓冲区大小。
        // 
        static void Fun1()
        {
            int bufferSize = 4*1024; // 缓冲区大小，可以根据需要调整
            int count = 0;

            /* bufferSize 缓冲区大小：适当调整缓冲区大小（如4KB、8KB等）以找到最适合你场景的值。
             * FileOptions.SequentialScan：指示操作系统该流将被顺序扫描，这可以提高性能。
             */
            using (FileStream fs = new FileStream(m_filePath, FileMode.Open, FileAccess.Read, FileShare.Read,
                bufferSize, FileOptions.SequentialScan))
            using (StreamReader sr = new StreamReader(fs))
            {
                string line;
                while ((line = sr.ReadLine()) != null)
                {
                    // 处理每一行数据
                    count++;
                    //Console.WriteLine(line);
                }
            }
            Gbf_Debug.LogMsg($"Fun1 end, count={count}");
        }

        /* 方法2. 并行读取，多线程
         * 如果文件内容可以并行处理（例如，文件是按行分隔的文本文件），可以使用多线程来加速读取过程。
         * 但需要注意的是，并行读取不一定总是更快，尤其是对于磁盘I/O受限的操作。
         */
        static async Task Fun2()
        {
            await Task.Run(() =>
            {
                using (var reader = new StreamReader(m_filePath))
                {
                    string line;
                    while ((line = reader.ReadLine()) != null)
                    {
                        // 异步处理每一行数据
                        ProcessLineAsync(line);
                    }
                }
            });
        }

        static async Task ProcessLineAsync(string line)
        {
            // 模拟异步处理
            await Task.Delay(10); // 替换为实际的异步操作
            Console.WriteLine(line);
        }

        /* 方法3. 使用内存映射文件 (MemoryMappedFile)对于非常大的文件，MemoryMappedFile 是一个很好的选择。
         * 它允许你将文件的一部分映射到进程的地址空间，从而避免一次性加载整个文件到内存中。
         * 大文件内存映射，要分多次映射，每次控制好内存大小。
         */
        static void Fun3()
        {
            long fileSize = 0; // 文件大小
            //int chunkSize = 1024 * 1024; // 每次映射1MB
            int chunkSize = 16 * 1024 * 1024; // 16 MB

            FileInfo fileInfo = new FileInfo(m_filePath);
            fileSize = fileInfo.Length; // 映射这个文件长度，这是映射到虚拟内存空间
            
            using (var mmf = MemoryMappedFile.CreateFromFile(m_filePath, FileMode.Open, "mmf"))
            {
                for (long offset = 0; offset < fileSize; offset += chunkSize)
                {
                    long mapSize = Math.Min(chunkSize, fileSize - offset);

                    using (var accessor = mmf.CreateViewAccessor(offset, mapSize))
                    {
                        byte[] buffer = new byte[mapSize];
                        accessor.ReadArray(0, buffer, 0, (int)mapSize);

                        // Process the buffer here...
                        Console.WriteLine($"Processed bytes from {offset} to {offset + mapSize}");
                    }
                }
            }
        }

        /* 方法4. 分块读取如果你不需要一次性处理整个文件，而是可以逐块处理，那么可以采用分块读取的方法。
         * 这种方法有助于减少内存占用并提高效率。
         */
        static void Fun4()
        {
            int bufferSize = 4*1024; // 缓冲区大小

            using (FileStream fs = new FileStream(m_filePath, FileMode.Open, FileAccess.Read, FileShare.Read, bufferSize, FileOptions.SequentialScan))
            {
                byte[] buffer = new byte[bufferSize];
                int bytesRead;

                while ((bytesRead = fs.Read(buffer, 0, buffer.Length)) > 0)
                {
                    // 处理读取的数据
                    // 注意：这里只是简单地打印了读取的字节数
                    Console.WriteLine($"Read {bytesRead} bytes");
                }
            }
        }

        /* 方法5. 使用异步 I/O
         * 对于 I/O 密集型操作，使用异步 API 可以避免阻塞主线程，使得应用程序更加响应迅速。
         */
        static async Task Fun5()
        {
            int bufferSize = 4096;

            using (FileStream fs = new FileStream(m_filePath, FileMode.Open, FileAccess.Read, FileShare.Read, bufferSize, FileOptions.SequentialScan | FileOptions.Asynchronous))
            using (StreamReader sr = new StreamReader(fs))
            {
                string line;
                while ((line = await sr.ReadLineAsync()) != null)
                {
                    // 处理每一行数据
                    Console.WriteLine(line);
                }
            }
        }
    }
}
