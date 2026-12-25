CREATE DATABASE DershaneDB;
GO
USE DershaneDB;
GO

--KULLANICILAR TABLOSU
CREATE TABLE Kullanicilar(
		KullaniciID INT	IDENTITY(1,1) PRIMARY KEY,
		KullaniciAdi NVARCHAR(50) NOT NULL UNIQUE,
		Sifre NVARCHAR(50) NOT NULL,
		Rol NVARCHAR(20) NOT NULL --'YONETICI' AND 'SEKRETER'
	);
	GO
--VELİLER TABLOSU
CREATE TABLE Veliler(
	VeliID INT IDENTITY(1,1) PRIMARY KEY,
	Ad NVARCHAR(50) NOT NULL,
	Soyad NVARCHAR(50) NOT NULL,
	Telefon CHAR(11) NOT NULL,
	Yakinlik NVARCHAR(20) NOT NULL
	);
	GO
--ÖĞRETMENLER TABLOSU
CREATE TABLE Ogretmenler (
    OgretmenID INT IDENTITY(1,1) PRIMARY KEY,
    Ad NVARCHAR(50) NOT NULL,
    Soyad NVARCHAR(50) NOT NULL,
    Brans NVARCHAR(50) NOT NULL
);
GO
--SINIFLAR TABLOSU
CREATE TABLE Siniflar (
    SinifID INT IDENTITY(1,1) PRIMARY KEY,
    SinifAdi NVARCHAR(50) NOT NULL UNIQUE,
    Kapasite INT NOT NULL,
    RehberOgretmenID INT NULL,
    CONSTRAINT FK_Sinif_Ogretmen FOREIGN KEY (RehberOgretmenID) 
        REFERENCES Ogretmenler(OgretmenID) ON DELETE SET NULL
);
GO
--ÖĞRENCİLER TABLOSU
CREATE TABLE Ogrenciler (
    OgrenciID INT IDENTITY(1,1) PRIMARY KEY,
    TcKimlikNo CHAR(11) NOT NULL UNIQUE,
    Ad NVARCHAR(50) NOT NULL,
    Soyad NVARCHAR(50) NOT NULL,
    DogumTarihi DATE NULL,
    VeliID INT NOT NULL,
    CONSTRAINT FK_Ogrenci_Veli FOREIGN KEY (VeliID) 
        REFERENCES Veliler(VeliID) ON DELETE CASCADE
);
GO
--KAYITLAR TABLOSU (Öğrenci - Sınıf Eşleştirmesi ve Kurs Ücreti)
CREATE TABLE Kayitlar (
    KayitID INT IDENTITY(1,1) PRIMARY KEY,
    OgrenciID INT NOT NULL,
    SinifID INT NOT NULL,
    KayitTarihi DATE NOT NULL DEFAULT GETDATE(),
    ToplamUcret DECIMAL(18,2) NOT NULL,
    CONSTRAINT FK_Kayit_Ogrenci FOREIGN KEY (OgrenciID) 
        REFERENCES Ogrenciler(OgrenciID) ON DELETE CASCADE,
    CONSTRAINT FK_Kayit_Sinif FOREIGN KEY (SinifID) 
        REFERENCES Siniflar(SinifID)
);
GO
--TAHSİLATLAR TABLOSU
CREATE TABLE Tahsilatlar (
    TahsilatID INT IDENTITY(1,1) PRIMARY KEY,
    KayitID INT NOT NULL,
    OdenenTutar DECIMAL(18,2) NOT NULL,
    OdemeTarihi DATE NOT NULL DEFAULT GETDATE(),
    CONSTRAINT FK_Tahsilat_Kayit FOREIGN KEY (KayitID) 
        REFERENCES Kayitlar(KayitID) ON DELETE CASCADE
);
GO

--BAŞLANGIÇ TEST VERİLERİ
INSERT INTO Kullanicilar (KullaniciAdi, Sifre, Rol) 
VALUES 
('admin', '1234', 'Yonetici'),
('sekreter', '1234', 'Sekreter');
INSERT INTO Ogretmenler (Ad, Soyad, Brans) 
VALUES 
(N'Ömer', N'İcir', N'Matematik'),
(N'Ozan', N'Odabaşı', N'Fizik');
INSERT INTO Siniflar (SinifAdi, Kapasite, RehberOgretmenID) 
VALUES 
(N'12-A Sayısal', 20, 1),
(N'11-B Eşit Ağırlık', 15, 2);
INSERT INTO Veliler (Ad, Soyad, Telefon, Yakinlik) 
VALUES 
(N'Yunus', N'Takkay', '05551112233', N'Baba');
INSERT INTO Ogrenciler (TcKimlikNo, Ad, Soyad, DogumTarihi, VeliID) 
VALUES 
('12345678901', N'İbrahim Mete', N'Takkay', '2005-03-24', 1);
INSERT INTO Kayitlar (OgrenciID, SinifID, KayitTarihi, ToplamUcret) 
VALUES 
(1, 1, GETDATE(), 120000.00);
INSERT INTO Tahsilatlar (KayitID, OdenenTutar, OdemeTarihi) 
VALUES 
(1, 20000.00, GETDATE());
GO