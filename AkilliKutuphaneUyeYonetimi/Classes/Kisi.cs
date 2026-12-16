using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AkilliKutuphaneUyeYonetimi.Classes
{
    public class Kisi
    {

        public enum UyeTipi
        {
            Ogrenci = 1, Ogretmen = 2
        }

        private string _ad;
        private string _soyad;
        protected decimal _cezaOrani;

        public string Ad
        {
            get
            {
                return _ad;
            }
            set
            {
                _ad = string.IsNullOrWhiteSpace(value) ? "İsimsiz" : value.Trim();
            }
        }

        public string Soyad
        {
            get
            {
                return _soyad;
            }
            set
            {
                _soyad = string.IsNullOrWhiteSpace(value) ? "Soyadsız" : value.Trim();
            }
        }

        public string TamAd => $"{Ad} {Soyad}";

        public Kisi (string ad, string soyad)
        {
            Ad = ad;   
            Soyad = soyad;
            _cezaOrani = 3.0m;
        }
        
        public virtual decimal GecikmeCezasiHesapla(int gecikenGun)
        {
            return gecikenGun * _cezaOrani;
        }


    }
}
