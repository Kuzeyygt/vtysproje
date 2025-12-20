namespace aedbc
{
    partial class FrmAracBakim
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
            this.dgvAracBakim = new System.Windows.Forms.DataGridView();
            this.cmbAracId = new System.Windows.Forms.ComboBox();
            this.cmbBakimDurumu = new System.Windows.Forms.ComboBox();
            this.dtpBakimTarihi = new System.Windows.Forms.DateTimePicker();
            this.btnEkle = new System.Windows.Forms.Button();
            this.btnSil = new System.Windows.Forms.Button();
            this.lblAracId = new System.Windows.Forms.Label();
            this.lblBakimDurumu = new System.Windows.Forms.Label();
            this.lblBakimTarihi = new System.Windows.Forms.Label();
            this.lblBilgi = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAracBakim)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvAracBakim
            // 
            this.dgvAracBakim.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAracBakim.Location = new System.Drawing.Point(12, 200);
            this.dgvAracBakim.Name = "dgvAracBakim";
            this.dgvAracBakim.RowHeadersWidth = 51;
            this.dgvAracBakim.RowTemplate.Height = 24;
            this.dgvAracBakim.Size = new System.Drawing.Size(776, 300);
            this.dgvAracBakim.TabIndex = 0;
            this.dgvAracBakim.SelectionChanged += new System.EventHandler(this.dgvAracBakim_SelectionChanged);
            // 
            // cmbAracId
            // 
            this.cmbAracId.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbAracId.FormattingEnabled = true;
            this.cmbAracId.Location = new System.Drawing.Point(120, 20);
            this.cmbAracId.Name = "cmbAracId";
            this.cmbAracId.Size = new System.Drawing.Size(300, 24);
            this.cmbAracId.TabIndex = 1;
            // 
            // cmbBakimDurumu
            // 
            this.cmbBakimDurumu.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbBakimDurumu.FormattingEnabled = true;
            this.cmbBakimDurumu.Items.AddRange(new object[] {
            "Yapıldı",
            "Gerekiyor"});
            this.cmbBakimDurumu.Location = new System.Drawing.Point(120, 60);
            this.cmbBakimDurumu.Name = "cmbBakimDurumu";
            this.cmbBakimDurumu.Size = new System.Drawing.Size(300, 24);
            this.cmbBakimDurumu.TabIndex = 2;
            // 
            // dtpBakimTarihi
            // 
            this.dtpBakimTarihi.Location = new System.Drawing.Point(120, 100);
            this.dtpBakimTarihi.Name = "dtpBakimTarihi";
            this.dtpBakimTarihi.Size = new System.Drawing.Size(300, 22);
            this.dtpBakimTarihi.TabIndex = 3;
            // 
            // btnEkle
            // 
            this.btnEkle.BackColor = System.Drawing.Color.LightBlue;
            this.btnEkle.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnEkle.Location = new System.Drawing.Point(500, 20);
            this.btnEkle.Name = "btnEkle";
            this.btnEkle.Size = new System.Drawing.Size(200, 70);
            this.btnEkle.TabIndex = 4;
            this.btnEkle.Text = "Ekle (Trigger Otomatik Günceller)";
            this.btnEkle.UseVisualStyleBackColor = false;
            this.btnEkle.Click += new System.EventHandler(this.btnEkle_Click);
            // 
            // btnSil
            // 
            this.btnSil.Location = new System.Drawing.Point(500, 100);
            this.btnSil.Name = "btnSil";
            this.btnSil.Size = new System.Drawing.Size(200, 50);
            this.btnSil.TabIndex = 5;
            this.btnSil.Text = "Sil";
            this.btnSil.UseVisualStyleBackColor = true;
            this.btnSil.Click += new System.EventHandler(this.btnSil_Click);
            // 
            // lblAracId
            // 
            this.lblAracId.AutoSize = true;
            this.lblAracId.Location = new System.Drawing.Point(12, 23);
            this.lblAracId.Name = "lblAracId";
            this.lblAracId.Size = new System.Drawing.Size(75, 16);
            this.lblAracId.TabIndex = 6;
            this.lblAracId.Text = "Uzay Aracı:";
            // 
            // lblBakimDurumu
            // 
            this.lblBakimDurumu.AutoSize = true;
            this.lblBakimDurumu.Location = new System.Drawing.Point(12, 63);
            this.lblBakimDurumu.Name = "lblBakimDurumu";
            this.lblBakimDurumu.Size = new System.Drawing.Size(97, 16);
            this.lblBakimDurumu.TabIndex = 7;
            this.lblBakimDurumu.Text = "Bakım Durumu:";
            // 
            // lblBakimTarihi
            // 
            this.lblBakimTarihi.AutoSize = true;
            this.lblBakimTarihi.Location = new System.Drawing.Point(12, 105);
            this.lblBakimTarihi.Name = "lblBakimTarihi";
            this.lblBakimTarihi.Size = new System.Drawing.Size(85, 16);
            this.lblBakimTarihi.TabIndex = 8;
            this.lblBakimTarihi.Text = "Bakım Tarihi:";
            // 
            // lblBilgi
            // 
            this.lblBilgi.AutoSize = true;
            this.lblBilgi.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblBilgi.ForeColor = System.Drawing.Color.DarkBlue;
            this.lblBilgi.Location = new System.Drawing.Point(120, 130);
            this.lblBilgi.Name = "lblBilgi";
            this.lblBilgi.Size = new System.Drawing.Size(633, 17);
            this.lblBilgi.TabIndex = 9;
            this.lblBilgi.Text = "Not: Bakım eklendiğinde trigger otomatik olarak uzay aracının durumunu ve bakım t" +
    "arihini günceller.";
            // 
            // FrmAracBakim
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 512);
            this.Controls.Add(this.lblBilgi);
            this.Controls.Add(this.lblBakimTarihi);
            this.Controls.Add(this.lblBakimDurumu);
            this.Controls.Add(this.lblAracId);
            this.Controls.Add(this.btnSil);
            this.Controls.Add(this.btnEkle);
            this.Controls.Add(this.dtpBakimTarihi);
            this.Controls.Add(this.cmbBakimDurumu);
            this.Controls.Add(this.cmbAracId);
            this.Controls.Add(this.dgvAracBakim);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FrmAracBakim";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Araç Bakım Yönetimi";
            this.Load += new System.EventHandler(this.FrmAracBakim_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvAracBakim)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.DataGridView dgvAracBakim;
        private System.Windows.Forms.ComboBox cmbAracId;
        private System.Windows.Forms.ComboBox cmbBakimDurumu;
        private System.Windows.Forms.DateTimePicker dtpBakimTarihi;
        private System.Windows.Forms.Button btnEkle;
        private System.Windows.Forms.Button btnSil;
        private System.Windows.Forms.Label lblAracId;
        private System.Windows.Forms.Label lblBakimDurumu;
        private System.Windows.Forms.Label lblBakimTarihi;
        private System.Windows.Forms.Label lblBilgi;
    }
}

