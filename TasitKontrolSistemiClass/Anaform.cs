using System;
using System.Windows.Forms;

namespace TasitYonetimSistemi
{
    public partial class AnaForm : Form
    {
        private readonly TasitKontrolMerkezi _merkez = new TasitKontrolMerkezi();

        public AnaForm()
        {
            InitializeComponent();
            _merkez.KayitEklendi += satir => lstLoglar.Items.Insert(0, satir);
        }

        private void AnaForm_Load(object sender, EventArgs e)
        {
            _merkez.AracEkle(new Arac("06 ABC 123", "Ford Transit", 2022, 42000, 15000));
            _merkez.AracEkle(new Arac("34 DEF 456", "Renault Kangoo", 2023, 18500, 15000));
            _merkez.AracEkle(new Arac("06 GHI 789", "Mercedes Sprinter", 2021, 89800, 15000));

            GridYenile();
        }

        private void dgvAraclar_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvAraclar.CurrentRow?.DataBoundItem is Arac seciliArac)
            {
                txtPlaka.Text = seciliArac.Plaka;
            }
        }

        private void btnGorevBaslat_Click(object sender, EventArgs e)
        {
            var sonuc = _merkez.GorevBaslat(txtPlaka.Text, txtSurucu.Text);
            MessageBox.Show(sonuc.Mesaj, "Bilgi", MessageBoxButtons.OK,
                sonuc.Basarili ? MessageBoxIcon.Information : MessageBoxIcon.Warning);

            if (sonuc.Basarili)
                GridYenile();
        }

        private void btnGorevBitir_Click(object sender, EventArgs e)
        {
            if (!double.TryParse(txtKm.Text, out double km))
            {
                MessageBox.Show("Geçerli bir kilometre değeri girin.");
                return;
            }

            var sonuc = _merkez.GorevBitir(txtPlaka.Text, km);
            MessageBox.Show(sonuc.Mesaj);
            GridYenile();
        }

        private void btnBakimTamamla_Click(object sender, EventArgs e)
        {
            var sonuc = _merkez.BakimaAlVeTamamla(txtPlaka.Text);
            MessageBox.Show(sonuc.Mesaj);
            GridYenile();
        }

        private void GridYenile()
        {
            dgvAraclar.DataSource = null;
            dgvAraclar.DataSource = _merkez.DurumaGoreFiltrele(null);

            var ozet = _merkez.OzetGetir();
            lblOzet.Text = $"Toplam: {ozet.Toplam} | Müsait: {ozet.Musait} | Görevde: {ozet.Gorevde} | Bakım/Arıza: {ozet.BakimVeyaAriza}";
        }

    }
}