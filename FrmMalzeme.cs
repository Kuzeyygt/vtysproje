using System;
using System.Data;
using System.Windows.Forms;
using Npgsql;

namespace aedbc
{
    public partial class FrmMalzeme : Form
    {
        public FrmMalzeme()
        {
            InitializeComponent();
            LoadMalzeme();
            LoadDepolar();
        }

        private void LoadMalzeme()
        {
            try
            {
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    string query = @"SELECT m.malzeme_id, m.stok_miktari, m.kritik_stok_seviyesi, m.depo_id, d.depo_adi
                                   FROM MALZEME m
                                   LEFT JOIN DEPO d ON m.depo_id = d.depo_id
                                   ORDER BY m.malzeme_id";
                    NpgsqlDataAdapter da = new NpgsqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvMalzeme.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadDepolar()
        {
            try
            {
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    string query = "SELECT depo_id, depo_adi FROM DEPO ORDER BY depo_id";
                    NpgsqlDataAdapter da = new NpgsqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    cmbDepoId.DisplayMember = "depo_adi";
                    cmbDepoId.ValueMember = "depo_id";
                    cmbDepoId.DataSource = dt;
                    cmbDepoId.SelectedIndex = -1;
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
                if (!int.TryParse(txtStokMiktari.Text, out int stokMiktari) || stokMiktari < 0)
                {
                    MessageBox.Show("Geçerli bir stok miktarı giriniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!int.TryParse(txtKritikStok.Text, out int kritikStok) || kritikStok < 0)
                {
                    MessageBox.Show("Geçerli bir kritik stok seviyesi giriniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    string query = @"INSERT INTO MALZEME (stok_miktari, kritik_stok_seviyesi, depo_id) 
                                   VALUES (@stok_miktari, @kritik_stok_seviyesi, @depo_id)";
                    
                    using (var cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@stok_miktari", stokMiktari);
                        cmd.Parameters.AddWithValue("@kritik_stok_seviyesi", kritikStok);
                        if (cmbDepoId.SelectedValue != null)
                        {
                            cmd.Parameters.AddWithValue("@depo_id", Convert.ToInt32(cmbDepoId.SelectedValue));
                        }
                        else
                        {
                            cmd.Parameters.AddWithValue("@depo_id", DBNull.Value);
                        }
                        
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Malzeme başarıyla eklendi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        
                        ClearFields();
                        LoadMalzeme();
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
                if (dgvMalzeme.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Güncellemek için bir kayıt seçiniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int malzemeId = Convert.ToInt32(dgvMalzeme.SelectedRows[0].Cells["malzeme_id"].Value);

                if (!int.TryParse(txtStokMiktari.Text, out int stokMiktari) || stokMiktari < 0)
                {
                    MessageBox.Show("Geçerli bir stok miktarı giriniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!int.TryParse(txtKritikStok.Text, out int kritikStok) || kritikStok < 0)
                {
                    MessageBox.Show("Geçerli bir kritik stok seviyesi giriniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    string query = @"UPDATE MALZEME 
                                   SET stok_miktari = @stok_miktari, kritik_stok_seviyesi = @kritik_stok_seviyesi, depo_id = @depo_id 
                                   WHERE malzeme_id = @malzeme_id";
                    
                    using (var cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@stok_miktari", stokMiktari);
                        cmd.Parameters.AddWithValue("@kritik_stok_seviyesi", kritikStok);
                        if (cmbDepoId.SelectedValue != null)
                        {
                            cmd.Parameters.AddWithValue("@depo_id", Convert.ToInt32(cmbDepoId.SelectedValue));
                        }
                        else
                        {
                            cmd.Parameters.AddWithValue("@depo_id", DBNull.Value);
                        }
                        cmd.Parameters.AddWithValue("@malzeme_id", malzemeId);
                        
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Malzeme başarıyla güncellendi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        
                        ClearFields();
                        LoadMalzeme();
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
                if (dgvMalzeme.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Silmek için bir kayıt seçiniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var result = MessageBox.Show("Bu malzemeyi silmek istediğinize emin misiniz?", 
                                           "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result != DialogResult.Yes) return;

                int malzemeId = Convert.ToInt32(dgvMalzeme.SelectedRows[0].Cells["malzeme_id"].Value);

                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    string query = "DELETE FROM MALZEME WHERE malzeme_id = @malzeme_id";
                    
                    using (var cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@malzeme_id", malzemeId);
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Malzeme başarıyla silindi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        
                        ClearFields();
                        LoadMalzeme();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnKritikMalzeme_Click(object sender, EventArgs e)
        {
            try
            {
                // fn_kritik_malzeme fonksiyonunu kullan
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    string query = "SELECT * FROM fn_kritik_malzeme()";
                    
                    NpgsqlDataAdapter da = new NpgsqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    
                    if (dt.Rows.Count > 0)
                    {
                        dgvMalzeme.DataSource = dt;
                        MessageBox.Show($"{dt.Rows.Count} adet kritik seviyede malzeme bulundu!", 
                                      "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Kritik seviyede malzeme bulunamadı.", 
                                      "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadMalzeme();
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
                        query = @"SELECT m.malzeme_id, m.stok_miktari, m.kritik_stok_seviyesi, m.depo_id, d.depo_adi
                                 FROM MALZEME m
                                 LEFT JOIN DEPO d ON m.depo_id = d.depo_id
                                 ORDER BY m.malzeme_id";
                        cmd = new NpgsqlCommand(query, conn);
                    }
                    else
                    {
                        query = @"SELECT m.malzeme_id, m.stok_miktari, m.kritik_stok_seviyesi, m.depo_id, d.depo_adi
                                 FROM MALZEME m
                                 LEFT JOIN DEPO d ON m.depo_id = d.depo_id
                                 WHERE m.stok_miktari::text ILIKE @arama 
                                    OR m.kritik_stok_seviyesi::text ILIKE @arama 
                                    OR d.depo_adi ILIKE @arama 
                                 ORDER BY m.malzeme_id";
                        cmd = new NpgsqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@arama", "%" + txtAra.Text.Trim() + "%");
                    }
                    
                    NpgsqlDataAdapter da = new NpgsqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvMalzeme.DataSource = dt;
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

        private void dgvMalzeme_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvMalzeme.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dgvMalzeme.SelectedRows[0];
                txtStokMiktari.Text = row.Cells["stok_miktari"].Value?.ToString() ?? "0";
                txtKritikStok.Text = row.Cells["kritik_stok_seviyesi"].Value?.ToString() ?? "0";
                if (row.Cells["depo_id"].Value != null && row.Cells["depo_id"].Value != DBNull.Value)
                {
                    cmbDepoId.SelectedValue = Convert.ToInt32(row.Cells["depo_id"].Value);
                }
                else
                {
                    cmbDepoId.SelectedIndex = -1;
                }
            }
        }

        private void ClearFields()
        {
            txtStokMiktari.Clear();
            txtKritikStok.Clear();
            cmbDepoId.SelectedIndex = -1;
        }
    }
}

