using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DaireAlanYapiciMetot
{
    public class Daire
    {
       private readonly double pi=Math.PI;
       public double yaricap;
        public Daire(double _yaricap) 
        {   
            yaricap = _yaricap;
        }

        public double AlanHesapla()
        {
            return pi*(yaricap*yaricap);
        }
    }
}
