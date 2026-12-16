using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AkilliKutuphaneUyeYonetimi.Classes
{
    public class OgrenciUye : Kisi
    {
        public string OkulNo { get; set; }

        public OgrenciUye(string ad, string soyad) : base (ad,soyad)
        {
            _cezaOrani = 2.5m;
        }

        public string KitapOduncAl(string kitapAdi)
        {
            return $"{TamAd}, '{kitapAdi}' kitabını standart 15 günlüğüne aldı.";
        }

        public string KitapOduncAl(string kitapAdi,int ozelGun)
        {
            return $"{TamAd}, '{kitapAdi}' kitabını {ozelGun} günlüğüne aldı.";
        }


    }
}
