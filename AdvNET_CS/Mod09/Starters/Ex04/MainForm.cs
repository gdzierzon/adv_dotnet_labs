using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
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
            
            //TODO:  Create an instance of your NorthwindContext
            //       (scaffolded with Scaffold-DbContext) in a
            //       using statement




            // TODO:  Create a LINQ query that joins db.Products and 
            //        db.Suppliers on SupplierId and keeps only those
            //        products whose UnitPrice is <= the value from
            //        the textbox (retrieved at the top of this 
            //        function and placed into the variable maxPrice).
            //        BONUS:  Order the results by ProductName




            // TODO:  Bind the query results to grdProducts



        }
    }
}
