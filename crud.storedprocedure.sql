
use OnlineSatis;
go


create or alter procedure sp_KategoriEkle
    @KategoriAdi nvarchar(50)
as
begin
    insert into kategoriler (KategoriAdi)
    values (@KategoriAdi);
end
go

create or alter procedure sp_KategoriListele
as
begin
    select * from kategoriler;
end
go

create or alter procedure sp_KategoriGuncelle
    @KategoriID int,
    @KategoriAdi nvarchar(50)
as
begin
    update kategoriler
    set KategoriAdi = @KategoriAdi
    where KategoriID = @KategoriID;
end
go

create or alter procedure sp_KategoriSil
    @KategoriID int
as
begin
    delete from kategoriler where KategoriID = @KategoriID;
end
go


create or alter procedure sp_MarkaEkle
    @MarkaAdi nvarchar(50)
as
begin
    insert into markalar (MarkaAdi)
    values (@MarkaAdi);
end
go

create or alter procedure sp_MarkaListele
as
begin
    select * from markalar;
end
go

create or alter procedure sp_MarkaGuncelle
    @MarkaID int,
    @MarkaAdi nvarchar(50)
as
begin
    update markalar
    set MarkaAdi = @MarkaAdi
    where MarkaID = @MarkaID;
end
go

create or alter procedure sp_MarkaSil
    @MarkaID int
as
begin
    delete from markalar where MarkaID = @MarkaID;
end
go


create or alter procedure sp_TedarikciEkle
    @FirmaAdi nvarchar(100),
    @Telefon nvarchar(20),
    @Email nvarchar(100)
as
begin
    insert into tedarikciler (FirmaAdi, Telefon, Email)
    values (@FirmaAdi, @Telefon, @Email);
end
go

create or alter procedure sp_TedarikciListele
as
begin
    select * from tedarikciler;
end
go

create or alter procedure sp_TedarikciGuncelle
    @TedarikciID int,
    @FirmaAdi nvarchar(100),
    @Telefon nvarchar(20),
    @Email nvarchar(100)
as
begin
    update tedarikciler
    set FirmaAdi = @FirmaAdi,
        Telefon = @Telefon,
        Email = @Email
    where TedarikciID = @TedarikciID;
end
go

create or alter procedure sp_TedarikciSil
    @TedarikciID int
as
begin
    delete from tedarikciler where TedarikciID = @TedarikciID;
end
go


create or alter procedure sp_MusteriEkle
    @Ad nvarchar(50),
    @Soyad nvarchar(50),
    @Email nvarchar(100),
    @Telefon nvarchar(20)
as
begin
    insert into musteriler (Ad, Soyad, Email, Telefon)
    values (@Ad, @Soyad, @Email, @Telefon);
end
go

create or alter procedure sp_MusteriListele
as
begin
    select * from musteriler;
end
go

create or alter procedure sp_MusteriGuncelle
    @MusteriID int,
    @Ad nvarchar(50),
    @Soyad nvarchar(50),
    @Email nvarchar(100),
    @Telefon nvarchar(20)
as
begin
    update musteriler
    set Ad = @Ad,
        Soyad = @Soyad,
        Email = @Email,
        Telefon = @Telefon
    where MusteriID = @MusteriID;
end
go

create or alter procedure sp_MusteriSil
    @MusteriID int
as
begin
    delete from musteriler where MusteriID = @MusteriID;
end
go


create or alter procedure sp_UrunEkle
    @UrunAdi nvarchar(100),
    @Fiyat decimal(10,2),
    @Stok int,
    @KategoriID int,
    @MarkaID int,
    @TedarikciID int
as
begin
    insert into urunler (UrunAdi, Fiyat, Stok, KategoriID, MarkaID, TedarikciID)
    values (@UrunAdi, @Fiyat, @Stok, @KategoriID, @MarkaID, @TedarikciID);
end
go

create or alter procedure sp_UrunListele
as
begin
    select * from urunler;
end
go

create or alter procedure sp_UrunGuncelle
    @UrunID int,
    @UrunAdi nvarchar(100),
    @Fiyat decimal(10,2),
    @Stok int,
    @KategoriID int,
    @MarkaID int,
    @TedarikciID int
