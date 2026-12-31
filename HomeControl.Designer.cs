namespace CurrencyCoverter
{
    partial class HomeControl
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
            this.lblHomeTitle = new System.Windows.Forms.Label();
            this.lblWelcome = new System.Windows.Forms.Label();
            this.lblDescription = new System.Windows.Forms.Label();
            this.lblInstuction = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lblHomeTitle
            // 
            this.lblHomeTitle.AutoSize = true;
            this.lblHomeTitle.Location = new System.Drawing.Point(659, 30);
            this.lblHomeTitle.Name = "lblHomeTitle";
            this.lblHomeTitle.Size = new System.Drawing.Size(98, 16);
            this.lblHomeTitle.TabIndex = 0;
            this.lblHomeTitle.Text = "نظام تحويل العملات";
            // 
            // lblWelcome
            // 
            this.lblWelcome.AutoSize = true;
            this.lblWelcome.Location = new System.Drawing.Point(590, 72);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Size = new System.Drawing.Size(167, 16);
            this.lblWelcome.TabIndex = 1;
            this.lblWelcome.Text = "مرحبا بك في نظام تحويل العملات ";
            // 
            // lblDescription
            // 
            this.lblDescription.AutoSize = true;
            this.lblDescription.Location = new System.Drawing.Point(500, 116);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Size = new System.Drawing.Size(257, 16);
            this.lblDescription.TabIndex = 2;
            this.lblDescription.Text = "إدارة أسعار الصرف وتحويل العملات وتحليلها تاريخيا";
            // 
            // lblInstuction
            // 
            this.lblInstuction.AutoSize = true;
            this.lblInstuction.Location = new System.Drawing.Point(569, 157);
            this.lblInstuction.Name = "lblInstuction";
            this.lblInstuction.Size = new System.Drawing.Size(188, 16);
            this.lblInstuction.TabIndex = 3;
            this.lblInstuction.Text = "اختر إحدى الوظائف من القائمة الجانبية";
            // 
            // HomeControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.lblInstuction);
            this.Controls.Add(this.lblDescription);
            this.Controls.Add(this.lblWelcome);
            this.Controls.Add(this.lblHomeTitle);
            this.Name = "HomeControl";
            this.Text = "HomeControl";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblHomeTitle;
        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.Label lblInstuction;
    }
}