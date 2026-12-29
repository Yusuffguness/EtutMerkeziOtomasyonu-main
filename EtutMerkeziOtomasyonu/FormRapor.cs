using System;
using System.Collections.Generic;
using System.Windows.Forms;
using EtutMerkeziOtomasyonu.BLL;
using EtutMerkeziOtomasyonu.Entity;

namespace EtutMerkeziOtomasyonu
{
    public partial class FormRapor : Form
    {
        // Raporlardaki sütunların ekranda görünen başlıkları
        private static readonly Dictionary<string, string> basliklar = new Dictionary<string, string>
        {
            { "TcKimlikNo", "TC Kimlik No" },
            { "OgrenciAdSoyad", "Öğrenci Adı Soyadı" },
            { "SinifAdi", "Sınıf Adı" },
            { "ToplamUcret", "Toplam Ücret" },
            { "OdenenToplam", "Ödenen" },
            { "KalanBorc", "Kalan Borç" },
            { "KayitliOgrenci", "Kayıtlı Öğrenci" },
            { "BosKontenjan", "Boş Kontenjan" },
            { "DogumTarihi", "Doğum Tarihi" },
            { "VeliAdSoyad", "Veli Adı Soyadı" },
            { "VeliTelefon", "Veli Telefonu" },
            { "SilinmeTarihi", "Silinme Tarihi" },
            { "OdemeSayisi", "Ödeme Sayısı" },
            { "ToplamTahsilat", "Toplam Tahsilat" },
            { "SonOdemeTarihi", "Son Ödeme Tarihi" }
        };

        private string raporAdi = "";

        public FormRapor()
        {
            InitializeComponent();
        }

        private void FormRapor_Load(object sender, EventArgs e)
        {
            dtpBaslangic.Value = DateTime.Today.AddMonths(-1);
            dtpBitis.Value = DateTime.Today;

            bool ogrenci = BLLYetki.YetkiVarMi("Ogrenciler", YetkiIslem.Okuma);
            bool tahsilat = BLLYetki.YetkiVarMi("Tahsilatlar", YetkiIslem.Okuma);
            btnBorclular.Enabled = tahsilat && BLLYetki.YetkiVarMi("Kayitlar", YetkiIslem.Okuma);
            btnDoluluk.Enabled = BLLYetki.YetkiVarMi("Siniflar", YetkiIslem.Okuma);
            btnSilinmis.Enabled = ogrenci;
            btnOgrenciAra.Enabled = ogrenci;
            btnTahsilatOzeti.Enabled = tahsilat;
        }

        private void btnBorclular_Click(object sender, EventArgs e)
        {
            RaporGoster(BLLKayit.BorcluOgrenciler(), "Borçlu Öğrenciler");
        }

        private void btnDoluluk_Click(object sender, EventArgs e)
        {
            RaporGoster(BLLSinif.SinifDolulukRaporu(), "Sınıf Doluluk Raporu");
        }

        private void btnSilinmis_Click(object sender, EventArgs e)
        {
            RaporGoster(BLLOgrenci.SilinmisOgrenciler(), "Silinmiş Öğrenciler");
        }

        private void btnOgrenciAra_Click(object sender, EventArgs e)
        {
            RaporGoster(BLLOgrenci.OgrenciAra(txtAra.Text.Trim()), "Öğrenci Arama");
        }

        private void btnTahsilatOzeti_Click(object sender, EventArgs e)
        {
            // İşareti kaldırılan tarih sınır olarak kullanılmaz
            DateTime? baslangic = dtpBaslangic.Checked ? dtpBaslangic.Value.Date : (DateTime?)null;
            DateTime? bitis = dtpBitis.Checked ? dtpBitis.Value.Date : (DateTime?)null;

            if (baslangic > bitis)
            {
                MessageBox.Show("Başlangıç tarihi bitiş tarihinden sonra olamaz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            RaporGoster(BLLTahsilat.TahsilatOzeti(baslangic, bitis), "Tahsilat Özeti");
        }

        private void RaporGoster(object veri, string ad)
        {
            dgvRapor.DataSource = null;
            dgvRapor.DataSource = veri;
            raporAdi = ad;
            lblBaslik.Text = "RAPORLAR - " + ad;

            foreach (DataGridViewColumn sutun in dgvRapor.Columns)
            {
                if (basliklar.ContainsKey(sutun.Name))
                    sutun.HeaderText = basliklar[sutun.Name];
                if (sutun.ValueType == typeof(decimal))
                    sutun.DefaultCellStyle.Format = "C2";
                if (sutun.Name == "OgrenciID" || sutun.Name == "VeliID" || sutun.Name == "AdSoyad")
                    sutun.Visible = false;
            }
        }

        private void btnCsv_Click(object sender, EventArgs e)
        {
            Kaydet("CSV (Excel) Dosyası|*.csv", yol => DisaAktar.CsvKaydet(dgvRapor, yol));
        }

        private void btnPdf_Click(object sender, EventArgs e)
        {
            Kaydet("PDF Dosyası|*.pdf", yol => DisaAktar.PdfKaydet(dgvRapor, raporAdi, yol));
        }

        private void Kaydet(string filtre, Action<string> kaydet)
        {
            if (dgvRapor.Rows.Count == 0)
            {
                MessageBox.Show("Lütfen önce kaydedilecek bir rapor listeleyiniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SaveFileDialog pencere = new SaveFileDialog())
            {
                pencere.Filter = filtre;
                pencere.FileName = raporAdi + " " + DateTime.Now.ToString("yyyy-MM-dd");
                if (pencere.ShowDialog() != DialogResult.OK) return;

                try
                {
                    kaydet(pencere.FileName);
                    MessageBox.Show("Rapor kaydedildi:\n" + pencere.FileName, "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Rapor kaydedilemedi:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
