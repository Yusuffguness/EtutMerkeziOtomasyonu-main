using System;

namespace EtutMerkeziOtomasyonu.Entity
{
    public class EntitySinif
    {
        // SQL'deki Siniflar tablosunun sütunları
        public int SinifID { get; set; }
        public string SinifAdi { get; set; }
        public int Kapasite { get; set; }
        public int? RehberOgretmenID { get; set; } // int? yaptık çünkü bir sınıfın rehber öğretmeni henüz atanmamış (NULL) olabilir!

        // Ekranda DataGridView'de göstermek için eklediğimiz alan:
        public string RehberOgretmenAdSoyad { get; set; }
    }
}