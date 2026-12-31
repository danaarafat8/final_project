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
    
        public partial class ConverterControl : Form
        {
            private readonly IRateRepository repository;
            private readonly CurrencyConverter converter;
            private readonly FavoriteService favorites;

            public ConverterControl()
            {
                InitializeComponent();
                // تهيئة افتراضية في حال فتح الشاشة بدون تمرير بيانات
                repository = new JsonRateRepository("Data");
                converter = new CurrencyConverter();
                favorites = new FavoriteService();
                SetupEvents();
                LoadCurrencies();
            }

            public ConverterControl(
                IRateRepository repo,
                CurrencyConverter service,
                FavoriteService fav,
                string from = null,
                string to = null)
            {
                InitializeComponent();
                repository = repo;
                converter = service;
                favorites = fav;

                SetupEvents();
                LoadCurrencies();

                if (from != null && cmbFrom.Items.Contains(from))
                    cmbFrom.SelectedItem = from;

                if (to != null && cmbTo.Items.Contains(to))
                    cmbTo.SelectedItem = to;

                Recalculate();
            }

            private void SetupEvents()
            {
                txtResult.ReadOnly = true;
                if (string.IsNullOrWhiteSpace(textBox1.Text))
                    textBox1.Text = "1";

                // ربط الأزرار الموجودة في التصميم
                button1.Click += (s, e) => AddFavorite();     // زر إضافة للمفضلة
                button2.Click += (s, e) => Recalculate();     // زر تحويل
                                                              // button3 مربوط مسبقاً بـ button3_Click في Designer للتبديل

                cmbFrom.SelectedIndexChanged += (s, e) => Recalculate();
                cmbTo.SelectedIndexChanged += (s, e) => Recalculate();
                textBox1.TextChanged += (s, e) => Recalculate();
            }

            private RateData Latest()
            {
                if (repository == null) return null;
                var all = repository.LoadAll();
                return all.Count == 0 ? null : all.Values[all.Count - 1];
            }

            private void LoadCurrencies()
            {
                RateData latest = Latest();

                if (latest == null)
                {
                    lblLatestDate.Text = "لا توجد أسعار. أضيفي ملفات JSON أولاً.";
                    return;
                }

                cmbFrom.Items.Clear();
                cmbTo.Items.Clear();

                foreach (string code in latest.Rates.Keys.OrderBy(x => x))
                {
                    cmbFrom.Items.Add(code);
                    cmbTo.Items.Add(code);
                }

                if (cmbFrom.Items.Count > 0)
                {
                    cmbFrom.SelectedItem = cmbFrom.Items.Contains("USD") ? "USD" : cmbFrom.Items[0];
                    cmbTo.SelectedItem = cmbTo.Items.Contains("ILS") ? "ILS" : cmbTo.Items[0];
                }

                DateTime d = DateTime.ParseExact(
                    latest.Date,
                    "yyyy-MM-dd",
                    CultureInfo.InvariantCulture);

                lblLatestDate.Text = "أحدث تاريخ للأسعار: " + d.ToString("dd-MM-yyyy");
            }

            private void Recalculate()
            {
                RateData latest = Latest();
                decimal amount;

                if (latest == null ||
                    cmbFrom.SelectedItem == null ||
                    cmbTo.SelectedItem == null ||
                    !decimal.TryParse(
                        textBox1.Text,
                        NumberStyles.Number,
                        CultureInfo.InvariantCulture,
                        out amount) ||
                    amount < 0)
                {
                    txtResult.Text = "";
                    return;
                }

                try
                {
                    string from = cmbFrom.SelectedItem.ToString();
                    string to = cmbTo.SelectedItem.ToString();

                    decimal result = converter.Convert(amount, from, to, latest);
                    txtResult.Text = result.ToString("0.0000");
                }
                catch
                {
                    txtResult.Text = "";
                }
            }

            private void AddFavorite()
            {
                if (cmbFrom.SelectedItem == null || cmbTo.SelectedItem == null)
                    return;

                bool added = favorites.AddFavorite(
                    cmbFrom.SelectedItem.ToString(),
                    cmbTo.SelectedItem.ToString());

                MessageBox.Show(
                    added
                    ? "تمت إضافة زوج العملات للمفضلة."
                    : "هذا الزوج موجود مسبقاً في المفضلة.");
            }

            // زر تبديل العملات (button3)
            private void button3_Click(object sender, EventArgs e)
            {
                object old = cmbFrom.SelectedItem;
                cmbFrom.SelectedItem = cmbTo.SelectedItem;
                cmbTo.SelectedItem = old;
                Recalculate();
            }

            private void label5_Click(object sender, EventArgs e) { }
            private void label2_Click(object sender, EventArgs e) { }
            private void cmbTo_SelectedIndexChanged(object sender, EventArgs e) { }
            private void lblConvertTitle_Click(object sender, EventArgs e) { }
        }
    

}
