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
            return DALKullanici.KullaniciGiris(kAdi, sifre);
        }
    }
}