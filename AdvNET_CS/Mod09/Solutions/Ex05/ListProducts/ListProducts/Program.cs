using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml.Linq;

namespace ListProducts
{
    class Program
    {
        static void Main(string[] args)
        {
            XDocument myDoc = XDocument.Load(@"C:\AdvNET_CS\DataFiles\Products.xml");
            var query = from p in myDoc.Descendants("Products")
                        where (decimal)p.Element("UnitPrice")! < 5.0m
                        select new
                        {
                            ProductName = p.Element("ProductName")!.Value,
                            UnitPrice = p.Element("UnitPrice")!.Value
                        };

            foreach (var product in query)
            {
                Console.WriteLine("{0}  -  {1:C}", product.ProductName, Convert.ToDecimal(product.UnitPrice));
            }


        }
    }
}
