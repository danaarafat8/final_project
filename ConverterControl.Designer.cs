namespace CurrencyCoverter
{
    partial class ConverterControl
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
            this.lblConvertTitle = new System.Windows.Forms.Label();
            this.lblLatestDate = new System.Windows.Forms.Label();
            this.lblForm = new System.Windows.Forms.Label();
            this.lblAmount = new System.Windows.Forms.Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.txtResult = new System.Windows.Forms.TextBox();
            this.lblTo = new System.Windows.Forms.Label();
            this.lblResultTitle = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.cmbFrom = new System.Windows.Forms.ComboBox();
            this.cmbTo = new System.Windows.Forms.ComboBox();
            this.button3 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblConvertTitle
            // 
            this.lblConvertTitle.AutoSize = true;
            this.lblConvertTitle.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lblConvertTitle.Location = new System.Drawing.Point(693, 23);
            this.lblConvertTitle.Name = "lblConvertTitle";
            this.lblConvertTitle.Size = new System.Drawing.Size(74, 16);
            this.lblConvertTitle.TabIndex = 0;
            this.lblConvertTitle.Text = "تحويل العملات";
            this.lblConvertTitle.Click += new System.EventHandler(this.lblConvertTitle_Click);
            // 
            // lblLatestDate
            // 
            this.lblLatestDate.AutoSize = true;
            this.lblLatestDate.Location = new System.Drawing.Point(599, 53);
            this.lblLatestDate.Name = "lblLatestDate";
            this.lblLatestDate.Size = new System.Drawing.Size(177, 16);
            this.lblLatestDate.TabIndex = 1;
            this.lblLatestDate.Text = "أحدث تاريخ الأسعار : 05-12-2026";
            this.lblLatestDate.Click += new System.EventHandler(this.label2_Click);
            // 
            // lblForm
            // 
            this.lblForm.AutoSize = true;
            this.lblForm.Location = new System.Drawing.Point(651, 96);
            this.lblForm.Name = "lblForm";
            this.lblForm.Size = new System.Drawing.Size(44, 16);
            this.lblForm.TabIndex = 2;
            this.lblForm.Text = "من عملة";
            // 
            // lblAmount
            // 
            this.lblAmount.AutoSize = true;
            this.lblAmount.Location = new System.Drawing.Point(651, 130);
            this.lblAmount.Name = "lblAmount";
            this.lblAmount.Size = new System.Drawing.Size(34, 16);
            this.lblAmount.TabIndex = 3;
            this.lblAmount.Text = "المبلغ";
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(337, 124);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(282, 22);
            this.textBox1.TabIndex = 4;
            // 
            // txtResult
            // 
            this.txtResult.Location = new System.Drawing.Point(337, 236);
            this.txtResult.Name = "txtResult";
            this.txtResult.Size = new System.Drawing.Size(282, 22);
            this.txtResult.TabIndex = 5;
            // 
            // lblTo
            // 
            this.lblTo.AutoSize = true;
            this.lblTo.Location = new System.Drawing.Point(647, 207);
            this.lblTo.Name = "lblTo";
            this.lblTo.Size = new System.Drawing.Size(48, 16);
            this.lblTo.TabIndex = 6;
            this.lblTo.Text = "إلى عملة";
            this.lblTo.Click += new System.EventHandler(this.label5_Click);
            // 
            // lblResultTitle
            // 
            this.lblResultTitle.AutoSize = true;
            this.lblResultTitle.Location = new System.Drawing.Point(633, 242);
            this.lblResultTitle.Name = "lblResultTitle";
            this.lblResultTitle.Size = new System.Drawing.Size(90, 16);
            this.lblResultTitle.TabIndex = 7;
            this.lblResultTitle.Text = "المبلغ بعد التحويل";
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.SystemColors.Highlight;
            this.button1.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.button1.Location = new System.Drawing.Point(481, 264);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(147, 38);
            this.button1.TabIndex = 8;
            this.button1.Text = "إضافة للمفضلة";
            this.button1.UseVisualStyleBackColor = false;
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.SystemColors.Highlight;
            this.button2.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.button2.Location = new System.Drawing.Point(331, 264);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(144, 38);
            this.button2.TabIndex = 9;
            this.button2.Text = "تحويل";
            this.button2.UseVisualStyleBackColor = false;
            // 
            // cmbFrom
            // 
            this.cmbFrom.FormattingEnabled = true;
            this.cmbFrom.Location = new System.Drawing.Point(337, 93);
            this.cmbFrom.Name = "cmbFrom";
            this.cmbFrom.Size = new System.Drawing.Size(282, 24);
            this.cmbFrom.TabIndex = 11;
            // 
            // cmbTo
            // 
            this.cmbTo.FormattingEnabled = true;
            this.cmbTo.Location = new System.Drawing.Point(337, 199);
            this.cmbTo.Name = "cmbTo";
            this.cmbTo.Size = new System.Drawing.Size(282, 24);
            this.cmbTo.TabIndex = 12;
            this.cmbTo.SelectedIndexChanged += new System.EventHandler(this.cmbTo_SelectedIndexChanged);
            // 
            // button3
            // 
            this.button3.BackColor = System.Drawing.SystemColors.Highlight;
            this.button3.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.button3.Location = new System.Drawing.Point(337, 152);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(282, 41);
            this.button3.TabIndex = 13;
            this.button3.Text = "تبديل العملات";
            this.button3.UseVisualStyleBackColor = false;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // ConverterControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.cmbTo);
            this.Controls.Add(this.cmbFrom);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.lblResultTitle);
            this.Controls.Add(this.lblTo);
            this.Controls.Add(this.txtResult);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.lblAmount);
            this.Controls.Add(this.lblForm);
            this.Controls.Add(this.lblLatestDate);
            this.Controls.Add(this.lblConvertTitle);
            this.Name = "ConverterControl";
            this.Text = "ConverterControl";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblConvertTitle;
        private System.Windows.Forms.Label lblLatestDate;
        private System.Windows.Forms.Label lblForm;
        private System.Windows.Forms.Label lblAmount;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.TextBox txtResult;
        private System.Windows.Forms.Label lblTo;
        private System.Windows.Forms.Label lblResultTitle;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.ComboBox cmbFrom;
        private System.Windows.Forms.ComboBox cmbTo;
        private System.Windows.Forms.Button button3;
    }
}