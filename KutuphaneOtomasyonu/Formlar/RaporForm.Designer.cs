namespace KutuphaneOtomasyonu.Formlar
{
    partial class RaporForm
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
            this.grpFiltre = new System.Windows.Forms.GroupBox();
            this.lblBaslangic = new System.Windows.Forms.Label();
            this.dtpBaslangic = new System.Windows.Forms.DateTimePicker();
            this.lblBitis = new System.Windows.Forms.Label();
            this.dtpBitis = new System.Windows.Forms.DateTimePicker();
            this.lblUye = new System.Windows.Forms.Label();
            this.cmbUye = new System.Windows.Forms.ComboBox();
            this.lblDurum = new System.Windows.Forms.Label();
            this.cmbDurum = new System.Windows.Forms.ComboBox();
            this.lblKitap = new System.Windows.Forms.Label();
            this.txtKitap = new System.Windows.Forms.TextBox();
            this.btnFiltrele = new System.Windows.Forms.Button();
            this.btnSifirla = new System.Windows.Forms.Button();
            this.lblRapor = new System.Windows.Forms.Label();
            this.lblKayitSayisi = new System.Windows.Forms.Label();
            this.dgvRapor = new System.Windows.Forms.DataGridView();
            this.grpEnCok = new System.Windows.Forms.GroupBox();
            this.lblAdet = new System.Windows.Forms.Label();
            this.numAdet = new System.Windows.Forms.NumericUpDown();
            this.dgvEnCok = new System.Windows.Forms.DataGridView();
            this.grpFiltre.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRapor)).BeginInit();
            this.grpEnCok.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numAdet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEnCok)).BeginInit();
            this.SuspendLayout();
            //
            // grpFiltre
            //
            this.grpFiltre.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpFiltre.Controls.Add(this.lblBaslangic);
            this.grpFiltre.Controls.Add(this.dtpBaslangic);
            this.grpFiltre.Controls.Add(this.lblBitis);
            this.grpFiltre.Controls.Add(this.dtpBitis);
            this.grpFiltre.Controls.Add(this.lblUye);
            this.grpFiltre.Controls.Add(this.cmbUye);
            this.grpFiltre.Controls.Add(this.lblDurum);
            this.grpFiltre.Controls.Add(this.cmbDurum);
            this.grpFiltre.Controls.Add(this.lblKitap);
            this.grpFiltre.Controls.Add(this.txtKitap);
            this.grpFiltre.Controls.Add(this.btnFiltrele);
            this.grpFiltre.Controls.Add(this.btnSifirla);
            this.grpFiltre.Location = new System.Drawing.Point(12, 12);
            this.grpFiltre.Name = "grpFiltre";
            this.grpFiltre.Size = new System.Drawing.Size(1060, 95);
            this.grpFiltre.TabIndex = 0;
            this.grpFiltre.TabStop = false;
            this.grpFiltre.Text = "Filtreler";
            //
            // lblBaslangic
            //
            this.lblBaslangic.AutoSize = true;
            this.lblBaslangic.Location = new System.Drawing.Point(15, 28);
            this.lblBaslangic.Name = "lblBaslangic";
            this.lblBaslangic.Text = "Başlangıç:";
            //
            // dtpBaslangic
            //
            this.dtpBaslangic.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpBaslangic.Location = new System.Drawing.Point(95, 25);
            this.dtpBaslangic.Name = "dtpBaslangic";
            this.dtpBaslangic.Size = new System.Drawing.Size(120, 23);
            this.dtpBaslangic.TabIndex = 0;
            //
            // lblBitis
            //
            this.lblBitis.AutoSize = true;
            this.lblBitis.Location = new System.Drawing.Point(235, 28);
            this.lblBitis.Name = "lblBitis";
            this.lblBitis.Text = "Bitiş:";
            //
            // dtpBitis
            //
            this.dtpBitis.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpBitis.Location = new System.Drawing.Point(280, 25);
            this.dtpBitis.Name = "dtpBitis";
            this.dtpBitis.Size = new System.Drawing.Size(120, 23);
            this.dtpBitis.TabIndex = 1;
            //
            // lblUye
            //
            this.lblUye.AutoSize = true;
            this.lblUye.Location = new System.Drawing.Point(420, 28);
            this.lblUye.Name = "lblUye";
            this.lblUye.Text = "Üye:";
            //
            // cmbUye
            //
            this.cmbUye.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbUye.Location = new System.Drawing.Point(460, 25);
            this.cmbUye.Name = "cmbUye";
            this.cmbUye.Size = new System.Drawing.Size(200, 23);
            this.cmbUye.TabIndex = 2;
            //
            // lblDurum
            //
            this.lblDurum.AutoSize = true;
            this.lblDurum.Location = new System.Drawing.Point(680, 28);
            this.lblDurum.Name = "lblDurum";
            this.lblDurum.Text = "Durum:";
            //
            // cmbDurum
            //
            this.cmbDurum.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDurum.Location = new System.Drawing.Point(735, 25);
            this.cmbDurum.Name = "cmbDurum";
            this.cmbDurum.Size = new System.Drawing.Size(180, 23);
            this.cmbDurum.TabIndex = 3;
            //
            // lblKitap
            //
            this.lblKitap.AutoSize = true;
            this.lblKitap.Location = new System.Drawing.Point(15, 62);
            this.lblKitap.Name = "lblKitap";
            this.lblKitap.Text = "Kitap/Yazar:";
            //
            // txtKitap
            //
            this.txtKitap.Location = new System.Drawing.Point(95, 59);
            this.txtKitap.Name = "txtKitap";
            this.txtKitap.Size = new System.Drawing.Size(305, 23);
            this.txtKitap.TabIndex = 4;
            //
            // btnFiltrele
            //
            this.btnFiltrele.Location = new System.Drawing.Point(735, 55);
            this.btnFiltrele.Name = "btnFiltrele";
            this.btnFiltrele.Size = new System.Drawing.Size(110, 30);
            this.btnFiltrele.TabIndex = 5;
            this.btnFiltrele.Text = "Filtrele";
            this.btnFiltrele.UseVisualStyleBackColor = true;
            this.btnFiltrele.Click += new System.EventHandler(this.btnFiltrele_Click);
            //
            // btnSifirla
            //
            this.btnSifirla.Location = new System.Drawing.Point(855, 55);
            this.btnSifirla.Name = "btnSifirla";
            this.btnSifirla.Size = new System.Drawing.Size(110, 30);
            this.btnSifirla.TabIndex = 6;
            this.btnSifirla.Text = "Sıfırla";
            this.btnSifirla.UseVisualStyleBackColor = true;
            this.btnSifirla.Click += new System.EventHandler(this.btnSifirla_Click);
            //
            // lblRapor
            //
            this.lblRapor.AutoSize = true;
            this.lblRapor.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblRapor.Location = new System.Drawing.Point(12, 117);
            this.lblRapor.Name = "lblRapor";
            this.lblRapor.Text = "Ödünç Kayıtları";
            //
            // lblKayitSayisi
            //
            this.lblKayitSayisi.AutoSize = true;
            this.lblKayitSayisi.Location = new System.Drawing.Point(150, 117);
            this.lblKayitSayisi.Name = "lblKayitSayisi";
            this.lblKayitSayisi.Text = "Kayıt sayısı: 0";
            //
            // dgvRapor
            //
            this.dgvRapor.AllowUserToAddRows = false;
            this.dgvRapor.AllowUserToDeleteRows = false;
            this.dgvRapor.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvRapor.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvRapor.Location = new System.Drawing.Point(12, 140);
            this.dgvRapor.Name = "dgvRapor";
            this.dgvRapor.ReadOnly = true;
            this.dgvRapor.RowHeadersVisible = false;
            this.dgvRapor.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvRapor.Size = new System.Drawing.Size(720, 410);
            this.dgvRapor.TabIndex = 1;
            //
            // grpEnCok
            //
            this.grpEnCok.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpEnCok.Controls.Add(this.lblAdet);
            this.grpEnCok.Controls.Add(this.numAdet);
            this.grpEnCok.Controls.Add(this.dgvEnCok);
            this.grpEnCok.Location = new System.Drawing.Point(745, 113);
            this.grpEnCok.Name = "grpEnCok";
            this.grpEnCok.Size = new System.Drawing.Size(327, 437);
            this.grpEnCok.TabIndex = 2;
            this.grpEnCok.TabStop = false;
            this.grpEnCok.Text = "En Çok Ödünç Alınan Kitaplar";
            //
            // lblAdet
            //
            this.lblAdet.AutoSize = true;
            this.lblAdet.Location = new System.Drawing.Point(10, 27);
            this.lblAdet.Name = "lblAdet";
            this.lblAdet.Text = "Gösterilecek kitap sayısı:";
            //
            // numAdet
            //
            this.numAdet.Location = new System.Drawing.Point(165, 24);
            this.numAdet.Maximum = new decimal(new int[] { 100, 0, 0, 0 });
            this.numAdet.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numAdet.Name = "numAdet";
            this.numAdet.Size = new System.Drawing.Size(70, 23);
            this.numAdet.TabIndex = 0;
            this.numAdet.Value = new decimal(new int[] { 10, 0, 0, 0 });
            this.numAdet.ValueChanged += new System.EventHandler(this.numAdet_ValueChanged);
            //
            // dgvEnCok
            //
            this.dgvEnCok.AllowUserToAddRows = false;
            this.dgvEnCok.AllowUserToDeleteRows = false;
            this.dgvEnCok.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvEnCok.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvEnCok.Location = new System.Drawing.Point(10, 57);
            this.dgvEnCok.Name = "dgvEnCok";
            this.dgvEnCok.ReadOnly = true;
            this.dgvEnCok.RowHeadersVisible = false;
            this.dgvEnCok.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvEnCok.Size = new System.Drawing.Size(307, 370);
            this.dgvEnCok.TabIndex = 1;
            //
            // RaporForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1084, 562);
            this.Controls.Add(this.grpFiltre);
            this.Controls.Add(this.lblRapor);
            this.Controls.Add(this.lblKayitSayisi);
            this.Controls.Add(this.dgvRapor);
            this.Controls.Add(this.grpEnCok);
            this.MinimumSize = new System.Drawing.Size(1000, 450);
            this.Name = "RaporForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Raporlar";
            this.grpFiltre.ResumeLayout(false);
            this.grpFiltre.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRapor)).EndInit();
            this.grpEnCok.ResumeLayout(false);
            this.grpEnCok.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numAdet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEnCok)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.GroupBox grpFiltre;
        private System.Windows.Forms.Label lblBaslangic;
        private System.Windows.Forms.DateTimePicker dtpBaslangic;
        private System.Windows.Forms.Label lblBitis;
        private System.Windows.Forms.DateTimePicker dtpBitis;
        private System.Windows.Forms.Label lblUye;
        private System.Windows.Forms.ComboBox cmbUye;
        private System.Windows.Forms.Label lblDurum;
        private System.Windows.Forms.ComboBox cmbDurum;
        private System.Windows.Forms.Label lblKitap;
        private System.Windows.Forms.TextBox txtKitap;
        private System.Windows.Forms.Button btnFiltrele;
        private System.Windows.Forms.Button btnSifirla;
        private System.Windows.Forms.Label lblRapor;
        private System.Windows.Forms.Label lblKayitSayisi;
        private System.Windows.Forms.DataGridView dgvRapor;
        private System.Windows.Forms.GroupBox grpEnCok;
        private System.Windows.Forms.Label lblAdet;
        private System.Windows.Forms.NumericUpDown numAdet;
        private System.Windows.Forms.DataGridView dgvEnCok;
    }
}
