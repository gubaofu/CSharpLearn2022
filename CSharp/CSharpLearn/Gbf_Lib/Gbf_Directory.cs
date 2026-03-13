using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharpLearn.Gbf_Lib
{
	class Gbf_Directory
	{
		/// <summary>
		///	清空文件夹
		/// </summary>
		/// <param name="dirPath"></param>
		public static void ClearFolder(string dirPath)
		{
			if (!Directory.Exists(dirPath)) return; // 文件夹是否存在

			foreach (string file in Directory.GetFileSystemEntries(dirPath))
			{
				if (File.Exists(file))
				{
					FileInfo fi = new FileInfo(file);
					if (fi.Attributes.ToString().IndexOf("ReadOnly") != -1)
					{//只读文件处理
						fi.Attributes = FileAttributes.Normal;
					}
					try
					{
						File.Delete(file);//删除文件 
					}
					catch
					{
						continue;
					} 
				}
				else
				{//文件夹处理
					DirectoryInfo d1 = new DirectoryInfo(file);
					if (d1.GetFiles().Length != 0)
					{
						ClearFolder(d1.FullName);//递归清空子文件夹
					}
					try
					{
						Directory.Delete(file);//删除子文件夹
					}
					catch
					{
						continue;
					}
				}
			}
		}


        // 遍历文件夹下所有文件
        // 递归法
        public static List<string> GetFiles1(string dirPath)
        {
            List<string> files = new List<string>();
            DirectoryInfo dirInfo = new DirectoryInfo(dirPath);
            FileSystemInfo[] fsinfos = dirInfo.GetFileSystemInfos();

            foreach (FileSystemInfo fsinfo in fsinfos)
            {
                if (fsinfo is DirectoryInfo)     //判断是否为文件夹
                {
                    files.AddRange(GetFiles1(fsinfo.FullName));
                }
                else
                {
                    files.Add(fsinfo.FullName);//输出文件的全部路径
                }
            }
            return files;
        }
        // 迭代法
        public  static List<string> GetFiles(string dirPath)
        {
            List<string> files = new List<string>();
            DirectoryInfo dirInfo = new DirectoryInfo(dirPath);
            FileSystemInfo[] fsinfos = dirInfo.GetFileSystemInfos();
            List<string> subDirList = new List<string>();
            subDirList.Add(dirPath);

            while (subDirList.Count > 0)
            {
                string dir = subDirList.Last();
                subDirList.RemoveAt(subDirList.Count -1);

                foreach (FileSystemInfo fsinfo in fsinfos)
                {
                    if (fsinfo is DirectoryInfo)     //判断是否为文件夹
                    {
                        subDirList.Add(fsinfo.FullName); // 文件夹加入待查列表
                    }
                    else
                    {
                        files.Add(fsinfo.FullName);// 文件路径
                    }
                }
            }
            return files;
        }
	}
}
