using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DaireAlanYapiciMetot
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            

        }

        private void btnHesapla_Click(object sender, EventArgs e)
        {
            Daire alan = new Daire(Convert.ToDouble(txtYaricap.Text));          

           double toplam = alan.AlanHesapla();
           MessageBox.Show("Dairenin Alanı : " + toplam,"ALAN HESABI",MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
