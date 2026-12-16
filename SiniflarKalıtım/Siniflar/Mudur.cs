using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SiniflarKalıtım.Siniflar
{
    public class Mudur : OkulPersoneli
    {
        public string AdSoyad()
        {
            return "Müdür : " + Ad + " " + Soyad + " | Branş : " + Brans + " | Maas : " + Maas + "| TC : " + Tc;
        }
    }
}
