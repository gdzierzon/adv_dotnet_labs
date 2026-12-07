namespace ClassicBooksUI
{
    partial class MainForm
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
            this.btnGetBooks = new System.Windows.Forms.Button();
            this.txtBook1 = new System.Windows.Forms.TextBox();
            this.txtBook2 = new System.Windows.Forms.TextBox();
            this.txtBook3 = new System.Windows.Forms.TextBox();
            this.txtBook4 = new System.Windows.Forms.TextBox();
            this.txtBook5 = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // btnGetBooks
            // 
            this.btnGetBooks.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGetBooks.Location = new System.Drawing.Point(98, 203);
            this.btnGetBooks.Name = "btnGetBooks";
            this.btnGetBooks.Size = new System.Drawing.Size(165, 37);
            this.btnGetBooks.TabIndex = 0;
            this.btnGetBooks.Text = "Get Books";
            this.btnGetBooks.UseVisualStyleBackColor = true;
            this.btnGetBooks.Click += new System.EventHandler(this.btnGetBooks_Click);
            // 
            // txtBook1
            // 
            this.txtBook1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtBook1.Location = new System.Drawing.Point(23, 9);
            this.txtBook1.Name = "txtBook1";
            this.txtBook1.Size = new System.Drawing.Size(313, 26);
            this.txtBook1.TabIndex = 1;
            // 
            // txtBook2
            // 
            this.txtBook2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtBook2.Location = new System.Drawing.Point(23, 44);
            this.txtBook2.Name = "txtBook2";
            this.txtBook2.Size = new System.Drawing.Size(313, 26);
            this.txtBook2.TabIndex = 2;
            // 
            // txtBook3
            // 
            this.txtBook3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtBook3.Location = new System.Drawing.Point(23, 79);
            this.txtBook3.Name = "txtBook3";
            this.txtBook3.Size = new System.Drawing.Size(313, 26);
            this.txtBook3.TabIndex = 3;
            // 
            // txtBook4
            // 
            this.txtBook4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtBook4.Location = new System.Drawing.Point(23, 114);
            this.txtBook4.Name = "txtBook4";
            this.txtBook4.Size = new System.Drawing.Size(313, 26);
            this.txtBook4.TabIndex = 4;
            // 
            // txtBook5
            // 
            this.txtBook5.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtBook5.Location = new System.Drawing.Point(23, 149);
            this.txtBook5.Name = "txtBook5";
            this.txtBook5.Size = new System.Drawing.Size(313, 26);
            this.txtBook5.TabIndex = 5;
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(358, 262);
            this.Controls.Add(this.txtBook5);
            this.Controls.Add(this.txtBook4);
            this.Controls.Add(this.txtBook3);
            this.Controls.Add(this.txtBook2);
            this.Controls.Add(this.txtBook1);
            this.Controls.Add(this.btnGetBooks);
            this.Name = "MainForm";
            this.Text = "Get 5 Suggested Reading Assignments";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnGetBooks;
        private System.Windows.Forms.TextBox txtBook1;
        private System.Windows.Forms.TextBox txtBook2;
        private System.Windows.Forms.TextBox txtBook3;
        private System.Windows.Forms.TextBox txtBook4;
        private System.Windows.Forms.TextBox txtBook5;
    }
}

