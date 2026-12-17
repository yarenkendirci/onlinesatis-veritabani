use OnlineSatis

insert into kategoriler 
(KategoriAdi) values
('Elektronik'),
('Giyim'),
('Bakım'),
('Makyaj'),
('Takı') 

insert into markalar
(MarkaAdi) values 
('Samsung'),
('Apple'),
('Zara'),
('Bershka'),
('CeraVe'),
('Coudalie'),
('Kiko'),
('Dior'),
('Pandora'),
('Loop')

insert into tedarikciler
(FirmaAdi,Telefon, Email) values
('Teknosa A.Ş.','021223242520','info@teknosa.com'),
('Moda Toptan','02122122231','info@modatoptan.com'),
('DermoEczanem','02121112131','info@dermaeczanem.com'),
('Sephora','02122233445','info@sephora.com'),
('Takı Toptan','02129988771','info@takitoptan.com')


insert into urunler
(UrunAdi,Fiyat,Stok,KategoriID,MarkaID,TedarikciID) values
('Akıllı Telefon','180000.00','40','1','1','1'	),
('Laptop','45000.00','25','1','2','1'),
('Kaban','2500.00','60','2','3','2'),
('Sweatshirt','900.00','120','2','4','2'),
('Aydınlatıcı Tonik','450.00','70','3','6','3'),
('Nemlendirici Krem','750.00','90','3','5','3'),
('Allık','800.00','70','4','7','4'),
('Lip Gloss','500.00','55','4','8','4'),
('Charmlı Bileklik','4500.00','25','5','9','5'),
('Çelik Kolye','700.00','15','5','9','5')

insert into musteriler
(Ad,Soyad,email,telefon) values
('Yaren','Kendirci','yaren@mail.com','05448527559'),
('Ahmet','Yıldız','ahmet@mail.com','05524493932'),
('Ecrin','Çoban','ecrin@mail.com','05368375680'),
('Şevval','Çar','sevval@mail.com','05523715960'),
('Arda','Dilek','arda@mail.com','05511020569'),
('Azra','Yaşar','azra@mail.com','05518461106')

insert into adresler
(MusteriID,Sehir,Ilce,AcikAdres) values
(1,'Antalya','Manavgat','yunus emre cad. no:12'),
(2,'İstanbul','Küçükçekmece','halkalı cad. no:6'),
(3,'Aydın','Nazilli','mehmet akif cad. no:3'),
(4,'Burdur','Bucak','barbaros cad. no:2'),
(5,'Afyonkarahisar','Merkez','selçuklu cad. no:9'),
(6,'Antalya','Kaş','bayır cad. no:4')


insert into calisanlar 
(Ad, Soyad, Gorev, IseGirisTarihi) values
('Elif', 'Şahin', 'Satış Temsilcisi', '2023-03-01'),
('Burak', 'Çelik', 'Satış Müdürü', '2021-06-15');


insert into kargofirmalari 
(FirmaAdi, Ucret) values
('Yurtiçi Kargo', 49.90),
('Aras Kargo', 44.90),
('MNG Kargo', 39.90);


insert into siparisler
(MusteriID,CalisanID,AdresID,KargoID,Tarih,Durum) values
(1,1,1,1,'2026-12-01','Teslim Edildi'),
(2,2,2,2,'2026-12-03','Kargoda'),
(3,1,3,3,'2026-12-05','Teslim Edildi'),
(4,1,4,1,'2026-12-08','Hazirlaniyor'),
(5,2,5,2,'2026-12-10','Teslim Edildi'),
(6,2,6,3,'2026-12-12','Hazirlaniyor')


insert into siparisdetay
(SiparisID,UrunID,Adet,BirimFiyat) values
(1,2,1,45000.00),
(1,10,2,700.00),
(2,3,1,2500.00),
(2,4,2,900.00),
(3,5,1,450.00),
(3,6,2,750.00),
(4,7,1,800.00),
(4,8,2,500.00),
(5,9,1,4500.00),
(5,10,1,700.00),
(6,1,1,180000.00),
(6,4,1,900.00)

insert into odemeler
(SiparisID,OdemeTuru,Tutar,OdemeTarihi) values
(1,'Kredi Kartı',46449.90,'2026-12-01'),
(2,'Havale',4344.90,'2026-12-03'),
(3,'Kredi Kartı',1989.90,'2026-12-05'),
(4,'Kapıda Ödeme',1849.90,'2026-12-08'),
(5,'Kredi Kartı',5244.90,'2026-12-10'),
(6,'Havale',180939.90,'2026-12-12')

go