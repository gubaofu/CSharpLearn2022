using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharpLearn.LearnLinq
{
    public class GbfLinqComplexObjects
    {
        private class Customer
        {
            public string ID { get; set; }
            public string City { get; set; }
            public string Country { get; set; }
            public string Region { get; set; }
            public decimal Sales { get; set; }

            public override string ToString()
            {
                return "ID: " + ID + " City: " + City + " Country: " + Country + " Region: " + Region + " Sales: " + Sales;
            }
        }

        private class Order
        {
            public string ID { get; set; }
            public decimal Amount { get; set; }
        }

        private List<Customer> GetCustomers()
        {
            // ID 编号，City 城市，Country 国家，Region 地区，Sales 销售数量
            List<Customer> customers = new List<Customer> {
              new Customer { ID="A", City="New York", Country="USA", Region="North America", Sales=9999},
              new Customer { ID="B", City="Mumbai", Country="India", Region="Asia", Sales=8888},
              new Customer { ID="C", City="Karachi", Country="Pakistan", Region="Asia", Sales=7777},
              new Customer { ID="D", City="Delhi", Country="India", Region="Asia", Sales=6666},
              new Customer { ID="E", City="São Paulo", Country="Brazil", Region="South America", Sales=5555 },
              new Customer { ID="F", City="Moscow", Country="Russia", Region="Europe", Sales=4444 },
              new Customer { ID="G", City="Seoul", Country="Korea", Region="Asia", Sales=3333 },
              new Customer { ID="H", City="Istanbul", Country="Turkey", Region="Asia", Sales=2222 },
              new Customer { ID="I", City="Shanghai", Country="China", Region="Asia", Sales=1111 },
              new Customer { ID="J", City="Lagos", Country="Nigeria", Region="Africa", Sales=1000 },
              new Customer { ID="K", City="Mexico City", Country="Mexico", Region="North America", Sales=2000 },
              new Customer { ID="L", City="Jakarta", Country="Indonesia", Region="Asia", Sales=3000 },
              new Customer { ID="M", City="Tokyo", Country="Japan", Region="Asia", Sales=4000 },
              new Customer { ID="N", City="Los Angeles", Country="USA", Region="North America", Sales=5000 },
              new Customer { ID="O", City="Cairo", Country="Egypt", Region="Africa", Sales=6000 },
              new Customer { ID="P", City="Tehran", Country="Iran", Region="Asia", Sales=7000 },
              new Customer { ID="Q", City="London", Country="UK", Region="Europe", Sales=8000 },
              new Customer { ID="R", City="Beijing", Country="China", Region="Asia", Sales=9000 },
              new Customer { ID="S", City="Bogotá", Country="Colombia", Region="South America", Sales=1001 },
              new Customer { ID="T", City="Lima", Country="Peru", Region="South America", Sales=2002 }
           };
            return customers;
        }

        private List<Order> GetOrders()
        {
            // ID 编号，Amount 数量
            List<Order> orders = new List<Order> {
              new Order { ID="P", Amount=100 },
              new Order { ID="Q", Amount=200 },
              new Order { ID="R", Amount=300 },
              new Order { ID="S", Amount=400 },
              new Order { ID="T", Amount=500 },
              new Order { ID="U", Amount=600 },
              new Order { ID="V", Amount=700 },
              new Order { ID="W", Amount=800 },
              new Order { ID="X", Amount=900 },
              new Order { ID="Y", Amount=1000 },
              new Order { ID="Z", Amount=1100 }
            };
            return orders;
        }

        public void LinqComplexObjects()
        {
            List<Customer> customers = GetCustomers();

            var queryResults =
                from c in customers
                where c.Region == "Asia" // 查询条件
                select c
               ;

            Console.WriteLine("Customers in Asia:");
            foreach (Customer c in queryResults)
            {
                Console.WriteLine(c);
            }
        }

        // 投影，从查询结果中创建一个新对象；
        public void LinqQueryProjection()
        {
            List<Customer> customers = GetCustomers();

            var queryResults1 =
                from c in customers
                where c.Region == "North America"
                select c.City
               ;

            Console.WriteLine("Customers in Asia, select c.City:");
            foreach (var item in queryResults1)
            {
                Console.WriteLine(item);
            }

            var queryResults2 =
                from c in customers
                where c.Region == "North America"
                select c.City
               ;

            Console.WriteLine("Customers in Asia, select c.City:");
            foreach (var item in queryResults2)
            {
                Console.WriteLine(item);
            }

            var queryResults3 =
                from c in customers
                where c.Region == "North America"
                select new { c.City, c.Country, c.Sales }
               ;

            Console.WriteLine("Customers in Asia, select new { c.City, c.Country, c.Sales }:");
            foreach (var item in queryResults3)
            {
                Console.WriteLine(item);
            }
        }

        // 投影，方法语法
        public void LinqQueryProjectionFun()
        {
            List<Customer> customers = GetCustomers();

            var queryResults = customers.Where(c => c.Region == "North America").Select(c => new { c.City, c.Country, c.Sales });

            Console.WriteLine(" Method syntax, Customers in Asia, select new { c.City, c.Country, c.Sales }:");
            foreach (var item in queryResults)
            {
                Console.WriteLine(item);
            }
        }

        public void LinqSelectDistinct()
        {
            List<Customer> customers = GetCustomers();

            //method syntax
            var queryResults = customers.Select(c => c.Region).Distinct();

            Console.WriteLine("Select Distinct, Region:");
            foreach (var item in queryResults)
            {
                Console.WriteLine(item);
            }

            //query syntax:
            var queryResults2 = (from c in customers select c.Region).Distinct();

            Console.WriteLine("Select Distinct, Region:");
            foreach (var item in queryResults2)
            {
                Console.WriteLine(item);
            }
        }

        // 条件判断 any、all
        public void LinqAnyAll()
        {
            List<Customer> customers = GetCustomers();

            Console.WriteLine("Any:");
            bool anyUSA = customers.Any(c => c.Country == "USA"); // 是否存在
            if (anyUSA)
            {
                Console.WriteLine("Some customers are in the USA");
            }
            else
            {
                Console.WriteLine("No customers are in the USA");
            }

            Console.WriteLine("All:");
            bool allAsia = customers.All(c => c.Region == "Asia"); // 是否全部
            if (allAsia)
            {
                Console.WriteLine("All customers are in Asia");
            }
            else
            {
                Console.WriteLine("Not all customers are in Asia");
            }

        }

        public void LinqMultiLevelOrder()
        {
            List<Customer> customers = GetCustomers();

            var queryResults =
               from c in customers
               orderby c.Region, c.Country descending, c.City
               select new { c.ID, c.Region, c.Country, c.City }
              ;

            Console.WriteLine("MultiLevelOrder:");
            foreach (var item in queryResults)
            {
                Console.WriteLine(item);
            }

            //method syntax:
            var queryResults2 = customers.OrderBy(c => c.Region).ThenBy(c => c.Country).ThenBy(c => c.City).Select(c => new { c.ID, c.Region, c.Country, c.City });

            Console.WriteLine("MultiLevelOrder, method syntax:");
            foreach (var item in queryResults2)
            {
                Console.WriteLine(item);
            }
        }

        // 组合查询
        public void LinqGroupBy()
        {
            List<Customer> customers = GetCustomers();

            var queryResults =
             from c in customers
             group c by c.Region into cg // 分组, cg为新建的分组对象
             select new { TotalSales = cg.Sum(c => c.Sales), Region = cg.Key }
            ;

            // 排序
            var orderedResults =
                from cg in queryResults
                orderby cg.TotalSales descending
                select cg
             ;


            Console.WriteLine("Total\t: By\nSales\t: Region\n-----\t  ------");
            foreach (var item in orderedResults)
            {
                Console.WriteLine(item.TotalSales + "\t: " + item.Region);
            }
        }

        public void LinqTakeAndSkip()
        {
            List<Customer> customers = GetCustomers();

            //query syntax
            var queryResults =
                from c in customers
                orderby c.Sales descending
                select new { c.ID, c.City, c.Country, c.Sales }
               ;

            Console.WriteLine("Top Five Customers by Sales");
            foreach (var item in queryResults.Take(5))
            {
                Console.WriteLine(item);
            }

            Console.WriteLine("Customers Not In Top Five");
            foreach (var item in queryResults.Skip(5))
            {
                Console.WriteLine(item);
            }

            //method syntax:
            var queryResults2 = customers.OrderByDescending(c => c.Sales).Select(c => new { c.ID, c.City, c.Country, c.Sales }).Take(5);

            Console.WriteLine("Top Five Customers by Sales, method syntax");
            foreach (var item in queryResults2)
            {
                Console.WriteLine(item);
            }
        }

        public void LinqFirst()
        {
            List<Customer> customers = GetCustomers();

            var queryResults =
              from c in customers
              select new { c.City, c.Country, c.Region }
             ;

            Console.WriteLine("A customer in Africa");
            Console.WriteLine(queryResults.First(c => c.Region == "Africa"));

            Console.WriteLine("A customer in Antartica");
            Console.WriteLine(queryResults.FirstOrDefault(c => c.Region == "Antartica"));
        }

        // 集运算符，交集Intersect、差集Except、并集Union
        public void LinqSetOperators()
        {
            List<Customer> customers = GetCustomers();
            List<Order> orders = GetOrders();

            var customerIDs =
               from c in customers
               select c.ID
               ;
            var orderIDs =
               from o in orders
               select o.ID
               ;

            // 交集 Intersect
            var customersWithOrders = customerIDs.Intersect(orderIDs);
            Console.WriteLine("Customers with Orders:");
            foreach (var item in customersWithOrders)
            {
                Console.Write("{0} ", item);
            }
            Console.WriteLine();

            // 差集 Except
            Console.WriteLine("Orders with no customers:");
            var ordersNoCustomers = orderIDs.Except(customerIDs);
            foreach (var item in ordersNoCustomers)
            {
                Console.Write("{0} ", item);
            }
            Console.WriteLine();

            // 并集 Union
            Console.WriteLine("All Customer and Order IDs:");
            var allCustomerOrderIDs = orderIDs.Union(customerIDs);
            foreach (var item in allCustomerOrderIDs)
            {
                Console.Write("{0} ", item);
            }
            Console.WriteLine();
        }

        // 联接 Join，创建一个集合，包含两个集合中都存在的元素
        public void LinqJoin()
        {
            List<Customer> customers = GetCustomers();
            List<Order> orders = GetOrders();

            var queryResults =
               from c in customers
               join o in orders on c.ID equals o.ID
               select new { c.ID, c.City, SalesBefore = c.Sales, NewOrder = o.Amount, SalesAfter = c.Sales + o.Amount };

            foreach (var item in queryResults)
            {
                Console.WriteLine(item);
            }

        }
    }
}
