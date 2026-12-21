using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Windows.Forms;

namespace OnlineSatisOtomasyon
{
    // Yönetim paneli: özet kartları, grafikler, son siparişler ve kritik stok.
    // Tüm veriler mevcut "Listele" stored procedure'lerinden okunup C# tarafında hesaplanır.
    public class AnaSayfa : Form
    {
        // ---------------- Koyu bordo tema ----------------
        private static readonly Color Zemin = Color.FromArgb(58, 9, 20);        // sayfa arka planı
        private static readonly Color MenuZemin = Color.FromArgb(44, 6, 15);    // sol menü
        private static readonly Color KartZemin = Color.FromArgb(82, 15, 31);   // kartlar ve paneller
        private static readonly Color KartUst = Color.FromArgb(100, 20, 39);    // tablo başlıkları, çubuk zemini
        private static readonly Color Yazi = Color.FromArgb(250, 240, 243);
        private static readonly Color Gri = Color.FromArgb(214, 165, 178);
        private static readonly Color Soluk = Color.FromArgb(175, 120, 135);
        private static readonly Color Kenar = Color.FromArgb(112, 30, 50);
        private static readonly Color Uzerinde = Color.FromArgb(105, 22, 42);   // fareyle üzerine gelince
        private static readonly Color Secili = Color.FromArgb(168, 34, 64);
        private static readonly Color Vurgu = Color.FromArgb(255, 110, 145);    // pembe vurgu
        private static readonly Color Yesil = Color.FromArgb(130, 225, 160);
        private static readonly Color Mavi = Color.FromArgb(150, 195, 255);
        private static readonly Color Sari = Color.FromArgb(255, 200, 110);
        private static readonly Color Kirmizi = Color.FromArgb(255, 128, 140);
        private static readonly CultureInfo Tr = new CultureInfo("tr-TR");

        // İçerik alanı: yan menünün sağı
        private const int Genislik = 1240, Yukseklik = 760;
        private const int Sol = 248;
        private const int IcerikGenislik = Genislik - 24 - Sol;

        // Windows ikon yazı tipi (Windows 10/11'de var; yoksa ikonsuz devam edilir)
        private static readonly bool IkonVar = new Font("Segoe MDL2 Assets", 12).Name == "Segoe MDL2 Assets";

        private readonly Label lblSaat = new Label();
        private readonly Label lblDurum = new Label();
        private readonly Dictionary<string, Label> kartDeger = new Dictionary<string, Label>();
        private readonly Dictionary<string, Label> kartAlt = new Dictionary<string, Label>();
        private readonly DataGridView dgvSiparis = new DataGridView();
        private readonly DataGridView dgvKritik = new DataGridView();
        private readonly Label lblKritikYok = new Label();
        private readonly Timer saat = new Timer { Interval = 1000 };

        // Grafikler ve verileri
        private readonly Panel grfAylik = new Panel();
        private readonly Panel grfUrun = new Panel();
        private readonly Panel grfMusteri = new Panel();
        private decimal[] aylik = new decimal[12];
        private List<KeyValuePair<string, decimal>> enCokSatilan = new List<KeyValuePair<string, decimal>>();
        private List<KeyValuePair<string, decimal>> enIyiMusteri = new List<KeyValuePair<string, decimal>>();

        private Button seciliMenu;
        private Button anaSayfaButonu;
        private readonly Panel secimCizgisi = new Panel { BackColor = Color.FromArgb(255, 110, 145) };

        public AnaSayfa()
        {
            Text = "Online Satış Otomasyonu";
            ClientSize = new Size(Genislik, Yukseklik);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Zemin;
            Font = new Font("Segoe UI", 9);
            DoubleBuffered = true;

            UstSerit();
            YanMenu();
            Kartlar();
            Grafikler();
            AltPaneller();

            saat.Tick += (s, e) => SaatiYaz();
            saat.Start();
            SaatiYaz();

            Shown += (s, e) => Yenile();
        }

        // ================= GÖRÜNÜM =================

