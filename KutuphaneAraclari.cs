using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KutuphaneNTP.Siniflar
{
    public static class KutuphaneAraclari
    {
        public static int ToplamUyeSayisi { get; set; } = 0; // Program boyunca tek bir bellek   adresinde tutulan ortak sayaç
        public static void CezaVeIndirimHesapla(ref decimal ceza, out string mesaj)
        {
            if(ceza > 20)
            {
                ceza *= 0.80m;
                mesaj = "%20 Kampanya İndirimi Uygulandı";
            }
            else
            {
                mesaj = "Standart tarifer Uygulandı";
            }
        }

        public static string MakbuzOlustur(string uyeAdi, decimal tutar, string birim = "TL")
        {
            return $"Makbuz -> Üye: {uyeAdi} | Tutar: {tutar:N2} {birim}"; // :N2 formatı sayıyı 2 ondalık basamakla gösterir
        }
    }
}
