using System.Collections.Generic;
using EtutMerkeziOtomasyonu.DAL;
using EtutMerkeziOtomasyonu.Entity;

namespace EtutMerkeziOtomasyonu.BLL
{
    public class BLLKullanici
    {
        public static EntityKullanici GirisKontrol(string kAdi, string sifre)
        {
            // İş Kuralı: Alanlar boş bırakılamaz
            if (string.IsNullOrWhiteSpace(kAdi) || string.IsNullOrWhiteSpace(sifre))
            {
                return null;
            }

            // Kurallar uygunsa veriyi DAL katmanına ilet
            EntityKullanici kullanici = DALKullanici.KullaniciGiris(kAdi, sifre);
            if (kullanici != null)
                BLLYetki.OturumAc(kullanici);
            return kullanici;
        }

        public static List<EntityKullanici> KullaniciListesi()
        {
            return DALKullanici.KullaniciListesi();
        }

        // Yeni kullanıcı ekler; başlangıçta yönetici tüm yetkilere, diğerleri yalnızca okumaya sahiptir
        public static string KullaniciEkle(EntityKullanici p)
        {
            if (!BLLYetki.YoneticiMi())
                return "Kullanıcı tanımlama işlemini sadece 'Yönetici' yapabilir!";

            if (string.IsNullOrWhiteSpace(p.KullaniciAdi) || string.IsNullOrWhiteSpace(p.Sifre))
                return "Kullanıcı adı ve şifre boş bırakılamaz!";

            if (p.Rol != "Yonetici" && p.Rol != "Sekreter")
                return "Lütfen geçerli bir rol seçiniz!";

            if (DALKullanici.KullaniciAdiVarMi(p.KullaniciAdi))
                return "Bu kullanıcı adı (" + p.KullaniciAdi + ") zaten kayıtlı!";

            p.KullaniciID = DALKullanici.KullaniciEkle(p);

            bool yonetici = p.Rol == "Yonetici";
            List<EntityYetki> yetkiler = BLLYetki.YetkiListesi(p.KullaniciID);
            foreach (EntityYetki y in yetkiler)
            {
                y.Okuma = true;
                y.Ekleme = y.Guncelleme = y.Silme = yonetici;
            }
            return BLLYetki.YetkileriKaydet(yetkiler);
        }
    }
}