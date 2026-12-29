using System;
using System.Data.SqlClient;

namespace EtutMerkeziOtomasyonu.DAL
{
    public class DALYedek
    {
        // .bak dosyası SQL Server'ın çalıştığı bilgisayara yazılır; sunucu bu bilgisayarda mı?
        public static bool SunucuYerelMi()
        {
            SqlCommand komut = new SqlCommand("SELECT CONVERT(NVARCHAR(128), SERVERPROPERTY('MachineName'))", Baglanti.bgl);
            if (Baglanti.bgl.State == System.Data.ConnectionState.Closed)
                Baglanti.bgl.Open();

            string makine = komut.ExecuteScalar().ToString();
            Baglanti.bgl.Close();
            return string.Equals(makine, Environment.MachineName, StringComparison.OrdinalIgnoreCase);
        }

        public static void Yedekle(string dosyaYolu)
        {
            using (SqlConnection master = MasterBaglantisi())
            {
                Calistir(master, "BACKUP DATABASE @db TO DISK=@yol WITH FORMAT, INIT", dosyaYolu);
            }
        }

        public static void YedektenDon(string dosyaYolu)
        {
            using (SqlConnection master = MasterBaglantisi())
            {
                // Bozuk ya da okunamayan dosyada veritabanına hiç dokunmadan hata versin
                Calistir(master, "RESTORE VERIFYONLY FROM DISK=@yol", dosyaYolu);

                string db = "[" + VeritabaniAdi().Replace("]", "]]") + "]";
                SqlConnection.ClearAllPools();
                Calistir(master, "ALTER DATABASE " + db + " SET SINGLE_USER WITH ROLLBACK IMMEDIATE", dosyaYolu);
                try
                {
                    Calistir(master, "RESTORE DATABASE @db FROM DISK=@yol WITH REPLACE", dosyaYolu);
                }
                finally
                {
                    // Geri yükleme başarısız olsa da veritabanı tek kullanıcılı modda kalmasın
                    Calistir(master, "ALTER DATABASE " + db + " SET MULTI_USER", dosyaYolu);
                }
            }
        }

        private static string VeritabaniAdi()
        {
            return Baglanti.bgl.Database;
        }

        // Geri yükleme sırasında veritabanı kullanımda olmasın diye master üzerinden bağlanılır
        private static SqlConnection MasterBaglantisi()
        {
            SqlConnectionStringBuilder b = new SqlConnectionStringBuilder(
                System.Configuration.ConfigurationManager.ConnectionStrings["DershaneDBConnection"].ConnectionString);
            b.InitialCatalog = "master";
            SqlConnection baglanti = new SqlConnection(b.ConnectionString);
            baglanti.Open();
            return baglanti;
        }

        private static void Calistir(SqlConnection baglanti, string sql, string dosyaYolu)
        {
            SqlCommand komut = new SqlCommand(sql, baglanti);
            komut.CommandTimeout = 600;
            komut.Parameters.AddWithValue("@db", VeritabaniAdi());
            komut.Parameters.AddWithValue("@yol", dosyaYolu);
            komut.ExecuteNonQuery();
        }
    }
}
