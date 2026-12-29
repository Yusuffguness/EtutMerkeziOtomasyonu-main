using System;
using System.Windows.Forms;
using EtutMerkeziOtomasyonu.BLL;
using EtutMerkeziOtomasyonu.Entity;

namespace EtutMerkeziOtomasyonu
{
    public partial class FormSinif : Form
    {
        public FormSinif()
        {
            InitializeComponent();
        }

        private void FormSinif_Load(object sender, EventArgs e)
        {
            YetkileriUygula();
            Listele();
            OgretmenleriDoldur();
            FormuTemizle();
        }

        private void YetkileriUygula()
        {
            btnEkle.Enabled = BLLYetki.YetkiVarMi("Siniflar", YetkiIslem.Ekleme);
            btnGuncelle.Enabled = BLLYetki.YetkiVarMi("Siniflar", YetkiIslem.Guncelleme);
            btnSil.Enabled = BLLYetki.YetkiVarMi("Siniflar", YetkiIslem.Silme);
            btnYeniOgretmen.Enabled = BLLYetki.YetkiVarMi("Ogretmenler", YetkiIslem.Ekleme);
        }

        // 1. Sınıfları Listeleme ve Tablo Başlıklarını Düzenleme
        private void Listele()
        {
            dgvSiniflar.DataSource = BLLSinif.SinifListesi();

            if (dgvSiniflar.Columns["SinifID"] != null)
            {
                dgvSiniflar.Columns["SinifID"].HeaderText = "ID";
                dgvSiniflar.Columns["SinifID"].Width = 50;
            }

            if (dgvSiniflar.Columns["SinifAdi"] != null)
            {
                dgvSiniflar.Columns["SinifAdi"].HeaderText = "Sınıf Adı";
                dgvSiniflar.Columns["SinifAdi"].Width = 150;
            }

            if (dgvSiniflar.Columns["Kapasite"] != null)
            {
                dgvSiniflar.Columns["Kapasite"].HeaderText = "Kapasite";
                dgvSiniflar.Columns["Kapasite"].Width = 80;
            }

            if (dgvSiniflar.Columns["RehberOgretmenAdSoyad"] != null)
            {
                dgvSiniflar.Columns["RehberOgretmenAdSoyad"].HeaderText = "Rehber Öğretmen";
            }

            // Arka plandaki ID sütununu gizliyoruz
            if (dgvSiniflar.Columns["RehberOgretmenID"] != null)
            {
                dgvSiniflar.Columns["RehberOgretmenID"].Visible = false;
            }
        }

        // 2. Rehber Öğretmen ComboBox'ını Doldurma
        private void OgretmenleriDoldur(int secilecekOgretmenId = 0)
        {
            cmbOgretmen.DataSource = BLLOgretmen.OgretmenListesi();
            cmbOgretmen.DisplayMember = "AdSoyadBrans";
            cmbOgretmen.ValueMember = "OgretmenID";

            if (secilecekOgretmenId > 0)
                cmbOgretmen.SelectedValue = secilecekOgretmenId;
            else
                cmbOgretmen.SelectedIndex = -1;
        }

        // 3. Tablodaki Satıra Tıklandığında Kutuları Doldurma
        private void dgvSiniflar_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvSiniflar.Rows[e.RowIndex];
                txtSinifId.Text = row.Cells["SinifID"].Value.ToString();
                txtSinifAdi.Text = row.Cells["SinifAdi"].Value.ToString();
                numKapasite.Value = Convert.ToDecimal(row.Cells["Kapasite"].Value);

                if (row.Cells["RehberOgretmenID"].Value != null && row.Cells["RehberOgretmenID"].Value != DBNull.Value)
                {
                    cmbOgretmen.SelectedValue = Convert.ToInt32(row.Cells["RehberOgretmenID"].Value);
                }
                else
                {
                    cmbOgretmen.SelectedIndex = -1;
                }
            }
        }

        // 4. Yeni Sınıf Ekleme Butonu
        private void btnEkle_Click(object sender, EventArgs e)
        {
            EntitySinif ent = new EntitySinif();
            ent.SinifAdi = txtSinifAdi.Text.Trim();
            ent.Kapasite = (int)numKapasite.Value;
            ent.RehberOgretmenID = cmbOgretmen.SelectedValue != null ? (int?)Convert.ToInt32(cmbOgretmen.SelectedValue) : null;

            string hata = BLLSinif.SinifEkle(ent);
            if (string.IsNullOrEmpty(hata))
            {
                MessageBox.Show("Yeni sınıf başarıyla eklendi!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Listele();
                FormuTemizle();
            }
            else
            {
                MessageBox.Show(hata, "İş Kuralı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // 5. Sınıf Güncelleme Butonu
        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtSinifId.Text))
            {
                MessageBox.Show("Lütfen güncellenecek sınıfı tablodan seçiniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            EntitySinif ent = new EntitySinif();
            ent.SinifID = int.Parse(txtSinifId.Text);
            ent.SinifAdi = txtSinifAdi.Text.Trim();
            ent.Kapasite = (int)numKapasite.Value;
            ent.RehberOgretmenID = cmbOgretmen.SelectedValue != null ? (int?)Convert.ToInt32(cmbOgretmen.SelectedValue) : null;

            string hata = BLLSinif.SinifGuncelle(ent);
            if (string.IsNullOrEmpty(hata))
            {
                MessageBox.Show("Sınıf bilgileri başarıyla güncellendi!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Listele();
                FormuTemizle();
            }
            else
            {
                MessageBox.Show(hata, "İş Kuralı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // 6. Sınıf Silme Butonu (Kural 4 ve İlişkisel Güvenlik)
        private void btnSil_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtSinifId.Text))
            {
                MessageBox.Show("Lütfen silinecek sınıfı tablodan seçiniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult onay = MessageBox.Show(txtSinifAdi.Text + " isimli sınıfı silmek istediğinize emin misiniz?", "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (onay == DialogResult.Yes)
            {
                int id = int.Parse(txtSinifId.Text);
                string hata = BLLSinif.SinifSil(id);
                if (string.IsNullOrEmpty(hata))
                {
                    MessageBox.Show("Sınıf kaydı başarıyla silindi!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Listele();
                    FormuTemizle();
                }
                else
                {
                    MessageBox.Show(hata, "İş Kuralı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        // 7. Formu Temizleme Butonu
        private void btnTemizle_Click(object sender, EventArgs e)
        {
            FormuTemizle();
        }

        private void FormuTemizle()
        {
            txtSinifId.Clear();
            txtSinifAdi.Clear();
            numKapasite.Value = 20;
            cmbOgretmen.SelectedIndex = -1;
            txtSinifAdi.Focus();
        }

        // 8. Hızlı Öğretmen Ekleme [+] Butonu
        private void btnYeniOgretmen_Click(object sender, EventArgs e)
        {
            FormOgretmenEkle frm = new FormOgretmenEkle();
            if (frm.ShowDialog() == DialogResult.OK)
            {
                // Yeni öğretmen eklendiğinde açılır kutuyu güncelleyip o öğretmeni seçili yapıyoruz
                OgretmenleriDoldur(frm.EklenenOgretmenId);
            }
        }
    }
}
