namespace aedbc
{
    partial class FrmGuvenlikKaydi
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
            this.dgvGuvenlikKaydi = new System.Windows.Forms.DataGridView();
            this.cmbPersonelId = new System.Windows.Forms.ComboBox();
            this.dtpGirisTarihi = new System.Windows.Forms.DateTimePicker();
            this.dtpCikisTarihi = new System.Windows.Forms.DateTimePicker();
            this.cmbGirisDurumu = new System.Windows.Forms.ComboBox();
            this.btnEkle = new System.Windows.Forms.Button();
            this.btnGuncelle = new System.Windows.Forms.Button();
            this.btnSil = new System.Windows.Forms.Button();
            this.btnAra = new System.Windows.Forms.Button();
            this.txtAra = new System.Windows.Forms.TextBox();
            this.lblPersonelId = new System.Windows.Forms.Label();
            this.lblGirisTarihi = new System.Windows.Forms.Label();
            this.lblCikisTarihi = new System.Windows.Forms.Label();
            this.lblGirisDurumu = new System.Windows.Forms.Label();
            this.lblAra = new System.Windows.Forms.Label();
            this.chkCikisTarihi = new System.Windows.Forms.CheckBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgvGuvenlikKaydi)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvGuvenlikKaydi
            // 
            this.dgvGuvenlikKaydi.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvGuvenlikKaydi.Location = new System.Drawing.Point(12, 200);
            this.dgvGuvenlikKaydi.Name = "dgvGuvenlikKaydi";
            this.dgvGuvenlikKaydi.RowHeadersWidth = 51;
            this.dgvGuvenlikKaydi.RowTemplate.Height = 24;
            this.dgvGuvenlikKaydi.Size = new System.Drawing.Size(776, 300);
            this.dgvGuvenlikKaydi.TabIndex = 0;
            this.dgvGuvenlikKaydi.SelectionChanged += new System.EventHandler(this.dgvGuvenlikKaydi_SelectionChanged);
            // 
            // cmbPersonelId
            // 
            this.cmbPersonelId.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPersonelId.FormattingEnabled = true;
            this.cmbPersonelId.Location = new System.Drawing.Point(120, 20);
            this.cmbPersonelId.Name = "cmbPersonelId";
            this.cmbPersonelId.Size = new System.Drawing.Size(200, 24);
            this.cmbPersonelId.TabIndex = 1;
            // 
            // dtpGirisTarihi
            // 
            this.dtpGirisTarihi.CustomFormat = "dd.MM.yyyy HH:mm";
            this.dtpGirisTarihi.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpGirisTarihi.Location = new System.Drawing.Point(120, 60);
            this.dtpGirisTarihi.Name = "dtpGirisTarihi";
            this.dtpGirisTarihi.Size = new System.Drawing.Size(200, 22);
            this.dtpGirisTarihi.TabIndex = 2;
            // 
            // dtpCikisTarihi
            // 
            this.dtpCikisTarihi.CustomFormat = "dd.MM.yyyy HH:mm";
            this.dtpCikisTarihi.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpCikisTarihi.Location = new System.Drawing.Point(120, 100);
            this.dtpCikisTarihi.Name = "dtpCikisTarihi";
            this.dtpCikisTarihi.Size = new System.Drawing.Size(200, 22);
            this.dtpCikisTarihi.TabIndex = 3;
            // 
            // cmbGirisDurumu
            // 
            this.cmbGirisDurumu.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbGirisDurumu.FormattingEnabled = true;
            this.cmbGirisDurumu.Items.AddRange(new object[] {
            "Giris",
            "Cikis"});
            this.cmbGirisDurumu.Location = new System.Drawing.Point(120, 140);
            this.cmbGirisDurumu.Name = "cmbGirisDurumu";
            this.cmbGirisDurumu.Size = new System.Drawing.Size(200, 24);
            this.cmbGirisDurumu.TabIndex = 4;
            // 
            // btnEkle
            // 
            this.btnEkle.Location = new System.Drawing.Point(400, 20);
            this.btnEkle.Name = "btnEkle";
            this.btnEkle.Size = new System.Drawing.Size(150, 35);
            this.btnEkle.TabIndex = 5;
            this.btnEkle.Text = "Ekle (Procedure)";
            this.btnEkle.UseVisualStyleBackColor = true;
            this.btnEkle.Click += new System.EventHandler(this.btnEkle_Click);
            // 
            // btnGuncelle
            // 
            this.btnGuncelle.Location = new System.Drawing.Point(400, 65);
            this.btnGuncelle.Name = "btnGuncelle";
            this.btnGuncelle.Size = new System.Drawing.Size(150, 35);
            this.btnGuncelle.TabIndex = 6;
            this.btnGuncelle.Text = "Güncelle";
            this.btnGuncelle.UseVisualStyleBackColor = true;
            this.btnGuncelle.Click += new System.EventHandler(this.btnGuncelle_Click);
            // 
            // btnSil
            // 
            this.btnSil.Location = new System.Drawing.Point(400, 110);
            this.btnSil.Name = "btnSil";
            this.btnSil.Size = new System.Drawing.Size(150, 35);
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
            // lblPersonelId
            // 
            this.lblPersonelId.AutoSize = true;
            this.lblPersonelId.Location = new System.Drawing.Point(12, 23);
            this.lblPersonelId.Name = "lblPersonelId";
            this.lblPersonelId.Size = new System.Drawing.Size(62, 16);
            this.lblPersonelId.TabIndex = 10;
            this.lblPersonelId.Text = "Personel:";
            // 
            // lblGirisTarihi
            // 
            this.lblGirisTarihi.AutoSize = true;
            this.lblGirisTarihi.Location = new System.Drawing.Point(12, 65);
            this.lblGirisTarihi.Name = "lblGirisTarihi";
            this.lblGirisTarihi.Size = new System.Drawing.Size(78, 16);
            this.lblGirisTarihi.TabIndex = 11;
            this.lblGirisTarihi.Text = "Giriş Tarihi:";
            // 
            // lblCikisTarihi
            // 
            this.lblCikisTarihi.AutoSize = true;
            this.lblCikisTarihi.Location = new System.Drawing.Point(12, 105);
            this.lblCikisTarihi.Name = "lblCikisTarihi";
            this.lblCikisTarihi.Size = new System.Drawing.Size(78, 16);
            this.lblCikisTarihi.TabIndex = 12;
            this.lblCikisTarihi.Text = "Çıkış Tarihi:";
            // 
            // lblGirisDurumu
            // 
            this.lblGirisDurumu.AutoSize = true;
            this.lblGirisDurumu.Location = new System.Drawing.Point(12, 145);
            this.lblGirisDurumu.Name = "lblGirisDurumu";
            this.lblGirisDurumu.Size = new System.Drawing.Size(92, 16);
            this.lblGirisDurumu.TabIndex = 13;
            this.lblGirisDurumu.Text = "Giriş Durumu:";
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
            // chkCikisTarihi
            // 
            this.chkCikisTarihi.AutoSize = true;
            this.chkCikisTarihi.Location = new System.Drawing.Point(330, 102);
            this.chkCikisTarihi.Name = "chkCikisTarihi";
            this.chkCikisTarihi.Size = new System.Drawing.Size(18, 17);
            this.chkCikisTarihi.TabIndex = 15;
            this.chkCikisTarihi.UseVisualStyleBackColor = true;
            this.chkCikisTarihi.CheckedChanged += new System.EventHandler(this.chkCikisTarihi_CheckedChanged);
            // 
            // FrmGuvenlikKaydi
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 512);
            this.Controls.Add(this.chkCikisTarihi);
            this.Controls.Add(this.lblAra);
            this.Controls.Add(this.lblGirisDurumu);
            this.Controls.Add(this.lblCikisTarihi);
            this.Controls.Add(this.lblGirisTarihi);
            this.Controls.Add(this.lblPersonelId);
            this.Controls.Add(this.txtAra);
            this.Controls.Add(this.btnAra);
            this.Controls.Add(this.btnSil);
            this.Controls.Add(this.btnGuncelle);
            this.Controls.Add(this.btnEkle);
            this.Controls.Add(this.cmbGirisDurumu);
            this.Controls.Add(this.dtpCikisTarihi);
            this.Controls.Add(this.dtpGirisTarihi);
            this.Controls.Add(this.cmbPersonelId);
            this.Controls.Add(this.dgvGuvenlikKaydi);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FrmGuvenlikKaydi";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Güvenlik Kayıtları";
            ((System.ComponentModel.ISupportInitialize)(this.dgvGuvenlikKaydi)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.DataGridView dgvGuvenlikKaydi;
        private System.Windows.Forms.ComboBox cmbPersonelId;
        private System.Windows.Forms.DateTimePicker dtpGirisTarihi;
        private System.Windows.Forms.DateTimePicker dtpCikisTarihi;
        private System.Windows.Forms.ComboBox cmbGirisDurumu;
        private System.Windows.Forms.Button btnEkle;
        private System.Windows.Forms.Button btnGuncelle;
        private System.Windows.Forms.Button btnSil;
        private System.Windows.Forms.Button btnAra;
        private System.Windows.Forms.TextBox txtAra;
        private System.Windows.Forms.Label lblPersonelId;
        private System.Windows.Forms.Label lblGirisTarihi;
        private System.Windows.Forms.Label lblCikisTarihi;
        private System.Windows.Forms.Label lblGirisDurumu;
        private System.Windows.Forms.Label lblAra;
        private System.Windows.Forms.CheckBox chkCikisTarihi;
    }
}

