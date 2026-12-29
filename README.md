# Etüt Merkezi Otomasyonu

C# Windows Forms (.NET Framework 4.7.2) ve Microsoft SQL Server ile 3 katmanlı mimaride (UI - BLL - DAL + Entity) geliştirilmiş etüt merkezi yönetim sistemidir.

## Modüller
- **Giriş ve Yetkilendirme:** Yönetici (`Yonetici`) ve Sekreter (`Sekreter`) rolleri, kullanıcı bazlı tablo yetkileri.
- **Öğrenci ve Veli:** Kayıt, güncelleme, silme, canlı arama, hızlı veli ekleme (`+`) ve CSV içe/dışa aktarma.
- **Sınıf ve Öğretmen:** Sınıf/kapasite yönetimi ve hızlı öğretmen ekleme (`+`).
- **Kayıt ve Tahsilat:** Kursa kayıt, kontenjan ve borç kontrolü, ödeme alma, ödeme geçmişi ve tahsilat silme.
- **Raporlar:** Borçlu öğrenciler, sınıf doluluk, öğrenci arama, silinmiş öğrenciler ve tahsilat özeti; CSV ve PDF kaydı.
- **Yönetim / Yedekleme (yalnızca Yönetici):** Kullanıcı ekleme, tablo yetkileri, `.bak` yedek alma ve geri dönme (yalnızca yerel SQL Server'da çalışır).

## Kurulum
1. `EtutMerkeziOtomasyonu.sln` dosyasını Visual Studio ile açıp **F5** ile çalıştırın.
2. Uygulama uzak MSSQL sunucusundaki `db90644` veritabanına bağlanır; internet bağlantısı gerekir (yerel SQL Server gerekmez).
3. İlk kurulum için `SQLkodlarım.sql` dosyasını veritabanına yüklemeniz yeterlidir.

## Giriş Bilgileri
| Rol | Kullanıcı Adı | Şifre |
| --- | --- | --- |
| Yönetici | `admin` | `1234` |
| Sekreter | `sekreter` | `1234` |