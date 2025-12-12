using System;
using System.Data;
using System.Windows.Forms;
using Npgsql;

namespace aedbc
{
    public partial class FrmPerformans : Form
    {
        public FrmPerformans()
        {
            InitializeComponent();
            LoadPerformans();
            LoadPersoneller();
        }

        private void LoadPerformans()
        {
            try
            {
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    string query = @"SELECT p.personel_id, per.ad || ' ' || per.soyad as personel_adi, 
                                   p.gorev_sayisi, p.basari_orani
                                   FROM PERFORMANS p
                                   LEFT JOIN PERSONEL per ON p.personel_id = per.personel_id
                                   ORDER BY p.personel_id";
                    NpgsqlDataAdapter da = new NpgsqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvPerformans.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadPersoneller()
        {
            try
            {
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    string query = "SELECT personel_id, ad || ' ' || soyad as ad_soyad FROM PERSONEL ORDER BY personel_id";
                    NpgsqlDataAdapter da = new NpgsqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    cmbPersonelId.DisplayMember = "ad_soyad";
                    cmbPersonelId.ValueMember = "personel_id";
                    cmbPersonelId.DataSource = dt;
                    cmbPersonelId.SelectedIndex = -1;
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
                if (cmbPersonelId.SelectedValue == null)
                {
                    MessageBox.Show("Personel seçiniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int personelId = Convert.ToInt32(cmbPersonelId.SelectedValue);

                // sp_guncelle_personel_performans procedure'ünü kullan
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    string query = "CALL sp_guncelle_personel_performans(@p_id)";
                    
                    using (var cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@p_id", personelId);
                        cmd.ExecuteNonQuery();
                        MessageBox.Show($"Personel performansı başarıyla güncellendi! (Procedure kullanıldı)", 
                                      "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        
                        LoadPerformans();
                        LoadDetay(personelId);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadDetay(int personelId)
        {
            try
            {
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    string query = @"SELECT gorev_sayisi, basari_orani 
                                   FROM PERFORMANS 
                                   WHERE personel_id = @personel_id";
                    
                    using (var cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@personel_id", personelId);
                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                txtGorevSayisi.Text = reader["gorev_sayisi"].ToString();
                                txtBasariOrani.Text = reader["basari_orani"].ToString() + " %";
                            }
                        }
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
                        query = @"SELECT p.personel_id, per.ad || ' ' || per.soyad as personel_adi, 
                                 p.gorev_sayisi, p.basari_orani
                                 FROM PERFORMANS p
                                 LEFT JOIN PERSONEL per ON p.personel_id = per.personel_id
                                 ORDER BY p.personel_id";
                        cmd = new NpgsqlCommand(query, conn);
                    }
                    else
                    {
                        query = @"SELECT p.personel_id, per.ad || ' ' || per.soyad as personel_adi, 
                                 p.gorev_sayisi, p.basari_orani
                                 FROM PERFORMANS p
                                 LEFT JOIN PERSONEL per ON p.personel_id = per.personel_id
                                 WHERE per.ad ILIKE @arama OR per.soyad ILIKE @arama 
                                 ORDER BY p.personel_id";
                        cmd = new NpgsqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@arama", "%" + txtAra.Text.Trim() + "%");
                    }
                    
                    NpgsqlDataAdapter da = new NpgsqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvPerformans.DataSource = dt;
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

        private void dgvPerformans_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvPerformans.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dgvPerformans.SelectedRows[0];
                int personelId = Convert.ToInt32(row.Cells["personel_id"].Value);
                cmbPersonelId.SelectedValue = personelId;
                LoadDetay(personelId);
            }
        }

        private void cmbPersonelId_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbPersonelId.SelectedValue != null)
            {
                int personelId = Convert.ToInt32(cmbPersonelId.SelectedValue);
                LoadDetay(personelId);
            }
        }
    }
}

