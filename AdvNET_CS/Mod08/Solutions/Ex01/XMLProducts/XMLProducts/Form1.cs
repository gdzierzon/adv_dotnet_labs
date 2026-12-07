using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Xml.XPath;

namespace XMLProducts
{
    public partial class Form1 : Form
    {
        XPathDocument categoriesDoc = null!;   // loaded in Form1_Load
        XPathDocument productsDoc = null!;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // TODO: Load the documents
            categoriesDoc = new XPathDocument(@"c:\AdvNET_CS\DataFiles\Categories.xml");
            productsDoc = new XPathDocument(@"c:\AdvNET_CS\DataFiles\Products.xml");

            // TODO: Create an XPathNavigator for categoriesDoc
            XPathNavigator nav = categoriesDoc.CreateNavigator();

            // TODO:  Use the XPathNavigator's Select method to retrieve 
            //        all CategoryName elements
            XPathNodeIterator it = nav.Select("//CategoryName");

            // TODO:  Move the iterator over the selected CategoryNames
            //        and place them in cboCategories
            while (it.MoveNext())
            {
                cboCategories.Items.Add(it.Current!.Value);
            }
        }

        private void cboCategories_SelectedIndexChanged(object sender, EventArgs e)
        {
            lstProducts.Items.Clear();

            if (cboCategories.SelectedIndex >= 0)
            {
                string text = cboCategories.Text;

                // TODO: Create an XPathNavigator for categoriesDoc
                XPathNavigator catNav = categoriesDoc.CreateNavigator();

                // TODO:  Build an XPATH query that retrieves a CategoryID node
                //        that has a sibling CategoryName node whose value is
                //        the one selected in cboCategories
                string query = string.Format("//CategoryID[../CategoryName='{0}']", text);
                
                // TODO:  Use the XPathNavigator's SelectSingleNode method to retrieve 
                //        the CategoryID for the selected CategoryName
                XPathNavigator matchingCat = catNav.SelectSingleNode(query)!;

                // TODO:  Place the CategoryID you retrieved into a variable
                string ID = matchingCat.Value;

                // TODO: Create an XPathNavigator object for productsDoc
                XPathNavigator prodNav = productsDoc.CreateNavigator();

                // TODO: Build a query that retrieve all ProductName nodes that
                //       has a sibling CategoryID node whose value
                //       is the one retrieved above
                query = string.Format("//ProductName[../CategoryID='{0}']", ID);

                // TODO: Use the XPathNavigator's Select method for the query
                //       designed above
                XPathNodeIterator nodes = prodNav.Select(query);

                // TODO:  Move the iterator over the selected ProductNames
                //        and place them in lstProducts
                while (nodes.MoveNext())
                {
                    lstProducts.Items.Add(nodes.Current!.Value);
                }
            }
        }
    }
}