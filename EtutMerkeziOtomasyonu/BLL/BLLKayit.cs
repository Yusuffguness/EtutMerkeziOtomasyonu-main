using System;
using System.Collections.Generic;
using System.Data;
using EtutMerkeziOtomasyonu.DAL;
using EtutMerkeziOtomasyonu.Entity;

namespace EtutMerkeziOtomasyonu.BLL
{
    public class BLLKayit
    {
        // 1. Kayıt Listesini Getir
        public static List<EntityKayit> KayitListesi()
        {
            return DALKayit.KayitListesi();
        }

        // 2. Yeni Kurs Kaydı Ekleme ve İş Kuralları
        public static string KayitEkle(EntityKayit p)
        {
            string yetkiHatasi = BLLYetki.YetkiHatasi("Kayitlar", YetkiIslem.Ekleme);
            if (yetkiHatasi != "") return yetkiHatasi;

            if (p.OgrenciID <= 0)
            {
                return "Lütfen kaydedilecek öğrenciyi seçiniz!";
            }

            if (p.SinifID <= 0)
            {
                return "Lütfen öğrencinin atanacağı sınıfı seçiniz!";
            }

            if (p.ToplamUcret <= 0)
            {
                return "Kurs toplam ücreti 0'dan büyük bir tutar olmalıdır!";
            }

            // Kural 1: Öğrenci bu sınıfa zaten kayıtlı mı?
            if (DALKayit.OgrenciSiniftaKayitliMi(p.OgrenciID, p.SinifID))
            {
                return "Bu öğrenci seçilen sınıfa zaten kayıtlıdır!";
            }

            // Kural 2: Sınıf Kontenjan / Kapasite Kontrolü
            int kapasite = DALKayit.SinifKapasitesi(p.SinifID);
            int mevcut = DALKayit.SinifMevcutSayisi(p.SinifID);

            if (mevcut >= kapasite)
            {
                return "Seçilen sınıfın kontenjanı dolmuştur! (Mevcut: " + mevcut + " / Kapasite: " + kapasite + "). Yeni kayıt alınamaz!";
            }

            // Tüm kurallar geçerse kayıt yapılır
            int sonuc = DALKayit.KayitEkle(p);
            return sonuc > 0 ? "" : "Kayıt işlemi sırasında bir hata oluştu!";
        }

        // 3. Kurs Kaydını Silme
        public static string KayitSil(int kayitId)
        {
            string yetkiHatasi = BLLYetki.YetkiHatasi("Kayitlar", YetkiIslem.Silme);
            if (yetkiHatasi != "") return yetkiHatasi;

            int sonuc = DALKayit.KayitSil(kayitId);
            return sonuc > 0 ? "" : "Kayıt silinirken bir hata oluştu!";
        }

        public static DataTable BorcluOgrenciler()
        {
            return DALKayit.BorcluOgrenciler();
        }
    }
}