namespace EtutMerkeziOtomasyonu
{
    partial class FormRapor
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
            this.btnBorclular = new System.Windows.Forms.Button();
            this.btnDoluluk = new System.Windows.Forms.Button();
            this.btnSilinmis = new System.Windows.Forms.Button();
            this.lblAra = new System.Windows.Forms.Label();
            this.txtAra = new System.Windows.Forms.TextBox();
            this.btnOgrenciAra = new System.Windows.Forms.Button();
            this.lblTarih = new System.Windows.Forms.Label();
            this.dtpBaslangic = new System.Windows.Forms.DateTimePicker();
            this.dtpBitis = new System.Windows.Forms.DateTimePicker();
            this.btnTahsilatOzeti = new System.Windows.Forms.Button();
            this.dgvRapor = new System.Windows.Forms.DataGridView();
            this.btnCsv = new System.Windows.Forms.Button();
            this.btnPdf = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRapor)).BeginInit();
            this.SuspendLayout();
            // 
            // lblBaslik
            // 
            this.lblBaslik.AutoSize = true;
            this.lblBaslik.Location = new System.Drawing.Point(12, 15);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.TabIndex = 0;
            this.lblBaslik.Text = "RAPORLAR";
            this.lblBaslik.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            // 
            // btnBorclular
            // 
            this.btnBorclular.Location = new System.Drawing.Point(12, 55);
            this.btnBorclular.Name = "btnBorclular";
            this.btnBorclular.Size = new System.Drawing.Size(180, 35);
            this.btnBorclular.TabIndex = 1;
            this.btnBorclular.Text = "Borçlu Öğrenciler";
            this.btnBorclular.BackColor = System.Drawing.Color.Khaki;
            this.btnBorclular.UseVisualStyleBackColor = false;
            this.btnBorclular.Click += new System.EventHandler(this.btnBorclular_Click);
            // 
            // btnDoluluk
            // 
            this.btnDoluluk.Location = new System.Drawing.Point(204, 55);
            this.btnDoluluk.Name = "btnDoluluk";
            this.btnDoluluk.Size = new System.Drawing.Size(180, 35);
            this.btnDoluluk.TabIndex = 2;
            this.btnDoluluk.Text = "Sınıf Doluluk Raporu";
            this.btnDoluluk.BackColor = System.Drawing.Color.LightGreen;
            this.btnDoluluk.UseVisualStyleBackColor = false;
            this.btnDoluluk.Click += new System.EventHandler(this.btnDoluluk_Click);
            // 
            // btnSilinmis
            // 
            this.btnSilinmis.Location = new System.Drawing.Point(396, 55);
            this.btnSilinmis.Name = "btnSilinmis";
            this.btnSilinmis.Size = new System.Drawing.Size(180, 35);
            this.btnSilinmis.TabIndex = 3;
            this.btnSilinmis.Text = "Silinmiş Öğrenciler";
            this.btnSilinmis.BackColor = System.Drawing.Color.LightCoral;
            this.btnSilinmis.UseVisualStyleBackColor = false;
            this.btnSilinmis.Click += new System.EventHandler(this.btnSilinmis_Click);
            // 
            // lblAra
            // 
            this.lblAra.AutoSize = true;
            this.lblAra.Location = new System.Drawing.Point(12, 109);
            this.lblAra.Name = "lblAra";
            this.lblAra.TabIndex = 4;
            this.lblAra.Text = "Ad/Soyad/TC:";
            // 
            // txtAra
            // 
            this.txtAra.Location = new System.Drawing.Point(95, 105);
            this.txtAra.Name = "txtAra";
            this.txtAra.Size = new System.Drawing.Size(150, 23);
            this.txtAra.TabIndex = 5;
            this.txtAra.MaxLength = 50;
            // 
            // btnOgrenciAra
            // 
            this.btnOgrenciAra.Location = new System.Drawing.Point(253, 99);
            this.btnOgrenciAra.Name = "btnOgrenciAra";
            this.btnOgrenciAra.Size = new System.Drawing.Size(131, 35);
            this.btnOgrenciAra.TabIndex = 6;
            this.btnOgrenciAra.Text = "Öğrenci Ara";
            this.btnOgrenciAra.BackColor = System.Drawing.Color.LightSkyBlue;
            this.btnOgrenciAra.UseVisualStyleBackColor = false;
            this.btnOgrenciAra.Click += new System.EventHandler(this.btnOgrenciAra_Click);
            // 
            // lblTarih
            // 
            this.lblTarih.AutoSize = true;
            this.lblTarih.Location = new System.Drawing.Point(396, 109);
            this.lblTarih.Name = "lblTarih";
            this.lblTarih.TabIndex = 7;
            this.lblTarih.Text = "Tarih Aralığı:";
            // 
            // dtpBaslangic
            // 
            this.dtpBaslangic.Location = new System.Drawing.Point(480, 105);
            this.dtpBaslangic.Name = "dtpBaslangic";
            this.dtpBaslangic.Size = new System.Drawing.Size(120, 23);
            this.dtpBaslangic.TabIndex = 8;
            this.dtpBaslangic.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpBaslangic.ShowCheckBox = true;
            // 
            // dtpBitis
            // 
            this.dtpBitis.Location = new System.Drawing.Point(608, 105);
            this.dtpBitis.Name = "dtpBitis";
            this.dtpBitis.Size = new System.Drawing.Size(120, 23);
            this.dtpBitis.TabIndex = 9;
            this.dtpBitis.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpBitis.ShowCheckBox = true;
            // 
            // btnTahsilatOzeti
            // 
            this.btnTahsilatOzeti.Location = new System.Drawing.Point(741, 99);
            this.btnTahsilatOzeti.Name = "btnTahsilatOzeti";
            this.btnTahsilatOzeti.Size = new System.Drawing.Size(131, 35);
            this.btnTahsilatOzeti.TabIndex = 10;
            this.btnTahsilatOzeti.Text = "Tahsilat Özeti";
            this.btnTahsilatOzeti.BackColor = System.Drawing.Color.Plum;
            this.btnTahsilatOzeti.UseVisualStyleBackColor = false;
            this.btnTahsilatOzeti.Click += new System.EventHandler(this.btnTahsilatOzeti_Click);
            // 
            // dgvRapor
            // 
            this.dgvRapor.AllowUserToAddRows = false;
            this.dgvRapor.AllowUserToDeleteRows = false;
            this.dgvRapor.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvRapor.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRapor.MultiSelect = false;
            this.dgvRapor.RowHeadersVisible = false;
            this.dgvRapor.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvRapor.Location = new System.Drawing.Point(12, 147);
            this.dgvRapor.Name = "dgvRapor";
            this.dgvRapor.Size = new System.Drawing.Size(860, 350);
            this.dgvRapor.TabIndex = 11;
            this.dgvRapor.ReadOnly = true;
            // 
            // btnCsv
            // 
            this.btnCsv.Location = new System.Drawing.Point(500, 510);
            this.btnCsv.Name = "btnCsv";
            this.btnCsv.Size = new System.Drawing.Size(180, 35);
            this.btnCsv.TabIndex = 12;
            this.btnCsv.Text = "Excel / CSV Kaydet";
            this.btnCsv.BackColor = System.Drawing.Color.LightGreen;
            this.btnCsv.UseVisualStyleBackColor = false;
            this.btnCsv.Click += new System.EventHandler(this.btnCsv_Click);
            // 
            // btnPdf
            // 
            this.btnPdf.Location = new System.Drawing.Point(692, 510);
            this.btnPdf.Name = "btnPdf";
            this.btnPdf.Size = new System.Drawing.Size(180, 35);
            this.btnPdf.TabIndex = 13;
            this.btnPdf.Text = "PDF Kaydet";
            this.btnPdf.BackColor = System.Drawing.Color.LightCoral;
            this.btnPdf.UseVisualStyleBackColor = false;
            this.btnPdf.Click += new System.EventHandler(this.btnPdf_Click);
            // 
            // FormRapor
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(884, 560);
            this.Controls.Add(this.lblBaslik);
            this.Controls.Add(this.btnBorclular);
            this.Controls.Add(this.btnDoluluk);
            this.Controls.Add(this.btnSilinmis);
            this.Controls.Add(this.lblAra);
            this.Controls.Add(this.txtAra);
            this.Controls.Add(this.btnOgrenciAra);
            this.Controls.Add(this.lblTarih);
            this.Controls.Add(this.dtpBaslangic);
            this.Controls.Add(this.dtpBitis);
            this.Controls.Add(this.btnTahsilatOzeti);
            this.Controls.Add(this.dgvRapor);
            this.Controls.Add(this.btnCsv);
            this.Controls.Add(this.btnPdf);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FormRapor";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Rapor Modülü";
            this.Load += new System.EventHandler(this.FormRapor_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvRapor)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Button btnBorclular;
        private System.Windows.Forms.Button btnDoluluk;
        private System.Windows.Forms.Button btnSilinmis;
        private System.Windows.Forms.Label lblAra;
        private System.Windows.Forms.TextBox txtAra;
        private System.Windows.Forms.Button btnOgrenciAra;
        private System.Windows.Forms.Label lblTarih;
        private System.Windows.Forms.DateTimePicker dtpBaslangic;
        private System.Windows.Forms.DateTimePicker dtpBitis;
        private System.Windows.Forms.Button btnTahsilatOzeti;
        private System.Windows.Forms.DataGridView dgvRapor;
        private System.Windows.Forms.Button btnCsv;
        private System.Windows.Forms.Button btnPdf;
    }
}
