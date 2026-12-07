using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace MiniCraps
{
    public partial class CrapsGUI : Form
    {
        private CrapsGame theGame = null!;   // created in the Load event handler

        public CrapsGUI()
        {
            InitializeComponent();
        }

        private void CrapsGUI_Load(object sender, EventArgs e)
        {
            theGame = new CrapsGame();
            theGame.Winner += new CrapsEventHandler(theGame_Winner);
            theGame.Loser += new CrapsEventHandler(theGame_Loser);
        }

        void theGame_Loser(object sender, CrapsEventArgs e)
        {
            lblMessage.Text = "You lost!  You rolled a " + e.NumberRolled.ToString() + "!";
            lblPoint.Text = "";
            btnRollDice.Enabled = false;
            btnStartGame.Enabled = true;
            try
            {
                float cash = Convert.ToSingle(txtCashOnHand.Text);
                cash -= Convert.ToSingle(txtCurrentBet.Text);
                txtCashOnHand.Text = cash.ToString();
            }
            catch (Exception)
            {
                MessageBox.Show("Error!  Cash amounts (bet or on-hand) are invalid!", "Error");
            }
        }

        void theGame_Winner(object sender, CrapsEventArgs e)
        {
            lblMessage.Text = "You won!  You rolled a " + e.NumberRolled.ToString() + "!";
            lblPoint.Text = "";
            btnRollDice.Enabled = false;
            btnStartGame.Enabled = true;
            try
            {
                float cash = Convert.ToSingle(txtCashOnHand.Text);
                cash += Convert.ToSingle(txtCurrentBet.Text);
                txtCashOnHand.Text = cash.ToString();
            }
            catch (Exception)
            {
                MessageBox.Show("Error!  Cash amounts (bet or on-hand) are invalid!", "Error");
            }
        }

        private void btnStartGame_Click(object sender, EventArgs e)
        {
            lblMessage.Text = "";
            btnRollDice.Enabled = true;
            btnStartGame.Enabled = false;
            theGame.SetPoint();
            lblPoint.Text = theGame.Point.ToString();
        }

        private void btnRollDice_Click(object sender, EventArgs e)
        {
            int rolledNumber = theGame.Roll();
            if (btnRollDice.Enabled)
                lblMessage.Text = "You rolled a " + rolledNumber.ToString();
        }
    }
}