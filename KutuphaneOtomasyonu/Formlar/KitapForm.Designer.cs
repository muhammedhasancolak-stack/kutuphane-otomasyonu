namespace KutuphaneOtomasyonu.Formlar
{
    partial class KitapForm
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
            this.lblYazar = new System.Windows.Forms.Label();
            this.txtYazar = new System.Windows.Forms.TextBox();
            this.lblYayinevi = new System.Windows.Forms.Label();
            this.txtYayinevi = new System.Windows.Forms.TextBox();
            this.lblIsbn = new System.Windows.Forms.Label();
            this.txtIsbn = new System.Windows.Forms.TextBox();
            this.lblBasimYili = new System.Windows.Forms.Label();
            this.numBasimYili = new System.Windows.Forms.NumericUpDown();
            this.lblStok = new System.Windows.Forms.Label();
            this.numStok = new System.Windows.Forms.NumericUpDown();
            this.btnEkle = new System.Windows.Forms.Button();
            this.btnGuncelle = new System.Windows.Forms.Button();
            this.btnSil = new System.Windows.Forms.Button();
            this.btnTemizle = new System.Windows.Forms.Button();
            this.lblAra = new System.Windows.Forms.Label();
            this.txtAra = new System.Windows.Forms.TextBox();
            this.dgvKitaplar = new System.Windows.Forms.DataGridView();
            this.grpBilgi.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numBasimYili)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numStok)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvKitaplar)).BeginInit();
            this.SuspendLayout();
            //
            // grpBilgi
            //
            this.grpBilgi.Controls.Add(this.lblAd);
            this.grpBilgi.Controls.Add(this.txtAd);
            this.grpBilgi.Controls.Add(this.lblYazar);
            this.grpBilgi.Controls.Add(this.txtYazar);
            this.grpBilgi.Controls.Add(this.lblYayinevi);
            this.grpBilgi.Controls.Add(this.txtYayinevi);
            this.grpBilgi.Controls.Add(this.lblIsbn);
            this.grpBilgi.Controls.Add(this.txtIsbn);
            this.grpBilgi.Controls.Add(this.lblBasimYili);
            this.grpBilgi.Controls.Add(this.numBasimYili);
            this.grpBilgi.Controls.Add(this.lblStok);
            this.grpBilgi.Controls.Add(this.numStok);
            this.grpBilgi.Controls.Add(this.btnEkle);
            this.grpBilgi.Controls.Add(this.btnGuncelle);
            this.grpBilgi.Controls.Add(this.btnSil);
            this.grpBilgi.Controls.Add(this.btnTemizle);
            this.grpBilgi.Location = new System.Drawing.Point(12, 12);
            this.grpBilgi.Name = "grpBilgi";
            this.grpBilgi.Size = new System.Drawing.Size(300, 330);
            this.grpBilgi.TabIndex = 0;
            this.grpBilgi.TabStop = false;
            this.grpBilgi.Text = "Kitap Bilgileri";
            //
            // lblAd
            //
            this.lblAd.AutoSize = true;
            this.lblAd.Location = new System.Drawing.Point(15, 30);
            this.lblAd.Name = "lblAd";
            this.lblAd.Text = "Kitap Adı:";
            //
            // txtAd
            //
            this.txtAd.Location = new System.Drawing.Point(100, 27);
            this.txtAd.Name = "txtAd";
            this.txtAd.Size = new System.Drawing.Size(185, 23);
            this.txtAd.TabIndex = 0;
            //
            // lblYazar
            //
            this.lblYazar.AutoSize = true;
            this.lblYazar.Location = new System.Drawing.Point(15, 65);
            this.lblYazar.Name = "lblYazar";
            this.lblYazar.Text = "Yazar:";
            //
            // txtYazar
            //
            this.txtYazar.Location = new System.Drawing.Point(100, 62);
            this.txtYazar.Name = "txtYazar";
            this.txtYazar.Size = new System.Drawing.Size(185, 23);
            this.txtYazar.TabIndex = 1;
            //
            // lblYayinevi
            //
            this.lblYayinevi.AutoSize = true;
            this.lblYayinevi.Location = new System.Drawing.Point(15, 100);
            this.lblYayinevi.Name = "lblYayinevi";
            this.lblYayinevi.Text = "Yayınevi:";
            //
            // txtYayinevi
            //
            this.txtYayinevi.Location = new System.Drawing.Point(100, 97);
            this.txtYayinevi.Name = "txtYayinevi";
            this.txtYayinevi.Size = new System.Drawing.Size(185, 23);
            this.txtYayinevi.TabIndex = 2;
            //
            // lblIsbn
            //
            this.lblIsbn.AutoSize = true;
            this.lblIsbn.Location = new System.Drawing.Point(15, 135);
            this.lblIsbn.Name = "lblIsbn";
            this.lblIsbn.Text = "ISBN:";
            //
            // txtIsbn
            //
            this.txtIsbn.Location = new System.Drawing.Point(100, 132);
            this.txtIsbn.Name = "txtIsbn";
            this.txtIsbn.Size = new System.Drawing.Size(185, 23);
            this.txtIsbn.TabIndex = 3;
            //
            // lblBasimYili
            //
            this.lblBasimYili.AutoSize = true;
            this.lblBasimYili.Location = new System.Drawing.Point(15, 170);
            this.lblBasimYili.Name = "lblBasimYili";
            this.lblBasimYili.Text = "Basım Yılı:";
            //
            // numBasimYili
            //
            this.numBasimYili.Location = new System.Drawing.Point(100, 167);
            this.numBasimYili.Maximum = new decimal(new int[] { 2100, 0, 0, 0 });
            this.numBasimYili.Minimum = new decimal(new int[] { 1450, 0, 0, 0 });
            this.numBasimYili.Name = "numBasimYili";
            this.numBasimYili.Size = new System.Drawing.Size(100, 23);
            this.numBasimYili.TabIndex = 4;
            this.numBasimYili.Value = new decimal(new int[] { 2000, 0, 0, 0 });
            //
            // lblStok
            //
            this.lblStok.AutoSize = true;
            this.lblStok.Location = new System.Drawing.Point(15, 205);
            this.lblStok.Name = "lblStok";
            this.lblStok.Text = "Stok Adedi:";
            //
            // numStok
            //
            this.numStok.Location = new System.Drawing.Point(100, 202);
            this.numStok.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            this.numStok.Name = "numStok";
            this.numStok.Size = new System.Drawing.Size(100, 23);
            this.numStok.TabIndex = 5;
            this.numStok.Value = new decimal(new int[] { 1, 0, 0, 0 });
            //
            // btnEkle
            //
            this.btnEkle.Location = new System.Drawing.Point(15, 245);
            this.btnEkle.Name = "btnEkle";
            this.btnEkle.Size = new System.Drawing.Size(130, 32);
            this.btnEkle.TabIndex = 6;
            this.btnEkle.Text = "Ekle";
            this.btnEkle.UseVisualStyleBackColor = true;
            this.btnEkle.Click += new System.EventHandler(this.btnEkle_Click);
            //
            // btnGuncelle
            //
            this.btnGuncelle.Location = new System.Drawing.Point(155, 245);
            this.btnGuncelle.Name = "btnGuncelle";
            this.btnGuncelle.Size = new System.Drawing.Size(130, 32);
            this.btnGuncelle.TabIndex = 7;
            this.btnGuncelle.Text = "Güncelle";
            this.btnGuncelle.UseVisualStyleBackColor = true;
            this.btnGuncelle.Click += new System.EventHandler(this.btnGuncelle_Click);
            //
            // btnSil
            //
            this.btnSil.Location = new System.Drawing.Point(15, 285);
            this.btnSil.Name = "btnSil";
            this.btnSil.Size = new System.Drawing.Size(130, 32);
            this.btnSil.TabIndex = 8;
            this.btnSil.Text = "Sil";
            this.btnSil.UseVisualStyleBackColor = true;
            this.btnSil.Click += new System.EventHandler(this.btnSil_Click);
            //
            // btnTemizle
            //
            this.btnTemizle.Location = new System.Drawing.Point(155, 285);
            this.btnTemizle.Name = "btnTemizle";
            this.btnTemizle.Size = new System.Drawing.Size(130, 32);
            this.btnTemizle.TabIndex = 9;
            this.btnTemizle.Text = "Temizle";
            this.btnTemizle.UseVisualStyleBackColor = true;
            this.btnTemizle.Click += new System.EventHandler(this.btnTemizle_Click);
            //
            // lblAra
            //
            this.lblAra.AutoSize = true;
            this.lblAra.Location = new System.Drawing.Point(330, 18);
            this.lblAra.Name = "lblAra";
            this.lblAra.Text = "Ara (ad, yazar, yayınevi, ISBN):";
            //
            // txtAra
            //
            this.txtAra.Location = new System.Drawing.Point(510, 15);
            this.txtAra.Name = "txtAra";
            this.txtAra.Size = new System.Drawing.Size(250, 23);
            this.txtAra.TabIndex = 1;
            this.txtAra.TextChanged += new System.EventHandler(this.txtAra_TextChanged);
            //
            // dgvKitaplar
            //
            this.dgvKitaplar.AllowUserToAddRows = false;
            this.dgvKitaplar.AllowUserToDeleteRows = false;
            this.dgvKitaplar.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvKitaplar.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvKitaplar.Location = new System.Drawing.Point(330, 50);
            this.dgvKitaplar.MultiSelect = false;
            this.dgvKitaplar.Name = "dgvKitaplar";
            this.dgvKitaplar.ReadOnly = true;
            this.dgvKitaplar.RowHeadersVisible = false;
            this.dgvKitaplar.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvKitaplar.Size = new System.Drawing.Size(640, 450);
            this.dgvKitaplar.TabIndex = 2;
            this.dgvKitaplar.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvKitaplar_CellClick);
            //
            // KitapForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(984, 515);
            this.Controls.Add(this.grpBilgi);
            this.Controls.Add(this.lblAra);
            this.Controls.Add(this.txtAra);
            this.Controls.Add(this.dgvKitaplar);
            this.MinimumSize = new System.Drawing.Size(900, 450);
            this.Name = "KitapForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Kitap İşlemleri";
            this.grpBilgi.ResumeLayout(false);
            this.grpBilgi.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numBasimYili)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numStok)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvKitaplar)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.GroupBox grpBilgi;
        private System.Windows.Forms.Label lblAd;
        private System.Windows.Forms.TextBox txtAd;
        private System.Windows.Forms.Label lblYazar;
        private System.Windows.Forms.TextBox txtYazar;
        private System.Windows.Forms.Label lblYayinevi;
        private System.Windows.Forms.TextBox txtYayinevi;
        private System.Windows.Forms.Label lblIsbn;
        private System.Windows.Forms.TextBox txtIsbn;
        private System.Windows.Forms.Label lblBasimYili;
        private System.Windows.Forms.NumericUpDown numBasimYili;
        private System.Windows.Forms.Label lblStok;
        private System.Windows.Forms.NumericUpDown numStok;
        private System.Windows.Forms.Button btnEkle;
        private System.Windows.Forms.Button btnGuncelle;
        private System.Windows.Forms.Button btnSil;
        private System.Windows.Forms.Button btnTemizle;
        private System.Windows.Forms.Label lblAra;
        private System.Windows.Forms.TextBox txtAra;
        private System.Windows.Forms.DataGridView dgvKitaplar;
    }
}
