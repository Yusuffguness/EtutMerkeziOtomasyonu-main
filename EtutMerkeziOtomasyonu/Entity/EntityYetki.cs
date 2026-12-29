namespace EtutMerkeziOtomasyonu.Entity
{
    // Bir kullanıcının bir tablo üzerindeki yetkileri
    public class EntityYetki
    {
        public int KullaniciID { get; set; }
        public string TabloAdi { get; set; }
        public bool Okuma { get; set; }
        public bool Ekleme { get; set; }
        public bool Guncelleme { get; set; }
        public bool Silme { get; set; }
    }

    public enum YetkiIslem
    {
        Okuma,
        Ekleme,
        Guncelleme,
        Silme
    }
}
