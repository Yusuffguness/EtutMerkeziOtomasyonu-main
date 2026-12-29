using System;
using System.Collections.Generic;
using System.Windows.Forms;
using EtutMerkeziOtomasyonu.BLL;
using EtutMerkeziOtomasyonu.Entity;

namespace EtutMerkeziOtomasyonu
{
    // Yalnızca yöneticinin açabildiği kullanıcı, yetki ve yedekleme ekranı
    public partial class FormKullaniciYonetim : Form
    {
        public FormKullaniciYonetim()
        {
            InitializeComponent();
        }

        private void FormKullaniciYonetim_Load(object sender, EventArgs e)
        {
            cmbRol.SelectedItem = "Sekreter";
            KullanicilariListele();
        }

        private void KullanicilariListele()
        {
            dgvKullanicilar.DataSource = BLLKullanici.KullaniciListesi();
            dgvKullanicilar.Columns["KullaniciID"].Visible = false;
            dgvKullanicilar.Columns["Sifre"].Visible = false;
            dgvKullanicilar.Columns["KullaniciAdi"].HeaderText = "Kullanıcı Adı";
        }

        // 1. Seçilen Kullanıcının Yetkilerini Gösterme
        private void dgvKullanicilar_SelectionChanged(object sender, EventArgs e)
        {
            // CurrentRow bu olayda henüz eski satırı gösterebildiği için SelectedRows kullanılır
            if (dgvKullanicilar.SelectedRows.Count == 0) return;

            EntityKullanici secilen = (EntityKullanici)dgvKullanicilar.SelectedRows[0].DataBoundItem;
            dgvYetkiler.DataSource = BLLYetki.YetkiListesi(secilen.KullaniciID);
            dgvYetkiler.Columns["KullaniciID"].Visible = false;
            dgvYetkiler.Columns["TabloAdi"].HeaderText = "Tablo";
            dgvYetkiler.Columns["TabloAdi"].ReadOnly = true;
            dgvYetkiler.Columns["Guncelleme"].HeaderText = "Güncelleme";

            // Yönetici rolü her zaman tam yetkilidir, kısıtlanamaz
            bool yonetici = secilen.Rol == "Yonetici";
            dgvYetkiler.Enabled = !yonetici;
            btnYetkiKaydet.Enabled = !yonetici;
            grpYetkiler.Text = "Tablo Yetkileri: " + secilen.KullaniciAdi + (yonetici ? " (Yönetici, tam yetkili)" : "");
        }

        // 2. Yetkileri Kaydetme
        private void btnYetkiKaydet_Click(object sender, EventArgs e)
        {
            dgvYetkiler.EndEdit();
            string hata = BLLYetki.YetkileriKaydet((List<EntityYetki>)dgvYetkiler.DataSource);
            SonucGoster(hata, "Yetkiler kaydedildi! Kullanıcının bir sonraki girişinde geçerli olur.");
        }

        // 3. Yeni Kullanıcı Ekleme
        private void btnKullaniciEkle_Click(object sender, EventArgs e)
        {
            EntityKullanici yeni = new EntityKullanici
            {
                KullaniciAdi = txtKullaniciAdi.Text.Trim(),
                Sifre = txtSifre.Text.Trim(),
                Rol = cmbRol.Text
            };

            string hata = BLLKullanici.KullaniciEkle(yeni);
            SonucGoster(hata, "Kullanıcı eklendi! Tablo yetkilerini sağdaki listeden düzenleyebilirsiniz.");
            if (hata != "") return;

            txtKullaniciAdi.Clear();
            txtSifre.Clear();
            KullanicilariListele();
            foreach (DataGridViewRow satir in dgvKullanicilar.Rows)
            {
                if (((EntityKullanici)satir.DataBoundItem).KullaniciID == yeni.KullaniciID)
                    dgvKullanicilar.CurrentCell = satir.Cells["KullaniciAdi"];
            }
        }

        // 4. Veritabanı Yedeği Alma
        private void btnYedekle_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog pencere = new SaveFileDialog())
            {
                pencere.Filter = "SQL Server Yedeği|*.bak";
                pencere.FileName = "EtutMerkezi_" + DateTime.Now.ToString("yyyyMMdd_HHmm") + ".bak";
                if (pencere.ShowDialog() != DialogResult.OK) return;

                Cursor = Cursors.WaitCursor;
                string hata = BLLYedek.Yedekle(pencere.FileName);
                Cursor = Cursors.Default;
                SonucGoster(hata, "Veritabanı yedeği alındı:\n" + pencere.FileName);
            }
        }

        // 5. Yedekten Geri Dönme
        private void btnYedektenDon_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog pencere = new OpenFileDialog())
            {
                pencere.Filter = "SQL Server Yedeği|*.bak";
                if (pencere.ShowDialog() != DialogResult.OK) return;

                DialogResult onay = MessageBox.Show(
                    "Veritabanı seçilen yedeğe döndürülecek ve yedekten sonra yapılan TÜM değişiklikler silinecek.\nDevam etmek istiyor musunuz?",
                    "Yedekten Dön", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);
                if (onay != DialogResult.Yes) return;

                Cursor = Cursors.WaitCursor;
                string hata = BLLYedek.YedektenDon(pencere.FileName);
                Cursor = Cursors.Default;
                SonucGoster(hata, "Veritabanı yedekten geri yüklendi. Program yeniden başlatılacak.");
                if (hata == "") Application.Restart();
            }
        }

        private void SonucGoster(string hata, string basari)
        {
            if (string.IsNullOrEmpty(hata))
                MessageBox.Show(basari, "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            else
                MessageBox.Show(hata, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
