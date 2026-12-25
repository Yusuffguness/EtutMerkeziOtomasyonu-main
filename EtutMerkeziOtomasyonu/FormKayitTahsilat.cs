using System;
using System.Collections.Generic;
using System.Windows.Forms;
using EtutMerkeziOtomasyonu.BLL;
using EtutMerkeziOtomasyonu.Entity;

namespace EtutMerkeziOtomasyonu
{
    public partial class FormKayitTahsilat : Form
    {
        // Oturum açan kullanıcı
        public EntityKullanici aktifKullanici;

        // Tablodan seçilen kaydın ID'si ve kalan borcu
        private int secilenKayitId = 0;
        private decimal secilenKalanBorc = 0;

        public FormKayitTahsilat()
        {
            InitializeComponent();
        }

        public FormKayitTahsilat(EntityKullanici kullanici) : this()
        {
            aktifKullanici = kullanici;
        }

        private void FormKayitTahsilat_Load(object sender, EventArgs e)
        {
            KayitlariListele();
            OgrencileriDoldur();
            SiniflariDoldur();
            FormuTemizle();
        }

        // 1. Kurs Kayıtlarını, Ödenen Tutarları ve Kalan Borçları Listeleme
        private void KayitlariListele()
        {
            dgvKayitlar.DataSource = BLLKayit.KayitListesi();

            // Gizlenecek ID sütunları
            if (dgvKayitlar.Columns["OgrenciID"] != null) dgvKayitlar.Columns["OgrenciID"].Visible = false;
            if (dgvKayitlar.Columns["SinifID"] != null) dgvKayitlar.Columns["SinifID"].Visible = false;
            if (dgvKayitlar.Columns["KayitTarihi"] != null) dgvKayitlar.Columns["KayitTarihi"].Visible = false;
            // KalanBorc sütunu zaten ayrı gösterildiği için tekrar eden Durum sütununu sadeleştiriyoruz
            if (dgvKayitlar.Columns["Durum"] != null) dgvKayitlar.Columns["Durum"].Visible = false;

            if (dgvKayitlar.Columns["KayitID"] != null)
            {
                dgvKayitlar.Columns["KayitID"].HeaderText = "No";
                dgvKayitlar.Columns["KayitID"].DisplayIndex = 0;
                dgvKayitlar.Columns["KayitID"].FillWeight = 40;
            }

            if (dgvKayitlar.Columns["OgrenciAdSoyad"] != null)
            {
                dgvKayitlar.Columns["OgrenciAdSoyad"].HeaderText = "Öğrenci Adı Soyadı";
                dgvKayitlar.Columns["OgrenciAdSoyad"].DisplayIndex = 1;
                dgvKayitlar.Columns["OgrenciAdSoyad"].FillWeight = 145;
            }

            if (dgvKayitlar.Columns["TcKimlikNo"] != null)
            {
                dgvKayitlar.Columns["TcKimlikNo"].HeaderText = "TC Kimlik";
                dgvKayitlar.Columns["TcKimlikNo"].DisplayIndex = 2;
                dgvKayitlar.Columns["TcKimlikNo"].FillWeight = 100;
            }

            if (dgvKayitlar.Columns["SinifAdi"] != null)
            {
                dgvKayitlar.Columns["SinifAdi"].HeaderText = "Sınıfı";
                dgvKayitlar.Columns["SinifAdi"].DisplayIndex = 3;
                dgvKayitlar.Columns["SinifAdi"].FillWeight = 105;
            }

            if (dgvKayitlar.Columns["ToplamUcret"] != null)
            {
                dgvKayitlar.Columns["ToplamUcret"].HeaderText = "Toplam Ücret";
                dgvKayitlar.Columns["ToplamUcret"].DefaultCellStyle.Format = "C2";
                dgvKayitlar.Columns["ToplamUcret"].DisplayIndex = 4;
                dgvKayitlar.Columns["ToplamUcret"].FillWeight = 105;
            }

            if (dgvKayitlar.Columns["OdenenToplam"] != null)
            {
                dgvKayitlar.Columns["OdenenToplam"].HeaderText = "Ödenen";
                dgvKayitlar.Columns["OdenenToplam"].DefaultCellStyle.Format = "C2";
                dgvKayitlar.Columns["OdenenToplam"].DisplayIndex = 5;
                dgvKayitlar.Columns["OdenenToplam"].FillWeight = 100;
            }

            if (dgvKayitlar.Columns["KalanBorc"] != null)
            {
                dgvKayitlar.Columns["KalanBorc"].HeaderText = "Kalan Borç";
                dgvKayitlar.Columns["KalanBorc"].DefaultCellStyle.Format = "C2";
                dgvKayitlar.Columns["KalanBorc"].DisplayIndex = 6;
                dgvKayitlar.Columns["KalanBorc"].FillWeight = 105;
            }
        }

