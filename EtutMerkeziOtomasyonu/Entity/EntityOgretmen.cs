using System;

namespace EtutMerkeziOtomasyonu.Entity
{
    public class EntityOgretmen
    {
        // SQL'deki Ogretmenler tablosunun birebir C# karşılığı
        public int OgretmenID { get; set; }
        public string Ad { get; set; }
        public string Soyad { get; set; }
        public string Brans { get; set; }

        // Ekstra Kolaylık: Açılır kutularda (ComboBox) "Ömer İcir (Matematik)" şeklinde şık gözüksün diye:
        public string AdSoyadBrans
        {
            get { return Ad + " " + Soyad + " (" + Brans + ")"; }
        }
    }
}