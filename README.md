# Etüt Merkezi Kayıt ve Takip Otomasyonu

C# Windows Forms (.NET Framework 4.7.2) ve Microsoft SQL Server (DershaneDB) kullanılarak **3 Katmanlı Mimari (UI - BLL - DAL + Entity)** ile geliştirilmiş dershane / etüt merkezi yönetim sistemidir.

## Özellikler ve Modüller
- **Kullanıcı Girişi ve Rol Yetkilendirme:** Yönetici (`Yonetici`) ve Sekreter (`Sekreter`) rolleri.
- **Öğrenci & Veli Yönetimi:** `INNER JOIN` ile listeleme, TC Kimlik 11 hane & benzersizlik kontrolü, `[+]` ile dinamik veli ekleme.
- **Sınıf & Öğretmen Yönetimi:** `LEFT JOIN` ile listeleme, kapasite kontrolü, `[+]` ile dinamik öğretmen ekleme, öğrencisi olan sınıfı silme koruması.
- **Kurs Kayıt & Tahsilat Yönetimi:** 4 tablolu `JOIN + GROUP BY + SUM` ile anlık borç takibi, sınıf kontenjan kontrolü, kalan borçtan fazla ödeme engeli ve ödeme geçmişi makbuzları.

## Kurulum (Nasıl Çalıştırılır?)
1. `EtutMerkeziOtomasyonu.sln` dosyasını **Visual Studio** ile açıp **F5** ile çalıştırın (veya doğrudan `BASLAT.bat` dosyasına tıklayın).
2. Program, uzak MSSQL sunucusundaki `db90644` veritabanına bağlanır; bağlantı bilgisi `App.config` içindeki `DershaneDBConnection` kaydından okunur. İnternet bağlantısı gerekir, yerel SQL Server gerekmez.
3. Yalnızca ilk kurulumda `SQLkodlarım.sql` dosyası, sunucu panelindeki **Import SQL** özelliği veya SSMS ile uzak veritabanına yüklenir.

## Hazır Giriş Bilgileri
| Rol | Kullanıcı Adı | Şifre |
| --- | --- | --- |
| Yönetici | `admin` | `1234` |
| Sekreter | `sekreter` | `1234` |
