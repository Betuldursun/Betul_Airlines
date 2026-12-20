/*
    Proje      : Betül Hava Yolları Otomasyonu
    Veritabanı : BetulHavaYollariDB (Microsoft SQL Server)
    İçerik     : Tablolar, indexler, trigger'lar, view'lar, stored procedure'ler ve örnek veriler
*/

IF DB_ID('BetulHavaYollariDB') IS NOT NULL
BEGIN
    ALTER DATABASE BetulHavaYollariDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE BetulHavaYollariDB;
END
GO

CREATE DATABASE BetulHavaYollariDB;
GO

USE BetulHavaYollariDB;
GO

-- TABLOLAR

CREATE TABLE Havalimani (
    havalimani_id INT IDENTITY(1,1) PRIMARY KEY,
    kod CHAR(3) NOT NULL UNIQUE,
    ad NVARCHAR(80) NOT NULL,
    sehir NVARCHAR(40) NOT NULL
);
GO

CREATE TABLE Ucus (
    ucus_id INT IDENTITY(1,1) PRIMARY KEY,
    ucus_kodu VARCHAR(8) NOT NULL UNIQUE,
    kalkis_havalimani_id INT NOT NULL REFERENCES Havalimani(havalimani_id),
    varis_havalimani_id INT NOT NULL REFERENCES Havalimani(havalimani_id),
    kalkis_zamani DATETIME NOT NULL,
    varis_zamani DATETIME NOT NULL,
    temel_fiyat DECIMAL(10,2) NOT NULL CHECK (temel_fiyat >= 0),
    toplam_koltuk SMALLINT NOT NULL CHECK (toplam_koltuk > 0),
    bos_koltuk SMALLINT NOT NULL,
    CHECK (bos_koltuk >= 0 AND bos_koltuk <= toplam_koltuk),
    CHECK (varis_zamani > kalkis_zamani),
    CHECK (kalkis_havalimani_id <> varis_havalimani_id)
);
GO

CREATE TABLE Yolcu (
    yolcu_id INT IDENTITY(1,1) PRIMARY KEY,
    tc CHAR(11) NOT NULL UNIQUE CHECK (LEN(tc) = 11 AND tc NOT LIKE '%[^0-9]%'),
    ad NVARCHAR(30) NOT NULL,
    soyad NVARCHAR(30) NOT NULL,
    dogum_tarihi DATE NOT NULL,
    cinsiyet CHAR(1) NOT NULL CHECK (cinsiyet IN ('E', 'K')),
    telefon VARCHAR(15) NOT NULL,
    email NVARCHAR(60) NULL
);
GO

CREATE TABLE Rezervasyon (
    rezervasyon_id INT IDENTITY(1,1) PRIMARY KEY,
    pnr VARCHAR(6) NOT NULL UNIQUE,
    yolcu_id INT NOT NULL REFERENCES Yolcu(yolcu_id),
    ucus_id INT NOT NULL REFERENCES Ucus(ucus_id),
    rezervasyon_tarihi DATETIME NOT NULL DEFAULT GETDATE(),
    durum VARCHAR(10) NOT NULL DEFAULT 'Aktif' CHECK (durum IN ('Aktif', 'Iptal'))
);
GO

CREATE TABLE Bilet (
    bilet_id INT IDENTITY(1,1) PRIMARY KEY,
    rezervasyon_id INT NOT NULL UNIQUE REFERENCES Rezervasyon(rezervasyon_id),
    koltuk_no VARCHAR(4) NOT NULL,
    sinif VARCHAR(10) NOT NULL CHECK (sinif IN ('Ekonomi', 'Business')),
    fiyat DECIMAL(10,2) NOT NULL CHECK (fiyat >= 0),
    bilet_tarihi DATETIME NOT NULL DEFAULT GETDATE()
);
GO

CREATE TABLE Odeme (
    odeme_id INT IDENTITY(1,1) PRIMARY KEY,
    bilet_id INT NOT NULL REFERENCES Bilet(bilet_id),
    tutar DECIMAL(10,2) NOT NULL CHECK (tutar > 0),
    odeme_turu VARCHAR(10) NOT NULL CHECK (odeme_turu IN ('KrediKarti', 'Nakit', 'Havale')),
    odeme_tarihi DATETIME NOT NULL DEFAULT GETDATE()
);
GO

