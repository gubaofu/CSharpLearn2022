using CSharpLearn.Gbf_Lib.Log;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;

namespace CSharpLearn.Gbf_Lib
{
    // 来源：https://blog.csdn.net/ylq1045/article/details/131572834
    /*
版权声明：本文为CSDN博主「斯内科」的原创文章，遵循CC 4.0 BY - SA版权协议，转载请附上原文出处链接及本声明。
原文链接：https://blog.csdn.net/ylq1045/article/details/131572834
     */
    /// <summary>
    /// 多语言切换辅助类：
    /// 思路：使用不同的xml配置文件来映射不同的语言，窗体加载时从默认语言DefaultLanguage.xml中读取配置
    /// 中文语言 对应Chinese.xml
    /// 英文语言 对应English.xml
    /// 比如一个Button控件 btnLogin,因控件的变量名是绝对唯一的
    /// 我们可以通过键值对字典来进行处理，键名都是控件的变量名称，值为控件的文本内容
    /// 中文语言在Chinese.xml 设置Name="btnLogin" Text="登录"
    /// 英文语言在English.xml 设置Name="btnLogin" Text="Login"
    /// </summary>
   public class Gbf_MultiLanguage
    {
        #region Type
        public enum LanguageEnum
        {
            Chinese = 0,
            ChineseTraditional,
            English,
            French,
            Hindi,
            Portuguese,
            Russian,
            Spanish,
            LanguageNum
        }
        #endregion

        #region Field
        private static string m_filePathSet = @".\Language\Setting.ini";
        private static bool m_bLoaded = false; // 是否已经加载语言设置
        private static Dictionary<LanguageEnum, string> m_filePathDic = new Dictionary<LanguageEnum, string>() {
            {LanguageEnum.Chinese, @".\Language\Chinese.ini" },
            { LanguageEnum.English, @".\Language\English.ini"} };
        private static LanguageEnum m_languageCur = LanguageEnum.English;
        #endregion

        // 使用Lazy<T>实现延迟初始化
        private static readonly Lazy<Gbf_MultiLanguage> lazyInstance = new Lazy<Gbf_MultiLanguage>(() => new Gbf_MultiLanguage());
        public static Gbf_MultiLanguage Instance => lazyInstance.Value;

        private Gbf_MultiLanguage()
        {
            LoadLanguage();
        }

        private void LoadLanguage()
        {
            string directory = Directory.GetCurrentDirectory() + "\\Language";
            if (Directory.Exists(directory) == false)
            {
                Directory.CreateDirectory(directory);
            }

            string str = Gbf_Ini.GetValueOrSet("Set", "Language", LanguageEnum.Chinese.ToString(), m_filePathSet);
            try
            {
                object obj = Enum.Parse(typeof(LanguageEnum), str);
                if (obj != null)
                {
                    m_languageCur = (LanguageEnum)obj;
                }
                else
                {
                    m_languageCur = LanguageEnum.Chinese;
                }
            }
            catch (Exception)
            {
                m_languageCur = LanguageEnum.Chinese;
            }

            ResetCultureInfo(m_languageCur);
        }

        private void ResetCultureInfo(LanguageEnum language)
        {
            System.Globalization.CultureInfo culture = null;

            try
            {
                switch (language)
                {
                    case LanguageEnum.Chinese:
                        culture = new System.Globalization.CultureInfo("zh-CN");
                        break;
                    case LanguageEnum.English:
                        culture = new System.Globalization.CultureInfo("en-US");
                        break;
                    case LanguageEnum.ChineseTraditional:
                        culture = new System.Globalization.CultureInfo("zh-TW");
                        break;
                    case LanguageEnum.French:
                        culture = new System.Globalization.CultureInfo("fr-FR");
                        break;
                    case LanguageEnum.Hindi:
                        culture = new System.Globalization.CultureInfo("hi-IN");
                        break;
                    case LanguageEnum.Portuguese:
                        culture = new System.Globalization.CultureInfo("pt-PT");
                        break;
                    case LanguageEnum.Russian:
                        culture = new System.Globalization.CultureInfo("ru-RU");
                        break;
                    case LanguageEnum.Spanish:
                        culture = new System.Globalization.CultureInfo("es-ES");
                        break;
                    default:
                        break;
                }

            }
            catch (Exception ex)
            {
                Gbf_Log.WriteLogRun($"ResetCultureInfo, {ex}");
            }

            if (culture != null)
            {
                System.Threading.Thread.CurrentThread.CurrentUICulture = culture;
            }
        }

