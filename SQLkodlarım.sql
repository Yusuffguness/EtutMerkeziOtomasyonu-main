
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

--SİLİNMİŞ ÖĞRENCİLER TABLOSU
CREATE TABLE SilinmisOgrenciler (
    SilinmisID INT IDENTITY(1,1) PRIMARY KEY,
    OgrenciID INT NOT NULL,
    TcKimlikNo CHAR(11) NOT NULL,
    Ad NVARCHAR(50) NOT NULL,
    Soyad NVARCHAR(50) NOT NULL,
    DogumTarihi DATE NULL,
    VeliID INT NOT NULL,
    SilinmeTarihi DATETIME NOT NULL DEFAULT GETDATE()
);
GO

--CHECK KISITLAMALARI
ALTER TABLE Siniflar ADD CONSTRAINT CK_Sinif_Kapasite CHECK (Kapasite > 0);
ALTER TABLE Kayitlar ADD CONSTRAINT CK_Kayit_ToplamUcret CHECK (ToplamUcret > 0);
ALTER TABLE Tahsilatlar ADD CONSTRAINT CK_Tahsilat_OdenenTutar CHECK (OdenenTutar > 0);
GO

--INDEXLER
CREATE INDEX IX_Ogrenciler_AdSoyad ON Ogrenciler (Ad, Soyad);
CREATE INDEX IX_Kayitlar_KayitTarihi ON Kayitlar (KayitTarihi);
GO

--TRIGGERLAR
CREATE TRIGGER trg_OgrenciSilinince ON Ogrenciler
FOR DELETE
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO SilinmisOgrenciler (OgrenciID, TcKimlikNo, Ad, Soyad, DogumTarihi, VeliID)
    SELECT OgrenciID, TcKimlikNo, Ad, Soyad, DogumTarihi, VeliID FROM deleted;
END
GO

CREATE TRIGGER trg_TahsilatTutarKontrol ON Tahsilatlar
INSTEAD OF INSERT
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM inserted WHERE OdenenTutar <= 0)
    BEGIN
        RAISERROR(N'Tahsilat tutarı 0''dan büyük olmalıdır!', 16, 1);
        RETURN;
    END

    INSERT INTO Tahsilatlar (KayitID, OdenenTutar, OdemeTarihi)
    SELECT KayitID, OdenenTutar, OdemeTarihi FROM inserted;
END
GO

CREATE TRIGGER trg_TahsilatBorcKontrol ON Tahsilatlar
FOR INSERT
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT k.KayitID
               FROM Kayitlar k
               INNER JOIN Tahsilatlar t ON k.KayitID = t.KayitID
               WHERE k.KayitID IN (SELECT KayitID FROM inserted)
               GROUP BY k.KayitID, k.ToplamUcret
               HAVING SUM(t.OdenenTutar) > k.ToplamUcret)
    BEGIN
        RAISERROR(N'Toplam ödeme kurs ücretini aşamaz!', 16, 1);
        ROLLBACK TRANSACTION;
    END
END
GO

--STORED PROCEDURELER
CREATE PROCEDURE sp_BorcluOgrenciler
AS
BEGIN
    SET NOCOUNT ON;
    SELECT o.TcKimlikNo, o.Ad + ' ' + o.Soyad AS OgrenciAdSoyad, s.SinifAdi, k.ToplamUcret,
           ISNULL(SUM(t.OdenenTutar), 0) AS OdenenToplam,
           k.ToplamUcret - ISNULL(SUM(t.OdenenTutar), 0) AS KalanBorc
    FROM Kayitlar k
    INNER JOIN Ogrenciler o ON k.OgrenciID = o.OgrenciID
    INNER JOIN Siniflar s ON k.SinifID = s.SinifID
    LEFT JOIN Tahsilatlar t ON k.KayitID = t.KayitID
    GROUP BY k.KayitID, o.TcKimlikNo, o.Ad, o.Soyad, s.SinifAdi, k.ToplamUcret
    HAVING k.ToplamUcret - ISNULL(SUM(t.OdenenTutar), 0) > 0
    ORDER BY KalanBorc DESC;
END
GO

CREATE PROCEDURE sp_SinifDolulukRaporu
AS
BEGIN
    SET NOCOUNT ON;
    SELECT s.SinifAdi, s.Kapasite, COUNT(k.KayitID) AS KayitliOgrenci,
           s.Kapasite - COUNT(k.KayitID) AS BosKontenjan
    FROM Siniflar s
    LEFT JOIN Kayitlar k ON s.SinifID = k.SinifID
    GROUP BY s.SinifID, s.SinifAdi, s.Kapasite
    ORDER BY s.SinifAdi;
END
GO
