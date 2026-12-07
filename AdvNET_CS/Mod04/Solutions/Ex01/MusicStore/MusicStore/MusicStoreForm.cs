using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace MusicStore
{
    public partial class MusicStoreForm : Form
    {
        private Dictionary<string, List<CD>> catalog = new Dictionary<string,List<CD>>();
        private List<CD> shoppingCart = new List<CD>();
        private float subtotalOfCart = 0;
        private const float salesTax = 0.0825f;
        private const float shippingHandling = 2.99f;

        public MusicStoreForm()
        {
            InitializeComponent();
        }

        private void ShowCatalog(string categoryKey)
        {
            lstCDs.Items.Clear();
            List<CD> cdList = catalog[categoryKey];
            foreach (CD theCD in cdList)
            {
                lstCDs.Items.Add(theCD);
            }
        }
 
        private void MusicStoreForm_Load(object sender, EventArgs e)
        {
            List<CD> list = new List<CD>();
            list.Add(new CD("Hotel California", "Eagles", 15.99f));
            list.Add(new CD("Yellow Submarine", "The Beatles", 16.99f));
            list.Add(new CD("Boston", "Boston", 14.99f));
            catalog["Pop"] = list;

            list = new List<CD>();
            list.Add(new CD("No Fences", "Garth Brooks", 16.99f));
            list.Add(new CD("Greatest Hits", "Loretta Lynn", 13.99f));
            list.Add(new CD("Unchained", "Johnny Cash", 15.99f));
            catalog["Country"] = list;

            list = new List<CD>();
            list.Add(new CD("I am Woman", "Helen Ready", 10.99f));
            list.Add(new CD("Rocky Mountain High", "John Denver", 11.99f));
            list.Add(new CD("Greatest Hits", "Anne Murray", 12.99f));
            catalog["Easy Listening"] = list;
        }

        // Mapped for EVERY radio button
        private void Category_CheckedChanged(object sender, EventArgs e)
        {
            string categoryKey = ((RadioButton)sender).Text;
            ShowCatalog(categoryKey);
        }

        private void btnPurchaseCD_Click(object sender, EventArgs e)
        {
            foreach (CD selectedCD in lstCDs.SelectedItems)
            {
                lstShoppingCart.Items.Add(selectedCD);
                subtotalOfCart += selectedCD.Price;
            }
 
            float cartTotal = subtotalOfCart + (subtotalOfCart*salesTax) + shippingHandling;
            lblCartTotal.Text = cartTotal.ToString("C");
        }

    }
}