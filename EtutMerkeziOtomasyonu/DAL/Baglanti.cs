using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace EtutMerkeziOtomasyonu.DAL
{
    public class Baglanti
    {
        // Ortak SQL Server bağlantısı (MonsterASP)
        public static SqlConnection bgl = new SqlConnection(
            "Server=db90644.public.databaseasp.net;Database=db90644;User Id=db90644;Password=12345678;Encrypt=True;TrustServerCertificate=True;MultipleActiveResultSets=True;Connection Timeout=10;");

        // Açılışta veritabanı bağlantısını kontrol eder
        public static bool BaglantiKur()
        {
            try
            {
                if (bgl.State == System.Data.ConnectionState.Closed)
                    bgl.Open();
                bgl.Close();
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ortak veritabanına bağlanılamadı. İnternet bağlantınızı kontrol edin.\n\n" + ex.Message,
                    "Bağlantı Hatası",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return false;
            }
        }
    }
}
