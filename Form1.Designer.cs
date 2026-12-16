namespace KutuphaneNTP
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.grpUyeBilgileri = new System.Windows.Forms.GroupBox();
            this.txtGunSayisi = new System.Windows.Forms.TextBox();
            this.lblGun = new System.Windows.Forms.Label();
            this.cmbUyeTipi = new System.Windows.Forms.ComboBox();
            this.lblUyeTipi = new System.Windows.Forms.Label();
            this.txtSoyad = new System.Windows.Forms.TextBox();
            this.lblSoyad = new System.Windows.Forms.Label();
            this.txtAd = new System.Windows.Forms.TextBox();
            this.lblAd = new System.Windows.Forms.Label();
            this.grpIslemler = new System.Windows.Forms.GroupBox();
            this.btnBildirimGonder = new System.Windows.Forms.Button();
            this.btnIndirimHesapla = new System.Windows.Forms.Button();
            this.btnUyeEkle = new System.Windows.Forms.Button();
            this.lblLogBaslik = new System.Windows.Forms.Label();
            this.lstLog = new System.Windows.Forms.ListBox();
            this.lblToplamUye = new System.Windows.Forms.Label();
            this.grpUyeBilgileri.SuspendLayout();
            this.grpIslemler.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpUyeBilgileri
            // 
            this.grpUyeBilgileri.Controls.Add(this.txtGunSayisi);
            this.grpUyeBilgileri.Controls.Add(this.lblGun);
            this.grpUyeBilgileri.Controls.Add(this.cmbUyeTipi);
            this.grpUyeBilgileri.Controls.Add(this.lblUyeTipi);
            this.grpUyeBilgileri.Controls.Add(this.txtSoyad);
            this.grpUyeBilgileri.Controls.Add(this.lblSoyad);
            this.grpUyeBilgileri.Controls.Add(this.txtAd);
            this.grpUyeBilgileri.Controls.Add(this.lblAd);
            this.grpUyeBilgileri.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.grpUyeBilgileri.Location = new System.Drawing.Point(16, 16);
            this.grpUyeBilgileri.Name = "grpUyeBilgileri";
            this.grpUyeBilgileri.Size = new System.Drawing.Size(290, 215);
            this.grpUyeBilgileri.TabIndex = 0;
            this.grpUyeBilgileri.TabStop = false;
            this.grpUyeBilgileri.Text = "Üye Bilgileri";
            // 
            // txtGunSayisi
            // 
            this.txtGunSayisi.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.txtGunSayisi.Location = new System.Drawing.Point(110, 152);
            this.txtGunSayisi.Name = "txtGunSayisi";
            this.txtGunSayisi.Size = new System.Drawing.Size(160, 25);
            this.txtGunSayisi.TabIndex = 7;
            this.txtGunSayisi.Text = "10";
            // 
            // lblGun
            // 
            this.lblGun.AutoSize = true;
            this.lblGun.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lblGun.Location = new System.Drawing.Point(15, 155);
            this.lblGun.Name = "lblGun";
            this.lblGun.Size = new System.Drawing.Size(87, 17);
            this.lblGun.TabIndex = 6;
            this.lblGun.Text = "Gecikme Gün:";
            // 
            // cmbUyeTipi
            // 
            this.cmbUyeTipi.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbUyeTipi.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.cmbUyeTipi.FormattingEnabled = true;
            this.cmbUyeTipi.Location = new System.Drawing.Point(110, 112);
            this.cmbUyeTipi.Name = "cmbUyeTipi";
            this.cmbUyeTipi.Size = new System.Drawing.Size(160, 25);
            this.cmbUyeTipi.TabIndex = 5;
            // 
            // lblUyeTipi
            // 
            this.lblUyeTipi.AutoSize = true;
            this.lblUyeTipi.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lblUyeTipi.Location = new System.Drawing.Point(15, 115);
            this.lblUyeTipi.Name = "lblUyeTipi";
            this.lblUyeTipi.Size = new System.Drawing.Size(58, 17);
            this.lblUyeTipi.TabIndex = 4;
            this.lblUyeTipi.Text = "Üye Tipi:";
            // 
            // txtSoyad
            // 
            this.txtSoyad.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.txtSoyad.Location = new System.Drawing.Point(110, 72);
            this.txtSoyad.Name = "txtSoyad";
            this.txtSoyad.Size = new System.Drawing.Size(160, 25);
            this.txtSoyad.TabIndex = 3;
            // 
            // lblSoyad
            // 
            this.lblSoyad.AutoSize = true;
            this.lblSoyad.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lblSoyad.Location = new System.Drawing.Point(15, 75);
            this.lblSoyad.Name = "lblSoyad";
            this.lblSoyad.Size = new System.Drawing.Size(50, 17);
            this.lblSoyad.TabIndex = 2;
            this.lblSoyad.Text = "Soyadı:";
            // 
            // txtAd
            // 
            this.txtAd.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.txtAd.Location = new System.Drawing.Point(110, 32);
            this.txtAd.Name = "txtAd";
            this.txtAd.Size = new System.Drawing.Size(160, 25);
            this.txtAd.TabIndex = 1;
            // 
            // lblAd
            // 
            this.lblAd.AutoSize = true;
            this.lblAd.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lblAd.Location = new System.Drawing.Point(15, 35);
            this.lblAd.Name = "lblAd";
            this.lblAd.Size = new System.Drawing.Size(30, 17);
            this.lblAd.TabIndex = 0;
            this.lblAd.Text = "Adı:";
            // 
            // grpIslemler
            // 
            this.grpIslemler.Controls.Add(this.btnBildirimGonder);
            this.grpIslemler.Controls.Add(this.btnIndirimHesapla);
            this.grpIslemler.Controls.Add(this.btnUyeEkle);
            this.grpIslemler.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.grpIslemler.Location = new System.Drawing.Point(16, 245);
            this.grpIslemler.Name = "grpIslemler";
            this.grpIslemler.Size = new System.Drawing.Size(290, 165);
            this.grpIslemler.TabIndex = 1;
            this.grpIslemler.TabStop = false;
            this.grpIslemler.Text = "İşlemler";
            // 
            // btnBildirimGonder
            // 
            this.btnBildirimGonder.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(83)))), ((int)(((byte)(9)))));
            this.btnBildirimGonder.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBildirimGonder.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnBildirimGonder.ForeColor = System.Drawing.Color.White;
            this.btnBildirimGonder.Location = new System.Drawing.Point(15, 116);
            this.btnBildirimGonder.Name = "btnBildirimGonder";
            this.btnBildirimGonder.Size = new System.Drawing.Size(255, 35);
            this.btnBildirimGonder.TabIndex = 2;
            this.btnBildirimGonder.Text = "Çok Biçimli Bildirim Gönder";
            this.btnBildirimGonder.UseVisualStyleBackColor = false;
            this.btnBildirimGonder.Click += new System.EventHandler(this.btnBildirimGonder_Click);
            // 
            // btnIndirimHesapla
            // 
            this.btnIndirimHesapla.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(118)))), ((int)(((byte)(110)))));
            this.btnIndirimHesapla.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnIndirimHesapla.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnIndirimHesapla.ForeColor = System.Drawing.Color.White;
            this.btnIndirimHesapla.Location = new System.Drawing.Point(15, 73);
            this.btnIndirimHesapla.Name = "btnIndirimHesapla";
            this.btnIndirimHesapla.Size = new System.Drawing.Size(255, 35);
            this.btnIndirimHesapla.TabIndex = 1;
            this.btnIndirimHesapla.Text = "Ceza / Ücret Hesapla (ref / out)";
            this.btnIndirimHesapla.UseVisualStyleBackColor = false;
            this.btnIndirimHesapla.Click += new System.EventHandler(this.btnIndirimHesapla_Click);
            // 
            // btnUyeEkle
            // 
            this.btnUyeEkle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(64)))), ((int)(((byte)(175)))));
            this.btnUyeEkle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUyeEkle.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnUyeEkle.ForeColor = System.Drawing.Color.White;
            this.btnUyeEkle.Location = new System.Drawing.Point(15, 30);
            this.btnUyeEkle.Name = "btnUyeEkle";
            this.btnUyeEkle.Size = new System.Drawing.Size(255, 35);
            this.btnUyeEkle.TabIndex = 0;
            this.btnUyeEkle.Text = "Üye Oluştur ve Ekle";
            this.btnUyeEkle.UseVisualStyleBackColor = false;
            this.btnUyeEkle.Click += new System.EventHandler(this.btnUyeEkle_Click);
            // 
            // lblLogBaslik
            // 
            this.lblLogBaslik.AutoSize = true;
            this.lblLogBaslik.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblLogBaslik.Location = new System.Drawing.Point(325, 20);
            this.lblLogBaslik.Name = "lblLogBaslik";
            this.lblLogBaslik.Size = new System.Drawing.Size(187, 17);
            this.lblLogBaslik.TabIndex = 2;
            this.lblLogBaslik.Text = "İşlem Kayıtları (Nesne Logu):";
            // 
            // lstLog
            // 
            this.lstLog.Font = new System.Drawing.Font("Consolas", 9.5F);
            this.lstLog.FormattingEnabled = true;
            this.lstLog.ItemHeight = 15;
            this.lstLog.Location = new System.Drawing.Point(325, 45);
            this.lstLog.Name = "lstLog";
            this.lstLog.Size = new System.Drawing.Size(440, 304);
            this.lstLog.TabIndex = 3;
            // 
            // lblToplamUye
            // 
            this.lblToplamUye.AutoSize = true;
            this.lblToplamUye.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblToplamUye.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(64)))), ((int)(((byte)(175)))));
            this.lblToplamUye.Location = new System.Drawing.Point(325, 382);
            this.lblToplamUye.Name = "lblToplamUye";
            this.lblToplamUye.Size = new System.Drawing.Size(105, 19);
            this.lblToplamUye.TabIndex = 4;
            this.lblToplamUye.Text = "Toplam Üye: 0";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(784, 426);
            this.Controls.Add(this.lblToplamUye);
            this.Controls.Add(this.lstLog);
            this.Controls.Add(this.lblLogBaslik);
            this.Controls.Add(this.grpIslemler);
            this.Controls.Add(this.grpUyeBilgileri);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Akıllı Kütüphane ve Üye Yönetim Sistemi (NTP)";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.grpUyeBilgileri.ResumeLayout(false);
            this.grpUyeBilgileri.PerformLayout();
            this.grpIslemler.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox grpUyeBilgileri;
        private System.Windows.Forms.Label lblAd;
        private System.Windows.Forms.TextBox txtAd;
        private System.Windows.Forms.Label lblSoyad;
        private System.Windows.Forms.TextBox txtSoyad;
        private System.Windows.Forms.Label lblUyeTipi;
        private System.Windows.Forms.ComboBox cmbUyeTipi;
        private System.Windows.Forms.Label lblGun;
        private System.Windows.Forms.TextBox txtGunSayisi;
        private System.Windows.Forms.GroupBox grpIslemler;
        private System.Windows.Forms.Button btnUyeEkle;
        private System.Windows.Forms.Button btnIndirimHesapla;
        private System.Windows.Forms.Button btnBildirimGonder;
        private System.Windows.Forms.Label lblLogBaslik;
        private System.Windows.Forms.ListBox lstLog;
        private System.Windows.Forms.Label lblToplamUye;
    }
}
