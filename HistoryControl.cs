using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace CurrencyCoverter
{
    public partial class HistoryControl : Form
    {
        public HistoryControl()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Controls.AddRange(new Control[]
            {
                title, currencyLabel, cmbAnalysisCurrency,
                fromLabel, dtpFromDate, toLabel, dtpToDate,
                show, chartHistory, lblStatistics
            });
        }

        private void LoadCurrencies()
        {
            var all = repository.LoadAll();

            if (all.Count == 0)
                return;

            foreach (string code in all.Values[all.Count - 1]
                .rates.Keys
                .Where(x => x != "USD")
                .OrderBy(x => x))
            {
                cmbAnalysisCurrency.Items.Add(code);
            }

            if (cmbAnalysisCurrency.Items.Count > 0)
                cmbAnalysisCurrency.SelectedIndex = 0;

            DateTime first = DateTime.ParseExact(
                all.Keys[0],
                "yyyy-MM-dd",
                CultureInfo.InvariantCulture);

            DateTime last = DateTime.ParseExact(
                all.Keys[all.Count - 1],
                "yyyy-MM-dd",
                CultureInfo.InvariantCulture);

            dtpFromDate.Value = first;
            dtpToDate.Value = last;

            DrawChart();
        }

        private void DrawChart()
        {
            if (cmbAnalysisCurrency.SelectedItem == null)
                return;

            if (dtpFromDate.Value.Date > dtpToDate.Value.Date)
            {
                MessageBox.Show(
                    "تاريخ البداية يجب أن يكون قبل تاريخ النهاية.");

                return;
            }

            string code = cmbAnalysisCurrency.SelectedItem.ToString();

            var all = repository.LoadAll();

            var points = all.Values.Where(x =>
            {
                DateTime d = DateTime.ParseExact(
                    x.date,
                    "yyyy-MM-dd",
                    CultureInfo.InvariantCulture);

                return d >= dtpFromDate.Value.Date &&
                       d <= dtpToDate.Value.Date &&
                       x.rates.ContainsKey(code);

            }).OrderBy(x => x.date).ToList();

            Series series = chartHistory.Series["سعر العملة"];

            series.Points.Clear();

            foreach (var item in points)
            {
                DateTime d = DateTime.ParseExact(
                    item.date,
                    "yyyy-MM-dd",
                    CultureInfo.InvariantCulture);

                series.Points.AddXY(
                    d.ToString("dd-MM"),
                    (double)item.rates[code]);
            }

            if (points.Count == 0)
            {
                lblStatistics.Text =
                    "لا توجد بيانات ضمن الفترة المحددة.";

                return;
            }

            decimal[] values = points
                .Select(x => x.rates[code])
                .ToArray();

            decimal min = values.Min();
            decimal max = values.Max();
            decimal avg = values.Average();

            lblStatistics.Text =
                "عدد الأيام: " + points.Count +
                " | الأدنى: " + min.ToString("0.0000") +
                " | الأعلى: " + max.ToString("0.0000") +
                " | المتوسط: " + avg.ToString("0.0000");
        }
    }
}
        
    

