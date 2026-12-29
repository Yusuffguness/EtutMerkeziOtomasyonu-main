namespace EtutMerkeziOtomasyonu
{
    partial class FormKullaniciYonetim
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.lblBaslik = new System.Windows.Forms.Label();
            this.grpKullanicilar = new System.Windows.Forms.GroupBox();
            this.dgvKullanicilar = new System.Windows.Forms.DataGridView();
            this.lblKullaniciAdi = new System.Windows.Forms.Label();
            this.txtKullaniciAdi = new System.Windows.Forms.TextBox();
            this.lblSifre = new System.Windows.Forms.Label();
            this.txtSifre = new System.Windows.Forms.TextBox();
            this.lblRol = new System.Windows.Forms.Label();
            this.cmbRol = new System.Windows.Forms.ComboBox();
            this.btnKullaniciEkle = new System.Windows.Forms.Button();
            this.grpYetkiler = new System.Windows.Forms.GroupBox();
            this.dgvYetkiler = new System.Windows.Forms.DataGridView();
            this.btnYetkiKaydet = new System.Windows.Forms.Button();
            this.grpYedek = new System.Windows.Forms.GroupBox();
            this.btnYedekle = new System.Windows.Forms.Button();
            this.btnYedektenDon = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvKullanicilar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvYetkiler)).BeginInit();
            this.grpKullanicilar.SuspendLayout();
            this.grpYetkiler.SuspendLayout();
            this.grpYedek.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblBaslik
            // 
            this.lblBaslik.AutoSize = true;
            this.lblBaslik.Location = new System.Drawing.Point(12, 15);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.TabIndex = 0;
            this.lblBaslik.Text = "KULLANICI YÖNETİMİ VE YEDEKLEME";
            this.lblBaslik.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            // 
            // grpKullanicilar
            // 
            this.grpKullanicilar.Controls.Add(this.dgvKullanicilar);
            this.grpKullanicilar.Controls.Add(this.lblKullaniciAdi);
            this.grpKullanicilar.Controls.Add(this.txtKullaniciAdi);
            this.grpKullanicilar.Controls.Add(this.lblSifre);
            this.grpKullanicilar.Controls.Add(this.txtSifre);
            this.grpKullanicilar.Controls.Add(this.lblRol);
            this.grpKullanicilar.Controls.Add(this.cmbRol);
            this.grpKullanicilar.Controls.Add(this.btnKullaniciEkle);
            this.grpKullanicilar.Location = new System.Drawing.Point(12, 55);
            this.grpKullanicilar.Name = "grpKullanicilar";
            this.grpKullanicilar.Size = new System.Drawing.Size(330, 370);
            this.grpKullanicilar.TabIndex = 1;
            this.grpKullanicilar.Text = "Kullanıcılar";
            // 
            // dgvKullanicilar
            // 
            this.dgvKullanicilar.AllowUserToAddRows = false;
            this.dgvKullanicilar.AllowUserToDeleteRows = false;
            this.dgvKullanicilar.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvKullanicilar.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvKullanicilar.MultiSelect = false;
            this.dgvKullanicilar.RowHeadersVisible = false;
            this.dgvKullanicilar.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvKullanicilar.Location = new System.Drawing.Point(15, 25);
            this.dgvKullanicilar.Name = "dgvKullanicilar";
            this.dgvKullanicilar.Size = new System.Drawing.Size(300, 165);
            this.dgvKullanicilar.TabIndex = 2;
            this.dgvKullanicilar.ReadOnly = true;
            this.dgvKullanicilar.SelectionChanged += new System.EventHandler(this.dgvKullanicilar_SelectionChanged);
            // 
            // lblKullaniciAdi
            // 
            this.lblKullaniciAdi.AutoSize = true;
            this.lblKullaniciAdi.Location = new System.Drawing.Point(15, 208);
            this.lblKullaniciAdi.Name = "lblKullaniciAdi";
            this.lblKullaniciAdi.TabIndex = 3;
            this.lblKullaniciAdi.Text = "Kullanıcı Adı:";
            // 
            // txtKullaniciAdi
            // 
            this.txtKullaniciAdi.Location = new System.Drawing.Point(115, 205);
            this.txtKullaniciAdi.Name = "txtKullaniciAdi";
            this.txtKullaniciAdi.Size = new System.Drawing.Size(200, 23);
            this.txtKullaniciAdi.TabIndex = 4;
            this.txtKullaniciAdi.MaxLength = 50;
            // 
            // lblSifre
            // 
            this.lblSifre.AutoSize = true;
            this.lblSifre.Location = new System.Drawing.Point(15, 243);
            this.lblSifre.Name = "lblSifre";
            this.lblSifre.TabIndex = 5;
            this.lblSifre.Text = "Şifre:";
            // 
            // txtSifre
            // 
            this.txtSifre.Location = new System.Drawing.Point(115, 240);
            this.txtSifre.Name = "txtSifre";
            this.txtSifre.Size = new System.Drawing.Size(200, 23);
            this.txtSifre.TabIndex = 6;
            this.txtSifre.MaxLength = 50;
            this.txtSifre.PasswordChar = '*';
            // 
            // lblRol
            // 
            this.lblRol.AutoSize = true;
            this.lblRol.Location = new System.Drawing.Point(15, 278);
            this.lblRol.Name = "lblRol";
            this.lblRol.TabIndex = 7;
            this.lblRol.Text = "Rol:";
            // 
            // cmbRol
            // 
            this.cmbRol.Location = new System.Drawing.Point(115, 275);
            this.cmbRol.Name = "cmbRol";
            this.cmbRol.Size = new System.Drawing.Size(200, 23);
            this.cmbRol.TabIndex = 8;
            this.cmbRol.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRol.Items.AddRange(new object[] { "Sekreter", "Yonetici" });
            // 
            // btnKullaniciEkle
            // 
            this.btnKullaniciEkle.Location = new System.Drawing.Point(115, 315);
            this.btnKullaniciEkle.Name = "btnKullaniciEkle";
            this.btnKullaniciEkle.Size = new System.Drawing.Size(200, 35);
            this.btnKullaniciEkle.TabIndex = 9;
            this.btnKullaniciEkle.Text = "Yeni Kullanıcı Ekle";
            this.btnKullaniciEkle.BackColor = System.Drawing.Color.LightGreen;
            this.btnKullaniciEkle.UseVisualStyleBackColor = false;
            this.btnKullaniciEkle.Click += new System.EventHandler(this.btnKullaniciEkle_Click);
            // 
            // grpYetkiler
            // 
            this.grpYetkiler.Controls.Add(this.dgvYetkiler);
            this.grpYetkiler.Controls.Add(this.btnYetkiKaydet);
            this.grpYetkiler.Location = new System.Drawing.Point(355, 55);
            this.grpYetkiler.Name = "grpYetkiler";
            this.grpYetkiler.Size = new System.Drawing.Size(517, 370);
            this.grpYetkiler.TabIndex = 10;
            this.grpYetkiler.Text = "Tablo Yetkileri";
            // 
            // dgvYetkiler
            // 
            this.dgvYetkiler.AllowUserToAddRows = false;
            this.dgvYetkiler.AllowUserToDeleteRows = false;
            this.dgvYetkiler.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvYetkiler.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvYetkiler.MultiSelect = false;
            this.dgvYetkiler.RowHeadersVisible = false;
            this.dgvYetkiler.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvYetkiler.Location = new System.Drawing.Point(15, 25);
            this.dgvYetkiler.Name = "dgvYetkiler";
            this.dgvYetkiler.Size = new System.Drawing.Size(487, 275);
            this.dgvYetkiler.TabIndex = 11;
            // 
            // btnYetkiKaydet
            // 
            this.btnYetkiKaydet.Location = new System.Drawing.Point(302, 315);
            this.btnYetkiKaydet.Name = "btnYetkiKaydet";
            this.btnYetkiKaydet.Size = new System.Drawing.Size(200, 35);
            this.btnYetkiKaydet.TabIndex = 12;
            this.btnYetkiKaydet.Text = "Yetkileri Kaydet";
            this.btnYetkiKaydet.BackColor = System.Drawing.Color.LightSkyBlue;
            this.btnYetkiKaydet.UseVisualStyleBackColor = false;
            this.btnYetkiKaydet.Click += new System.EventHandler(this.btnYetkiKaydet_Click);
            // 
            // grpYedek
            // 
            this.grpYedek.Controls.Add(this.btnYedekle);
            this.grpYedek.Controls.Add(this.btnYedektenDon);
            this.grpYedek.Location = new System.Drawing.Point(12, 435);
            this.grpYedek.Name = "grpYedek";
            this.grpYedek.Size = new System.Drawing.Size(860, 73);
            this.grpYedek.TabIndex = 13;
            this.grpYedek.Text = "Veritabanı Yedekleme";
            // 
            // btnYedekle
            // 
            this.btnYedekle.Location = new System.Drawing.Point(15, 25);
            this.btnYedekle.Name = "btnYedekle";
            this.btnYedekle.Size = new System.Drawing.Size(200, 35);
            this.btnYedekle.TabIndex = 14;
            this.btnYedekle.Text = "Yedekle (.bak)";
            this.btnYedekle.BackColor = System.Drawing.Color.Khaki;
            this.btnYedekle.UseVisualStyleBackColor = false;
            this.btnYedekle.Click += new System.EventHandler(this.btnYedekle_Click);
            // 
            // btnYedektenDon
            // 
            this.btnYedektenDon.Location = new System.Drawing.Point(227, 25);
            this.btnYedektenDon.Name = "btnYedektenDon";
            this.btnYedektenDon.Size = new System.Drawing.Size(200, 35);
            this.btnYedektenDon.TabIndex = 15;
            this.btnYedektenDon.Text = "Yedekten Dön (.bak)";
            this.btnYedektenDon.BackColor = System.Drawing.Color.LightCoral;
            this.btnYedektenDon.UseVisualStyleBackColor = false;
            this.btnYedektenDon.Click += new System.EventHandler(this.btnYedektenDon_Click);
            // 
            // FormKullaniciYonetim
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(884, 520);
            this.Controls.Add(this.lblBaslik);
            this.Controls.Add(this.grpKullanicilar);
            this.Controls.Add(this.grpYetkiler);
            this.Controls.Add(this.grpYedek);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FormKullaniciYonetim";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Kullanıcı Yönetimi ve Yedekleme";
            this.Load += new System.EventHandler(this.FormKullaniciYonetim_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvKullanicilar)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvYetkiler)).EndInit();
            this.grpKullanicilar.ResumeLayout(false);
            this.grpKullanicilar.PerformLayout();
            this.grpYetkiler.ResumeLayout(false);
            this.grpYetkiler.PerformLayout();
            this.grpYedek.ResumeLayout(false);
            this.grpYedek.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.GroupBox grpKullanicilar;
        private System.Windows.Forms.DataGridView dgvKullanicilar;
        private System.Windows.Forms.Label lblKullaniciAdi;
        private System.Windows.Forms.TextBox txtKullaniciAdi;
        private System.Windows.Forms.Label lblSifre;
        private System.Windows.Forms.TextBox txtSifre;
        private System.Windows.Forms.Label lblRol;
        private System.Windows.Forms.ComboBox cmbRol;
        private System.Windows.Forms.Button btnKullaniciEkle;
        private System.Windows.Forms.GroupBox grpYetkiler;
        private System.Windows.Forms.DataGridView dgvYetkiler;
        private System.Windows.Forms.Button btnYetkiKaydet;
        private System.Windows.Forms.GroupBox grpYedek;
        private System.Windows.Forms.Button btnYedekle;
        private System.Windows.Forms.Button btnYedektenDon;
    }
}
