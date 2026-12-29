using System;
using System.Collections.Generic;
using EtutMerkeziOtomasyonu.DAL;
using EtutMerkeziOtomasyonu.Entity;

namespace EtutMerkeziOtomasyonu.BLL
{
    public class BLLVeli
    {
        public static List<EntityVeli> VeliListesi()
        {
            return DALVeli.VeliListesi();
        }

        public static int VeliEkle(EntityVeli p, out string hata)
        {
            hata = BLLYetki.YetkiHatasi("Veliler", YetkiIslem.Ekleme);
            if (hata != "") return -1;

            // İş Kuralları Denetimi
            if (string.IsNullOrWhiteSpace(p.Ad) || string.IsNullOrWhiteSpace(p.Soyad))
            {
                hata = "Veli adı ve soyadı boş bırakılamaz!";
                return -1;
            }

            if (string.IsNullOrWhiteSpace(p.Telefon) || p.Telefon.Length < 10)
            {
                hata = "Lütfen geçerli bir telefon numarası giriniz (En az 10 hane)!";
                return -1;
            }

            hata = "";
            return DALVeli.VeliEkle(p);
        }
    }
}