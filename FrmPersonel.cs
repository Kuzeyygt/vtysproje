using System;
using System.Data;
using System.Windows.Forms;
using Npgsql;

namespace aedbc
{
    public partial class FrmPersonel : Form
    {
        public FrmPersonel()
        {
            InitializeComponent();
            LoadPersonel();
        }

        private void LoadPersonel()
        {
            try
            {
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    string query = @"SELECT p.personel_id, p.ad, p.soyad, p.pozisyon, p.ise_giris_tarihi 
                                   FROM PERSONEL p 
                                   ORDER BY p.personel_id";
                    NpgsqlDataAdapter da = new NpgsqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvPersonel.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtAd.Text) || string.IsNullOrWhiteSpace(txtSoyad.Text))
                {
                    MessageBox.Show("Ad ve Soyad alanları zorunludur!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (cmbPozisyon.SelectedIndex == -1)
                {
                    MessageBox.Show("Pozisyon seçiniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    string query = @"INSERT INTO PERSONEL (ad, soyad, pozisyon, ise_giris_tarihi) 
                                   VALUES (@ad, @soyad, @pozisyon, @ise_giris_tarihi)";
                    
                    using (var cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@ad", txtAd.Text.Trim());
                        cmd.Parameters.AddWithValue("@soyad", txtSoyad.Text.Trim());
                        cmd.Parameters.AddWithValue("@pozisyon", cmbPozisyon.SelectedItem.ToString());
                        cmd.Parameters.AddWithValue("@ise_giris_tarihi", dtpIseGiris.Value.Date);
                        
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Personel başarıyla eklendi! (Trigger otomatik olarak alt tabloya ekleme yapacak)", 
                                      "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        
                        ClearFields();
                        LoadPersonel();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvPersonel.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Güncellemek için bir kayıt seçiniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int personelId = Convert.ToInt32(dgvPersonel.SelectedRows[0].Cells["personel_id"].Value);

                if (string.IsNullOrWhiteSpace(txtAd.Text) || string.IsNullOrWhiteSpace(txtSoyad.Text))
                {
                    MessageBox.Show("Ad ve Soyad alanları zorunludur!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    string query = @"UPDATE PERSONEL 
                                   SET ad = @ad, soyad = @soyad, pozisyon = @pozisyon, ise_giris_tarihi = @ise_giris_tarihi 
                                   WHERE personel_id = @personel_id";
                    
                    using (var cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@ad", txtAd.Text.Trim());
                        cmd.Parameters.AddWithValue("@soyad", txtSoyad.Text.Trim());
                        cmd.Parameters.AddWithValue("@pozisyon", cmbPozisyon.SelectedItem.ToString());
                        cmd.Parameters.AddWithValue("@ise_giris_tarihi", dtpIseGiris.Value.Date);
                        cmd.Parameters.AddWithValue("@personel_id", personelId);
                        
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Personel başarıyla güncellendi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        
                        ClearFields();
                        LoadPersonel();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvPersonel.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Silmek için bir kayıt seçiniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var result = MessageBox.Show("Bu personeli silmek istediğinize emin misiniz?", 
                                           "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result != DialogResult.Yes) return;

                int personelId = Convert.ToInt32(dgvPersonel.SelectedRows[0].Cells["personel_id"].Value);

                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    string query = "DELETE FROM PERSONEL WHERE personel_id = @personel_id";
                    
                    using (var cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@personel_id", personelId);
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Personel başarıyla silindi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        
                        ClearFields();
                        LoadPersonel();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAra_Click(object sender, EventArgs e)
        {
            try
            {
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    string query;
                    NpgsqlCommand cmd;
                    
                    if (string.IsNullOrWhiteSpace(txtAra.Text))
                    {
                        // Arama kutusu boşsa tüm kayıtları göster
                        query = @"SELECT p.personel_id, p.ad, p.soyad, p.pozisyon, p.ise_giris_tarihi 
                                 FROM PERSONEL p 
                                 ORDER BY p.personel_id";
                        cmd = new NpgsqlCommand(query, conn);
                    }
                    else
                    {
                        // Arama yap
                        query = @"SELECT p.personel_id, p.ad, p.soyad, p.pozisyon, p.ise_giris_tarihi 
                                 FROM PERSONEL p 
                                 WHERE p.ad ILIKE @arama 
                                    OR p.soyad ILIKE @arama 
                                    OR p.pozisyon ILIKE @arama 
                                 ORDER BY p.personel_id";
                        cmd = new NpgsqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@arama", "%" + txtAra.Text.Trim() + "%");
                    }
                    
                    NpgsqlDataAdapter da = new NpgsqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvPersonel.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtAra_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnAra_Click(sender, e);
            }
        }

        private void dgvPersonel_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvPersonel.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dgvPersonel.SelectedRows[0];
                txtAd.Text = row.Cells["ad"].Value?.ToString() ?? "";
                txtSoyad.Text = row.Cells["soyad"].Value?.ToString() ?? "";
                cmbPozisyon.Text = row.Cells["pozisyon"].Value?.ToString() ?? "";
                if (row.Cells["ise_giris_tarihi"].Value != null)
                {
                    dtpIseGiris.Value = Convert.ToDateTime(row.Cells["ise_giris_tarihi"].Value);
                }
            }
        }

        private void ClearFields()
        {
            txtAd.Clear();
            txtSoyad.Clear();
            cmbPozisyon.SelectedIndex = -1;
            dtpIseGiris.Value = DateTime.Now;
        }
    }
}

