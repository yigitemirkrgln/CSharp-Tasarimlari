using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KutuphaneNTP.Siniflar
{
    public abstract class Kisi :IBildirimGonderebilir
    {

        public enum UyeTipi
        {
            Ogrenci = 1,
            Ogretmen = 2
        }
        
        private string _ad; 
        private string _soyad;
        protected decimal _cezaOrani; // protected: Sadece bu sınıf ve buradan miras alan alt sınıflar erişebilir

        public string Ad
        {
            get { return _ad; } 
                                // Yazma bloğu: Boş metin girilirse "İsimsiz" atar, girilmişse baş/son boşlukları   temizler
            set { _ad = string.IsNullOrWhiteSpace(value) ? "İsimsiz" : value.Trim(); }
        }
        public string Soyad
        {
            get { return _soyad; } // Okuma bloğu: _soyad değerini döndürür
            set { _soyad = string.IsNullOrWhiteSpace(value) ? "Soyadsız" : value.Trim(); }
        }

        public string TamAd=> $"{Ad} {Soyad}";

        public string TamAd2() 
        {
            return Ad+ " "+ Soyad;
        
        }

        public Kisi(string ad,string soyad)
        {
            Ad = ad;
            Soyad = soyad;
            _cezaOrani = 3.0m;
        }

        public virtual decimal GecikmeCezasiHesapla(int gecikenGun)
        {
            return gecikenGun * _cezaOrani;
        }

        public virtual string BildirimGonder(string mesaj)
        {
            return $"[Genel] {TamAd} : {mesaj}";
        }

        //Sözleşme ... kim ki bu classs ı kalıtım alırsa bu sablona göre bu metoduun gövdesini yazmak zorunda...
        public abstract string KimlikKartiYazdir();
    }
}
