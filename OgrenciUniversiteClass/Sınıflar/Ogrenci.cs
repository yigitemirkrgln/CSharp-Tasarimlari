using System;

namespace UrunClass.Sınıflar
{
    public class Ogrenci
    {
        private double vizeNotu;
        private double finalNotu;

        public Ogrenci() { }

        public Ogrenci(string ogrenciNo, string adSoyad, string bolum, double vizeNotu, double finalNotu)
        {
            OgrenciNo = ogrenciNo;
            AdSoyad = adSoyad;
            Bolum = bolum;
            VizeNotu = vizeNotu;
            FinalNotu = finalNotu;
        }

        public string OgrenciNo { get; set; }
        public string AdSoyad { get; set; }
        public string Bolum { get; set; }

        public double VizeNotu
        {
            get => vizeNotu;
            set => vizeNotu = NotuSinirla(value);
        }

        public double FinalNotu
        {
            get => finalNotu;
            set => finalNotu = NotuSinirla(value);
        }

        public double Ortalama => (VizeNotu * 0.40) + (FinalNotu * 0.60);

        public bool GectiMi => Ortalama >= 50 && FinalNotu >= 50;

        public string Durum => GectiMi ? "Geçti" : "Kaldı";

        private double NotuSinirla(double notDegeri)
        {
            if (notDegeri < 0) return 0;
            if (notDegeri > 100) return 100;
            return notDegeri;
        }

        public override string ToString()
        {
            return $"{OgrenciNo} - {AdSoyad} ({Bolum}) | Ort: {Ortalama:F1} - {Durum}";
        }
    }
}