CREATE TABLE Bagaj (
    bagaj_id INT IDENTITY(1,1) PRIMARY KEY,
    bilet_id INT NOT NULL REFERENCES Bilet(bilet_id),
    agirlik_kg DECIMAL(5,2) NOT NULL CHECK (agirlik_kg > 0),
    bagaj_turu VARCHAR(10) NOT NULL CHECK (bagaj_turu IN ('El', 'Kayitli')),
    ucret DECIMAL(10,2) NOT NULL DEFAULT 0 CHECK (ucret >= 0)
);
GO

-- INDEXLER

CREATE INDEX IX_Ucus_Kalkis ON Ucus(kalkis_havalimani_id);
CREATE INDEX IX_Ucus_Varis ON Ucus(varis_havalimani_id);
CREATE INDEX IX_Ucus_Tarih ON Ucus(kalkis_zamani);
CREATE INDEX IX_Rezervasyon_Yolcu ON Rezervasyon(yolcu_id);
CREATE INDEX IX_Rezervasyon_Ucus ON Rezervasyon(ucus_id);
CREATE INDEX IX_Odeme_Bilet ON Odeme(bilet_id);
CREATE INDEX IX_Bagaj_Bilet ON Bagaj(bilet_id);
CREATE INDEX IX_Yolcu_Soyad ON Yolcu(soyad);
GO

-- TRIGGER'LAR

-- Bilet kesilince ilgili uçuşun boş koltuk sayısını azaltır.
CREATE TRIGGER trg_Bilet_KoltukDusur
ON Bilet
AFTER INSERT
AS
BEGIN
    UPDATE u
    SET u.bos_koltuk = u.bos_koltuk - i.adet
    FROM Ucus u
    INNER JOIN (
        SELECT r.ucus_id, COUNT(*) AS adet
        FROM inserted ins
        INNER JOIN Rezervasyon r ON r.rezervasyon_id = ins.rezervasyon_id
        GROUP BY r.ucus_id
    ) i ON i.ucus_id = u.ucus_id;
END
GO

-- Bilet silinince ilgili uçuşun boş koltuk sayısını geri artırır.
CREATE TRIGGER trg_Bilet_KoltukIade
ON Bilet
AFTER DELETE
AS
BEGIN
    UPDATE u
    SET u.bos_koltuk = u.bos_koltuk + d.adet
    FROM Ucus u
    INNER JOIN (
        SELECT r.ucus_id, COUNT(*) AS adet
        FROM deleted del
        INNER JOIN Rezervasyon r ON r.rezervasyon_id = del.rezervasyon_id
        GROUP BY r.ucus_id
    ) d ON d.ucus_id = u.ucus_id;
END
GO

-- VIEW'LAR

CREATE VIEW vw_Havalimani AS
SELECT h.havalimani_id, h.kod, h.ad, h.sehir,
       (SELECT COUNT(*) FROM Ucus u
        WHERE u.kalkis_havalimani_id = h.havalimani_id
           OR u.varis_havalimani_id = h.havalimani_id) AS ucus_sayisi
FROM Havalimani h;
GO

CREATE VIEW vw_Ucus AS
SELECT u.ucus_id, u.ucus_kodu,
       u.kalkis_havalimani_id, hk.kod AS kalkis_kod, hk.sehir AS kalkis_sehir,
       u.varis_havalimani_id, hv.kod AS varis_kod, hv.sehir AS varis_sehir,
       hk.kod + ' - ' + hv.kod AS rota,
       u.kalkis_zamani, u.varis_zamani, u.temel_fiyat,
       u.toplam_koltuk, u.bos_koltuk,
       u.toplam_koltuk - u.bos_koltuk AS dolu_koltuk
FROM Ucus u
INNER JOIN Havalimani hk ON hk.havalimani_id = u.kalkis_havalimani_id
INNER JOIN Havalimani hv ON hv.havalimani_id = u.varis_havalimani_id;
GO

CREATE VIEW vw_Yolcu AS
SELECT yolcu_id, tc, ad, soyad, ad + ' ' + soyad AS ad_soyad,
       dogum_tarihi, cinsiyet, telefon, email
FROM Yolcu;
GO

CREATE VIEW vw_Rezervasyon AS
SELECT r.rezervasyon_id, r.pnr, r.yolcu_id, y.ad + ' ' + y.soyad AS yolcu,
       r.ucus_id, u.ucus_kodu, hk.kod + ' - ' + hv.kod AS rota, u.kalkis_zamani,
       r.rezervasyon_tarihi, r.durum
