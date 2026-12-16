using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KutuphaneNTP.Siniflar
{
    public sealed class OgretmenUye :Kisi
    {
        public OgretmenUye(string ad, string soyad) : base(ad, soyad) // Ad ve soyadı üstsınıfa gönderir
        {
            _cezaOrani = 1.0m; // Öğretmenler için günlük gecikme cezası 1 TL olarak belirlenir
        }

        public override decimal GecikmeCezasiHesapla(int gecikenGun)
        {

            if (gecikenGun <= 3)

            {
                return 0;
            }
            return base.GecikmeCezasiHesapla(gecikenGun - 3);
            
        }

        public override string KimlikKartiYazdir()
        {
            return $"AKADEMİK KART | {TamAd}"; // Zorunlu abstract metot gövdesi
        }

        public override string BildirimGonder(string mesaj)
        {
            return $"[Öncelikli SMS] Hocamız {TamAd}: {mesaj}"; // Öğretmene SMS
        }
    }
}
