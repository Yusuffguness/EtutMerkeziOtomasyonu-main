namespace EtutMerkeziOtomasyonu
{
    partial class FormSinif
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
            this.dgvSiniflar = new System.Windows.Forms.DataGridView();
            this.grpBilgiler = new System.Windows.Forms.GroupBox();
            this.txtSinifId = new System.Windows.Forms.TextBox();
            this.lblId = new System.Windows.Forms.Label();
            this.btnTemizle = new System.Windows.Forms.Button();
            this.btnSil = new System.Windows.Forms.Button();
            this.btnGuncelle = new System.Windows.Forms.Button();
            this.btnEkle = new System.Windows.Forms.Button();
            this.cmbOgretmen = new System.Windows.Forms.ComboBox();
            this.btnYeniOgretmen = new System.Windows.Forms.Button();
            this.lblOgretmen = new System.Windows.Forms.Label();
            this.numKapasite = new System.Windows.Forms.NumericUpDown();
            this.lblKapasite = new System.Windows.Forms.Label();
            this.txtSinifAdi = new System.Windows.Forms.TextBox();
            this.lblSinifAdi = new System.Windows.Forms.Label();
            this.lblBaslik = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSiniflar)).BeginInit();
            this.grpBilgiler.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numKapasite)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvSiniflar
            // 
            this.dgvSiniflar.AllowUserToAddRows = false;
            this.dgvSiniflar.AllowUserToDeleteRows = false;
            this.dgvSiniflar.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSiniflar.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSiniflar.Location = new System.Drawing.Point(12, 55);
            this.dgvSiniflar.MultiSelect = false;
            this.dgvSiniflar.Name = "dgvSiniflar";
            this.dgvSiniflar.ReadOnly = true;
            this.dgvSiniflar.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvSiniflar.Size = new System.Drawing.Size(620, 395);
            this.dgvSiniflar.TabIndex = 0;
            this.dgvSiniflar.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvSiniflar_CellClick);
            // 
            // grpBilgiler
            // 
            this.grpBilgiler.Controls.Add(this.txtSinifId);
            this.grpBilgiler.Controls.Add(this.lblId);
            this.grpBilgiler.Controls.Add(this.btnTemizle);
            this.grpBilgiler.Controls.Add(this.btnSil);
            this.grpBilgiler.Controls.Add(this.btnGuncelle);
            this.grpBilgiler.Controls.Add(this.btnEkle);
            this.grpBilgiler.Controls.Add(this.btnYeniOgretmen);
            this.grpBilgiler.Controls.Add(this.cmbOgretmen);
            this.grpBilgiler.Controls.Add(this.lblOgretmen);
            this.grpBilgiler.Controls.Add(this.numKapasite);
            this.grpBilgiler.Controls.Add(this.lblKapasite);
            this.grpBilgiler.Controls.Add(this.txtSinifAdi);
            this.grpBilgiler.Controls.Add(this.lblSinifAdi);
            this.grpBilgiler.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.grpBilgiler.Location = new System.Drawing.Point(645, 55);
            this.grpBilgiler.Name = "grpBilgiler";
            this.grpBilgiler.Size = new System.Drawing.Size(340, 395);
            this.grpBilgiler.TabIndex = 1;
            this.grpBilgiler.TabStop = false;
            this.grpBilgiler.Text = "Sınıf & Öğretmen Bilgileri";
            // 
            // txtSinifId
            // 
            this.txtSinifId.Enabled = false;
            this.txtSinifId.Location = new System.Drawing.Point(125, 30);
            this.txtSinifId.Name = "txtSinifId";
            this.txtSinifId.Size = new System.Drawing.Size(195, 23);
            this.txtSinifId.TabIndex = 12;
            // 
            // lblId
            // 
            this.lblId.AutoSize = true;
            this.lblId.Location = new System.Drawing.Point(15, 33);
            this.lblId.Name = "lblId";
            this.lblId.Size = new System.Drawing.Size(47, 15);
            this.lblId.TabIndex = 11;
            this.lblId.Text = "Sınıf ID:";
            // 
            // txtSinifAdi
            // 
            this.txtSinifAdi.Location = new System.Drawing.Point(125, 70);
            this.txtSinifAdi.Name = "txtSinifAdi";
            this.txtSinifAdi.Size = new System.Drawing.Size(195, 23);
            this.txtSinifAdi.TabIndex = 1;
            // 
            // lblSinifAdi
            // 
            this.lblSinifAdi.AutoSize = true;
            this.lblSinifAdi.Location = new System.Drawing.Point(15, 73);
            this.lblSinifAdi.Name = "lblSinifAdi";
            this.lblSinifAdi.Size = new System.Drawing.Size(54, 15);
            this.lblSinifAdi.TabIndex = 0;
            this.lblSinifAdi.Text = "Sınıf Adı:";
            // 
            // lblKapasite
            // 
            this.lblKapasite.AutoSize = true;
            this.lblKapasite.Location = new System.Drawing.Point(15, 113);
            this.lblKapasite.Name = "lblKapasite";
            this.lblKapasite.Size = new System.Drawing.Size(55, 15);
            this.lblKapasite.TabIndex = 2;
            this.lblKapasite.Text = "Kapasite:";
            // 
            // numKapasite
            // 
            this.numKapasite.Location = new System.Drawing.Point(125, 110);
            this.numKapasite.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numKapasite.Name = "numKapasite";
            this.numKapasite.Size = new System.Drawing.Size(195, 23);
            this.numKapasite.TabIndex = 3;
            this.numKapasite.Value = new decimal(new int[] {
            20,
            0,
            0,
            0});
            // 
            // lblOgretmen
            // 
            this.lblOgretmen.AutoSize = true;
            this.lblOgretmen.Location = new System.Drawing.Point(15, 153);
            this.lblOgretmen.Name = "lblOgretmen";
            this.lblOgretmen.Size = new System.Drawing.Size(107, 15);
            this.lblOgretmen.TabIndex = 4;
            this.lblOgretmen.Text = "Rehber Öğretmen:";
            // 
            // cmbOgretmen
            // 
            this.cmbOgretmen.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbOgretmen.FormattingEnabled = true;
            this.cmbOgretmen.Location = new System.Drawing.Point(125, 150);
            this.cmbOgretmen.Name = "cmbOgretmen";
            this.cmbOgretmen.Size = new System.Drawing.Size(155, 23);
            this.cmbOgretmen.TabIndex = 5;
            // 
            // btnYeniOgretmen
            // 
            this.btnYeniOgretmen.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnYeniOgretmen.Location = new System.Drawing.Point(286, 149);
            this.btnYeniOgretmen.Name = "btnYeniOgretmen";
            this.btnYeniOgretmen.Size = new System.Drawing.Size(34, 25);
            this.btnYeniOgretmen.TabIndex = 6;
            this.btnYeniOgretmen.Text = "+";
            this.btnYeniOgretmen.UseVisualStyleBackColor = true;
            this.btnYeniOgretmen.Click += new System.EventHandler(this.btnYeniOgretmen_Click);
            // 
            // btnEkle
            // 
            this.btnEkle.BackColor = System.Drawing.Color.LightGreen;
            this.btnEkle.Location = new System.Drawing.Point(18, 220);
            this.btnEkle.Name = "btnEkle";
            this.btnEkle.Size = new System.Drawing.Size(140, 35);
            this.btnEkle.TabIndex = 7;
            this.btnEkle.Text = "Yeni Sınıf Ekle";
            this.btnEkle.UseVisualStyleBackColor = false;
            this.btnEkle.Click += new System.EventHandler(this.btnEkle_Click);
            // 
            // btnGuncelle
            // 
            this.btnGuncelle.BackColor = System.Drawing.Color.LightSkyBlue;
            this.btnGuncelle.Location = new System.Drawing.Point(180, 220);
            this.btnGuncelle.Name = "btnGuncelle";
            this.btnGuncelle.Size = new System.Drawing.Size(140, 35);
            this.btnGuncelle.TabIndex = 8;
            this.btnGuncelle.Text = "Güncelle";
            this.btnGuncelle.UseVisualStyleBackColor = false;
            this.btnGuncelle.Click += new System.EventHandler(this.btnGuncelle_Click);
            // 
            // btnSil
            // 
            this.btnSil.BackColor = System.Drawing.Color.LightCoral;
            this.btnSil.Location = new System.Drawing.Point(18, 275);
            this.btnSil.Name = "btnSil";
            this.btnSil.Size = new System.Drawing.Size(140, 35);
            this.btnSil.TabIndex = 9;
            this.btnSil.Text = "Sınıfı Sil";
            this.btnSil.UseVisualStyleBackColor = false;
            this.btnSil.Click += new System.EventHandler(this.btnSil_Click);
            // 
            // btnTemizle
            // 
            this.btnTemizle.BackColor = System.Drawing.Color.LightGray;
            this.btnTemizle.Location = new System.Drawing.Point(180, 275);
            this.btnTemizle.Name = "btnTemizle";
            this.btnTemizle.Size = new System.Drawing.Size(140, 35);
            this.btnTemizle.TabIndex = 10;
            this.btnTemizle.Text = "Formu Temizle";
            this.btnTemizle.UseVisualStyleBackColor = false;
            this.btnTemizle.Click += new System.EventHandler(this.btnTemizle_Click);
            // 
            // lblBaslik
            // 
            this.lblBaslik.AutoSize = true;
            this.lblBaslik.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblBaslik.Location = new System.Drawing.Point(12, 15);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new System.Drawing.Size(325, 25);
            this.lblBaslik.TabIndex = 2;
            this.lblBaslik.Text = "SINIF VE ÖĞRETMEN YÖNETİMİ";
            // 
            // FormSinif
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(1004, 465);
            this.Controls.Add(this.lblBaslik);
            this.Controls.Add(this.grpBilgiler);
            this.Controls.Add(this.dgvSiniflar);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FormSinif";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Sınıf ve Öğretmen Yönetim Modülü";
            this.Load += new System.EventHandler(this.FormSinif_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvSiniflar)).EndInit();
            this.grpBilgiler.ResumeLayout(false);
            this.grpBilgiler.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numKapasite)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvSiniflar;
        private System.Windows.Forms.GroupBox grpBilgiler;
        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.TextBox txtSinifAdi;
        private System.Windows.Forms.Label lblSinifAdi;
        private System.Windows.Forms.NumericUpDown numKapasite;
        private System.Windows.Forms.Label lblKapasite;
        private System.Windows.Forms.Button btnYeniOgretmen;
        private System.Windows.Forms.ComboBox cmbOgretmen;
        private System.Windows.Forms.Label lblOgretmen;
        private System.Windows.Forms.Button btnTemizle;
        private System.Windows.Forms.Button btnSil;
        private System.Windows.Forms.Button btnGuncelle;
        private System.Windows.Forms.Button btnEkle;
        private System.Windows.Forms.TextBox txtSinifId;
        private System.Windows.Forms.Label lblId;
    }
}
