using System;
using System.Collections.Generic;
using System.Windows.Forms;
using EtutMerkeziOtomasyonu.BLL;
using EtutMerkeziOtomasyonu.Entity;

namespace EtutMerkeziOtomasyonu
{
    public partial class FormOgrenci : Form
    {
        public EntityKullanici aktifKullanici;
        private List<EntityOgrenci> ogrenciler = new List<EntityOgrenci>();

        public FormOgrenci()
        {
            InitializeComponent();
        }

        public FormOgrenci(EntityKullanici kullanici) : this()
        {
            aktifKullanici = kullanici;
        }

        private void FormOgrenci_Load(object sender, EventArgs e)
        {
            OgrencileriYukle();
            VelileriYukle();
        }

        private void OgrencileriYukle()
        {
            ogrenciler = BLLOgrenci.OgrenciListesi();
            OgrencileriListele();
        }

        private void OgrencileriListele()
        {
            string aranan = txtAra.Text.Trim();
            dgvOgrenciler.DataSource = null;
            dgvOgrenciler.DataSource = ogrenciler.FindAll(o => o.AdSoyad.IndexOf(aranan, StringComparison.CurrentCultureIgnoreCase) >= 0);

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

        private void txtAra_TextChanged(object sender, EventArgs e)
        {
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
                OgrencileriYukle();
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
                OgrencileriYukle();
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
                string rol = aktifKullanici != null ? aktifKullanici.Rol : "Sekreter";

                string hataMesaji;
                bool basarili = BLLOgrenci.OgrenciSil(id, rol, out hataMesaji);

                if (basarili)
                {
                    MessageBox.Show("Öğrenci ve ilgili tüm kayıtları başarıyla silindi!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    OgrencileriYukle();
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