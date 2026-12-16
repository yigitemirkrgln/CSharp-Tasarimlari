namespace MetinAnalizClass
{
    partial class Form1
    {
        /// <summary>
        ///Gerekli tasarımcı değişkeni.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///Kullanılan tüm kaynakları temizleyin.
        /// </summary>
        ///<param name="disposing">yönetilen kaynaklar dispose edilmeliyse doğru; aksi halde yanlış.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer üretilen kod

        /// <summary>
        /// Tasarımcı desteği için gerekli metot - bu metodun 
        ///içeriğini kod düzenleyici ile değiştirmeyin.
        /// </summary>
        private void InitializeComponent()
        {
            this.btnAnalizEt = new System.Windows.Forms.Button();
            this.txtMetin = new System.Windows.Forms.TextBox();
            this.lbAnaliz = new System.Windows.Forms.ListBox();
            this.label1 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btnAnalizEt
            // 
            this.btnAnalizEt.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.btnAnalizEt.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnAnalizEt.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btnAnalizEt.Location = new System.Drawing.Point(156, 280);
            this.btnAnalizEt.Name = "btnAnalizEt";
            this.btnAnalizEt.Size = new System.Drawing.Size(263, 49);
            this.btnAnalizEt.TabIndex = 0;
            this.btnAnalizEt.Text = "ANALİZ ET";
            this.btnAnalizEt.UseVisualStyleBackColor = false;
            this.btnAnalizEt.Click += new System.EventHandler(this.btnAnalizEt_Click);
            // 
            // txtMetin
            // 
            this.txtMetin.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtMetin.Location = new System.Drawing.Point(156, 34);
            this.txtMetin.Multiline = true;
            this.txtMetin.Name = "txtMetin";
            this.txtMetin.Size = new System.Drawing.Size(263, 205);
            this.txtMetin.TabIndex = 1;
            // 
            // lbAnaliz
            // 
            this.lbAnaliz.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.lbAnaliz.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbAnaliz.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lbAnaliz.FormattingEnabled = true;
            this.lbAnaliz.ItemHeight = 24;
            this.lbAnaliz.Location = new System.Drawing.Point(458, 10);
            this.lbAnaliz.Name = "lbAnaliz";
            this.lbAnaliz.Size = new System.Drawing.Size(572, 434);
            this.lbAnaliz.TabIndex = 2;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.Location = new System.Drawing.Point(12, 34);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(138, 24);
            this.label1.TabIndex = 3;
            this.label1.Text = "Metin Giriniz :";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(1042, 450);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lbAnaliz);
            this.Controls.Add(this.txtMetin);
            this.Controls.Add(this.btnAnalizEt);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Metin Analiz Uygulaması";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnAnalizEt;
        private System.Windows.Forms.TextBox txtMetin;
        private System.Windows.Forms.ListBox lbAnaliz;
        private System.Windows.Forms.Label label1;
    }
}

