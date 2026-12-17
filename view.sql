use OnlineSatis;
go

create or alter view vw_EnPahaliUrun as
select top 1 UrunAdi, Fiyat
from urunler
order by Fiyat desc;
go

create or alter view vw_EnCokUrunAlanMusteri as
select top 1 m.Ad, m.Soyad, sum(sd.Adet) as ToplamAdet
from musteriler m
join siparisler s on m.MusteriID = s.MusteriID
join siparisdetay sd on s.SiparisID = sd.SiparisID
group by m.MusteriID, m.Ad, m.Soyad
order by sum(sd.Adet) desc;
go

create or alter view vw_KategoriSatis as
select k.KategoriAdi, sum(sd.Adet * sd.BirimFiyat) as ToplamSatis
from kategoriler k
join urunler u on k.KategoriID = u.KategoriID
join siparisdetay sd on u.UrunID = sd.UrunID
group by k.KategoriAdi;
go

use OnlineSatis;
go

create or alter view vw_EnCokSatilanUrun as
select top 1 u.UrunAdi, sum(sd.Adet) as ToplamAdet
from urunler u
join siparisdetay sd on u.UrunID = sd.UrunID
group by u.UrunID, u.UrunAdi
order by sum(sd.Adet) desc;
go

use OnlineSatis;
go

create or alter view vw_EnUcuzUrun as
select top 1 UrunAdi, Fiyat
from urunler
order by Fiyat asc;
go