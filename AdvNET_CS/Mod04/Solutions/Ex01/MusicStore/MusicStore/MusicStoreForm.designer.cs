namespace MusicStore
{
    partial class MusicStoreForm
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
            this.grpMusicStyle = new System.Windows.Forms.GroupBox();
            this.rbEasyListening = new System.Windows.Forms.RadioButton();
            this.rbCountry = new System.Windows.Forms.RadioButton();
            this.rbPop = new System.Windows.Forms.RadioButton();
            this.lblCDs = new System.Windows.Forms.Label();
            this.lstCDs = new System.Windows.Forms.ListBox();
            this.btnPurchaseCD = new System.Windows.Forms.Button();
            this.lblShoppingCart = new System.Windows.Forms.Label();
            this.lstShoppingCart = new System.Windows.Forms.ListBox();
            this.lblCartTotalDesc = new System.Windows.Forms.Label();
            this.pnlCartTotal = new System.Windows.Forms.Panel();
            this.lblCartTotal = new System.Windows.Forms.Label();
            this.grpMusicStyle.SuspendLayout();
            this.pnlCartTotal.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpMusicStyle
            // 
            this.grpMusicStyle.Controls.Add(this.rbEasyListening);
            this.grpMusicStyle.Controls.Add(this.rbCountry);
            this.grpMusicStyle.Controls.Add(this.rbPop);
            this.grpMusicStyle.Location = new System.Drawing.Point(12, 12);
            this.grpMusicStyle.Name = "grpMusicStyle";
            this.grpMusicStyle.Size = new System.Drawing.Size(234, 51);
            this.grpMusicStyle.TabIndex = 0;
            this.grpMusicStyle.TabStop = false;
            this.grpMusicStyle.Text = "Music Style";
            // 
            // rbEasyListening
            // 
            this.rbEasyListening.AutoSize = true;
            this.rbEasyListening.Location = new System.Drawing.Point(128, 19);
            this.rbEasyListening.Name = "rbEasyListening";
            this.rbEasyListening.Size = new System.Drawing.Size(93, 17);
            this.rbEasyListening.TabIndex = 2;
            this.rbEasyListening.TabStop = true;
            this.rbEasyListening.Tag = "";
            this.rbEasyListening.Text = "Easy Listening";
            this.rbEasyListening.UseVisualStyleBackColor = true;
            this.rbEasyListening.CheckedChanged += new System.EventHandler(this.Category_CheckedChanged);
            // 
            // rbCountry
            // 
            this.rbCountry.AutoSize = true;
            this.rbCountry.Location = new System.Drawing.Point(61, 19);
            this.rbCountry.Name = "rbCountry";
            this.rbCountry.Size = new System.Drawing.Size(61, 17);
            this.rbCountry.TabIndex = 1;
            this.rbCountry.TabStop = true;
            this.rbCountry.Tag = "";
            this.rbCountry.Text = "Country";
            this.rbCountry.UseVisualStyleBackColor = true;
            this.rbCountry.CheckedChanged += new System.EventHandler(this.Category_CheckedChanged);
            // 
            // rbPop
            // 
            this.rbPop.AutoSize = true;
            this.rbPop.Location = new System.Drawing.Point(11, 19);
            this.rbPop.Name = "rbPop";
            this.rbPop.Size = new System.Drawing.Size(44, 17);
            this.rbPop.TabIndex = 0;
            this.rbPop.TabStop = true;
            this.rbPop.Tag = "";
            this.rbPop.Text = "Pop";
            this.rbPop.UseVisualStyleBackColor = true;
            this.rbPop.CheckedChanged += new System.EventHandler(this.Category_CheckedChanged);
            // 
            // lblCDs
            // 
            this.lblCDs.AutoSize = true;
            this.lblCDs.Location = new System.Drawing.Point(12, 74);
            this.lblCDs.Name = "lblCDs";
            this.lblCDs.Size = new System.Drawing.Size(27, 13);
            this.lblCDs.TabIndex = 1;
            this.lblCDs.Text = "CDs";
            // 
            // lstCDs
            // 
            this.lstCDs.FormattingEnabled = true;
            this.lstCDs.Location = new System.Drawing.Point(12, 93);
            this.lstCDs.Name = "lstCDs";
            this.lstCDs.SelectionMode = System.Windows.Forms.SelectionMode.MultiExtended;
            this.lstCDs.Size = new System.Drawing.Size(234, 173);
            this.lstCDs.TabIndex = 2;
            // 
            // btnPurchaseCD
            // 
            this.btnPurchaseCD.Location = new System.Drawing.Point(12, 283);
            this.btnPurchaseCD.Name = "btnPurchaseCD";
            this.btnPurchaseCD.Size = new System.Drawing.Size(234, 23);
            this.btnPurchaseCD.TabIndex = 3;
            this.btnPurchaseCD.Text = "Purchase Selected CD";
            this.btnPurchaseCD.UseVisualStyleBackColor = true;
            this.btnPurchaseCD.Click += new System.EventHandler(this.btnPurchaseCD_Click);
            // 
            // lblShoppingCart
            // 
            this.lblShoppingCart.AutoSize = true;
            this.lblShoppingCart.Location = new System.Drawing.Point(297, 11);
            this.lblShoppingCart.Name = "lblShoppingCart";
            this.lblShoppingCart.Size = new System.Drawing.Size(74, 13);
            this.lblShoppingCart.TabIndex = 4;
            this.lblShoppingCart.Text = "Shopping Cart";
            // 
            // lstShoppingCart
            // 
            this.lstShoppingCart.FormattingEnabled = true;
            this.lstShoppingCart.Location = new System.Drawing.Point(300, 28);
            this.lstShoppingCart.Name = "lstShoppingCart";
            this.lstShoppingCart.Size = new System.Drawing.Size(234, 238);
            this.lstShoppingCart.TabIndex = 5;
            // 
            // lblCartTotalDesc
            // 
            this.lblCartTotalDesc.AutoSize = true;
            this.lblCartTotalDesc.Location = new System.Drawing.Point(349, 288);
            this.lblCartTotalDesc.Name = "lblCartTotalDesc";
            this.lblCartTotalDesc.Size = new System.Drawing.Size(53, 13);
            this.lblCartTotalDesc.TabIndex = 6;
            this.lblCartTotalDesc.Text = "Cart Total";
            // 
            // pnlCartTotal
            // 
            this.pnlCartTotal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCartTotal.Controls.Add(this.lblCartTotal);
            this.pnlCartTotal.Location = new System.Drawing.Point(408, 282);
            this.pnlCartTotal.Name = "pnlCartTotal";
            this.pnlCartTotal.Size = new System.Drawing.Size(126, 24);
            this.pnlCartTotal.TabIndex = 7;
            // 
            // lblCartTotal
            // 
            this.lblCartTotal.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.lblCartTotal.Location = new System.Drawing.Point(67, 5);
            this.lblCartTotal.Name = "lblCartTotal";
            this.lblCartTotal.Size = new System.Drawing.Size(48, 13);
            this.lblCartTotal.TabIndex = 0;
            this.lblCartTotal.Text = "$0.00";
            this.lblCartTotal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // MusicStoreForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(564, 325);
            this.Controls.Add(this.pnlCartTotal);
            this.Controls.Add(this.lblCartTotalDesc);
            this.Controls.Add(this.lstShoppingCart);
            this.Controls.Add(this.lblShoppingCart);
            this.Controls.Add(this.btnPurchaseCD);
            this.Controls.Add(this.lstCDs);
            this.Controls.Add(this.lblCDs);
            this.Controls.Add(this.grpMusicStyle);
            this.Name = "MusicStoreForm";
            this.Text = "Music Store";
            this.Load += new System.EventHandler(this.MusicStoreForm_Load);
            this.grpMusicStyle.ResumeLayout(false);
            this.grpMusicStyle.PerformLayout();
            this.pnlCartTotal.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox grpMusicStyle;
        private System.Windows.Forms.RadioButton rbEasyListening;
        private System.Windows.Forms.RadioButton rbCountry;
        private System.Windows.Forms.RadioButton rbPop;
        private System.Windows.Forms.Label lblCDs;
        private System.Windows.Forms.ListBox lstCDs;
        private System.Windows.Forms.Button btnPurchaseCD;
        private System.Windows.Forms.Label lblShoppingCart;
        private System.Windows.Forms.ListBox lstShoppingCart;
        private System.Windows.Forms.Label lblCartTotalDesc;
        private System.Windows.Forms.Panel pnlCartTotal;
        private System.Windows.Forms.Label lblCartTotal;
    }
}

