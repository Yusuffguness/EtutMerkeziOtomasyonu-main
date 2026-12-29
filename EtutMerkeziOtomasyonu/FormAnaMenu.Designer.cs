namespace EtutMerkeziOtomasyonu
{
    partial class FormAnaMenu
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
            this.lblKullanici = new System.Windows.Forms.Label();
            this.grpMenu = new System.Windows.Forms.GroupBox();
            this.btnOgrenci = new System.Windows.Forms.Button();
            this.btnSinif = new System.Windows.Forms.Button();
            this.btnOdeme = new System.Windows.Forms.Button();
            this.btnRapor = new System.Windows.Forms.Button();
            this.btnYonetim = new System.Windows.Forms.Button();
            this.btnCikis = new System.Windows.Forms.Button();
            this.grpMenu.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.ForeColor = System.Drawing.Color.DarkSlateBlue;
            this.label1.Location = new System.Drawing.Point(12, 18);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(456, 30);
            this.label1.TabIndex = 0;
            this.label1.Text = "ETÜT MERKEZİ KONTROL PANELİ";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblKullanici
            // 
            this.lblKullanici.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblKullanici.ForeColor = System.Drawing.Color.DimGray;
            this.lblKullanici.Location = new System.Drawing.Point(12, 50);
            this.lblKullanici.Name = "lblKullanici";
            this.lblKullanici.Size = new System.Drawing.Size(456, 22);
            this.lblKullanici.TabIndex = 1;
            this.lblKullanici.Text = "Kullanıcı: Bekleniyor...";
            this.lblKullanici.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // grpMenu
            // 
            this.grpMenu.Controls.Add(this.btnCikis);
            this.grpMenu.Controls.Add(this.btnYonetim);
            this.grpMenu.Controls.Add(this.btnRapor);
            this.grpMenu.Controls.Add(this.btnOdeme);
            this.grpMenu.Controls.Add(this.btnSinif);
            this.grpMenu.Controls.Add(this.btnOgrenci);
            this.grpMenu.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.grpMenu.Location = new System.Drawing.Point(40, 86);
            this.grpMenu.Name = "grpMenu";
            this.grpMenu.Size = new System.Drawing.Size(400, 419);
            this.grpMenu.TabIndex = 2;
            this.grpMenu.TabStop = false;
            this.grpMenu.Text = "Modüller";
            // 
            // btnOgrenci
            // 
            this.btnOgrenci.BackColor = System.Drawing.Color.LightSkyBlue;
            this.btnOgrenci.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnOgrenci.Location = new System.Drawing.Point(30, 32);
            this.btnOgrenci.Name = "btnOgrenci";
            this.btnOgrenci.Size = new System.Drawing.Size(340, 48);
            this.btnOgrenci.TabIndex = 0;
            this.btnOgrenci.Text = "ÖĞRENCİ VE VELİ İŞLEMLERİ";
            this.btnOgrenci.UseVisualStyleBackColor = false;
            this.btnOgrenci.Click += new System.EventHandler(this.btnOgrenci_Click);
            // 
            // btnSinif
            // 
            this.btnSinif.BackColor = System.Drawing.Color.LightGreen;
            this.btnSinif.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnSinif.Location = new System.Drawing.Point(30, 94);
            this.btnSinif.Name = "btnSinif";
            this.btnSinif.Size = new System.Drawing.Size(340, 48);
            this.btnSinif.TabIndex = 1;
            this.btnSinif.Text = "SINIF VE ÖĞRETMEN İŞLEMLERİ";
            this.btnSinif.UseVisualStyleBackColor = false;
            this.btnSinif.Click += new System.EventHandler(this.btnSinif_Click);
            // 
            // btnOdeme
            // 
            this.btnOdeme.BackColor = System.Drawing.Color.Khaki;
            this.btnOdeme.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnOdeme.Location = new System.Drawing.Point(30, 156);
            this.btnOdeme.Name = "btnOdeme";
            this.btnOdeme.Size = new System.Drawing.Size(340, 48);
            this.btnOdeme.TabIndex = 2;
            this.btnOdeme.Text = "KAYIT VE TAHSİLAT İŞLEMLERİ";
            this.btnOdeme.UseVisualStyleBackColor = false;
            this.btnOdeme.Click += new System.EventHandler(this.btnOdeme_Click);
            // 
            // btnRapor
            // 
            this.btnRapor.BackColor = System.Drawing.Color.Plum;
            this.btnRapor.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnRapor.Location = new System.Drawing.Point(30, 218);
            this.btnRapor.Name = "btnRapor";
            this.btnRapor.Size = new System.Drawing.Size(340, 48);
            this.btnRapor.TabIndex = 3;
            this.btnRapor.Text = "RAPORLAR";
            this.btnRapor.UseVisualStyleBackColor = false;
            this.btnRapor.Click += new System.EventHandler(this.btnRapor_Click);
            // 
            // btnYonetim
            // 
            this.btnYonetim.BackColor = System.Drawing.Color.LightSalmon;
            this.btnYonetim.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnYonetim.Location = new System.Drawing.Point(30, 280);
            this.btnYonetim.Name = "btnYonetim";
            this.btnYonetim.Size = new System.Drawing.Size(340, 48);
            this.btnYonetim.TabIndex = 4;
            this.btnYonetim.Text = "YÖNETİM / YEDEKLEME";
            this.btnYonetim.UseVisualStyleBackColor = false;
            this.btnYonetim.Click += new System.EventHandler(this.btnYonetim_Click);
            // 
            // btnCikis
            // 
            this.btnCikis.BackColor = System.Drawing.Color.LightCoral;
            this.btnCikis.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnCikis.Location = new System.Drawing.Point(30, 352);
            this.btnCikis.Name = "btnCikis";
            this.btnCikis.Size = new System.Drawing.Size(340, 44);
            this.btnCikis.TabIndex = 5;
            this.btnCikis.Text = "GÜVENLİ ÇIKIŞ";
            this.btnCikis.UseVisualStyleBackColor = false;
            this.btnCikis.Click += new System.EventHandler(this.btnCikis_Click);
            // 
            // FormAnaMenu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(480, 529);
            this.Controls.Add(this.grpMenu);
            this.Controls.Add(this.lblKullanici);
            this.Controls.Add(this.label1);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FormAnaMenu";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Etüt Merkezi Kontrol Paneli";
            this.Load += new System.EventHandler(this.FormAnaMenu_Load);
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.FormAnaMenu_FormClosed);
            this.grpMenu.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblKullanici;
        private System.Windows.Forms.GroupBox grpMenu;
        private System.Windows.Forms.Button btnOgrenci;
        private System.Windows.Forms.Button btnSinif;
        private System.Windows.Forms.Button btnOdeme;
        private System.Windows.Forms.Button btnRapor;
        private System.Windows.Forms.Button btnYonetim;
        private System.Windows.Forms.Button btnCikis;
    }
}
