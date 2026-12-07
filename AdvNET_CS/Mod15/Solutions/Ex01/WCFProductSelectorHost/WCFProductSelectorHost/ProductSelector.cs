using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;     // .NET Framework version: using System.Data.SqlClient;

namespace ProductSelectorHost
{
    class ProductSelector : IProductSelector
    {
        public List<ProductInfo> GetProductsThatMatchPrice(double min, double max)
        {
            List<ProductInfo> products = new List<ProductInfo>();

            using SqlConnection cn = new SqlConnection("Data Source=.;Initial Catalog=Northwind;Integrated Security=SSPI;TrustServerCertificate=True");
            SqlCommand cmd = new SqlCommand("SELECT ProductId, ProductName, UnitPrice FROM Products WHERE UnitPrice >= @minP AND UnitPrice <= @maxP;", cn);
            cmd.Parameters.AddWithValue("@minP", min);
            cmd.Parameters.AddWithValue("@maxP", max);

            cn.Open();
            using SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                products.Add(new ProductInfo
                {
                    ProductId = (int)dr["ProductId"],
                    ProductName = (string)dr["ProductName"],
                    UnitPrice = dr["UnitPrice"] as decimal?
                });
            }
            return products;
        }
    }
}