FROM Rezervasyon r
INNER JOIN Yolcu y ON y.yolcu_id = r.yolcu_id
INNER JOIN Ucus u ON u.ucus_id = r.ucus_id
INNER JOIN Havalimani hk ON hk.havalimani_id = u.kalkis_havalimani_id
INNER JOIN Havalimani hv ON hv.havalimani_id = u.varis_havalimani_id;
GO

CREATE VIEW vw_Bilet AS
SELECT b.bilet_id, b.rezervasyon_id, r.pnr, y.ad + ' ' + y.soyad AS yolcu,
       u.ucus_kodu, b.koltuk_no, b.sinif, b.fiyat, b.bilet_tarihi
FROM Bilet b
INNER JOIN Rezervasyon r ON r.rezervasyon_id = b.rezervasyon_id
INNER JOIN Yolcu y ON y.yolcu_id = r.yolcu_id
INNER JOIN Ucus u ON u.ucus_id = r.ucus_id;
GO

CREATE VIEW vw_Odeme AS
SELECT o.odeme_id, o.bilet_id, r.pnr, y.ad + ' ' + y.soyad AS yolcu, u.ucus_kodu,
       o.tutar, o.odeme_turu, o.odeme_tarihi
FROM Odeme o
INNER JOIN Bilet b ON b.bilet_id = o.bilet_id
INNER JOIN Rezervasyon r ON r.rezervasyon_id = b.rezervasyon_id
INNER JOIN Yolcu y ON y.yolcu_id = r.yolcu_id
INNER JOIN Ucus u ON u.ucus_id = r.ucus_id;
GO

CREATE VIEW vw_Bagaj AS
SELECT bg.bagaj_id, bg.bilet_id, r.pnr, y.ad + ' ' + y.soyad AS yolcu, u.ucus_kodu,
       bg.agirlik_kg, bg.bagaj_turu, bg.ucret
FROM Bagaj bg
INNER JOIN Bilet b ON b.bilet_id = bg.bilet_id
INNER JOIN Rezervasyon r ON r.rezervasyon_id = b.rezervasyon_id
INNER JOIN Yolcu y ON y.yolcu_id = r.yolcu_id
INNER JOIN Ucus u ON u.ucus_id = r.ucus_id;
GO

-- RAPOR VIEW'LARI

-- En pahalı 5 uçuş
CREATE VIEW vw_EnPahaliUcuslar AS
SELECT TOP 5 u.ucus_id, u.ucus_kodu,
       hk.kod + ' - ' + hv.kod AS rota,
       u.kalkis_zamani, u.temel_fiyat
FROM Ucus u
INNER JOIN Havalimani hk ON hk.havalimani_id = u.kalkis_havalimani_id
INNER JOIN Havalimani hv ON hv.havalimani_id = u.varis_havalimani_id
ORDER BY u.temel_fiyat DESC;
GO

-- Yolcu bazında rezervasyon, bilet ve toplam ödeme özeti
CREATE VIEW vw_YolcuRezervasyonOzet AS
SELECT y.yolcu_id, y.ad + ' ' + y.soyad AS yolcu,
       COUNT(DISTINCT r.rezervasyon_id) AS rezervasyon_sayisi,
       COUNT(DISTINCT b.bilet_id) AS bilet_sayisi,
       ISNULL(SUM(o.tutar), 0.00) AS toplam_odeme
FROM Yolcu y
LEFT JOIN Rezervasyon r ON r.yolcu_id = y.yolcu_id
LEFT JOIN Bilet b ON b.rezervasyon_id = r.rezervasyon_id
LEFT JOIN Odeme o ON o.bilet_id = b.bilet_id
GROUP BY y.yolcu_id, y.ad, y.soyad;
GO

-- Uçuş doluluk oranları
CREATE VIEW vw_UcusDoluluk AS
SELECT u.ucus_id, u.ucus_kodu,
       hk.kod + ' - ' + hv.kod AS rota,
       u.toplam_koltuk, u.bos_koltuk,
       u.toplam_koltuk - u.bos_koltuk AS dolu_koltuk,
       CAST((u.toplam_koltuk - u.bos_koltuk) * 100.0 / u.toplam_koltuk AS DECIMAL(5,2)) AS doluluk_orani
FROM Ucus u
INNER JOIN Havalimani hk ON hk.havalimani_id = u.kalkis_havalimani_id
INNER JOIN Havalimani hv ON hv.havalimani_id = u.varis_havalimani_id;
GO

