using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Yedek1
{
    public partial class SatisGecmisiFormu : Form
    {
        string baglantiCumlesi = @"Data Source=DESKTOP-DF7SIS\SQLEXPRESS;Initial Catalog=Sinema Otomasyonu;Integrated Security=True;";

        public SatisGecmisiFormu()
        {
            InitializeComponent();
        }

        private void SatisGecmisiFormu_Load(object sender, EventArgs e)
        {
            SatislariYukle();
        }

        private void SatislariYukle()
        {
            try
            {
                using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
                {
                    baglanti.Open();
                    string sorgu = "SELECT SatisId, MusteriAdSoyad, SatisTarihi, ToplamTutar FROM Satislar ORDER BY SatisTarihi DESC";
                    SqlDataAdapter da = new SqlDataAdapter(sorgu, baglanti);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvSatislar.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Satışlar yüklenirken hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnYenile_Click(object sender, EventArgs e)
        {
            SatislariYukle();
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (dgvSatislar.SelectedRows.Count > 0)
            {
                // Seçili satırın SatisId'sini al
                int seciliSatisId = Convert.ToInt32(dgvSatislar.SelectedRows[0].Cells["SatisId"].Value);

                DialogResult onay = MessageBox.Show("Bu satışı ve ona bağlı tüm bilet/büfe detaylarını silmek istediğinize emin misiniz?", "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (onay == DialogResult.Yes)
                {
                    try
                    {
                        using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
                        {
                            baglanti.Open();
                            // Önce detayları sil (Foreign Key kısıtlaması varsa)
                            SqlCommand cmdBilet = new SqlCommand("DELETE FROM Biletler WHERE SatisId = @id", baglanti);
                            cmdBilet.Parameters.AddWithValue("@id", seciliSatisId);
                            cmdBilet.ExecuteNonQuery();

                            SqlCommand cmdBufe = new SqlCommand("DELETE FROM BufeSatislari WHERE SatisId = @id", baglanti);
                            cmdBufe.Parameters.AddWithValue("@id", seciliSatisId);
                            cmdBufe.ExecuteNonQuery();

                            // Sonra ana satışı sil
                            SqlCommand cmdSatis = new SqlCommand("DELETE FROM Satislar WHERE SatisId = @id", baglanti);
                            cmdSatis.Parameters.AddWithValue("@id", seciliSatisId);
                            cmdSatis.ExecuteNonQuery();

                            MessageBox.Show("Satış başarıyla silindi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            SatislariYukle(); // Listeyi yenile
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Silme işlemi sırasında hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Lütfen silmek için bir satış seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}