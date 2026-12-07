using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace LoanClient
{
    public partial class MortgageGUI : Form
    {
        public MortgageGUI()
        {
            InitializeComponent();
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            MortgageLib.MortgageCalculator calc = new MortgageLib.MortgageCalculator();

            calc.Principal = Convert.ToDecimal(txtPrincipal.Text);
            calc.InterestRate = Convert.ToSingle(txtInterestRate.Text);
            calc.LoanLength = Convert.ToInt16(txtLoanLength.Text);

            lblMonthlyPayment.Text = calc.CalculateMonthlyPayment().ToString("C");
            lblInterestCost.Text = calc.CalculateInterestCost().ToString("C");
        }
    }
}