-- STORED PROCEDURE'LER

-- Havalimanı işlemleri

CREATE PROCEDURE sp_Havalimani_Select
    @havalimani_id INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT * FROM vw_Havalimani
    WHERE @havalimani_id IS NULL OR havalimani_id = @havalimani_id
    ORDER BY ad;
END
GO

CREATE PROCEDURE sp_Havalimani_Insert
    @kod CHAR(3),
    @ad NVARCHAR(80),
    @sehir NVARCHAR(40)
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO Havalimani (kod, ad, sehir) VALUES (@kod, @ad, @sehir);
    SELECT SCOPE_IDENTITY() AS yeni_id;
END
GO

CREATE PROCEDURE sp_Havalimani_Update
    @havalimani_id INT,
    @kod CHAR(3),
    @ad NVARCHAR(80),
    @sehir NVARCHAR(40)
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE Havalimani SET kod = @kod, ad = @ad, sehir = @sehir
    WHERE havalimani_id = @havalimani_id;
    IF @@ROWCOUNT = 0 RAISERROR(N'Havalimanı bulunamadı.', 16, 1);
END
GO

CREATE PROCEDURE sp_Havalimani_Delete
    @havalimani_id INT
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM Havalimani WHERE havalimani_id = @havalimani_id;
    IF @@ROWCOUNT = 0 RAISERROR(N'Havalimanı bulunamadı.', 16, 1);
END
GO

-- Uçuş işlemleri

CREATE PROCEDURE sp_Ucus_Select
    @ucus_id INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT * FROM vw_Ucus
    WHERE @ucus_id IS NULL OR ucus_id = @ucus_id
    ORDER BY kalkis_zamani;
END
GO

CREATE PROCEDURE sp_Ucus_Insert
    @ucus_kodu VARCHAR(8),
    @kalkis_havalimani_id INT,
    @varis_havalimani_id INT,
    @kalkis_zamani DATETIME,
    @varis_zamani DATETIME,
    @temel_fiyat DECIMAL(10,2),
    @toplam_koltuk SMALLINT
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO Ucus (ucus_kodu, kalkis_havalimani_id, varis_havalimani_id,
                      kalkis_zamani, varis_zamani, temel_fiyat, toplam_koltuk, bos_koltuk)
    VALUES (@ucus_kodu, @kalkis_havalimani_id, @varis_havalimani_id,
            @kalkis_zamani, @varis_zamani, @temel_fiyat, @toplam_koltuk, @toplam_koltuk);
    SELECT SCOPE_IDENTITY() AS yeni_id;
END
GO

CREATE PROCEDURE sp_Ucus_Update
    @ucus_id INT,
    @ucus_kodu VARCHAR(8),
    @kalkis_havalimani_id INT,
    @varis_havalimani_id INT,
    @kalkis_zamani DATETIME,
    @varis_zamani DATETIME,
    @temel_fiyat DECIMAL(10,2),
    @toplam_koltuk SMALLINT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE Ucus
    SET ucus_kodu = @ucus_kodu,
        kalkis_havalimani_id = @kalkis_havalimani_id,
        varis_havalimani_id = @varis_havalimani_id,
        kalkis_zamani = @kalkis_zamani,
        varis_zamani = @varis_zamani,
        temel_fiyat = @temel_fiyat,
        toplam_koltuk = @toplam_koltuk,
        bos_koltuk = bos_koltuk + (@toplam_koltuk - toplam_koltuk)
    WHERE ucus_id = @ucus_id;
    IF @@ROWCOUNT = 0 RAISERROR(N'Uçuş bulunamadı.', 16, 1);
END
GO

CREATE PROCEDURE sp_Ucus_Delete
    @ucus_id INT
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM Ucus WHERE ucus_id = @ucus_id;
    IF @@ROWCOUNT = 0 RAISERROR(N'Uçuş bulunamadı.', 16, 1);
END
GO

-- Yolcu işlemleri

CREATE PROCEDURE sp_Yolcu_Select
    @yolcu_id INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT * FROM vw_Yolcu
    WHERE @yolcu_id IS NULL OR yolcu_id = @yolcu_id
    ORDER BY ad, soyad;
END
GO

