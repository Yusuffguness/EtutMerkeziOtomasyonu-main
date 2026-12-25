namespace EtutMerkeziOtomasyonu.Entity
{
    public class EntityVeli
    {
        public int VeliID { get; set; }
        public string Ad { get; set; }
        public string Soyad { get; set; }
        public string Telefon { get; set; }
        public string Yakinlik { get; set; }

        // ComboBox'ta velinin adı ve soyadı birlikte güzel görünsün diye:
        public string AdSoyad
        {
            get { return Ad + " " + Soyad + " (" + Yakinlik + ")"; }
        }
    }
}