namespace EtutMerkeziOtomasyonu
{
    partial class FormVeliEkle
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
            this.lblVeliAd = new System.Windows.Forms.Label();
            this.txtVeliAd = new System.Windows.Forms.TextBox();
            this.lblVeliSoyad = new System.Windows.Forms.Label();
            this.txtVeliSoyad = new System.Windows.Forms.TextBox();
            this.lblVeliTelefon = new System.Windows.Forms.Label();
            this.txtVeliTelefon = new System.Windows.Forms.TextBox();
            this.lblVeliYakinlik = new System.Windows.Forms.Label();
            this.cmbYakinlik = new System.Windows.Forms.ComboBox();
            this.btnVeliKaydet = new System.Windows.Forms.Button();
            this.btnVeliIptal = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblVeliAd
            // 
            this.lblVeliAd.AutoSize = true;
            this.lblVeliAd.Location = new System.Drawing.Point(25, 25);
            this.lblVeliAd.Name = "lblVeliAd";
            this.lblVeliAd.Size = new System.Drawing.Size(63, 20);
            this.lblVeliAd.TabIndex = 0;
            this.lblVeliAd.Text = "Veli Adı:";
            // 
            // txtVeliAd
            // 
            this.txtVeliAd.Location = new System.Drawing.Point(115, 22);
            this.txtVeliAd.Name = "txtVeliAd";
            this.txtVeliAd.Size = new System.Drawing.Size(200, 27);
            this.txtVeliAd.TabIndex = 1;
            // 
            // lblVeliSoyad
            // 
            this.lblVeliSoyad.AutoSize = true;
            this.lblVeliSoyad.Location = new System.Drawing.Point(25, 65);
            this.lblVeliSoyad.Name = "lblVeliSoyad";
            this.lblVeliSoyad.Size = new System.Drawing.Size(85, 20);
            this.lblVeliSoyad.TabIndex = 2;
            this.lblVeliSoyad.Text = "Veli Soyadı:";
            // 
            // txtVeliSoyad
            // 
            this.txtVeliSoyad.Location = new System.Drawing.Point(115, 62);
            this.txtVeliSoyad.Name = "txtVeliSoyad";
            this.txtVeliSoyad.Size = new System.Drawing.Size(200, 27);
            this.txtVeliSoyad.TabIndex = 3;
            // 
            // lblVeliTelefon
            // 
            this.lblVeliTelefon.AutoSize = true;
            this.lblVeliTelefon.Location = new System.Drawing.Point(25, 105);
            this.lblVeliTelefon.Name = "lblVeliTelefon";
            this.lblVeliTelefon.Size = new System.Drawing.Size(61, 20);
            this.lblVeliTelefon.TabIndex = 4;
            this.lblVeliTelefon.Text = "Telefon:";
            // 
            // txtVeliTelefon
            // 
            this.txtVeliTelefon.Location = new System.Drawing.Point(115, 102);
            this.txtVeliTelefon.MaxLength = 11;
            this.txtVeliTelefon.Name = "txtVeliTelefon";
            this.txtVeliTelefon.Size = new System.Drawing.Size(200, 27);
            this.txtVeliTelefon.TabIndex = 5;
            // 
            // lblVeliYakinlik
            // 
            this.lblVeliYakinlik.AutoSize = true;
            this.lblVeliYakinlik.Location = new System.Drawing.Point(25, 145);
            this.lblVeliYakinlik.Name = "lblVeliYakinlik";
            this.lblVeliYakinlik.Size = new System.Drawing.Size(61, 20);
            this.lblVeliYakinlik.TabIndex = 6;
            this.lblVeliYakinlik.Text = "Yakınlık:";
            // 
            // cmbYakinlik
            // 
            this.cmbYakinlik.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbYakinlik.FormattingEnabled = true;
            this.cmbYakinlik.Items.AddRange(new object[] {
            "Anne",
            "Baba",
            "Abla",
            "Ağabey",
            "Vasi",
            "Diğer"});
            this.cmbYakinlik.Location = new System.Drawing.Point(115, 142);
            this.cmbYakinlik.Name = "cmbYakinlik";
            this.cmbYakinlik.Size = new System.Drawing.Size(200, 28);
            this.cmbYakinlik.TabIndex = 7;
            // 
            // btnVeliKaydet
            // 
            this.btnVeliKaydet.BackColor = System.Drawing.Color.LightGreen;
            this.btnVeliKaydet.Location = new System.Drawing.Point(115, 185);
            this.btnVeliKaydet.Name = "btnVeliKaydet";
            this.btnVeliKaydet.Size = new System.Drawing.Size(95, 35);
            this.btnVeliKaydet.TabIndex = 8;
            this.btnVeliKaydet.Text = "Kaydet";
            this.btnVeliKaydet.UseVisualStyleBackColor = false;
            this.btnVeliKaydet.Click += new System.EventHandler(this.btnVeliKaydet_Click);
            // 
            // btnVeliIptal
            // 
            this.btnVeliIptal.BackColor = System.Drawing.Color.LightGray;
            this.btnVeliIptal.Location = new System.Drawing.Point(220, 185);
            this.btnVeliIptal.Name = "btnVeliIptal";
            this.btnVeliIptal.Size = new System.Drawing.Size(95, 35);
            this.btnVeliIptal.TabIndex = 9;
            this.btnVeliIptal.Text = "İptal";
            this.btnVeliIptal.UseVisualStyleBackColor = false;
            this.btnVeliIptal.Click += new System.EventHandler(this.btnVeliIptal_Click);
            // 
            // FormVeliEkle
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(350, 240);
            this.Controls.Add(this.btnVeliIptal);
            this.Controls.Add(this.btnVeliKaydet);
            this.Controls.Add(this.cmbYakinlik);
            this.Controls.Add(this.lblVeliYakinlik);
            this.Controls.Add(this.txtVeliTelefon);
            this.Controls.Add(this.lblVeliTelefon);
            this.Controls.Add(this.txtVeliSoyad);
            this.Controls.Add(this.lblVeliSoyad);
            this.Controls.Add(this.txtVeliAd);
            this.Controls.Add(this.lblVeliAd);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FormVeliEkle";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Yeni Veli Kaydı";
            this.Load += new System.EventHandler(this.FormVeliEkle_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblVeliAd;
        private System.Windows.Forms.TextBox txtVeliAd;
        private System.Windows.Forms.Label lblVeliSoyad;
        private System.Windows.Forms.TextBox txtVeliSoyad;
        private System.Windows.Forms.Label lblVeliTelefon;
        private System.Windows.Forms.TextBox txtVeliTelefon;
        private System.Windows.Forms.Label lblVeliYakinlik;
        private System.Windows.Forms.ComboBox cmbYakinlik;
        private System.Windows.Forms.Button btnVeliKaydet;
        private System.Windows.Forms.Button btnVeliIptal;
    }
}
