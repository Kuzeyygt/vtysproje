namespace aedbc
{
    partial class FrmPerformans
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
            this.dgvPerformans = new System.Windows.Forms.DataGridView();
            this.cmbPersonelId = new System.Windows.Forms.ComboBox();
            this.txtGorevSayisi = new System.Windows.Forms.TextBox();
            this.txtBasariOrani = new System.Windows.Forms.TextBox();
            this.btnGuncelle = new System.Windows.Forms.Button();
            this.btnAra = new System.Windows.Forms.Button();
            this.txtAra = new System.Windows.Forms.TextBox();
            this.lblPersonelId = new System.Windows.Forms.Label();
            this.lblGorevSayisi = new System.Windows.Forms.Label();
            this.lblBasariOrani = new System.Windows.Forms.Label();
            this.lblAra = new System.Windows.Forms.Label();
            this.lblBilgi = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPerformans)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvPerformans
            // 
            this.dgvPerformans.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPerformans.Location = new System.Drawing.Point(12, 200);
            this.dgvPerformans.Name = "dgvPerformans";
            this.dgvPerformans.RowHeadersWidth = 51;
            this.dgvPerformans.RowTemplate.Height = 24;
            this.dgvPerformans.Size = new System.Drawing.Size(776, 300);
            this.dgvPerformans.TabIndex = 0;
            this.dgvPerformans.SelectionChanged += new System.EventHandler(this.dgvPerformans_SelectionChanged);
            // 
            // cmbPersonelId
            // 
            this.cmbPersonelId.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPersonelId.FormattingEnabled = true;
            this.cmbPersonelId.Location = new System.Drawing.Point(120, 20);
            this.cmbPersonelId.Name = "cmbPersonelId";
            this.cmbPersonelId.Size = new System.Drawing.Size(200, 24);
            this.cmbPersonelId.TabIndex = 1;
            this.cmbPersonelId.SelectedIndexChanged += new System.EventHandler(this.cmbPersonelId_SelectedIndexChanged);
            // 
            // txtGorevSayisi
            // 
            this.txtGorevSayisi.Enabled = false;
            this.txtGorevSayisi.Location = new System.Drawing.Point(120, 60);
            this.txtGorevSayisi.Name = "txtGorevSayisi";
            this.txtGorevSayisi.ReadOnly = true;
            this.txtGorevSayisi.Size = new System.Drawing.Size(200, 22);
            this.txtGorevSayisi.TabIndex = 2;
            // 
            // txtBasariOrani
            // 
            this.txtBasariOrani.Enabled = false;
            this.txtBasariOrani.Location = new System.Drawing.Point(120, 100);
            this.txtBasariOrani.Name = "txtBasariOrani";
            this.txtBasariOrani.ReadOnly = true;
            this.txtBasariOrani.Size = new System.Drawing.Size(200, 22);
            this.txtBasariOrani.TabIndex = 3;
            // 
            // btnGuncelle
            // 
            this.btnGuncelle.BackColor = System.Drawing.Color.LightGreen;
            this.btnGuncelle.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnGuncelle.Location = new System.Drawing.Point(400, 20);
            this.btnGuncelle.Name = "btnGuncelle";
            this.btnGuncelle.Size = new System.Drawing.Size(200, 80);
            this.btnGuncelle.TabIndex = 4;
            this.btnGuncelle.Text = "Performansı Güncelle (Procedure)";
            this.btnGuncelle.UseVisualStyleBackColor = false;
            this.btnGuncelle.Click += new System.EventHandler(this.btnGuncelle_Click);
            // 
            // btnAra
            // 
            this.btnAra.Location = new System.Drawing.Point(688, 160);
            this.btnAra.Name = "btnAra";
            this.btnAra.Size = new System.Drawing.Size(100, 30);
            this.btnAra.TabIndex = 5;
            this.btnAra.Text = "Ara";
            this.btnAra.UseVisualStyleBackColor = true;
            this.btnAra.Click += new System.EventHandler(this.btnAra_Click);
            // 
            // txtAra
            // 
            this.txtAra.Location = new System.Drawing.Point(120, 165);
            this.txtAra.Name = "txtAra";
            this.txtAra.Size = new System.Drawing.Size(562, 22);
            this.txtAra.TabIndex = 6;
            this.txtAra.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtAra_KeyDown);
            // 
            // lblPersonelId
            // 
            this.lblPersonelId.AutoSize = true;
            this.lblPersonelId.Location = new System.Drawing.Point(12, 23);
            this.lblPersonelId.Name = "lblPersonelId";
            this.lblPersonelId.Size = new System.Drawing.Size(62, 16);
            this.lblPersonelId.TabIndex = 7;
            this.lblPersonelId.Text = "Personel:";
            // 
            // lblGorevSayisi
            // 
            this.lblGorevSayisi.AutoSize = true;
            this.lblGorevSayisi.Location = new System.Drawing.Point(12, 63);
            this.lblGorevSayisi.Name = "lblGorevSayisi";
            this.lblGorevSayisi.Size = new System.Drawing.Size(85, 16);
            this.lblGorevSayisi.TabIndex = 8;
            this.lblGorevSayisi.Text = "Görev Sayısı:";
            // 
            // lblBasariOrani
            // 
            this.lblBasariOrani.AutoSize = true;
            this.lblBasariOrani.Location = new System.Drawing.Point(12, 103);
            this.lblBasariOrani.Name = "lblBasariOrani";
            this.lblBasariOrani.Size = new System.Drawing.Size(88, 16);
            this.lblBasariOrani.TabIndex = 9;
            this.lblBasariOrani.Text = "Başarı Oranı:";
            // 
            // lblAra
            // 
            this.lblAra.AutoSize = true;
            this.lblAra.Location = new System.Drawing.Point(12, 168);
            this.lblAra.Name = "lblAra";
            this.lblAra.Size = new System.Drawing.Size(35, 16);
            this.lblAra.TabIndex = 10;
            this.lblAra.Text = "Ara:";
            // 
            // lblBilgi
            // 
            this.lblBilgi.AutoSize = true;
            this.lblBilgi.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblBilgi.ForeColor = System.Drawing.Color.DarkBlue;
            this.lblBilgi.Location = new System.Drawing.Point(120, 130);
            this.lblBilgi.Name = "lblBilgi";
            this.lblBilgi.Size = new System.Drawing.Size(400, 17);
            this.lblBilgi.TabIndex = 11;
            this.lblBilgi.Text = "Not: Performans bilgileri personelin görevlerine göre otomatik hesaplanır.";
            // 
            // FrmPerformans
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 512);
            this.Controls.Add(this.lblBilgi);
            this.Controls.Add(this.lblAra);
            this.Controls.Add(this.lblBasariOrani);
            this.Controls.Add(this.lblGorevSayisi);
            this.Controls.Add(this.lblPersonelId);
            this.Controls.Add(this.txtAra);
            this.Controls.Add(this.btnAra);
            this.Controls.Add(this.btnGuncelle);
            this.Controls.Add(this.txtBasariOrani);
            this.Controls.Add(this.txtGorevSayisi);
            this.Controls.Add(this.cmbPersonelId);
            this.Controls.Add(this.dgvPerformans);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FrmPerformans";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Performans Yönetimi";
            ((System.ComponentModel.ISupportInitialize)(this.dgvPerformans)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.DataGridView dgvPerformans;
        private System.Windows.Forms.ComboBox cmbPersonelId;
        private System.Windows.Forms.TextBox txtGorevSayisi;
        private System.Windows.Forms.TextBox txtBasariOrani;
        private System.Windows.Forms.Button btnGuncelle;
        private System.Windows.Forms.Button btnAra;
        private System.Windows.Forms.TextBox txtAra;
        private System.Windows.Forms.Label lblPersonelId;
        private System.Windows.Forms.Label lblGorevSayisi;
        private System.Windows.Forms.Label lblBasariOrani;
        private System.Windows.Forms.Label lblAra;
        private System.Windows.Forms.Label lblBilgi;
    }
}