CREATE PROCEDURE sp_Yolcu_Insert
    @tc CHAR(11),
    @ad NVARCHAR(30),
    @soyad NVARCHAR(30),
    @dogum_tarihi DATE,
    @cinsiyet CHAR(1),
    @telefon VARCHAR(15),
    @email NVARCHAR(60) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO Yolcu (tc, ad, soyad, dogum_tarihi, cinsiyet, telefon, email)
    VALUES (@tc, @ad, @soyad, @dogum_tarihi, @cinsiyet, @telefon, @email);
    SELECT SCOPE_IDENTITY() AS yeni_id;
END
GO

CREATE PROCEDURE sp_Yolcu_Update
    @yolcu_id INT,
    @tc CHAR(11),
    @ad NVARCHAR(30),
    @soyad NVARCHAR(30),
    @dogum_tarihi DATE,
    @cinsiyet CHAR(1),
    @telefon VARCHAR(15),
    @email NVARCHAR(60) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE Yolcu
    SET tc = @tc,
        ad = @ad,
        soyad = @soyad,
        dogum_tarihi = @dogum_tarihi,
        cinsiyet = @cinsiyet,
        telefon = @telefon,
        email = @email
    WHERE yolcu_id = @yolcu_id;
    IF @@ROWCOUNT = 0 RAISERROR(N'Yolcu bulunamadı.', 16, 1);
END
GO

CREATE PROCEDURE sp_Yolcu_Delete
    @yolcu_id INT
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM Yolcu WHERE yolcu_id = @yolcu_id;
    IF @@ROWCOUNT = 0 RAISERROR(N'Yolcu bulunamadı.', 16, 1);
END
GO

-- Rezervasyon işlemleri

CREATE PROCEDURE sp_Rezervasyon_Select
    @rezervasyon_id INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT * FROM vw_Rezervasyon
    WHERE @rezervasyon_id IS NULL OR rezervasyon_id = @rezervasyon_id
    ORDER BY rezervasyon_tarihi DESC;
END
GO

CREATE PROCEDURE sp_Rezervasyon_Insert
    @pnr VARCHAR(6),
    @yolcu_id INT,
    @ucus_id INT,
    @durum VARCHAR(10) = 'Aktif'
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO Rezervasyon (pnr, yolcu_id, ucus_id, durum)
    VALUES (@pnr, @yolcu_id, @ucus_id, @durum);
    SELECT SCOPE_IDENTITY() AS yeni_id;
END
GO

CREATE PROCEDURE sp_Rezervasyon_Update
    @rezervasyon_id INT,
    @pnr VARCHAR(6),
    @yolcu_id INT,
    @ucus_id INT,
    @durum VARCHAR(10)
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (SELECT 1 FROM Bilet b
               INNER JOIN Rezervasyon r ON r.rezervasyon_id = b.rezervasyon_id
               WHERE b.rezervasyon_id = @rezervasyon_id AND r.ucus_id <> @ucus_id)
    BEGIN
        RAISERROR(N'Bileti kesilmiş rezervasyonun uçuşu değiştirilemez.', 16, 1);
        RETURN;
    END

    UPDATE Rezervasyon
    SET pnr = @pnr,
        yolcu_id = @yolcu_id,
        ucus_id = @ucus_id,
        durum = @durum
    WHERE rezervasyon_id = @rezervasyon_id;
    IF @@ROWCOUNT = 0 RAISERROR(N'Rezervasyon bulunamadı.', 16, 1);
END
GO

CREATE PROCEDURE sp_Rezervasyon_Delete
    @rezervasyon_id INT
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM Rezervasyon WHERE rezervasyon_id = @rezervasyon_id;
    IF @@ROWCOUNT = 0 RAISERROR(N'Rezervasyon bulunamadı.', 16, 1);
END
GO

-- Bilet işlemleri

CREATE PROCEDURE sp_Bilet_Select
    @bilet_id INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT * FROM vw_Bilet
    WHERE @bilet_id IS NULL OR bilet_id = @bilet_id
    ORDER BY bilet_id DESC;
END
GO

