using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace CSharpLearn.Gbf_Lib
{
	/// <summary>
	/// 配置文件INI操作
	/// </summary>
	class Gbf_Ini
	{
		//原创地址http://www.luofenming.com/show.aspx?id=ART2018032800001
		[DllImport("kernel32")]
		private static extern long GetPrivateProfileString(string section, string key, string def, StringBuilder retval, int size, string filepath);
		[DllImport("kernel32")]
		private static extern long WritePrivateProfileString(string section, string key, string val, string filepath);

		private static string filepath = @".\config.ini";

		/// <summary>
		/// 读配置文件
		/// </summary>
		/// <param name="section"></param>
		/// <param name="key"></param>
		/// <param name="def"></param>
		/// <param name="size"></param>
		/// <param name="filepath"></param>
		/// <returns></returns>
		public static String GetValue(string section, string key, string def)
		{
			StringBuilder sb = new StringBuilder(1024);
			GetPrivateProfileString(section, key, def, sb, sb.Capacity, filepath);
			return sb.ToString();
		}
        /// <summary>
        /// 写入数据到配置文件
        /// </summary>
        /// <param name="section"></param>
        /// <param name="key"></param>
        /// <param name="val"></param>
        /// <param name="filePath"></param>
        /// <returns></returns>
        public static long SetValue(string section, string key, string val, string filePath)
        {
            return WritePrivateProfileString(section, key, val, filePath);
        }
        /// <summary>
        /// 读配置文件
        /// </summary>
        /// <param name="section"></param>
        /// <param name="key"></param>
        /// <param name="def"></param>
        /// <param name="filePath"></param>
        /// <returns></returns>
        public static String GetValue(string section, string key, string def, string filePath)
        {
            StringBuilder retval = new StringBuilder(1024);
            GetPrivateProfileString(section, key, def, retval, retval.Capacity, filePath);
            return retval.ToString();
        }
        /// <summary>
        /// 写入数据到配置文件
        /// </summary>
        /// <param name="section"></param>
        /// <param name="key"></param>
        /// <param name="val"></param>
        /// <param name="filepath"></param>
        /// <returns></returns>
        public static long SetValue(string section, string key, string val)
		{
			return WritePrivateProfileString(section, key, val, filepath);
		}
		// 删除ini文件下所有段落
		public void ClearAllSection()
		{
			SetValue(null, null, null);
		}
		//删除ini文件下personal段落下的所有键
		public void ClearSection(string Section)
		{
			SetValue(Section, null, null);
		}

        /// <summary>
        /// 读配置文件，若该条数据不存在则写入
        /// </summary>
        /// <param name="section"></param>
        /// <param name="key"></param>
        /// <param name="def"></param>
        /// <param name="filePath"></param>
        /// <returns></returns>
        public static String GetValueOrSet(string section, string key, string def, string filePath)
        {
            string txt = GetValue(section, key, def, filePath);
            if (txt == def)
            {
                SetValue(section, key, def, filePath);
            }
            return txt;
        }


        /// <summary>
        /// 测试
        /// </summary>
        public void Test()
		{
			Gbf_Ini.SetValue("Test", "Key", "111");
			string msg = Gbf_Ini.GetValue("Test", "Key", "000");
		}
	}

}
