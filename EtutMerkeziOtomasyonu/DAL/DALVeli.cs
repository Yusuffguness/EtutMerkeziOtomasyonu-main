using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using EtutMerkeziOtomasyonu.Entity;

namespace EtutMerkeziOtomasyonu.DAL
{
    public class DALVeli
    {
        // 1. Tüm Velileri Listeleme
        public static List<EntityVeli> VeliListesi()
        {
            List<EntityVeli> liste = new List<EntityVeli>();
            SqlCommand komut = new SqlCommand("SELECT * FROM Veliler", Baglanti.bgl);

            if (Baglanti.bgl.State == System.Data.ConnectionState.Closed)
                Baglanti.bgl.Open();

            SqlDataReader dr = komut.ExecuteReader();
            while (dr.Read())
            {
                EntityVeli ent = new EntityVeli
                {
                    VeliID = int.Parse(dr["VeliID"].ToString()),
                    Ad = dr["Ad"].ToString(),
                    Soyad = dr["Soyad"].ToString(),
                    Telefon = dr["Telefon"].ToString(),
                    Yakinlik = dr["Yakinlik"] != DBNull.Value ? dr["Yakinlik"].ToString() : ""
                };
                liste.Add(ent);
            }
            dr.Close();
            Baglanti.bgl.Close();
            return liste;
        }

        // 2. Yeni Veli Ekleme (Eklenen velinin VeliID'sini geri döndürür)
        public static int VeliEkle(EntityVeli p)
        {
            SqlCommand komut = new SqlCommand("INSERT INTO Veliler (Ad, Soyad, Telefon, Yakinlik) VALUES (@p1, @p2, @p3, @p4); SELECT SCOPE_IDENTITY();", Baglanti.bgl);
            komut.Parameters.AddWithValue("@p1", p.Ad);
            komut.Parameters.AddWithValue("@p2", p.Soyad);
            komut.Parameters.AddWithValue("@p3", p.Telefon);
            komut.Parameters.AddWithValue("@p4", (object)p.Yakinlik ?? DBNull.Value);

            if (Baglanti.bgl.State == System.Data.ConnectionState.Closed)
                Baglanti.bgl.Open();

            object donenId = komut.ExecuteScalar();
            Baglanti.bgl.Close();
            return donenId != null ? Convert.ToInt32(donenId) : 0;
        }
    }
}