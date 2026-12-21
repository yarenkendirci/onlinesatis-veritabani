# 🛒 Online Satış Otomasyonu

Veri Tabanı Yönetim Sistemleri dersi final projesi. Bir online satış mağazasının ürün, müşteri, sipariş, ödeme ve stok bilgilerini SQL Server üzerinde yöneten, C# Windows Forms ile hazırlanmış bir otomasyon.

![SQL Server](https://img.shields.io/badge/SQL%20Server-Express-CC2927)
![C#](https://img.shields.io/badge/C%23-Windows%20Forms-239120)
![ADO.NET](https://img.shields.io/badge/ADO.NET-SqlConnection-512BD4)

## 🖥️ Ekran Görüntüleri

### 1. Bağlantı ekranı
Uygulama bu ekranla açılır. **BAĞLAN** butonuna basılınca SQL Server bağlantısı açılır, `State == Open` kontrol edilir, bilgi mesajı gösterilir ve 1 saniye sonra ana sayfaya geçilir.

![Bağlantı ekranı](baglan.png)

### 2. Ana sayfa (yönetim paneli)
Bugünkü, aylık ve toplam ciro, en iyi müşteri ve kritik stok kartları; aylık satış, en çok satılan ürünler ve en iyi müşteriler grafikleri; son siparişler ve kritik stoktaki ürünler. Sol menüden tüm tablolara ulaşılır. Kartlara tıklayınca ilgili tablo açılır.

![Ana sayfa](anasayfa.png)

### 3. Ürünler
Tablodan bir satıra tıklayınca bilgiler soldaki kutulara dolar; **Ekle, Güncelle, Sil** butonları ilgili stored procedure'leri çalıştırır. Kategori, marka ve tedarikçi numara yerine açılır listeden adıyla seçilir. Stoğu 10'un altına düşen ürünler kırmızı gösterilir.

![Ürünler](tablo.png)

### 4. Müşteriler
Üstteki **Ara** kutusuna yazdıkça tablo anında süzülür.

![Müşteriler](musteriler.png)

### 5. Siparişler
Müşteri, çalışan, adres ve kargo firması açılır listeden seçilir.

![Siparişler](siparisler.png)

### 6. Raporlar
Rapor listesinden seçilen view, stored procedure aracılığıyla gösterilir (örnekte kategori bazında satış).

![Raporlar](raporlar.png)

## 📊 Veri Tabanı Diyagramı

![Diyagram](diyagram.png)

## ✨ Özellikler

- Birbiriyle ilişkili 12 tablo
- Her tablo için 4 stored procedure ile CRUD işlemleri (Ekle, Listele, Güncelle, Sil)
- Uygulama tüm işlemleri **sadece stored procedure** ile yapar, kodda SQL sorgusu yoktur
- Veritabanı bağlantısı ADO.NET ile kurulur (`SqlConnection`, `SqlCommand`, `SqlDataAdapter`); bağlantı cümlesi `App.config` dosyasından okunur
- Uygulama BAĞLAN ekranıyla açılır; bağlantı kontrol edildikten sonra ana sayfaya geçilir
- Stok düşme, kritik stok ve fiyat değişikliği trigger'ları
- E-posta, sipariş tarihi ve ürün adı üzerinde index
- Rapor view'ları (en pahalı ürün, en çok satılan ürün vb.)
- Bağlantılı alanlar için açılır listeler (örneğin kategori numarası yerine kategori adı seçilir)
- Stoğu 10'un altındaki ürünler kırmızı gösterilir
- Tablolarda anlık arama
- Grafikli yönetim paneli (ciro kartları, aylık satış, en çok satılan ürünler, en iyi müşteriler)

## 🗂️ Tablolar

| Tablo | İçerik |
|---|---|
| kategoriler, markalar, tedarikciler | Ürün tanımları |
| urunler | Ürün, fiyat ve stok |
| musteriler, adresler | Müşteri bilgileri |
| siparisler, siparisdetay | Siparişler ve sipariş kalemleri |
| odemeler | Ödemeler |
| calisanlar, kargofirmalari | Personel ve kargo |
| stoklog | Stok ve fiyat hareketleri (trigger'lar doldurur) |

## 📈 Raporlar (View)

| View | Gösterdiği |
|---|---|
| vw_EnPahaliUrun | En pahalı ürün |
| vw_EnUcuzUrun | En ucuz ürün |
| vw_EnCokSatilanUrun | En çok satılan ürün |
| vw_EnCokUrunAlanMusteri | En çok ürün alan müşteri |
| vw_KategoriSatis | Kategori bazında satış toplamı |

## 🚀 Kurulum

**Gerekenler:** SQL Server Express, SSMS, Visual Studio (.NET Framework 4.7.2)

1. SSMS'te SQL dosyalarını şu sırayla çalıştırın:
   1. `tablolar.sql`
   2. `tabloverileri.sql`
   3. `trigger.sql`
   4. `index.sql`
   5. `view.sql`
   6. `crud.storedprocedure.sql`
2. `OnlineSatisOtomasyon` klasöründeki projeyi Visual Studio ile açın.
3. Sunucu adınız farklıysa `App.config` içindeki `OnlineSatisConnectionString` bağlantısında `Data Source=.` kısmını değiştirin (örneğin `.\SQLEXPRESS`).
4. **F5** ile çalıştırın.

`sorgular.sql` dosyası, view'ların düz select sorgusu hallerini içerir.

Örnek kullanım:

```sql
exec sp_UrunListele;
exec sp_KategoriEkle @KategoriAdi = N'Kitap';
```
