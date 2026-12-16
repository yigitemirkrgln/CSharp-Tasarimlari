using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ClassFaturaHesapla.Sınıflar;

namespace ClassFaturaHesapla
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnHesapla_Click(object sender, EventArgs e)
        {
            int ilkEndeks, sonEndeks, birimFiyat;

            ilkEndeks = Convert.ToInt32(txtOncekiEndeks.Text);
            sonEndeks = Convert.ToInt32(txtSonEndeks.Text);
            birimFiyat = 0;

            ElektrikFaturasi fatura = new ElektrikFaturasi(ilkEndeks, sonEndeks, birimFiyat);

            fatura.TuketimHesapla();
            if (sonEndeks - ilkEndeks <= 240)
            {
                birimFiyat = 3;
            }
            else
            {
                birimFiyat = 5;
            }
            lblFaturaTutari.Text = fatura.FaturaTutariHesapla().ToString();
            lblBirimFiyat.Text = birimFiyat.ToString();
        }
    }
}