as
begin
    update urunler
    set UrunAdi = @UrunAdi,
        Fiyat = @Fiyat,
        Stok = @Stok,
        KategoriID = @KategoriID,
        MarkaID = @MarkaID,
        TedarikciID = @TedarikciID
    where UrunID = @UrunID;
end
go

create or alter procedure sp_UrunSil
    @UrunID int
as
begin
    delete from urunler where UrunID = @UrunID;
end
go


create or alter procedure sp_AdresEkle
    @MusteriID int,
    @Sehir nvarchar(50),
    @Ilce nvarchar(50),
    @AcikAdres nvarchar(250)
as
begin
    insert into adresler (MusteriID, Sehir, Ilce, AcikAdres)
    values (@MusteriID, @Sehir, @Ilce, @AcikAdres);
end
go

create or alter procedure sp_AdresListele
as
begin
    select * from adresler;
end
go

create or alter procedure sp_AdresGuncelle
    @AdresID int,
    @MusteriID int,
    @Sehir nvarchar(50),
    @Ilce nvarchar(50),
    @AcikAdres nvarchar(250)
as
begin
    update adresler
    set MusteriID = @MusteriID,
        Sehir = @Sehir,
        Ilce = @Ilce,
        AcikAdres = @AcikAdres
    where AdresID = @AdresID;
end
go

create or alter procedure sp_AdresSil
    @AdresID int
as
begin
    delete from adresler where AdresID = @AdresID;
end
go


create or alter procedure sp_CalisanEkle
    @Ad nvarchar(50),
    @Soyad nvarchar(50),
    @Gorev nvarchar(50),
    @IseGirisTarihi date = null
as
begin
    insert into calisanlar (Ad, Soyad, Gorev, IseGirisTarihi)
    values (@Ad, @Soyad, @Gorev, isnull(@IseGirisTarihi, getdate()));
end
go

create or alter procedure sp_CalisanListele
as
begin
    select * from calisanlar;
end
go

create or alter procedure sp_CalisanGuncelle
    @CalisanID int,
    @Ad nvarchar(50),
    @Soyad nvarchar(50),
    @Gorev nvarchar(50),
    @IseGirisTarihi date
as
begin
    update calisanlar
    set Ad = @Ad,
        Soyad = @Soyad,
        Gorev = @Gorev,
        IseGirisTarihi = @IseGirisTarihi
    where CalisanID = @CalisanID;
end
go

create or alter procedure sp_CalisanSil
    @CalisanID int
as
begin
    delete from calisanlar where CalisanID = @CalisanID;
end
go


create or alter procedure sp_KargoEkle
    @FirmaAdi nvarchar(50),
    @Ucret decimal(8,2)
as
begin
    insert into kargofirmalari (FirmaAdi, Ucret)
    values (@FirmaAdi, @Ucret);
end
go

create or alter procedure sp_KargoListele
as
begin
    select * from kargofirmalari;
end
go

create or alter procedure sp_KargoGuncelle
    @KargoID int,
    @FirmaAdi nvarchar(50),
    @Ucret decimal(8,2)
as
begin
    update kargofirmalari
    set FirmaAdi = @FirmaAdi,
        Ucret = @Ucret
    where KargoID = @KargoID;
end
go

create or alter procedure sp_KargoSil
    @KargoID int
as
begin
    delete from kargofirmalari where KargoID = @KargoID;
end
go


create or alter procedure sp_SiparisEkle
    @MusteriID int,
    @CalisanID int,
    @AdresID int,
    @KargoID int,
    @Tarih datetime = null,
    @Durum nvarchar(30)
as
begin
    insert into siparisler (MusteriID, CalisanID, AdresID, KargoID, Tarih, Durum)
    values (@MusteriID, @CalisanID, @AdresID, @KargoID, isnull(@Tarih, getdate()), @Durum);
end
go

create or alter procedure sp_SiparisListele
as
begin
    select * from siparisler;
end
go

create or alter procedure sp_SiparisGuncelle
    @SiparisID int,
    @MusteriID int,
    @CalisanID int,
    @AdresID int,
    @KargoID int,
    @Tarih datetime,
    @Durum nvarchar(30)
as
begin
    update siparisler
    set MusteriID = @MusteriID,
        CalisanID = @CalisanID,
        AdresID = @AdresID,
        KargoID = @KargoID,
        Tarih = @Tarih,
        Durum = @Durum
    where SiparisID = @SiparisID;
