using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace Yedek1
{
    public partial class Form1 : Form
    {
        // --- VERİTABANI BAĞLANTISI ---
        string baglantiCumlesi = @"Data Source=DESKTOP-DF7SISJ\SQLEXPRESS;Initial Catalog=Sinema Otomasyonu;Integrated Security=True;";

        // --- DEĞİŞKENLER ---
        List<string> secilenKoltuklar = new List<string>();

        decimal tamBiletFiyat = 100;
        decimal ogrenciBiletFiyat = 80;
        decimal misirFiyat = 40;
        decimal cipsFiyat = 25;
        decimal cikolataFiyat = 20;

        Dictionary<string, decimal> icecekFiyatlari = new Dictionary<string, decimal>()
        {
            { "Kola", 35 }, { "Fanta", 35 }, { "Su", 15 }, { "Ayran", 20 }
        };

        Color bosKoltukRengi = Color.Yellow;
        Color seciliKoltukRengi = Color.LightGreen;

        public Form1()
        {
            InitializeComponent();

            // OLAYLARI MANUEL BAĞLIYORUZ
            this.Load += new EventHandler(this.Form1_Load);
            this.btnSatisOnayla.Click += new EventHandler(this.btnSatisOnayla_Click);
            this.btnİptalEt.Click += new EventHandler(this.btnIptalEt_Click);
            this.numOgrenciBilet.ValueChanged += new EventHandler(this.numOgrenciBilet_ValueChanged);
            this.txtOgrenciNo.KeyPress += new KeyPressEventHandler(this.txtOgrenciNo_KeyPress);

            this.cmbFilmler1.SelectedIndexChanged += new EventHandler(this.cmbFilmler1_SelectedIndexChanged);
            this.cmbFilmler2.SelectedIndexChanged += new EventHandler(this.cmbFilmler2_SelectedIndexChanged);
            this.cmbFilmler3.SelectedIndexChanged += new EventHandler(this.cmbFilmler3_SelectedIndexChanged);

            this.tabControl.SelectedIndexChanged += new EventHandler(this.tabControl1_SelectedIndexChanged);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            txtOgrenciNo.ReadOnly = true;
            txtOgrenciNo.BackColor = Color.Gray;
            txtOgrenciNo.MaxLength = 11;

            KoltuklariSariYap();

            cmdIcecekTur.Items.Clear();
            cmdIcecekTur.Items.Add("Kola");
            cmdIcecekTur.Items.Add("Fanta");
            cmdIcecekTur.Items.Add("Su");
            cmdIcecekTur.Items.Add("Soda");
            cmdIcecekTur.SelectedIndex = 0;

            FilmleriGetir(1, cmbFilmler1);
            FilmleriGetir(2, cmbFilmler2);
            FilmleriGetir(3, cmbFilmler3);
        }

        // --- VERİTABANI İŞLEMLERİ ---
        private void FilmleriGetir(int salonId, ComboBox comboBox)
        {
            try
            {
                using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
                {
                    baglanti.Open();
                    string sorgu = @"SELECT DISTINCT F.FilmAdi 
                                     FROM FilmSeanslari FS 
                                     INNER JOIN Filmler F ON FS.FilmId = F.Id 
                                     WHERE FS.SalonId = @salonId";

                    SqlCommand komut = new SqlCommand(sorgu, baglanti);
                    komut.Parameters.AddWithValue("@salonId", salonId);
                    SqlDataReader okuyucu = komut.ExecuteReader();

                    comboBox.Items.Clear();
                    while (okuyucu.Read())
                    {
                        comboBox.Items.Add(okuyucu["FilmAdi"].ToString());
                    }
                    okuyucu.Close();
                }
            }
            catch (Exception ex) { MessageBox.Show($"Salon {salonId} filmleri yüklenirken hata: " + ex.Message, "Veritabanı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void cmbFilmler1_SelectedIndexChanged(object sender, EventArgs e) { SeanslariGetir(cmbFilmler1, cmbSeanslar1, 1); AfisGetir(cmbFilmler1, pbAfis); }
        private void cmbFilmler2_SelectedIndexChanged(object sender, EventArgs e) { SeanslariGetir(cmbFilmler2, cmbSeanslar2, 2); AfisGetir(cmbFilmler2, pbAfis2); }
        private void cmbFilmler3_SelectedIndexChanged(object sender, EventArgs e) { SeanslariGetir(cmbFilmler3, cmbSeanslar3, 3); AfisGetir(cmbFilmler3, pbAfis3); }

        private void SeanslariGetir(ComboBox filmKutusu, ComboBox seansKutusu, int salonId)
        {
            seansKutusu.Items.Clear();
            if (filmKutusu.SelectedIndex == -1) return;
            try
            {
                using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
                {
                    baglanti.Open();
                    string secilenFilmAdi = filmKutusu.SelectedItem.ToString();
                    string sorgu = @"SELECT FS.SeansSaati FROM FilmSeanslari FS INNER JOIN Filmler F ON FS.FilmId = F.Id WHERE F.FilmAdi = @filmAdi AND FS.SalonId = @salonId";
                    SqlCommand komut = new SqlCommand(sorgu, baglanti);
                    komut.Parameters.AddWithValue("@filmAdi", secilenFilmAdi);
                    komut.Parameters.AddWithValue("@salonId", salonId);
                    SqlDataReader okuyucu = komut.ExecuteReader();
                    while (okuyucu.Read()) { seansKutusu.Items.Add(okuyucu["SeansSaati"].ToString()); }
                    okuyucu.Close();
                }
            }
            catch (Exception ex) { MessageBox.Show($"Seanslar yüklenirken hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void AfisGetir(ComboBox filmKutusu, PictureBox pictureBox)
        {
            if (filmKutusu.SelectedIndex == -1) { pictureBox.Image = null; return; }
            try
            {
                using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
                {
                    baglanti.Open();
                    string sorgu = "SELECT AfisYolu FROM Filmler WHERE FilmAdi = @filmAdi";
                    SqlCommand komut = new SqlCommand(sorgu, baglanti);
                    komut.Parameters.AddWithValue("@filmAdi", filmKutusu.SelectedItem.ToString());
                    object sonuc = komut.ExecuteScalar();
                    if (sonuc != null && sonuc != DBNull.Value)
                    {
                        string afisYolu = sonuc.ToString();
                        if (File.Exists(afisYolu)) { pictureBox.Image = Image.FromFile(afisYolu); pictureBox.SizeMode = PictureBoxSizeMode.StretchImage; }
                        else { pictureBox.Image = null; }
                    }
                    else { pictureBox.Image = null; }
                }
            }
            catch { pictureBox.Image = null; }
        }

        // --- YARDIMCI METOTLAR ---
        private void KoltuklariSariYap() { TumKontrolleriTara(this); }

        private void TumKontrolleriTara(Control parent)
        {
            foreach (Control kontrol in parent.Controls)
            {
                if (kontrol is Button && (kontrol.Name.StartsWith("btnA") || kontrol.Name.StartsWith("btnB") || kontrol.Name.StartsWith("btnC")))
                {
                    string koltukAdi = kontrol.Text;
                    string salon = kontrol.Name.StartsWith("btnA") ? "Salon 1" : (kontrol.Name.StartsWith("btnB") ? "Salon 2" : "Salon 3");
                    string tamKoltukAdi = $"{salon} - {koltukAdi}";

                    if (secilenKoltuklar.Contains(tamKoltukAdi)) { kontrol.BackColor = seciliKoltukRengi; }
                    else { kontrol.BackColor = bosKoltukRengi; }
                    kontrol.Enabled = true;
                }
                if (kontrol.HasChildren) { TumKontrolleriTara(kontrol); }
            }
        }

        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e) { KoltuklariSariYap(); }

        private void numOgrenciBilet_ValueChanged(object sender, EventArgs e)
        {
            if (numOgrenciBilet.Value > 0) { txtOgrenciNo.ReadOnly = false; txtOgrenciNo.BackColor = Color.White; txtOgrenciNo.Focus(); }
            else { txtOgrenciNo.ReadOnly = true; txtOgrenciNo.BackColor = Color.Gray; txtOgrenciNo.Clear(); }
        }

        private void txtOgrenciNo_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back) { e.Handled = true; }
        }

        private void KoltukSecimi(object sender, EventArgs e)
        {
            if (!(sender is Button)) return;

            Button tiklananKoltuk = (Button)sender;
            string koltukAdi = tiklananKoltuk.Text;
            string butonIsmi = tiklananKoltuk.Name;
            string salon = "";
            string tamKoltukAdi = "";

            if (butonIsmi.StartsWith("btnA")) { salon = "Salon 1"; tamKoltukAdi = $"Salon 1 - {koltukAdi}"; }
            else if (butonIsmi.StartsWith("btnB")) { salon = "Salon 2"; tamKoltukAdi = $"Salon 2 - {koltukAdi}"; }
            else if (butonIsmi.StartsWith("btnC")) { salon = "Salon 3"; tamKoltukAdi = $"Salon 3 - {koltukAdi}"; }
            else { return; }

            if (secilenKoltuklar.Contains(tamKoltukAdi))
            {
                secilenKoltuklar.Remove(tamKoltukAdi);
                tiklananKoltuk.BackColor = bosKoltukRengi;
            }
            else
            {
                int toplamBilet = Convert.ToInt32(numTamBilet.Value) + Convert.ToInt32(numOgrenciBilet.Value);

                if (toplamBilet == 0) { MessageBox.Show("Lütfen önce bilet adedi seçiniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
                if (secilenKoltuklar.Count >= toplamBilet) { MessageBox.Show("Bilet sayınızdan fazla koltuk seçemezsiniz!\nLütfen önce bilet adedinizi artırın.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

                secilenKoltuklar.Add(tamKoltukAdi);
                tiklananKoltuk.BackColor = seciliKoltukRengi;
            }
        }

        private void btnSatisOnayla_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtAdSoyad.Text)) { MessageBox.Show("Lütfen Ad Soyad giriniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

            int tamBilet = Convert.ToInt32(numTamBilet.Value);
            int ogrenciBilet = Convert.ToInt32(numOgrenciBilet.Value);
            int toplamBilet = tamBilet + ogrenciBilet;

            if (toplamBilet == 0) { MessageBox.Show("En az 1 bilet seçmelisiniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            if (secilenKoltuklar.Count != toplamBilet) { MessageBox.Show($"Bilet sayısı ({toplamBilet}) ile koltuk sayısı ({secilenKoltuklar.Count}) uyuşmuyor!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

            if (ogrenciBilet > 0)
            {
                if (string.IsNullOrWhiteSpace(txtOgrenciNo.Text)) { MessageBox.Show("Öğrenci numarası giriniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
                if (txtOgrenciNo.Text.Length != 11) { MessageBox.Show("Öğrenci numarası tam olarak 11 haneli olmalıdır!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            }

            string secilenFilm = "";
            string secilenSeans = "";
            int secilenSalonId = 0;

            if (cmbFilmler1.SelectedIndex != -1) { secilenFilm = cmbFilmler1.SelectedItem.ToString(); secilenSeans = cmbSeanslar1.SelectedItem?.ToString() ?? ""; secilenSalonId = 1; }
            else if (cmbFilmler2.SelectedIndex != -1) { secilenFilm = cmbFilmler2.SelectedItem.ToString(); secilenSeans = cmbSeanslar2.SelectedItem?.ToString() ?? ""; secilenSalonId = 2; }
            else if (cmbFilmler3.SelectedIndex != -1) { secilenFilm = cmbFilmler3.SelectedItem.ToString(); secilenSeans = cmbSeanslar3.SelectedItem?.ToString() ?? ""; secilenSalonId = 3; }
            else { MessageBox.Show("Lütfen en az bir film seçiniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

            decimal toplam = (tamBilet * tamBiletFiyat) + (ogrenciBilet * ogrenciBiletFiyat) + (Convert.ToInt32(nmrMisir.Value) * misirFiyat) + (Convert.ToInt32(nmrCips.Value) * cipsFiyat) + (Convert.ToInt32(nmrCikolata.Value) * cikolataFiyat);
            if (nmrIcecek.Value > 0) { toplam += (Convert.ToInt32(nmrIcecek.Value) * icecekFiyatlari[cmdIcecekTur.SelectedItem.ToString()]); }

            // --- VERİTABANINA KAYIT ---
            try
            {
                using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
                {
                    baglanti.Open();

                    // 1. FilmSeansId'yi Veritabanından Bul
                    int secilenFilmSeansId = 0;
                    string filmSeansSorgu = @"SELECT TOP 1 FS.Id 
                                              FROM FilmSeanslari FS 
                                              INNER JOIN Filmler F ON FS.FilmId = F.Id 
                                              WHERE F.FilmAdi = @filmAdi AND FS.SalonId = @salonId AND FS.SeansSaati = @seansSaati";

                    SqlCommand fsKomut = new SqlCommand(filmSeansSorgu, baglanti);
                    fsKomut.Parameters.AddWithValue("@filmAdi", secilenFilm);
                    fsKomut.Parameters.AddWithValue("@seansSaati", secilenSeans);
                    fsKomut.Parameters.AddWithValue("@salonId", secilenSalonId);

                    object fsSonuc = fsKomut.ExecuteScalar();
                    if (fsSonuc != null)
                    {
                        secilenFilmSeansId = Convert.ToInt32(fsSonuc);
                    }
                    else
                    {
                        MessageBox.Show("Seçilen film ve seans veritabanında bulunamadı!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    // 2. Satış Ana Tablosuna Kayıt
                    string satisSorgu = "INSERT INTO Satislar (MusteriAdSoyad, SatisTarihi, ToplamTutar) VALUES (@ad, @tarih, @tutar); SELECT SCOPE_IDENTITY();";
                    SqlCommand satisKomut = new SqlCommand(satisSorgu, baglanti);
                    satisKomut.Parameters.AddWithValue("@ad", txtAdSoyad.Text);
                    satisKomut.Parameters.AddWithValue("@tarih", DateTime.Now);
                    satisKomut.Parameters.AddWithValue("@tutar", toplam);

                    int yeniSatisId = Convert.ToInt32(satisKomut.ExecuteScalar());

                    // 3. Biletleri Kaydet (Dinamik FilmSeansId ile)
                    foreach (string koltuk in secilenKoltuklar)
                    {
                        string biletSorgu = "INSERT INTO Biletler (SatisId, FilmSeansId, KoltukNo, BiletTuru, OgrenciNo) VALUES (@satisId, @filmSeansId, @koltuk, 'Tam', NULL)";
                        SqlCommand biletKomut = new SqlCommand(biletSorgu, baglanti);
                        biletKomut.Parameters.AddWithValue("@satisId", yeniSatisId);
                        biletKomut.Parameters.AddWithValue("@filmSeansId", secilenFilmSeansId);
                        biletKomut.Parameters.AddWithValue("@koltuk", koltuk);
                        biletKomut.ExecuteNonQuery();
                    }

                    // 4. Büfe Kayıtları
                    if (Convert.ToInt32(nmrMisir.Value) > 0)
                    {
                        SqlCommand bufeKomut = new SqlCommand("INSERT INTO BufeSatislari (SatisId, YiyecekId, Adet) VALUES (@satisId, 1, @adet)", baglanti);
                        bufeKomut.Parameters.AddWithValue("@satisId", yeniSatisId);
                        bufeKomut.Parameters.AddWithValue("@adet", nmrMisir.Value);
                        bufeKomut.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veritabanına kayıt sırasında hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // --- FİŞ FORMU (Constructor ile) ---
            FisFormu fis = new FisFormu(
                txtAdSoyad.Text,
                secilenFilm,
                secilenSeans,
                string.Join(", ", secilenKoltuklar),
                tamBilet,
                ogrenciBilet,
                txtOgrenciNo.Text,
                Convert.ToInt32(nmrMisir.Value),
                Convert.ToInt32(nmrCips.Value),
                Convert.ToInt32(nmrCikolata.Value),
                cmdIcecekTur.SelectedItem?.ToString() ?? "",
                Convert.ToInt32(nmrIcecek.Value),
                toplam
            );

            fis.ShowDialog();

            IptalEt();
        }

        private void btnIptalEt_Click(object sender, EventArgs e) { IptalEt(); }

        // --- SATIŞ GEÇMİŞİ BUTONU ---
        private void btnGecmis_Click(object sender, EventArgs e)
        {
            SatisGecmisiFormu gecmis = new SatisGecmisiFormu();
            gecmis.ShowDialog();
        }

        private void IptalEt()
        {
            txtAdSoyad.Clear(); txtOgrenciNo.Clear();
            numTamBilet.Value = 0; numOgrenciBilet.Value = 0;
            nmrMisir.Value = 0; nmrCips.Value = 0; nmrCikolata.Value = 0; nmrIcecek.Value = 0;

            if (cmbFilmler1.Items.Count > 0) cmbFilmler1.SelectedIndex = -1;
            if (cmbFilmler2.Items.Count > 0) cmbFilmler2.SelectedIndex = -1;
            if (cmbFilmler3.Items.Count > 0) cmbFilmler3.SelectedIndex = -1;
            cmbSeanslar1.Items.Clear(); cmbSeanslar2.Items.Clear(); cmbSeanslar3.Items.Clear();

            pbAfis.Image = null; pbAfis2.Image = null; pbAfis3.Image = null;

            txtOgrenciNo.ReadOnly = true; txtOgrenciNo.BackColor = Color.Gray;
            secilenKoltuklar.Clear(); KoltuklariSariYap();
        }
    }
}