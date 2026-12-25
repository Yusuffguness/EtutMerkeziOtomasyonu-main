using System;

namespace EtutMerkeziOtomasyonu.Entity
{
    public class EntityTahsilat
    {
        // SQL'deki Tahsilatlar tablosunun sütunları
        public int TahsilatID { get; set; }
        public int KayitID { get; set; }
        public decimal OdenenTutar { get; set; }
        public DateTime OdemeTarihi { get; set; }

        // Ekranda ödeme geçmişini gösterirken öğrencinin adını görmek için:
        public string OgrenciAdSoyad { get; set; }
    }
}