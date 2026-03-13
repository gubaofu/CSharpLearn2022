using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharpLearn.Model
{

    [Serializable] // 只有标记为 Serializable 的类才能被序列化
    public class Product
    {
        public long Id;
        public string Name;
        public double Price;

        [NonSerialized] // 该字段不会被序列化
        string Notes;

        public Product(long id, string name, double price, string notes)
        {
            Id = id;
            Name = name;
            Price = price;
            Notes = notes;
        }

        public override string ToString()
        {
            return string.Format("{0}: {1} (${2:F2}) {3}", Id, Name, Price, Notes);
        }

        public static List<Product> GetDataForTest()
        {
            // Create products.
            List<Product> products = new List<Product>();
            products.Add(new Product(1, "Spiky Pung", 1000.0, "Good stuff."));
            products.Add(new Product(2, "Gloop Galloop Soup", 25.0, "Tasty."));
            products.Add(new Product(4, "Hat Sauce", 12.0, "One for the kids."));

            return  products;
        }
    }
}
