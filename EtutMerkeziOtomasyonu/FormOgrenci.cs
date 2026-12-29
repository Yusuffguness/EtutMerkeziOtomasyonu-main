using System;
using System.Collections.Generic;
using System.Windows.Forms;
using EtutMerkeziOtomasyonu.BLL;
using EtutMerkeziOtomasyonu.Entity;

namespace EtutMerkeziOtomasyonu
{
    public partial class FormOgrenci : Form
    {
        public FormOgrenci()
        {
            InitializeComponent();
        }

        private void FormOgrenci_Load(object sender, EventArgs e)
        {
            YetkileriUygula();
            OgrencileriListele();
            VelileriYukle();
        }

        private void YetkileriUygula()
        {
            btnEkle.Enabled = BLLYetki.YetkiVarMi("Ogrenciler", YetkiIslem.Ekleme);
            btnCsvIce.Enabled = btnEkle.Enabled;
            btnGuncelle.Enabled = BLLYetki.YetkiVarMi("Ogrenciler", YetkiIslem.Guncelleme);
            btnSil.Enabled = BLLYetki.YetkiVarMi("Ogrenciler", YetkiIslem.Silme);
            btnYeniVeli.Enabled = BLLYetki.YetkiVarMi("Veliler", YetkiIslem.Ekleme);
        }

        private void OgrencileriListele()
        {
            dgvOgrenciler.DataSource = null;
            dgvOgrenciler.DataSource = BLLOgrenci.OgrenciAra(txtAra.Text.Trim());

            if (dgvOgrenciler.Columns.Count > 0)
            {
                dgvOgrenciler.Columns["OgrenciID"].HeaderText = "ID";
                dgvOgrenciler.Columns["TcKimlikNo"].HeaderText = "TC Kimlik No";
                dgvOgrenciler.Columns["Ad"].HeaderText = "Öğrenci Adı";
                dgvOgrenciler.Columns["Soyad"].HeaderText = "Soyadı";
                dgvOgrenciler.Columns["DogumTarihi"].HeaderText = "Doğum Tarihi";
                dgvOgrenciler.Columns["VeliID"].Visible = false;
                if (dgvOgrenciler.Columns["AdSoyad"] != null)
                    dgvOgrenciler.Columns["AdSoyad"].Visible = false;
                dgvOgrenciler.Columns["VeliAdSoyad"].HeaderText = "Veli Bilgisi";
                dgvOgrenciler.Columns["VeliTelefon"].HeaderText = "Veli Telefonu";
            }
        }

        // Her harfte sunucuya gitmemek için yazma durunca (300 ms) arama yapılır
        private void txtAra_TextChanged(object sender, EventArgs e)
        {
            tmrAra.Stop();
            tmrAra.Start();
        }

        private void tmrAra_Tick(object sender, EventArgs e)
        {
            tmrAra.Stop();
            OgrencileriListele();
        }

        private void VelileriYukle()
        {
            List<EntityVeli> veliler = BLLVeli.VeliListesi();
            cmbVeli.DataSource = veliler;
            cmbVeli.DisplayMember = "AdSoyad";
            cmbVeli.ValueMember = "VeliID";
        }

        private void dgvOgrenciler_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvOgrenciler.Rows[e.RowIndex];

                txtOgrenciId.Text = row.Cells["OgrenciID"].Value.ToString();
                txtTc.Text = row.Cells["TcKimlikNo"].Value.ToString();
                txtAd.Text = row.Cells["Ad"].Value.ToString();
                txtSoyad.Text = row.Cells["Soyad"].Value.ToString();

                if (row.Cells["DogumTarihi"].Value != null && row.Cells["DogumTarihi"].Value != DBNull.Value)
                {
                    dtpDogumTarihi.Value = Convert.ToDateTime(row.Cells["DogumTarihi"].Value);
                }

                if (row.Cells["VeliID"].Value != null)
                {
                    cmbVeli.SelectedValue = Convert.ToInt32(row.Cells["VeliID"].Value);
                }
            }
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            EntityOgrenci yeniOgrenci = new EntityOgrenci
            {
                TcKimlikNo = txtTc.Text.Trim(),
                Ad = txtAd.Text.Trim(),
                Soyad = txtSoyad.Text.Trim(),
                DogumTarihi = dtpDogumTarihi.Value.Date,
                VeliID = cmbVeli.SelectedValue != null ? Convert.ToInt32(cmbVeli.SelectedValue) : 0
            };

            string hataMesaji;
            bool basarili = BLLOgrenci.OgrenciEkle(yeniOgrenci, out hataMesaji);