end
go

create or alter procedure sp_SiparisSil
    @SiparisID int
as
begin
    delete from siparisler where SiparisID = @SiparisID;
end
go


create or alter procedure sp_SiparisDetayEkle
    @SiparisID int,
    @UrunID int,
    @Adet int,
    @BirimFiyat decimal(10,2)
as
begin
    insert into siparisdetay (SiparisID, UrunID, Adet, BirimFiyat)
    values (@SiparisID, @UrunID, @Adet, @BirimFiyat);
end
go

create or alter procedure sp_SiparisDetayListele
as
begin
    select * from siparisdetay;
end
go

create or alter procedure sp_SiparisDetayGuncelle
    @DetayID int,
    @SiparisID int,
    @UrunID int,
    @Adet int,
    @BirimFiyat decimal(10,2)
as
begin
    update siparisdetay
    set SiparisID = @SiparisID,
        UrunID = @UrunID,
        Adet = @Adet,
        BirimFiyat = @BirimFiyat
    where DetayID = @DetayID;
end
go

create or alter procedure sp_SiparisDetaySil
    @DetayID int
as
begin
    delete from siparisdetay where DetayID = @DetayID;
end
go


create or alter procedure sp_OdemeEkle
    @SiparisID int,
    @OdemeTuru nvarchar(30),
    @Tutar decimal(10,2),
    @OdemeTarihi datetime = null
as
begin
    insert into odemeler (SiparisID, OdemeTuru, Tutar, OdemeTarihi)
    values (@SiparisID, @OdemeTuru, @Tutar, isnull(@OdemeTarihi, getdate()));
end
go

create or alter procedure sp_OdemeListele
as
begin
    select * from odemeler;
end
go

create or alter procedure sp_OdemeGuncelle
    @OdemeID int,
    @SiparisID int,
    @OdemeTuru nvarchar(30),
    @Tutar decimal(10,2),
    @OdemeTarihi datetime
as
begin
    update odemeler
    set SiparisID = @SiparisID,
        OdemeTuru = @OdemeTuru,
        Tutar = @Tutar,
        OdemeTarihi = @OdemeTarihi
    where OdemeID = @OdemeID;
end
go

create or alter procedure sp_OdemeSil
    @OdemeID int
as
begin
    delete from odemeler where OdemeID = @OdemeID;
end
go


create or alter procedure sp_StokLogEkle
    @UrunID int,
    @Islem nvarchar(100),
    @EskiDeger decimal(10,2),
    @YeniDeger decimal(10,2),
    @LogTarihi datetime = null
as
begin
    insert into stoklog (UrunID, Islem, EskiDeger, YeniDeger, LogTarihi)
    values (@UrunID, @Islem, @EskiDeger, @YeniDeger, isnull(@LogTarihi, getdate()));
end
go

create or alter procedure sp_StokLogListele
as
begin
    select * from stoklog;
end
go

create or alter procedure sp_StokLogGuncelle
    @LogID int,
    @UrunID int,
    @Islem nvarchar(100),
    @EskiDeger decimal(10,2),
    @YeniDeger decimal(10,2),
    @LogTarihi datetime
as
begin
    update stoklog
    set UrunID = @UrunID,
        Islem = @Islem,
        EskiDeger = @EskiDeger,
        YeniDeger = @YeniDeger,
        LogTarihi = @LogTarihi
    where LogID = @LogID;
end
go

create or alter procedure sp_StokLogSil
    @LogID int
as
begin
    delete from stoklog where LogID = @LogID;
end
go


create or alter procedure sp_EnPahaliUrun
as
begin
    select * from vw_EnPahaliUrun;
end
go

create or alter procedure sp_EnUcuzUrun
as
begin
    select * from vw_EnUcuzUrun;
end
go

create or alter procedure sp_EnCokUrunAlanMusteri
as
begin
    select * from vw_EnCokUrunAlanMusteri;
end
go

create or alter procedure sp_EnCokSatilanUrun
as
begin
    select * from vw_EnCokSatilanUrun;
end
go

create or alter procedure sp_KategoriSatis
as
begin
    select * from vw_KategoriSatis;
end
go