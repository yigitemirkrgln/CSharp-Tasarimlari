using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MetinAnalizClass.Sınıflar;

namespace MetinAnalizClass
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnAnalizEt_Click(object sender, EventArgs e)
        {
            string metin = txtMetin.Text;

            MetinAnalizi analiz = new MetinAnalizi(metin);


          
            if (metin.Length > 0)
            {

                if (analiz.UzunMetinMi())
                {
                    lbAnaliz.Items.Add("Metniniz Uzundur. (100 karakter)");
                }
                else
                {
                    lbAnaliz.Items.Add("Metniniz Uzun değildir. (100 karakter)");
                }
                lbAnaliz.Items.Add("Metin : " + metin);
                lbAnaliz.Items.Add("Karakter Sayısı : " + analiz.KarakterSayisiGetir());
                lbAnaliz.Items.Add("Kelime Sayısı : " + analiz.KelimeSayisiGetir());
            }
            else
            {
                MessageBox.Show("Metin Girilmedi!","HATA",MessageBoxButtons.OK,MessageBoxIcon.Error);
            }

            txtMetin.Clear();
        }
    }
}
