using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using SiniflarKalıtım.Siniflar;

namespace SiniflarKalıtım
{
    public partial class Form1 : Form
    {

        public Form1()
        {
            InitializeComponent();
            rdbOgretmen.Checked = true;
        }
        private BindingSource ogrtBindingSource = new BindingSource();
        private List<Ogretmen> ogrtListe = new List<Ogretmen>();
        private List<Mudur> mdrListe = new List<Mudur>();
        private List<TemizlikPersoneli> temizlik_pListe = new List<TemizlikPersoneli>();
        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (rdbOgretmen.Checked)
            {
                Ogretmen ogr = new Ogretmen();
                try
                {
                    ogr.Ad = txtAd.Text;
                    ogr.Soyad = txtSoyad.Text;
                    ogr.Tc = txtTc.Text;
                    ogr.Brans = txtBrans.Text;
                }
                catch 
                {
                    MessageBox.Show("Hatalı Girişte bulundunuz !!!!!");
                }
                try
                {
                    ogr.Maas = Convert.ToInt32(txtMaas.Text.ToString());
                }
                catch(Exception)
                {
                    MessageBox.Show("Sadece Sayı giriniz !!!!!");
                }

                ogrtListe.Add(ogr);
                dgvwOgretmen.DataSource = null;
                dgvwOgretmen.DataSource = ogrtListe;

            }
            else if (rdbMudur.Checked)
            {
                Mudur md = new Mudur();
                try
                {
                    md.Ad = txtAd.Text;
                    md.Soyad = txtSoyad.Text;
                    md.Tc = txtTc.Text;
                    md.Brans = txtBrans.Text;
                }
                catch
                {
                    MessageBox.Show("Hatalı Girişte bulundunuz !!!!!");
                }
                try
                {
                    md.Maas = Convert.ToInt32(txtMaas.Text.ToString());
                }
                catch (Exception)
                {
                    MessageBox.Show("Sadece Sayı giriniz !!!!!");
                }

                mdrListe.Add(md);
                dgvwOgretmen.DataSource = null;
                dgvwOgretmen.DataSource = mdrListe;


            }
            else if (rdbTemizlikP.Checked)
            {
                TemizlikPersoneli tPersoneli = new TemizlikPersoneli();
                try
                {
                    tPersoneli.Ad = txtAd.Text;
                    tPersoneli.Soyad = txtSoyad.Text;
                    tPersoneli.Tc = txtTc.Text;
                    tPersoneli.Brans = txtBrans.Text;
                }
                catch
                {
                    MessageBox.Show("Hatalı Girişte bulundunuz !!!!!");
                }
                try
                {
                    tPersoneli.Maas = Convert.ToInt32(txtMaas.Text.ToString());
                }
                catch (Exception)
                {
                    MessageBox.Show("Sadece Sayı giriniz !!!!!");
                }
                

                temizlik_pListe.Add(tPersoneli);
                dgvwOgretmen.DataSource = null;
                dgvwOgretmen.DataSource = temizlik_pListe;

            }


            txtAd.Clear();
            txtSoyad.Clear();
            txtTc.Clear();
            txtBrans.Clear();
            txtMaas.Clear();

        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (dgvwOgretmen.CurrentRow == null || dgvwOgretmen.CurrentRow.IsNewRow)
            {
                MessageBox.Show("Lütfen silmek için geçerli bir satır seçin.");
                return;
            }

