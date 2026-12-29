using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Text;
using EtutMerkeziOtomasyonu.DAL;
using EtutMerkeziOtomasyonu.Entity;
using Microsoft.VisualBasic.FileIO;

namespace EtutMerkeziOtomasyonu.BLL
{
    public class BLLOgrenci
    {
        // 1. Listeleme
        public static List<EntityOgrenci> OgrenciListesi()
        {
            return DALOgrenci.OgrenciListesi();
        }

        // 1.1 Ad, Soyad veya TC'ye Göre Arama
        public static List<EntityOgrenci> OgrenciAra(string aramaMetni)
        {
            return DALOgrenci.OgrenciAra(aramaMetni);
        }

        public static DataTable SilinmisOgrenciler()
        {
            return DALOgrenci.SilinmisOgrenciler();
        }

        // 2. Ekleme ve İş Kuralı Denetimi
        public static bool OgrenciEkle(EntityOgrenci p, out string hata)
        {
            if (!OgrenciGecerliMi(p, out hata))
                return false;

            // Kural 3: Veli seçilmiş olmak zorunda
            if (p.VeliID <= 0)
            {
                hata = "Lütfen öğrenciye ait bir veli seçiniz!";
                return false;
            }

            if (DALOgrenci.OgrenciEkle(p) > 0)
                return true;

            hata = "Öğrenci veritabanına eklenirken bir hata oluştu!";
            return false;
        }

        // Yeni öğrencinin veli dışındaki kuralları (CSV içe aktarma da kullanır)
        private static bool OgrenciGecerliMi(EntityOgrenci p, out string hata)
        {
            hata = BLLYetki.YetkiHatasi("Ogrenciler", YetkiIslem.Ekleme);
            if (hata != "") return false;

            // Kural 1: TC 11 haneli olmak zorunda
            if (string.IsNullOrWhiteSpace(p.TcKimlikNo) || p.TcKimlikNo.Length != 11)
            {
                hata = "TC Kimlik Numarası 11 haneli olmak zorundadır!";
                return false;
            }

            // Kural 1.1 (İş Kuralı 2): Aynı TC ile ikinci öğrenci kaydı yapılamaz!
            if (DALOgrenci.TcVarMi(p.TcKimlikNo))
            {
                hata = "Bu TC Kimlik Numarası (" + p.TcKimlikNo + ") ile kayıtlı bir öğrenci zaten var!";
                return false;
            }

            // Kural 2: Ad ve Soyad boş geçilemez
            if (string.IsNullOrWhiteSpace(p.Ad) || string.IsNullOrWhiteSpace(p.Soyad))
            {
                hata = "Öğrenci adı ve soyadı boş bırakılamaz!";
                return false;
            }

            return true;
        }

        // 3. Güncelleme
        public static bool OgrenciGuncelle(EntityOgrenci p, out string hata)
        {
            hata = BLLYetki.YetkiHatasi("Ogrenciler", YetkiIslem.Guncelleme);
            if (hata != "") return false;

            if (p.OgrenciID <= 0)
            {
                hata = "Lütfen güncellenecek öğrenciyi tablodan seçiniz!";
                return false;
            }

            if (string.IsNullOrWhiteSpace(p.TcKimlikNo) || p.TcKimlikNo.Length != 11)
            {
                hata = "TC Kimlik Numarası 11 haneli olmak zorundadır!";
                return false;
            }

            // Başka bir öğrencinin TC'si ile çakışmasın
            if (DALOgrenci.TcVarMi(p.TcKimlikNo, p.OgrenciID))
            {
                hata = "Bu TC Kimlik Numarası başka bir öğrenciye aittir!";
                return false;
            }

            if (string.IsNullOrWhiteSpace(p.Ad) || string.IsNullOrWhiteSpace(p.Soyad))
            {
                hata = "Öğrenci adı ve soyadı boş bırakılamaz!";
                return false;
            }

            hata = "";
            return DALOgrenci.OgrenciGuncelle(p) > 0;
        }

        // 4. Silme (Yetki Kontrolü ile!)
        public static bool OgrenciSil(int ogrenciId, out string hata)
        {
            // Kural 4: Sadece silme yetkisi olan kullanıcı silebilir!
            hata = BLLYetki.YetkiHatasi("Ogrenciler", YetkiIslem.Silme);
            if (hata != "") return false;

            if (ogrenciId <= 0)
            {
                hata = "Lütfen silinecek öğrenciyi tablodan seçiniz!";
                return false;
            }

            hata = "";
            return DALOgrenci.OgrenciSil(ogrenciId) > 0;
        }

        // 5. CSV Dışa Aktarma (içe aktarma ile aynı sütun düzeni)
        public const string CsvBaslik = "TcKimlikNo;Ad;Soyad;DogumTarihi;VeliAd;VeliSoyad;VeliTelefon;VeliYakinlik";

