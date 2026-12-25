using System.Data.SqlClient;
using EtutMerkeziOtomasyonu.Entity;

namespace EtutMerkeziOtomasyonu.DAL
{
    public class DALKullanici
    {
        // Kullanıcı girişini kontrol eden ve eşleşen kullanıcıyı döndüren metot
        public static EntityKullanici KullaniciGiris(string kAdi, string sifre)
        {
            EntityKullanici ent = null;
            SqlCommand komut = new SqlCommand("SELECT * FROM Kullanicilar WHERE KullaniciAdi=@p1 AND Sifre=@p2", Baglanti.bgl);
            komut.Parameters.AddWithValue("@p1", kAdi);
            komut.Parameters.AddWithValue("@p2", sifre);

            if (Baglanti.bgl.State == System.Data.ConnectionState.Closed)
                Baglanti.bgl.Open();

            SqlDataReader dr = komut.ExecuteReader();
            if (dr.Read())
            {
                ent = new EntityKullanici
                {
                    KullaniciID = int.Parse(dr["KullaniciID"].ToString()),
                    KullaniciAdi = dr["KullaniciAdi"].ToString(),
                    Sifre = dr["Sifre"].ToString(),
                    Rol = dr["Rol"].ToString()
                };
            }
            dr.Close();
            Baglanti.bgl.Close();
            return ent;
        }
    }
}