using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using EtutMerkeziOtomasyonu.Entity;

namespace EtutMerkeziOtomasyonu.DAL
{
    public class DALSinif
    {
        // 1. Sınıfları ve Rehber Öğretmenlerini LEFT JOIN ile Listeleme
        public static List<EntitySinif> SinifListesi()
        {
            List<EntitySinif> liste = new List<EntitySinif>();
            string sql = @"SELECT s.SinifID, s.SinifAdi, s.Kapasite, s.RehberOgretmenID,
                                  ISNULL(o.Ad + ' ' + o.Soyad + ' (' + o.Brans + ')', 'Atanmadı') AS RehberOgretmen
                           FROM Siniflar s
                           LEFT JOIN Ogretmenler o ON s.RehberOgretmenID = o.OgretmenID
                           ORDER BY s.SinifID ASC";

            SqlCommand komut = new SqlCommand(sql, Baglanti.bgl);

            if (Baglanti.bgl.State == ConnectionState.Closed)
                Baglanti.bgl.Open();

            SqlDataReader dr = komut.ExecuteReader();
            while (dr.Read())
            {
                EntitySinif ent = new EntitySinif();
                ent.SinifID = Convert.ToInt32(dr["SinifID"]);
                ent.SinifAdi = dr["SinifAdi"].ToString();
                ent.Kapasite = Convert.ToInt32(dr["Kapasite"]);
                ent.RehberOgretmenID = dr["RehberOgretmenID"] != DBNull.Value ? (int?)Convert.ToInt32(dr["RehberOgretmenID"]) : null;
                ent.RehberOgretmenAdSoyad = dr["RehberOgretmen"].ToString();
                liste.Add(ent);
            }
            dr.Close();
            Baglanti.bgl.Close();
            return liste;
        }

        // 2. Sınıf Adı Daha Önce Eklenmiş mi Kontrolü (UNIQUE Kuralı İçin)
        public static bool SinifAdiVarMi(string sinifAdi, int haricSinifId = 0)
        {
            SqlCommand komut = new SqlCommand("SELECT COUNT(*) FROM Siniflar WHERE SinifAdi = @p1 AND SinifID <> @p2", Baglanti.bgl);
            komut.Parameters.AddWithValue("@p1", sinifAdi.Trim());
            komut.Parameters.AddWithValue("@p2", haricSinifId);

            if (Baglanti.bgl.State == ConnectionState.Closed)
                Baglanti.bgl.Open();

            int sayi = Convert.ToInt32(komut.ExecuteScalar());
            Baglanti.bgl.Close();
            return sayi > 0;
        }

        // 3. Bu Sınıfa Kayıtlı Öğrenci Var mı? (Silme İşleminde Hata Almamak İçin)
        public static bool SiniftaOgrenciVarMi(int sinifId)
        {
            SqlCommand komut = new SqlCommand("SELECT COUNT(*) FROM Kayitlar WHERE SinifID = @p1", Baglanti.bgl);
            komut.Parameters.AddWithValue("@p1", sinifId);

            if (Baglanti.bgl.State == ConnectionState.Closed)
                Baglanti.bgl.Open();

            int sayi = Convert.ToInt32(komut.ExecuteScalar());
            Baglanti.bgl.Close();
            return sayi > 0;
        }

        // 4. Yeni Sınıf Ekleme
        public static int SinifEkle(EntitySinif p)
        {
            SqlCommand komut = new SqlCommand("INSERT INTO Siniflar (SinifAdi, Kapasite, RehberOgretmenID) VALUES (@p1, @p2, @p3)", Baglanti.bgl);
            komut.Parameters.AddWithValue("@p1", p.SinifAdi.Trim());
            komut.Parameters.AddWithValue("@p2", p.Kapasite);
            komut.Parameters.AddWithValue("@p3", (object)p.RehberOgretmenID ?? DBNull.Value);

            if (Baglanti.bgl.State == ConnectionState.Closed)
                Baglanti.bgl.Open();

            int sonuc = komut.ExecuteNonQuery();
            Baglanti.bgl.Close();
            return sonuc;
        }

        // 5. Sınıf Bilgilerini Güncelleme
        public static int SinifGuncelle(EntitySinif p)
        {
            SqlCommand komut = new SqlCommand("UPDATE Siniflar SET SinifAdi = @p1, Kapasite = @p2, RehberOgretmenID = @p3 WHERE SinifID = @p4", Baglanti.bgl);
            komut.Parameters.AddWithValue("@p1", p.SinifAdi.Trim());
            komut.Parameters.AddWithValue("@p2", p.Kapasite);
            komut.Parameters.AddWithValue("@p3", (object)p.RehberOgretmenID ?? DBNull.Value);
            komut.Parameters.AddWithValue("@p4", p.SinifID);

            if (Baglanti.bgl.State == ConnectionState.Closed)
                Baglanti.bgl.Open();

            int sonuc = komut.ExecuteNonQuery();
            Baglanti.bgl.Close();
            return sonuc;
        }

        // 6. Sınıf Silme
        public static int SinifSil(int sinifId)
        {
            SqlCommand komut = new SqlCommand("DELETE FROM Siniflar WHERE SinifID = @p1", Baglanti.bgl);
            komut.Parameters.AddWithValue("@p1", sinifId);

            if (Baglanti.bgl.State == ConnectionState.Closed)
                Baglanti.bgl.Open();

            int sonuc = komut.ExecuteNonQuery();
            Baglanti.bgl.Close();
            return sonuc;
        }

        public static DataTable SinifDolulukRaporu()
        {
            SqlCommand komut = new SqlCommand("sp_SinifDolulukRaporu", Baglanti.bgl);
            komut.CommandType = CommandType.StoredProcedure;

            DataTable tablo = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter(komut);
            da.Fill(tablo);
            return tablo;
        }
    }
}