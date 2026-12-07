namespace MiniCraps
{
    partial class CrapsGUI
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
            this.lblCashOnHand = new System.Windows.Forms.Label();
            this.txtCashOnHand = new System.Windows.Forms.TextBox();
            this.lblCurrentBet = new System.Windows.Forms.Label();
            this.txtCurrentBet = new System.Windows.Forms.TextBox();
            this.btnRollDice = new System.Windows.Forms.Button();
            this.lblMessageHeader = new System.Windows.Forms.Label();
            this.lblMessage = new System.Windows.Forms.Label();
            this.lblPointHeader = new System.Windows.Forms.Label();
            this.lblPoint = new System.Windows.Forms.Label();
            this.btnStartGame = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblCashOnHand
            // 
            this.lblCashOnHand.AutoSize = true;
            this.lblCashOnHand.Location = new System.Drawing.Point(12, 149);
            this.lblCashOnHand.Name = "lblCashOnHand";
            this.lblCashOnHand.Size = new System.Drawing.Size(77, 13);
            this.lblCashOnHand.TabIndex = 0;
            this.lblCashOnHand.Text = "Cash On Hand";
            // 
            // txtCashOnHand
            // 
            this.txtCashOnHand.Location = new System.Drawing.Point(111, 149);
            this.txtCashOnHand.Name = "txtCashOnHand";
            this.txtCashOnHand.Size = new System.Drawing.Size(87, 20);
            this.txtCashOnHand.TabIndex = 1;
            // 
            // lblCurrentBet
            // 
            this.lblCurrentBet.AutoSize = true;
            this.lblCurrentBet.Location = new System.Drawing.Point(15, 13);
            this.lblCurrentBet.Name = "lblCurrentBet";
            this.lblCurrentBet.Size = new System.Drawing.Size(60, 13);
            this.lblCurrentBet.TabIndex = 2;
            this.lblCurrentBet.Text = "Current Bet";
            // 
            // txtCurrentBet
            // 
            this.txtCurrentBet.Location = new System.Drawing.Point(111, 13);
            this.txtCurrentBet.Name = "txtCurrentBet";
            this.txtCurrentBet.Size = new System.Drawing.Size(87, 20);
            this.txtCurrentBet.TabIndex = 3;
            // 
            // btnRollDice
            // 
            this.btnRollDice.Enabled = false;
            this.btnRollDice.Location = new System.Drawing.Point(250, 44);
            this.btnRollDice.Name = "btnRollDice";
            this.btnRollDice.Size = new System.Drawing.Size(229, 34);
            this.btnRollDice.TabIndex = 4;
            this.btnRollDice.Text = "Roll Dice";
            this.btnRollDice.UseVisualStyleBackColor = true;
            this.btnRollDice.Click += new System.EventHandler(this.btnRollDice_Click);
            // 
            // lblMessageHeader
            // 
            this.lblMessageHeader.AutoSize = true;
            this.lblMessageHeader.Location = new System.Drawing.Point(247, 95);
            this.lblMessageHeader.Name = "lblMessageHeader";
            this.lblMessageHeader.Size = new System.Drawing.Size(53, 13);
            this.lblMessageHeader.TabIndex = 5;
            this.lblMessageHeader.Text = "Message:";
            // 
            // lblMessage
            // 
            this.lblMessage.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblMessage.Location = new System.Drawing.Point(306, 93);
            this.lblMessage.Name = "lblMessage";
            this.lblMessage.Size = new System.Drawing.Size(173, 76);
            this.lblMessage.TabIndex = 6;
            // 
            // lblPointHeader
            // 
            this.lblPointHeader.AutoSize = true;
            this.lblPointHeader.Location = new System.Drawing.Point(247, 16);
            this.lblPointHeader.Name = "lblPointHeader";
            this.lblPointHeader.Size = new System.Drawing.Size(34, 13);
            this.lblPointHeader.TabIndex = 7;
            this.lblPointHeader.Text = "Point:";
            // 
            // lblPoint
            // 
            this.lblPoint.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblPoint.Location = new System.Drawing.Point(306, 15);
            this.lblPoint.Name = "lblPoint";
            this.lblPoint.Size = new System.Drawing.Size(56, 23);
            this.lblPoint.TabIndex = 8;
            // 
            // btnStartGame
            // 
            this.btnStartGame.Location = new System.Drawing.Point(18, 44);
            this.btnStartGame.Name = "btnStartGame";
            this.btnStartGame.Size = new System.Drawing.Size(180, 34);
            this.btnStartGame.TabIndex = 9;
            this.btnStartGame.Text = "Start Game";
            this.btnStartGame.UseVisualStyleBackColor = true;
            this.btnStartGame.Click += new System.EventHandler(this.btnStartGame_Click);
            // 
            // CrapsGUI
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(522, 200);
            this.Controls.Add(this.btnStartGame);
            this.Controls.Add(this.lblPointHeader);
            this.Controls.Add(this.lblPoint);
            this.Controls.Add(this.lblMessageHeader);
            this.Controls.Add(this.lblMessage);
            this.Controls.Add(this.btnRollDice);
            this.Controls.Add(this.txtCurrentBet);
            this.Controls.Add(this.lblCurrentBet);
            this.Controls.Add(this.txtCashOnHand);
            this.Controls.Add(this.lblCashOnHand);
            this.Name = "CrapsGUI";
            this.Text = "CrapsGUI";
            this.Load += new System.EventHandler(this.CrapsGUI_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblCashOnHand;
        private System.Windows.Forms.TextBox txtCashOnHand;
        private System.Windows.Forms.Label lblCurrentBet;
        private System.Windows.Forms.TextBox txtCurrentBet;
        private System.Windows.Forms.Button btnRollDice;
        private System.Windows.Forms.Label lblMessageHeader;
        private System.Windows.Forms.Label lblMessage;
        private System.Windows.Forms.Label lblPointHeader;
        private System.Windows.Forms.Label lblPoint;
        private System.Windows.Forms.Button btnStartGame;
    }
}