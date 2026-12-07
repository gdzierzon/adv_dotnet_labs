using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using Microsoft.Data.SqlClient;

namespace XMLBuilder
{
    class Program
    {
        static void Main(string[] args)
        {
            DataSet ds = new DataSet();

            SqlConnection cn = new SqlConnection(@"Data Source=.;Initial Catalog=Northwind;Integrated Security=SSPI;TrustServerCertificate=True");
            SqlDataAdapter da = new SqlDataAdapter("SELECT ProductID, ProductName, UnitPrice, CategoryID FROM Products;", cn);
            da.Fill(ds, "Products");

            da = new SqlDataAdapter("SELECT CategoryID, CategoryName FROM Categories;", cn);
            da.Fill(ds, "Categories");

            ds.Tables["Products"]!.WriteXml("Products.xml", XmlWriteMode.IgnoreSchema);
            ds.Tables["Categories"]!.WriteXml("Categories.xml", XmlWriteMode.IgnoreSchema);
        }
    }
}
