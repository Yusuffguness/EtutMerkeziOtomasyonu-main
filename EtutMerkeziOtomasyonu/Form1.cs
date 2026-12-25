using System;
using System.Windows.Forms;
using EtutMerkeziOtomasyonu.BLL;
using EtutMerkeziOtomasyonu.Entity;

namespace EtutMerkeziOtomasyonu
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // Tasarımcının aradığı eksik metot (Hatasız çalışması için):
        private void Form1_Load(object sender, EventArgs e)
        {
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void btnGiris_Click(object sender, EventArgs e)
        {
            string kullaniciAdi = txtKullaniciAdi.Text.Trim();
            string sifre = txtSifre.Text.Trim();

            // 1. Kullanıcıyı BLL üzerinden kontrol ediyoruz
            EntityKullanici girisYapanKullanici = BLLKullanici.GirisKontrol(kullaniciAdi, sifre);

            // 2. Giriş başarılı mı?
            if (girisYapanKullanici != null)
            {
                // Giriş Başarılı! Ana Menüyü açıyoruz ve kullanıcı bilgilerini iletiyoruz
                FormAnaMenu anaMenu = new FormAnaMenu(girisYapanKullanici);
                anaMenu.Show(); // Ana menüyü aç
                this.Hide();    // Giriş formunu gizle
            }
            else
            {
                // Giriş Başarısız!
                MessageBox.Show(
                    "Kullanıcı adı veya şifre hatalı!\nLütfen bilgilerinizi kontrol ediniz.",
                    "Hata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
    }
}