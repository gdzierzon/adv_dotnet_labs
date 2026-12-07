using System;
using System.Linq;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;
using SalesTool.Models;

namespace SalesTool
{
    // One row returned by the SalesByCategory stored procedure.
    // (LINQ to SQL generated this class for you as SalesByCategoryResult.)
    public class SalesByCategoryResult
    {
        public string ProductName { get; set; } = "";
        public decimal? TotalPurchase { get; set; }
    }

    public partial class SalesReport : Form
    {
        // .NET Framework version: CategoriesDataContext db = new CategoriesDataContext();
        NorthwindContext db = new NorthwindContext();

        public SalesReport()
        {
            InitializeComponent();
            FormClosed += (s, e) => db.Dispose();
        }

        private void SalesReport_Load(object sender, EventArgs e)
        {
            cboYear.SelectedIndex = 2;

            // unchanged from the LINQ to SQL version
            var query = from c in db.Categories
                        select c.CategoryName;
            foreach (var cat in query)
            {
                lstCategories.Items.Add(cat);
            }
        }

        private void btnRunQuery_Click(object sender, EventArgs e)
        {
            if (lstCategories.SelectedIndex < 0 || cboYear.SelectedIndex < 0) return;

            string category = lstCategories.SelectedItem!.ToString()!;
            string year = cboYear.SelectedItem!.ToString()!;

            // .NET Framework version: db.SalesByCategory(category, year)
            // .NET 10 version: EF Core has no generated stored-procedure methods;
            // SqlQuery<T> maps the result columns to SalesByCategoryResult.
            // The {values} become SQL parameters, so this is not SQL injection.
            var results = db.Database
                            .SqlQuery<SalesByCategoryResult>($"EXEC SalesByCategory {category}, {year}")
                            .ToList();
            dataGridView1.DataSource = results;
        }
    }
}
