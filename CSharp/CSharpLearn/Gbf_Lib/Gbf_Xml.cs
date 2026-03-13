using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Serialization;

namespace CSharpLearn.Gbf_Lib
{
	class Gbf_Xml
	{

		#region 读取XML配置文件
		/// <summary>
		/// 读取XML配置文件  失败返回null
		/// </summary>
		/// <param name="filePath">xml文件路径，相对于bin下debug目录</param>
		/// <returns>xml文档对象</returns>
		public static XmlDocument readXml(string filePath)
		{
			//获取可执行文件的路径-即bin目录下的debug或者release目录
			string context = System.Windows.Forms.Application.StartupPath;
			//拼接全路径
			string path = String.Concat(context, filePath);
			XmlDocument xml = new XmlDocument();
			//打开一个xml
			try
			{
				xml.Load(path);
				return xml;
			}
			catch (Exception ex)
			{
				Console.WriteLine(ex.Message);
				return null;
			}
		}
		#endregion

		#region 写入XML配置文件
		/// <summary>
		///  写入XML配置文件 成功返回True 失败返回false
		/// </summary>
		/// <param name="xml">xml对象</param>
		/// <param name="filePath">文件路径</param>
		/// <returns></returns>
		public static Boolean writeXml(XmlDocument xml, string filePath)
		{
			//获取可执行文件的路径-即bin目录下的debug或者release目录
			string context = System.Windows.Forms.Application.StartupPath;
			//拼接全路径
			string path = String.Concat(context, filePath);
			try
			{
				xml.Save(path);
				return true;
			}
			catch (Exception ex)
			{
				Console.WriteLine(ex.Message);
				return false;
			}
		}
		#endregion

		#region 匹配 XPath 表达式的第一个 XmlNode
		/// <summary>
		/// 匹配 XPath 表达式的第一个 XmlNode
		/// </summary>
		/// <param name="xml">xml文档对象</param>
		/// <param name="xPath">xPath-路径匹配表达式</param>
		/// <returns>xml节点对象失败返回Null</returns>
		public static XmlNode getXmlNode(XmlDocument xml, string xPath)
		{
			//选择匹配 XPath 表达式的第一个 XmlNode
			XmlNode xmlNode = xml.SelectSingleNode(xPath);
			//读取节点数据
			if (xmlNode != null)
			{
				return xmlNode;
			}
			else
			{
				return null;
			}
		}
		#endregion

		#region 获取节点text
		/// <summary>
		/// 获取节点text
		/// </summary>
		/// <param name="xml获取节点textNode">节点对象</param>
		/// <returns>返回null则失败，返回""则代表节点内容为空，成功返回节点text</returns>
		public static string getNodeText(XmlNode xmlNode)
		{
			//读取节点数据
			if (xmlNode != null)
			{
				string nodeText = xmlNode.InnerText;
				if (nodeText != null)
				{
					return nodeText;
				}
				else
				{
					return "";
				}
			}
			else
			{
				return null;
			}
		}
		#endregion

		#region 根据xPath获取节点个数
		/// <summary>
		/// 根据xPath获取节点个数
		/// </summary>
		/// <param name="xml">xml文档对象</param>
		/// <param name="xPath">xPath表达式</param>
		/// <returns>返回符合xPath的节点数，没有则返回0</returns>
		public static int getCountByXpath(XmlDocument xml, string xPath)
		{
			//读取节点list
			XmlNodeList nodelist = xml.SelectNodes(xPath);
			if (nodelist != null)
			{
				return nodelist.Count;
			}
			else
			{
				return 0;
			}
		}
		#endregion

		#region 根据xPath获取节点列表
		/// <summary>
		///  根据xPath获取节点列表
		/// </summary>
		/// <param name="xml">xml文档对象</param>
		/// <param name="xPath">xPath表达式</param>
		/// <returns>返回符合xPath的节点列表，失败返回null</returns>
		public static XmlNodeList getNodeListByXpath(XmlDocument xml, string xPath)
		{
			//读取节点list
			return xml.SelectNodes(xPath);
		}
		#endregion


		//=================================

		public static void XmlCreate(string filePath)
		{
			//创建一个XML文档
			XmlDocument xml = new XmlDocument();

			//创建第一行描述信息,添加到文档中
			XmlDeclaration dec = xml.CreateXmlDeclaration("1.0", "utf-8", null);
			xml.AppendChild(dec);

			//添加根节点
			XmlElement root = xml.CreateElement("setup");
			xml.AppendChild(root);

			//添加节点
			XmlElement xmldata = xml.CreateElement("Test");
			root.AppendChild(xmldata);
			XmlElement Books = xml.CreateElement("Books");
			xmldata.AppendChild(Books);
			XmlElement Book = xml.CreateElement("Book");
			Books.AppendChild(Book);

			//添加节点，设置基本值
			XmlElement name = xml.CreateElement("name");
			name.InnerText = "水浒传";
			Book.AppendChild(name);
			XmlElement author = xml.CreateElement("author");
			author.InnerText = "施耐庵";
			author.SetAttribute("type", "string");
			author.SetAttribute("count", "30");
			Book.AppendChild(author);

			xml.Save(filePath);
		}

		public static void XmlWrite(string filePath, string section, string key, string val)
		{
			XmlDocument xml = new XmlDocument();
			XmlElement root;

			//首先判断文件是否存在，如果存在则追加否则在创建一个
			if (File.Exists(filePath))
			{
				xml.Load(filePath);
				root = xml.DocumentElement;
			}
			else
			{
				xml.AppendChild(xml.CreateXmlDeclaration("1.0", "utf-8", null));
				root = xml.CreateElement("setup");
				xml.AppendChild(root);
			}
			//给根节点添加子节点
			XmlElement secEle = xml.CreateElement(section);
			root.AppendChild(secEle);

			XmlElement keyEle = xml.CreateElement(key);
			keyEle.InnerText = val;
			secEle.AppendChild(keyEle);

			xml.Save(filePath);
		}

