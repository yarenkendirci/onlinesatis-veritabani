using System;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OnlineSatisOtomasyon
{
    public partial class baglan : Form
    {
        public baglan()
        {
            InitializeComponent();
        }

        private async void btnBaglan_Click(object sender, EventArgs e)
        {
            try
            {
                if (Db.BaglantiAcik())
                {
                    btnBaglan.Enabled = false;
                    lblDurum.Text = "Bağlantı AÇIK, 1 saniye sonra yönlendirileceksiniz";

                    await Task.Delay(1000);

                    AnaSayfa ana = new AnaSayfa();
                    // Ana form kapanınca uygulama tamamen kapansın
                    ana.FormClosed += (s, a) => Close();
                    Hide();
                    ana.Show();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Bağlantı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
