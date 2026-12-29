using System;
using System.Collections.Generic;
using System.Data;
using EtutMerkeziOtomasyonu.DAL;
using EtutMerkeziOtomasyonu.Entity;

namespace EtutMerkeziOtomasyonu.BLL
{
    public class BLLSinif
    {
        // 1. Sınıf Listesini Getir
        public static List<EntitySinif> SinifListesi()
        {
            return DALSinif.SinifListesi();
        }

        // 2. Yeni Sınıf Ekleme ve İş Kuralları
        public static string SinifEkle(EntitySinif p)
        {
            string yetkiHatasi = BLLYetki.YetkiHatasi("Siniflar", YetkiIslem.Ekleme);
            if (yetkiHatasi != "") return yetkiHatasi;

            if (string.IsNullOrWhiteSpace(p.SinifAdi) || p.SinifAdi.Trim().Length < 2)
            {
                return "Sınıf adı en az 2 karakter olmalı ve boş bırakılamaz!";
            }

            if (p.Kapasite <= 0 || p.Kapasite > 100)
            {
                return "Sınıf kapasitesi 1 ile 100 arasında bir sayı olmalıdır!";
            }

            // Mükerrer Sınıf Adı Kontrolü
            if (DALSinif.SinifAdiVarMi(p.SinifAdi))
            {
                return "Bu sınıf adı (" + p.SinifAdi + ") zaten kayıtlı! Lütfen farklı bir sınıf adı giriniz.";
            }

            int sonuc = DALSinif.SinifEkle(p);
            return sonuc > 0 ? "" : "Sınıf veritabanına eklenirken bir hata oluştu!";
        }

        // 3. Sınıf Güncelleme ve İş Kuralları
        public static string SinifGuncelle(EntitySinif p)
        {
            string yetkiHatasi = BLLYetki.YetkiHatasi("Siniflar", YetkiIslem.Guncelleme);
            if (yetkiHatasi != "") return yetkiHatasi;

            if (p.SinifID <= 0)
            {
                return "Lütfen güncellenecek sınıfı tablodan seçiniz!";
            }

            if (string.IsNullOrWhiteSpace(p.SinifAdi) || p.SinifAdi.Trim().Length < 2)
            {
                return "Sınıf adı en az 2 karakter olmalı ve boş bırakılamaz!";
            }

            if (p.Kapasite <= 0 || p.Kapasite > 100)
            {
                return "Sınıf kapasitesi 1 ile 100 arasında bir sayı olmalıdır!";
            }

            // Kendi ID'si hariç aynı isimde başka bir sınıf var mı kontrolü
            if (DALSinif.SinifAdiVarMi(p.SinifAdi, p.SinifID))
            {
                return "Bu sınıf adı (" + p.SinifAdi + ") başka bir sınıfta zaten kullanılıyor!";
            }

            int sonuc = DALSinif.SinifGuncelle(p);
            return sonuc > 0 ? "" : "Sınıf bilgileri güncellenirken bir hata oluştu!";
        }

        // 4. Sınıf Silme ve Güvenlik Kuralları
        public static string SinifSil(int sinifId)
        {
            // Kural 1: Yetki Kontrolü
            string yetkiHatasi = BLLYetki.YetkiHatasi("Siniflar", YetkiIslem.Silme);
            if (yetkiHatasi != "") return yetkiHatasi;

            // Kural 2: İlişkisel Bütünlük Kontrolü (Öğrencisi olan sınıf silinemez)
            if (DALSinif.SiniftaOgrenciVarMi(sinifId))
            {
                return "Bu sınıfta kayıtlı öğrenciler bulunmaktadır! Öğrencileri başka sınıfa aktarmadan bu sınıfı silemezsiniz.";
            }

            int sonuc = DALSinif.SinifSil(sinifId);
            return sonuc > 0 ? "" : "Sınıf silinirken bir hata oluştu!";
        }

        public static DataTable SinifDolulukRaporu()
        {
            return DALSinif.SinifDolulukRaporu();
        }
    }
}