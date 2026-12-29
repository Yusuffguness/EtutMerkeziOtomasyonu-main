using System;
using System.Windows.Forms;
using EtutMerkeziOtomasyonu.BLL;

namespace EtutMerkeziOtomasyonu
{
    public partial class FormRapor : Form
    {
        public FormRapor()
        {
            InitializeComponent();
        }

        private void btnBorclular_Click(object sender, EventArgs e)
        {
            dgvRapor.DataSource = BLLKayit.BorcluOgrenciler();

            dgvRapor.Columns["TcKimlikNo"].HeaderText = "TC Kimlik No";
            dgvRapor.Columns["OgrenciAdSoyad"].HeaderText = "Öğrenci Adı Soyadı";
            dgvRapor.Columns["SinifAdi"].HeaderText = "Sınıfı";
            dgvRapor.Columns["ToplamUcret"].HeaderText = "Toplam Ücret";
            dgvRapor.Columns["OdenenToplam"].HeaderText = "Ödenen";
            dgvRapor.Columns["KalanBorc"].HeaderText = "Kalan Borç";
            dgvRapor.Columns["ToplamUcret"].DefaultCellStyle.Format = "C2";
            dgvRapor.Columns["OdenenToplam"].DefaultCellStyle.Format = "C2";
            dgvRapor.Columns["KalanBorc"].DefaultCellStyle.Format = "C2";
        }

        private void btnDoluluk_Click(object sender, EventArgs e)
        {
            dgvRapor.DataSource = BLLSinif.SinifDolulukRaporu();

            dgvRapor.Columns["SinifAdi"].HeaderText = "Sınıf Adı";
            dgvRapor.Columns["KayitliOgrenci"].HeaderText = "Kayıtlı Öğrenci";
            dgvRapor.Columns["BosKontenjan"].HeaderText = "Boş Kontenjan";
        }
    }
}
