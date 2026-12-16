create database OnlineSatis;
go
use OnlineSatis;
go

create table kategoriler (
    KategoriID int identity(1,1) primary key,
    KategoriAdi nvarchar(50) not null unique
);

create table markalar (
    MarkaID int identity(1,1) primary key,
    MarkaAdi nvarchar(50) not null unique
);

create table tedarikciler (
    TedarikciID int identity(1,1) primary key,
    FirmaAdi nvarchar(100) not null,
    Telefon nvarchar(20),
    Email nvarchar(100)
);

create table musteriler (
    MusteriID int identity(1,1) primary key,
    Ad nvarchar(50) not null,
    Soyad nvarchar(50) not null,
    Email nvarchar(100) not null,
    Telefon nvarchar(20)
);

create table urunler (
    UrunID int identity(1,1) primary key,
    UrunAdi nvarchar(100) not null,
    Fiyat decimal(10,2) not null check (Fiyat >= 0),
    Stok int not null default 0 check (Stok >= 0),
    KategoriID int not null,
    MarkaID int not null,
    TedarikciID int not null,
    foreign key (KategoriID) references kategoriler(KategoriID),
    foreign key (MarkaID) references markalar(MarkaID),
    foreign key (TedarikciID) references tedarikciler(TedarikciID)
);

create table adresler (
    AdresID int identity(1,1) primary key,
    MusteriID int not null,
    Sehir nvarchar(50) not null,
    Ilce nvarchar(50) not null,
    AcikAdres nvarchar(250) not null,
    foreign key (MusteriID) references musteriler(MusteriID)
);

create table calisanlar (
    CalisanID int identity(1,1) primary key,
    Ad nvarchar(50) not null,
    Soyad nvarchar(50) not null,
    Gorev nvarchar(50) not null,
    IseGirisTarihi date not null default getdate()
);

create table kargofirmalari (
    KargoID int identity(1,1) primary key,
    FirmaAdi nvarchar(50) not null,
    Ucret decimal(8,2) not null check (Ucret >= 0)
);

create table siparisler (
    SiparisID int identity(1,1) primary key,
    MusteriID int not null,
    CalisanID int not null,
    AdresID int not null,
    KargoID int not null,
    Tarih datetime not null default getdate(),
    Durum nvarchar(30) not null default 'Hazirlaniyor',
    foreign key (MusteriID) references musteriler(MusteriID),
    foreign key (CalisanID) references calisanlar(CalisanID),
    foreign key (AdresID) references adresler(AdresID),
    foreign key (KargoID) references kargofirmalari(KargoID)
);

create table siparisdetay (
    DetayID int identity(1,1) primary key,
    SiparisID int not null,
    UrunID int not null,
    Adet int not null check (Adet > 0),
    BirimFiyat decimal(10,2) not null check (BirimFiyat >= 0),
    foreign key (SiparisID) references siparisler(SiparisID),
    foreign key (UrunID) references urunler(UrunID)
);

create table odemeler (
    OdemeID int identity(1,1) primary key,
    SiparisID int not null,
    OdemeTuru nvarchar(30) not null,
    Tutar decimal(10,2) not null check (Tutar > 0),
    OdemeTarihi datetime not null default getdate(),
    foreign key (SiparisID) references siparisler(SiparisID)
);

create table stoklog (
    LogID int identity(1,1) primary key,
    UrunID int not null,
    Islem nvarchar(100) not null,
    EskiDeger decimal(10,2),
    YeniDeger decimal(10,2),
    LogTarihi datetime not null default getdate(),
    foreign key (UrunID) references urunler(UrunID)
);
go