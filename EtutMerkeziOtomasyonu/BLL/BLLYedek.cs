using System;
using System.Data.SqlClient;
using EtutMerkeziOtomasyonu.DAL;

namespace EtutMerkeziOtomasyonu.BLL
{
    public class BLLYedek
    {
        private const string PaylasimliSunucuMesaji =
            "Paylaşımlı sunucuda SQL yedekleme izni kapalıdır; yerel SQL Server'da çalışır.";

        // Başarılıysa boş metin, değilse hata mesajı döndürür
        public static string Yedekle(string dosyaYolu)
        {
            return Calistir(DALYedek.Yedekle, dosyaYolu);
        }

        public static string YedektenDon(string dosyaYolu)
        {
            return Calistir(DALYedek.YedektenDon, dosyaYolu);
        }

        private static string Calistir(Action<string> islem, string dosyaYolu)
        {
            if (!BLLYetki.YoneticiMi())
                return "Yedekleme işlemlerini sadece 'Yönetici' yapabilir!";

            try
            {
                // Uzak sunucuda .bak dosyası bu bilgisayara değil sunucunun diskine yazılacağı için izin verilmez
                if (!DALYedek.SunucuYerelMi())
                    return PaylasimliSunucuMesaji;

                islem(dosyaYolu);
                return "";
            }
            catch (SqlException ex)
            {
                // 229, 262, 916, 3110, 5011, 15247: yetki hataları
                if (Array.IndexOf(new[] { 229, 262, 916, 3110, 5011, 15247 }, ex.Number) >= 0)
                    return PaylasimliSunucuMesaji;

                // 3201: SQL Server hizmeti dosyayı açamıyor
                if (ex.Number == 3201)
                    return "SQL Server bu dosyaya erişemiyor. C:\\Yedek gibi SQL Server'ın erişebildiği bir klasör seçiniz.\n\n" + ex.Message;

                return "İşlem tamamlanamadı:\n" + ex.Message;
            }
            catch (Exception ex)
            {
                return "İşlem tamamlanamadı:\n" + ex.Message;
            }
        }
    }
}
