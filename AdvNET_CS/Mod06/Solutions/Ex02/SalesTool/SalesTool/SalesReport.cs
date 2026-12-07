using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace SalesTool
{
    public partial class SalesReport : Form
    {

        string cs = @"Data Source=.;Initial Catalog=Northwind;Integrated Security=SSPI;TrustServerCertificate=True";
        SqlConnection cn = null!;   // created in the Load event handler

        public SalesReport()
        {
            InitializeComponent();
        }

        private void SalesReport_Load(object sender, EventArgs e)
        {
            cboYear.SelectedIndex = 2;

            cn = new SqlConnection(cs);
            cn.Open();
            SqlCommand cmd = new SqlCommand("Select CategoryName from Categories", cn);
            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                lstCategories.Items.Add(dr["CategoryName"]);
            }
            dr.Close();
            cn.Close();
        }


        private void btnRunQuery_Click(object sender, EventArgs e)
        {
            if (lstCategories.SelectedIndex < 0 || cboYear.SelectedIndex < 0) return;

            cn.Open();

            SqlCommand cmd = new SqlCommand("SalesByCategory", cn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@CategoryName", lstCategories.SelectedItem!.ToString());
            cmd.Parameters.AddWithValue("@OrdYear", cboYear.SelectedItem!.ToString());

            SqlDataReader dr = cmd.ExecuteReader();

            DataTable dt = new DataTable();
            dt.Load(dr);

            dataGridView1.DataSource = dt;

            cn.Close();
        }

        
    }
}
