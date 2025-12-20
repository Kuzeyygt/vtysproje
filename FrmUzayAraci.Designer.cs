namespace aedbc
{
    partial class FrmUzayAraci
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

        private void InitializeComponent()
        {
            this.dgvUzayAraci = new System.Windows.Forms.DataGridView();
            this.txtAracAdi = new System.Windows.Forms.TextBox();
            this.txtAracTuru = new System.Windows.Forms.TextBox();
            this.dtpBakimTarihi = new System.Windows.Forms.DateTimePicker();
            this.cmbDurum = new System.Windows.Forms.ComboBox();
            this.btnEkle = new System.Windows.Forms.Button();
            this.btnGuncelle = new System.Windows.Forms.Button();
            this.btnSil = new System.Windows.Forms.Button();
            this.btnAra = new System.Windows.Forms.Button();
            this.txtAra = new System.Windows.Forms.TextBox();
            this.lblAracAdi = new System.Windows.Forms.Label();
            this.lblAracTuru = new System.Windows.Forms.Label();
            this.lblBakimTarihi = new System.Windows.Forms.Label();
            this.lblDurum = new System.Windows.Forms.Label();
            this.lblAra = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUzayAraci)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvUzayAraci
            // 
            this.dgvUzayAraci.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvUzayAraci.Location = new System.Drawing.Point(12, 200);
            this.dgvUzayAraci.Name = "dgvUzayAraci";
            this.dgvUzayAraci.RowHeadersWidth = 51;
            this.dgvUzayAraci.RowTemplate.Height = 24;
            this.dgvUzayAraci.Size = new System.Drawing.Size(776, 300);
            this.dgvUzayAraci.TabIndex = 0;
            this.dgvUzayAraci.SelectionChanged += new System.EventHandler(this.dgvUzayAraci_SelectionChanged);
            // 
            // txtAracAdi
            // 
            this.txtAracAdi.Location = new System.Drawing.Point(120, 20);
            this.txtAracAdi.Name = "txtAracAdi";
            this.txtAracAdi.Size = new System.Drawing.Size(200, 22);
            this.txtAracAdi.TabIndex = 1;
            // 
            // txtAracTuru
            // 
            this.txtAracTuru.Location = new System.Drawing.Point(120, 60);
            this.txtAracTuru.Name = "txtAracTuru";
            this.txtAracTuru.Size = new System.Drawing.Size(200, 22);
            this.txtAracTuru.TabIndex = 2;
            // 
            // dtpBakimTarihi
            // 
            this.dtpBakimTarihi.Location = new System.Drawing.Point(120, 100);
            this.dtpBakimTarihi.Name = "dtpBakimTarihi";
            this.dtpBakimTarihi.Size = new System.Drawing.Size(200, 22);
            this.dtpBakimTarihi.TabIndex = 3;
            // 
            // cmbDurum
            // 
            this.cmbDurum.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDurum.FormattingEnabled = true;
            this.cmbDurum.Items.AddRange(new object[] {
            "Aktif",
            "Bakimda",
            "Pasif"});
            this.cmbDurum.Location = new System.Drawing.Point(120, 140);
            this.cmbDurum.Name = "cmbDurum";
            this.cmbDurum.Size = new System.Drawing.Size(200, 24);
            this.cmbDurum.TabIndex = 4;
            // 
            // btnEkle
            // 
            this.btnEkle.Location = new System.Drawing.Point(400, 20);
            this.btnEkle.Name = "btnEkle";
            this.btnEkle.Size = new System.Drawing.Size(100, 35);
            this.btnEkle.TabIndex = 5;
            this.btnEkle.Text = "Ekle";
            this.btnEkle.UseVisualStyleBackColor = true;
            this.btnEkle.Click += new System.EventHandler(this.btnEkle_Click);
            // 
            // btnGuncelle
            // 
            this.btnGuncelle.Location = new System.Drawing.Point(400, 65);
            this.btnGuncelle.Name = "btnGuncelle";
            this.btnGuncelle.Size = new System.Drawing.Size(100, 35);
            this.btnGuncelle.TabIndex = 6;
            this.btnGuncelle.Text = "Güncelle";
            this.btnGuncelle.UseVisualStyleBackColor = true;
            this.btnGuncelle.Click += new System.EventHandler(this.btnGuncelle_Click);
            // 
            // btnSil
            // 
            this.btnSil.Location = new System.Drawing.Point(400, 110);
            this.btnSil.Name = "btnSil";
            this.btnSil.Size = new System.Drawing.Size(100, 35);
            this.btnSil.TabIndex = 7;
            this.btnSil.Text = "Sil";
            this.btnSil.UseVisualStyleBackColor = true;
            this.btnSil.Click += new System.EventHandler(this.btnSil_Click);
            // 
            // btnAra
            // 
            this.btnAra.Location = new System.Drawing.Point(688, 160);
            this.btnAra.Name = "btnAra";
            this.btnAra.Size = new System.Drawing.Size(100, 30);
            this.btnAra.TabIndex = 8;
            this.btnAra.Text = "Ara";
            this.btnAra.UseVisualStyleBackColor = true;
            this.btnAra.Click += new System.EventHandler(this.btnAra_Click);
            // 
            // txtAra
            // 
            this.txtAra.Location = new System.Drawing.Point(120, 165);
            this.txtAra.Name = "txtAra";
            this.txtAra.Size = new System.Drawing.Size(562, 22);
            this.txtAra.TabIndex = 9;
            this.txtAra.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtAra_KeyDown);
            // 
            // lblAracAdi
            // 
            this.lblAracAdi.AutoSize = true;
            this.lblAracAdi.Location = new System.Drawing.Point(12, 23);
            this.lblAracAdi.Name = "lblAracAdi";
            this.lblAracAdi.Size = new System.Drawing.Size(66, 16);
            this.lblAracAdi.TabIndex = 10;
            this.lblAracAdi.Text = "Araç Adı:";
            // 
            // lblAracTuru
            // 
            this.lblAracTuru.AutoSize = true;
            this.lblAracTuru.Location = new System.Drawing.Point(12, 63);
            this.lblAracTuru.Name = "lblAracTuru";
            this.lblAracTuru.Size = new System.Drawing.Size(72, 16);
            this.lblAracTuru.TabIndex = 11;
            this.lblAracTuru.Text = "Araç Türü:";
            // 
            // lblBakimTarihi
            // 
            this.lblBakimTarihi.AutoSize = true;
            this.lblBakimTarihi.Location = new System.Drawing.Point(12, 105);
            this.lblBakimTarihi.Name = "lblBakimTarihi";
            this.lblBakimTarihi.Size = new System.Drawing.Size(88, 16);
            this.lblBakimTarihi.TabIndex = 12;
            this.lblBakimTarihi.Text = "Bakım Tarihi:";
            // 
            // lblDurum
            // 
            this.lblDurum.AutoSize = true;
            this.lblDurum.Location = new System.Drawing.Point(12, 145);
            this.lblDurum.Name = "lblDurum";
            this.lblDurum.Size = new System.Drawing.Size(52, 16);
            this.lblDurum.TabIndex = 13;
            this.lblDurum.Text = "Durum:";
            // 
            // lblAra
            // 
            this.lblAra.AutoSize = true;
            this.lblAra.Location = new System.Drawing.Point(12, 168);
            this.lblAra.Name = "lblAra";
            this.lblAra.Size = new System.Drawing.Size(35, 16);
            this.lblAra.TabIndex = 14;
            this.lblAra.Text = "Ara:";
            // 
            // FrmUzayAraci
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 512);
            this.Controls.Add(this.lblAra);
            this.Controls.Add(this.lblDurum);
            this.Controls.Add(this.lblBakimTarihi);
            this.Controls.Add(this.lblAracTuru);
            this.Controls.Add(this.lblAracAdi);
            this.Controls.Add(this.txtAra);
            this.Controls.Add(this.btnAra);
            this.Controls.Add(this.btnSil);
            this.Controls.Add(this.btnGuncelle);
            this.Controls.Add(this.btnEkle);
            this.Controls.Add(this.cmbDurum);
            this.Controls.Add(this.dtpBakimTarihi);
            this.Controls.Add(this.txtAracTuru);
            this.Controls.Add(this.txtAracAdi);
            this.Controls.Add(this.dgvUzayAraci);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FrmUzayAraci";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Uzay Aracı Yönetimi";
            ((System.ComponentModel.ISupportInitialize)(this.dgvUzayAraci)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.DataGridView dgvUzayAraci;
        private System.Windows.Forms.TextBox txtAracAdi;
        private System.Windows.Forms.TextBox txtAracTuru;
        private System.Windows.Forms.DateTimePicker dtpBakimTarihi;
        private System.Windows.Forms.ComboBox cmbDurum;
        private System.Windows.Forms.Button btnEkle;
        private System.Windows.Forms.Button btnGuncelle;
        private System.Windows.Forms.Button btnSil;
        private System.Windows.Forms.Button btnAra;
        private System.Windows.Forms.TextBox txtAra;
        private System.Windows.Forms.Label lblAracAdi;
        private System.Windows.Forms.Label lblAracTuru;
        private System.Windows.Forms.Label lblBakimTarihi;
        private System.Windows.Forms.Label lblDurum;
        private System.Windows.Forms.Label lblAra;
    }
}