CREATE PROCEDURE sp_Bilet_Insert
    @rezervasyon_id INT,
    @koltuk_no VARCHAR(4),
    @sinif VARCHAR(10),
    @fiyat DECIMAL(10,2)
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM Rezervasyon WHERE rezervasyon_id = @rezervasyon_id)
    BEGIN
        RAISERROR(N'Rezervasyon bulunamadı.', 16, 1);
        RETURN;
    END

    IF EXISTS (SELECT 1 FROM Rezervasyon WHERE rezervasyon_id = @rezervasyon_id AND durum = 'Iptal')
    BEGIN
        RAISERROR(N'İptal edilmiş rezervasyon için bilet kesilemez.', 16, 1);
        RETURN;
    END

    IF EXISTS (SELECT 1 FROM Bilet WHERE rezervasyon_id = @rezervasyon_id)
    BEGIN
        RAISERROR(N'Bu rezervasyon için zaten bilet kesilmiş.', 16, 1);
        RETURN;
    END

    IF EXISTS (SELECT 1 FROM Rezervasyon r
               INNER JOIN Ucus u ON u.ucus_id = r.ucus_id
               WHERE r.rezervasyon_id = @rezervasyon_id AND u.bos_koltuk = 0)
    BEGIN
        RAISERROR(N'Bu uçuşta boş koltuk kalmadı.', 16, 1);
        RETURN;
    END

    INSERT INTO Bilet (rezervasyon_id, koltuk_no, sinif, fiyat)
    VALUES (@rezervasyon_id, @koltuk_no, @sinif, @fiyat);

    SELECT SCOPE_IDENTITY() AS yeni_id;
END
GO

CREATE PROCEDURE sp_Bilet_Update
    @bilet_id INT,
    @koltuk_no VARCHAR(4),
    @sinif VARCHAR(10),
    @fiyat DECIMAL(10,2)
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE Bilet
    SET koltuk_no = @koltuk_no,
        sinif = @sinif,
        fiyat = @fiyat
    WHERE bilet_id = @bilet_id;
    IF @@ROWCOUNT = 0 RAISERROR(N'Bilet bulunamadı.', 16, 1);
END
GO

CREATE PROCEDURE sp_Bilet_Delete
    @bilet_id INT
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (SELECT 1 FROM Odeme WHERE bilet_id = @bilet_id)
       OR EXISTS (SELECT 1 FROM Bagaj WHERE bilet_id = @bilet_id)
    BEGIN
        RAISERROR(N'Bu bilete ait ödeme veya bagaj kayıtları var. Önce onları silin.', 16, 1);
        RETURN;
    END

    DELETE FROM Bilet WHERE bilet_id = @bilet_id;
    IF @@ROWCOUNT = 0 RAISERROR(N'Bilet bulunamadı.', 16, 1);
END
GO

-- Ödeme işlemleri

CREATE PROCEDURE sp_Odeme_Select
    @odeme_id INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT * FROM vw_Odeme
    WHERE @odeme_id IS NULL OR odeme_id = @odeme_id
    ORDER BY odeme_tarihi DESC;
END
GO

CREATE PROCEDURE sp_Odeme_Insert
    @bilet_id INT,
    @tutar DECIMAL(10,2),
    @odeme_turu VARCHAR(10)
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO Odeme (bilet_id, tutar, odeme_turu)
    VALUES (@bilet_id, @tutar, @odeme_turu);
    SELECT SCOPE_IDENTITY() AS yeni_id;
END
GO

CREATE PROCEDURE sp_Odeme_Update
    @odeme_id INT,
    @bilet_id INT,
    @tutar DECIMAL(10,2),
    @odeme_turu VARCHAR(10)
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE Odeme
    SET bilet_id = @bilet_id,
        tutar = @tutar,
        odeme_turu = @odeme_turu
    WHERE odeme_id = @odeme_id;
    IF @@ROWCOUNT = 0 RAISERROR(N'Ödeme bulunamadı.', 16, 1);
END
GO

CREATE PROCEDURE sp_Odeme_Delete
    @odeme_id INT
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM Odeme WHERE odeme_id = @odeme_id;
    IF @@ROWCOUNT = 0 RAISERROR(N'Ödeme bulunamadı.', 16, 1);
END
GO

-- Bagaj işlemleri

CREATE PROCEDURE sp_Bagaj_Select
    @bagaj_id INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT * FROM vw_Bagaj
    WHERE @bagaj_id IS NULL OR bagaj_id = @bagaj_id
    ORDER BY bagaj_id DESC;
END
GO

CREATE PROCEDURE sp_Bagaj_Insert
    @bilet_id INT,
    @agirlik_kg DECIMAL(5,2),
    @bagaj_turu VARCHAR(10),
    @ucret DECIMAL(10,2) = 0
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO Bagaj (bilet_id, agirlik_kg, bagaj_turu, ucret)
    VALUES (@bilet_id, @agirlik_kg, @bagaj_turu, @ucret);
    SELECT SCOPE_IDENTITY() AS yeni_id;