        /// <summary>
        /// 获取默认语言，从 Language\DefaultLanguage.xml 配置文件中读取
        /// </summary>
        /// <returns></returns>
        public static string GetDefaultLanguage()
        {
            string defaultLanguage = "English";
            XmlReader reader = new XmlTextReader($"{AppDomain.CurrentDomain.BaseDirectory}Language\\DefaultLanguage.xml");
            XmlDocument doc = new XmlDocument();
            doc.Load(reader);
            XmlNode root = doc.DocumentElement;
            //默认语言节点  
            XmlNode node = root.SelectSingleNode("DefaultLanguage");
            if (node != null)
            {
                defaultLanguage = node.InnerText;
            }
            reader.Close();
            reader.Dispose();
            return defaultLanguage;
        }

        /// <summary>
        /// 设置默认语言
        /// </summary>
        /// <param name="defaultLanguage"></param>
        public static void SetDefaultLanguage(string defaultLanguage)
        {
            DataSet ds = new DataSet();
            ds.ReadXml($"{AppDomain.CurrentDomain.BaseDirectory}Language\\DefaultLanguage.xml");
            DataTable dt = ds.Tables["Root"];
            dt.Rows[0]["DefaultLanguage"] = defaultLanguage;
            ds.AcceptChanges();
            ds.WriteXml($"{AppDomain.CurrentDomain.BaseDirectory}Language\\DefaultLanguage.xml");
        }

        /// <summary>
        /// 读取默认语言配置，将【key=控件名称，value=语言描述】添加到字典集合中
        /// </summary>
        /// <param name="formName"></param>
        /// <param name="language"></param>
        /// <returns></returns>
        public static Dictionary<string, string> ReadXMLText(Form form, string language)
        {
            string formName = form.GetType().ToString();
            try
            {
                Dictionary<string, string> dict = new Dictionary<string, string>();
                //判断是否存在该语言的配置文件
                if (!System.IO.File.Exists($"{AppDomain.CurrentDomain.BaseDirectory}Language\\{language}.xml"))
                {
                    return dict;
                }
                XmlReader reader = new XmlTextReader($"{AppDomain.CurrentDomain.BaseDirectory}Language\\{language}.xml");

                XmlDocument doc = new XmlDocument();
                doc.Load(reader);
                XmlNode root = doc.DocumentElement;
                //获取XML文件中对应该窗口的内容  
                XmlNode nodeFind = root.SelectSingleNode($"Form/FormName[@Name='{formName}']");
                if (nodeFind == null)
                {
                    //如果没有配置该窗体的语言描述，就返回空
                    return dict;
                }
                //添加窗体到字典中
                dict.Add(formName, nodeFind.SelectSingleNode("@Text").InnerText);
                XmlNodeList nodeList = nodeFind.ParentNode.SelectNodes("Controls/Control");
                foreach (XmlNode node in nodeList)
                {
                    //修改内容为控件的Text值  
                    XmlNode node1 = node.SelectSingleNode("@Name");
                    XmlNode node2 = node.SelectSingleNode("@Text");
                    if (node1 != null)
                    {
                        dict.Add(node1.InnerText, node2.InnerText);
                    }
                }
                reader.Close();
                reader.Dispose();
                return dict;
            }
            catch
            {
                return null;
            }
        }


        /// <summary>
        /// 设置窗体以及该窗体的所有控件的文本内容
        /// </summary>
        /// <param name="form">窗体</param>
        /// <param name="dict">键值对字典，键为控件名称，值为控件文本</param>
        public static void SetTextContentForAllControls(Form form, Dictionary<string, string> dict)
        {
            //================

            for (int i = 0; i < form.Controls.Count; i++)
            {
                var ct = form.Controls[i];
                string name = ct.Name;
                string text = ct.Text;
            }
            SaveControlsToXML(form, @".\test.xml");

            // ====================
            string formName = form.GetType().FullName;
            if (dict.ContainsKey(formName))
            {
                //设置窗体的文本内容
                form.Text = dict[formName];
            }
            //设置所有控件的文本内容:只考虑已配置的控件 并且 在字典中存在的控件名称
            for (int i = 0; i < dict.Count; i++)
            {
                KeyValuePair<string, string> keyValuePair = dict.ElementAt(i);
                Control[] controls = form.Controls.Find(keyValuePair.Key, true);
                if (controls != null && controls.Length > 0)
                {
                    controls[0].Text = keyValuePair.Value;
                }
            }
        }

