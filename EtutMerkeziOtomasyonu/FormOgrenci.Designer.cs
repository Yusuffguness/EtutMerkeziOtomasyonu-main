namespace EtutMerkeziOtomasyonu
{
    partial class FormOgrenci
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
            this.dgvOgrenciler = new System.Windows.Forms.DataGridView();
            this.grpBilgiler = new System.Windows.Forms.GroupBox();
            this.txtOgrenciId = new System.Windows.Forms.TextBox();
            this.lblId = new System.Windows.Forms.Label();
            this.btnTemizle = new System.Windows.Forms.Button();
            this.btnSil = new System.Windows.Forms.Button();
            this.btnGuncelle = new System.Windows.Forms.Button();
            this.btnEkle = new System.Windows.Forms.Button();
            this.cmbVeli = new System.Windows.Forms.ComboBox();
            this.btnYeniVeli = new System.Windows.Forms.Button();
            this.lblVeli = new System.Windows.Forms.Label();
            this.dtpDogumTarihi = new System.Windows.Forms.DateTimePicker();
            this.lblDogum = new System.Windows.Forms.Label();
            this.txtSoyad = new System.Windows.Forms.TextBox();
            this.lblSoyad = new System.Windows.Forms.Label();
            this.txtAd = new System.Windows.Forms.TextBox();
            this.lblAd = new System.Windows.Forms.Label();
            this.txtTc = new System.Windows.Forms.TextBox();
            this.lblTc = new System.Windows.Forms.Label();
            this.lblBaslik = new System.Windows.Forms.Label();
            this.lblAra = new System.Windows.Forms.Label();
            this.txtAra = new System.Windows.Forms.TextBox();
            this.btnCsvDisa = new System.Windows.Forms.Button();
            this.btnCsvIce = new System.Windows.Forms.Button();
            this.components = new System.ComponentModel.Container();
            this.tmrAra = new System.Windows.Forms.Timer(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.dgvOgrenciler)).BeginInit();
            this.grpBilgiler.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvOgrenciler
            // 
            this.dgvOgrenciler.AllowUserToAddRows = false;
            this.dgvOgrenciler.AllowUserToDeleteRows = false;
            this.dgvOgrenciler.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvOgrenciler.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvOgrenciler.Location = new System.Drawing.Point(12, 55);
            this.dgvOgrenciler.MultiSelect = false;
            this.dgvOgrenciler.Name = "dgvOgrenciler";
            this.dgvOgrenciler.ReadOnly = true;
            this.dgvOgrenciler.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvOgrenciler.Size = new System.Drawing.Size(640, 420);
            this.dgvOgrenciler.TabIndex = 0;
            this.dgvOgrenciler.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvOgrenciler_CellClick);
            // 
            // grpBilgiler
            // 
            this.grpBilgiler.Controls.Add(this.btnCsvDisa);
            this.grpBilgiler.Controls.Add(this.btnCsvIce);
            this.grpBilgiler.Controls.Add(this.txtOgrenciId);
            this.grpBilgiler.Controls.Add(this.lblId);
            this.grpBilgiler.Controls.Add(this.btnTemizle);
            this.grpBilgiler.Controls.Add(this.btnSil);
            this.grpBilgiler.Controls.Add(this.btnGuncelle);
            this.grpBilgiler.Controls.Add(this.btnEkle);
            this.grpBilgiler.Controls.Add(this.btnYeniVeli);
            this.grpBilgiler.Controls.Add(this.cmbVeli);
            this.grpBilgiler.Controls.Add(this.lblVeli);
            this.grpBilgiler.Controls.Add(this.dtpDogumTarihi);
            this.grpBilgiler.Controls.Add(this.lblDogum);
            this.grpBilgiler.Controls.Add(this.txtSoyad);
            this.grpBilgiler.Controls.Add(this.lblSoyad);
            this.grpBilgiler.Controls.Add(this.txtAd);
            this.grpBilgiler.Controls.Add(this.lblAd);
            this.grpBilgiler.Controls.Add(this.txtTc);
            this.grpBilgiler.Controls.Add(this.lblTc);
            this.grpBilgiler.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.grpBilgiler.Location = new System.Drawing.Point(665, 55);
            this.grpBilgiler.Name = "grpBilgiler";
            this.grpBilgiler.Size = new System.Drawing.Size(320, 420);
            this.grpBilgiler.TabIndex = 1;
            this.grpBilgiler.TabStop = false;
            this.grpBilgiler.Text = "Öğrenci & Veli Bilgileri";
            // 
            // btnCsvDisa
            // 
            this.btnCsvDisa.BackColor = System.Drawing.Color.Khaki;
            this.btnCsvDisa.Location = new System.Drawing.Point(18, 370);
            this.btnCsvDisa.Name = "btnCsvDisa";
            this.btnCsvDisa.Size = new System.Drawing.Size(135, 35);
            this.btnCsvDisa.TabIndex = 17;
            this.btnCsvDisa.Text = "CSV Dışa Aktar";
            this.btnCsvDisa.UseVisualStyleBackColor = false;
            this.btnCsvDisa.Click += new System.EventHandler(this.btnCsvDisa_Click);
            // 
            // btnCsvIce
            // 
            this.btnCsvIce.BackColor = System.Drawing.Color.Plum;
            this.btnCsvIce.Location = new System.Drawing.Point(165, 370);
            this.btnCsvIce.Name = "btnCsvIce";
            this.btnCsvIce.Size = new System.Drawing.Size(135, 35);
            this.btnCsvIce.TabIndex = 18;
            this.btnCsvIce.Text = "CSV İçe Aktar";
            this.btnCsvIce.UseVisualStyleBackColor = false;
            this.btnCsvIce.Click += new System.EventHandler(this.btnCsvIce_Click);
            // 
            // tmrAra
            // 
            this.tmrAra.Interval = 300;
            this.tmrAra.Tick += new System.EventHandler(this.tmrAra_Tick);
            // 
            // txtOgrenciId
            // 
            this.txtOgrenciId.Enabled = false;
            this.txtOgrenciId.Location = new System.Drawing.Point(115, 30);
            this.txtOgrenciId.Name = "txtOgrenciId";
            this.txtOgrenciId.Size = new System.Drawing.Size(185, 23);
            this.txtOgrenciId.TabIndex = 15;
            // 
            // lblId
            // 
            this.lblId.AutoSize = true;
            this.lblId.Location = new System.Drawing.Point(15, 33);
            this.lblId.Name = "lblId";
            this.lblId.Size = new System.Drawing.Size(66, 15);
            this.lblId.TabIndex = 14;
            this.lblId.Text = "Öğrenci ID:";
            // 
            // btnTemizle
            // 
            this.btnTemizle.BackColor = System.Drawing.Color.LightGray;
            this.btnTemizle.Location = new System.Drawing.Point(165, 320);
            this.btnTemizle.Name = "btnTemizle";
            this.btnTemizle.Size = new System.Drawing.Size(135, 35);
            this.btnTemizle.TabIndex = 13;
            this.btnTemizle.Text = "Formu Temizle";
            this.btnTemizle.UseVisualStyleBackColor = false;
            this.btnTemizle.Click += new System.EventHandler(this.btnTemizle_Click);
            // 
            // btnSil
            // 
            this.btnSil.BackColor = System.Drawing.Color.LightCoral;
            this.btnSil.Location = new System.Drawing.Point(18, 320);
            this.btnSil.Name = "btnSil";
            this.btnSil.Size = new System.Drawing.Size(135, 35);
            this.btnSil.TabIndex = 12;
            this.btnSil.Text = "Öğrenciyi Sil";
            this.btnSil.UseVisualStyleBackColor = false;
            this.btnSil.Click += new System.EventHandler(this.btnSil_Click);
            // 
            // btnGuncelle
            // 
            this.btnGuncelle.BackColor = System.Drawing.Color.LightSkyBlue;
            this.btnGuncelle.Location = new System.Drawing.Point(165, 270);
            this.btnGuncelle.Name = "btnGuncelle";
            this.btnGuncelle.Size = new System.Drawing.Size(135, 35);
            this.btnGuncelle.TabIndex = 11;
            this.btnGuncelle.Text = "Güncelle";
            this.btnGuncelle.UseVisualStyleBackColor = false;
            this.btnGuncelle.Click += new System.EventHandler(this.btnGuncelle_Click);
            // 
            // btnEkle
            // 
            this.btnEkle.BackColor = System.Drawing.Color.LightGreen;
            this.btnEkle.Location = new System.Drawing.Point(18, 270);
            this.btnEkle.Name = "btnEkle";
            this.btnEkle.Size = new System.Drawing.Size(135, 35);
            this.btnEkle.TabIndex = 10;
            this.btnEkle.Text = "Yeni Kayıt Ekle";
            this.btnEkle.UseVisualStyleBackColor = false;
            this.btnEkle.Click += new System.EventHandler(this.btnEkle_Click);
            // 
            // cmbVeli
            // 
            this.cmbVeli.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbVeli.FormattingEnabled = true;
            this.cmbVeli.Location = new System.Drawing.Point(115, 205);
            this.cmbVeli.Name = "cmbVeli";
            this.cmbVeli.Size = new System.Drawing.Size(145, 23);
            this.cmbVeli.TabIndex = 9;
            // 
            // btnYeniVeli
            // 
            this.btnYeniVeli.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnYeniVeli.Location = new System.Drawing.Point(265, 204);
            this.btnYeniVeli.Name = "btnYeniVeli";
            this.btnYeniVeli.Size = new System.Drawing.Size(35, 25);
            this.btnYeniVeli.TabIndex = 16;
            this.btnYeniVeli.Text = "+";
            this.btnYeniVeli.UseVisualStyleBackColor = true;
            this.btnYeniVeli.Click += new System.EventHandler(this.btnYeniVeli_Click);
            // 
            // lblVeli
            // 
            this.lblVeli.AutoSize = true;
            this.lblVeli.Location = new System.Drawing.Point(15, 208);
            this.lblVeli.Name = "lblVeli";
            this.lblVeli.Size = new System.Drawing.Size(68, 15);
            this.lblVeli.TabIndex = 8;
            this.lblVeli.Text = "Velisi (Seç):";
            // 
            // dtpDogumTarihi
            // 
            this.dtpDogumTarihi.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDogumTarihi.Location = new System.Drawing.Point(115, 165);
            this.dtpDogumTarihi.Name = "dtpDogumTarihi";
            this.dtpDogumTarihi.Size = new System.Drawing.Size(185, 23);
            this.dtpDogumTarihi.TabIndex = 7;
            // 
            // lblDogum
            // 
            this.lblDogum.AutoSize = true;
            this.lblDogum.Location = new System.Drawing.Point(15, 171);
            this.lblDogum.Name = "lblDogum";
            this.lblDogum.Size = new System.Drawing.Size(81, 15);
            this.lblDogum.TabIndex = 6;
            this.lblDogum.Text = "Doğum Tarihi:";
            // 
            // txtSoyad
            // 
            this.txtSoyad.Location = new System.Drawing.Point(115, 125);
            this.txtSoyad.Name = "txtSoyad";
            this.txtSoyad.Size = new System.Drawing.Size(185, 23);
            this.txtSoyad.TabIndex = 5;
            // 
            // lblSoyad
            // 
            this.lblSoyad.AutoSize = true;
            this.lblSoyad.Location = new System.Drawing.Point(15, 128);
            this.lblSoyad.Name = "lblSoyad";
            this.lblSoyad.Size = new System.Drawing.Size(42, 15);
            this.lblSoyad.TabIndex = 4;
            this.lblSoyad.Text = "Soyadı:";
            // 
            // txtAd
            // 
            this.txtAd.Location = new System.Drawing.Point(115, 85);
            this.txtAd.Name = "txtAd";
            this.txtAd.Size = new System.Drawing.Size(185, 23);
            this.txtAd.TabIndex = 3;
            // 
            // lblAd
            // 
            this.lblAd.AutoSize = true;
            this.lblAd.Location = new System.Drawing.Point(15, 88);
            this.lblAd.Name = "lblAd";
            this.lblAd.Size = new System.Drawing.Size(28, 15);
            this.lblAd.TabIndex = 2;
            this.lblAd.Text = "Adı:";
            // 
            // txtTc
            // 
            this.txtTc.Location = new System.Drawing.Point(115, 55);
            this.txtTc.MaxLength = 11;
            this.txtTc.Name = "txtTc";
            this.txtTc.Size = new System.Drawing.Size(185, 23);
            this.txtTc.TabIndex = 1;
            // 
            // lblTc
            // 
            this.lblTc.AutoSize = true;
            this.lblTc.Location = new System.Drawing.Point(15, 58);
            this.lblTc.Name = "lblTc";
            this.lblTc.Size = new System.Drawing.Size(78, 15);
            this.lblTc.TabIndex = 0;
            this.lblTc.Text = "TC Kimlik No:";
            // 
            // lblBaslik
            // 
            this.lblBaslik.AutoSize = true;
            this.lblBaslik.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblBaslik.Location = new System.Drawing.Point(12, 15);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new System.Drawing.Size(278, 25);
            this.lblBaslik.TabIndex = 2;
            this.lblBaslik.Text = "ÖĞRENCİ VE VELİ YÖNETİMİ";
            // 
            // lblAra
            // 
            this.lblAra.AutoSize = true;
            this.lblAra.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblAra.Location = new System.Drawing.Point(360, 23);
            this.lblAra.Name = "lblAra";
            this.lblAra.Size = new System.Drawing.Size(80, 15);
            this.lblAra.TabIndex = 3;
            this.lblAra.Text = "Ad/Soyad/TC Ara:";
            // 
            // txtAra
            // 
            this.txtAra.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtAra.Location = new System.Drawing.Point(467, 20);
            this.txtAra.MaxLength = 50;
            this.txtAra.Name = "txtAra";
            this.txtAra.Size = new System.Drawing.Size(185, 23);
            this.txtAra.TabIndex = 4;
            this.txtAra.TextChanged += new System.EventHandler(this.txtAra_TextChanged);
            // 
            // FormOgrenci
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1004, 491);
            this.Controls.Add(this.txtAra);
            this.Controls.Add(this.lblAra);
            this.Controls.Add(this.lblBaslik);
            this.Controls.Add(this.grpBilgiler);
            this.Controls.Add(this.dgvOgrenciler);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FormOgrenci";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Öğrenci ve Veli Yönetim Modülü";
            this.Load += new System.EventHandler(this.FormOgrenci_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvOgrenciler)).EndInit();
            this.grpBilgiler.ResumeLayout(false);
            this.grpBilgiler.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvOgrenciler;
        private System.Windows.Forms.GroupBox grpBilgiler;
        private System.Windows.Forms.Label lblTc;
        private System.Windows.Forms.TextBox txtTc;
        private System.Windows.Forms.Label lblAd;
        private System.Windows.Forms.TextBox txtAd;
        private System.Windows.Forms.Label lblSoyad;
        private System.Windows.Forms.TextBox txtSoyad;
        private System.Windows.Forms.Label lblDogum;
        private System.Windows.Forms.DateTimePicker dtpDogumTarihi;
        private System.Windows.Forms.Label lblVeli;
        private System.Windows.Forms.ComboBox cmbVeli;
        private System.Windows.Forms.Button btnYeniVeli;
        private System.Windows.Forms.Button btnEkle;
        private System.Windows.Forms.Button btnGuncelle;
        private System.Windows.Forms.Button btnSil;
        private System.Windows.Forms.Button btnTemizle;
        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Label lblAra;
        private System.Windows.Forms.TextBox txtAra;
        private System.Windows.Forms.Timer tmrAra;
        private System.Windows.Forms.Button btnCsvDisa;
        private System.Windows.Forms.Button btnCsvIce;
        private System.Windows.Forms.TextBox txtOgrenciId;
        private System.Windows.Forms.Label lblId;
    }
}