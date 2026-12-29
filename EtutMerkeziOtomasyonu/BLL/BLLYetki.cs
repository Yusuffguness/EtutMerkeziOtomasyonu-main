using System.Collections.Generic;
using EtutMerkeziOtomasyonu.DAL;
using EtutMerkeziOtomasyonu.Entity;

namespace EtutMerkeziOtomasyonu.BLL
{
    public class BLLYetki
    {
        // Yetki tanımlanabilen tablolar
        public static readonly string[] Tablolar =
            { "Ogrenciler", "Veliler", "Siniflar", "Ogretmenler", "Kayitlar", "Tahsilatlar" };

        // Oturum açan kullanıcı ve yetkileri (girişte bir kez yüklenir)
        private static EntityKullanici aktifKullanici;
        private static List<EntityYetki> aktifYetkiler = new List<EntityYetki>();

        public static void OturumAc(EntityKullanici kullanici)
        {
            aktifYetkiler = DALYetki.YetkiListesi(kullanici.KullaniciID);
            aktifKullanici = kullanici;
        }

        public static bool YoneticiMi()
        {
            return aktifKullanici != null && aktifKullanici.Rol == "Yonetici";
        }

        // Yönetici her şeyi yapabilir; diğer kullanıcılar yalnızca tanımlı yetkilerini kullanır
        public static bool YetkiVarMi(string tablo, YetkiIslem islem)
        {
            if (YoneticiMi()) return true;

            EntityYetki y = aktifYetkiler.Find(x => x.TabloAdi == tablo);
            if (y == null) return false;

            switch (islem)
            {
                case YetkiIslem.Okuma: return y.Okuma;
                case YetkiIslem.Ekleme: return y.Ekleme;
                case YetkiIslem.Guncelleme: return y.Guncelleme;
                case YetkiIslem.Silme: return y.Silme;
                default: return false;
            }
        }

        // Yetki yoksa hata mesajı, varsa boş metin döndürür
        public static string YetkiHatasi(string tablo, YetkiIslem islem)
        {
            return YetkiVarMi(tablo, islem) ? "" : "Bu işlem için yetkiniz yok! (" + tablo + " - " + islem + ")";
        }

        // Kullanıcının yetkilerini tüm tablolar için listeler (kaydı olmayan tablo yetkisiz görünür)
        public static List<EntityYetki> YetkiListesi(int kullaniciId)
        {
            List<EntityYetki> kayitli = DALYetki.YetkiListesi(kullaniciId);
            List<EntityYetki> liste = new List<EntityYetki>();
            foreach (string tablo in Tablolar)
            {
                liste.Add(kayitli.Find(x => x.TabloAdi == tablo)
                    ?? new EntityYetki { KullaniciID = kullaniciId, TabloAdi = tablo });
            }
            return liste;
        }

        public static string YetkileriKaydet(List<EntityYetki> yetkiler)
        {
            if (!YoneticiMi())
                return "Yetki tanımlama işlemini sadece 'Yönetici' yapabilir!";

            foreach (EntityYetki y in yetkiler)
            {
                if (DALYetki.YetkiKaydet(y) <= 0)
                    return y.TabloAdi + " yetkisi kaydedilirken bir hata oluştu!";
            }
            return "";
        }
    }
}
