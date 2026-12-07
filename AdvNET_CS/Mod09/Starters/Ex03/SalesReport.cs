using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace SalesTool
{
    public partial class SalesReport : Form
    {
 
        public SalesReport()
        {
            InitializeComponent();
        }

        private void SalesReport_Load(object sender, EventArgs e)
        {
            cboYear.SelectedIndex = 2;


        }


        private void btnRunQuery_Click(object sender, EventArgs e)
        {

        }
    }
}
