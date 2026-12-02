namespace KutuphaneOtomasyonu.Formlar
{
    partial class AnaForm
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
            this.lblBaslik = new System.Windows.Forms.Label();
            this.btnKitap = new System.Windows.Forms.Button();
            this.btnUye = new System.Windows.Forms.Button();
            this.btnOdunc = new System.Windows.Forms.Button();
            this.btnRapor = new System.Windows.Forms.Button();
            this.btnCikis = new System.Windows.Forms.Button();
            this.SuspendLayout();
            //
            // lblBaslik
            //
            this.lblBaslik.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblBaslik.Location = new System.Drawing.Point(12, 20);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new System.Drawing.Size(460, 45);
            this.lblBaslik.TabIndex = 0;
            this.lblBaslik.Text = "Kütüphane Otomasyonu";
            this.lblBaslik.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // btnKitap
            //
            this.btnKitap.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.btnKitap.Location = new System.Drawing.Point(40, 90);
            this.btnKitap.Name = "btnKitap";
            this.btnKitap.Size = new System.Drawing.Size(190, 70);
            this.btnKitap.TabIndex = 1;
            this.btnKitap.Text = "Kitap İşlemleri";
            this.btnKitap.UseVisualStyleBackColor = true;
            this.btnKitap.Click += new System.EventHandler(this.btnKitap_Click);
            //
            // btnUye
            //
            this.btnUye.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.btnUye.Location = new System.Drawing.Point(254, 90);
            this.btnUye.Name = "btnUye";
            this.btnUye.Size = new System.Drawing.Size(190, 70);
            this.btnUye.TabIndex = 2;
            this.btnUye.Text = "Üye İşlemleri";
            this.btnUye.UseVisualStyleBackColor = true;
            this.btnUye.Click += new System.EventHandler(this.btnUye_Click);
            //
            // btnOdunc
            //
            this.btnOdunc.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.btnOdunc.Location = new System.Drawing.Point(40, 180);
            this.btnOdunc.Name = "btnOdunc";
            this.btnOdunc.Size = new System.Drawing.Size(190, 70);
            this.btnOdunc.TabIndex = 3;
            this.btnOdunc.Text = "Ödünç İşlemleri";
            this.btnOdunc.UseVisualStyleBackColor = true;
            this.btnOdunc.Click += new System.EventHandler(this.btnOdunc_Click);
            //
            // btnRapor
            //
            this.btnRapor.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.btnRapor.Location = new System.Drawing.Point(254, 180);
            this.btnRapor.Name = "btnRapor";
            this.btnRapor.Size = new System.Drawing.Size(190, 70);
            this.btnRapor.TabIndex = 4;
            this.btnRapor.Text = "Raporlar";
            this.btnRapor.UseVisualStyleBackColor = true;
            this.btnRapor.Click += new System.EventHandler(this.btnRapor_Click);
            //
            // btnCikis
            //
            this.btnCikis.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnCikis.Location = new System.Drawing.Point(172, 275);
            this.btnCikis.Name = "btnCikis";
            this.btnCikis.Size = new System.Drawing.Size(140, 40);
            this.btnCikis.TabIndex = 5;
            this.btnCikis.Text = "Çıkış";
            this.btnCikis.UseVisualStyleBackColor = true;
            this.btnCikis.Click += new System.EventHandler(this.btnCikis_Click);
            //
            // AnaForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(484, 341);
            this.Controls.Add(this.lblBaslik);
            this.Controls.Add(this.btnKitap);
            this.Controls.Add(this.btnUye);
            this.Controls.Add(this.btnOdunc);
            this.Controls.Add(this.btnRapor);
            this.Controls.Add(this.btnCikis);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "AnaForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Kütüphane Otomasyonu - Ana Menü";
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Button btnKitap;
        private System.Windows.Forms.Button btnUye;
        private System.Windows.Forms.Button btnOdunc;
        private System.Windows.Forms.Button btnRapor;
        private System.Windows.Forms.Button btnCikis;
    }
}
