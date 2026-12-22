# Betül Hava Yolları Otomasyonu

C# WinForms ve Microsoft SQL Server ile geliştirilmiş, uçuş ve rezervasyon süreçlerini tek ekrandan yöneten masaüstü otomasyonu. Proje; havalimanı, uçuş, yolcu, rezervasyon, bilet, ödeme ve bagaj kayıtlarının eklenmesi, listelenmesi, güncellenmesi ve silinmesi işlemlerini saklı yordamlar üzerinden gerçekleştirir.

## Özellikler

- 7 modül tek ana ekranda sekmeler halinde: Uçuşlar, Havalimanları, Yolcular, Rezervasyonlar, Biletler, Ödemeler ve Bagajlar.
- Her modülde `LİSTELE`, `Ekle`, `Güncelle`, `Sil` ve `Güncelleme Başlat` işlemleri.
- Tablolar açılışta boş gelir; boş tablo alanının ortasında "Uçuş listesini görmek için LİSTELE butonuna basınız." gibi bilgilendirme yazısı görünür.
- Kayıtlar `LİSTELE` butonuna basıldığında ekranda listelenir ve bilgilendirme yazısı kaybolur.
- Tüm veritabanı işlemleri parametreli saklı yordamlarla (`CommandType.StoredProcedure`) yapılır; arayüzde gömülü SQL cümlesi bulunmaz.
- Bilet eklendiğinde uçuşun boş koltuk sayısı azalır, bilet silindiğinde otomatik olarak geri artar (trigger).
- Rezervasyon PNR kodu otomatik üretilir; uçuş kodu `BHxxxx` biçimindedir.
- Giriş ekranı veritabanı bağlantısını kontrol eder, bağlantı kurulduğunda ana ekrana yönlendirir.
- Ana ekrandaki `Çıkış Yap` butonu onay sorduktan sonra oturumu kapatıp giriş ekranına döner.
- Tiffany yeşili arayüz, beyaz veri tabloları ve uçak simgeleriyle sade bir tasarım.

## Ekran Görüntüleri

| Giriş | Uçuşlar |
| --- | --- |
| <img src="docs/screenshots/00_giris.png" width="400"> | <img src="docs/screenshots/01_ucuslar.png" width="400"> |

| Havalimanları | Yolcular |
| --- | --- |
| <img src="docs/screenshots/02_havalimanlari.png" width="400"> | <img src="docs/screenshots/03_yolcular.png" width="400"> |

| Rezervasyonlar | Biletler |
| --- | --- |
| <img src="docs/screenshots/04_rezervasyonlar.png" width="400"> | <img src="docs/screenshots/05_biletler.png" width="400"> |

| Ödemeler | Bagajlar |
| --- | --- |
| <img src="docs/screenshots/06_odemeler.png" width="400"> | <img src="docs/screenshots/07_bagajlar.png" width="400"> |

## Veritabanı

Veritabanı adı: `BetulHavaYollariDB`. Tablolar 3. normal formda tasarlanmış, birincil ve yabancı anahtarlarla ilişkilendirilmiştir.

![Veritabanı Diyagramı](docs/veritabani_diyagrami.png)

