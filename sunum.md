# Etüt Merkezi Otomasyonu: Sunum Taslağı

---

## Slayt 1: Etüt Merkezi Otomasyonu

**Ekrandaki maddeler**
- Etüt merkezleri için kayıt ve takip otomasyonu
- Amaç: öğrenci, sınıf ve ödeme işlemlerini tek programda toplamak
- Arayüz: C# Windows Forms (.NET Framework 4.7.2)
- Veritabanı: Microsoft SQL Server, erişim ADO.NET (`System.Data.SqlClient`) ile

**Konuşmacı notu**
> Hocam, projem bir etüt merkezinin günlük kayıt ve ödeme işlerini yöneten bir masaüstü uygulaması. C# Windows Forms ile geliştirdim, veriler uzak bir MSSQL sunucusunda tutuluyor. Önce çözdüğü problemi, ardından mimariyi, veritabanını ve ekranları anlatacağım.

---

## Slayt 2: Problem ve Çözüm

**Ekrandaki maddeler**
- **Dağınık bilgi:** öğrenci, veli, sınıf ve öğretmen kayıtları tek veritabanında
- **Borç takibi:** ödenen tutar ve kalan borç otomatik hesaplanıyor
- **Kontenjan aşımı:** dolu sınıfa yeni kayıt engelleniyor
- **Yetkisiz silme:** silme işlemlerini yalnızca Yönetici rolü yapabiliyor

**Konuşmacı notu**
> Bu bilgiler defterde veya ayrı dosyalarda tutulduğunda kimin ne kadar borcu kaldığını ya da hangi sınıfın dolduğunu takip etmek zorlaşır. Program bu hesapları ve kontrolleri kendisi yapıyor. Böylece hatalı kayıt ve fazla ödeme gibi durumlar daha işlem sırasında engelleniyor.

---

## Slayt 3: Proje Mimarisi ve Klasör Yapısı

**Ekrandaki maddeler**
- **Arayüz (formlar):** kullanıcıdan veriyi alır, sonucu gösterir
- **`BLL/`:** iş kuralları (ör. `BLLKayit.cs`, `BLLTahsilat.cs`)
- **`DAL/`:** SQL sorguları; ortak bağlantı `Baglanti.cs` içinde, adresi `App.config` dosyasından gelir
- **`Entity/`:** katmanlar arasında veri taşıyan sınıflar (ör. `EntityOgrenci.cs`)

**Konuşmacı notu**
> Projede üç katmanlı mimari kullandım: form doğrudan SQL çalıştırmıyor, önce BLL'e, BLL de DAL'a gidiyor. Örneğin öğrenci eklerken `FormOgrenci`, `BLLOgrenci`'yi çağırıyor; kurallar geçerse `DALOgrenci` kaydı veritabanına yazıyor. Bu sayede bir iş kuralı değiştiğinde yalnızca ilgili BLL sınıfını düzenlemek yetiyor.

---

## Slayt 4: Veritabanı Yapısı

**Ekrandaki maddeler**
- Uzak MSSQL sunucusunda `db90644` veritabanı, `SQLkodlarım.sql` içinde tanımlı 7 tablo
- `Veliler` → `Ogrenciler` ve `Ogretmenler` → `Siniflar` (rehber öğretmen): bire çok
- `Ogrenciler` → `Kayitlar` ← `Siniflar`: öğrenci ile sınıfı bağlayan ara tablo
- `Kayitlar` → `Tahsilatlar`: bir kayda birden fazla ödeme; `Kullanicilar` bağımsız giriş tablosu

**Konuşmacı notu**
> Merkezdeki tablo `Kayitlar`: öğrenciyi sınıfa bağlıyor ve kurs ücretini tutuyor, ödemeler de `Tahsilatlar` üzerinden bu kayda bağlanıyor. Bir öğrenci silindiğinde kayıtları ve ödemeleri `ON DELETE CASCADE` ile birlikte siliniyor. Öğretmen silinirse `ON DELETE SET NULL` sayesinde sınıf kalıyor, yalnızca rehber öğretmen alanı boşalıyor.

---

## Slayt 5: Öne Çıkan Modüller ve Ekranlar

**Ekrandaki maddeler**
- **`Form1` ve `FormAnaMenu`:** kullanıcı girişi ve modüllere geçiş
- **`FormOgrenci`:** öğrenci ekleme, güncelleme, silme; `+` ile `FormVeliEkle`
- **`FormSinif`:** sınıf, kapasite ve rehber öğretmen; `+` ile `FormOgretmenEkle`
- **`FormKayitTahsilat`:** kursa kayıt, ödeme alma, kalan borç ve ödeme geçmişi

