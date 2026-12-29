using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using EtutMerkeziOtomasyonu.Entity;

namespace EtutMerkeziOtomasyonu.DAL
{
    public class DALKayit
    {
        // 1. Tüm Kayıtları, Ödenen Tutarları ve Kalan Borcu Hesaplayarak Listeleme
        public static List<EntityKayit> KayitListesi()
        {
            List<EntityKayit> liste = new List<EntityKayit>();
            string sql = @"SELECT k.KayitID, k.OgrenciID, k.SinifID, k.KayitTarihi, k.ToplamUcret,
                                  (o.Ad + ' ' + o.Soyad) AS OgrenciAdSoyad,
                                  o.TcKimlikNo,
                                  s.SinifAdi,
                                  ISNULL(SUM(t.OdenenTutar), 0) AS OdenenToplam,
                                  (k.ToplamUcret - ISNULL(SUM(t.OdenenTutar), 0)) AS KalanBorc
                           FROM Kayitlar k
                           INNER JOIN Ogrenciler o ON k.OgrenciID = o.OgrenciID
                           INNER JOIN Siniflar s ON k.SinifID = s.SinifID
                           LEFT JOIN Tahsilatlar t ON k.KayitID = t.KayitID
                           GROUP BY k.KayitID, k.OgrenciID, k.SinifID, k.KayitTarihi, k.ToplamUcret,
                                    o.Ad, o.Soyad, o.TcKimlikNo, s.SinifAdi
                           ORDER BY k.KayitID ASC";

            SqlCommand komut = new SqlCommand(sql, Baglanti.bgl);

            if (Baglanti.bgl.State == ConnectionState.Closed)
                Baglanti.bgl.Open();

            SqlDataReader dr = komut.ExecuteReader();
            while (dr.Read())
            {
                EntityKayit ent = new EntityKayit();
                ent.KayitID = Convert.ToInt32(dr["KayitID"]);
                ent.OgrenciID = Convert.ToInt32(dr["OgrenciID"]);
                ent.SinifID = Convert.ToInt32(dr["SinifID"]);
                ent.KayitTarihi = Convert.ToDateTime(dr["KayitTarihi"]);
                ent.ToplamUcret = Convert.ToDecimal(dr["ToplamUcret"]);
                ent.OgrenciAdSoyad = dr["OgrenciAdSoyad"].ToString();
                ent.TcKimlikNo = dr["TcKimlikNo"].ToString();
                ent.SinifAdi = dr["SinifAdi"].ToString();
                ent.OdenenToplam = Convert.ToDecimal(dr["OdenenToplam"]);
                ent.KalanBorc = Convert.ToDecimal(dr["KalanBorc"]);
                ent.Durum = ent.KalanBorc <= 0 ? "Ödendi" : "Borçlu (" + ent.KalanBorc.ToString("C2") + ")";
                liste.Add(ent);
            }
            dr.Close();
            Baglanti.bgl.Close();
            return liste;
        }

        // 2. Bir Sınıfa Kayıtlı Öğrenci Sayısını Bulma (Kapasite Kontrolü İçin)
        public static int SinifMevcutSayisi(int sinifId)
        {
            SqlCommand komut = new SqlCommand("SELECT COUNT(*) FROM Kayitlar WHERE SinifID = @p1", Baglanti.bgl);
            komut.Parameters.AddWithValue("@p1", sinifId);

            if (Baglanti.bgl.State == ConnectionState.Closed)
                Baglanti.bgl.Open();

            int sayi = Convert.ToInt32(komut.ExecuteScalar());
            Baglanti.bgl.Close();
            return sayi;
        }

        // 3. Sınıfın Maksimum Kapasitesini Öğrenme
        public static int SinifKapasitesi(int sinifId)
        {
            SqlCommand komut = new SqlCommand("SELECT Kapasite FROM Siniflar WHERE SinifID = @p1", Baglanti.bgl);
            komut.Parameters.AddWithValue("@p1", sinifId);

            if (Baglanti.bgl.State == ConnectionState.Closed)
                Baglanti.bgl.Open();

            object sonuc = komut.ExecuteScalar();
            Baglanti.bgl.Close();
            return sonuc != null ? Convert.ToInt32(sonuc) : 0;
        }

        // 4. Öğrenci Aynı Sınıfa Zaten Kayıtlı mı Kontrolü
        public static bool OgrenciSiniftaKayitliMi(int ogrenciId, int sinifId)
        {
            SqlCommand komut = new SqlCommand("SELECT COUNT(*) FROM Kayitlar WHERE OgrenciID = @p1 AND SinifID = @p2", Baglanti.bgl);
            komut.Parameters.AddWithValue("@p1", ogrenciId);
            komut.Parameters.AddWithValue("@p2", sinifId);

            if (Baglanti.bgl.State == ConnectionState.Closed)
                Baglanti.bgl.Open();

            int sayi = Convert.ToInt32(komut.ExecuteScalar());
            Baglanti.bgl.Close();
            return sayi > 0;
        }

        // 5. Yeni Kurs Kaydı Oluşturma
        public static int KayitEkle(EntityKayit p)
        {
            SqlCommand komut = new SqlCommand("INSERT INTO Kayitlar (OgrenciID, SinifID, KayitTarihi, ToplamUcret) VALUES (@p1, @p2, @p3, @p4); SELECT SCOPE_IDENTITY();", Baglanti.bgl);
            komut.Parameters.AddWithValue("@p1", p.OgrenciID);
            komut.Parameters.AddWithValue("@p2", p.SinifID);
            komut.Parameters.AddWithValue("@p3", p.KayitTarihi);
            komut.Parameters.AddWithValue("@p4", p.ToplamUcret);

            if (Baglanti.bgl.State == ConnectionState.Closed)
                Baglanti.bgl.Open();

            object donenId = komut.ExecuteScalar();
            Baglanti.bgl.Close();
            return donenId != null ? Convert.ToInt32(donenId) : 0;
        }

        // 6. Kayıt Silme
        public static int KayitSil(int kayitId)
        {
            SqlCommand komut = new SqlCommand("DELETE FROM Kayitlar WHERE KayitID = @p1", Baglanti.bgl);
            komut.Parameters.AddWithValue("@p1", kayitId);

            if (Baglanti.bgl.State == ConnectionState.Closed)
                Baglanti.bgl.Open();

            int sonuc = komut.ExecuteNonQuery();
            Baglanti.bgl.Close();
            return sonuc;
        }

        public static DataTable BorcluOgrenciler()
        {
            SqlCommand komut = new SqlCommand("sp_BorcluOgrenciler", Baglanti.bgl);
            komut.CommandType = CommandType.StoredProcedure;

            DataTable tablo = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter(komut);
            da.Fill(tablo);
            return tablo;
        }
    }
}