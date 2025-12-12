using System;
using System.Data;
using System.Windows.Forms;
using Npgsql;

namespace aedbc
{
    public partial class FrmAracBakim : Form
    {
        public FrmAracBakim()
        {
            InitializeComponent();
            LoadAracBakimlari();
            LoadUzayAraclari();
        }

        private void LoadAracBakimlari()
        {
            try
            {
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    string query = @"SELECT ab.bakim_id, ab.arac_id, u.arac_adi, ab.bakim_durumu, ab.bakim_tarihi
                                   FROM ARAC_BAKIM ab
                                   JOIN UZAY_ARACI u ON ab.arac_id = u.arac_id
                                   ORDER BY ab.bakim_id DESC";
                    NpgsqlDataAdapter da = new NpgsqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvAracBakim.DataSource = dt;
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
                    string query = @"SELECT arac_id, arac_adi || ' - ' || durum as arac_bilgi
                                   FROM UZAY_ARACI
                                   ORDER BY arac_id";
                    NpgsqlDataAdapter da = new NpgsqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    cmbAracId.DisplayMember = "arac_bilgi";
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
                if (cmbAracId.SelectedValue == null)
                {
                    MessageBox.Show("Uzay aracı seçiniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (cmbBakimDurumu.SelectedIndex == -1)
                {
                    MessageBox.Show("Bakım durumu seçiniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Trigger trg_bakim_sonrasi_durum otomatik çalışacak ve UZAY_ARACI tablosunu güncelleyecek
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    string query = @"INSERT INTO ARAC_BAKIM (arac_id, bakim_durumu, bakim_tarihi) 
                                   VALUES (@arac_id, @bakim_durumu, @bakim_tarihi)";
                    
                    using (var cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@arac_id", Convert.ToInt32(cmbAracId.SelectedValue));
                        cmd.Parameters.AddWithValue("@bakim_durumu", cmbBakimDurumu.SelectedItem.ToString());
                        cmd.Parameters.AddWithValue("@bakim_tarihi", dtpBakimTarihi.Value.Date);
                        
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Araç bakımı başarıyla eklendi! (Trigger otomatik olarak uzay aracının durumunu güncelledi)", 
                                      "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        
                        ClearFields();
                        LoadAracBakimlari();
                        // Uzay aracı durumunu görmek için FrmUzayAraci formunu yenileyebilirsiniz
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
                if (dgvAracBakim.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Silmek için bir kayıt seçiniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var result = MessageBox.Show("Bu bakım kaydını silmek istediğinize emin misiniz?", 
                                           "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result != DialogResult.Yes) return;

                int bakimId = Convert.ToInt32(dgvAracBakim.SelectedRows[0].Cells["bakim_id"].Value);

                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    string query = "DELETE FROM ARAC_BAKIM WHERE bakim_id = @bakim_id";
                    
                    using (var cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@bakim_id", bakimId);
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Bakım kaydı başarıyla silindi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        
                        ClearFields();
                        LoadAracBakimlari();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvAracBakim_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvAracBakim.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dgvAracBakim.SelectedRows[0];
                if (row.Cells["arac_id"].Value != null)
                {
                    cmbAracId.SelectedValue = Convert.ToInt32(row.Cells["arac_id"].Value);
                }
                cmbBakimDurumu.Text = row.Cells["bakim_durumu"].Value?.ToString() ?? "";
                if (row.Cells["bakim_tarihi"].Value != null)
                {
                    dtpBakimTarihi.Value = Convert.ToDateTime(row.Cells["bakim_tarihi"].Value);
                }
            }
        }

        private void ClearFields()
        {
            cmbAracId.SelectedIndex = -1;
            cmbBakimDurumu.SelectedIndex = -1;
            dtpBakimTarihi.Value = DateTime.Now;
        }

        private void FrmAracBakim_Load(object sender, EventArgs e)
        {

        }
    }
}