END
GO

CREATE PROCEDURE sp_Bagaj_Update
    @bagaj_id INT,
    @bilet_id INT,
    @agirlik_kg DECIMAL(5,2),
    @bagaj_turu VARCHAR(10),
    @ucret DECIMAL(10,2) = 0
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE Bagaj
    SET bilet_id = @bilet_id,
        agirlik_kg = @agirlik_kg,
        bagaj_turu = @bagaj_turu,
        ucret = @ucret
    WHERE bagaj_id = @bagaj_id;
    IF @@ROWCOUNT = 0 RAISERROR(N'Bagaj kaydı bulunamadı.', 16, 1);
END
GO

CREATE PROCEDURE sp_Bagaj_Delete
    @bagaj_id INT
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM Bagaj WHERE bagaj_id = @bagaj_id;
    IF @@ROWCOUNT = 0 RAISERROR(N'Bagaj kaydı bulunamadı.', 16, 1);
END
GO

-- Rapor işlemleri

CREATE PROCEDURE sp_Rapor_EnPahaliUcuslar
AS
BEGIN
    SET NOCOUNT ON;
    SELECT * FROM vw_EnPahaliUcuslar;
END
GO

CREATE PROCEDURE sp_Rapor_YolcuRezervasyonOzet
AS
BEGIN
    SET NOCOUNT ON;
    SELECT * FROM vw_YolcuRezervasyonOzet ORDER BY toplam_odeme DESC;
END
GO

CREATE PROCEDURE sp_Rapor_UcusDoluluk
AS
BEGIN
    SET NOCOUNT ON;
    SELECT * FROM vw_UcusDoluluk ORDER BY doluluk_orani DESC, ucus_kodu;
END
GO

-- ÖRNEK VERİLER

INSERT INTO Havalimani (kod, ad, sehir) VALUES
('IST', N'İstanbul Havalimanı', N'İstanbul'),
('SAW', N'İstanbul Sabiha Gökçen Havalimanı', N'İstanbul'),
('ESB', N'Ankara Esenboğa Havalimanı', N'Ankara'),
('ADB', N'İzmir Adnan Menderes Havalimanı', N'İzmir'),
('AYT', N'Antalya Havalimanı', N'Antalya'),
('TZX', N'Trabzon Havalimanı', N'Trabzon'),
('FRA', N'Frankfurt Havalimanı', N'Frankfurt'),
('LHR', N'Londra Heathrow Havalimanı', N'Londra');

INSERT INTO Ucus (ucus_kodu, kalkis_havalimani_id, varis_havalimani_id, kalkis_zamani, varis_zamani, temel_fiyat, toplam_koltuk, bos_koltuk) VALUES
('BH2100', 1, 3, '2026-12-22T07:00:00', '2026-12-22T08:05:00', 1450.00, 180, 180),
('BH2402', 1, 4, '2026-12-22T09:30:00', '2026-12-22T10:45:00', 1890.00, 180, 180),
('BH0810', 1, 7, '2026-12-23T10:15:00', '2026-12-23T12:30:00', 8950.00, 300, 300),
('BH1985', 1, 8, '2026-12-23T14:00:00', '2026-12-23T16:20:00', 9450.00, 300, 300),
('PC2204', 2, 5, '2026-12-24T08:20:00', '2026-12-24T09:35:00', 1120.00, 189, 189),
('PC2710', 2, 6, '2026-12-24T18:45:00', '2026-12-24T20:20:00', 1390.00, 189, 189),
('BH2410', 1, 5, '2026-12-25T08:00:00', '2026-12-25T09:15:00', 1620.00, 220, 220),
('BH0820', 7, 1, '2026-12-26T15:00:00', '2026-12-26T19:10:00', 8250.00, 300, 300),
('PC2812', 2, 3, '2026-12-27T07:15:00', '2026-12-27T08:20:00', 1350.00, 180, 180),
('BH2120', 1, 6, '2026-12-28T12:00:00', '2026-12-28T13:35:00', 1350.00, 180, 180);

