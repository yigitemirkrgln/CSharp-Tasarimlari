using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EvTanimlayiciYapiciMetot
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            EvTanimla ev = new EvTanimla(Convert.ToInt32(txtOdaSayi.Text), Convert.ToDouble(txtAlan.Text))
            {
                //metrekareAlan = Convert.ToInt32(txtAlan.Text),
                //odaSayisi = Convert.ToInt32(txtOdaSayi.Text),
            };

            MessageBox.Show("Eviniz " + ev.odaSayisi + " Odalı, " + ev.metrekareAlan + " Metrekarelik olarak kayıtlara geçildi.","KAYDEDİLDİ",MessageBoxButtons.OK,MessageBoxIcon.Information);
        }
    }
}