**Konuşmacı notu**
> Giriş yapan kullanıcının adı ve rolü ana menüde görünüyor, oradan üç modüle geçiliyor. `+` düğmeleri sayesinde öğrenci eklerken ekrandan çıkmadan yeni veli tanımlanabiliyor ve eklenen veli otomatik seçiliyor. En kapsamlı ekran `FormKayitTahsilat`; kalan borç burada dört tabloyu birleştiren tek bir sorguyla hesaplanıyor.

---

## Slayt 6: Giriş Ekranı ve Ana Menü

**Eklenecek ekran görüntüleri**
- Giriş ekranı (Form1)
- Ana menü (FormAnaMenu)

**Ekrandaki maddeler**
- **Kullanıcı girişi:** Hatalı bilgide uyarı verilir, menü açılmaz
- **Kontrol paneli:** Kullanıcı adı ve rolü üstte görünür

**Konuşmacı notu**
> Program bu giriş ekranıyla açılıyor. Kullanıcı adı ve şifre veritabanındaki Kullanicilar tablosundan kontrol ediliyor; bilgiler yanlışsa uyarı çıkıyor. Giriş başarılıysa ana menü açılıyor, üstte kullanıcının adı ve rolü yazıyor. Üç modüle buradan geçiliyor.

---

## Slayt 7: Öğrenci ve Veli İşlemleri

**Eklenecek ekran görüntüleri**
- Öğrenci ve veli yönetimi (FormOgrenci)
- Yeni veli kaydı (FormVeliEkle)

**Ekrandaki maddeler**
- **Öğrenci kaydı:** TC Kimlik No 11 haneli olmalı, aynı numara ikinci kez kaydedilemez
- **"+" ile hızlı veli:** Eklenen veli, öğrenci formunda otomatik seçilir

**Konuşmacı notu**
> Tablodan bir öğrenciye tıklayınca bilgileri forma geliyor, buradan güncellenebiliyor veya silinebiliyor. TC Kimlik numarasının 11 haneli olması ve daha önce kaydedilmemiş olması kontrol ediliyor. Veli listede yoksa artı düğmesiyle bu küçük pencere açılıyor; kaydedince yeni veli öğrenci formunda seçili geliyor.

---

## Slayt 8: Sınıf ve Öğretmen İşlemleri

**Eklenecek ekran görüntüleri**
- Sınıf ve öğretmen yönetimi (FormSinif)
- Yeni öğretmen kaydı (FormOgretmenEkle)

**Ekrandaki maddeler**
- **Sınıf tanımı:** Kapasite 1 ile 100 arasında, kayıtlı öğrencisi olan sınıf silinemez
- **"+" ile hızlı öğretmen:** Eklenen öğretmen, sınıf formunda otomatik seçilir

**Konuşmacı notu**
> Her sınıfın adı, kapasitesi ve rehber öğretmeni burada tanımlanıyor. Kapasite önemli, çünkü kurs kaydında kontenjan kontrolü bu değere göre yapılıyor. Aynı isimde ikinci sınıf açılamıyor, içinde kayıtlı öğrenci olan sınıf da silinemiyor. Öğretmen ekleme penceresi, veli ekleme ile aynı mantıkta çalışıyor.

---

## Slayt 9: Kayıt ve Tahsilat İşlemleri

**Eklenecek ekran görüntüleri**
- Kurs kayıt ve tahsilat yönetimi (FormKayitTahsilat)

**Ekrandaki maddeler**
- **Kursa kaydet:** Öğrenci, sınıf ve toplam ücret seçilir
- **Ödeme al:** Tutar, kalan borçtan otomatik düşülür
- **Geçmişi gör:** Ödemeler tarih ve tutarıyla listelenir

**Konuşmacı notu**
> Projenin en kapsamlı ekranı bu. Önce öğrenciyi bir sınıfa toplam ücretle kaydediyoruz. Tablodan kaydı seçince kalan borç görünüyor, ödeme alınca borç hemen güncelleniyor. Ödeme Geçmişi düğmesi de o kayda ait bütün ödemeleri tarih ve tutarıyla listeliyor.

---

## Slayt 10: İş Kuralları Çalışırken

**Eklenecek ekran görüntüleri**
- Kontenjan uyarısı
- Fazla ödeme uyarısı
- Silme yetkisi uyarısı

