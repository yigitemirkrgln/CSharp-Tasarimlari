using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using UrunClass.Sınıflar;

namespace OgrenciUniversiteClass
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtOgrenciNo.Text) || string.IsNullOrWhiteSpace(txtAdSoyad.Text))
            {
                MessageBox.Show("Öğrenci numarası ve ad soyad boş bırakılamaz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!double.TryParse(txtVize.Text, out double vize) || !double.TryParse(txtFinal.Text, out double final))
            {
                MessageBox.Show("Vize ve final notları geçerli bir sayı olmalıdır.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            //Ogrenci ogr = new Ogrenci()
            //{
            //    AdSoyad = txtAdSoyad.Text,
            //    OgrenciNo = txtOgrenciNo.Text,
            //    Bolum = txtBolum.Text

            //};

            Ogrenci yeniOgrenci = new Ogrenci(
                txtOgrenciNo.Text.Trim(),
                txtAdSoyad.Text.Trim(),
                txtBolum.Text.Trim(),
                vize,
                final
            );

            // Doğrudan ListBox'ın kendi Items koleksiyonuna ekleniyor
            lstOgrenciler.Items.Add(yeniOgrenci);
            AlanlariTemizle();
        }
        private void AlanlariTemizle()
        {
            txtOgrenciNo.Clear();
            txtAdSoyad.Clear();
            txtBolum.Clear();
            txtVize.Clear();
            txtFinal.Clear();
            txtOgrenciNo.Focus();
        }
    }

}
