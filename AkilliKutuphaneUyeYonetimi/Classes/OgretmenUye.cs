using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AkilliKutuphaneUyeYonetimi.Classes
{
    public sealed class OgretmenUye : Kisi
    {
        public OgretmenUye(string ad, string soyad) : base(ad, soyad)
        {
            _cezaOrani = 1.0m;
        }


        public override decimal GecikmeCezasiHesapla(int gecikenGun)
        {
            if (gecikenGun <= 3) return 0;
            return base.GecikmeCezasiHesapla(gecikenGun - 3);
        }
    }
}