            DialogResult onay = MessageBox.Show(
                "Seçili satırı silmek istediğinize emin misiniz?",
                "Silme Onayı",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (onay == DialogResult.Yes)
            {
                int seciliIndex = dgvwOgretmen.CurrentRow.Index;

                if (dgvwOgretmen.DataSource == ogrtListe && seciliIndex >= 0 && seciliIndex < ogrtListe.Count)
                {
                    ogrtListe.RemoveAt(seciliIndex);
                    dgvwOgretmen.DataSource = null;
                    dgvwOgretmen.DataSource = ogrtListe;
                }
                else if (dgvwOgretmen.DataSource == mdrListe && seciliIndex >= 0 && seciliIndex < mdrListe.Count)
                {
                    mdrListe.RemoveAt(seciliIndex);
                    dgvwOgretmen.DataSource = null;
                    dgvwOgretmen.DataSource = mdrListe;
                }
                else if (dgvwOgretmen.DataSource == temizlik_pListe && seciliIndex >= 0 && seciliIndex < temizlik_pListe.Count)
                {
                    temizlik_pListe.RemoveAt(seciliIndex);
                    dgvwOgretmen.DataSource = null;
                    dgvwOgretmen.DataSource = temizlik_pListe;
                }
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
      
        }

 

        private void dgvwOgretmen_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Başlık satırına (-1) veya en alttaki boş yeni satıra tıklanırsa işlem yapma
            if (e.RowIndex < 0 || dgvwOgretmen.Rows[e.RowIndex].IsNewRow)
            {
                return;
            }

            DataGridViewRow seciliSatir = dgvwOgretmen.Rows[e.RowIndex];

            txtAd.Text = seciliSatir.Cells["Ad"].Value?.ToString() ?? string.Empty;
            txtSoyad.Text = seciliSatir.Cells["Soyad"].Value?.ToString() ?? string.Empty;
            txtTc.Text = seciliSatir.Cells["Tc"].Value?.ToString() ?? string.Empty;
            txtBrans.Text = seciliSatir.Cells["Brans"].Value?.ToString() ?? string.Empty;
            txtMaas.Text = seciliSatir.Cells["Maas"].Value?.ToString() ?? string.Empty;
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (dgvwOgretmen.CurrentRow == null || dgvwOgretmen.CurrentRow.IsNewRow)
            {
                MessageBox.Show("Lütfen güncellemek için geçerli bir satır seçin.");
                return;
            }

            int seciliIndex = dgvwOgretmen.CurrentRow.Index;
            if (seciliIndex < 0)
            {
                return;
            }

            if (!int.TryParse(txtMaas.Text.Trim(), out int yeniMaas))
            {
                MessageBox.Show("Lütfen maaş alanına geçerli bir sayı girin.");
                return;
            }

            if (dgvwOgretmen.DataSource == ogrtListe && seciliIndex < ogrtListe.Count)
            {
                Ogretmen seciliOgr = ogrtListe[seciliIndex];
                seciliOgr.Ad = txtAd.Text;
                seciliOgr.Soyad = txtSoyad.Text;
                seciliOgr.Tc = txtTc.Text;
                seciliOgr.Brans = txtBrans.Text;
                seciliOgr.Maas = yeniMaas;

                dgvwOgretmen.DataSource = null;
                dgvwOgretmen.DataSource = ogrtListe;
            }
            else if (dgvwOgretmen.DataSource == mdrListe && seciliIndex < mdrListe.Count)
            {
                Mudur seciliMdr = mdrListe[seciliIndex];
                seciliMdr.Ad = txtAd.Text;
                seciliMdr.Soyad = txtSoyad.Text;
                seciliMdr.Tc = txtTc.Text;
                seciliMdr.Brans = txtBrans.Text;
                seciliMdr.Maas = yeniMaas;

                dgvwOgretmen.DataSource = null;
                dgvwOgretmen.DataSource = mdrListe;
            }
            else if (dgvwOgretmen.DataSource == temizlik_pListe && seciliIndex < temizlik_pListe.Count)
            {
                TemizlikPersoneli seciliPersonel = temizlik_pListe[seciliIndex];
                seciliPersonel.Ad = txtAd.Text;
                seciliPersonel.Soyad = txtSoyad.Text;
                seciliPersonel.Tc = txtTc.Text;
                seciliPersonel.Brans = txtBrans.Text;
                seciliPersonel.Maas = yeniMaas;

                dgvwOgretmen.DataSource = null;
                dgvwOgretmen.DataSource = temizlik_pListe;
            }

            MessageBox.Show("Kayıt güncellendi.");
        }
    }
}