**Ekrandaki maddeler**
- **Dolu sınıfa kayıt alınmaz:** Mevcut öğrenci sayısı kapasiteyle karşılaştırılır
- **Borçtan fazla ödeme alınmaz:** Girilen tutar kalan borcu aşarsa işlem durur
- **Silme yetkisi yalnızca Yöneticide:** Sekreter rolü silmeyi denerse uyarı görür

**Konuşmacı notu**
> Baştaki problem slaytında söylediğim kontrollerin programdaki karşılığı bu uyarılar. Sınıf doluysa kayıt alınmıyor, kalan borçtan fazla ödeme girilemiyor, Sekreter rolündeki kullanıcı silme yapamıyor. Bu kuralların hepsi BLL katmanında, yani formdan bağımsız olarak çalışıyor.

---

## Slayt 11: Teknik Detaylar ve Güvenlik

**Ekrandaki maddeler**
- Bağlantı bilgisi kodda değil, `App.config` içinde (`DershaneDBConnection`)
- `Encrypt=True` ile şifreli bağlantı, `Connection Timeout=10` ile en fazla 10 saniye bekleme
- Açılışta `BaglantiKur()` kontrolü: `try-catch` ile yakalanan hata kullanıcıya gösterilir
- Parametreli sorgular (SQL Injection'a karşı) ve silmede rol kontrolü

**Konuşmacı notu**
> Sunucu değişirse kodu yeniden derlemeden yalnızca yapılandırma dosyasını güncellemek yeterli. Program açılırken bağlantıyı deniyor; ulaşamazsa uyarı verip giriş ekranını açmadan kapanıyor. Kullanıcıdan gelen değerler sorgulara metin olarak eklenmiyor, `@p1` gibi parametrelerle gönderiliyor.

---

## Slayt 12: Kurulum ve Çalıştırma

**Ekrandaki maddeler**
- `EtutMerkeziOtomasyonu.sln` Visual Studio ile açılır, **F5** ile derlenip çalıştırılır
- Derlendikten sonra `BASLAT.bat` ile doğrudan açılabilir
- İnternet bağlantısı gerekir, yerel SQL Server kurulumu gerekmez
- `SQLkodlarım.sql` yalnızca ilk kurulumda uzak veritabanına yüklenir

**Konuşmacı notu**
> `BASLAT.bat` derleme yapmıyor, `bin\Debug` klasöründeki hazır programı başlatıyor; dosya yoksa önce Visual Studio ile derlenmesi gerektiğini söylüyor. Veritabanı uzak sunucuda olduğu için programı çalıştıran bilgisayara SQL Server kurmaya gerek yok. Tablolar SQL dosyasıyla bir kez oluşturuluyor, sonraki kullanımlarda bu adıma gerek kalmıyor.

---

## Slayt 13: Sonuç ve Geliştirilebilecek Özellikler

**Ekrandaki maddeler**
- **Mevcut durum:** giriş, öğrenci/veli, sınıf/öğretmen ve kayıt/tahsilat modülleri hazır
- **Geliştirme 1:** kullanıcı şifrelerini düz metin yerine hash'lenmiş saklamak
- **Geliştirme 2:** açılıştaki hata yönetimini tüm veritabanı işlemlerine yaymak
- **Geliştirme 3:** tahsilat iptali için ekran eklemek (`BLLTahsilat.TahsilatSil` hazır, arayüzü yok)

**Konuşmacı notu**
> Proje, kayıttan tahsilata kadar temel iş akışını karşılıyor. Eksiklerinin de farkındayım: şifreler şu an veritabanında düz metin olarak duruyor, ilk geliştireceğim konu bu olur. Ardından program açıkken internetin kesilmesi gibi durumları her işlemde yakalamayı ve hazır olan tahsilat iptal metodunu ekrana bağlamayı planlıyorum. Dinlediğiniz için teşekkür ederim.

---

## Ek: Hocadan Gelebilecek Sorular (Q&A)

**Şifreler neden düz metin saklanıyor?**
> Mevcut sürümde sade yapıyı korumak için böyle bırakıldı; bir sonraki sürümde SHA-256 / BCrypt ile hash'lenerek saklanması planlanıyor.

**Bağlantı koparsa ne oluyor?**
> Açılış kontrolünde ve öğrenci ekleme işleminde `try-catch` mevcut; diğer CRUD işlemlerine de merkezi hata yönetimi eklenmesi geliştirme maddesi olarak belirlendi.

**Neden `TrustServerCertificate=True` kullanıldı?**
> Ücretsiz uzak MSSQL sunucusunun SSL sertifikası istemci tarafında doğrulanmadığı için bağlantının şifreli (`Encrypt=True`) kurulabilmesi amacıyla eklendi.