            if (basarili)
            {
                MessageBox.Show("Öğrenci kaydı başarıyla oluşturuldu!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                OgrencileriListele();
                FormuTemizle();
            }
            else
            {
                MessageBox.Show(hataMesaji, "İş Kuralı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtOgrenciId.Text))
            {
                MessageBox.Show("Lütfen tablodan güncellenecek bir öğrenci seçiniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            EntityOgrenci guncelOgrenci = new EntityOgrenci
            {
                OgrenciID = int.Parse(txtOgrenciId.Text),
                TcKimlikNo = txtTc.Text.Trim(),
                Ad = txtAd.Text.Trim(),
                Soyad = txtSoyad.Text.Trim(),
                DogumTarihi = dtpDogumTarihi.Value.Date,
                VeliID = cmbVeli.SelectedValue != null ? Convert.ToInt32(cmbVeli.SelectedValue) : 0
            };

            string hataMesaji;
            bool basarili = BLLOgrenci.OgrenciGuncelle(guncelOgrenci, out hataMesaji);

            if (basarili)
            {
                MessageBox.Show("Öğrenci bilgileri güncellendi!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                OgrencileriListele();
                FormuTemizle();
            }
            else
            {
                MessageBox.Show(hataMesaji, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtOgrenciId.Text))
            {
                MessageBox.Show("Lütfen tablodan silinecek bir öğrenci seçiniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult onay = MessageBox.Show(
                "Bu öğrenciyi silmek istediğinize emin misiniz?\n(Öğrencinin tüm dershane kayıtları ve ödemeleri de silinecektir!)",
                "Silme Onayı",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (onay == DialogResult.Yes)
            {
                int id = int.Parse(txtOgrenciId.Text);

                string hataMesaji;
                bool basarili = BLLOgrenci.OgrenciSil(id, out hataMesaji);

                if (basarili)
                {
                    MessageBox.Show("Öğrenci ve ilgili tüm kayıtları başarıyla silindi!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    OgrencileriListele();
                    FormuTemizle();
                }
                else
                {
                    MessageBox.Show(hataMesaji, "Yetki Hatası", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                }
            }
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            FormuTemizle();
        }

        private void btnCsvDisa_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog pencere = new SaveFileDialog())
            {
                pencere.Filter = "CSV (Excel) Dosyası|*.csv";
                pencere.FileName = "Ogrenciler " + DateTime.Now.ToString("yyyy-MM-dd");
                if (pencere.ShowDialog() != DialogResult.OK) return;

                try
                {
                    int adet = BLLOgrenci.CsvDisaAktar(pencere.FileName);
                    MessageBox.Show(adet + " öğrenci dosyaya aktarıldı.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Dosya kaydedilemedi:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnCsvIce_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog pencere = new OpenFileDialog())
            {
                pencere.Filter = "CSV Dosyası|*.csv";
                if (pencere.ShowDialog() != DialogResult.OK) return;

                try
                {
                    Cursor = Cursors.WaitCursor;
                    List<string> hatalar;
                    int eklenen = BLLOgrenci.CsvIceAktar(pencere.FileName, out hatalar);

                    string mesaj = "Eklenen: " + eklenen + "\nHatalı: " + hatalar.Count;
                    if (hatalar.Count > 0)
                        mesaj += "\n\n" + string.Join("\n", hatalar.GetRange(0, Math.Min(10, hatalar.Count)));
                    if (hatalar.Count > 10)
                        mesaj += "\n... ve " + (hatalar.Count - 10) + " hata daha";

                    MessageBox.Show(mesaj, "CSV İçe Aktarma", MessageBoxButtons.OK, hatalar.Count > 0 ? MessageBoxIcon.Warning : MessageBoxIcon.Information);
                    OgrencileriListele();
                    VelileriYukle();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Dosya okunamadı:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    Cursor = Cursors.Default;
                }
            }
        }

        // Hızlı Veli Ekleme Butonu (+)
        private void btnYeniVeli_Click(object sender, EventArgs e)
        {
            FormVeliEkle frm = new FormVeliEkle();
            if (frm.ShowDialog() == DialogResult.OK)
            {
                VelileriYukle();
                if (frm.EklenenVeliId > 0)
                {
                    cmbVeli.SelectedValue = frm.EklenenVeliId;
                }
            }
        }

        private void FormuTemizle()
        {
            txtOgrenciId.Clear();
            txtTc.Clear();
            txtAd.Clear();
            txtSoyad.Clear();
            dtpDogumTarihi.Value = DateTime.Now;
            if (cmbVeli.Items.Count > 0) cmbVeli.SelectedIndex = 0;
        }
    }
}