using System;
using System.Data;
using System.Windows.Forms;
using Npgsql;

namespace aedbc
{
    public partial class FrmGorevRaporu : Form
    {
        public FrmGorevRaporu()
        {
            InitializeComponent();
            LoadGorevRaporlari();
            LoadGorevler();
        }

        private void LoadGorevRaporlari()
        {
            try
            {
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    string query = @"SELECT gr.gorev_id, g.gorev_adi, gr.rapor_tarihi, gr.rapor_detayi
                                   FROM GOREV_RAPORU gr
                                   JOIN GOREV g ON gr.gorev_id = g.gorev_id
                                   ORDER BY gr.gorev_id";
                    NpgsqlDataAdapter da = new NpgsqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvGorevRaporu.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadGorevler()
        {
            try
            {
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    string query = @"SELECT g.gorev_id, g.gorev_adi || ' - ' || g.gorev_tarihi::text as gorev_bilgi
                                   FROM GOREV g
                                   WHERE NOT EXISTS (SELECT 1 FROM GOREV_RAPORU gr WHERE gr.gorev_id = g.gorev_id)
                                   ORDER BY g.gorev_id";
                    NpgsqlDataAdapter da = new NpgsqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    cmbGorevId.DisplayMember = "gorev_bilgi";
                    cmbGorevId.ValueMember = "gorev_id";
                    cmbGorevId.DataSource = dt;
                    cmbGorevId.SelectedIndex = -1;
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
                if (cmbGorevId.SelectedValue == null)
                {
                    MessageBox.Show("Görev seçiniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtRaporDetayi.Text))
                {
                    MessageBox.Show("Rapor detayı zorunludur!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Trigger trg_gorev_raporu_kontrol otomatik çalışacak
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    string query = @"INSERT INTO GOREV_RAPORU (gorev_id, rapor_tarihi, rapor_detayi) 
                                   VALUES (@gorev_id, @rapor_tarihi, @rapor_detayi)";
                    
                    using (var cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@gorev_id", Convert.ToInt32(cmbGorevId.SelectedValue));
                        cmd.Parameters.AddWithValue("@rapor_tarihi", dtpRaporTarihi.Value.Date);
                        cmd.Parameters.AddWithValue("@rapor_detayi", txtRaporDetayi.Text.Trim());
                        
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Görev raporu başarıyla eklendi! (Trigger otomatik kontrol yaptı)", 
                                      "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        
                        ClearFields();
                        LoadGorevRaporlari();
                        LoadGorevler();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message + "\n\nNot: Trigger bu görevin zaten bir raporu olduğunu kontrol eder.", 
                              "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvGorevRaporu.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Silmek için bir kayıt seçiniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var result = MessageBox.Show("Bu görev raporunu silmek istediğinize emin misiniz?", 
                                           "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result != DialogResult.Yes) return;

                int gorevId = Convert.ToInt32(dgvGorevRaporu.SelectedRows[0].Cells["gorev_id"].Value);

                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    string query = "DELETE FROM GOREV_RAPORU WHERE gorev_id = @gorev_id";
                    
                    using (var cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@gorev_id", gorevId);
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Görev raporu başarıyla silindi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        
                        ClearFields();
                        LoadGorevRaporlari();
                        LoadGorevler();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvGorevRaporu_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvGorevRaporu.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dgvGorevRaporu.SelectedRows[0];
                if (row.Cells["gorev_id"].Value != null)
                {
                    cmbGorevId.SelectedValue = Convert.ToInt32(row.Cells["gorev_id"].Value);
                }
                if (row.Cells["rapor_tarihi"].Value != null)
                {
                    dtpRaporTarihi.Value = Convert.ToDateTime(row.Cells["rapor_tarihi"].Value);
                }
                txtRaporDetayi.Text = row.Cells["rapor_detayi"].Value?.ToString() ?? "";
            }
        }

        private void ClearFields()
        {
            cmbGorevId.SelectedIndex = -1;
            dtpRaporTarihi.Value = DateTime.Now;
            txtRaporDetayi.Clear();
        }
    }
}

