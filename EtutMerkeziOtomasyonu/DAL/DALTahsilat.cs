using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using EtutMerkeziOtomasyonu.Entity;

namespace EtutMerkeziOtomasyonu.DAL
{
    public class DALTahsilat
    {
        // 1. Seçili Bir Kayda Ait Tüm Ödeme Geçmişini Listeleme
        public static List<EntityTahsilat> TahsilatListesi(int kayitId)
        {
            List<EntityTahsilat> liste = new List<EntityTahsilat>();
            string sql = @"SELECT t.TahsilatID, t.KayitID, t.OdenenTutar, t.OdemeTarihi,
                                  (o.Ad + ' ' + o.Soyad) AS OgrenciAdSoyad
                           FROM Tahsilatlar t
                           INNER JOIN Kayitlar k ON t.KayitID = k.KayitID
                           INNER JOIN Ogrenciler o ON k.OgrenciID = o.OgrenciID
                           WHERE t.KayitID = @p1
                           ORDER BY t.OdemeTarihi DESC, t.TahsilatID DESC";

            SqlCommand komut = new SqlCommand(sql, Baglanti.bgl);
            komut.Parameters.AddWithValue("@p1", kayitId);

            if (Baglanti.bgl.State == ConnectionState.Closed)
                Baglanti.bgl.Open();

            SqlDataReader dr = komut.ExecuteReader();
            while (dr.Read())
            {
                EntityTahsilat ent = new EntityTahsilat();
                ent.TahsilatID = Convert.ToInt32(dr["TahsilatID"]);
                ent.KayitID = Convert.ToInt32(dr["KayitID"]);
                ent.OdenenTutar = Convert.ToDecimal(dr["OdenenTutar"]);
                ent.OdemeTarihi = Convert.ToDateTime(dr["OdemeTarihi"]);
                ent.OgrenciAdSoyad = dr["OgrenciAdSoyad"].ToString();
                liste.Add(ent);
            }
            dr.Close();
            Baglanti.bgl.Close();
            return liste;
        }

        // 2. Bir Kaydın Şu Ana Kadar Ödenmiş Toplam Tutarını Bulma
        public static decimal KayitToplamOdenen(int kayitId)
        {
            SqlCommand komut = new SqlCommand("SELECT ISNULL(SUM(OdenenTutar), 0) FROM Tahsilatlar WHERE KayitID = @p1", Baglanti.bgl);
            komut.Parameters.AddWithValue("@p1", kayitId);

            if (Baglanti.bgl.State == ConnectionState.Closed)
                Baglanti.bgl.Open();

            decimal toplam = Convert.ToDecimal(komut.ExecuteScalar());
            Baglanti.bgl.Close();
            return toplam;
        }

        // 3. Bir Kaydın Kurs Toplam Ücretini Bulma
        public static decimal KayitToplamUcret(int kayitId)
        {
            SqlCommand komut = new SqlCommand("SELECT ToplamUcret FROM Kayitlar WHERE KayitID = @p1", Baglanti.bgl);
            komut.Parameters.AddWithValue("@p1", kayitId);

            if (Baglanti.bgl.State == ConnectionState.Closed)
                Baglanti.bgl.Open();

            object sonuc = komut.ExecuteScalar();
            Baglanti.bgl.Close();
            return sonuc != null ? Convert.ToDecimal(sonuc) : 0;
        }

        // 4. Yeni Ödeme / Tahsilat Ekleme
        public static int TahsilatEkle(EntityTahsilat p)
        {
            SqlCommand komut = new SqlCommand("INSERT INTO Tahsilatlar (KayitID, OdenenTutar, OdemeTarihi) VALUES (@p1, @p2, @p3)", Baglanti.bgl);
            komut.Parameters.AddWithValue("@p1", p.KayitID);
            komut.Parameters.AddWithValue("@p2", p.OdenenTutar);
            komut.Parameters.AddWithValue("@p3", p.OdemeTarihi);

            if (Baglanti.bgl.State == ConnectionState.Closed)
                Baglanti.bgl.Open();

            int sonuc = komut.ExecuteNonQuery();
            Baglanti.bgl.Close();
            return sonuc;
        }

        // 5. Tahsilat İptali / Silme
        public static int TahsilatSil(int tahsilatId)
        {
            SqlCommand komut = new SqlCommand("DELETE FROM Tahsilatlar WHERE TahsilatID = @p1", Baglanti.bgl);
            komut.Parameters.AddWithValue("@p1", tahsilatId);

            if (Baglanti.bgl.State == ConnectionState.Closed)
                Baglanti.bgl.Open();

            int sonuc = komut.ExecuteNonQuery();
            Baglanti.bgl.Close();
            return sonuc;
        }
    }
}