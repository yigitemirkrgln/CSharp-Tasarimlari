using System;

namespace TasitYonetimSistemi
{
    public enum AracDurumu
    {
        Musait,
        Gorevde,
        Bakimda,
        Arizali
    }

    public class Arac
    {
        public string Plaka { get; private set; }
        public string MarkaModel { get; set; }
        public int Yil { get; set; }
        public double MevcutKm { get; private set; }
        public double SonBakimKm { get; private set; }
        public double BakimAraligiKm { get; set; }
        public AracDurumu Durum { get; internal set; }
        public string AktifSurucu { get; internal set; }

        public Arac(string plaka, string markaModel, int yil, double mevcutKm, double bakimAraligiKm = 15000)
        {
            if (string.IsNullOrWhiteSpace(plaka))
                throw new ArgumentException("Plaka boş olamaz.", nameof(plaka));

            Plaka = plaka.Trim().ToUpperInvariant();
            MarkaModel = markaModel;
            Yil = yil;
            MevcutKm = mevcutKm;
            SonBakimKm = mevcutKm;
            BakimAraligiKm = bakimAraligiKm;
            Durum = AracDurumu.Musait;
            AktifSurucu = "-";
        }

        public double KalanBakimKm => Math.Max(0, (SonBakimKm + BakimAraligiKm) - MevcutKm);
        public bool BakimZamaniGeldiMi => MevcutKm >= (SonBakimKm + BakimAraligiKm);

        internal void KmEkle(double eklenenKm)
        {
            if (eklenenKm < 0)
                throw new ArgumentException("Eklenen kilometre negatif olamaz.", nameof(eklenenKm));

            MevcutKm += eklenenKm;
        }

        internal void BakimTamamla()
        {
            SonBakimKm = MevcutKm;
            Durum = AracDurumu.Musait;
            AktifSurucu = "-";
        }
    }
}