INSERT INTO Yolcu (tc, ad, soyad, dogum_tarihi, cinsiyet, telefon, email) VALUES
('12345678901', N'Ahmet', N'Yılmaz', '1988-04-12', 'E', '05321234567', N'ahmet.yilmaz@gmail.com'),
('23456789012', N'Elif', N'Kaya', '1993-09-25', 'K', '05339876543', N'elif.kaya@hotmail.com'),
('34567890123', N'Mehmet', N'Demir', '1979-01-18', 'E', '05441112233', N'mehmet.demir@gmail.com'),
('45678901234', N'Zeynep', N'Çelik', '2001-06-30', 'K', '05052223344', N'zeynep.celik@outlook.com'),
('56789012345', N'Mustafa', N'Şahin', '1965-11-05', 'E', '05364445566', N'mustafa.sahin@gmail.com'),
('67890123456', N'Ayşe', N'Yıldız', '1990-03-22', 'K', '05557778899', N'ayse.yildiz@gmail.com'),
('78901234567', N'Emre', N'Çetin', '1984-07-14', 'E', '05321119988', NULL),
('89012345678', N'Merve', N'Aydın', '1996-12-03', 'K', '05442223311', N'merve.aydin@hotmail.com');

INSERT INTO Rezervasyon (pnr, yolcu_id, ucus_id, rezervasyon_tarihi, durum) VALUES
('K7M2QX', 1, 1,  '2026-12-10T09:15:00', 'Aktif'),
('T4R9BZ', 2, 2,  '2026-12-10T10:02:00', 'Aktif'),
('H2W8LP', 3, 3,  '2026-12-11T14:30:00', 'Aktif'),
('Y6N3CD', 4, 5,  '2026-12-11T16:45:00', 'Aktif'),
('P9V5KA', 5, 1,  '2026-12-12T08:20:00', 'Aktif'),
('F3J7RT', 6, 7,  '2026-12-12T11:05:00', 'Aktif'),
('M8C2XE', 7, 9,  '2026-12-12T15:40:00', 'Aktif'),
('B5Q9HN', 8, 4,  '2026-12-13T09:50:00', 'Aktif'),
('Z4D7WS', 1, 8,  '2026-12-13T13:25:00', 'Iptal'),
('N2G6YU', 2, 10, '2026-12-14T10:35:00', 'Aktif');

-- Bilet kayıtları eklenince trigger uçuşların boş koltuk sayısını otomatik azaltır.
INSERT INTO Bilet (rezervasyon_id, koltuk_no, sinif, fiyat, bilet_tarihi) VALUES
(1, '12A', 'Ekonomi',  1450.00,  '2026-12-10T09:20:00'),
(2, '14C', 'Ekonomi',  1890.00,  '2026-12-10T10:10:00'),
(3, '3A',  'Business', 16150.00, '2026-12-11T14:40:00'),
(4, '7F',  'Ekonomi',  1120.00,  '2026-12-11T16:50:00'),
(5, '8A',  'Ekonomi',  1450.00,  '2026-12-12T08:30:00'),
(6, '15D', 'Ekonomi',  1620.00,  '2026-12-12T11:15:00'),
(7, '22A', 'Ekonomi',  1350.00,  '2026-12-12T15:50:00'),
(8, '2B',  'Business', 16990.00, '2026-12-13T10:00:00');

INSERT INTO Odeme (bilet_id, tutar, odeme_turu, odeme_tarihi) VALUES
(1, 1450.00,  'KrediKarti', '2026-12-10T09:20:00'),
(2, 1890.00,  'KrediKarti', '2026-12-10T10:10:00'),
(3, 16150.00, 'Havale',     '2026-12-11T14:40:00'),
(4, 1120.00,  'Nakit',      '2026-12-11T16:50:00'),
(5, 1450.00,  'KrediKarti', '2026-12-12T08:30:00'),
(6, 1620.00,  'KrediKarti', '2026-12-12T11:15:00'),
(7, 1350.00,  'Nakit',      '2026-12-12T15:50:00'),
(8, 10000.00, 'KrediKarti', '2026-12-13T10:00:00'),
(8, 6990.00,  'Havale',     '2026-12-13T10:05:00');

INSERT INTO Bagaj (bilet_id, agirlik_kg, bagaj_turu, ucret) VALUES
(1, 15.00, 'Kayitli', 450.00),
(3, 25.00, 'Kayitli', 0.00),
(4, 7.00,  'El',      0.00),
(6, 20.00, 'Kayitli', 600.00),
(8, 8.00,  'El',      0.00),
(8, 25.00, 'Kayitli', 0.00);

PRINT N'BetulHavaYollariDB kurulumu başarıyla tamamlandı.';
GO
