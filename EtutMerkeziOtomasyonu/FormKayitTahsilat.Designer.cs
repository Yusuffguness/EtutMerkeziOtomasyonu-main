namespace EtutMerkeziOtomasyonu
{
    partial class FormKayitTahsilat
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.dgvKayitlar = new System.Windows.Forms.DataGridView();
            this.grpKayit = new System.Windows.Forms.GroupBox();
            this.cmbSinif = new System.Windows.Forms.ComboBox();
            this.label7 = new System.Windows.Forms.Label();
            this.btnKayitSil = new System.Windows.Forms.Button();
            this.btnKayitEkle = new System.Windows.Forms.Button();
            this.numUcret = new System.Windows.Forms.NumericUpDown();
            this.label3 = new System.Windows.Forms.Label();
            this.cmbOgrenci = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.grpTahsilat = new System.Windows.Forms.GroupBox();
            this.btnGecmis = new System.Windows.Forms.Button();
            this.btnTahsilatYap = new System.Windows.Forms.Button();
            this.numTahsilatTutar = new System.Windows.Forms.NumericUpDown();
            this.label6 = new System.Windows.Forms.Label();
            this.lblKalanBorc = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.lblSeciliOgrenci = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvKayitlar)).BeginInit();
            this.grpKayit.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numUcret)).BeginInit();
            this.grpTahsilat.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numTahsilatTutar)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.Location = new System.Drawing.Point(15, 15);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(428, 32);
            this.label1.TabIndex = 0;
            this.label1.Text = "KURS KAYIT VE TAHSİLAT YÖNETİMİ";
            // 
            // dgvKayitlar
            // 
            this.dgvKayitlar.AllowUserToAddRows = false;
            this.dgvKayitlar.AllowUserToDeleteRows = false;
            this.dgvKayitlar.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvKayitlar.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvKayitlar.Location = new System.Drawing.Point(15, 55);
            this.dgvKayitlar.MultiSelect = false;
            this.dgvKayitlar.Name = "dgvKayitlar";
            this.dgvKayitlar.ReadOnly = true;
            this.dgvKayitlar.RowHeadersVisible = false;
            this.dgvKayitlar.RowHeadersWidth = 51;
            this.dgvKayitlar.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvKayitlar.Size = new System.Drawing.Size(735, 425);
            this.dgvKayitlar.TabIndex = 1;
            this.dgvKayitlar.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvKayitlar_CellClick);
            // 
            // grpKayit
            // 
            this.grpKayit.Controls.Add(this.cmbSinif);
            this.grpKayit.Controls.Add(this.label7);
            this.grpKayit.Controls.Add(this.btnKayitSil);
            this.grpKayit.Controls.Add(this.btnKayitEkle);
            this.grpKayit.Controls.Add(this.numUcret);
            this.grpKayit.Controls.Add(this.label3);
            this.grpKayit.Controls.Add(this.cmbOgrenci);
            this.grpKayit.Controls.Add(this.label2);
            this.grpKayit.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.grpKayit.Location = new System.Drawing.Point(765, 55);
            this.grpKayit.Name = "grpKayit";
            this.grpKayit.Size = new System.Drawing.Size(345, 200);
            this.grpKayit.TabIndex = 2;
            this.grpKayit.TabStop = false;
            this.grpKayit.Text = "Yeni Kurs Kaydı Oluştur";
            // 
            // cmbSinif
            // 
            this.cmbSinif.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSinif.FormattingEnabled = true;
            this.cmbSinif.Location = new System.Drawing.Point(115, 68);
            this.cmbSinif.Name = "cmbSinif";
            this.cmbSinif.Size = new System.Drawing.Size(212, 28);
            this.cmbSinif.TabIndex = 3;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(15, 71);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(68, 20);
            this.label7.TabIndex = 2;
            this.label7.Text = "Sınıf Seç:";
            // 
            // btnKayitSil
            // 
            this.btnKayitSil.BackColor = System.Drawing.Color.LightCoral;
            this.btnKayitSil.Location = new System.Drawing.Point(177, 148);
            this.btnKayitSil.Name = "btnKayitSil";
            this.btnKayitSil.Size = new System.Drawing.Size(150, 35);
            this.btnKayitSil.TabIndex = 7;
            this.btnKayitSil.Text = "Kaydı Sil";
            this.btnKayitSil.UseVisualStyleBackColor = false;
            this.btnKayitSil.Click += new System.EventHandler(this.btnKayitSil_Click);
            // 
            // btnKayitEkle
            // 
            this.btnKayitEkle.BackColor = System.Drawing.Color.LightGreen;
            this.btnKayitEkle.Location = new System.Drawing.Point(15, 148);
            this.btnKayitEkle.Name = "btnKayitEkle";
            this.btnKayitEkle.Size = new System.Drawing.Size(150, 35);
            this.btnKayitEkle.TabIndex = 6;
            this.btnKayitEkle.Text = "Kursa Kaydet";
            this.btnKayitEkle.UseVisualStyleBackColor = false;
            this.btnKayitEkle.Click += new System.EventHandler(this.btnKayitEkle_Click);
            // 
            // numUcret
            // 
            this.numUcret.Location = new System.Drawing.Point(115, 106);
            this.numUcret.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.numUcret.Name = "numUcret";
            this.numUcret.Size = new System.Drawing.Size(212, 27);
            this.numUcret.TabIndex = 5;
            this.numUcret.ThousandsSeparator = true;
            this.numUcret.Value = new decimal(new int[] {
            50000,
            0,
            0,
            0});
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(15, 109);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(101, 20);
            this.label3.TabIndex = 4;
            this.label3.Text = "Toplam Ücret:";
            // 
            // cmbOgrenci
            // 
            this.cmbOgrenci.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbOgrenci.FormattingEnabled = true;
            this.cmbOgrenci.Location = new System.Drawing.Point(115, 30);
            this.cmbOgrenci.Name = "cmbOgrenci";
            this.cmbOgrenci.Size = new System.Drawing.Size(212, 28);
            this.cmbOgrenci.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(15, 33);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(91, 20);
            this.label2.TabIndex = 0;
            this.label2.Text = "Öğrenci Seç:";
            // 
            // grpTahsilat
            // 
            this.grpTahsilat.Controls.Add(this.btnGecmis);
            this.grpTahsilat.Controls.Add(this.btnTahsilatYap);
            this.grpTahsilat.Controls.Add(this.numTahsilatTutar);
            this.grpTahsilat.Controls.Add(this.label6);
            this.grpTahsilat.Controls.Add(this.lblKalanBorc);
            this.grpTahsilat.Controls.Add(this.label5);
            this.grpTahsilat.Controls.Add(this.lblSeciliOgrenci);
            this.grpTahsilat.Controls.Add(this.label4);
            this.grpTahsilat.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.grpTahsilat.Location = new System.Drawing.Point(765, 270);
            this.grpTahsilat.Name = "grpTahsilat";
            this.grpTahsilat.Size = new System.Drawing.Size(345, 210);
            this.grpTahsilat.TabIndex = 3;
            this.grpTahsilat.TabStop = false;
            this.grpTahsilat.Text = "Tahsilat && Ödeme İşlemleri";
            // 
            // btnGecmis
            // 
            this.btnGecmis.BackColor = System.Drawing.Color.LightGray;
            this.btnGecmis.Location = new System.Drawing.Point(190, 155);
            this.btnGecmis.Name = "btnGecmis";
            this.btnGecmis.Size = new System.Drawing.Size(137, 36);
            this.btnGecmis.TabIndex = 7;
            this.btnGecmis.Text = "Ödeme Geçmişi / Sil";
            this.btnGecmis.UseVisualStyleBackColor = false;
            this.btnGecmis.Click += new System.EventHandler(this.btnGecmis_Click);
            // 
            // btnTahsilatYap
            // 
            this.btnTahsilatYap.BackColor = System.Drawing.Color.LightSkyBlue;
            this.btnTahsilatYap.Location = new System.Drawing.Point(15, 155);
            this.btnTahsilatYap.Name = "btnTahsilatYap";
            this.btnTahsilatYap.Size = new System.Drawing.Size(165, 36);
            this.btnTahsilatYap.TabIndex = 6;
            this.btnTahsilatYap.Text = "Ödeme Al / Tahsil Et";
            this.btnTahsilatYap.UseVisualStyleBackColor = false;
            this.btnTahsilatYap.Click += new System.EventHandler(this.btnTahsilatYap_Click);
            // 
            // numTahsilatTutar
            // 
            this.numTahsilatTutar.Location = new System.Drawing.Point(115, 110);
            this.numTahsilatTutar.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.numTahsilatTutar.Name = "numTahsilatTutar";
            this.numTahsilatTutar.Size = new System.Drawing.Size(212, 27);
            this.numTahsilatTutar.TabIndex = 5;
            this.numTahsilatTutar.ThousandsSeparator = true;
            this.numTahsilatTutar.Value = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.numTahsilatTutar.ValueChanged += new System.EventHandler(this.numTahsilatTutar_ValueChanged);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(15, 113);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(103, 20);
            this.label6.TabIndex = 4;
            this.label6.Text = "Ödeme Tutarı:";
            // 
            // lblKalanBorc
            // 
            this.lblKalanBorc.AutoSize = true;
            this.lblKalanBorc.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblKalanBorc.ForeColor = System.Drawing.Color.Crimson;
            this.lblKalanBorc.Location = new System.Drawing.Point(112, 70);
            this.lblKalanBorc.Name = "lblKalanBorc";
            this.lblKalanBorc.Size = new System.Drawing.Size(76, 25);
            this.lblKalanBorc.TabIndex = 3;
            this.lblKalanBorc.Text = "0,00 TL";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(15, 74);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(83, 20);
            this.label5.TabIndex = 2;
            this.label5.Text = "Kalan Borç:";
            // 
            // lblSeciliOgrenci
            // 
            this.lblSeciliOgrenci.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblSeciliOgrenci.Location = new System.Drawing.Point(112, 28);
            this.lblSeciliOgrenci.Name = "lblSeciliOgrenci";
            this.lblSeciliOgrenci.Size = new System.Drawing.Size(218, 36);
            this.lblSeciliOgrenci.TabIndex = 1;
            this.lblSeciliOgrenci.Text = "(Tablodan bir kayıt seçin)";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(15, 28);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(103, 20);
            this.label4.TabIndex = 0;
            this.label4.Text = "Seçili Öğrenci:";
            // 
            // FormKayitTahsilat
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(1126, 498);
            this.Controls.Add(this.grpTahsilat);
            this.Controls.Add(this.grpKayit);
            this.Controls.Add(this.dgvKayitlar);
            this.Controls.Add(this.label1);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FormKayitTahsilat";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Kurs Kayıt ve Tahsilat Modülü";
            this.Load += new System.EventHandler(this.FormKayitTahsilat_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvKayitlar)).EndInit();
            this.grpKayit.ResumeLayout(false);
            this.grpKayit.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numUcret)).EndInit();
            this.grpTahsilat.ResumeLayout(false);
            this.grpTahsilat.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numTahsilatTutar)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView dgvKayitlar;
        private System.Windows.Forms.GroupBox grpKayit;
        private System.Windows.Forms.ComboBox cmbOgrenci;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnKayitSil;
        private System.Windows.Forms.Button btnKayitEkle;
        private System.Windows.Forms.NumericUpDown numUcret;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.GroupBox grpTahsilat;
        private System.Windows.Forms.Label lblKalanBorc;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label lblSeciliOgrenci;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button btnGecmis;
        private System.Windows.Forms.Button btnTahsilatYap;
        private System.Windows.Forms.NumericUpDown numTahsilatTutar;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.ComboBox cmbSinif;
        private System.Windows.Forms.Label label7;
    }
}
