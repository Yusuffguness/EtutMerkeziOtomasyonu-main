using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace EtutMerkeziOtomasyonu.DAL
{
    public class Baglanti
    {
        // Ortak SQL Server bağlantısı (MonsterASP)
        public static SqlConnection bgl = new SqlConnection(
            ConfigurationManager.ConnectionStrings["DershaneDBConnection"].ConnectionString);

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
