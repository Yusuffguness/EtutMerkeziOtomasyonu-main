using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using EtutMerkeziOtomasyonu.BLL;
using EtutMerkeziOtomasyonu.Entity;

namespace EtutMerkeziOtomasyonu
{
    // Seçilen kurs kaydının ödemelerini listeler ve yetkili kullanıcıya ödeme sildirir
    public partial class FormTahsilatGecmisi : Form
    {
        private readonly int kayitId;

        public FormTahsilatGecmisi(int kayitId, string ogrenci)
        {
            InitializeComponent();
            this.kayitId = kayitId;
            lblBaslik.Text = ogrenci;
        }

        private void FormTahsilatGecmisi_Load(object sender, EventArgs e)
        {
            btnTahsilatSil.Enabled = BLLYetki.YetkiVarMi("Tahsilatlar", YetkiIslem.Silme);
            Listele();
        }

        private void Listele()
        {
            List<EntityTahsilat> liste = BLLTahsilat.TahsilatListesi(kayitId);
            dgvTahsilatlar.DataSource = liste;

            dgvTahsilatlar.Columns["KayitID"].Visible = false;
            dgvTahsilatlar.Columns["OgrenciAdSoyad"].Visible = false;
            dgvTahsilatlar.Columns["TahsilatID"].HeaderText = "Makbuz No";
            dgvTahsilatlar.Columns["OdenenTutar"].HeaderText = "Tutar";
            dgvTahsilatlar.Columns["OdenenTutar"].DefaultCellStyle.Format = "C2";
            dgvTahsilatlar.Columns["OdemeTarihi"].HeaderText = "Ödeme Tarihi";
            dgvTahsilatlar.Columns["OdemeTarihi"].DefaultCellStyle.Format = "dd.MM.yyyy";

            lblToplam.Text = "Toplam Ödeme: " + liste.Sum(t => t.OdenenTutar).ToString("C2");
        }

        private void btnTahsilatSil_Click(object sender, EventArgs e)
        {
            if (dgvTahsilatlar.CurrentRow == null)
            {
                MessageBox.Show("Lütfen silinecek ödemeyi seçiniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            EntityTahsilat secilen = (EntityTahsilat)dgvTahsilatlar.CurrentRow.DataBoundItem;
            DialogResult onay = MessageBox.Show(
                secilen.OdemeTarihi.ToString("dd.MM.yyyy") + " tarihli " + secilen.OdenenTutar.ToString("C2") + " ödemeyi silmek istediğinize emin misiniz?\n(Tutar öğrencinin borcuna geri eklenir!)",
                "Tahsilat Silme", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (onay != DialogResult.Yes) return;

            string hata = BLLTahsilat.TahsilatSil(secilen.TahsilatID);
            if (string.IsNullOrEmpty(hata))
                Listele();
            else
                MessageBox.Show(hata, "İş Kuralı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
