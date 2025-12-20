namespace aedbc
{
    partial class FrmGorev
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
            this.dgvGorev = new System.Windows.Forms.DataGridView();
            this.txtGorevAdi = new System.Windows.Forms.TextBox();
            this.dtpGorevTarihi = new System.Windows.Forms.DateTimePicker();
            this.txtGorevTuru = new System.Windows.Forms.TextBox();
            this.cmbGorevDurumu = new System.Windows.Forms.ComboBox();
            this.cmbAracId = new System.Windows.Forms.ComboBox();
            this.btnEkle = new System.Windows.Forms.Button();
            this.btnGuncelle = new System.Windows.Forms.Button();
            this.btnSil = new System.Windows.Forms.Button();
            this.btnAra = new System.Windows.Forms.Button();
            this.txtAra = new System.Windows.Forms.TextBox();
            this.lblGorevAdi = new System.Windows.Forms.Label();
            this.lblGorevTarihi = new System.Windows.Forms.Label();
            this.lblGorevTuru = new System.Windows.Forms.Label();
            this.lblGorevDurumu = new System.Windows.Forms.Label();
            this.lblAracId = new System.Windows.Forms.Label();
            this.lblAra = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvGorev)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvGorev
            // 
            this.dgvGorev.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvGorev.Location = new System.Drawing.Point(12, 200);
            this.dgvGorev.Name = "dgvGorev";
            this.dgvGorev.RowHeadersWidth = 51;
            this.dgvGorev.RowTemplate.Height = 24;
            this.dgvGorev.Size = new System.Drawing.Size(776, 300);
            this.dgvGorev.TabIndex = 0;
            this.dgvGorev.SelectionChanged += new System.EventHandler(this.dgvGorev_SelectionChanged);
            // 
            // txtGorevAdi
            // 
            this.txtGorevAdi.Location = new System.Drawing.Point(120, 20);
            this.txtGorevAdi.Name = "txtGorevAdi";
            this.txtGorevAdi.Size = new System.Drawing.Size(200, 22);
            this.txtGorevAdi.TabIndex = 1;
            // 
            // dtpGorevTarihi
            // 
            this.dtpGorevTarihi.Location = new System.Drawing.Point(120, 60);
            this.dtpGorevTarihi.Name = "dtpGorevTarihi";
            this.dtpGorevTarihi.Size = new System.Drawing.Size(200, 22);
            this.dtpGorevTarihi.TabIndex = 2;
            // 
            // txtGorevTuru
            // 
            this.txtGorevTuru.Location = new System.Drawing.Point(120, 100);
            this.txtGorevTuru.Name = "txtGorevTuru";
            this.txtGorevTuru.Size = new System.Drawing.Size(200, 22);
            this.txtGorevTuru.TabIndex = 3;
            // 
            // cmbGorevDurumu
            // 
            this.cmbGorevDurumu.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbGorevDurumu.FormattingEnabled = true;
            this.cmbGorevDurumu.Items.AddRange(new object[] {
            "Planlandı",
            "Aktif",
            "Tamamlandı",
            "İptal"});
            this.cmbGorevDurumu.Location = new System.Drawing.Point(120, 140);
            this.cmbGorevDurumu.Name = "cmbGorevDurumu";
            this.cmbGorevDurumu.Size = new System.Drawing.Size(200, 24);
            this.cmbGorevDurumu.TabIndex = 4;
            // 
            // cmbAracId
            // 
            this.cmbAracId.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbAracId.FormattingEnabled = true;
            this.cmbAracId.Location = new System.Drawing.Point(120, 180);
            this.cmbAracId.Name = "cmbAracId";
            this.cmbAracId.Size = new System.Drawing.Size(200, 24);
            this.cmbAracId.TabIndex = 5;
            // 
            // btnEkle
            // 
            this.btnEkle.Location = new System.Drawing.Point(400, 20);
            this.btnEkle.Name = "btnEkle";
            this.btnEkle.Size = new System.Drawing.Size(100, 35);
            this.btnEkle.TabIndex = 6;
            this.btnEkle.Text = "Ekle (Fonksiyon)";
            this.btnEkle.UseVisualStyleBackColor = true;
            this.btnEkle.Click += new System.EventHandler(this.btnEkle_Click);
            // 
            // btnGuncelle
            // 
            this.btnGuncelle.Location = new System.Drawing.Point(400, 65);
            this.btnGuncelle.Name = "btnGuncelle";
            this.btnGuncelle.Size = new System.Drawing.Size(100, 35);
            this.btnGuncelle.TabIndex = 7;
            this.btnGuncelle.Text = "Güncelle";
            this.btnGuncelle.UseVisualStyleBackColor = true;
            this.btnGuncelle.Click += new System.EventHandler(this.btnGuncelle_Click);
            // 
            // btnSil
            // 
            this.btnSil.Location = new System.Drawing.Point(400, 110);
            this.btnSil.Name = "btnSil";
            this.btnSil.Size = new System.Drawing.Size(100, 35);
            this.btnSil.TabIndex = 8;
            this.btnSil.Text = "Sil";
            this.btnSil.UseVisualStyleBackColor = true;
            this.btnSil.Click += new System.EventHandler(this.btnSil_Click);
            // 
            // btnAra
            // 
            this.btnAra.Location = new System.Drawing.Point(688, 160);
            this.btnAra.Name = "btnAra";
            this.btnAra.Size = new System.Drawing.Size(100, 30);
            this.btnAra.TabIndex = 9;
            this.btnAra.Text = "Ara";
            this.btnAra.UseVisualStyleBackColor = true;
            this.btnAra.Click += new System.EventHandler(this.btnAra_Click);
            // 
            // txtAra
            // 
            this.txtAra.Location = new System.Drawing.Point(400, 165);
            this.txtAra.Name = "txtAra";
            this.txtAra.Size = new System.Drawing.Size(282, 22);
            this.txtAra.TabIndex = 10;
            this.txtAra.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtAra_KeyDown);
            // 
            // lblGorevAdi
            // 
            this.lblGorevAdi.AutoSize = true;
            this.lblGorevAdi.Location = new System.Drawing.Point(12, 23);
            this.lblGorevAdi.Name = "lblGorevAdi";
            this.lblGorevAdi.Size = new System.Drawing.Size(72, 16);
            this.lblGorevAdi.TabIndex = 11;
            this.lblGorevAdi.Text = "Görev Adı:";
            // 
            // lblGorevTarihi
            // 
            this.lblGorevTarihi.AutoSize = true;
            this.lblGorevTarihi.Location = new System.Drawing.Point(12, 63);
            this.lblGorevTarihi.Name = "lblGorevTarihi";
            this.lblGorevTarihi.Size = new System.Drawing.Size(85, 16);
            this.lblGorevTarihi.TabIndex = 12;
            this.lblGorevTarihi.Text = "Görev Tarihi:";
            // 
            // lblGorevTuru
            // 
            this.lblGorevTuru.AutoSize = true;
            this.lblGorevTuru.Location = new System.Drawing.Point(12, 103);
            this.lblGorevTuru.Name = "lblGorevTuru";
            this.lblGorevTuru.Size = new System.Drawing.Size(78, 16);
            this.lblGorevTuru.TabIndex = 13;
            this.lblGorevTuru.Text = "Görev Türü:";
            // 
            // lblGorevDurumu
            // 
            this.lblGorevDurumu.AutoSize = true;
            this.lblGorevDurumu.Location = new System.Drawing.Point(12, 143);
            this.lblGorevDurumu.Name = "lblGorevDurumu";
            this.lblGorevDurumu.Size = new System.Drawing.Size(100, 16);
            this.lblGorevDurumu.TabIndex = 14;
            this.lblGorevDurumu.Text = "Görev Durumu:";
            // 
            // lblAracId
            // 
            this.lblAracId.AutoSize = true;
            this.lblAracId.Location = new System.Drawing.Point(12, 183);
            this.lblAracId.Name = "lblAracId";
            this.lblAracId.Size = new System.Drawing.Size(60, 16);
            this.lblAracId.TabIndex = 15;
            this.lblAracId.Text = "Uzay Aracı:";
            // 
            // lblAra
            // 
            this.lblAra.AutoSize = true;
            this.lblAra.Location = new System.Drawing.Point(350, 168);
            this.lblAra.Name = "lblAra";
            this.lblAra.Size = new System.Drawing.Size(35, 16);
            this.lblAra.TabIndex = 16;
            this.lblAra.Text = "Ara:";
            // 
            // FrmGorev
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 512);
            this.Controls.Add(this.lblAra);
            this.Controls.Add(this.lblAracId);
            this.Controls.Add(this.lblGorevDurumu);
            this.Controls.Add(this.lblGorevTuru);
            this.Controls.Add(this.lblGorevTarihi);
            this.Controls.Add(this.lblGorevAdi);
            this.Controls.Add(this.txtAra);
            this.Controls.Add(this.btnAra);
            this.Controls.Add(this.btnSil);
            this.Controls.Add(this.btnGuncelle);
            this.Controls.Add(this.btnEkle);
            this.Controls.Add(this.cmbAracId);
            this.Controls.Add(this.cmbGorevDurumu);
            this.Controls.Add(this.txtGorevTuru);
            this.Controls.Add(this.dtpGorevTarihi);
            this.Controls.Add(this.txtGorevAdi);
            this.Controls.Add(this.dgvGorev);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FrmGorev";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Görev Yönetimi";
            ((System.ComponentModel.ISupportInitialize)(this.dgvGorev)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.DataGridView dgvGorev;
        private System.Windows.Forms.TextBox txtGorevAdi;
        private System.Windows.Forms.DateTimePicker dtpGorevTarihi;
        private System.Windows.Forms.TextBox txtGorevTuru;
        private System.Windows.Forms.ComboBox cmbGorevDurumu;
        private System.Windows.Forms.ComboBox cmbAracId;
        private System.Windows.Forms.Button btnEkle;
        private System.Windows.Forms.Button btnGuncelle;
        private System.Windows.Forms.Button btnSil;
        private System.Windows.Forms.Button btnAra;
        private System.Windows.Forms.TextBox txtAra;
        private System.Windows.Forms.Label lblGorevAdi;
        private System.Windows.Forms.Label lblGorevTarihi;
        private System.Windows.Forms.Label lblGorevTuru;
        private System.Windows.Forms.Label lblGorevDurumu;
        private System.Windows.Forms.Label lblAracId;
        private System.Windows.Forms.Label lblAra;
    }
}

