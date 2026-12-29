using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using EtutMerkeziOtomasyonu.Entity;

namespace EtutMerkeziOtomasyonu.DAL
{
    public class DALYetki
    {
        // 1. Bir Kullanıcının Tablo Yetkilerini Listeleme
        public static List<EntityYetki> YetkiListesi(int kullaniciId)
        {
            List<EntityYetki> liste = new List<EntityYetki>();
            SqlCommand komut = new SqlCommand("SELECT * FROM KullaniciYetkileri WHERE KullaniciID=@p1", Baglanti.bgl);
            komut.Parameters.AddWithValue("@p1", kullaniciId);

            if (Baglanti.bgl.State == ConnectionState.Closed)
                Baglanti.bgl.Open();

            SqlDataReader dr = komut.ExecuteReader();
            while (dr.Read())
            {
                liste.Add(new EntityYetki
                {
                    KullaniciID = kullaniciId,
                    TabloAdi = dr["TabloAdi"].ToString(),
                    Okuma = Convert.ToBoolean(dr["Okuma"]),
                    Ekleme = Convert.ToBoolean(dr["Ekleme"]),
                    Guncelleme = Convert.ToBoolean(dr["Guncelleme"]),
                    Silme = Convert.ToBoolean(dr["Silme"])
                });
            }
            dr.Close();
            Baglanti.bgl.Close();
            return liste;
        }

        // 2. Yetkiyi Güncelleme (satır yoksa ekler)
        public static int YetkiKaydet(EntityYetki p)
        {
            string sql = @"UPDATE KullaniciYetkileri SET Okuma=@p3, Ekleme=@p4, Guncelleme=@p5, Silme=@p6
                           WHERE KullaniciID=@p1 AND TabloAdi=@p2;
                           IF @@ROWCOUNT = 0
                               INSERT INTO KullaniciYetkileri (KullaniciID, TabloAdi, Okuma, Ekleme, Guncelleme, Silme)
                               VALUES (@p1, @p2, @p3, @p4, @p5, @p6);";

            SqlCommand komut = new SqlCommand(sql, Baglanti.bgl);
            komut.Parameters.AddWithValue("@p1", p.KullaniciID);
            komut.Parameters.AddWithValue("@p2", p.TabloAdi);
            komut.Parameters.AddWithValue("@p3", p.Okuma);
            komut.Parameters.AddWithValue("@p4", p.Ekleme);
            komut.Parameters.AddWithValue("@p5", p.Guncelleme);
            komut.Parameters.AddWithValue("@p6", p.Silme);

            if (Baglanti.bgl.State == ConnectionState.Closed)
                Baglanti.bgl.Open();

            int sonuc = komut.ExecuteNonQuery();
            Baglanti.bgl.Close();
            return sonuc;
        }
    }
}
