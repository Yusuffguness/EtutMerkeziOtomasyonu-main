using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using EtutMerkeziOtomasyonu.Entity;

namespace EtutMerkeziOtomasyonu.DAL
{
    public class DALOgrenci
    {
        // 1. Öğrencileri Velileriyle Birlikte (INNER JOIN ile) Listeleme
        public static List<EntityOgrenci> OgrenciListesi()
        {
            string sql = @"SELECT o.OgrenciID, o.TcKimlikNo, o.Ad, o.Soyad, o.DogumTarihi, o.VeliID,
                                  (v.Ad + ' ' + v.Soyad) AS VeliAdSoyad, v.Telefon AS VeliTelefon
                           FROM Ogrenciler o
                           INNER JOIN Veliler v ON o.VeliID = v.VeliID
                           ORDER BY o.OgrenciID ASC";

            return OgrencileriOku(new SqlCommand(sql, Baglanti.bgl));
        }

        // 1.2 Ad, Soyad veya TC'ye Göre Arama (Stored Procedure)
        public static List<EntityOgrenci> OgrenciAra(string aramaMetni)
        {
            SqlCommand komut = new SqlCommand("sp_OgrenciAra", Baglanti.bgl);
            komut.CommandType = CommandType.StoredProcedure;
            komut.Parameters.Add("@AramaMetni", SqlDbType.NVarChar, 50).Value = aramaMetni;
            return OgrencileriOku(komut);
        }

        private static List<EntityOgrenci> OgrencileriOku(SqlCommand komut)
        {
            List<EntityOgrenci> liste = new List<EntityOgrenci>();

            if (Baglanti.bgl.State == System.Data.ConnectionState.Closed)
                Baglanti.bgl.Open();

            SqlDataReader dr = komut.ExecuteReader();
            while (dr.Read())
            {
                EntityOgrenci ent = new EntityOgrenci
                {
                    OgrenciID = int.Parse(dr["OgrenciID"].ToString()),
                    TcKimlikNo = dr["TcKimlikNo"].ToString(),
                    Ad = dr["Ad"].ToString(),
                    Soyad = dr["Soyad"].ToString(),
                    DogumTarihi = dr["DogumTarihi"] != DBNull.Value ? Convert.ToDateTime(dr["DogumTarihi"]) : (DateTime?)null,
                    VeliID = int.Parse(dr["VeliID"].ToString()),
                    VeliAdSoyad = dr["VeliAdSoyad"].ToString(),
                    VeliTelefon = dr["VeliTelefon"].ToString()
                };
                liste.Add(ent);
            }
            dr.Close();
            Baglanti.bgl.Close();
            return liste;
        }

        // 1.1 TC Kimlik Numarası Veritabanında Zaten Var Mı Kontrolü
        public static bool TcVarMi(string tc, int haricOgrenciId = 0)
        {
            SqlCommand komut = new SqlCommand("SELECT COUNT(*) FROM Ogrenciler WHERE TcKimlikNo=@p1 AND OgrenciID!=@p2", Baglanti.bgl);
            komut.Parameters.AddWithValue("@p1", tc);
            komut.Parameters.AddWithValue("@p2", haricOgrenciId);

            if (Baglanti.bgl.State == System.Data.ConnectionState.Closed)
                Baglanti.bgl.Open();

            int adet = Convert.ToInt32(komut.ExecuteScalar());
            Baglanti.bgl.Close();
            return adet > 0;
        }

        // 2. Yeni Öğrenci Ekleme
        public static int OgrenciEkle(EntityOgrenci p)
        {
            try
            {
                SqlCommand komut = new SqlCommand("INSERT INTO Ogrenciler (TcKimlikNo, Ad, Soyad, DogumTarihi, VeliID) VALUES (@p1, @p2, @p3, @p4, @p5)", Baglanti.bgl);
                komut.Parameters.AddWithValue("@p1", p.TcKimlikNo);
                komut.Parameters.AddWithValue("@p2", p.Ad);
                komut.Parameters.AddWithValue("@p3", p.Soyad);
                komut.Parameters.AddWithValue("@p4", (object)p.DogumTarihi ?? DBNull.Value);
                komut.Parameters.AddWithValue("@p5", p.VeliID);

                if (Baglanti.bgl.State == System.Data.ConnectionState.Closed)
                    Baglanti.bgl.Open();

                int sonuc = komut.ExecuteNonQuery();
                Baglanti.bgl.Close();
                return sonuc;
            }
            catch
            {
                if (Baglanti.bgl.State == System.Data.ConnectionState.Open)
                    Baglanti.bgl.Close();
                return -1;
            }
        }

        // 3. Öğrenci Bilgilerini Güncelleme
        public static int OgrenciGuncelle(EntityOgrenci p)
        {
            SqlCommand komut = new SqlCommand("UPDATE Ogrenciler SET TcKimlikNo=@p1, Ad=@p2, Soyad=@p3, DogumTarihi=@p4, VeliID=@p5 WHERE OgrenciID=@p6", Baglanti.bgl);
            komut.Parameters.AddWithValue("@p1", p.TcKimlikNo);
            komut.Parameters.AddWithValue("@p2", p.Ad);
            komut.Parameters.AddWithValue("@p3", p.Soyad);
            komut.Parameters.AddWithValue("@p4", (object)p.DogumTarihi ?? DBNull.Value);
            komut.Parameters.AddWithValue("@p5", p.VeliID);
            komut.Parameters.AddWithValue("@p6", p.OgrenciID);

            if (Baglanti.bgl.State == System.Data.ConnectionState.Closed)
                Baglanti.bgl.Open();

            int sonuc = komut.ExecuteNonQuery();
            Baglanti.bgl.Close();
            return sonuc;
        }

        // 4. Öğrenci Silme
        public static int OgrenciSil(int ogrenciId)
        {
            SqlCommand komut = new SqlCommand("DELETE FROM Ogrenciler WHERE OgrenciID=@p1", Baglanti.bgl);
            komut.Parameters.AddWithValue("@p1", ogrenciId);

            if (Baglanti.bgl.State == System.Data.ConnectionState.Closed)
                Baglanti.bgl.Open();

            int sonuc = komut.ExecuteNonQuery();
            Baglanti.bgl.Close();
            return sonuc;
        }

        public static DataTable SilinmisOgrenciler()
        {
            SqlCommand komut = new SqlCommand("sp_SilinmisOgrenciler", Baglanti.bgl);
            komut.CommandType = CommandType.StoredProcedure;

            DataTable tablo = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter(komut);
            da.Fill(tablo);
            return tablo;
        }
    }
}