		/// <summary>
		/// xml遍历
		/// </summary>
		/// <param name="xml"></param>
		public static void XmlTraversal(XmlDocument xml)
		{
			// 获取根节点
			XmlElement root = xml.DocumentElement;
			XmlNodeList orderChildr = root.ChildNodes;
			foreach (XmlNode item in orderChildr)
			{
				Console.WriteLine("NodeName：" + item.Name + "InnerText：" + item.InnerText);
			}

			//XmlElement orderitem = root["Items"];
			//XmlNodeList itemlist = orderitem.ChildNodes;
			//foreach (XmlNode item in itemlist)
			//{// 遍历属性
			//	Console.WriteLine(item.Attributes["Name"].Value + " " + item.Attributes["Count"].Value);
			//}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="xn"></param>
		public static void XmlRemove(XmlNode xn)
		{
			//xn.RemoveChild(xnchild); //删除指定的子节点
			//xn.RemoveAll(); //删除当前节点的所有子节点   

			//xn.Attributes.RemoveNamedItem("Count");  //删除元素指定的特性
			//xn.Attributes.RemoveAll();//删除当前节点的所有特性：
		}
		public static void XmlRead(string filePath, string section, string key, string def)
		{
			XmlReaderSettings settings = new XmlReaderSettings();//设置读取XML时的属性。
			settings.IgnoreComments = true;//XML忽略注释。
			XmlReader xmlReader = XmlReader.Create(filePath, settings);//实例化一个XmlReader对象，解析XML文件
			XmlDocument xml = new XmlDocument();//创建一个XML文档
			xml.Load(xmlReader);//从指定的 XmlReader 加载 XML 文档。
			XmlNode root = xml.SelectSingleNode("setup");//读取根元素下的子元素集合
			XmlNode node = root.ChildNodes[0];//取仅有的一个元素
			XmlElement element = (XmlElement)node;//为了可以使用属性存储信息，我们把XmlNode转化为XmlElement。
		}
		
		/// <summary>
		/// 设置XML配置文件的值
		/// </summary>
		/// <param name="filePath"></param>
		/// <param name="section"></param>
		/// <param name="key"></param>
		/// <param name="val"></param>
		public static void SetValue(string filePath, string section, string key, string val)
		{
			XmlDocument xml = new XmlDocument();
			XmlElement root, eSec, eKey;

			//首先判断文件是否存在，如果存在则追加否则在创建一个
			if (File.Exists(filePath))
			{
				xml.Load(filePath);
				root = xml.DocumentElement;
				if (root == null)
				{
					root = xml.CreateElement("setup");
					xml.AppendChild(root);
				}
			}
			else
			{
				xml.AppendChild(xml.CreateXmlDeclaration("1.0", "utf-8", null));
				root = xml.CreateElement("setup");
				xml.AppendChild(root);
			}

			eSec = root[section];
			if (eSec == null)
			{//没有节点则添加子节点
				eSec = xml.CreateElement(section);
				root.AppendChild(eSec);
			}
			eKey = eSec[key];
			if (eKey == null)
			{
				eKey = xml.CreateElement(key);
				eSec.AppendChild(eKey);
			}

			eKey.InnerText = val;

			xml.Save(filePath);
		}
		/// <summary>
		/// 获取XML配置文件的值
		/// </summary>
		/// <param name="filePath"></param>
		/// <param name="section"></param>
		/// <param name="key"></param>
		/// <param name="def"></param>
		/// <returns></returns>
		public static string GetValue(string filePath, string section, string key, string def)
		{
			if (!File.Exists(filePath)) return def;

			string retValue = string.Empty;
			XmlDocument xml = new XmlDocument();
			xml.Load(filePath);
			XmlElement root = xml.DocumentElement;
			if (root == null)
			{
				return def;
			}

			XmlElement eSec = root[section];
			if (eSec == null)
			{
				return def;
			}
			XmlElement eKey = eSec[key];
			if (eKey == null)
			{
				return def;
			}
			retValue = eKey.InnerText;
			if (retValue == null)
			{
				return def;
			}

			return retValue;
		}
	}

	/// <summary>
	/// 配置文件XML操作
	/// </summary>
	class ConfigXml
	{
		private static string filePath = @".\Config.xml";

		/// <summary>
		/// 设置XML配置文件的值
		/// </summary>
		/// <param name="section"></param>
		/// <param name="key"></param>
		/// <param name="def"></param>
		/// <returns></returns>
		public static void SetValue(string section, string key, string val)
		{
			Gbf_Xml.SetValue(filePath, section, key, val);
		}
		/// <summary>
		/// 获取XML配置文件的值
		/// </summary>
		/// <param name="section"></param>
		/// <param name="key"></param>
		/// <param name="def"></param>
		/// <returns></returns>
		public static string GetValue(string section, string key, string def)
		{
			return Gbf_Xml.GetValue(filePath, section, key, def);
		}

		//========================================================================================
		public static void Test()
		{
			string msg;
			//string filePath = @".\Config.xml";
			//XmlWrite(filePath, "Test", "key", "111");
			//XmlCreate("Config2.xml");
			//XmlRead(filePath, );
			SetValue("Test", "key", "111");
			msg = GetValue("Test", "key", "999");
		}
	}
}
