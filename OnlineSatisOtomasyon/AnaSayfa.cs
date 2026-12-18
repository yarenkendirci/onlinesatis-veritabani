using System;
using System.Drawing;
using System.Windows.Forms;

namespace OnlineSatisOtomasyon
{
    public class AnaSayfa : Form
    {
        public AnaSayfa()
        {
            Text = "Online Satış Otomasyonu";
            ClientSize = new Size(900, 640);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(250, 250, 250);
            Color bordo = Color.FromArgb(128, 20, 45);

            var baslik = new Label
            {
                Text = "ONLİNE SATIŞ",
                Dock = DockStyle.Top,
                Height = 90,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(28, 0, 0, 0),
                Font = new Font("Segoe UI", 26, FontStyle.Bold),
                BackColor = Color.White,
                ForeColor = bordo
            };
            var serit = new Label
            {
                Text = "Mağaza yönetim paneli",
                Dock = DockStyle.Top,
                Height = 34,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(28, 0, 0, 0),
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                BackColor = bordo,
                ForeColor = Color.White
            };

            var izgara = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 3,
                RowCount = 5,
                Padding = new Padding(20)
            };
            for (int i = 0; i < 3; i++) izgara.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3f));
            for (int i = 0; i < 5; i++) izgara.RowStyles.Add(new RowStyle(SizeType.Percent, 20));

            // Kutunun üstündeki yazı ve açacağı tablo
            string[,] kutular =
            {
                { "ÜRÜNLER", "Urun" }, { "KATEGORİLER", "Kategori" }, { "MARKALAR", "Marka" },
                { "TEDARİKÇİLER", "Tedarikci" }, { "MÜŞTERİLER", "Musteri" }, { "ADRESLER", "Adres" },
                { "ÇALIŞANLAR", "Calisan" }, { "KARGO FİRMALARI", "Kargo" }, { "SİPARİŞLER", "Siparis" },
                { "SİPARİŞ DETAYLARI", "SiparisDetay" }, { "ÖDEMELER", "Odeme" }, { "STOK HAREKETLERİ", "StokLog" },
                { "RAPORLAR", "Raporlar" }
            };

            for (int i = 0; i < kutular.GetLength(0); i++)
            {
                string yazi = kutular[i, 0];
                string tablo = kutular[i, 1];

                var buton = new Button
                {
                    Text = yazi,
                    Dock = DockStyle.Fill,
                    Margin = new Padding(8),
                    FlatStyle = FlatStyle.Flat,
                    BackColor = Color.White,
                    ForeColor = Color.FromArgb(45, 45, 45),
                    Cursor = Cursors.Hand,
                    Font = new Font("Segoe UI", 12, FontStyle.Bold)
                };
                buton.FlatAppearance.BorderColor = Color.FromArgb(225, 225, 225);
                buton.FlatAppearance.MouseOverBackColor = Color.FromArgb(248, 230, 235);
                if (tablo == "Raporlar")
                {
                    buton.BackColor = bordo;
                    buton.ForeColor = Color.White;
                    buton.FlatAppearance.MouseOverBackColor = Color.FromArgb(100, 14, 34);
                }
                buton.Click += (s, e) =>
                {
                    using (var form = new Form1(tablo, yazi)) form.ShowDialog(this);
                };

                izgara.Controls.Add(buton);
                if (tablo == "Raporlar") izgara.SetColumnSpan(buton, 3);
            }

            Controls.Add(izgara);
            Controls.Add(serit);
            Controls.Add(baslik);
        }
    }
}
