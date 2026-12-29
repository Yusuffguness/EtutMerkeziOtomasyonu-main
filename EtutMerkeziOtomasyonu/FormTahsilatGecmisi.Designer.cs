namespace EtutMerkeziOtomasyonu
{
    partial class FormTahsilatGecmisi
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
            this.dgvTahsilatlar = new System.Windows.Forms.DataGridView();
            this.lblToplam = new System.Windows.Forms.Label();
            this.btnTahsilatSil = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTahsilatlar)).BeginInit();
            this.SuspendLayout();
            // 
            // lblBaslik
            // 
            this.lblBaslik.Location = new System.Drawing.Point(12, 12);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new System.Drawing.Size(460, 22);
            this.lblBaslik.TabIndex = 0;
            this.lblBaslik.Text = "Öğrenci";
            this.lblBaslik.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            // 
            // dgvTahsilatlar
            // 
            this.dgvTahsilatlar.AllowUserToAddRows = false;
            this.dgvTahsilatlar.AllowUserToDeleteRows = false;
            this.dgvTahsilatlar.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvTahsilatlar.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTahsilatlar.MultiSelect = false;
            this.dgvTahsilatlar.RowHeadersVisible = false;
            this.dgvTahsilatlar.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvTahsilatlar.Location = new System.Drawing.Point(12, 42);
            this.dgvTahsilatlar.Name = "dgvTahsilatlar";
            this.dgvTahsilatlar.Size = new System.Drawing.Size(460, 280);
            this.dgvTahsilatlar.TabIndex = 1;
            this.dgvTahsilatlar.ReadOnly = true;
            // 
            // lblToplam
            // 
            this.lblToplam.AutoSize = true;
            this.lblToplam.Location = new System.Drawing.Point(12, 344);
            this.lblToplam.Name = "lblToplam";
            this.lblToplam.TabIndex = 2;
            this.lblToplam.Text = "Toplam Ödeme:";
            // 
            // btnTahsilatSil
            // 
            this.btnTahsilatSil.Location = new System.Drawing.Point(332, 334);
            this.btnTahsilatSil.Name = "btnTahsilatSil";
            this.btnTahsilatSil.Size = new System.Drawing.Size(140, 35);
            this.btnTahsilatSil.TabIndex = 3;
            this.btnTahsilatSil.Text = "Tahsilat Sil";
            this.btnTahsilatSil.BackColor = System.Drawing.Color.LightCoral;
            this.btnTahsilatSil.UseVisualStyleBackColor = false;
            this.btnTahsilatSil.Click += new System.EventHandler(this.btnTahsilatSil_Click);
            // 
            // FormTahsilatGecmisi
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(484, 381);
            this.Controls.Add(this.lblBaslik);
            this.Controls.Add(this.dgvTahsilatlar);
            this.Controls.Add(this.lblToplam);
            this.Controls.Add(this.btnTahsilatSil);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FormTahsilatGecmisi";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Ödeme Geçmişi";
            this.Load += new System.EventHandler(this.FormTahsilatGecmisi_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvTahsilatlar)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.DataGridView dgvTahsilatlar;
        private System.Windows.Forms.Label lblToplam;
        private System.Windows.Forms.Button btnTahsilatSil;
    }
}
