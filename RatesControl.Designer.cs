namespace CurrencyCoverter
{
    partial class RatesControl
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            this.lblRatesTitle = new System.Windows.Forms.Label();
            this.lblDate = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.lblCurrencyCount = new System.Windows.Forms.Label();
            this.dgvRates = new System.Windows.Forms.DataGridView();
            this.cmbDates = new System.Windows.Forms.ComboBox();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRates)).BeginInit();
            this.SuspendLayout();
            // 
            // lblRatesTitle
            // 
            this.lblRatesTitle.AutoSize = true;
            this.lblRatesTitle.Location = new System.Drawing.Point(654, 25);
            this.lblRatesTitle.Name = "lblRatesTitle";
            this.lblRatesTitle.Size = new System.Drawing.Size(110, 16);
            this.lblRatesTitle.TabIndex = 0;
            this.lblRatesTitle.Text = "أسعار العملات اليومية";
            // 
            // lblDate
            // 
            this.lblDate.AutoSize = true;
            this.lblDate.Location = new System.Drawing.Point(709, 64);
            this.lblDate.Name = "lblDate";
            this.lblDate.Size = new System.Drawing.Size(44, 16);
            this.lblDate.TabIndex = 1;
            this.lblDate.Text = ":التاريخ";
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(307, 64);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(112, 23);
            this.button1.TabIndex = 2;
            this.button1.Text = "استيراد";
            this.button1.UseVisualStyleBackColor = true;
            // 
            // lblCurrencyCount
            // 
            this.lblCurrencyCount.AutoSize = true;
            this.lblCurrencyCount.Location = new System.Drawing.Point(699, 402);
            this.lblCurrencyCount.Name = "lblCurrencyCount";
            this.lblCurrencyCount.Size = new System.Drawing.Size(65, 16);
            this.lblCurrencyCount.TabIndex = 3;
            this.lblCurrencyCount.Text = ":عدد العملات";
            // 
            // dgvRates
            // 
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.dgvRates.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvRates.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvRates.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRates.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column1,
            this.Column2});
            this.dgvRates.EnableHeadersVisualStyles = false;
            this.dgvRates.Location = new System.Drawing.Point(273, 118);
            this.dgvRates.Name = "dgvRates";
            this.dgvRates.RowHeadersVisible = false;
            this.dgvRates.RowHeadersWidth = 51;
            this.dgvRates.RowTemplate.Height = 24;
            this.dgvRates.Size = new System.Drawing.Size(491, 267);
            this.dgvRates.TabIndex = 4;
            this.dgvRates.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // cmbDates
            // 
            this.cmbDates.FormattingEnabled = true;
            this.cmbDates.Location = new System.Drawing.Point(572, 61);
            this.cmbDates.Name = "cmbDates";
            this.cmbDates.Size = new System.Drawing.Size(121, 24);
            this.cmbDates.TabIndex = 5;
            // 
            // Column1
            // 
            this.Column1.HeaderText = "من عملة";
            this.Column1.MinimumWidth = 6;
            this.Column1.Name = "Column1";
            // 
            // Column2
            // 
            this.Column2.HeaderText = "إلى عملة";
            this.Column2.MinimumWidth = 6;
            this.Column2.Name = "Column2";
            // 
            // RatesControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.cmbDates);
            this.Controls.Add(this.dgvRates);
            this.Controls.Add(this.lblCurrencyCount);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.lblDate);
            this.Controls.Add(this.lblRatesTitle);
            this.Name = "RatesControl";
            this.Text = "RatesControl";
            ((System.ComponentModel.ISupportInitialize)(this.dgvRates)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblRatesTitle;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label lblCurrencyCount;
        private System.Windows.Forms.DataGridView dgvRates;
        private System.Windows.Forms.ComboBox cmbDates;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column2;
    }
}