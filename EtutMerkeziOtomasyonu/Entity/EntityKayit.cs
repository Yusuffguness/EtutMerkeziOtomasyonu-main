using System;

namespace EtutMerkeziOtomasyonu.Entity
{
    public class EntityKayit
    {
        // SQL'deki Kayitlar tablosunun sütunları
        public int KayitID { get; set; }
        public int OgrenciID { get; set; }
        public int SinifID { get; set; }
        public DateTime KayitTarihi { get; set; }
        public decimal ToplamUcret { get; set; }

        // Raporlama ve Tablo Görüntüsü İçin Ekstra Alanlar (JOIN'den gelecekler)
        public string OgrenciAdSoyad { get; set; }
        public string TcKimlikNo { get; set; }
        public string SinifAdi { get; set; }
        public decimal OdenenToplam { get; set; }
        public decimal KalanBorc { get; set; }
        public string Durum { get; set; } // "Ödendi" veya "Borçlu"
    }
}