```mermaid
erDiagram
    Havalimani ||--o{ Ucus : kalkis
    Havalimani ||--o{ Ucus : varis
    Yolcu ||--o{ Rezervasyon : yapar
    Ucus ||--o{ Rezervasyon : icerir
    Rezervasyon ||--|| Bilet : olusturur
    Bilet ||--o{ Odeme : odemesi
    Bilet ||--o{ Bagaj : bagaji

    Havalimani {
        int havalimani_id PK
        char kod
        nvarchar ad
        nvarchar sehir
    }
    Ucus {
        int ucus_id PK
        varchar ucus_kodu
        int kalkis_havalimani_id FK
        int varis_havalimani_id FK
        datetime kalkis_zamani
        datetime varis_zamani
        decimal temel_fiyat
        smallint toplam_koltuk
        smallint bos_koltuk
    }
    Yolcu {
        int yolcu_id PK
        char tc
        nvarchar ad
        nvarchar soyad
        date dogum_tarihi
        nvarchar cinsiyet
        varchar telefon
        nvarchar email
    }
    Rezervasyon {
        int rezervasyon_id PK
        varchar pnr
        int yolcu_id FK
        int ucus_id FK
        datetime rezervasyon_tarihi
        varchar durum
    }
    Bilet {
        int bilet_id PK
        int rezervasyon_id FK
        varchar koltuk_no
        varchar sinif
        decimal fiyat
        datetime bilet_tarihi
    }
    Odeme {
        int odeme_id PK
        int bilet_id FK
        decimal tutar
        varchar odeme_turu
        datetime odeme_tarihi
    }
    Bagaj {
        int bagaj_id PK
        int bilet_id FK
        decimal agirlik_kg
        nvarchar bagaj_turu
        decimal ucret
    }
```

### Veritabanı Nesneleri

- 7 tablo: `Havalimani`, `Ucus`, `Yolcu`, `Rezervasyon`, `Bilet`, `Odeme`, `Bagaj`
- 28 saklı yordam: her tablo için `sp_<Tablo>_Select`, `_Insert`, `_Update`, `_Delete`
- 7 görünüm: `vw_Havalimani`, `vw_Ucus`, `vw_Yolcu`, `vw_Rezervasyon`, `vw_Bilet`, `vw_Odeme`, `vw_Bagaj`
- 2 trigger: `trg_Bilet_KoltukDusur`, `trg_Bilet_KoltukIade`
- 8 indeks: yabancı anahtar ve sık sorgulanan alanlar üzerinde
- Örnek veriler: 8 havalimanı, 10 uçuş ve 10 rezervasyon

## Kurulum

1. Bilgisayarda SQL Server (Express) kurulu olmalıdır.
2. `Database/BetulHavaYollariDB.sql` dosyasını SQL Server Management Studio ile açıp çalıştırın. Betül Hava Yolları veritabanı sıfırdan oluşturulur, tablolar ve örnek veriler eklenir.
3. Visual Studio 2022 ile `BetulHavaYollariOtomasyonu.sln` dosyasını açın.
4. `BetulHavaYollariOtomasyonu/App.config` içindeki bağlantı cümlesini kendi SQL Server kurulumunuza göre düzenleyin:

```xml
<add name="BetulHavaYollariDBConnectionString"
     connectionString="Data Source=.;Initial Catalog=BetulHavaYollariDB;Integrated Security=True"
     providerName="System.Data.SqlClient" />
```

5. Projeyi derleyip (`F5`) çalıştırın. Giriş ekranında `BAĞLAN` butonuna tıkladığınızda bağlantı kontrol edilir ve ana ekran açılır.

## Kullanım

- Bir sekmede kayıtları görmek için `LİSTELE` butonuna basın.
- Yeni kayıt için alanları doldurup `Ekle`, seçili kaydı değiştirmek için `Güncelle` butonunu kullanın.
- Listeden bir satır seçip `Güncelleme Başlat` butonuna bastığınızda kayıt bilgileri forma aktarılır.
- Silmek için listeden kaydı seçip `Sil` butonuna basın.

## Proje Yapısı

```
BetulHavaYollariOtomasyonu.sln
BetulHavaYollariOtomasyonu/
    GirisForm.cs              Bağlantı kontrolü ve yönlendirme
    MainForm.cs               ADO.NET işlemleri ve form mantığı
    App.config                Bağlantı cümlesi
    Resources/                Uçak simgeleri
Database/
    BetulHavaYollariDB.sql    Tablolar, yordamlar, görünümler, triggerlar, örnek veriler
docs/screenshots/             Ekran görüntüleri
docs/veritabani_diyagrami.png Veritabanı diyagramı görseli
```

## Kullanılan Teknolojiler

- C# (.NET Framework 4.7.2)
- Windows Forms
- Microsoft SQL Server
- ADO.NET (`SqlConnection`, `SqlCommand`, `SqlDataAdapter`)