        public static int CsvDisaAktar(string dosyaYolu)
        {
            List<EntityOgrenci> ogrenciler = DALOgrenci.OgrenciListesi();
            List<EntityVeli> veliler = DALVeli.VeliListesi();

            using (StreamWriter yazici = new StreamWriter(dosyaYolu, false, new UTF8Encoding(true)))
            {
                yazici.WriteLine(CsvBaslik);
                foreach (EntityOgrenci o in ogrenciler)
                {
                    EntityVeli v = veliler.Find(x => x.VeliID == o.VeliID);
                    string dogum = o.DogumTarihi.HasValue ? o.DogumTarihi.Value.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture) : "";
                    string[] alanlar = { o.TcKimlikNo, o.Ad, o.Soyad, dogum, v.Ad, v.Soyad, v.Telefon.Trim(), v.Yakinlik };
                    yazici.WriteLine(string.Join(";", Array.ConvertAll(alanlar, CsvAlani)));
                }
            }
            return ogrenciler.Count;
        }

        // Ayraç, tırnak veya satır sonu içeren alanları tırnak içine alır
        public static string CsvAlani(string deger)
        {
            if (deger.IndexOfAny(new[] { ';', '"', '\n', '\r' }) < 0)
                return deger;
            return "\"" + deger.Replace("\"", "\"\"") + "\"";
        }

        // 6. CSV İçe Aktarma: geçerli satırları tabloya yazar, eklenen sayısını döndürür
        public static int CsvIceAktar(string dosyaYolu, out List<string> hatalar)
        {
            hatalar = new List<string>();
            int eklenen = 0;

            string metin = CsvMetniOku(dosyaYolu);
            string ilkSatir = metin.Split('\n')[0];
            List<EntityVeli> veliler = DALVeli.VeliListesi();

            using (TextFieldParser okuyucu = new TextFieldParser(new StringReader(metin)))
            {
                okuyucu.SetDelimiters(ilkSatir.Contains(";") ? ";" : ",");
                okuyucu.HasFieldsEnclosedInQuotes = true;

                string[] baslik = okuyucu.EndOfData ? new string[0] : okuyucu.ReadFields();
                if (string.Join(";", baslik) != CsvBaslik)
                {
                    hatalar.Add("Dosyanın ilk satırı şu başlık olmalıdır:\n" + CsvBaslik);
                    return 0;
                }

                while (!okuyucu.EndOfData)
                {
                    long satirNo = okuyucu.LineNumber;
                    string hata;
                    try
                    {
                        hata = CsvSatiriEkle(okuyucu.ReadFields(), veliler);
                    }
                    catch (Exception ex)
                    {
                        hata = ex.Message;
                    }

                    if (hata == "")
                        eklenen++;
                    else
                        hatalar.Add("Satır " + satirNo + ": " + hata);
                }
            }
            return eklenen;
        }

        // Excel'in "CSV" kaydı UTF-8 yerine Windows-1254 olabilir; ikisi de okunur
        private static string CsvMetniOku(string dosyaYolu)
        {
            byte[] veri = File.ReadAllBytes(dosyaYolu);
            try
            {
                return new UTF8Encoding(false, true).GetString(veri).TrimStart('\uFEFF');
            }
            catch (DecoderFallbackException)
            {
                return Encoding.GetEncoding(1254).GetString(veri);
            }
        }

        private static string CsvSatiriEkle(string[] alan, List<EntityVeli> veliler)
        {
            if (alan.Length != 8)
                return "8 sütun olmalı, " + alan.Length + " sütun var!";

            EntityOgrenci o = new EntityOgrenci { TcKimlikNo = alan[0], Ad = alan[1], Soyad = alan[2] };

            if (alan[3] != "")
            {
                DateTime dogum;
                string[] bicimler = { "d.M.yyyy", "yyyy-MM-dd", "d/M/yyyy" };
                if (!DateTime.TryParseExact(alan[3], bicimler, CultureInfo.InvariantCulture, DateTimeStyles.None, out dogum))
                    return "Doğum tarihi geçersiz: " + alan[3];
                o.DogumTarihi = dogum;
            }

            string hata;
            if (!OgrenciGecerliMi(o, out hata))
                return hata;

            // Aynı ad, soyad ve telefona sahip veli varsa o kullanılır, yoksa yeni veli eklenir
            string telefon = alan[6].Replace(" ", "");
            if (telefon.Length == 10) telefon = "0" + telefon; // Excel baştaki sıfırı siler
            if (telefon.Length != 11)
                return "Veli telefonu 11 haneli olmalıdır!";

            EntityVeli veli = veliler.Find(v => v.Telefon.Trim() == telefon && v.Ad == alan[4] && v.Soyad == alan[5]);
            if (veli == null)
            {
                veli = new EntityVeli { Ad = alan[4], Soyad = alan[5], Telefon = telefon, Yakinlik = alan[7] };
                veli.VeliID = BLLVeli.VeliEkle(veli, out hata);
                if (veli.VeliID <= 0)
                    return hata;
                veliler.Add(veli);
            }

            o.VeliID = veli.VeliID;
            return OgrenciEkle(o, out hata) ? "" : hata;
        }
    }
}