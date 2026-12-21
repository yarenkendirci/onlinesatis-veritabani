using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace OnlineSatisOtomasyon
{
    public partial class Form1 : Form
    {
        // Ekrandaki kutular (yazı kutusu ya da açılır liste). İlk kutu her zaman ID kutusudur.
        private readonly List<Control> kutular = new List<Control>();

        // Tablodaki tüm satırlar; arama bunların içinden süzer
        private DataTable tumSatirlar = new DataTable();
        private readonly TextBox txtAra = new TextBox();
        private static readonly CultureInfo Tr = new CultureInfo("tr-TR");

        // Bir alanın (stored procedure parametresinin) adı ve tipi
        private class Alan
        {
            public string Ad;
            public Type Tip;
            public Alan(string ad, Type tip) { Ad = ad; Tip = tip; }
        }

        // Her tablonun Güncelle procedure'ündeki parametreler, sırasıyla.
        // İlk alan tablonun ID'sidir. Ekle procedure'ü ID hariç aynı parametreleri,
        // Sil procedure'ü sadece ID'yi alır. Adlar crud.storedprocedure.sql ile birebir aynıdır.
        private static readonly Dictionary<string, Alan[]> Alanlar = new Dictionary<string, Alan[]>
        {
            { "Kategori", new[] { new Alan("KategoriID", typeof(int)), new Alan("KategoriAdi", typeof(string)) } },
            { "Marka", new[] { new Alan("MarkaID", typeof(int)), new Alan("MarkaAdi", typeof(string)) } },
            { "Tedarikci", new[] { new Alan("TedarikciID", typeof(int)), new Alan("FirmaAdi", typeof(string)),
                new Alan("Telefon", typeof(string)), new Alan("Email", typeof(string)) } },
            { "Musteri", new[] { new Alan("MusteriID", typeof(int)), new Alan("Ad", typeof(string)),
                new Alan("Soyad", typeof(string)), new Alan("Email", typeof(string)), new Alan("Telefon", typeof(string)) } },
            { "Urun", new[] { new Alan("UrunID", typeof(int)), new Alan("UrunAdi", typeof(string)),
                new Alan("Fiyat", typeof(decimal)), new Alan("Stok", typeof(int)), new Alan("KategoriID", typeof(int)),
                new Alan("MarkaID", typeof(int)), new Alan("TedarikciID", typeof(int)) } },
            { "Adres", new[] { new Alan("AdresID", typeof(int)), new Alan("MusteriID", typeof(int)),
                new Alan("Sehir", typeof(string)), new Alan("Ilce", typeof(string)), new Alan("AcikAdres", typeof(string)) } },
            { "Calisan", new[] { new Alan("CalisanID", typeof(int)), new Alan("Ad", typeof(string)),
                new Alan("Soyad", typeof(string)), new Alan("Gorev", typeof(string)), new Alan("IseGirisTarihi", typeof(DateTime)) } },
            { "Kargo", new[] { new Alan("KargoID", typeof(int)), new Alan("FirmaAdi", typeof(string)),
                new Alan("Ucret", typeof(decimal)) } },
            { "Siparis", new[] { new Alan("SiparisID", typeof(int)), new Alan("MusteriID", typeof(int)),
                new Alan("CalisanID", typeof(int)), new Alan("AdresID", typeof(int)), new Alan("KargoID", typeof(int)),
                new Alan("Tarih", typeof(DateTime)), new Alan("Durum", typeof(string)) } },
            { "SiparisDetay", new[] { new Alan("DetayID", typeof(int)), new Alan("SiparisID", typeof(int)),
                new Alan("UrunID", typeof(int)), new Alan("Adet", typeof(int)), new Alan("BirimFiyat", typeof(decimal)) } },
            { "Odeme", new[] { new Alan("OdemeID", typeof(int)), new Alan("SiparisID", typeof(int)),
                new Alan("OdemeTuru", typeof(string)), new Alan("Tutar", typeof(decimal)), new Alan("OdemeTarihi", typeof(DateTime)) } },
            { "StokLog", new[] { new Alan("LogID", typeof(int)), new Alan("UrunID", typeof(int)),
                new Alan("Islem", typeof(string)), new Alan("EskiDeger", typeof(decimal)), new Alan("YeniDeger", typeof(decimal)),
                new Alan("LogTarihi", typeof(DateTime)) } }
        };

        // Seçili tablonun alanları
        private Alan[] SeciliAlanlar
        {
            get { return Alanlar[cboTablo.Text]; }
        }

        // Bir ID'nin hangi tablodan seçileceği ve listede hangi alanların görüneceği
        private static readonly Dictionary<string, string[]> Baglantilar =
            new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase)
        {
            { "KategoriID", new[] { "Kategori", "KategoriAdi" } },
            { "MarkaID", new[] { "Marka", "MarkaAdi" } },
            { "TedarikciID", new[] { "Tedarikci", "FirmaAdi" } },
            { "MusteriID", new[] { "Musteri", "Ad", "Soyad" } },
            { "AdresID", new[] { "Adres", "Sehir", "Ilce", "AcikAdres" } },
            { "CalisanID", new[] { "Calisan", "Ad", "Soyad" } },
            { "KargoID", new[] { "Kargo", "FirmaAdi" } },
            { "SiparisID", new[] { "Siparis", "SiparisID", "Tarih" } },
            { "UrunID", new[] { "Urun", "UrunAdi" } }
        };

        // Açılır listedeki bir seçenek: arkada ID, ekranda yazı
        private class Secenek
        {
            public int Id;
            public string Yazi;
            public override string ToString() { return Yazi; }
        }

        public Form1()
        {
            InitializeComponent();
            Susle();

            cboTablo.Items.AddRange(new object[] {
                "Urun", "Kategori", "Marka", "Tedarikci", "Musteri", "Adres",
                "Calisan", "Kargo", "Siparis", "SiparisDetay", "Odeme", "StokLog" });

            cboRapor.Items.AddRange(new object[] {
                "EnPahaliUrun", "EnUcuzUrun", "EnCokSatilanUrun",
                "EnCokUrunAlanMusteri", "KategoriSatis" });

            cboRapor.SelectedIndex = 0;
            cboTablo.SelectedIndex = 0;
        }

        // Ana sayfadan gelince seçilen tabloyu açar
        public Form1(string tablo, string baslik) : this()
        {
            Text = baslik;
            lblBaslik.Text = baslik;
            if (tablo == "Raporlar")
                Shown += (s, e) => btnRapor_Click(s, e);
            else
                cboTablo.SelectedItem = tablo;
        }

        private readonly Label lblBaslik = new Label();

        // Ekranın görünüşü: bordo-beyaz mağaza teması
        private void Susle()
        {
            Color bordo = Color.FromArgb(128, 20, 45);
            Color yazi = Color.FromArgb(45, 45, 45);

            BackColor = Color.White;
            Font = new Font("Segoe UI", 9);

            // Başlığa yer açmak için her şeyi 70 piksel aşağı kaydır
            ClientSize = new Size(ClientSize.Width, ClientSize.Height + 70);
            dgvVeriler.Height -= 70;
            foreach (Control c in Controls) c.Top += 70;

            lblBaslik.Text = "ONLİNE SATIŞ";
            lblBaslik.SetBounds(0, 0, ClientSize.Width, 56);
            lblBaslik.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblBaslik.TextAlign = ContentAlignment.MiddleLeft;
            lblBaslik.Padding = new Padding(16, 0, 0, 0);
            lblBaslik.Font = new Font("Segoe UI", 18, FontStyle.Bold);
            lblBaslik.ForeColor = Color.White;
            lblBaslik.BackColor = bordo;
            Controls.Add(lblBaslik);

            var cizgi = new Panel { BackColor = Color.FromArgb(90, 12, 30) };
            cizgi.SetBounds(0, 56, ClientSize.Width, 4);
            cizgi.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            Controls.Add(cizgi);

            Color koyu = Color.FromArgb(51, 65, 85);
            Color acik = Color.FromArgb(241, 243, 246);

            Boya(btnEkle, bordo, Color.White);
            Boya(btnGuncelle, koyu, Color.White);
            Boya(btnSil, Color.FromArgb(200, 45, 55), Color.White);
            Boya(btnListele, acik, koyu);
            Boya(btnTemizle, acik, koyu);
            Boya(btnRapor, bordo, Color.White);

            // Butonları diz: üstte geniş Ekle, altında ikişerli
            int x = pnlAlanlar.Left, y = pnlAlanlar.Bottom + 14;
            int tam = pnlAlanlar.Width, yarim = (tam - 10) / 2;
            btnEkle.SetBounds(x, y, tam, 44);
            btnGuncelle.SetBounds(x, y + 54, yarim, 44);
            btnSil.SetBounds(x + yarim + 10, y + 54, yarim, 44);
            btnListele.SetBounds(x, y + 108, yarim, 44);
            btnTemizle.SetBounds(x + yarim + 10, y + 108, yarim, 44);
            ClientSize = new Size(ClientSize.Width, Math.Max(ClientSize.Height, btnListele.Bottom + 20));

            dgvVeriler.BackgroundColor = Color.White;
            dgvVeriler.BorderStyle = BorderStyle.None;
            dgvVeriler.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvVeriler.GridColor = Color.FromArgb(230, 230, 230);
            dgvVeriler.RowHeadersVisible = false;
            dgvVeriler.EnableHeadersVisualStyles = false;
            dgvVeriler.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvVeriler.ColumnHeadersDefaultCellStyle.BackColor = bordo;
            dgvVeriler.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvVeriler.ColumnHeadersDefaultCellStyle.SelectionBackColor = bordo;
            dgvVeriler.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.White;
            dgvVeriler.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            dgvVeriler.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvVeriler.ColumnHeadersHeight = 40;
            dgvVeriler.RowTemplate.Height = 34;
            dgvVeriler.DefaultCellStyle.ForeColor = yazi;
            dgvVeriler.DefaultCellStyle.SelectionBackColor = Color.FromArgb(244, 214, 222);
            dgvVeriler.DefaultCellStyle.SelectionForeColor = Color.Black;
            dgvVeriler.DefaultCellStyle.Padding = new Padding(8, 0, 8, 0);
            dgvVeriler.ColumnHeadersDefaultCellStyle.Padding = new Padding(8, 0, 8, 0);
            dgvVeriler.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 246, 247);
            // Sütun başlıklarını Türkçe göster
            dgvVeriler.DataBindingComplete += (s, e) =>
            {
                foreach (DataGridViewColumn sutun in dgvVeriler.Columns)
                    sutun.HeaderText = TurkceAd(sutun.Name);
                KritikStokBoya();
            };

            // Arama kutusu: tablonun hemen üstünde
            dgvVeriler.Top += 44;
            dgvVeriler.Height -= 44;
            var lblAra = new Label { Text = "Ara", AutoSize = true, Font = new Font("Segoe UI", 10, FontStyle.Bold) };
            lblAra.Location = new Point(dgvVeriler.Left, dgvVeriler.Top - 34);
            txtAra.SetBounds(dgvVeriler.Left + 45, dgvVeriler.Top - 38, 320, 28);
            txtAra.Font = new Font("Segoe UI", 11);
            txtAra.BorderStyle = BorderStyle.FixedSingle;
            txtAra.TextChanged += (s, e) => Suz();
            Controls.Add(lblAra);
            Controls.Add(txtAra);

        }

        // Veritabanındaki adların ekranda görünecek hali
        private static readonly Dictionary<string, string> Adlar =
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            { "UrunID", "Ürün No" }, { "UrunAdi", "Ürün Adı" }, { "Fiyat", "Fiyat (TL)" }, { "Stok", "Stok" },
            { "KategoriID", "Kategori No" }, { "KategoriAdi", "Kategori Adı" }, { "MarkaID", "Marka No" },
            { "MarkaAdi", "Marka Adı" }, { "TedarikciID", "Tedarikçi No" }, { "FirmaAdi", "Firma Adı" },
            { "Telefon", "Telefon" }, { "Email", "E-posta" }, { "MusteriID", "Müşteri No" }, { "Ad", "Ad" },
            { "Soyad", "Soyad" }, { "AdresID", "Adres No" }, { "Sehir", "Şehir" }, { "Ilce", "İlçe" },
            { "AcikAdres", "Açık Adres" }, { "CalisanID", "Çalışan No" }, { "Gorev", "Görev" },
            { "IseGirisTarihi", "İşe Giriş" }, { "KargoID", "Kargo No" }, { "Ucret", "Ücret (TL)" },
            { "SiparisID", "Sipariş No" }, { "Tarih", "Tarih" }, { "Durum", "Durum" }, { "DetayID", "Detay No" },
            { "Adet", "Adet" }, { "BirimFiyat", "Birim Fiyat" }, { "OdemeID", "Ödeme No" },
            { "OdemeTuru", "Ödeme Türü" }, { "Tutar", "Tutar (TL)" }, { "OdemeTarihi", "Ödeme Tarihi" },
            { "LogID", "Kayıt No" }, { "Islem", "İşlem" }, { "EskiDeger", "Eski Değer" },
            { "YeniDeger", "Yeni Değer" }, { "LogTarihi", "Kayıt Tarihi" },
            { "ToplamAdet", "Toplam Adet" }, { "ToplamSatis", "Toplam Satış" }
        };

        private static string TurkceAd(string ad)
        {
            string sonuc;
            return Adlar.TryGetValue(ad, out sonuc) ? sonuc : ad;
        }

        private void Boya(Button buton, Color zemin, Color yazi)
        {
            buton.FlatStyle = FlatStyle.Flat;
            buton.FlatAppearance.BorderSize = 0;
            buton.FlatAppearance.MouseOverBackColor = ControlPaint.Light(zemin, 0.2f);
            buton.BackColor = zemin;
            buton.ForeColor = yazi;
            buton.Cursor = Cursors.Hand;
            buton.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            buton.Resize += (s, e) => Yuvarla(buton);
            Yuvarla(buton);
        }

        // Butonun köşelerini yuvarlatır
        private static void Yuvarla(Button buton)
        {
            const int cap = 14;
            var yol = new System.Drawing.Drawing2D.GraphicsPath();
            yol.AddArc(0, 0, cap, cap, 180, 90);
            yol.AddArc(buton.Width - cap, 0, cap, cap, 270, 90);
            yol.AddArc(buton.Width - cap, buton.Height - cap, cap, cap, 0, 90);
            yol.AddArc(0, buton.Height - cap, cap, cap, 90, 90);
            yol.CloseFigure();
            buton.Region = new Region(yol);
        }

        // Stoğu 10'un altındaki ürünleri kırmızı gösterir
        private void KritikStokBoya()
        {
            if (!dgvVeriler.Columns.Contains("Stok")) return;

            foreach (DataGridViewRow satir in dgvVeriler.Rows)
            {
                object stok = satir.Cells["Stok"].Value;
                if (stok != null && stok != DBNull.Value && Convert.ToInt32(stok) < 10)
                {
                    satir.DefaultCellStyle.BackColor = Color.FromArgb(253, 226, 226);
                    satir.DefaultCellStyle.ForeColor = Color.FromArgb(160, 20, 30);
                    satir.DefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
                }
            }
        }

        // Arama kutusundaki yazıyı içeren satırları gösterir
        private void Suz()
        {
            string ara = txtAra.Text.Trim().ToLower(Tr);
            if (ara == "")
            {
                dgvVeriler.DataSource = tumSatirlar;
                return;
            }

            DataTable sonuc = tumSatirlar.Clone();
            foreach (DataRow satir in tumSatirlar.Rows)
            {
                foreach (object hucre in satir.ItemArray)
                {
                    if (Convert.ToString(hucre).ToLower(Tr).Contains(ara))
                    {
                        sonuc.ImportRow(satir);
                        break;
                    }
                }
            }
            dgvVeriler.DataSource = sonuc;
        }

        // Bağlantılı tablodan açılır liste oluşturur (örn. Kategori No yerine kategori adları)
        private ComboBox SecimKutusu(string idAdi)
        {
            string[] bilgi;
            if (!Baglantilar.TryGetValue(idAdi, out bilgi)) return null;

            var cbo = new ComboBox
            {
                Width = 200,
                DropDownStyle = ComboBoxStyle.DropDownList,
                FlatStyle = FlatStyle.Flat,
                Margin = new Padding(3, 6, 3, 6)
            };

            try
            {
                DataTable dt = Db.Tablo("sp_" + bilgi[0] + "Listele");
                foreach (DataRow satir in dt.Rows)
                {
                    var yazilar = bilgi.Skip(1).Select(alan =>
                    {
                        object d = satir[alan];
                        return d is DateTime ? ((DateTime)d).ToString("dd.MM.yyyy") : Convert.ToString(d);
                    });
                    cbo.Items.Add(new Secenek
                    {
                        Id = Convert.ToInt32(satir[idAdi]),
                        Yazi = string.Join(" - ", yazilar)
                    });
                }
            }
            catch
            {
                return null; // Liste alınamazsa normal yazı kutusu kullanılır
            }
            return cbo;
        }

        // Bir kutunun değerini okur (açılır listede seçilenin ID'si)
        private static string KutuDegeri(Control kutu)
        {
            var cbo = kutu as ComboBox;
            if (cbo != null)
            {
                var secilen = cbo.SelectedItem as Secenek;
                return secilen == null ? "" : secilen.Id.ToString();
            }
            return kutu.Text;
        }

        // Bir kutuya değer yazar (açılır listede o ID'yi seçer)
        private static void KutuyaYaz(Control kutu, object deger)
        {
            var cbo = kutu as ComboBox;
            if (deger == DBNull.Value) deger = null;
            if (cbo == null)
            {
                kutu.Text = Convert.ToString(deger);
                return;
            }
            cbo.SelectedItem = cbo.Items.Cast<Secenek>()
                .FirstOrDefault(s => deger != null && s.Id == Convert.ToInt32(deger));
        }

        // Sonuç döndüren bir stored procedure'ü çalıştırıp tabloda gösterir
        private void Goster(string prosedurAdi)
        {
            tumSatirlar = Db.Tablo(prosedurAdi);
            Suz();
        }

        private void Listele()
        {
            Goster("sp_" + cboTablo.Text + "Listele");
        }

        // Tablo değişince, Güncelle procedure'ünün parametrelerine göre kutuları oluşturur
        private void cboTablo_SelectedIndexChanged(object sender, EventArgs e)
        {
            pnlAlanlar.Controls.Clear();
            txtAra.Clear();
            kutular.Clear();
            pnlAlanlar.RowStyles.Clear();
            pnlAlanlar.RowCount = 0;

            foreach (Alan alan in SeciliAlanlar)
            {
                var etiket = new Label { Text = TurkceAd(alan.Ad), AutoSize = true, Anchor = AnchorStyles.Left };
                // İlk kutu (kendi ID'si) hariç, bağlantılı ID'ler açılır liste olur
                Control kutu = kutular.Count == 0 ? null : SecimKutusu(alan.Ad);
                if (kutu == null)
                {
                    kutu = new TextBox
                    {
                        Width = 200,
                        BorderStyle = BorderStyle.FixedSingle,
                        Margin = new Padding(3, 6, 3, 6),
                        ReadOnly = kutular.Count == 0
                    };
                }

                // Her alan kendi satırında: solda ad, sağda kutu
                int satir = kutular.Count;
                pnlAlanlar.RowStyles.Add(new RowStyle(SizeType.AutoSize));
                pnlAlanlar.Controls.Add(etiket, 0, satir);
                pnlAlanlar.Controls.Add(kutu, 1, satir);
                kutular.Add(kutu);
            }

            // Artan boşluk en alttaki boş satıra gitsin
            pnlAlanlar.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            pnlAlanlar.RowCount = kutular.Count + 1;

            Calistir(Listele);
        }

        // Kutudaki yazıyı alanın tipine (sayı, tarih, yazı) çevirir
        private static object Deger(string yazi, Type tip)
        {
            if (string.IsNullOrWhiteSpace(yazi)) return null;
            return Convert.ChangeType(yazi.Trim(), tip);
        }

        // Ekle, Güncelle ve Sil için ortak metot.
        // Alanlar ve kutular aynı sırada; her biri "@Ad", değer çifti olarak gönderilir.
        private void Uygula(string islem, Alan[] alanlar, List<Control> kullanilacak)
        {
            var parametreler = new List<object>();
            for (int i = 0; i < alanlar.Length; i++)
            {
                parametreler.Add("@" + alanlar[i].Ad);
                parametreler.Add(Deger(KutuDegeri(kullanilacak[i]), alanlar[i].Tip));
            }

            Db.Calistir("sp_" + cboTablo.Text + islem, parametreler.ToArray());

            Listele();
        }

        // Hata olursa program kapanmasın, mesaj göstersin
        private void Calistir(Action is_)
        {
            try
            {
                is_();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.GetBaseException().Message, "Hata");
            }
        }

        private void btnListele_Click(object sender, EventArgs e)
        {
            Calistir(Listele);
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            // Ekle procedure'ünde ID yok, o yüzden ilk kutu atlanır
            Calistir(() => Uygula("Ekle", SeciliAlanlar.Skip(1).ToArray(), kutular.Skip(1).ToList()));
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (kutular[0].Text == "")
            {
                MessageBox.Show("Önce tablodan bir satır seçin.");
                return;
            }
            Calistir(() => Uygula("Guncelle", SeciliAlanlar, kutular));
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (kutular[0].Text == "")
            {
                MessageBox.Show("Önce tablodan bir satır seçin.");
                return;
            }
            if (MessageBox.Show("Seçili kayıt silinsin mi?", "Onay", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                Calistir(() => Uygula("Sil", SeciliAlanlar.Take(1).ToArray(), kutular.Take(1).ToList()));
            }
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            foreach (var kutu in kutular) KutuyaYaz(kutu, null);
        }

        private void btnRapor_Click(object sender, EventArgs e)
        {
            Calistir(() => Goster("sp_" + cboRapor.Text));
        }

        // Satıra tıklayınca değerler kutulara dolar
        private void dgvVeriler_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            Alan[] alanlar = SeciliAlanlar;
            // Rapor gösteriliyorsa (ID sütunu yoksa) kutulara dokunma
            if (!dgvVeriler.Columns.Contains(alanlar[0].Ad)) return;

            for (int i = 0; i < alanlar.Length; i++)
            {
                object deger = dgvVeriler.Rows[e.RowIndex].Cells[alanlar[i].Ad].Value;
                KutuyaYaz(kutular[i], deger);
            }
        }
    }
}
