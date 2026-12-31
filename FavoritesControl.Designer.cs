namespace CurrencyCoverter
{
    partial class FavoritesControl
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
            this.lblFavoritesTitle = new System.Windows.Forms.Label();
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.btnUseFavorite = new System.Windows.Forms.Button();
            this.btnDeleteFavorite = new System.Windows.Forms.Button();
            this.dgvFavorites = new System.Windows.Forms.DataGridView();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblFavoriteHint = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFavorites)).BeginInit();
            this.SuspendLayout();
            // 
            // lblFavoritesTitle
            // 
            this.lblFavoritesTitle.AutoSize = true;
            this.lblFavoritesTitle.BackColor = System.Drawing.Color.AliceBlue;
            this.lblFavoritesTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(254)));
            this.lblFavoritesTitle.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.lblFavoritesTitle.Location = new System.Drawing.Point(631, 38);
            this.lblFavoritesTitle.Name = "lblFavoritesTitle";
            this.lblFavoritesTitle.Size = new System.Drawing.Size(127, 20);
            this.lblFavoritesTitle.TabIndex = 0;
            this.lblFavoritesTitle.Text = "التحويلات المفضلة";
            // 
            // btnUseFavorite
            // 
            this.btnUseFavorite.BackColor = System.Drawing.Color.MediumBlue;
            this.btnUseFavorite.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnUseFavorite.Location = new System.Drawing.Point(654, 74);
            this.btnUseFavorite.Name = "btnUseFavorite";
            this.btnUseFavorite.Size = new System.Drawing.Size(104, 32);
            this.btnUseFavorite.TabIndex = 1;
            this.btnUseFavorite.Text = "استخدام الزوج";
            this.btnUseFavorite.UseVisualStyleBackColor = false;
            // 
            // btnDeleteFavorite
            // 
            this.btnDeleteFavorite.BackColor = System.Drawing.Color.MediumBlue;
            this.btnDeleteFavorite.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnDeleteFavorite.Location = new System.Drawing.Point(482, 74);
            this.btnDeleteFavorite.Name = "btnDeleteFavorite";
            this.btnDeleteFavorite.Size = new System.Drawing.Size(104, 32);
            this.btnDeleteFavorite.TabIndex = 2;
            this.btnDeleteFavorite.Text = "حذف الزوج";
            this.btnDeleteFavorite.UseVisualStyleBackColor = false;
            // 
            // dgvFavorites
            // 
            this.dgvFavorites.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvFavorites.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column1,
            this.Column2});
            this.dgvFavorites.Location = new System.Drawing.Point(376, 125);
            this.dgvFavorites.Name = "dgvFavorites";
            this.dgvFavorites.RowHeadersWidth = 51;
            this.dgvFavorites.RowTemplate.Height = 24;
            this.dgvFavorites.Size = new System.Drawing.Size(382, 188);
            this.dgvFavorites.TabIndex = 3;
            // 
            // Column1
            // 
            this.Column1.HeaderText = "من عملة";
            this.Column1.MinimumWidth = 6;
            this.Column1.Name = "Column1";
            this.Column1.Width = 125;
            // 
            // Column2
            // 
            this.Column2.HeaderText = "إلى عملة";
            this.Column2.MinimumWidth = 6;
            this.Column2.Name = "Column2";
            this.Column2.Width = 125;
            // 
            // lblFavoriteHint
            // 
            this.lblFavoriteHint.AutoSize = true;
            this.lblFavoriteHint.BackColor = System.Drawing.Color.AliceBlue;
            this.lblFavoriteHint.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(254)));
            this.lblFavoriteHint.ForeColor = System.Drawing.SystemColors.Desktop;
            this.lblFavoriteHint.Location = new System.Drawing.Point(538, 334);
            this.lblFavoriteHint.Name = "lblFavoriteHint";
            this.lblFavoriteHint.Size = new System.Drawing.Size(220, 20);
            this.lblFavoriteHint.TabIndex = 4;
            this.lblFavoriteHint.Text = "انقر نقرا مزدوجا لاستخدم الزوج ";
            // 
            // FavoritesControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.lblFavoriteHint);
            this.Controls.Add(this.dgvFavorites);
            this.Controls.Add(this.btnDeleteFavorite);
            this.Controls.Add(this.btnUseFavorite);
            this.Controls.Add(this.lblFavoritesTitle);
            this.Name = "FavoritesControl";
            this.Text = "FavoritesControl";
            ((System.ComponentModel.ISupportInitialize)(this.dgvFavorites)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblFavoritesTitle;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private System.Windows.Forms.Button btnUseFavorite;
        private System.Windows.Forms.Button btnDeleteFavorite;
        private System.Windows.Forms.DataGridView dgvFavorites;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column2;
        private System.Windows.Forms.Label lblFavoriteHint;
    }
}