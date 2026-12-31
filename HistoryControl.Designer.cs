namespace CurrencyCoverter
{
    partial class HistoryControl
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.lblAnalysisTitle = new System.Windows.Forms.Label();
            this.lblFormDate = new System.Windows.Forms.Label();
            this.lblToDate = new System.Windows.Forms.Label();
            this.lblCurrency = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.dtpToDate = new System.Windows.Forms.DateTimePicker();
            this.dtpFromDate = new System.Windows.Forms.DateTimePicker();
            this.charHistory = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.cmbAnalysisCurrency = new System.Windows.Forms.ComboBox();
            ((System.ComponentModel.ISupportInitialize)(this.charHistory)).BeginInit();
            this.SuspendLayout();
            // 
            // lblAnalysisTitle
            // 
            this.lblAnalysisTitle.AutoSize = true;
            this.lblAnalysisTitle.Location = new System.Drawing.Point(603, 26);
            this.lblAnalysisTitle.Name = "lblAnalysisTitle";
            this.lblAnalysisTitle.Size = new System.Drawing.Size(148, 16);
            this.lblAnalysisTitle.TabIndex = 0;
            this.lblAnalysisTitle.Text = "التحليل التاريخي مقابل الدولار";
            // 
            // lblFormDate
            // 
            this.lblFormDate.AutoSize = true;
            this.lblFormDate.Location = new System.Drawing.Point(700, 68);
            this.lblFormDate.Name = "lblFormDate";
            this.lblFormDate.Size = new System.Drawing.Size(51, 16);
            this.lblFormDate.TabIndex = 1;
            this.lblFormDate.Text = "من تاريخ";
            // 
            // lblToDate
            // 
            this.lblToDate.AutoSize = true;
            this.lblToDate.Location = new System.Drawing.Point(696, 102);
            this.lblToDate.Name = "lblToDate";
            this.lblToDate.Size = new System.Drawing.Size(55, 16);
            this.lblToDate.TabIndex = 2;
            this.lblToDate.Text = "إلى تاريخ";
            // 
            // lblCurrency
            // 
            this.lblCurrency.AutoSize = true;
            this.lblCurrency.Location = new System.Drawing.Point(194, 68);
            this.lblCurrency.Name = "lblCurrency";
            this.lblCurrency.Size = new System.Drawing.Size(33, 16);
            this.lblCurrency.TabIndex = 3;
            this.lblCurrency.Text = "العملة";
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.SystemColors.Highlight;
            this.button1.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.button1.Location = new System.Drawing.Point(38, 103);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(137, 30);
            this.button1.TabIndex = 4;
            this.button1.Text = "عرض الرسم";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // dtpToDate
            // 
            this.dtpToDate.Location = new System.Drawing.Point(546, 103);
            this.dtpToDate.Name = "dtpToDate";
            this.dtpToDate.Size = new System.Drawing.Size(133, 22);
            this.dtpToDate.TabIndex = 7;
            // 
            // dtpFromDate
            // 
            this.dtpFromDate.Location = new System.Drawing.Point(546, 68);
            this.dtpFromDate.Name = "dtpFromDate";
            this.dtpFromDate.Size = new System.Drawing.Size(133, 22);
            this.dtpFromDate.TabIndex = 8;
            // 
            // charHistory
            // 
            chartArea1.Name = "ChartArea1";
            this.charHistory.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            this.charHistory.Legends.Add(legend1);
            this.charHistory.Location = new System.Drawing.Point(38, 147);
            this.charHistory.Name = "charHistory";
            series1.ChartArea = "ChartArea1";
            series1.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;
            series1.Legend = "Legend1";
            series1.MarkerColor = System.Drawing.Color.Blue;
            series1.MarkerSize = 8;
            series1.MarkerStyle = System.Windows.Forms.DataVisualization.Charting.MarkerStyle.Circle;
            series1.Name = "Series1";
            this.charHistory.Series.Add(series1);
            this.charHistory.Size = new System.Drawing.Size(724, 280);
            this.charHistory.TabIndex = 9;
            this.charHistory.Text = "chart1";
            // 
            // cmbAnalysisCurrency
            // 
            this.cmbAnalysisCurrency.FormattingEnabled = true;
            this.cmbAnalysisCurrency.Location = new System.Drawing.Point(54, 65);
            this.cmbAnalysisCurrency.Name = "cmbAnalysisCurrency";
            this.cmbAnalysisCurrency.Size = new System.Drawing.Size(121, 24);
            this.cmbAnalysisCurrency.TabIndex = 10;
            // 
            // HistoryControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.cmbAnalysisCurrency);
            this.Controls.Add(this.charHistory);
            this.Controls.Add(this.dtpFromDate);
            this.Controls.Add(this.dtpToDate);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.lblCurrency);
            this.Controls.Add(this.lblToDate);
            this.Controls.Add(this.lblFormDate);
            this.Controls.Add(this.lblAnalysisTitle);
            this.Name = "HistoryControl";
            this.Text = "HistoryControl";
            ((System.ComponentModel.ISupportInitialize)(this.charHistory)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblAnalysisTitle;
        private System.Windows.Forms.Label lblFormDate;
        private System.Windows.Forms.Label lblToDate;
        private System.Windows.Forms.Label lblCurrency;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.DateTimePicker dtpToDate;
        private System.Windows.Forms.DateTimePicker dtpFromDate;
        private System.Windows.Forms.DataVisualization.Charting.Chart charHistory;
        private System.Windows.Forms.ComboBox cmbAnalysisCurrency;
    }
}