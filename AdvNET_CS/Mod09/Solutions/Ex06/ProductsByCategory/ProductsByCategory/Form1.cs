using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Xml.Linq;

namespace ProductsByCategory
{
    public partial class Form1 : Form
    {
        XDocument catsDoc = null!;    // loaded in Form1_Load
        XDocument prodsDoc = null!;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            catsDoc = XDocument.Load(@"C:\AdvNET_CS\DataFiles\Categories.xml");
            prodsDoc = XDocument.Load(@"C:\AdvNET_CS\DataFiles\Products.xml");

            var query = from c in catsDoc.Descendants("Categories")
                        select c.Element("CategoryName")!.Value;

            lstCategories.DataSource = query.ToArray();
            lstCategories.SelectedIndex = 0;
        }

        private void lstCategories_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstCategories.SelectedItem==null)
            {
                return;
            }

            // Get the categoryName
            string catName = lstCategories.SelectedItem!.ToString()!;

            // Search for the matching category and retrieve its ID
            var query1 = from c in catsDoc.Descendants("Categories")
                         where (string?)c.Element("CategoryName") == catName
                         select (int)c.Element("CategoryID")!;

            // Since the query above returned only one value, use
            // First to extract it
            int catID = query1.First();

            // Search for the matching products using CategoryID
            // and retrieve their ProductNames
            var query2 = from p in prodsDoc.Descendants("Products")
                         where (int)p.Element("CategoryID")! == catID
                         select (string?)p.Element("ProductName");
            
            // Display the products in that query
            lstProducts.DataSource = query2.ToArray();
            lstProducts.SelectedIndex = -1;
        }
    }
}
