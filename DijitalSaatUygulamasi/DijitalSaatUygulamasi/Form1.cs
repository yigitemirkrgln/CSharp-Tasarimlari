using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DijitalSaatUygulamasi.Classlar;

namespace DijitalSaatUygulamasi
{
    public partial class Form1 : Form
    {
        private DijitalSaat _saat = new DijitalSaat();
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            timer1.Start();
            timer1.Enabled = true;
            lblSaat.Text = _saat.SaatGuncelle();
            lblTarih.Text = _saat.TarihGoster();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            lblSaat.Text = _saat.SaatGuncelle();
            lblTarih.Text = _saat.TarihGoster();
        }
    }
}
