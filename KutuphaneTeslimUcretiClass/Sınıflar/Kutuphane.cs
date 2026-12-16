using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KutuphaneTeslimUcretiClass.Sınıflar
{
    public class Kutuphane
    {
        private int _gecikme;
        private int _cezaTutari;
        private string _kitapAdi { get; set; }

        public Kutuphane(int _gecikme, int _cezaTutari,string kitapAdi) 
        {
            gecikme = _gecikme;
            cezaTutari = _cezaTutari;
            kitapAdi = _kitapAdi;
        }
        public int gecikme
        {
            get 
            { 
                return _gecikme; 
            }

            set
            {
                if (value < 0)
                {
                    _gecikme = 0;
                }
                else
                {
                    _gecikme = value;
                }   
            }
        }

        public int cezaTutari
        {
            get
            {
                return _cezaTutari * GecikmeOrani();
            }

            set
            {
                if (value < 0)
                { 
                    _cezaTutari = 5;
                }
                else
                {
                    _cezaTutari = value;
                }

            } 
        }

        public int GecikmeOrani()
        {
            return gecikme;
        }

        public int CezaTutariHesapla()
        {
            return gecikme * cezaTutari;
        }
    }
}
