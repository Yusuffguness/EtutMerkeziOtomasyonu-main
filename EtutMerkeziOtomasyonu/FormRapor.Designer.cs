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
            this.dgvRapor = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRapor)).BeginInit();
            this.SuspendLayout();
            // 
            // lblBaslik
            // 
            this.lblBaslik.AutoSize = true;
            this.lblBaslik.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblBaslik.Location = new System.Drawing.Point(12, 15);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new System.Drawing.Size(109, 25);
            this.lblBaslik.TabIndex = 0;
            this.lblBaslik.Text = "RAPORLAR";
            // 
            // btnBorclular
            // 
            this.btnBorclular.BackColor = System.Drawing.Color.Khaki;
            this.btnBorclular.Location = new System.Drawing.Point(12, 55);
            this.btnBorclular.Name = "btnBorclular";
            this.btnBorclular.Size = new System.Drawing.Size(180, 35);
            this.btnBorclular.TabIndex = 1;
            this.btnBorclular.Text = "Borçlu Öğrenciler";
            this.btnBorclular.UseVisualStyleBackColor = false;
            this.btnBorclular.Click += new System.EventHandler(this.btnBorclular_Click);
            // 
            // btnDoluluk
            // 
            this.btnDoluluk.BackColor = System.Drawing.Color.LightGreen;
            this.btnDoluluk.Location = new System.Drawing.Point(204, 55);
            this.btnDoluluk.Name = "btnDoluluk";
            this.btnDoluluk.Size = new System.Drawing.Size(180, 35);
            this.btnDoluluk.TabIndex = 2;
            this.btnDoluluk.Text = "Sınıf Doluluk Raporu";
            this.btnDoluluk.UseVisualStyleBackColor = false;
            this.btnDoluluk.Click += new System.EventHandler(this.btnDoluluk_Click);
            // 
            // dgvRapor
            // 
            this.dgvRapor.AllowUserToAddRows = false;
            this.dgvRapor.AllowUserToDeleteRows = false;
            this.dgvRapor.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvRapor.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRapor.Location = new System.Drawing.Point(12, 102);
            this.dgvRapor.MultiSelect = false;
            this.dgvRapor.Name = "dgvRapor";
            this.dgvRapor.ReadOnly = true;
            this.dgvRapor.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvRapor.Size = new System.Drawing.Size(860, 350);
            this.dgvRapor.TabIndex = 3;
            // 
            // FormRapor
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(884, 465);
            this.Controls.Add(this.dgvRapor);
            this.Controls.Add(this.btnDoluluk);
            this.Controls.Add(this.btnBorclular);
            this.Controls.Add(this.lblBaslik);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FormRapor";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Rapor Modülü";
            ((System.ComponentModel.ISupportInitialize)(this.dgvRapor)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Button btnBorclular;
        private System.Windows.Forms.Button btnDoluluk;
        private System.Windows.Forms.DataGridView dgvRapor;
    }
}
