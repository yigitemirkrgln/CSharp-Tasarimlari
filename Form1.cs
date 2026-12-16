using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using KutuphaneNTP.Siniflar;
using static KutuphaneNTP.Siniflar.Kisi;


namespace KutuphaneNTP
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private List<Kisi> _uyeler=new List<Kisi>();
        private void btnUyeEkle_Click(object sender, EventArgs e)
        {
            UyeTipi tip = (UyeTipi)cmbUyeTipi.SelectedItem;
            Kisi yeniUye;
            
            if (tip == UyeTipi.Ogrenci)
            {
                var ogr = new OgrenciUye(txtAd.Text, txtSoyad.Text); // Öğrenci nesnesi            üretilir
                lstLog.Items.Add(ogr.KitapOduncAl("C# ile NTP")); // Overloading: Tek         parametreli metot çağrılır
                yeniUye = ogr; // Öğrenci nesnesi Kisi referansına atanır
                
            }
            else
            {
                yeniUye = new OgretmenUye(txtAd.Text, txtSoyad.Text); // Öğretmen nesnesi      üretilip Kisi'ye atanır
            }


            _uyeler.Add(yeniUye); // Nesne çok biçimli listeye eklenir
            KutuphaneAraclari.ToplamUyeSayisi++; // Static sayaç sınıf adı üzerinden 1            artırılır
            lblToplamUye.Text = $"Toplam Üye: {KutuphaneAraclari.ToplamUyeSayisi}"; // Güncel            sayaç ekrana yazılır
            lstLog.Items.Add(yeniUye.KimlikKartiYazdir()); // Nesnenin kendi sınıfındaki kimlik            kartı metodu çalışır


        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cmbUyeTipi.DataSource = Enum.GetValues(typeof(UyeTipi));
          //  cmbUyeTipi.DataSource = Enum.GetValues(typeof(KnownColor));
        }

        private void btnIndirimHesapla_Click(object sender, EventArgs e)
        {
            if (_uyeler.Count == 0) return; // Listede hiç üye yoksa hata vermemesi için metottan çıkılır

            Kisi sonUye = _uyeler[_uyeler.Count - 1]; // Listeye en son eklenen üyeye ulaşılır
            int gun = int.TryParse(txtGunSayisi.Text, out int g) ? g : 5; // Sayı geçerliyse alır, değilse 5 kabul eder

            decimal ceza = sonUye.GecikmeCezasiHesapla(gun); // Polymorphism: Öğrenci/Öğretmen kuralına göre hesaplar
            KutuphaneAraclari.CezaVeIndirimHesapla(ref ceza, out string mesaj); // ref ile ceza güncellenir, out ile mesaj alınır
            string makbuz = KutuphaneAraclari.MakbuzOlustur(tutar: ceza, uyeAdi: sonUye.TamAd); // Named Parameter (s. 88)

            // İsimsiz Sınıf (Anonymous Class - Sayfa 113): Sınıf tanımlamadan anlık salt-okunur özet nesne üretir
            var ozet = new { Saat = DateTime.Now.ToShortTimeString(), Bilgi = makbuz, Not = mesaj };
            lstLog.Items.Add($"[{ozet.Saat}] {ozet.Bilgi} ({ozet.Not})"); // İsimsiz nesnenin özellikleri ekrana basılır

        }

        private void btnBildirimGonder_Click(object sender, EventArgs e)
        {
            lstLog.Items.Add("--- Toplu Bildirim Başlatıldı ---");
            foreach (Kisi k in _uyeler) // Listedeki her bir üye için döngü kurulur
            {
                lstLog.Items.Add(k.BildirimGonder("Kitap teslim tarihiniz yaklaştı.")); // Her nesne kendi bildirimini yollar
            }
        }
    }
}