        private void UstSerit()
        {
            var serit = new Panel { Dock = DockStyle.Top, Height = 76, Width = Genislik, BackColor = Color.FromArgb(110, 16, 38) };
            var alt = new Panel { Dock = DockStyle.Top, Height = 3, BackColor = Color.FromArgb(200, 50, 80) };

            serit.Controls.Add(new Label
            {
                Text = "ONLİNE SATIŞ",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(22, 8)
            });
            serit.Controls.Add(new Label
            {
                Text = "MAĞAZA YÖNETİM PANELİ",
                ForeColor = Color.FromArgb(240, 190, 205),
                Font = new Font("Segoe UI", 8, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(26, 48)
            });

            lblSaat.ForeColor = Color.White;
            lblSaat.Font = new Font("Segoe UI", 15, FontStyle.Bold);
            lblSaat.TextAlign = ContentAlignment.MiddleRight;
            lblSaat.SetBounds(Genislik - 420, 8, 396, 32);

            lblDurum.ForeColor = Yesil;
            lblDurum.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            lblDurum.TextAlign = ContentAlignment.MiddleRight;
            lblDurum.SetBounds(Genislik - 420, 42, 396, 22);
            lblDurum.Text = "● Bağlanıyor...";

            serit.Controls.Add(lblSaat);
            serit.Controls.Add(lblDurum);
            Controls.Add(alt);
            Controls.Add(serit);
        }

        // Sol menü: grup başlıkları, ikonlu öğeler, seçim çizgisi ve çıkış
        private void YanMenu()
        {
            var menu = new Panel { BackColor = MenuZemin, Bounds = new Rectangle(0, 79, 224, Yukseklik - 79) };
            menu.Paint += (s, e) =>
            {
                using (var kalem = new Pen(Kenar))
                    e.Graphics.DrawLine(kalem, menu.Width - 1, 0, menu.Width - 1, menu.Height);
            };

            // Yazı, açacağı tablo ve ikon. Tablo boşsa grup başlığı, "-" ise Ana Sayfa.
            string[,] ogeler =
            {
                { "GENEL", "", "" },
                { "Ana Sayfa", "-", "\uE80F" },
                { "ÜRÜN", "", "" },
                { "Ürünler", "Urun", "\uE7B8" }, { "Kategoriler", "Kategori", "\uE8FD" },
                { "Markalar", "Marka", "\uE8EC" }, { "Tedarikçiler", "Tedarikci", "\uE77B" },
                { "Stok Hareketleri", "StokLog", "\uE81C" },
                { "MÜŞTERİ", "", "" },
                { "Müşteriler", "Musteri", "\uE716" }, { "Adresler", "Adres", "\uE707" },
                { "SATIŞ", "", "" },
                { "Siparişler", "Siparis", "\uE7BF" }, { "Sipariş Detayları", "SiparisDetay", "\uE8A5" },
                { "Ödemeler", "Odeme", "\uE8C7" }, { "Kargo Firmaları", "Kargo", "\uE804" },
                { "DİĞER", "", "" },
                { "Çalışanlar", "Calisan", "\uE748" }, { "Raporlar", "Raporlar", "\uE8F1" }
            };

            int y = 4;
            for (int i = 0; i < ogeler.GetLength(0); i++)
            {
                string yazi = ogeler[i, 0];
                string tablo = ogeler[i, 1];
                string ikon = ogeler[i, 2];

                if (tablo == "")
                {
                    menu.Controls.Add(new Label
                    {
                        Text = yazi,
                        ForeColor = Color.FromArgb(190, 120, 138),
                        Font = new Font("Segoe UI", 7.5f, FontStyle.Bold),
                        AutoSize = true,
                        Location = new Point(24, y + 10)
                    });
                    y += 29;
                    continue;
                }

                var buton = MenuButonu(yazi, ikon, y);
                if (tablo == "-")
                {
                    buton.Click += (s, e) => Yenile();
                    anaSayfaButonu = buton;
                }
                else
                {
                    buton.Click += (s, e) =>
                    {
                        MenuSec(buton);
                        TabloAc(tablo, yazi.ToUpper(Tr));
                    };
                }
                menu.Controls.Add(buton);
                y += 31;
            }

            menu.Controls.Add(secimCizgisi);
            MenuSec(anaSayfaButonu);

            var cikis = MenuButonu("Çıkış Yap", "\uE7E8", menu.Height - 46);
            cikis.ForeColor = Kirmizi;
            cikis.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            cikis.FlatAppearance.MouseOverBackColor = Color.FromArgb(130, 24, 42);
            cikis.Click += (s, e) =>
            {
                if (MessageBox.Show("Programdan çıkmak istiyor musunuz?", "Çıkış",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    Close();
            };
            menu.Controls.Add(cikis);
            menu.Controls.Add(new Panel { BackColor = Kenar, Bounds = new Rectangle(16, menu.Height - 54, 192, 1) });

            Controls.Add(menu);
        }

        private Button MenuButonu(string yazi, string ikon, int y)
        {
            var buton = new Button
            {
                Text = (IkonVar ? "      " : "") + yazi,
                Bounds = new Rectangle(10, y, 204, 30),
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(12, 0, 0, 0),
                FlatStyle = FlatStyle.Flat,
                BackColor = MenuZemin,
                ForeColor = Yazi,
                Font = new Font("Segoe UI", 10),
                Cursor = Cursors.Hand
            };
            buton.FlatAppearance.BorderSize = 0;
            buton.FlatAppearance.MouseOverBackColor = Uzerinde;
            buton.FlatAppearance.MouseDownBackColor = Secili;

            if (IkonVar)
            {
                var ikonEtiket = new Label
                {
                    Text = ikon,
                    Font = new Font("Segoe MDL2 Assets", 11),
                    ForeColor = Gri,
                    BackColor = Color.Transparent,
                    Bounds = new Rectangle(14, 0, 24, 30),
                    TextAlign = ContentAlignment.MiddleCenter
                };
                ikonEtiket.Click += (s, e) => buton.PerformClick();
                ikonEtiket.Cursor = Cursors.Hand;
                buton.Controls.Add(ikonEtiket);
            }
            return buton;
        }

        // Seçili menü öğesini işaretler: hafif zemin, kalın yazı, solda pembe çizgi
        private void MenuSec(Button buton)
        {
            if (buton == null) return;
            if (seciliMenu != null)
            {
                seciliMenu.BackColor = MenuZemin;
                seciliMenu.ForeColor = Yazi;
                seciliMenu.Font = new Font("Segoe UI", 10);
                seciliMenu.FlatAppearance.MouseOverBackColor = Uzerinde;
            }
            seciliMenu = buton;
            buton.BackColor = Uzerinde;
            buton.ForeColor = Color.White;
            buton.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            secimCizgisi.Bounds = new Rectangle(buton.Left, buton.Top + 5, 4, buton.Height - 10);
            secimCizgisi.BringToFront();
        }

        private void Kartlar()
        {
            // Başlık, anahtar, renk, tıklanınca açılacak tablo
            var kartlar = new[]
            {
                new { Ad = "BUGÜNKÜ CİRO", Anahtar = "bugun", Renk = Yesil, Tablo = "Odeme", Baslik = "ÖDEMELER" },
                new { Ad = "BU AYKİ CİRO", Anahtar = "ay", Renk = Mavi, Tablo = "Odeme", Baslik = "ÖDEMELER" },
                new { Ad = "TOPLAM CİRO", Anahtar = "toplam", Renk = Vurgu, Tablo = "Odeme", Baslik = "ÖDEMELER" },
                new { Ad = "EN İYİ MÜŞTERİ", Anahtar = "musteri", Renk = Sari, Tablo = "Musteri", Baslik = "MÜŞTERİLER" },
                new { Ad = "KRİTİK STOK", Anahtar = "kritik", Renk = Kirmizi, Tablo = "Urun", Baslik = "ÜRÜNLER" }
            };

            int genislik = (IcerikGenislik - 4 * 12) / 5;
            for (int i = 0; i < kartlar.Length; i++)
            {
                var k = kartlar[i];
                var kart = Kart(Sol + i * (genislik + 12), 96, genislik, 96);

                var cizgi = new Panel { BackColor = k.Renk, Bounds = new Rectangle(0, 0, 4, 96) };
                var ad = new Label
                {
                    Text = k.Ad,
                    ForeColor = Gri,
                    Font = new Font("Segoe UI", 8, FontStyle.Bold),
                    AutoSize = true,
                    Location = new Point(16, 12)
                };
                var deger = new Label
                {
                    Text = "-",
                    ForeColor = Color.White,
                    Font = new Font("Segoe UI", 18, FontStyle.Bold),
                    AutoEllipsis = true,
                    Bounds = new Rectangle(12, 30, genislik - 20, 36)
                };
                var alt = new Label
                {
                    Text = "",
                    ForeColor = Soluk,
                    Font = new Font("Segoe UI", 8),
                    AutoSize = true,
                    Location = new Point(16, 70)
                };
                kart.Controls.AddRange(new Control[] { cizgi, ad, deger, alt });
                kartDeger[k.Anahtar] = deger;
                kartAlt[k.Anahtar] = alt;

                string tablo = k.Tablo, baslik = k.Baslik;
                foreach (Control c in new Control[] { kart, cizgi, ad, deger, alt })
                {
                    c.Cursor = Cursors.Hand;
                    c.Click += (s, e) => TabloAc(tablo, baslik);
                }
                Controls.Add(kart);
            }
        }

        private void Grafikler()
        {
            int genislik = (IcerikGenislik - 2 * 12) / 3, y = 204, h = 236;
            var basliklar = new[]
            {
                new { Baslik = "Aylık Satışlar", Aciklama = "Bu yıl, aylara göre ciro (₺)", Grafik = grfAylik },
                new { Baslik = "En Çok Satılan", Aciklama = "Ürünler, satış adedi", Grafik = grfUrun },
                new { Baslik = "En İyi Müşteriler", Aciklama = "Toplam alışveriş tutarı (₺)", Grafik = grfMusteri }
            };
            for (int i = 0; i < 3; i++)
            {
                var kart = Kart(Sol + i * (genislik + 12), y, genislik, h);
                kart.Controls.Add(PanelBasligi(basliklar[i].Baslik, basliklar[i].Aciklama));
                Panel g = basliklar[i].Grafik;
                g.SetBounds(14, 56, genislik - 28, h - 68);
                g.BackColor = KartZemin;
                kart.Controls.Add(g);
                Controls.Add(kart);
            }

            grfAylik.Paint += (s, e) => SutunCiz(e.Graphics, grfAylik);
            grfUrun.Paint += (s, e) => CubukCiz(e.Graphics, grfUrun, enCokSatilan, Mavi, "N0");
            grfMusteri.Paint += (s, e) => CubukCiz(e.Graphics, grfMusteri, enIyiMusteri, Sari, "N0");
        }

        private void AltPaneller()
        {
            int y = 452, h = Yukseklik - y - 16;
            int solGenislik = 560;

            var sol = Kart(Sol, y, solGenislik, h);
            sol.Controls.Add(PanelBasligi("Son Siparişler", "En yeni 8 sipariş"));
            Tablo(dgvSiparis, sol);
            dgvSiparis.CellFormatting += DurumRengi;
            dgvSiparis.CellDoubleClick += (s, e) => TabloAc("Siparis", "SİPARİŞLER");
            Controls.Add(sol);

            int sagX = Sol + solGenislik + 12;
            var sag = Kart(sagX, y, Sol + IcerikGenislik - sagX, h);
            sag.Controls.Add(PanelBasligi("Kritik Stoktaki Ürünler", "Stoğu 10'un altına düşenler"));
            Tablo(dgvKritik, sag);

            lblKritikYok.Text = "Kritik stokta ürün yok ✓";
            lblKritikYok.ForeColor = Yesil;
            lblKritikYok.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            lblKritikYok.TextAlign = ContentAlignment.MiddleCenter;
            lblKritikYok.SetBounds(16, 120, sag.Width - 32, 40);
            lblKritikYok.Visible = false;
            sag.Controls.Add(lblKritikYok);
            lblKritikYok.BringToFront();
            Controls.Add(sag);
        }

        private static Panel Kart(int x, int y, int genislik, int yukseklik)
        {
            var kart = new Panel { BackColor = KartZemin, Bounds = new Rectangle(x, y, genislik, yukseklik) };
            kart.Paint += (s, e) =>
            {
                using (var kalem = new Pen(Kenar))
                    e.Graphics.DrawRectangle(kalem, 0, 0, kart.Width - 1, kart.Height - 1);
            };
            return kart;
        }

        private static Control PanelBasligi(string baslik, string aciklama)
        {
            var p = new Panel { Bounds = new Rectangle(1, 1, 600, 50), BackColor = Color.Transparent };
            p.Controls.Add(new Label
            {
                Text = baslik,
                ForeColor = Yazi,
                Font = new Font("Segoe UI", 11.5f, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(14, 8)
            });
            p.Controls.Add(new Label
            {
                Text = aciklama,
                ForeColor = Soluk,
                Font = new Font("Segoe UI", 8.5f),
                AutoSize = true,
                Location = new Point(16, 30)
            });
            return p;
        }

        private static void Tablo(DataGridView dgv, Panel kap)
        {
            dgv.SetBounds(14, 56, kap.Width - 28, kap.Height - 68);
            dgv.ReadOnly = true;
            dgv.ScrollBars = ScrollBars.Vertical;
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToResizeRows = false;
            dgv.RowHeadersVisible = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.BackgroundColor = KartZemin;
            dgv.BorderStyle = BorderStyle.None;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.GridColor = Kenar;
            dgv.EnableHeadersVisualStyles = false;
            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgv.ColumnHeadersHeight = 30;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = KartUst;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Gri;
            dgv.ColumnHeadersDefaultCellStyle.SelectionBackColor = KartUst;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 8.5f, FontStyle.Bold);
            dgv.ColumnHeadersDefaultCellStyle.Padding = new Padding(6, 0, 6, 0);
            dgv.RowTemplate.Height = 27;
            dgv.DefaultCellStyle.BackColor = KartZemin;
            dgv.DefaultCellStyle.ForeColor = Yazi;
            dgv.DefaultCellStyle.Padding = new Padding(6, 0, 6, 0);
            dgv.DefaultCellStyle.SelectionBackColor = Secili;
            dgv.DefaultCellStyle.SelectionForeColor = Color.White;
            dgv.DataBindingComplete += (s, e) => dgv.ClearSelection();
            kap.Controls.Add(dgv);
        }

        // Sipariş durumunu renkli yazar
        private void DurumRengi(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvSiparis.Columns[e.ColumnIndex].Name != "Durum" || e.Value == null) return;
            string durum = e.Value.ToString().ToLower(Tr);
            Color renk = durum.Contains("teslim") ? Yesil : durum.Contains("kargo") ? Mavi : Sari;
            e.CellStyle.ForeColor = renk;
            e.CellStyle.SelectionForeColor = renk;
            e.CellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
        }

        // ================= GRAFİKLER =================

        // Aylık satışlar: 12 aylık sütun grafik
        private void SutunCiz(Graphics g, Panel p)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            string[] aylar = { "Oca", "Şub", "Mar", "Nis", "May", "Haz", "Tem", "Ağu", "Eyl", "Eki", "Kas", "Ara" };
            decimal enBuyuk = 0;
            foreach (decimal d in aylik) if (d > enBuyuk) enBuyuk = d;

            int altBosluk = 20, ustBosluk = 18;
            int alan = p.Height - altBosluk - ustBosluk;
            float aralik = p.Width / 12f;
            float sutun = aralik * 0.55f;
            var kucuk = new Font("Segoe UI", 7.5f);
            var kalin = new Font("Segoe UI", 7.5f, FontStyle.Bold);

            using (var kalem = new Pen(Kenar))
                g.DrawLine(kalem, 0, p.Height - altBosluk, p.Width, p.Height - altBosluk);

            for (int i = 0; i < 12; i++)
            {
                float x = i * aralik + (aralik - sutun) / 2;
                var ayAlani = new Rectangle((int)(i * aralik), p.Height - altBosluk + 2, (int)aralik, altBosluk - 2);
                TextRenderer.DrawText(g, aylar[i], kucuk, ayAlani, i == DateTime.Now.Month - 1 ? Yazi : Soluk,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);

                if (aylik[i] <= 0 || enBuyuk <= 0) continue;
                float boy = Math.Max(3, (float)(alan * (aylik[i] / enBuyuk)));
                float ust = p.Height - altBosluk - boy;
                using (var firca = new LinearGradientBrush(new RectangleF(x, ust, sutun, boy + 1),
                           Vurgu, Color.FromArgb(190, 50, 85), LinearGradientMode.Vertical))
                    g.FillRectangle(firca, x, ust, sutun, boy);

                // Değer yazısı sütunun üstünde, panelden taşmayacak şekilde
                int yaziGenislik = 56;
                int yaziX = (int)(x + sutun / 2) - yaziGenislik / 2;
                yaziX = Math.Max(0, Math.Min(p.Width - yaziGenislik, yaziX));
                var degerAlani = new Rectangle(yaziX, (int)ust - 16, yaziGenislik, 14);
                TextRenderer.DrawText(g, aylik[i].ToString("N0", Tr), kalin, degerAlani, Yazi,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.Bottom);
            }
        }

        // Yatay çubuk grafik (en çok satılan, en iyi müşteriler)
        private void CubukCiz(Graphics g, Panel p, List<KeyValuePair<string, decimal>> veri, Color renk, string bicim)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            if (veri.Count == 0)
            {
                TextRenderer.DrawText(g, "Henüz veri yok", Font, p.ClientRectangle, Soluk,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                return;
            }

            decimal enBuyuk = veri[0].Value <= 0 ? 1 : veri[0].Value;
            int adGenislik = 96, degerGenislik = 58;
            int cubukAlani = p.Width - adGenislik - degerGenislik - 8;
            int satir = Math.Min(32, p.Height / veri.Count);
            var kucuk = new Font("Segoe UI", 8.5f);
            var kalin = new Font("Segoe UI", 8.5f, FontStyle.Bold);

            for (int i = 0; i < veri.Count; i++)
            {
                int y = i * satir;
                int boy = Math.Max(4, (int)(cubukAlani * (veri[i].Value / enBuyuk)));
                TextRenderer.DrawText(g, veri[i].Key, kucuk, new Rectangle(0, y, adGenislik - 4, satir), Yazi,
                    TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);

                using (var zemin = new SolidBrush(KartUst))
                    g.FillRectangle(zemin, adGenislik, y + satir / 2 - 6, cubukAlani, 12);
                using (var firca = new SolidBrush(renk))
                    g.FillRectangle(firca, adGenislik, y + satir / 2 - 6, boy, 12);

                TextRenderer.DrawText(g, veri[i].Value.ToString(bicim, Tr), kalin,
                    new Rectangle(adGenislik + cubukAlani + 4, y, degerGenislik, satir), Yazi,
                    TextFormatFlags.VerticalCenter | TextFormatFlags.Right);
            }
        }

        // ================= VERİLER =================

        private void SaatiYaz()
        {
            lblSaat.Text = DateTime.Now.ToString("dd MMMM yyyy  •  HH:mm:ss", Tr);
        }

        // Bir tabloyu açar, kapanınca ana sayfayı yeniler
        private void TabloAc(string tablo, string baslik)
        {
            using (var form = new Form1(tablo, baslik)) form.ShowDialog(this);
            MenuSec(anaSayfaButonu);
            Yenile();
        }

        // Kartları, grafikleri ve listeleri stored procedure'lerden yeniden doldurur
        private void Yenile()
        {
            try
            {
                DataTable urunler = Db.Tablo("sp_UrunListele");
                DataTable musteriler = Db.Tablo("sp_MusteriListele");
                DataTable siparisler = Db.Tablo("sp_SiparisListele");
                DataTable detaylar = Db.Tablo("sp_SiparisDetayListele");
                DataTable odemeler = Db.Tablo("sp_OdemeListele");

                // Adlar: müşteri ve ürün numarasından isim
                var musteriAdi = new Dictionary<int, string>();
                foreach (DataRow r in musteriler.Rows)
                    musteriAdi[Convert.ToInt32(r["MusteriID"])] = r["Ad"] + " " + r["Soyad"];
                var urunAdi = new Dictionary<int, string>();
                foreach (DataRow r in urunler.Rows)
                    urunAdi[Convert.ToInt32(r["UrunID"])] = Convert.ToString(r["UrunAdi"]);
                var siparisMusteri = new Dictionary<int, int>();
                foreach (DataRow r in siparisler.Rows)
                    siparisMusteri[Convert.ToInt32(r["SiparisID"])] = Convert.ToInt32(r["MusteriID"]);

                // Ciro: bugün, bu ay, toplam, aylık dağılım, sipariş ve müşteri başına
                DateTime bugun = DateTime.Today;
                decimal ciroBugun = 0, ciroAy = 0, ciroToplam = 0;
                int adetBugun = 0, adetAy = 0;
                aylik = new decimal[12];
                var siparisTutari = new Dictionary<int, decimal>();
                var musteriTutari = new Dictionary<int, decimal>();
                foreach (DataRow r in odemeler.Rows)
                {
                    decimal tutar = Convert.ToDecimal(r["Tutar"]);
                    DateTime tarih = Convert.ToDateTime(r["OdemeTarihi"]);
                    int siparisId = Convert.ToInt32(r["SiparisID"]);

                    ciroToplam += tutar;
                    if (tarih.Date == bugun) { ciroBugun += tutar; adetBugun++; }
                    if (tarih.Year == bugun.Year && tarih.Month == bugun.Month) { ciroAy += tutar; adetAy++; }
                    if (tarih.Year == bugun.Year) aylik[tarih.Month - 1] += tutar;

                    Ekle(siparisTutari, siparisId, tutar);
                    int musteriId;
                    if (siparisMusteri.TryGetValue(siparisId, out musteriId)) Ekle(musteriTutari, musteriId, tutar);
                }

                // En çok satılan ürünler (adet)
                var urunAdet = new Dictionary<int, decimal>();
                foreach (DataRow r in detaylar.Rows)
                    Ekle(urunAdet, Convert.ToInt32(r["UrunID"]), Convert.ToDecimal(r["Adet"]));
                enCokSatilan = IlkBes(urunAdet, urunAdi);
                enIyiMusteri = IlkBes(musteriTutari, musteriAdi);

                // Kritik stok
                var kritikTablo = new DataTable();
                kritikTablo.Columns.Add("Ürün");
                kritikTablo.Columns.Add("Fiyat (₺)");
                kritikTablo.Columns.Add("Stok", typeof(int));
                foreach (DataRow r in urunler.Rows)
                {
                    int stok = Convert.ToInt32(r["Stok"]);
                    if (stok < 10)
                        kritikTablo.Rows.Add(r["UrunAdi"], Convert.ToDecimal(r["Fiyat"]).ToString("N2", Tr), stok);
                }

                // Kartlar
                kartDeger["bugun"].Text = ciroBugun.ToString("N0", Tr) + " ₺";
                kartAlt["bugun"].Text = adetBugun + " ödeme bugün";
                kartDeger["ay"].Text = ciroAy.ToString("N0", Tr) + " ₺";
                kartAlt["ay"].Text = adetAy + " ödeme bu ay";
                kartDeger["toplam"].Text = ciroToplam.ToString("N0", Tr) + " ₺";
                kartAlt["toplam"].Text = odemeler.Rows.Count + " ödeme, " + siparisler.Rows.Count + " sipariş";
                if (enIyiMusteri.Count > 0)
                {
                    kartDeger["musteri"].Text = enIyiMusteri[0].Key;
                    kartAlt["musteri"].Text = "toplam " + enIyiMusteri[0].Value.ToString("N0", Tr) + " ₺";
                }
                else
                {
                    kartDeger["musteri"].Text = "-";
                    kartAlt["musteri"].Text = "henüz ödeme yok";
                }
                kartDeger["kritik"].Text = kritikTablo.Rows.Count.ToString();
                kartAlt["kritik"].Text = "ürün kritik seviyede";

                // Son siparişler (tarihe göre en yeni 8)
                DataView sirali = siparisler.DefaultView;
                sirali.Sort = "Tarih DESC";
                var son = new DataTable();
                son.Columns.Add("No", typeof(int));
                son.Columns.Add("Tarih");
                son.Columns.Add("Müşteri");
                son.Columns.Add("Tutar (₺)");
                son.Columns.Add("Durum");
                for (int i = 0; i < sirali.Count && i < 8; i++)
                {
                    DataRowView r = sirali[i];
                    int sid = Convert.ToInt32(r["SiparisID"]);
                    int mid = Convert.ToInt32(r["MusteriID"]);
                    decimal tutar;
                    siparisTutari.TryGetValue(sid, out tutar);
                    son.Rows.Add(sid,
                        Convert.ToDateTime(r["Tarih"]).ToString("dd.MM.yyyy HH:mm"),
                        musteriAdi.ContainsKey(mid) ? musteriAdi[mid] : mid.ToString(),
                        tutar.ToString("N2", Tr),
                        r["Durum"]);
                }

                dgvSiparis.DataSource = son;
                if (dgvSiparis.Columns.Contains("No")) dgvSiparis.Columns["No"].FillWeight = 40;
                dgvKritik.DataSource = kritikTablo;
                if (dgvKritik.Columns.Contains("Stok"))
                {
                    dgvKritik.Columns["Stok"].DefaultCellStyle.ForeColor = Kirmizi;
                    dgvKritik.Columns["Stok"].DefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
                }
                lblKritikYok.Visible = kritikTablo.Rows.Count == 0;
                dgvSiparis.ClearSelection();
                dgvKritik.ClearSelection();

                grfAylik.Invalidate();
                grfUrun.Invalidate();
                grfMusteri.Invalidate();

                lblDurum.Text = "● OnlineSatis veritabanına bağlı";
                lblDurum.ForeColor = Yesil;
            }
            catch (Exception ex)
            {
                lblDurum.Text = "● Bağlantı hatası";
                lblDurum.ForeColor = Kirmizi;
                MessageBox.Show("Hata = " + ex.Message, "Ana Sayfa", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static void Ekle(Dictionary<int, decimal> sozluk, int anahtar, decimal deger)
        {
            decimal eski;
            sozluk.TryGetValue(anahtar, out eski);
            sozluk[anahtar] = eski + deger;
        }

        // En büyük 5 değeri adlarıyla birlikte, büyükten küçüğe döndürür
        private static List<KeyValuePair<string, decimal>> IlkBes(Dictionary<int, decimal> veri, Dictionary<int, string> adlar)
        {
            var liste = new List<KeyValuePair<string, decimal>>();
            foreach (var kv in veri)
                liste.Add(new KeyValuePair<string, decimal>(adlar.ContainsKey(kv.Key) ? adlar[kv.Key] : kv.Key.ToString(), kv.Value));
            liste.Sort((a, b) => b.Value.CompareTo(a.Value));
            if (liste.Count > 5) liste.RemoveRange(5, liste.Count - 5);
            return liste;
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            saat.Stop();
            base.OnFormClosed(e);
        }
    }
}
