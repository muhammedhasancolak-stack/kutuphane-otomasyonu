namespace KutuphaneOtomasyonu.Formlar
{
    partial class OduncForm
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
            this.grpOduncVer = new System.Windows.Forms.GroupBox();
            this.lblUye = new System.Windows.Forms.Label();
            this.cmbUye = new System.Windows.Forms.ComboBox();
            this.lblKitap = new System.Windows.Forms.Label();
            this.cmbKitap = new System.Windows.Forms.ComboBox();
            this.lblOduncTarihi = new System.Windows.Forms.Label();
            this.dtpOduncTarihi = new System.Windows.Forms.DateTimePicker();
            this.lblSonTeslim = new System.Windows.Forms.Label();
            this.dtpSonTeslim = new System.Windows.Forms.DateTimePicker();
            this.btnOduncVer = new System.Windows.Forms.Button();
            this.chkSadeceIadeEdilmeyenler = new System.Windows.Forms.CheckBox();
            this.btnIadeAl = new System.Windows.Forms.Button();
            this.dgvOduncler = new System.Windows.Forms.DataGridView();
            this.grpOduncVer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOduncler)).BeginInit();
            this.SuspendLayout();
            //
            // grpOduncVer
            //
            this.grpOduncVer.Controls.Add(this.lblUye);
            this.grpOduncVer.Controls.Add(this.cmbUye);
            this.grpOduncVer.Controls.Add(this.lblKitap);
            this.grpOduncVer.Controls.Add(this.cmbKitap);
            this.grpOduncVer.Controls.Add(this.lblOduncTarihi);
            this.grpOduncVer.Controls.Add(this.dtpOduncTarihi);
            this.grpOduncVer.Controls.Add(this.lblSonTeslim);
            this.grpOduncVer.Controls.Add(this.dtpSonTeslim);
            this.grpOduncVer.Controls.Add(this.btnOduncVer);
            this.grpOduncVer.Location = new System.Drawing.Point(12, 12);
            this.grpOduncVer.Name = "grpOduncVer";
            this.grpOduncVer.Size = new System.Drawing.Size(320, 230);
            this.grpOduncVer.TabIndex = 0;
            this.grpOduncVer.TabStop = false;
            this.grpOduncVer.Text = "Ödünç Ver";
            //
            // lblUye
            //
            this.lblUye.AutoSize = true;
            this.lblUye.Location = new System.Drawing.Point(15, 30);
            this.lblUye.Name = "lblUye";
            this.lblUye.Text = "Üye:";
            //
            // cmbUye
            //
            this.cmbUye.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbUye.Location = new System.Drawing.Point(110, 27);
            this.cmbUye.Name = "cmbUye";
            this.cmbUye.Size = new System.Drawing.Size(195, 23);
            this.cmbUye.TabIndex = 0;
            //
            // lblKitap
            //
            this.lblKitap.AutoSize = true;
            this.lblKitap.Location = new System.Drawing.Point(15, 65);
            this.lblKitap.Name = "lblKitap";
            this.lblKitap.Text = "Kitap:";
            //
            // cmbKitap
            //
            this.cmbKitap.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbKitap.DropDownWidth = 350;
            this.cmbKitap.Location = new System.Drawing.Point(110, 62);
            this.cmbKitap.Name = "cmbKitap";
            this.cmbKitap.Size = new System.Drawing.Size(195, 23);
            this.cmbKitap.TabIndex = 1;
            //
            // lblOduncTarihi
            //
            this.lblOduncTarihi.AutoSize = true;
            this.lblOduncTarihi.Location = new System.Drawing.Point(15, 100);
            this.lblOduncTarihi.Name = "lblOduncTarihi";
            this.lblOduncTarihi.Text = "Ödünç Tarihi:";
            //
            // dtpOduncTarihi
            //
            this.dtpOduncTarihi.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpOduncTarihi.Location = new System.Drawing.Point(110, 97);
            this.dtpOduncTarihi.Name = "dtpOduncTarihi";
            this.dtpOduncTarihi.Size = new System.Drawing.Size(195, 23);
            this.dtpOduncTarihi.TabIndex = 2;
            //
            // lblSonTeslim
            //
            this.lblSonTeslim.AutoSize = true;
            this.lblSonTeslim.Location = new System.Drawing.Point(15, 135);
            this.lblSonTeslim.Name = "lblSonTeslim";
            this.lblSonTeslim.Text = "Son Teslim:";
            //
            // dtpSonTeslim
            //
            this.dtpSonTeslim.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpSonTeslim.Location = new System.Drawing.Point(110, 132);
            this.dtpSonTeslim.Name = "dtpSonTeslim";
            this.dtpSonTeslim.Size = new System.Drawing.Size(195, 23);
            this.dtpSonTeslim.TabIndex = 3;
            //
            // btnOduncVer
            //
            this.btnOduncVer.Location = new System.Drawing.Point(110, 175);
            this.btnOduncVer.Name = "btnOduncVer";
            this.btnOduncVer.Size = new System.Drawing.Size(195, 35);
            this.btnOduncVer.TabIndex = 4;
            this.btnOduncVer.Text = "Ödünç Ver";
            this.btnOduncVer.UseVisualStyleBackColor = true;
            this.btnOduncVer.Click += new System.EventHandler(this.btnOduncVer_Click);
            //
            // chkSadeceIadeEdilmeyenler
            //
            this.chkSadeceIadeEdilmeyenler.AutoSize = true;
            this.chkSadeceIadeEdilmeyenler.Checked = true;
            this.chkSadeceIadeEdilmeyenler.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkSadeceIadeEdilmeyenler.Location = new System.Drawing.Point(345, 17);
            this.chkSadeceIadeEdilmeyenler.Name = "chkSadeceIadeEdilmeyenler";
            this.chkSadeceIadeEdilmeyenler.TabIndex = 1;
            this.chkSadeceIadeEdilmeyenler.Text = "Sadece iade edilmeyenleri göster";
            this.chkSadeceIadeEdilmeyenler.UseVisualStyleBackColor = true;
            this.chkSadeceIadeEdilmeyenler.CheckedChanged += new System.EventHandler(this.chkSadeceIadeEdilmeyenler_CheckedChanged);
            //
            // btnIadeAl
            //
            this.btnIadeAl.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnIadeAl.Location = new System.Drawing.Point(810, 10);
            this.btnIadeAl.Name = "btnIadeAl";
            this.btnIadeAl.Size = new System.Drawing.Size(160, 32);
            this.btnIadeAl.TabIndex = 2;
            this.btnIadeAl.Text = "Seçili Kaydı İade Al";
            this.btnIadeAl.UseVisualStyleBackColor = true;
            this.btnIadeAl.Click += new System.EventHandler(this.btnIadeAl_Click);
            //
            // dgvOduncler
            //
            this.dgvOduncler.AllowUserToAddRows = false;
            this.dgvOduncler.AllowUserToDeleteRows = false;
            this.dgvOduncler.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvOduncler.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvOduncler.Location = new System.Drawing.Point(345, 50);
            this.dgvOduncler.MultiSelect = false;
            this.dgvOduncler.Name = "dgvOduncler";
            this.dgvOduncler.ReadOnly = true;
            this.dgvOduncler.RowHeadersVisible = false;
            this.dgvOduncler.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvOduncler.Size = new System.Drawing.Size(625, 450);
            this.dgvOduncler.TabIndex = 3;
            //
            // OduncForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(984, 515);
            this.Controls.Add(this.grpOduncVer);
            this.Controls.Add(this.chkSadeceIadeEdilmeyenler);
            this.Controls.Add(this.btnIadeAl);
            this.Controls.Add(this.dgvOduncler);
            this.MinimumSize = new System.Drawing.Size(900, 450);
            this.Name = "OduncForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Ödünç İşlemleri";
            this.grpOduncVer.ResumeLayout(false);
            this.grpOduncVer.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOduncler)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.GroupBox grpOduncVer;
        private System.Windows.Forms.Label lblUye;
        private System.Windows.Forms.ComboBox cmbUye;
        private System.Windows.Forms.Label lblKitap;
        private System.Windows.Forms.ComboBox cmbKitap;
        private System.Windows.Forms.Label lblOduncTarihi;
        private System.Windows.Forms.DateTimePicker dtpOduncTarihi;
        private System.Windows.Forms.Label lblSonTeslim;
        private System.Windows.Forms.DateTimePicker dtpSonTeslim;
        private System.Windows.Forms.Button btnOduncVer;
        private System.Windows.Forms.CheckBox chkSadeceIadeEdilmeyenler;
        private System.Windows.Forms.Button btnIadeAl;
        private System.Windows.Forms.DataGridView dgvOduncler;
    }
}
