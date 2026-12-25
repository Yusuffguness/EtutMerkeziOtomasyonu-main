using System;
using System.Collections.Generic;
using EtutMerkeziOtomasyonu.DAL;
using EtutMerkeziOtomasyonu.Entity;

namespace EtutMerkeziOtomasyonu.BLL
{
    public class BLLOgrenci
    {
        // 1. Listeleme
        public static List<EntityOgrenci> OgrenciListesi()
        {
            return DALOgrenci.OgrenciListesi();
        }

        // 2. Ekleme ve İş Kuralı Denetimi
        public static bool OgrenciEkle(EntityOgrenci p, out string hata)
        {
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

            // Kural 3: Veli seçilmiş olmak zorunda
            if (p.VeliID <= 0)
            {
                hata = "Lütfen öğrenciye ait bir veli seçiniz!";
                return false;
            }

            hata = "";
            return DALOgrenci.OgrenciEkle(p) > 0;
        }

        // 3. Güncelleme
        public static bool OgrenciGuncelle(EntityOgrenci p, out string hata)
        {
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
        public static bool OgrenciSil(int ogrenciId, string kullaniciRolu, out string hata)
        {
            // Kural 4: Sadece 'Yonetici' silebilir!
            if (kullaniciRolu != "Yonetici")
            {
                hata = "Öğrenci silme yetkisi sadece 'Yönetici' rolündeki kullanıcılara aittir!";
                return false;
            }

            if (ogrenciId <= 0)
            {
                hata = "Lütfen silinecek öğrenciyi tablodan seçiniz!";
                return false;
            }

            hata = "";
            return DALOgrenci.OgrenciSil(ogrenciId) > 0;
        }
    }
}