        public static void SetTextForForm(Form form)
        {
            string filePath = m_filePathDic[m_languageCur];
            string section = form.Name;

            SetTextForControl(form, section);
        }

        public static void SetTextForControl(Control ctrl, string section)
        {
            string key;
            string txt;
            double fValue;

            for (int i = 0; i < ctrl.Controls.Count; i++)
            {
                if (ctrl.Controls[i] is ComboBox)
                {// 不处理
                    continue;
                }

                key = ctrl.Controls[i].Name;
                txt = ctrl.Controls[i].Text;
                if (!string.IsNullOrEmpty(key) && !string.IsNullOrEmpty(txt) && !double.TryParse(txt, out fValue))
                {
                    ctrl.Controls[i].Text = Gbf_Ini.GetValueOrSet(section, key, txt, LanguageFilePath);
                }
                SetTextForControl(ctrl.Controls[i], section);
            }
        }

        public static string GetText(string txtOrg)
        {
            string section = "String";
            //string key = section + txtOrg.GetHashCode().ToString();
            string key = txtOrg;
            string txtNew = Gbf_Ini.GetValueOrSet(section, key, txtOrg, LanguageFilePath);
            return txtNew;
        }

        /// <summary>
        /// 设置窗体以及该窗体的所有控件的文本内容
        /// </summary>
        /// <param name="form">窗体</param>
        /// <param name="language">语言标识：中文Chinese，英文English</param>
        public static void SetTextContentForAllControls(Form form, string language)
        {
            Dictionary<string, string> dict = ReadXMLText(form, language);
            SetTextContentForAllControls(form, dict);
        }

        public static void SaveControlsToXML(Form form, string fileName)
        {
            // 创建 XML 文档对象并添加根元素和命名空间
            XmlDocument xmlDoc = new XmlDocument();
            XmlElement root = xmlDoc.CreateElement("English");
            xmlDoc.AppendChild(root);

            // 添加 Form 元素及其 Name 子元素和 Controls 子元素
            XmlElement formElem = xmlDoc.CreateElement("Form");
            root.AppendChild(formElem);
            XmlElement formNameElem = xmlDoc.CreateElement("Name");
            formNameElem.InnerText = form.Name;
            formElem.AppendChild(formNameElem);
            XmlElement controlsElem = xmlDoc.CreateElement("Controls");
            formElem.AppendChild(controlsElem);

            // 遍历所有控件并将 Name 和 Text 存储到 XML 文件中
            FieldInfo[] fieldInfos = form.GetType().GetFields(BindingFlags.NonPublic | BindingFlags.Instance);
            for (int i = 0; i < fieldInfos.Length; i++)
            {
                // 如果该字段是一个 Control 对象，则将其 Name 和 Text 存储到 XML 文件中
                if (fieldInfos[i].FieldType.IsSubclassOf(typeof(Control)))
                {
                    Control control = (Control)fieldInfos[i].GetValue(form);
                    // 判断 Text 属性是否为空，如果为空就不保存到 XML 文件中
                    if (!string.IsNullOrEmpty(control.Text))
                    {
                        XmlElement controlElem = xmlDoc.CreateElement("Control");
                        controlsElem.AppendChild(controlElem);
                        controlElem.SetAttribute("name", control.Name);
                        controlElem.InnerText = control.Text;
                    }
                }
            }

            // 保存 XML 文件
            xmlDoc.Save(fileName);
        }

        public static void SetLanguage(LanguageEnum language)
        {
            m_languageCur = language;
            string dirPath = Application.StartupPath + @"\Language";
            if (!Directory.Exists(dirPath))
            {
                Directory.CreateDirectory(dirPath);
            }
        }

        public static string LanguageFilePath { get => m_filePathDic[m_languageCur]; }
    }
}
