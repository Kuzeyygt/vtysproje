namespace aedbc
{
    partial class FrmMalzeme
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
            this.dgvMalzeme = new System.Windows.Forms.DataGridView();
            this.txtStokMiktari = new System.Windows.Forms.TextBox();
            this.txtKritikStok = new System.Windows.Forms.TextBox();
            this.cmbDepoId = new System.Windows.Forms.ComboBox();
            this.btnEkle = new System.Windows.Forms.Button();
            this.btnGuncelle = new System.Windows.Forms.Button();
            this.btnSil = new System.Windows.Forms.Button();
            this.btnKritikMalzeme = new System.Windows.Forms.Button();
            this.btnAra = new System.Windows.Forms.Button();
            this.txtAra = new System.Windows.Forms.TextBox();
            this.lblStokMiktari = new System.Windows.Forms.Label();
            this.lblKritikStok = new System.Windows.Forms.Label();
            this.lblDepoId = new System.Windows.Forms.Label();
            this.lblAra = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMalzeme)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvMalzeme
            // 
            this.dgvMalzeme.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMalzeme.Location = new System.Drawing.Point(12, 200);
            this.dgvMalzeme.Name = "dgvMalzeme";
            this.dgvMalzeme.RowHeadersWidth = 51;
            this.dgvMalzeme.RowTemplate.Height = 24;
            this.dgvMalzeme.Size = new System.Drawing.Size(776, 300);
            this.dgvMalzeme.TabIndex = 0;
            this.dgvMalzeme.SelectionChanged += new System.EventHandler(this.dgvMalzeme_SelectionChanged);
            // 
            // txtStokMiktari
            // 
            this.txtStokMiktari.Location = new System.Drawing.Point(120, 20);
            this.txtStokMiktari.Name = "txtStokMiktari";
            this.txtStokMiktari.Size = new System.Drawing.Size(200, 22);
            this.txtStokMiktari.TabIndex = 1;
            // 
            // txtKritikStok
            // 
            this.txtKritikStok.Location = new System.Drawing.Point(120, 60);
            this.txtKritikStok.Name = "txtKritikStok";
            this.txtKritikStok.Size = new System.Drawing.Size(200, 22);
            this.txtKritikStok.TabIndex = 2;
            // 
            // cmbDepoId
            // 
            this.cmbDepoId.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDepoId.FormattingEnabled = true;
            this.cmbDepoId.Location = new System.Drawing.Point(120, 100);
            this.cmbDepoId.Name = "cmbDepoId";
            this.cmbDepoId.Size = new System.Drawing.Size(200, 24);
            this.cmbDepoId.TabIndex = 3;
            // 
            // btnEkle
            // 
            this.btnEkle.Location = new System.Drawing.Point(400, 20);
            this.btnEkle.Name = "btnEkle";
            this.btnEkle.Size = new System.Drawing.Size(100, 35);
            this.btnEkle.TabIndex = 4;
            this.btnEkle.Text = "Ekle";
            this.btnEkle.UseVisualStyleBackColor = true;
            this.btnEkle.Click += new System.EventHandler(this.btnEkle_Click);
            // 
            // btnGuncelle
            // 
            this.btnGuncelle.Location = new System.Drawing.Point(400, 65);
            this.btnGuncelle.Name = "btnGuncelle";
            this.btnGuncelle.Size = new System.Drawing.Size(100, 35);
            this.btnGuncelle.TabIndex = 5;
            this.btnGuncelle.Text = "Güncelle";
            this.btnGuncelle.UseVisualStyleBackColor = true;
            this.btnGuncelle.Click += new System.EventHandler(this.btnGuncelle_Click);
            // 
            // btnSil
            // 
            this.btnSil.Location = new System.Drawing.Point(400, 110);
            this.btnSil.Name = "btnSil";
            this.btnSil.Size = new System.Drawing.Size(100, 35);
            this.btnSil.TabIndex = 6;
            this.btnSil.Text = "Sil";
            this.btnSil.UseVisualStyleBackColor = true;
            this.btnSil.Click += new System.EventHandler(this.btnSil_Click);
            // 
            // btnKritikMalzeme
            // 
            this.btnKritikMalzeme.BackColor = System.Drawing.Color.Orange;
            this.btnKritikMalzeme.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnKritikMalzeme.Location = new System.Drawing.Point(550, 20);
            this.btnKritikMalzeme.Name = "btnKritikMalzeme";
            this.btnKritikMalzeme.Size = new System.Drawing.Size(200, 50);
            this.btnKritikMalzeme.TabIndex = 7;
            this.btnKritikMalzeme.Text = "Kritik Malzemeleri Göster (Fonksiyon)";
            this.btnKritikMalzeme.UseVisualStyleBackColor = false;
            this.btnKritikMalzeme.Click += new System.EventHandler(this.btnKritikMalzeme_Click);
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
            // lblStokMiktari
            // 
            this.lblStokMiktari.AutoSize = true;
            this.lblStokMiktari.Location = new System.Drawing.Point(12, 23);
            this.lblStokMiktari.Name = "lblStokMiktari";
            this.lblStokMiktari.Size = new System.Drawing.Size(85, 16);
            this.lblStokMiktari.TabIndex = 10;
            this.lblStokMiktari.Text = "Stok Miktarı:";
            // 
            // lblKritikStok
            // 
            this.lblKritikStok.AutoSize = true;
            this.lblKritikStok.Location = new System.Drawing.Point(12, 63);
            this.lblKritikStok.Name = "lblKritikStok";
            this.lblKritikStok.Size = new System.Drawing.Size(120, 16);
            this.lblKritikStok.TabIndex = 11;
            this.lblKritikStok.Text = "Kritik Stok Seviyesi:";
            // 
            // lblDepoId
            // 
            this.lblDepoId.AutoSize = true;
            this.lblDepoId.Location = new System.Drawing.Point(12, 103);
            this.lblDepoId.Name = "lblDepoId";
            this.lblDepoId.Size = new System.Drawing.Size(45, 16);
            this.lblDepoId.TabIndex = 12;
            this.lblDepoId.Text = "Depo:";
            // 
            // lblAra
            // 
            this.lblAra.AutoSize = true;
            this.lblAra.Location = new System.Drawing.Point(12, 168);
            this.lblAra.Name = "lblAra";
            this.lblAra.Size = new System.Drawing.Size(35, 16);
            this.lblAra.TabIndex = 13;
            this.lblAra.Text = "Ara:";
            // 
            // FrmMalzeme
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 512);
            this.Controls.Add(this.lblAra);
            this.Controls.Add(this.lblDepoId);
            this.Controls.Add(this.lblKritikStok);
            this.Controls.Add(this.lblStokMiktari);
            this.Controls.Add(this.txtAra);
            this.Controls.Add(this.btnAra);
            this.Controls.Add(this.btnKritikMalzeme);
            this.Controls.Add(this.btnSil);
            this.Controls.Add(this.btnGuncelle);
            this.Controls.Add(this.btnEkle);
            this.Controls.Add(this.cmbDepoId);
            this.Controls.Add(this.txtKritikStok);
            this.Controls.Add(this.txtStokMiktari);
            this.Controls.Add(this.dgvMalzeme);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FrmMalzeme";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Malzeme Yönetimi";
            ((System.ComponentModel.ISupportInitialize)(this.dgvMalzeme)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.DataGridView dgvMalzeme;
        private System.Windows.Forms.TextBox txtStokMiktari;
        private System.Windows.Forms.TextBox txtKritikStok;
        private System.Windows.Forms.ComboBox cmbDepoId;
        private System.Windows.Forms.Button btnEkle;
        private System.Windows.Forms.Button btnGuncelle;
        private System.Windows.Forms.Button btnSil;
        private System.Windows.Forms.Button btnKritikMalzeme;
        private System.Windows.Forms.Button btnAra;
        private System.Windows.Forms.TextBox txtAra;
        private System.Windows.Forms.Label lblStokMiktari;
        private System.Windows.Forms.Label lblKritikStok;
        private System.Windows.Forms.Label lblDepoId;
        private System.Windows.Forms.Label lblAra;
    }
}

