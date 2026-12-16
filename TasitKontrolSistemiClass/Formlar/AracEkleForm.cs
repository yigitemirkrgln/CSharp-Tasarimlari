using System;
using System.Windows.Forms;

namespace TasitYonetimSistemi
{
    public partial class AracEkleForm : Form
    {
        public Arac OlusturulanArac { get; private set; }

        public AracEkleForm()
        {
            InitializeComponent();
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtYeniPlaka.Text))
            {
                MessageBox.Show("Plaka alanı boş bırakılamaz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtYeniPlaka.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtMarkaModel.Text))
            {
                MessageBox.Show("Marka / Model alanı boş bırakılamaz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMarkaModel.Focus();
                return;
            }

            if (!double.TryParse(txtBaslangicKm.Text, out double baslangicKm) || baslangicKm < 0)
            {
                MessageBox.Show("Geçerli bir başlangıç kilometresi girin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtBaslangicKm.Focus();
                return;
            }

            if (!double.TryParse(txtBakimAraligi.Text, out double bakimAraligi) || bakimAraligi <= 0)
            {
                MessageBox.Show("Bakım aralığı sıfırdan büyük bir sayı olmalıdır.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtBakimAraligi.Focus();
                return;
            }

            try
            {
                OlusturulanArac = new Arac(
                    txtYeniPlaka.Text,
                    txtMarkaModel.Text.Trim(),
                    (int)numYil.Value,
                    baslangicKm,
                    bakimAraligi
                );

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnIptal_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}