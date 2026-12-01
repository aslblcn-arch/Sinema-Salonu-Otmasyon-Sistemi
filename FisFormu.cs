using System;
using System.Drawing;
using System.Windows.Forms;

namespace Yedek1
{
    public partial class FisFormu : Form
    {
        // Değişkenler private (varsayılan) - Constructor'dan gelecek
        string musteriAdi, filmAdi, seansSaati, koltuklar, ogrenciNo, icecekTuru;
        int tamBiletAdet, ogrenciBiletAdet, misirAdet, cipsAdet, cikolataAdet, icecekAdet;
        decimal toplamTutar;

        // Yapıcı Metot: Form oluşturulurken tüm verileri parametre olarak alıyoruz.
        public FisFormu(string musteri, string film, string seans, string koltuk, int tamBilet, int ogrenciBilet, string ogrNo, int misir, int cips, int cikolata, string icecek, int icecekAd, decimal toplam)
        {
            InitializeComponent();

            musteriAdi = musteri;
            filmAdi = film;
            seansSaati = seans;
            koltuklar = koltuk;
            tamBiletAdet = tamBilet;
            ogrenciBiletAdet = ogrenciBilet;
            ogrenciNo = ogrNo;
            misirAdet = misir;
            cipsAdet = cips;
            cikolataAdet = cikolata;
            icecekTuru = icecek;
            icecekAdet = icecekAd;
            toplamTutar = toplam;
        }

        private void FisFormu_Load(object sender, EventArgs e)
        {
            string fisMetni = "==================================\n";
            fisMetni += "           SİNEMA BİLETİ          \n";
            fisMetni += "==================================\n\n";
            fisMetni += $"Tarih: {DateTime.Now.ToString("dd.MM.yyyy HH:mm")}\n";
            fisMetni += $"Müşteri: {musteriAdi}\n";
            fisMetni += "----------------------------------\n";
            fisMetni += $"Film: {filmAdi}\n";
            fisMetni += $"Seans: {seansSaati}\n";
            fisMetni += $"Koltuklar:\n{koltuklar}\n";
            fisMetni += "----------------------------------\n";

            if (tamBiletAdet > 0) fisMetni += $"Tam Bilet: {tamBiletAdet} Adet\n";
            if (ogrenciBiletAdet > 0) fisMetni += $"Öğrenci Bilet: {ogrenciBiletAdet} Adet (No: {ogrenciNo})\n";

            if (misirAdet > 0 || cipsAdet > 0 || cikolataAdet > 0 || icecekAdet > 0)
            {
                fisMetni += "----------------------------------\n";
                fisMetni += "           BÜFE ÜRÜNLERİ          \n";
                if (misirAdet > 0) fisMetni += $"Mısır: {misirAdet} Adet\n";
                if (cipsAdet > 0) fisMetni += $"Cips: {cipsAdet} Adet\n";
                if (cikolataAdet > 0) fisMetni += $"Çikolata: {cikolataAdet} Adet\n";
                if (icecekAdet > 0) fisMetni += $"{icecekTuru}: {icecekAdet} Adet\n";
            }

            fisMetni += "==================================\n";
            fisMetni += $"TOPLAM TUTAR: {toplamTutar:C2}\n";
            fisMetni += "==================================\n";
            fisMetni += "       İyi Seyirler Dileriz!      \n";

            lblFis.Text = fisMetni;
        }
    }
}