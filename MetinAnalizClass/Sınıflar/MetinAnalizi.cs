using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MetinAnalizClass.Sınıflar
{
    public class MetinAnalizi
    {
        private string _metin;

        public string Metin
        {
            get
            {
                return _metin;
            }
            set
            {
                if (_metin.Length <= 0)
                {
                    _metin = "Metin Girilmedi.";
                }
                else
                {
                    _metin.Trim();
                    _metin = value;
                }
            }
        }
        public MetinAnalizi(string metin)
        {
            _metin = metin;
        }

        public int KarakterSayisiGetir()
        {
            return _metin.Length;
        }

        public int KelimeSayisiGetir()
        {
            int boslukSayisi = 0;
            for (int i = 0; i < _metin.Length; i++)
            {
                if (_metin[i] == ' ')
                {
                    boslukSayisi++;
                }
            }
            return boslukSayisi+1;

        }

        public bool UzunMetinMi()
        {
            if (_metin.Length > 100)
            {
                return true;
            }
            else
            { 
                return false;
            }
        }
    }
}
