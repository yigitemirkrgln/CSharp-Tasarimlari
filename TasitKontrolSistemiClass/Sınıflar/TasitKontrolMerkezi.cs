using System;
using System.Collections.Generic;
using System.Linq;

namespace TasitYonetimSistemi
{
    public class IslemSonucu
    {
        public bool Basarili { get; set; }
        public string Mesaj { get; set; }

        public static IslemSonucu Ok(string mesaj) => new IslemSonucu { Basarili = true, Mesaj = mesaj };
        public static IslemSonucu Hata(string mesaj) => new IslemSonucu { Basarili = false, Mesaj = mesaj };
    }

    public class TasitKontrolMerkezi
    {
        private readonly List<Arac> _araclar = new List<Arac>();
        private readonly List<string> _islemKayitlari = new List<string>();

        public event Action<string> KayitEklendi;

        public IReadOnlyList<Arac> Araclar => _araclar.AsReadOnly();
        public IReadOnlyList<string> IslemKayitlari => _islemKayitlari.AsReadOnly();

        public IslemSonucu AracEkle(Arac arac)
        {
            if (arac == null)
                return IslemSonucu.Hata("Geçersiz araç nesnesi.");

            if (_araclar.Any(a => a.Plaka.Equals(arac.Plaka, StringComparison.OrdinalIgnoreCase)))
                return IslemSonucu.Hata($"{arac.Plaka} plakalı araç zaten sistemde kayıtlı.");

            _araclar.Add(arac);
            LogYaz($"{arac.Plaka} ({arac.MarkaModel}) sisteme eklendi.");
            return IslemSonucu.Ok($"{arac.Plaka} başarıyla eklendi.");
        }

        public IslemSonucu GorevBaslat(string plaka, string surucuAdi)
        {
            var arac = PlakaBul(plaka);
            if (arac == null)
                return IslemSonucu.Hata("Araç bulunamadı.");

            if (string.IsNullOrWhiteSpace(surucuAdi))
                return IslemSonucu.Hata("Sürücü adı girilmelidir.");

            if (arac.Durum != AracDurumu.Musait)
                return IslemSonucu.Hata($"{arac.Plaka} şu anda müsait değil (Durum: {arac.Durum}).");

            if (arac.BakimZamaniGeldiMi)
                return IslemSonucu.Hata($"{arac.Plaka} bakım limitini aştı. Göreve çıkmadan önce bakıma alınmalıdır.");

            arac.Durum = AracDurumu.Gorevde;
            arac.AktifSurucu = surucuAdi.Trim();

            LogYaz($"{arac.Plaka} aracına '{arac.AktifSurucu}' görevlendirildi.");
            return IslemSonucu.Ok($"{arac.Plaka} görevde olarak işaretlendi.");
        }

        public IslemSonucu GorevBitir(string plaka, double yapilanKm)
        {
            var arac = PlakaBul(plaka);
            if (arac == null)
                return IslemSonucu.Hata("Araç bulunamadı.");

            if (arac.Durum != AracDurumu.Gorevde)
                return IslemSonucu.Hata($"{arac.Plaka} şu an görevde değil.");

            try
            {
                arac.KmEkle(yapilanKm);
            }
            catch (ArgumentException ex)
            {
                return IslemSonucu.Hata(ex.Message);
            }

            string eskiSurucu = arac.AktifSurucu;
            arac.AktifSurucu = "-";

            if (arac.BakimZamaniGeldiMi)
            {
                arac.Durum = AracDurumu.Bakimda;
                LogYaz($"{arac.Plaka} ({eskiSurucu}) görevi {yapilanKm} km ile bitirdi. Bakım limiti dolduğu için BAKIMA alındı.");
                return IslemSonucu.Ok($"Görev tamamlandı. {arac.Plaka} bakım eşiğine ulaştığı için bakıma alındı.");
            }

            arac.Durum = AracDurumu.Musait;
            LogYaz($"{arac.Plaka} ({eskiSurucu}) görevi {yapilanKm} km ile bitirdi. Yeni km: {arac.MevcutKm}.");
            return IslemSonucu.Ok($"Görev tamamlandı. Güncel kilometre: {arac.MevcutKm:N0} km.");
        }

        public IslemSonucu ArizaBildir(string plaka, string aciklama)
        {
            var arac = PlakaBul(plaka);
            if (arac == null)
                return IslemSonucu.Hata("Araç bulunamadı.");

            arac.Durum = AracDurumu.Arizali;
            arac.AktifSurucu = "-";

            string detay = string.IsNullOrWhiteSpace(aciklama) ? "Belirtilmedi" : aciklama.Trim();
            LogYaz($"ARIZA - {arac.Plaka}: {detay}");
            return IslemSonucu.Ok($"{arac.Plaka} arızalı durumuna geçirildi.");
        }

        public IslemSonucu BakimaAlVeTamamla(string plaka)
        {
            var arac = PlakaBul(plaka);
            if (arac == null)
                return IslemSonucu.Hata("Araç bulunamadı.");

            arac.BakimTamamla();
            LogYaz($"{arac.Plaka} bakımı tamamlandı ({arac.MevcutKm:N0} km). Araç müsait.");
            return IslemSonucu.Ok($"{arac.Plaka} bakımı tamamlandı ve tekrar göreve hazır.");
        }

        public List<Arac> DurumaGoreFiltrele(AracDurumu? durum)
        {
            if (!durum.HasValue)
                return _araclar.ToList();

            return _araclar.Where(a => a.Durum == durum.Value).ToList();
        }

        public (int Toplam, int Musait, int Gorevde, int BakimVeyaAriza) OzetGetir()
        {
            int toplam = _araclar.Count;
            int musait = _araclar.Count(a => a.Durum == AracDurumu.Musait);
            int gorevde = _araclar.Count(a => a.Durum == AracDurumu.Gorevde);
            int bakimAriza = _araclar.Count(a => a.Durum == AracDurumu.Bakimda || a.Durum == AracDurumu.Arizali);

            return (toplam, musait, gorevde, bakimAriza);
        }

        private Arac PlakaBul(string plaka)
        {
            if (string.IsNullOrWhiteSpace(plaka))
                return null;

            return _araclar.FirstOrDefault(a => a.Plaka.Equals(plaka.Trim(), StringComparison.OrdinalIgnoreCase));
        }

        private void LogYaz(string mesaj)
        {
            string satir = $"[{DateTime.Now:dd.MM.yyyy HH:mm}] {mesaj}";
            _islemKayitlari.Insert(0, satir);
            KayitEklendi?.Invoke(satir);
        }
    }
}