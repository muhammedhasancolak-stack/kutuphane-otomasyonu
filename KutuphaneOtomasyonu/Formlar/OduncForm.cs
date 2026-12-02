using KutuphaneOtomasyonu.Models;
using KutuphaneOtomasyonu.Veri;

namespace KutuphaneOtomasyonu.Formlar
{
    /// <summary>
    /// Kitap ödünç verme ve iade alma formu.
    /// </summary>
    public partial class OduncForm : Form
    {
        private const int VarsayilanOduncGunu = 15;

        private readonly KitapIslemleri _kitapIslemleri;
        private readonly UyeIslemleri _uyeIslemleri;
        private readonly OduncIslemleri _oduncIslemleri;

        public OduncForm(Veritabani vt)
        {
            InitializeComponent();
            _kitapIslemleri = new KitapIslemleri(vt);
            _uyeIslemleri = new UyeIslemleri(vt);
            _oduncIslemleri = new OduncIslemleri(vt);
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            dtpOduncTarihi.Value = DateTime.Today;
            dtpSonTeslim.Value = DateTime.Today.AddDays(VarsayilanOduncGunu);
            ListeleriDoldur();
            OdunclerListele();
        }

        // Üye ve (stokta olan) kitap açılır listelerini doldurur.
        private void ListeleriDoldur()
        {
            cmbUye.DataSource = _uyeIslemleri.Listele();
            cmbUye.SelectedIndex = -1;

            cmbKitap.DataSource = _kitapIslemleri.StoktakiKitaplar();
            cmbKitap.SelectedIndex = -1;
        }

        private void OdunclerListele()
        {
            dgvOduncler.DataSource = _oduncIslemleri.Listele(chkSadeceIadeEdilmeyenler.Checked);
            if (dgvOduncler.Columns.Contains("No"))
                dgvOduncler.Columns["No"].Width = 45;
        }

        private void btnOduncVer_Click(object sender, EventArgs e)
        {
            if (cmbUye.SelectedItem is not Uye uye)
            {
                MessageBox.Show("Lütfen bir üye seçin.", "Uyarı");
                return;
            }
            if (cmbKitap.SelectedItem is not Kitap kitap)
            {
                MessageBox.Show("Lütfen bir kitap seçin.", "Uyarı");
                return;
            }

            try
            {
                var odunc = new Odunc(kitap.Id, uye.Id, dtpOduncTarihi.Value, dtpSonTeslim.Value);
                _oduncIslemleri.OduncVer(odunc);
                MessageBox.Show($"\"{kitap.Ad}\" kitabı {uye.AdSoyad} adlı üyeye ödünç verildi.",
                                "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ListeleriDoldur();
                OdunclerListele();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnIadeAl_Click(object sender, EventArgs e)
        {
            if (dgvOduncler.CurrentRow == null)
            {
                MessageBox.Show("Lütfen listeden iade alınacak kaydı seçin.", "Uyarı");
                return;
            }

            int oduncId = Convert.ToInt32(dgvOduncler.CurrentRow.Cells["No"].Value);
            string kitapAdi = Convert.ToString(dgvOduncler.CurrentRow.Cells["Kitap"].Value);

            var cevap = MessageBox.Show($"\"{kitapAdi}\" iade alınsın mı?", "İade Onayı",
                                        MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (cevap != DialogResult.Yes)
                return;

            try
            {
                _oduncIslemleri.IadeAl(oduncId);
                MessageBox.Show("Kitap iade alındı.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ListeleriDoldur();
                OdunclerListele();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void chkSadeceIadeEdilmeyenler_CheckedChanged(object sender, EventArgs e)
        {
            OdunclerListele();
        }
    }
}
