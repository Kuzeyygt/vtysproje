using System;
using System.Data;
using System.Windows.Forms;
using Npgsql;

namespace aedbc
{
    public partial class FrmUzayAraci : Form
    {
        public FrmUzayAraci()
        {
            InitializeComponent();
            LoadUzayAraci();
        }

        private void LoadUzayAraci()
        {
            try
            {
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    string query = "SELECT arac_id, arac_adi, arac_turu, bakim_tarihi, durum FROM UZAY_ARACI ORDER BY arac_id";
                    NpgsqlDataAdapter da = new NpgsqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvUzayAraci.DataSource = dt;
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
                if (string.IsNullOrWhiteSpace(txtAracAdi.Text))
                {
                    MessageBox.Show("Araç adı zorunludur!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    string query = @"INSERT INTO UZAY_ARACI (arac_adi, arac_turu, bakim_tarihi, durum) 
                                   VALUES (@arac_adi, @arac_turu, @bakim_tarihi, @durum)";
                    
                    using (var cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@arac_adi", txtAracAdi.Text.Trim());
                        cmd.Parameters.AddWithValue("@arac_turu", txtAracTuru.Text.Trim());
                        cmd.Parameters.AddWithValue("@bakim_tarihi", dtpBakimTarihi.Value.Date);
                        cmd.Parameters.AddWithValue("@durum", cmbDurum.SelectedItem.ToString());
                        
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Uzay aracı başarıyla eklendi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        
                        ClearFields();
                        LoadUzayAraci();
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
                if (dgvUzayAraci.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Güncellemek için bir kayıt seçiniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int aracId = Convert.ToInt32(dgvUzayAraci.SelectedRows[0].Cells["arac_id"].Value);

                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    string query = @"UPDATE UZAY_ARACI 
                                   SET arac_adi = @arac_adi, arac_turu = @arac_turu, bakim_tarihi = @bakim_tarihi, durum = @durum 
                                   WHERE arac_id = @arac_id";
                    
                    using (var cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@arac_adi", txtAracAdi.Text.Trim());
                        cmd.Parameters.AddWithValue("@arac_turu", txtAracTuru.Text.Trim());
                        cmd.Parameters.AddWithValue("@bakim_tarihi", dtpBakimTarihi.Value.Date);
                        cmd.Parameters.AddWithValue("@durum", cmbDurum.SelectedItem.ToString());
                        cmd.Parameters.AddWithValue("@arac_id", aracId);
                        
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Uzay aracı başarıyla güncellendi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        
                        ClearFields();
                        LoadUzayAraci();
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
                if (dgvUzayAraci.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Silmek için bir kayıt seçiniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var result = MessageBox.Show("Bu uzay aracını silmek istediğinize emin misiniz?", 
                                           "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result != DialogResult.Yes) return;

                int aracId = Convert.ToInt32(dgvUzayAraci.SelectedRows[0].Cells["arac_id"].Value);

                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    string query = "DELETE FROM UZAY_ARACI WHERE arac_id = @arac_id";
                    
                    using (var cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@arac_id", aracId);
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Uzay aracı başarıyla silindi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        
                        ClearFields();
                        LoadUzayAraci();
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
                        query = "SELECT arac_id, arac_adi, arac_turu, bakim_tarihi, durum FROM UZAY_ARACI ORDER BY arac_id";
                        cmd = new NpgsqlCommand(query, conn);
                    }
                    else
                    {
                        query = @"SELECT arac_id, arac_adi, arac_turu, bakim_tarihi, durum 
                                 FROM UZAY_ARACI 
                                 WHERE arac_adi ILIKE @arama 
                                    OR arac_turu ILIKE @arama 
                                    OR durum ILIKE @arama 
                                 ORDER BY arac_id";
                        cmd = new NpgsqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@arama", "%" + txtAra.Text.Trim() + "%");
                    }
                    
                    NpgsqlDataAdapter da = new NpgsqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvUzayAraci.DataSource = dt;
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

        private void dgvUzayAraci_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvUzayAraci.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dgvUzayAraci.SelectedRows[0];
                txtAracAdi.Text = row.Cells["arac_adi"].Value?.ToString() ?? "";
                txtAracTuru.Text = row.Cells["arac_turu"].Value?.ToString() ?? "";
                if (row.Cells["bakim_tarihi"].Value != null && row.Cells["bakim_tarihi"].Value != DBNull.Value)
                {
                    dtpBakimTarihi.Value = Convert.ToDateTime(row.Cells["bakim_tarihi"].Value);
                }
                cmbDurum.Text = row.Cells["durum"].Value?.ToString() ?? "";
            }
        }

        private void ClearFields()
        {
            txtAracAdi.Clear();
            txtAracTuru.Clear();
            dtpBakimTarihi.Value = DateTime.Now;
            cmbDurum.SelectedIndex = -1;
        }
    }
}

