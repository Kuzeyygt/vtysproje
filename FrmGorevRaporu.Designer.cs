namespace aedbc
{
    partial class FrmGorevRaporu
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
            this.dgvGorevRaporu = new System.Windows.Forms.DataGridView();
            this.cmbGorevId = new System.Windows.Forms.ComboBox();
            this.dtpRaporTarihi = new System.Windows.Forms.DateTimePicker();
            this.txtRaporDetayi = new System.Windows.Forms.TextBox();
            this.btnEkle = new System.Windows.Forms.Button();
            this.btnSil = new System.Windows.Forms.Button();
            this.lblGorevId = new System.Windows.Forms.Label();
            this.lblRaporTarihi = new System.Windows.Forms.Label();
            this.lblRaporDetayi = new System.Windows.Forms.Label();
            this.lblBilgi = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvGorevRaporu)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvGorevRaporu
            // 
            this.dgvGorevRaporu.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvGorevRaporu.Location = new System.Drawing.Point(12, 200);
            this.dgvGorevRaporu.Name = "dgvGorevRaporu";
            this.dgvGorevRaporu.RowHeadersWidth = 51;
            this.dgvGorevRaporu.RowTemplate.Height = 24;
            this.dgvGorevRaporu.Size = new System.Drawing.Size(776, 300);
            this.dgvGorevRaporu.TabIndex = 0;
            this.dgvGorevRaporu.SelectionChanged += new System.EventHandler(this.dgvGorevRaporu_SelectionChanged);
            // 
            // cmbGorevId
            // 
            this.cmbGorevId.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbGorevId.FormattingEnabled = true;
            this.cmbGorevId.Location = new System.Drawing.Point(120, 20);
            this.cmbGorevId.Name = "cmbGorevId";
            this.cmbGorevId.Size = new System.Drawing.Size(300, 24);
            this.cmbGorevId.TabIndex = 1;
            // 
            // dtpRaporTarihi
            // 
            this.dtpRaporTarihi.Location = new System.Drawing.Point(120, 60);
            this.dtpRaporTarihi.Name = "dtpRaporTarihi";
            this.dtpRaporTarihi.Size = new System.Drawing.Size(300, 22);
            this.dtpRaporTarihi.TabIndex = 2;
            // 
            // txtRaporDetayi
            // 
            this.txtRaporDetayi.Location = new System.Drawing.Point(120, 100);
            this.txtRaporDetayi.Multiline = true;
            this.txtRaporDetayi.Name = "txtRaporDetayi";
            this.txtRaporDetayi.Size = new System.Drawing.Size(300, 80);
            this.txtRaporDetayi.TabIndex = 3;
            // 
            // btnEkle
            // 
            this.btnEkle.Location = new System.Drawing.Point(500, 20);
            this.btnEkle.Name = "btnEkle";
            this.btnEkle.Size = new System.Drawing.Size(150, 50);
            this.btnEkle.TabIndex = 4;
            this.btnEkle.Text = "Ekle (Trigger Kontrolü)";
            this.btnEkle.UseVisualStyleBackColor = true;
            this.btnEkle.Click += new System.EventHandler(this.btnEkle_Click);
            // 
            // btnSil
            // 
            this.btnSil.Location = new System.Drawing.Point(500, 80);
            this.btnSil.Name = "btnSil";
            this.btnSil.Size = new System.Drawing.Size(150, 50);
            this.btnSil.TabIndex = 5;
            this.btnSil.Text = "Sil";
            this.btnSil.UseVisualStyleBackColor = true;
            this.btnSil.Click += new System.EventHandler(this.btnSil_Click);
            // 
            // lblGorevId
            // 
            this.lblGorevId.AutoSize = true;
            this.lblGorevId.Location = new System.Drawing.Point(12, 23);
            this.lblGorevId.Name = "lblGorevId";
            this.lblGorevId.Size = new System.Drawing.Size(45, 16);
            this.lblGorevId.TabIndex = 6;
            this.lblGorevId.Text = "Görev:";
            // 
            // lblRaporTarihi
            // 
            this.lblRaporTarihi.AutoSize = true;
            this.lblRaporTarihi.Location = new System.Drawing.Point(12, 65);
            this.lblRaporTarihi.Name = "lblRaporTarihi";
            this.lblRaporTarihi.Size = new System.Drawing.Size(85, 16);
            this.lblRaporTarihi.TabIndex = 7;
            this.lblRaporTarihi.Text = "Rapor Tarihi:";
            // 
            // lblRaporDetayi
            // 
            this.lblRaporDetayi.AutoSize = true;
            this.lblRaporDetayi.Location = new System.Drawing.Point(12, 103);
            this.lblRaporDetayi.Name = "lblRaporDetayi";
            this.lblRaporDetayi.Size = new System.Drawing.Size(85, 16);
            this.lblRaporDetayi.TabIndex = 8;
            this.lblRaporDetayi.Text = "Rapor Detayı:";
            // 
            // lblBilgi
            // 
            this.lblBilgi.AutoSize = true;
            this.lblBilgi.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblBilgi.ForeColor = System.Drawing.Color.DarkBlue;
            this.lblBilgi.Location = new System.Drawing.Point(120, 185);
            this.lblBilgi.Name = "lblBilgi";
            this.lblBilgi.Size = new System.Drawing.Size(400, 17);
            this.lblBilgi.TabIndex = 9;
            this.lblBilgi.Text = "Not: Her görevin sadece bir raporu olabilir. Trigger otomatik kontrol eder.";
            // 
            // FrmGorevRaporu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 512);
            this.Controls.Add(this.lblBilgi);
            this.Controls.Add(this.lblRaporDetayi);
            this.Controls.Add(this.lblRaporTarihi);
            this.Controls.Add(this.lblGorevId);
            this.Controls.Add(this.btnSil);
            this.Controls.Add(this.btnEkle);
            this.Controls.Add(this.txtRaporDetayi);
            this.Controls.Add(this.dtpRaporTarihi);
            this.Controls.Add(this.cmbGorevId);
            this.Controls.Add(this.dgvGorevRaporu);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FrmGorevRaporu";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Görev Raporu Yönetimi";
            ((System.ComponentModel.ISupportInitialize)(this.dgvGorevRaporu)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.DataGridView dgvGorevRaporu;
        private System.Windows.Forms.ComboBox cmbGorevId;
        private System.Windows.Forms.DateTimePicker dtpRaporTarihi;
        private System.Windows.Forms.TextBox txtRaporDetayi;
        private System.Windows.Forms.Button btnEkle;
        private System.Windows.Forms.Button btnSil;
        private System.Windows.Forms.Label lblGorevId;
        private System.Windows.Forms.Label lblRaporTarihi;
        private System.Windows.Forms.Label lblRaporDetayi;
        private System.Windows.Forms.Label lblBilgi;
    }
}

