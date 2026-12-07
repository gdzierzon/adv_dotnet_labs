using System;
using System.Linq;
using System.Windows.Forms;
using ProductMaintenance.Models;

namespace ProductMaintenance
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void btnShowProductsAndSuppliers_Click(object sender, EventArgs e)
        {
            decimal maxPrice = 0;
            if (!decimal.TryParse(txtMaxPrice.Text, out maxPrice))
            {
                MessageBox.Show("Please enter max price", "Error");
                return;
            }

            // .NET Framework version: create the typed DataSet and Fill the
            // Products and Suppliers tables (every row is loaded into memory).
            // .NET 10 version: create a short-lived EF Core context instead.
            using var db = new NorthwindContext();

            // The LINQ query is unchanged except for its data source. EF Core
            // translates it to a single SQL statement (JOIN + WHERE + ORDER BY).
            var query = from p in db.Products
                        join s in db.Suppliers
                            on p.SupplierId equals s.SupplierId
                        where p.UnitPrice <= maxPrice
                        orderby p.ProductName ascending
                        select new
                        {
                            ProductName = p.ProductName,
                            UnitPrice = p.UnitPrice,
                            CompanyName = s.CompanyName
                        };

            // Alternative without a join, using the navigation property:
            //   select new { p.ProductName, p.UnitPrice, p.Supplier!.CompanyName }

            grdProducts.DataSource = query.ToList();
        }
    }
}
