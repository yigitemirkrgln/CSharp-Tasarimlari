using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassFaturaHesapla.Sınıflar
{
    public class ElektrikFaturasi
    {
        private int oncekiEndeks, sonEndeks, birimFiyat;

        public ElektrikFaturasi(int oncekiEndeks, int sonEndeks, int birimFiyat)
        {
            this.oncekiEndeks = oncekiEndeks;
            this.sonEndeks = sonEndeks;
            this.birimFiyat = birimFiyat;
        }

        public int TuketimHesapla()
        {
            if (sonEndeks < oncekiEndeks)
            {
                sonEndeks = oncekiEndeks * 2;
            }
            return sonEndeks - oncekiEndeks;
        }

        public int FaturaTutariHesapla()
        {
            if (sonEndeks - oncekiEndeks <= 240)
            {
                birimFiyat = 3;
                return (sonEndeks - oncekiEndeks) * birimFiyat;
            }
            else
            {
                  birimFiyat = 5;
                return (sonEndeks - oncekiEndeks) * birimFiyat;
            }
        }
    }
}
