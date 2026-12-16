using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using KutuphaneTeslimUcretiClass.Sınıflar;

namespace KutuphaneTeslimUcretiClass
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnHesapla_Click(object sender, EventArgs e)
        {
            int gecikme, cezaTutar;
            string kitapAdi;

            gecikme = Convert.ToInt32(txtGecikmeGunu.Text);
            kitapAdi = txtKitapAdi.Text;
            cezaTutar = Convert.ToInt32(txtCezaTutari.Text);

            Kutuphane kutuphane = new Kutuphane(gecikme, cezaTutar, kitapAdi);

            try
            {
                lbGecikmeTutari.Items.Add(kitapAdi.ToString() +" " + kutuphane.GecikmeOrani() + " Gün Gecikme" + " "+ kutuphane.CezaTutariHesapla()+ " TL");
            }
            catch
            {
                MessageBox.Show("Bir Hata Oluştu!", "HATA", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
