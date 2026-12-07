namespace LoanClient
{
    partial class MortgageGUI
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblInterestCost = new System.Windows.Forms.Label();
            this.lblInterestCostLabel = new System.Windows.Forms.Label();
            this.lblMonthlyPayment = new System.Windows.Forms.Label();
            this.lblMonthlyPaymentLabel = new System.Windows.Forms.Label();
            this.btnCalculate = new System.Windows.Forms.Button();
            this.txtLoanLength = new System.Windows.Forms.TextBox();
            this.lblLoanLength = new System.Windows.Forms.Label();
            this.txtInterestRate = new System.Windows.Forms.TextBox();
            this.lblInterestRate = new System.Windows.Forms.Label();
            this.txtPrincipal = new System.Windows.Forms.TextBox();
            this.lblPrincipal = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lblInterestCost
            // 
            this.lblInterestCost.Location = new System.Drawing.Point(220, 324);
            this.lblInterestCost.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblInterestCost.Name = "lblInterestCost";
            this.lblInterestCost.Size = new System.Drawing.Size(133, 28);
            this.lblInterestCost.TabIndex = 21;
            this.lblInterestCost.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblInterestCostLabel
            // 
            this.lblInterestCostLabel.Location = new System.Drawing.Point(60, 324);
            this.lblInterestCostLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblInterestCostLabel.Name = "lblInterestCostLabel";
            this.lblInterestCostLabel.Size = new System.Drawing.Size(133, 28);
            this.lblInterestCostLabel.TabIndex = 20;
            this.lblInterestCostLabel.Text = "Interest Cost";
            this.lblInterestCostLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblMonthlyPayment
            // 
            this.lblMonthlyPayment.Location = new System.Drawing.Point(220, 265);
            this.lblMonthlyPayment.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblMonthlyPayment.Name = "lblMonthlyPayment";
            this.lblMonthlyPayment.Size = new System.Drawing.Size(133, 28);
            this.lblMonthlyPayment.TabIndex = 19;
            this.lblMonthlyPayment.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblMonthlyPaymentLabel
            // 
            this.lblMonthlyPaymentLabel.Location = new System.Drawing.Point(60, 265);
            this.lblMonthlyPaymentLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblMonthlyPaymentLabel.Name = "lblMonthlyPaymentLabel";
            this.lblMonthlyPaymentLabel.Size = new System.Drawing.Size(133, 28);
            this.lblMonthlyPaymentLabel.TabIndex = 18;
            this.lblMonthlyPaymentLabel.Text = "Monthly Payment";
            this.lblMonthlyPaymentLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnCalculate
            // 
            this.btnCalculate.Location = new System.Drawing.Point(60, 204);
            this.btnCalculate.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnCalculate.Name = "btnCalculate";
            this.btnCalculate.Size = new System.Drawing.Size(299, 28);
            this.btnCalculate.TabIndex = 17;
            this.btnCalculate.Text = "Calculate";
            this.btnCalculate.Click += new System.EventHandler(this.btnCalculate_Click);
            // 
            // txtLoanLength
            // 
            this.txtLoanLength.Location = new System.Drawing.Point(220, 146);
            this.txtLoanLength.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtLoanLength.Name = "txtLoanLength";
            this.txtLoanLength.Size = new System.Drawing.Size(132, 22);
            this.txtLoanLength.TabIndex = 16;
            this.txtLoanLength.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // lblLoanLength
            // 
            this.lblLoanLength.AutoSize = true;
            this.lblLoanLength.Location = new System.Drawing.Point(60, 146);
            this.lblLoanLength.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblLoanLength.Name = "lblLoanLength";
            this.lblLoanLength.Size = new System.Drawing.Size(88, 17);
            this.lblLoanLength.TabIndex = 15;
            this.lblLoanLength.Text = "Loan Length";
            // 
            // txtInterestRate
            // 
            this.txtInterestRate.Location = new System.Drawing.Point(220, 87);
            this.txtInterestRate.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtInterestRate.Name = "txtInterestRate";
            this.txtInterestRate.Size = new System.Drawing.Size(132, 22);
            this.txtInterestRate.TabIndex = 14;
            this.txtInterestRate.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // lblInterestRate
            // 
            this.lblInterestRate.AutoSize = true;
            this.lblInterestRate.Location = new System.Drawing.Point(60, 87);
            this.lblInterestRate.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblInterestRate.Name = "lblInterestRate";
            this.lblInterestRate.Size = new System.Drawing.Size(89, 17);
            this.lblInterestRate.TabIndex = 13;
            this.lblInterestRate.Text = "Interest Rate";
            // 
            // txtPrincipal
            // 
            this.txtPrincipal.Location = new System.Drawing.Point(220, 28);
            this.txtPrincipal.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtPrincipal.Name = "txtPrincipal";
            this.txtPrincipal.Size = new System.Drawing.Size(132, 22);
            this.txtPrincipal.TabIndex = 12;
            this.txtPrincipal.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // lblPrincipal
            // 
            this.lblPrincipal.AutoSize = true;
            this.lblPrincipal.Location = new System.Drawing.Point(60, 28);
            this.lblPrincipal.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblPrincipal.Name = "lblPrincipal";
            this.lblPrincipal.Size = new System.Drawing.Size(62, 17);
            this.lblPrincipal.TabIndex = 11;
            this.lblPrincipal.Text = "Principal";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(420, 379);
            this.Controls.Add(this.lblInterestCost);
            this.Controls.Add(this.lblInterestCostLabel);
            this.Controls.Add(this.lblMonthlyPayment);
            this.Controls.Add(this.lblMonthlyPaymentLabel);
            this.Controls.Add(this.btnCalculate);
            this.Controls.Add(this.txtLoanLength);
            this.Controls.Add(this.lblLoanLength);
            this.Controls.Add(this.txtInterestRate);
            this.Controls.Add(this.lblInterestRate);
            this.Controls.Add(this.txtPrincipal);
            this.Controls.Add(this.lblPrincipal);
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblInterestCost;
        private System.Windows.Forms.Label lblInterestCostLabel;
        private System.Windows.Forms.Label lblMonthlyPayment;
        private System.Windows.Forms.Label lblMonthlyPaymentLabel;
        private System.Windows.Forms.Button btnCalculate;
        private System.Windows.Forms.TextBox txtLoanLength;
        private System.Windows.Forms.Label lblLoanLength;
        private System.Windows.Forms.TextBox txtInterestRate;
        private System.Windows.Forms.Label lblInterestRate;
        private System.Windows.Forms.TextBox txtPrincipal;
        private System.Windows.Forms.Label lblPrincipal;
    }
}