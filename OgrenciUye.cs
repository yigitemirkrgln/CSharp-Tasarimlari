using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KutuphaneNTP.Siniflar
{
    public class OgrenciUye :Kisi
    {
        public string OkulNo {  get; set; }


        public OgrenciUye(string ad, string soyad) : base(ad, soyad)
        {
            _cezaOrani = 2.5m;
            
           
            
            
        }

        //Overloading Metdo Aşırı Yükleme
        public string KitapOduncAl(string kitapAdi) // 1. İmza: Sadece kitap adı verilirse 15 gün varsayar
        {
            return $"{TamAd}, '{kitapAdi}' kitabını standart 15 günlüğüne aldı.";
        }
        public string KitapOduncAl(string kitapAdi, int ozelGun) // 2. İmza: Özel gün sayısı belirtilirse onu kullanır
        {
            return $"{TamAd}, '{kitapAdi}' kitabını {ozelGun} günlüğüne aldı.";

        }

        public override string KimlikKartiYazdir()
        {
            return $"ÖĞRENCİ KARTI | {TamAd}"; // Zorunlu abstract metot gövdesi
        }

        public override string BildirimGonder(string mesaj)
        {
            return $"[E-Posta] Öğrenci {TamAd}: {mesaj}"; // Öğrenciye e-posta

        }


    }
}
