using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EvTanimlayiciYapiciMetot
{
    public class EvTanimla
    {
        private int oda_sayisi;
        private double metreKareAlani;

        public int odaSayisi {  get; set; }
        public double metrekareAlan {  get; set; }

        public EvTanimla(int oda_sayisi, double metreKareAlani)
        {
            this.odaSayisi = oda_sayisi;
            this.metrekareAlan = metreKareAlani;
        }
    }
}
