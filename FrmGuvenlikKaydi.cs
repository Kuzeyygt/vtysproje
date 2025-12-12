using System;
using System.Data;
using System.Windows.Forms;
using Npgsql;

namespace aedbc
{
    public partial class FrmGuvenlikKaydi : Form
    {
        public FrmGuvenlikKaydi()
        {
            InitializeComponent();
            LoadGuvenlikKaydi();
            LoadPersoneller();
        }

        private void LoadGuvenlikKaydi()
        {
            try
            {
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    string query = @"SELECT gk.guvenlik_id, gk.personel_id, p.ad || ' ' || p.soyad as personel_adi, 
                                   gk.giris_tarihi, gk.cikis_tarihi, gk.giris_durumu
                                   FROM GUVENLIK_KAYDI gk
                                   LEFT JOIN PERSONEL p ON gk.personel_id = p.personel_id
                                   ORDER BY gk.guvenlik_id DESC";
                    NpgsqlDataAdapter da = new NpgsqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvGuvenlikKaydi.DataSource = dt;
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

        private void btnEkle_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbPersonelId.SelectedValue == null)
                {
                    MessageBox.Show("Personel seçiniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (cmbGirisDurumu.SelectedIndex == -1)
                {
                    MessageBox.Show("Giriş durumu seçiniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // sp_guvenlik_kaydi_ekle procedure'ünü kullan
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    string query = "CALL sp_guvenlik_kaydi_ekle(@p_personel_id, @p_giris, @p_cikis, @p_durum)";
                    
                    using (var cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@p_personel_id", Convert.ToInt32(cmbPersonelId.SelectedValue));
                        cmd.Parameters.AddWithValue("@p_giris", dtpGirisTarihi.Value);
                        if (dtpCikisTarihi.Checked)
                        {
                            cmd.Parameters.AddWithValue("@p_cikis", dtpCikisTarihi.Value);
                        }
                        else
                        {
                            cmd.Parameters.AddWithValue("@p_cikis", DBNull.Value);
                        }
                        cmd.Parameters.AddWithValue("@p_durum", cmbGirisDurumu.SelectedItem.ToString());
                        
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Güvenlik kaydı başarıyla eklendi! (Procedure kullanıldı)", 
                                      "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        
                        ClearFields();
                        LoadGuvenlikKaydi();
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
                if (dgvGuvenlikKaydi.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Güncellemek için bir kayıt seçiniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int guvenlikId = Convert.ToInt32(dgvGuvenlikKaydi.SelectedRows[0].Cells["guvenlik_id"].Value);

                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    string query = @"UPDATE GUVENLIK_KAYDI 
                                   SET personel_id = @personel_id, giris_tarihi = @giris_tarihi, 
                                       cikis_tarihi = @cikis_tarihi, giris_durumu = @giris_durumu 
                                   WHERE guvenlik_id = @guvenlik_id";
                    
                    using (var cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@personel_id", Convert.ToInt32(cmbPersonelId.SelectedValue));
                        cmd.Parameters.AddWithValue("@giris_tarihi", dtpGirisTarihi.Value);
                        if (dtpCikisTarihi.Checked)
                        {
                            cmd.Parameters.AddWithValue("@cikis_tarihi", dtpCikisTarihi.Value);
                        }
                        else
                        {
                            cmd.Parameters.AddWithValue("@cikis_tarihi", DBNull.Value);
                        }
                        cmd.Parameters.AddWithValue("@giris_durumu", cmbGirisDurumu.SelectedItem.ToString());
                        cmd.Parameters.AddWithValue("@guvenlik_id", guvenlikId);
                        
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Güvenlik kaydı başarıyla güncellendi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        
                        ClearFields();
                        LoadGuvenlikKaydi();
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
                if (dgvGuvenlikKaydi.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Silmek için bir kayıt seçiniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var result = MessageBox.Show("Bu güvenlik kaydını silmek istediğinize emin misiniz?", 
                                           "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result != DialogResult.Yes) return;

                int guvenlikId = Convert.ToInt32(dgvGuvenlikKaydi.SelectedRows[0].Cells["guvenlik_id"].Value);

                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    string query = "DELETE FROM GUVENLIK_KAYDI WHERE guvenlik_id = @guvenlik_id";
                    
                    using (var cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@guvenlik_id", guvenlikId);
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Güvenlik kaydı başarıyla silindi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        
                        ClearFields();
                        LoadGuvenlikKaydi();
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
                        query = @"SELECT gk.guvenlik_id, gk.personel_id, p.ad || ' ' || p.soyad as personel_adi, 
                                 gk.giris_tarihi, gk.cikis_tarihi, gk.giris_durumu
                                 FROM GUVENLIK_KAYDI gk
                                 LEFT JOIN PERSONEL p ON gk.personel_id = p.personel_id
                                 ORDER BY gk.guvenlik_id DESC";
                        cmd = new NpgsqlCommand(query, conn);
                    }
                    else
                    {
                        query = @"SELECT gk.guvenlik_id, gk.personel_id, p.ad || ' ' || p.soyad as personel_adi, 
                                 gk.giris_tarihi, gk.cikis_tarihi, gk.giris_durumu
                                 FROM GUVENLIK_KAYDI gk
                                 LEFT JOIN PERSONEL p ON gk.personel_id = p.personel_id
                                 WHERE p.ad ILIKE @arama 
                                    OR p.soyad ILIKE @arama 
                                    OR gk.giris_durumu ILIKE @arama 
                                 ORDER BY gk.guvenlik_id DESC";
                        cmd = new NpgsqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@arama", "%" + txtAra.Text.Trim() + "%");
                    }
                    
                    NpgsqlDataAdapter da = new NpgsqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvGuvenlikKaydi.DataSource = dt;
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

        private void dgvGuvenlikKaydi_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvGuvenlikKaydi.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dgvGuvenlikKaydi.SelectedRows[0];
                if (row.Cells["personel_id"].Value != null && row.Cells["personel_id"].Value != DBNull.Value)
                {
                    cmbPersonelId.SelectedValue = Convert.ToInt32(row.Cells["personel_id"].Value);
                }
                if (row.Cells["giris_tarihi"].Value != null)
                {
                    dtpGirisTarihi.Value = Convert.ToDateTime(row.Cells["giris_tarihi"].Value);
                }
                if (row.Cells["cikis_tarihi"].Value != null && row.Cells["cikis_tarihi"].Value != DBNull.Value)
                {
                    dtpCikisTarihi.Value = Convert.ToDateTime(row.Cells["cikis_tarihi"].Value);
                    dtpCikisTarihi.Checked = true;
                }
                else
                {
                    dtpCikisTarihi.Checked = false;
                }
                cmbGirisDurumu.Text = row.Cells["giris_durumu"].Value?.ToString() ?? "";
            }
        }

        private void ClearFields()
        {
            cmbPersonelId.SelectedIndex = -1;
            dtpGirisTarihi.Value = DateTime.Now;
            dtpCikisTarihi.Value = DateTime.Now;
            dtpCikisTarihi.Checked = false;
            cmbGirisDurumu.SelectedIndex = -1;
        }

        private void chkCikisTarihi_CheckedChanged(object sender, EventArgs e)
        {
            dtpCikisTarihi.Checked = chkCikisTarihi.Checked;
        }
    }
}

