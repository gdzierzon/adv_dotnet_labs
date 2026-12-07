using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace NorthwindProducts
{
    public partial class ProductBrowser : Form
    {
        public ProductBrowser()
        {
            InitializeComponent();
        }

        private void btnRetrieve_Click(object sender, EventArgs e)
        {
            lstProducts.Items.Clear();

            SqlConnection cn = new SqlConnection(@"Data Source=.;Initial Catalog=Northwind;Integrated Security=SSPI;TrustServerCertificate=True");
            cn.Open();

            SqlCommand cmd = new SqlCommand("SELECT * FROM Products WHERE UnitPrice >= @minp AND UnitPrice <= @maxp;", cn);
            cmd.Parameters.AddWithValue("@minp", Convert.ToSingle(txtMin.Text));
            cmd.Parameters.AddWithValue("@maxp", Convert.ToSingle(txtMax.Text));
            
            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                string line =
                    string.Format("{0} -- {1:C}", dr["ProductName"].ToString(), Convert.ToSingle(dr["UnitPrice"]));
                lstProducts.Items.Add(line);
            }
            dr.Close();
            cn.Close();
        }
    }
}