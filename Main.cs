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
    public partial class Main : Form
    {
        public Main()
        {
            InitializeComponent();
        }

        // دالة مساعدة لتبديل الواجهات داخل mainPanel
        private void ShowScreen(UserControl screen)
        {
            pnlSidebar.Controls.Clear(); // مسح الواجهة الحالية
            screen.Dock = DockStyle.Fill; // جعل الواجهة الجديدة تملأ المساحة
            pnlSidebar.Controls.Add(screen); // إظهار الواجهة الجديدة
        }

        private void btnHome_Click(object sender, EventArgs e)
        {
            ShowScreen(new HomeControl());

        }

        private void btnFavorites_Click(object sender, EventArgs e)
        {
            ShowScreen(new FavoritesControl());

        }

        private void btnConverter_Click(object sender, EventArgs e)
        {
            ShowScreen(new ConverterControl());

        }

        private void btnRates_Click(object sender, EventArgs e)
        {
            ShowScreen(new RatesControl());

        }

        private void btnHistory_Click(object sender, EventArgs e)
        {
            ShowScreen(new HistoryControl());

        }

        private void btnMenu_Click(object sender, EventArgs e)
        {
            // ضع هذا المتغير في الأعلى خارج الدالة (تحت public partial class MainForm)
            bool isExpanded = true;

          // وهذا الكود داخل زر القائمة عند الضغط عليه مرتين
         private void btnToggle_Click(object sender, EventArgs e)
         {
            if (isExpanded)
            {
                pnlSidebar.Width = 50; // طي القائمة (إغلاق)
                isExpanded = false;
            }
            else
            {
                pnlSidebar.Width = 200; // توسيع القائمة (فتح)
                isExpanded = true;
            }
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            LoginForm login = new LoginForm();
            login.Show();
            this.Close();

        }
    }
}
