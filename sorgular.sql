use OnlineSatis;
go

-- En pahali urun
select top 1 UrunAdi, Fiyat
from urunler
order by Fiyat desc;

-- En ucuz urun
select top 1 UrunAdi, Fiyat
from urunler
order by Fiyat asc;

-- En cok urun alan musteri
select top 1 m.Ad, m.Soyad, sum(sd.Adet) as ToplamAdet
from musteriler m
join siparisler s on m.MusteriID = s.MusteriID
join siparisdetay sd on s.SiparisID = sd.SiparisID
group by m.MusteriID, m.Ad, m.Soyad
order by sum(sd.Adet) desc;

-- En cok satilan urun
select top 1 u.UrunAdi, sum(sd.Adet) as ToplamAdet
from urunler u
join siparisdetay sd on u.UrunID = sd.UrunID
group by u.UrunID, u.UrunAdi
order by sum(sd.Adet) desc;

-- Kategori bazinda satis
select k.KategoriAdi, sum(sd.Adet * sd.BirimFiyat) as ToplamSatis
from kategoriler k
join urunler u on k.KategoriID = u.KategoriID
join siparisdetay sd on u.UrunID = sd.UrunID
group by k.KategoriAdi;
go
