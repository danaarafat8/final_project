using CurrencyCoverter.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CurrencyCoverter
{
    public partial class FavoritesControl : Form
    {
        public FavoritesControl()
        {
            InitializeComponent();
            favorites = new FavoriteService();
            SetupGridAndEvents();

        }

        private readonly FavoriteService favorites;
            private readonly Action<string, string> usePair;

           

            public FavoritesControl(FavoriteService fav, Action<string, string> callback)
            {
                InitializeComponent();
                favorites = fav;
                usePair = callback;

                SetupGridAndEvents();
                LoadFavorites();
            }

            private void SetupGridAndEvents()
            {
            dgvFavorites.ReadOnly = true;
            dgvFavorites.AllowUserToAddRows = false;
            dgvFavorites.AllowUserToDeleteRows = false;
            dgvFavorites.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvFavorites.MultiSelect = false;
            dgvFavorites.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvFavorites.RowHeadersVisible = false;

                if (dgvFavorites.Columns.Count == 0)
                {
                dgvFavorites.Columns.Add("from", "من عملة");
                dgvFavorites.Columns.Add("to", "إلى عملة");
                }

            // button1 مربوط بـ button1_Click في Designer لاستخدام الزوج
            btnDeleteFavorite.Click += (s, e) => DeleteSelected(); // زر حذف المحدد
            dgvFavorites.CellDoubleClick += (s, e) => UseSelected();
            }

            private void LoadFavorites()
            {
                if (favorites == null) return;

            dgvFavorites.Rows.Clear();
                foreach (Tuple<string, string> pair in favorites.GetAll())
                {
                dgvFavorites.Rows.Add(pair.Item1, pair.Item2);
                }
            // مسح الصفوف القديمة أولاً
            dgvFavorites.Rows.Clear();

            // إضافة صف جديد لكل زوج عملات محفوظ في المفضلة
            foreach (Tuple<string, string> pair in favorites.GetAll())
            {
                dgvFavorites.Rows.Add(pair.Item1, pair.Item2);
            }

        }

        private void UseSelected()
            {
                if (dgvFavorites.CurrentRow == null)
                    return;

                string from = Convert.ToString(dgvFavorites.CurrentRow.Cells[0].Value);
                string to = Convert.ToString(dgvFavorites.CurrentRow.Cells[1].Value);

                if (usePair != null)
                    usePair(from, to);
            }

            private void DeleteSelected()
            {
                if (dgvFavorites.CurrentRow == null || favorites == null)
                    return;

                string from = Convert.ToString(dgvFavorites.CurrentRow.Cells[0].Value);
                string to = Convert.ToString(dgvFavorites.CurrentRow.Cells[1].Value);

                favorites.RemoveFavorite(from, to);
                LoadFavorites();
            }

            // زر استخدام الزوج (button1)
            private void button1_Click(object sender, EventArgs e)
            {
                UseSelected();
            }

        private void checkedListBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }

}