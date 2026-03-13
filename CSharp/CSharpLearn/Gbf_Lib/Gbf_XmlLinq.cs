using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace CSharpLearn.Gbf_Lib
{
    public class Gbf_XmlLinq
    {
        public static void Test()
        {
            Gbf_XmlLinq obj = new Gbf_XmlLinq();

            obj.CreateXml();
        }

        public XDocument CreateXml()
        {
            XDocument xdoc = new XDocument(
                new XElement("customers",  // 根节点
                    new XElement("customer", // 子节点1
                        new XAttribute("ID", "A"), // 属性1
                        new XAttribute("City", "New York"),
                        new XAttribute("Region", "North America"),
                        new XElement("order",
                            new XAttribute("Item", "Widget"),
                            new XAttribute("Price", 100)
                        ),
                        new XElement("order",
                            new XAttribute("Item", "Tire"),
                            new XAttribute("Price", 200)
                        )
                    ),
                    new XElement("customer", // 子节点2
                        new XAttribute("ID", "B"),
                        new XAttribute("City", "Mumbai"),
                        new XAttribute("Region", "Asia"),
                        new XElement("order",
                             new XAttribute("Item", "Oven"),
                             new XAttribute("Price", 501)
                        )
                    )
                )
            );
            Console.WriteLine(xdoc);

            return xdoc;
        }

        public void CreateXml2()
        {
            XDocument xdoc = new XDocument(
                new XElement("customers",  // 根节点
                    new XElement("customer", // 子节点1
                        "AAAAAA", // 文本值
                        new XAttribute("City", "New York"),
                        new XAttribute("Region", "North America")
                    ),
                    new XElement("customer", // 子节点2
                        "BBBBBB",
                        new XAttribute("City", "Mumbai"),
                        new XAttribute("Region", "Asia")
                    )
                )
            );
            Console.WriteLine(xdoc);
        }

        public void XmlSaveAndLoad()
        {
            string xmlFileName = @"xml\example.xml";

            XDocument xdoc = CreateXml();
            xdoc.Save(xmlFileName);

            XDocument xdoc2 = XDocument.Load(xmlFileName);

            Console.WriteLine("Contents of xdoc:");
            Console.WriteLine(xdoc2);
        }

        public void XmlParseString()
        {
            string xml = @"
                        <root>
                            <name>Mike</name>
                            <age>25</age>
                        </root>
                        ";
            XDocument xdoc = XDocument.Parse(xml);
        }

        // Xml 片段；
        // XElement 也能实现 XDocument 的部分功能；
        public void XElement_Test()
        {
            XElement xcust = new XElement("customers",
               new XElement("customer",
                    new XAttribute("ID", "A"),
                    new XAttribute("City", "New York"),
                    new XAttribute("Region", "North America"),
                    new XElement("order",
                        new XAttribute("Item", "Widget"),
                        new XAttribute("Price", 100)
                    ),
                    new XElement("order",
                        new XAttribute("Item", "Tire"),
                        new XAttribute("Price", 200)
                    )
               ),
               new XElement("customer",
                   new XAttribute("ID", "B"),
                   new XAttribute("City", "Mumbai"),
                   new XAttribute("Region", "Asia"),
                   new XElement("order",
                        new XAttribute("Item", "Oven"),
                        new XAttribute("Price", 501)
                   )
               )
           );

            string xmlFileName = @"xml\example.xml";
            xcust.Save(xmlFileName);

            XElement xcust2 = XElement.Load(xmlFileName);

            Console.WriteLine("Contents of xcust:");
            Console.WriteLine(xcust);
        }

        // 从数据库生成XML
        public void XMLfromDatabase()
        {
            //NORTHWNDEntities northWindEntities = new NORTHWNDEntities();

            //XElement northwindCustomerOrders =
            //   new XElement("customers",
            //    from c in northWindEntities.Customers.AsEnumerable()
            //    select new XElement("customer",
            //       new XAttribute("ID", c.CustomerID),
            //       new XAttribute("City", c.City),
            //       new XAttribute("Company", c.CompanyName),
            //         from o in c.Orders
            //         select new XElement("order",
            //            new XAttribute("orderID", o.OrderID),
            //            new XAttribute("orderDay",
            //                    o.OrderDate.Value.Day),
            //            new XAttribute("orderMonth",
            //                    o.OrderDate.Value.Month),
            //            new XAttribute("orderYear",
            //                    o.OrderDate.Value.Year),
            //            new XAttribute("orderTotal",
            //                o.Order_Details.Sum(od => od.Quantity * od.UnitPrice))
            //          ) //end order
            //     ) // end customer
            //); // end customers

            //string xmlFileName =
            //           @"C:\BegVCSharp\Chapter24\Xml\NorthwindCustomerOrders.xml";
            //northwindCustomerOrders.Save(xmlFileName);
        }

        // xml 查询
        public void QueryXML()
        {
            string xmlFileName = @"Xml\NorthwindCustomerOrders.xml";
            XDocument customers = XDocument.Load(xmlFileName);

            // customers.Elements() 返回集合，则可用 Linq 查询
            var queryResult = from c in customers.Elements()
                              select c.Name;
            foreach (var item in queryResult)
            {
                Console.WriteLine(item);
            }

            // descend 下降，descendant 子孙;
            // Descendants 获取所有子孙元素
            var queryResult2 = from c in customers.Descendants()
                              select c.Name;
            foreach (var item in queryResult2)
            {
                Console.WriteLine(item);
            }

            // Distinct 去除重复
            foreach (var item in queryResult2.Distinct())
            {
                Console.WriteLine(item);
            }

            // 指定名称查找
            var queryResult3 = from c in customers.Descendants("customer")
                               select c.Name;
            foreach (var item in queryResult2)
            {
                Console.WriteLine(item);
            }
        }
    }
}
