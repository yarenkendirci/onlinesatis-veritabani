use OnlineSatis;
go

create unique index ix_Musteri_Email
on musteriler (Email);
go

create index ix_Siparis_Tarih
on siparisler (Tarih);
go

create index ix_Urun_UrunAdi
on urunler (UrunAdi);
go