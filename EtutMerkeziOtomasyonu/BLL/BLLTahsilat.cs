using System;
using System.Collections.Generic;
using EtutMerkeziOtomasyonu.DAL;
using EtutMerkeziOtomasyonu.Entity;

namespace EtutMerkeziOtomasyonu.BLL
{
    public class BLLTahsilat
    {
        // 1. Bir Kayda Ait Ödeme Geçmişini Getir
        public static List<EntityTahsilat> TahsilatListesi(int kayitId)
        {
            if (kayitId <= 0) return new List<EntityTahsilat>();
            return DALTahsilat.TahsilatListesi(kayitId);
        }

        // 2. Yeni Tahsilat Ekleme ve İş Kuralı 3 (Borç Kontrolü)
        public static string TahsilatEkle(EntityTahsilat p)
        {
            if (p.KayitID <= 0)
            {
                return "Lütfen ödeme yapılacak öğrenci kaydını seçiniz!";
            }

            if (p.OdenenTutar <= 0)
            {
                return "Tahsilat tutarı 0'dan büyük olmalıdır!";
            }

            // Kural 3: Kalan Borç Hesaplama ve Fazla Ödeme Engeli
            decimal toplamUcret = DALTahsilat.KayitToplamUcret(p.KayitID);
            decimal suAnaKadarOdenen = DALTahsilat.KayitToplamOdenen(p.KayitID);
            decimal kalanBorc = toplamUcret - suAnaKadarOdenen;

            if (kalanBorc <= 0)
            {
                return "Bu öğrenci kurs borcunun tamamını ödemiştir. Fazladan ödeme alınamaz!";
            }

            if (p.OdenenTutar > kalanBorc)
            {
                return "Ödenmek istenen tutar (" + p.OdenenTutar.ToString("C2") + ") kalan borçtan (" + kalanBorc.ToString("C2") + ") fazla olamaz!";
            }

            // Kural geçerse tahsilat kaydedilir
            int sonuc = DALTahsilat.TahsilatEkle(p);
            return sonuc > 0 ? "" : "Tahsilat kaydedilirken bir hata oluştu!";
        }

        // 3. Tahsilat Silme / İptal Etme
        public static string TahsilatSil(int tahsilatId, string rol)
        {
            if (rol != "Yonetici")
            {
                return "Tahsilat silme / iptal yetkisi sadece 'Yönetici' rolündeki kullanıcılara aittir!";
            }

            int sonuc = DALTahsilat.TahsilatSil(tahsilatId);
            return sonuc > 0 ? "" : "Tahsilat kaydı silinirken bir hata oluştu!";
        }
    }
}