use OnlineSatis;
go

create or alter trigger trg_StokKritik
on urunler
after update
as
begin
    insert into stoklog (UrunID, Islem, EskiDeger, YeniDeger)
    select i.UrunID, N'Stok kritik seviyede', d.Stok, i.Stok
    from inserted i
    join deleted d on i.UrunID = d.UrunID
    where i.Stok < 10 and d.Stok >= 10;
end
go

create or alter trigger trg_FiyatDegisti
on urunler
after update
as
begin
    insert into stoklog (UrunID, Islem, EskiDeger, YeniDeger)
    select i.UrunID, N'Fiyat değişti', d.Fiyat, i.Fiyat
    from inserted i
    join deleted d on i.UrunID = d.UrunID
    where i.Fiyat <> d.Fiyat;
end
go

create or alter trigger trg_StokDus
on siparisdetay
after insert
as
begin
    update u
    set u.Stok = u.Stok - x.ToplamAdet
    from urunler u
    join (select UrunID, sum(Adet) as ToplamAdet
          from inserted
          group by UrunID) x on u.UrunID = x.UrunID;
end
go