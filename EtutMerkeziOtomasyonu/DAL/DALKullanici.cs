using System;
using System.Collections.Generic;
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

        // Kullanıcıları listeler (şifre ekrana taşınmaz)
        public static List<EntityKullanici> KullaniciListesi()
        {
            List<EntityKullanici> liste = new List<EntityKullanici>();
            SqlCommand komut = new SqlCommand("SELECT KullaniciID, KullaniciAdi, Rol FROM Kullanicilar ORDER BY KullaniciAdi", Baglanti.bgl);

            if (Baglanti.bgl.State == System.Data.ConnectionState.Closed)
                Baglanti.bgl.Open();

            SqlDataReader dr = komut.ExecuteReader();
            while (dr.Read())
            {
                liste.Add(new EntityKullanici
                {
                    KullaniciID = Convert.ToInt32(dr["KullaniciID"]),
                    KullaniciAdi = dr["KullaniciAdi"].ToString(),
                    Rol = dr["Rol"].ToString()
                });
            }
            dr.Close();
            Baglanti.bgl.Close();
            return liste;
        }

        public static bool KullaniciAdiVarMi(string kAdi)
        {
            SqlCommand komut = new SqlCommand("SELECT COUNT(*) FROM Kullanicilar WHERE KullaniciAdi=@p1", Baglanti.bgl);
            komut.Parameters.AddWithValue("@p1", kAdi);

            if (Baglanti.bgl.State == System.Data.ConnectionState.Closed)
                Baglanti.bgl.Open();

            int adet = Convert.ToInt32(komut.ExecuteScalar());
            Baglanti.bgl.Close();
            return adet > 0;
        }

        // Yeni kullanıcı ekler ve KullaniciID değerini döndürür
        public static int KullaniciEkle(EntityKullanici p)
        {
            SqlCommand komut = new SqlCommand("INSERT INTO Kullanicilar (KullaniciAdi, Sifre, Rol) VALUES (@p1, @p2, @p3); SELECT SCOPE_IDENTITY();", Baglanti.bgl);
            komut.Parameters.AddWithValue("@p1", p.KullaniciAdi);
            komut.Parameters.AddWithValue("@p2", p.Sifre);
            komut.Parameters.AddWithValue("@p3", p.Rol);

            if (Baglanti.bgl.State == System.Data.ConnectionState.Closed)
                Baglanti.bgl.Open();

            int yeniId = Convert.ToInt32(komut.ExecuteScalar());
            Baglanti.bgl.Close();
            return yeniId;
        }
    }
}