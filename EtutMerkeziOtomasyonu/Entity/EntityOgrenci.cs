using System;

namespace EtutMerkeziOtomasyonu.Entity
{
    public class EntityOgrenci
    {
        public int OgrenciID { get; set; }
        public string TcKimlikNo { get; set; }
        public string Ad { get; set; }
        public string Soyad { get; set; }
        public DateTime? DogumTarihi { get; set; }
        public int VeliID { get; set; }

        // Ekranda listelerken velinin adını ve telefonunu da doğrudan görebilmek için:
        public string VeliAdSoyad { get; set; }
        public string VeliTelefon { get; set; }

        // ComboBox'ta "İbrahim Mete Takkay" şeklinde görünmesi için:
        public string AdSoyad
        {
            get { return Ad + " " + Soyad; }
        }
    }
}