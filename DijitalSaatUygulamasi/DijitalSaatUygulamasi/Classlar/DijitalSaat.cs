using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DijitalSaatUygulamasi.Classlar
{
    public class DijitalSaat
    {
        private CultureInfo _kultur;

        public DijitalSaat(string kulturKodu = "tr-TR")
        { 
            _kultur = new CultureInfo(kulturKodu);
        }

        public string SaatGuncelle()
        {
            return DateTime.Now.ToString("HH:mm:ss", _kultur);
        }

        public string TarihGoster()
        {
            return DateTime.Now.ToString("dd MMMM yyyy dddd", _kultur);
        }
    }
}
