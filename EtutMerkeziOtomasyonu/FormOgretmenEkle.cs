using System;
using System.Windows.Forms;
using EtutMerkeziOtomasyonu.BLL;
using EtutMerkeziOtomasyonu.Entity;

namespace EtutMerkeziOtomasyonu
{
    public partial class FormOgretmenEkle : Form
    {
        // Eklenen öğretmenin ID'sini sınıf formuna geri aktarmak için:
        public int EklenenOgretmenId { get; set; } = 0;

        public FormOgretmenEkle()
        {
            InitializeComponent();
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            EntityOgretmen yeniOgretmen = new EntityOgretmen
            {
                Ad = txtAd.Text.Trim(),
                Soyad = txtSoyad.Text.Trim(),
                Brans = txtBrans.Text.Trim()
            };

            string hata;
            int yeniId = BLLOgretmen.OgretmenEkle(yeniOgretmen, out hata);

            if (yeniId > 0)
            {
                EklenenOgretmenId = yeniId;
                MessageBox.Show("Yeni öğretmen kaydı başarıyla oluşturuldu!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show(hata, "İş Kuralı Uyarısı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnIptal_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
