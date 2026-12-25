using System;
using System.Windows.Forms;
using EtutMerkeziOtomasyonu.BLL;
using EtutMerkeziOtomasyonu.Entity;

namespace EtutMerkeziOtomasyonu
{
    public partial class FormVeliEkle : Form
    {
        // Eklenen velinin ID'sini öğrenci formuna geri aktarmak için:
        public int EklenenVeliId { get; set; } = 0;

        public FormVeliEkle()
        {
            InitializeComponent();
        }

        private void FormVeliEkle_Load(object sender, EventArgs e)
        {
            if (cmbYakinlik.Items.Count > 0)
                cmbYakinlik.SelectedIndex = 0; // Varsayılan "Anne"
        }

        private void btnVeliKaydet_Click(object sender, EventArgs e)
        {
            EntityVeli yeniVeli = new EntityVeli
            {
                Ad = txtVeliAd.Text.Trim(),
                Soyad = txtVeliSoyad.Text.Trim(),
                Telefon = txtVeliTelefon.Text.Trim(),
                Yakinlik = cmbYakinlik.Text
            };

            string hata;
            int yeniId = BLLVeli.VeliEkle(yeniVeli, out hata);

            if (yeniId > 0)
            {
                EklenenVeliId = yeniId;
                MessageBox.Show("Yeni veli kaydı başarıyla oluşturuldu!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show(hata, "İş Kuralı Uyarısı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnVeliIptal_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
