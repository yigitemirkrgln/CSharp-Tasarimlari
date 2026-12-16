using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OtoparkUcretliClass.Sınıflar
{
    public class OtoparkUcret
    {
        private string _plaka { get; set; }
        private int _otoparkSuresi, _ucret;

        public OtoparkUcret(string plaka, int otoparkSuresi, int ucret)
        {
            _plaka = plaka;
            _otoparkSuresi = otoparkSuresi;
            _ucret = ucret;
        }

        public int otoparkSuresi
        {
            get
            {
                return _otoparkSuresi;
            }

            set
            {
                if (_otoparkSuresi < 1)
                    otoparkSuresi = 1;
                _otoparkSuresi = value;
            }
        }

        public int Ucret
        {
            get 
            {
                return _ucret;
            }

            set 
            {
                if (_ucret <= 0)
                    _ucret = 25;
                _ucret = value;
            }
        }

        public int IlkSaatUcretiniGetir()
        {
            return Ucret = 40;
        }

        public int UcretHesapla()
        {
            return Ucret * otoparkSuresi;
        }
    }
}
