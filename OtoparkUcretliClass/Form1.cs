using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using OtoparkUcretliClass.Sınıflar;

namespace OtoparkUcretliClass
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnHesapla_Click(object sender, EventArgs e)
        {
            int ucret, sure;
            string plaka;

            ucret = Convert.ToInt32(txtSaatlikUcret.Text);
            sure = Convert.ToInt32(txtGecirilenSure.Text);
            plaka = txtPlaka.Text;

            OtoparkUcret otoparkUcret = new OtoparkUcret(plaka,sure,ucret);

            if (sure <=1)
            {
                otoparkUcret.IlkSaatUcretiniGetir();
                lbHesaplama.Items.Add("Plaka : " + plaka + " " + "Ücret : " + otoparkUcret.UcretHesapla() + " TL");
            }
            else
            {
                lbHesaplama.Items.Add("Plaka : " + plaka + " " + "Ücret : " + otoparkUcret.UcretHesapla() + " TL");
            }
        }
    }
}