        // 2. Öğrenciler Açılır Kutusunu Doldurma
        private void OgrencileriDoldur()
        {
            cmbOgrenci.DataSource = BLLOgrenci.OgrenciListesi();
            cmbOgrenci.DisplayMember = "AdSoyad";
            cmbOgrenci.ValueMember = "OgrenciID";
            cmbOgrenci.SelectedIndex = -1;
        }

        // 3. Sınıflar Açılır Kutusunu Doldurma
        private void SiniflariDoldur()
        {
            cmbSinif.DataSource = BLLSinif.SinifListesi();
            cmbSinif.DisplayMember = "SinifAdi";
            cmbSinif.ValueMember = "SinifID";
            cmbSinif.SelectedIndex = -1;
        }

        // 4. Tablodaki Satıra Tıklayınca Tahsilat Bölümüne Aktarma
        private void dgvKayitlar_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvKayitlar.Rows[e.RowIndex];
                secilenKayitId = Convert.ToInt32(row.Cells["KayitID"].Value);
                string ogrenci = row.Cells["OgrenciAdSoyad"].Value.ToString();
                string sinif = row.Cells["SinifAdi"].Value.ToString();
                secilenKalanBorc = Convert.ToDecimal(row.Cells["KalanBorc"].Value);

                lblSeciliOgrenci.Text = ogrenci + " (" + sinif + ")";
                lblKalanBorc.Text = secilenKalanBorc.ToString("C2");

