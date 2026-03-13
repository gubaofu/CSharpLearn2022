using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharpLearn.Gbf_Lib
{
    /// <summary>
    /// 注册表
    /// </summary>
    class Gbf_registry
    {
        private const string m_companyName = "Dongchuan";
        private const string m_exeName = "RegisterTools";
        private static readonly RegistryKey m_regKey;

        static Gbf_registry()
        {
            //Win10 读写LocalMachine权限，没有访问权限
            RegistryKey regKey  = OpenOrCreateNode(Registry.CurrentUser, "Software");
            regKey = OpenOrCreateNode(regKey, m_companyName);
            m_regKey = OpenOrCreateNode(regKey, m_exeName);
        }

        /// <summary>
        /// 查找子节点 不区分大小写
        /// </summary>
        /// <param name="regKey">当前节点</param>
        /// <param name="nodeName">子节点名称</param>
        /// <returns></returns>
        private static bool FindNode(RegistryKey regNode, string nodeName)
        {
            string[] strNames = regNode.GetSubKeyNames();
            foreach (string item in strNames)
            {
                if (item.ToLower() == nodeName.ToLower())
                {
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// 打开子节点，如果节点不存在则创建
        /// </summary>
        /// <param name="regKey">当前节点</param>
        /// <param name="nodeName">子节点名</param>
        /// <returns></returns>
        private static RegistryKey OpenOrCreateNode(RegistryKey regNode, string nodeName)
        {
            if (!FindNode(regNode, nodeName))
            {
                return regNode.CreateSubKey(nodeName);
            }
            else
            {
                return regNode.OpenSubKey(nodeName);
            }
        }
        
        /// <summary>
        /// 读取数据
        /// </summary>
        /// <param name="node">节点</param>
        /// <param name="name">名称</param>
        /// <returns></returns>
        public static object GetData(string node, string name)
        {
            RegistryKey tmp =OpenOrCreateNode( m_regKey, node);
            return tmp?.GetValue(name);
        }

        /// <summary>
        /// 写入值
        /// </summary>
        /// <param name="node">节点</param>
        /// <param name="name">名称</param>
        /// <param name="value">值</param>
        public static void AddItem(string node, string name, object value)
        {
            RegistryKey tmp = OpenOrCreateNode( m_regKey, node);
            tmp?.SetValue(name, value);
        }

        /// <summary>
        /// 读取string数据
        /// </summary>
        /// <param name="node">节点</param>
        /// <param name="name">名称</param>
        /// <param name="defalut">默认值</param>
        /// <returns></returns>
        public static string GetDataString(string node, string name, string defalut)
        {
            object ob = GetData(node, name);
            if (ob == null)
            {
                return defalut;
            }
            return (string)ob;
        }

        /// <summary>
        /// 读取int数据
        /// </summary>
        /// <param name="node">节点</param>
        /// <param name="name">名称</param>
        /// <param name="defalut">默认值</param>
        /// <returns></returns>
        public static int GetDataInt(string node, string name, int defalut)
        {
            object ob = GetData(node, name);
            if (ob == null)
            {
                return defalut;
            }
            return (int)ob;
        }
    }
}
