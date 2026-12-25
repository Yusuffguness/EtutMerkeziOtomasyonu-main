using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using EtutMerkeziOtomasyonu.Entity;

namespace EtutMerkeziOtomasyonu.DAL
{
    public class DALOgretmen
    {
        // 1. Tüm Öğretmenleri Listeleme Metodu (Açılır kutuları ve tabloları doldurmak için)
        public static List<EntityOgretmen> OgretmenListesi()
        {
            List<EntityOgretmen> liste = new List<EntityOgretmen>();
            SqlCommand komut = new SqlCommand("SELECT OgretmenID, Ad, Soyad, Brans FROM Ogretmenler ORDER BY Ad, Soyad", Baglanti.bgl);

            if (Baglanti.bgl.State == ConnectionState.Closed)
                Baglanti.bgl.Open();

            SqlDataReader dr = komut.ExecuteReader();
            while (dr.Read())
            {
                EntityOgretmen ent = new EntityOgretmen();
                ent.OgretmenID = Convert.ToInt32(dr["OgretmenID"]);
                ent.Ad = dr["Ad"].ToString();
                ent.Soyad = dr["Soyad"].ToString();
                ent.Brans = dr["Brans"].ToString();
                liste.Add(ent);
            }
            dr.Close();
            Baglanti.bgl.Close();
            return liste;
        }

        // 2. Yeni Öğretmen Ekleme Metodu (Eklenen öğretmenin yeni OgretmenID'sini döndürür)
        public static int OgretmenEkle(EntityOgretmen p)
        {
            SqlCommand komut = new SqlCommand("INSERT INTO Ogretmenler (Ad, Soyad, Brans) VALUES (@p1, @p2, @p3); SELECT SCOPE_IDENTITY();", Baglanti.bgl);
            komut.Parameters.AddWithValue("@p1", p.Ad.Trim());
            komut.Parameters.AddWithValue("@p2", p.Soyad.Trim());
            komut.Parameters.AddWithValue("@p3", p.Brans.Trim());

            if (Baglanti.bgl.State == ConnectionState.Closed)
                Baglanti.bgl.Open();

            object donenId = komut.ExecuteScalar();
            Baglanti.bgl.Close();
            return donenId != null ? Convert.ToInt32(donenId) : 0;
        }
    }
}