                // Varsayılan ödeme tutarı kutusuna kalan borcu ya da 10.000 TL yaz
                if (secilenKalanBorc > 0)
                {
                    numTahsilatTutar.Value = secilenKalanBorc >= 10000 ? 10000 : secilenKalanBorc;
                }
                else
                {
                    numTahsilatTutar.Value = 0;
                }
            }
        }

        // 5. Yeni Kurs Kaydı Butonu (İş Kuralı 2: Kapasite Kontrolü Burada Çalışır)
        private void btnKayitEkle_Click(object sender, EventArgs e)
        {
            if (cmbOgrenci.SelectedValue == null)
            {
                MessageBox.Show("Lütfen bir öğrenci seçiniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbSinif.SelectedValue == null)
            {
                MessageBox.Show("Lütfen atanacak sınıfı seçiniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            EntityKayit ent = new EntityKayit
            {
                OgrenciID = Convert.ToInt32(cmbOgrenci.SelectedValue),
                SinifID = Convert.ToInt32(cmbSinif.SelectedValue),
                KayitTarihi = DateTime.Now,
                ToplamUcret = numUcret.Value
            };

            string hata = BLLKayit.KayitEkle(ent);
            if (string.IsNullOrEmpty(hata))
            {
                MessageBox.Show("Öğrenci kursa ve sınıfa başarıyla kaydedildi!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                KayitlariListele();
                FormuTemizle();
            }
            else
            {
                MessageBox.Show(hata, "İş Kuralı Uyarısı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // 6. Tahsilat / Ödeme Alma Butonu (İş Kuralı 3: Fazla Ödeme Engeli Burada Çalışır)
        private void btnTahsilatYap_Click(object sender, EventArgs e)
        {
            if (secilenKayitId <= 0)
            {
                MessageBox.Show("Lütfen sol tablodan ödeme yapılacak öğrenciyi seçiniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            EntityTahsilat ent = new EntityTahsilat
            {
                KayitID = secilenKayitId,
                OdenenTutar = numTahsilatTutar.Value,
                OdemeTarihi = DateTime.Now
            };

            string hata = BLLTahsilat.TahsilatEkle(ent);
            if (string.IsNullOrEmpty(hata))
            {
                MessageBox.Show(ent.OdenenTutar.ToString("C2") + " tutarındaki tahsilat başarıyla alındı ve borçtan düşüldü!", "Tahsilat Makbuzu", MessageBoxButtons.OK, MessageBoxIcon.Information);
                KayitlariListele();

                // Kalan borcu güncelle
                secilenKalanBorc -= ent.OdenenTutar;
                lblKalanBorc.Text = (secilenKalanBorc > 0 ? secilenKalanBorc : 0).ToString("C2");
                if (secilenKalanBorc <= 0)
                    numTahsilatTutar.Value = 0;
            }
            else
            {
                MessageBox.Show(hata, "İş Kuralı Uyarısı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // 7. Kayıt Silme Butonu (Yetki Kontrolü)
        private void btnKayitSil_Click(object sender, EventArgs e)
        {
            if (secilenKayitId <= 0)
            {
                MessageBox.Show("Lütfen tablodan silinecek kaydı seçiniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult onay = MessageBox.Show(lblSeciliOgrenci.Text + " kaydını silmek istediğinize emin misiniz?\n(Bu işlem bu kayda ait tüm ödeme geçmişini de silecektir!)", "Kayıt Silme", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (onay == DialogResult.Yes)
            {
                string rol = aktifKullanici != null ? aktifKullanici.Rol : "Sekreter";
                string hata = BLLKayit.KayitSil(secilenKayitId, rol);
                if (string.IsNullOrEmpty(hata))
                {
                    MessageBox.Show("Kurs kaydı başarıyla silindi!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    KayitlariListele();
                    FormuTemizle();
                }
                else
                {
                    MessageBox.Show(hata, "İş Kuralı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        // 8. Ödeme Geçmişi Makbuzları Butonu
        private void btnGecmis_Click(object sender, EventArgs e)
        {
            if (secilenKayitId <= 0)
            {
                MessageBox.Show("Lütfen ödeme geçmişini görmek istediğiniz öğrenci kaydını tablodan seçiniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var liste = BLLTahsilat.TahsilatListesi(secilenKayitId);
            if (liste == null || liste.Count == 0)
            {
                MessageBox.Show("Bu öğrenciye ait sistemde henüz bir ödeme makbuzu bulunmamaktadır.", "Ödeme Geçmişi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string mesaj = "--- " + lblSeciliOgrenci.Text + " ÖDEME GEÇMİŞİ ---\n\n";
            int sira = 1;
            decimal toplamOdenen = 0;
            foreach (var item in liste)
            {
                mesaj += sira + ". Makbuz Tarihi: " + item.OdemeTarihi.ToString("dd.MM.yyyy HH:mm") + " | Tutar: " + item.OdenenTutar.ToString("C2") + "\n";
                toplamOdenen += item.OdenenTutar;
                sira++;
            }
            mesaj += "\nToplam Yapılan Ödeme: " + toplamOdenen.ToString("C2");
            mesaj += "\nKalan Borç: " + lblKalanBorc.Text;

            MessageBox.Show(mesaj, "Tahsilat Geçmişi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void FormuTemizle()
        {
            secilenKayitId = 0;
            secilenKalanBorc = 0;
            lblSeciliOgrenci.Text = "(Tablodan bir kayıt seçin)";
            lblKalanBorc.Text = "0.00 TL";
            numTahsilatTutar.Value = 10000;
            if (cmbOgrenci.Items.Count > 0) cmbOgrenci.SelectedIndex = -1;
            if (cmbSinif.Items.Count > 0) cmbSinif.SelectedIndex = -1;
        }

        private void numTahsilatTutar_ValueChanged(object sender, EventArgs e)
        {

        }
    }
}
