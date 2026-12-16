using System;
using System.Windows.Forms;

namespace TasitYonetimSistemi
{
    partial class AracEkleForm
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblYeniPlaka;
        private Label lblMarkaModel;
        private Label lblYil;
        private Label lblBaslangicKm;
        private Label lblBakimAraligi;
        private TextBox txtYeniPlaka;
        private TextBox txtMarkaModel;
        private NumericUpDown numYil;
        private TextBox txtBaslangicKm;
        private TextBox txtBakimAraligi;
        private Button btnKaydet;
        private Button btnIptal;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblYeniPlaka = new Label();
            this.lblMarkaModel = new Label();
            this.lblYil = new Label();
            this.lblBaslangicKm = new Label();
            this.lblBakimAraligi = new Label();
            this.txtYeniPlaka = new TextBox();
            this.txtMarkaModel = new TextBox();
            this.numYil = new NumericUpDown();
            this.txtBaslangicKm = new TextBox();
            this.txtBakimAraligi = new TextBox();
            this.btnKaydet = new Button();
            this.btnIptal = new Button();

            ((System.ComponentModel.ISupportInitialize)(this.numYil)).BeginInit();
            this.SuspendLayout();

            // Plaka
            this.lblYeniPlaka.AutoSize = true;
            this.lblYeniPlaka.Left = 18;
            this.lblYeniPlaka.Top = 18;
            this.lblYeniPlaka.Text = "Plaka:";

            this.txtYeniPlaka.Left = 18;
            this.txtYeniPlaka.Top = 38;
            this.txtYeniPlaka.Width = 280;

            // Marka / Model
            this.lblMarkaModel.AutoSize = true;
            this.lblMarkaModel.Left = 18;
            this.lblMarkaModel.Top = 72;
            this.lblMarkaModel.Text = "Marka / Model:";

            this.txtMarkaModel.Left = 18;
            this.txtMarkaModel.Top = 92;
            this.txtMarkaModel.Width = 280;

            // Model Yılı
            this.lblYil.AutoSize = true;
            this.lblYil.Left = 18;
            this.lblYil.Top = 126;
            this.lblYil.Text = "Model Yılı:";

            this.numYil.Left = 18;
            this.numYil.Top = 146;
            this.numYil.Width = 120;
            this.numYil.Minimum = 1980;
            this.numYil.Maximum = 2030;
            this.numYil.Value = 2024;

            // Başlangıç KM
            this.lblBaslangicKm.AutoSize = true;
            this.lblBaslangicKm.Left = 18;
            this.lblBaslangicKm.Top = 180;
            this.lblBaslangicKm.Text = "Başlangıç KM:";

            this.txtBaslangicKm.Left = 18;
            this.txtBaslangicKm.Top = 200;
            this.txtBaslangicKm.Width = 280;
            this.txtBaslangicKm.Text = "0";

            // Bakım Aralığı (KM)
            this.lblBakimAraligi.AutoSize = true;
            this.lblBakimAraligi.Left = 18;
            this.lblBakimAraligi.Top = 234;
            this.lblBakimAraligi.Text = "Bakım Aralığı (KM):";

            this.txtBakimAraligi.Left = 18;
            this.txtBakimAraligi.Top = 254;
            this.txtBakimAraligi.Width = 280;
            this.txtBakimAraligi.Text = "15000";

            // Butonlar
            this.btnKaydet.Left = 18;
            this.btnKaydet.Top = 296;
            this.btnKaydet.Width = 132;
            this.btnKaydet.Height = 34;
            this.btnKaydet.Text = "Kaydet";
            this.btnKaydet.Click += new EventHandler(this.btnKaydet_Click);

            this.btnIptal.Left = 166;
            this.btnIptal.Top = 296;
            this.btnIptal.Width = 132;
            this.btnIptal.Height = 34;
            this.btnIptal.Text = "İptal";
            this.btnIptal.Click += new EventHandler(this.btnIptal_Click);

            // Form Ayarları
            this.ClientSize = new System.Drawing.Size(320, 350);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterParent;
            this.Controls.Add(this.lblYeniPlaka);
            this.Controls.Add(this.txtYeniPlaka);
            this.Controls.Add(this.lblMarkaModel);
            this.Controls.Add(this.txtMarkaModel);
            this.Controls.Add(this.lblYil);
            this.Controls.Add(this.numYil);
            this.Controls.Add(this.lblBaslangicKm);
            this.Controls.Add(this.txtBaslangicKm);
            this.Controls.Add(this.lblBakimAraligi);
            this.Controls.Add(this.txtBakimAraligi);
            this.Controls.Add(this.btnKaydet);
            this.Controls.Add(this.btnIptal);
            this.Text = "Yeni Araç Ekle";

            ((System.ComponentModel.ISupportInitialize)(this.numYil)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}