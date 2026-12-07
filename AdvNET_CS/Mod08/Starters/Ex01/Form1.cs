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
         // TODO:  Look at this variable declaration
        XPathDocument categoriesDoc;
        XPathDocument productsDoc;             

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // TODO: Load the documents


            // TODO: Create an XPathNavigator for categoriesDoc


            // TODO:  Use the XPathNavigator's Select method to retrieve 
            //        all CategoryName elements 


            // TODO:  Move the iterator over the selected CategoryNames
            //        and place them in cboCategories



        }

        private void cboCategories_SelectedIndexChanged(object sender, EventArgs e)
        {
            lstProducts.Items.Clear();

            if (cboCategories.SelectedIndex >= 0)
            {
                string text = cboCategories.Text;

                // TODO: Create an XPathNavigator for categoriesDoc



                // TODO:  Build an XPATH query that retrieves a CategoryID node
                //        that has a sibling CategoryName node whose value is
                //        the one selected in cboCategories
                string query;

       
         
                // TODO:  Use the XPathNavigator's SelectSingleNode method to retrieve 
                //        the CategoryID for the selected CategoryName



                // TODO:  Place the CategoryID you retrieved into a variable


                // TODO: Create an XPathNavigator object for productsDoc
 


                // TODO: Build a query that retrieve all ProductName nodes that
                //       has a sibling CategoryID node whose value
                //       is the one retrieved above



                // TODO: Use the XPathNavigator's Select method for the query
                //       designed above



                // TODO:  Move the iterator over the selected ProductNames
                //        and place them in lstProducts



            }
        }
    }
}