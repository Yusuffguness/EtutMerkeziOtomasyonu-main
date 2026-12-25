namespace EtutMerkeziOtomasyonu.Entity
{
    public class EntityKullanici
    {
        public int KullaniciID { get; set; }
        public string KullaniciAdi { get; set; }
        public string Sifre { get; set; }
        public string Rol { get; set; } // 'Yonetici' veya 'Sekreter'
    }
}