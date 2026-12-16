using System;
using System.Drawing;
using System.Windows.Forms;

namespace TasitYonetimSistemi
{
    partial class AnaForm
    {
        private System.ComponentModel.IContainer components = null;
        private DataGridView dgvAraclar;
        private ListBox lstLoglar;
        private Label lblOzet;
        private Label lblPlaka;
        private Label lblSurucu;
        private Label lblKm;
        private TextBox txtPlaka;
        private TextBox txtSurucu;
        private TextBox txtKm;
        private Button btnGorevBaslat;
        private Button btnGorevBitir;
        private Button btnBakimTamamla;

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
            this.dgvAraclar = new DataGridView();
            this.lstLoglar = new ListBox();
            this.lblOzet = new Label();
            this.lblPlaka = new Label();
            this.lblSurucu = new Label();
            this.lblKm = new Label();
            this.txtPlaka = new TextBox();
            this.txtSurucu = new TextBox();
            this.txtKm = new TextBox();
            this.btnGorevBaslat = new Button();
            this.btnGorevBitir = new Button();
            this.btnBakimTamamla = new Button();

            ((System.ComponentModel.ISupportInitialize)(this.dgvAraclar)).BeginInit();
            this.SuspendLayout();

            // lblOzet
            this.lblOzet.AutoSize = true;
            this.lblOzet.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.lblOzet.Location = new Point(16, 14);
            this.lblOzet.Size = new Size(300, 19);
            this.lblOzet.Text = "Özet yükleniyor...";

            // dgvAraclar
            this.dgvAraclar.Location = new Point(16, 42);
            this.dgvAraclar.Size = new Size(640, 270);
            this.dgvAraclar.ReadOnly = true;
            this.dgvAraclar.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvAraclar.MultiSelect = false;
            this.dgvAraclar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvAraclar.CellClick += new DataGridViewCellEventHandler(this.dgvAraclar_CellClick);

            // lblPlaka & txtPlaka
            this.lblPlaka.AutoSize = true;
            this.lblPlaka.Location = new Point(674, 45);
            this.lblPlaka.Text = "Plaka:";

            this.txtPlaka.Location = new Point(674, 65);
            this.txtPlaka.Size = new Size(230, 23);

            // lblSurucu & txtSurucu
            this.lblSurucu.AutoSize = true;
            this.lblSurucu.Location = new Point(674, 98);
            this.lblSurucu.Text = "Sürücü Adı:";

            this.txtSurucu.Location = new Point(674, 118);
            this.txtSurucu.Size = new Size(230, 23);

            // lblKm & txtKm
            this.lblKm.AutoSize = true;
            this.lblKm.Location = new Point(674, 151);
            this.lblKm.Text = "Yapılan KM:";

            this.txtKm.Location = new Point(674, 171);
            this.txtKm.Size = new Size(230, 23);

            // btnGorevBaslat
            this.btnGorevBaslat.Location = new Point(674, 210);
            this.btnGorevBaslat.Size = new Size(230, 32);
            this.btnGorevBaslat.Text = "Görev Başlat";
            this.btnGorevBaslat.UseVisualStyleBackColor = true;
            this.btnGorevBaslat.Click += new EventHandler(this.btnGorevBaslat_Click);

            // btnGorevBitir
            this.btnGorevBitir.Location = new Point(674, 248);
            this.btnGorevBitir.Size = new Size(230, 32);
            this.btnGorevBitir.Text = "Görev Bitir";
            this.btnGorevBitir.UseVisualStyleBackColor = true;
            this.btnGorevBitir.Click += new EventHandler(this.btnGorevBitir_Click);

            // btnBakimTamamla
            this.btnBakimTamamla.Location = new Point(674, 286);
            this.btnBakimTamamla.Size = new Size(230, 32);
            this.btnBakimTamamla.Text = "Bakımı Tamamla";
            this.btnBakimTamamla.UseVisualStyleBackColor = true;
            this.btnBakimTamamla.Click += new EventHandler(this.btnBakimTamamla_Click);

            // lstLoglar
            this.lstLoglar.Location = new Point(16, 328);
            this.lstLoglar.Size = new Size(888, 150);

            // AnaForm
            this.ClientSize = new Size(920, 495);
            this.Controls.Add(this.lblOzet);
            this.Controls.Add(this.dgvAraclar);
            this.Controls.Add(this.lblPlaka);
            this.Controls.Add(this.txtPlaka);
            this.Controls.Add(this.lblSurucu);
            this.Controls.Add(this.txtSurucu);
            this.Controls.Add(this.lblKm);
            this.Controls.Add(this.txtKm);
            this.Controls.Add(this.btnGorevBaslat);
            this.Controls.Add(this.btnGorevBitir);
            this.Controls.Add(this.btnBakimTamamla);
            this.Controls.Add(this.lstLoglar);
            this.Text = "Taşıt Yönetim ve Kontrol Sistemi";
            this.Load += new EventHandler(this.AnaForm_Load);

            ((System.ComponentModel.ISupportInitialize)(this.dgvAraclar)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}