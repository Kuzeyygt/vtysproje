using System;
using System.Data;
using System.Windows.Forms;
using Npgsql;

namespace aedbc
{
    public partial class FrmGorev : Form
    {
        public FrmGorev()
        {
            InitializeComponent();
            LoadGorevler();
            LoadUzayAraclari();
        }

        private void LoadGorevler()
        {
            try
            {
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    string query = @"SELECT g.gorev_id, g.gorev_adi, g.gorev_tarihi, g.gorev_turu, g.gorev_durumu, g.arac_id, u.arac_adi
                                   FROM GOREV g
                                   LEFT JOIN UZAY_ARACI u ON g.arac_id = u.arac_id
                                   ORDER BY g.gorev_id";
                    NpgsqlDataAdapter da = new NpgsqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvGorev.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadUzayAraclari()
        {
            try
            {
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    string query = "SELECT arac_id, arac_adi FROM UZAY_ARACI ORDER BY arac_id";
                    NpgsqlDataAdapter da = new NpgsqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    cmbAracId.DisplayMember = "arac_adi";
                    cmbAracId.ValueMember = "arac_id";
                    cmbAracId.DataSource = dt;
                    cmbAracId.SelectedIndex = -1;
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
                if (string.IsNullOrWhiteSpace(txtGorevAdi.Text))
                {
                    MessageBox.Show("Görev adı zorunludur!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (cmbAracId.SelectedValue == null)
                {
                    MessageBox.Show("Uzay aracı seçiniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // fn_yeni_gorev_ekle fonksiyonunu kullan
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    string query = "SELECT fn_yeni_gorev_ekle(@p_gorev_adi, @p_tarih, @p_tur, @p_arac_id)";
                    
                    using (var cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@p_gorev_adi", txtGorevAdi.Text.Trim());
                        // Fonksiyon tarih parametresi DATE bekliyor; tipi açıkça DATE verelim
                        var tarihParam = cmd.Parameters.Add("@p_tarih", NpgsqlTypes.NpgsqlDbType.Date);
                        tarihParam.Value = dtpGorevTarihi.Value.Date;
                        cmd.Parameters.AddWithValue("@p_tur", txtGorevTuru.Text.Trim());
                        cmd.Parameters.AddWithValue("@p_arac_id", Convert.ToInt32(cmbAracId.SelectedValue));
                        
                        int yeniGorevId = Convert.ToInt32(cmd.ExecuteScalar());
                        MessageBox.Show($"Görev başarıyla eklendi! (Görev ID: {yeniGorevId})", 
                                      "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        
                        ClearFields();
                        LoadGorevler();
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
                if (dgvGorev.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Güncellemek için bir kayıt seçiniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int gorevId = Convert.ToInt32(dgvGorev.SelectedRows[0].Cells["gorev_id"].Value);

                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    string query = @"UPDATE GOREV 
                                   SET gorev_adi = @gorev_adi, gorev_tarihi = @gorev_tarihi, gorev_turu = @gorev_turu, gorev_durumu = @gorev_durumu, arac_id = @arac_id 
                                   WHERE gorev_id = @gorev_id";
                    
                    using (var cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@gorev_adi", txtGorevAdi.Text.Trim());
                        cmd.Parameters.AddWithValue("@gorev_tarihi", dtpGorevTarihi.Value.Date);
                        cmd.Parameters.AddWithValue("@gorev_turu", txtGorevTuru.Text.Trim());
                        cmd.Parameters.AddWithValue("@gorev_durumu", cmbGorevDurumu.SelectedItem.ToString());
                        cmd.Parameters.AddWithValue("@arac_id", Convert.ToInt32(cmbAracId.SelectedValue));
                        cmd.Parameters.AddWithValue("@gorev_id", gorevId);
                        
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Görev başarıyla güncellendi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        
                        ClearFields();
                        LoadGorevler();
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
                if (dgvGorev.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Silmek için bir kayıt seçiniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var result = MessageBox.Show("Bu görevi silmek istediğinize emin misiniz?", 
                                           "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result != DialogResult.Yes) return;

                int gorevId = Convert.ToInt32(dgvGorev.SelectedRows[0].Cells["gorev_id"].Value);

                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    string query = "DELETE FROM GOREV WHERE gorev_id = @gorev_id";
                    
                    using (var cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@gorev_id", gorevId);
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Görev başarıyla silindi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        
                        ClearFields();
                        LoadGorevler();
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
                        query = @"SELECT g.gorev_id, g.gorev_adi, g.gorev_tarihi, g.gorev_turu, g.gorev_durumu, g.arac_id, u.arac_adi
                                 FROM GOREV g
                                 LEFT JOIN UZAY_ARACI u ON g.arac_id = u.arac_id
                                 ORDER BY g.gorev_id";
                        cmd = new NpgsqlCommand(query, conn);
                    }
                    else
                    {
                        query = @"SELECT g.gorev_id, g.gorev_adi, g.gorev_tarihi, g.gorev_turu, g.gorev_durumu, g.arac_id, u.arac_adi
                                 FROM GOREV g
                                 LEFT JOIN UZAY_ARACI u ON g.arac_id = u.arac_id
                                 WHERE g.gorev_adi ILIKE @arama 
                                    OR g.gorev_turu ILIKE @arama 
                                    OR g.gorev_durumu ILIKE @arama 
                                    OR u.arac_adi ILIKE @arama 
                                 ORDER BY g.gorev_id";
                        cmd = new NpgsqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@arama", "%" + txtAra.Text.Trim() + "%");
                    }
                    
                    NpgsqlDataAdapter da = new NpgsqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvGorev.DataSource = dt;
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

        private void dgvGorev_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvGorev.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dgvGorev.SelectedRows[0];
                txtGorevAdi.Text = row.Cells["gorev_adi"].Value?.ToString() ?? "";
                if (row.Cells["gorev_tarihi"].Value != null)
                {
                    dtpGorevTarihi.Value = Convert.ToDateTime(row.Cells["gorev_tarihi"].Value);
                }
                txtGorevTuru.Text = row.Cells["gorev_turu"].Value?.ToString() ?? "";
                cmbGorevDurumu.Text = row.Cells["gorev_durumu"].Value?.ToString() ?? "";
                if (row.Cells["arac_id"].Value != null && row.Cells["arac_id"].Value != DBNull.Value)
                {
                    cmbAracId.SelectedValue = Convert.ToInt32(row.Cells["arac_id"].Value);
                }
            }
        }

        private void ClearFields()
        {
            txtGorevAdi.Clear();
            dtpGorevTarihi.Value = DateTime.Now;
            txtGorevTuru.Clear();
            cmbGorevDurumu.SelectedIndex = -1;
            cmbAracId.SelectedIndex = -1;
        }
    }
}

