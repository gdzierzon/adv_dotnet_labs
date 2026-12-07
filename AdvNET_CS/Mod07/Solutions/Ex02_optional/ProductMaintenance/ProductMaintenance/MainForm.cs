using System;
using System.Linq;
using System.Windows.Forms;
using ProductMaintenance.Models;

namespace ProductMaintenance
{
    public partial class MainForm : Form
    {
        // .NET Framework version: private NorthwindDataSet myDataSet = new NorthwindDataSet();
        // .NET 10 version: an EF Core DbContext plays the role of the typed DataSet.
        // It lives as long as the form so it can track the edits made in the grid.
        private readonly NorthwindContext db = new NorthwindContext();

        public MainForm()
        {
            InitializeComponent();
            FormClosed += (s, e) => db.Dispose();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            // replaces the two TableAdapter.Fill calls
            cboSuppliers.DataSource = db.Suppliers.OrderBy(s => s.CompanyName).ToList();
            cboSuppliers.DisplayMember = "CompanyName";
            cboSuppliers.ValueMember = "SupplierId";
        }

        private void btnShow_Click(object sender, EventArgs e)
        {
            // replaces the DataView + RowFilter: the filter now runs in SQL Server
            int supplierID = (int)cboSuppliers.SelectedValue!;
            grdProducts.DataSource = db.Products
                                       .Where(p => p.SupplierId == supplierID)
                                       .OrderBy(p => p.ProductName)
                                       .ToList();

            // navigation property - not useful as a grid column
            grdProducts.Columns["Supplier"]!.Visible = false;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            // replaces ProductsTableAdapter.Update(myDataSet.Products)
            int rows = db.SaveChanges();
            MessageBox.Show($"{rows} row(s) saved.", "Save Changes");
        }
    }
}
