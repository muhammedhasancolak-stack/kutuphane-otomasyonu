namespace KutuphaneOtomasyonu.Formlar
{
    partial class UyeForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.grpBilgi = new System.Windows.Forms.GroupBox();
            this.lblAd = new System.Windows.Forms.Label();
            this.txtAd = new System.Windows.Forms.TextBox();
            this.lblSoyad = new System.Windows.Forms.Label();
            this.txtSoyad = new System.Windows.Forms.TextBox();
            this.lblTelefon = new System.Windows.Forms.Label();
            this.txtTelefon = new System.Windows.Forms.TextBox();
            this.lblEposta = new System.Windows.Forms.Label();
            this.txtEposta = new System.Windows.Forms.TextBox();
            this.btnKaydet = new System.Windows.Forms.Button();
            this.btnGuncelle = new System.Windows.Forms.Button();
            this.btnSil = new System.Windows.Forms.Button();
            this.btnTemizle = new System.Windows.Forms.Button();
            this.lblAra = new System.Windows.Forms.Label();
            this.txtAra = new System.Windows.Forms.TextBox();
            this.dgvUyeler = new System.Windows.Forms.DataGridView();
            this.grpBilgi.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUyeler)).BeginInit();
            this.SuspendLayout();
            //
            // grpBilgi
            //
            this.grpBilgi.Controls.Add(this.lblAd);
            this.grpBilgi.Controls.Add(this.txtAd);
            this.grpBilgi.Controls.Add(this.lblSoyad);
            this.grpBilgi.Controls.Add(this.txtSoyad);
            this.grpBilgi.Controls.Add(this.lblTelefon);
            this.grpBilgi.Controls.Add(this.txtTelefon);
            this.grpBilgi.Controls.Add(this.lblEposta);
            this.grpBilgi.Controls.Add(this.txtEposta);
            this.grpBilgi.Controls.Add(this.btnKaydet);
            this.grpBilgi.Controls.Add(this.btnGuncelle);
            this.grpBilgi.Controls.Add(this.btnSil);
            this.grpBilgi.Controls.Add(this.btnTemizle);
            this.grpBilgi.Location = new System.Drawing.Point(12, 12);
            this.grpBilgi.Name = "grpBilgi";
            this.grpBilgi.Size = new System.Drawing.Size(300, 260);
            this.grpBilgi.TabIndex = 0;
            this.grpBilgi.TabStop = false;
            this.grpBilgi.Text = "Üye Bilgileri";
            //
            // lblAd
            //
            this.lblAd.AutoSize = true;
            this.lblAd.Location = new System.Drawing.Point(15, 30);
            this.lblAd.Name = "lblAd";
            this.lblAd.Text = "Ad:";
            //
            // txtAd
            //
            this.txtAd.Location = new System.Drawing.Point(100, 27);
            this.txtAd.Name = "txtAd";
            this.txtAd.Size = new System.Drawing.Size(185, 23);
            this.txtAd.TabIndex = 0;
            //
            // lblSoyad
            //
            this.lblSoyad.AutoSize = true;
            this.lblSoyad.Location = new System.Drawing.Point(15, 65);
            this.lblSoyad.Name = "lblSoyad";
            this.lblSoyad.Text = "Soyad:";
            //
            // txtSoyad
            //
            this.txtSoyad.Location = new System.Drawing.Point(100, 62);
            this.txtSoyad.Name = "txtSoyad";
            this.txtSoyad.Size = new System.Drawing.Size(185, 23);
            this.txtSoyad.TabIndex = 1;
            //
            // lblTelefon
            //
            this.lblTelefon.AutoSize = true;
            this.lblTelefon.Location = new System.Drawing.Point(15, 100);
            this.lblTelefon.Name = "lblTelefon";
            this.lblTelefon.Text = "Telefon:";
            //
            // txtTelefon
            //
            this.txtTelefon.Location = new System.Drawing.Point(100, 97);
            this.txtTelefon.Name = "txtTelefon";
            this.txtTelefon.Size = new System.Drawing.Size(185, 23);
            this.txtTelefon.TabIndex = 2;
            //
            // lblEposta
            //
            this.lblEposta.AutoSize = true;
            this.lblEposta.Location = new System.Drawing.Point(15, 135);
            this.lblEposta.Name = "lblEposta";
            this.lblEposta.Text = "E-posta:";
            //
            // txtEposta
            //
            this.txtEposta.Location = new System.Drawing.Point(100, 132);
            this.txtEposta.Name = "txtEposta";
            this.txtEposta.Size = new System.Drawing.Size(185, 23);
            this.txtEposta.TabIndex = 3;
            //
            // btnKaydet
            //
            this.btnKaydet.Location = new System.Drawing.Point(15, 175);
            this.btnKaydet.Name = "btnKaydet";
            this.btnKaydet.Size = new System.Drawing.Size(130, 32);
            this.btnKaydet.TabIndex = 4;
            this.btnKaydet.Text = "Yeni Üye Kaydet";
            this.btnKaydet.UseVisualStyleBackColor = true;
            this.btnKaydet.Click += new System.EventHandler(this.btnKaydet_Click);
            //
            // btnGuncelle
            //
            this.btnGuncelle.Location = new System.Drawing.Point(155, 175);
            this.btnGuncelle.Name = "btnGuncelle";
            this.btnGuncelle.Size = new System.Drawing.Size(130, 32);
            this.btnGuncelle.TabIndex = 5;
            this.btnGuncelle.Text = "Güncelle";
            this.btnGuncelle.UseVisualStyleBackColor = true;
            this.btnGuncelle.Click += new System.EventHandler(this.btnGuncelle_Click);
            //
            // btnSil
            //
            this.btnSil.Location = new System.Drawing.Point(15, 215);
            this.btnSil.Name = "btnSil";
            this.btnSil.Size = new System.Drawing.Size(130, 32);
            this.btnSil.TabIndex = 6;
            this.btnSil.Text = "Sil";
            this.btnSil.UseVisualStyleBackColor = true;
            this.btnSil.Click += new System.EventHandler(this.btnSil_Click);
            //
            // btnTemizle
            //
            this.btnTemizle.Location = new System.Drawing.Point(155, 215);
            this.btnTemizle.Name = "btnTemizle";
            this.btnTemizle.Size = new System.Drawing.Size(130, 32);
            this.btnTemizle.TabIndex = 7;
            this.btnTemizle.Text = "Temizle";
            this.btnTemizle.UseVisualStyleBackColor = true;
            this.btnTemizle.Click += new System.EventHandler(this.btnTemizle_Click);
            //
            // lblAra
            //
            this.lblAra.AutoSize = true;
            this.lblAra.Location = new System.Drawing.Point(330, 18);
            this.lblAra.Name = "lblAra";
            this.lblAra.Text = "Ara (ad, soyad, telefon, e-posta):";
            //
            // txtAra
            //
            this.txtAra.Location = new System.Drawing.Point(520, 15);
            this.txtAra.Name = "txtAra";
            this.txtAra.Size = new System.Drawing.Size(250, 23);
            this.txtAra.TabIndex = 1;
            this.txtAra.TextChanged += new System.EventHandler(this.txtAra_TextChanged);
            //
            // dgvUyeler
            //
            this.dgvUyeler.AllowUserToAddRows = false;
            this.dgvUyeler.AllowUserToDeleteRows = false;
            this.dgvUyeler.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvUyeler.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvUyeler.Location = new System.Drawing.Point(330, 50);
            this.dgvUyeler.MultiSelect = false;
            this.dgvUyeler.Name = "dgvUyeler";
            this.dgvUyeler.ReadOnly = true;
            this.dgvUyeler.RowHeadersVisible = false;
            this.dgvUyeler.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvUyeler.Size = new System.Drawing.Size(640, 450);
            this.dgvUyeler.TabIndex = 2;
            this.dgvUyeler.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvUyeler_CellClick);
            //
            // UyeForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(984, 515);
            this.Controls.Add(this.grpBilgi);
            this.Controls.Add(this.lblAra);
            this.Controls.Add(this.txtAra);
            this.Controls.Add(this.dgvUyeler);
            this.MinimumSize = new System.Drawing.Size(900, 450);
            this.Name = "UyeForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Üye İşlemleri";
            this.grpBilgi.ResumeLayout(false);
            this.grpBilgi.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUyeler)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.GroupBox grpBilgi;
        private System.Windows.Forms.Label lblAd;
        private System.Windows.Forms.TextBox txtAd;
        private System.Windows.Forms.Label lblSoyad;
        private System.Windows.Forms.TextBox txtSoyad;
        private System.Windows.Forms.Label lblTelefon;
        private System.Windows.Forms.TextBox txtTelefon;
        private System.Windows.Forms.Label lblEposta;
        private System.Windows.Forms.TextBox txtEposta;
        private System.Windows.Forms.Button btnKaydet;
        private System.Windows.Forms.Button btnGuncelle;
        private System.Windows.Forms.Button btnSil;
        private System.Windows.Forms.Button btnTemizle;
        private System.Windows.Forms.Label lblAra;
        private System.Windows.Forms.TextBox txtAra;
        private System.Windows.Forms.DataGridView dgvUyeler;
    }
}
