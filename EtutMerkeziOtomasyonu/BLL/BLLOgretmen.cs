using System;
using System.Collections.Generic;
using EtutMerkeziOtomasyonu.DAL;
using EtutMerkeziOtomasyonu.Entity;

namespace EtutMerkeziOtomasyonu.BLL
{
    public class BLLOgretmen
    {
        // Öğretmen Listesini Getir
        public static List<EntityOgretmen> OgretmenListesi()
        {
            return DALOgretmen.OgretmenListesi();
        }

        // Öğretmen Ekleme ve Kurallar
        public static int OgretmenEkle(EntityOgretmen p, out string hataMesaji)
        {
            hataMesaji = BLLYetki.YetkiHatasi("Ogretmenler", YetkiIslem.Ekleme);
            if (hataMesaji != "") return 0;

            if (string.IsNullOrWhiteSpace(p.Ad) || string.IsNullOrWhiteSpace(p.Soyad))
            {
                hataMesaji = "Öğretmen adı ve soyadı boş bırakılamaz!";
                return 0;
            }

            if (string.IsNullOrWhiteSpace(p.Brans))
            {
                hataMesaji = "Öğretmenin branşı boş bırakılamaz!";
                return 0;
            }

            int yeniId = DALOgretmen.OgretmenEkle(p);
            if (yeniId <= 0)
            {
                hataMesaji = "Öğretmen veritabanına eklenirken bir hata oluştu!";
                return 0;
            }

            return yeniId;
        }
    }
}
