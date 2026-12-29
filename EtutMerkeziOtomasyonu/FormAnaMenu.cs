using System;
using System.Windows.Forms;
using EtutMerkeziOtomasyonu.Entity;

namespace EtutMerkeziOtomasyonu
{
    public partial class FormAnaMenu : Form
    {
        // Sisteme giriş yapan aktif kullanıcıyı tutacağımız değişken
        public EntityKullanici aktifKullanici;

        public FormAnaMenu(EntityKullanici kullanici)
        {
            InitializeComponent();
            aktifKullanici = kullanici;
        }

        private void FormAnaMenu_Load(object sender, EventArgs e)
        {
            // Form açıldığında giriş yapan kişinin adını ve rolünü yazdırıyoruz
            if (aktifKullanici != null)
            {
                lblKullanici.Text = "Kullanıcı: " + aktifKullanici.KullaniciAdi + " (" + aktifKullanici.Rol + ")";
            }

            // Ekranın tam ortasında açılsın
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        // 1. Buton: Öğrenci ve Veli Yönetim Ekranını Açar
        private void btnOgrenci_Click(object sender, EventArgs e)
        {
            FormOgrenci frm = new FormOgrenci(aktifKullanici);
            frm.ShowDialog();
        }

        // 2. Buton: Sınıf ve Öğretmen Ekranı
        private void btnSinif_Click(object sender, EventArgs e)
        {
            FormSinif frm = new FormSinif(aktifKullanici);
            frm.ShowDialog();
        }

        // 3. Buton: Kayıt ve Tahsilat Ekranı
        private void btnOdeme_Click(object sender, EventArgs e)
        {
            FormKayitTahsilat frm = new FormKayitTahsilat(aktifKullanici);
            frm.ShowDialog();
        }

        // 4. Buton: Rapor Ekranı
        private void btnRapor_Click(object sender, EventArgs e)
        {
            FormRapor frm = new FormRapor();
            frm.ShowDialog();
        }

        private void btnCikis_Click(object sender, EventArgs e)
        {
            // Güvenli çıkış yapıp tekrar giriş ekranına dönme
            DialogResult cevap = MessageBox.Show("Sistemden çıkış yapmak istiyor musunuz?", "Çıkış", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (cevap == DialogResult.Yes)
            {
                Application.Exit(); // Programı tamamen kapatır
            }
        }

        private void FormAnaMenu_FormClosed(object sender, FormClosedEventArgs e)
        {
            // Sağ üstteki çarpıdan kapatıldığında programı tamamen durdur
            Application.Exit();
        }
    }
}