using KutuphaneOtomasyonu.Models;
using KutuphaneOtomasyonu.Veri;

namespace KutuphaneOtomasyonu.Formlar
{
    /// <summary>
    /// Üye kaydı, güncelleme, silme ve arama formu.
    /// </summary>
    public partial class UyeForm : Form
    {
        private readonly UyeIslemleri _uyeIslemleri;
        private int _secilenId = 0;
        private DateTime _secilenKayitTarihi = DateTime.Today;

        public UyeForm(Veritabani vt)
        {
            InitializeComponent();
            _uyeIslemleri = new UyeIslemleri(vt);
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            Listele();
            Temizle();
        }

        private void Listele()
        {
            dgvUyeler.DataSource = _uyeIslemleri.Ara(txtAra.Text);

            if (!dgvUyeler.Columns.Contains("Id"))
                return;
            dgvUyeler.Columns["Id"].HeaderText = "No";
            dgvUyeler.Columns["Id"].Width = 45;
            dgvUyeler.Columns["Eposta"].HeaderText = "E-posta";
            dgvUyeler.Columns["KayitTarihi"].HeaderText = "Kayıt Tarihi";
            dgvUyeler.Columns["AdSoyad"].Visible = false;   // ad ve soyad zaten ayrı sütunlarda
        }

        private Uye FormdanUyeOlustur()
        {
            return new Uye(_secilenId, txtAd.Text, txtSoyad.Text, txtTelefon.Text, txtEposta.Text, _secilenKayitTarihi);
        }

        private void Temizle()
        {
            _secilenId = 0;
            _secilenKayitTarihi = DateTime.Today;
            txtAd.Clear();
            txtSoyad.Clear();
            txtTelefon.Clear();
            txtEposta.Clear();
            dgvUyeler.ClearSelection();
            txtAd.Focus();
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            try
            {
                // Yeni üye: kayıt tarihi kurucuda otomatik olarak bugün atanır.
                var uye = new Uye(txtAd.Text, txtSoyad.Text, txtTelefon.Text, txtEposta.Text);
                _uyeIslemleri.Ekle(uye);
                MessageBox.Show("Üye kaydedildi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Temizle();
                Listele();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (_secilenId == 0)
            {
                MessageBox.Show("Lütfen listeden güncellenecek üyeyi seçin.", "Uyarı");
                return;
            }

            try
            {
                _uyeIslemleri.Guncelle(FormdanUyeOlustur());
                MessageBox.Show("Üye bilgileri güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Temizle();
                Listele();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (_secilenId == 0)
            {
                MessageBox.Show("Lütfen listeden silinecek üyeyi seçin.", "Uyarı");
                return;
            }

            var cevap = MessageBox.Show(
                $"\"{txtAd.Text} {txtSoyad.Text}\" silinsin mi?\nBu üyenin geçmiş ödünç kayıtları da silinecek.",
                "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (cevap != DialogResult.Yes)
                return;

            try
            {
                _uyeIslemleri.Sil(_secilenId);
                Temizle();
                Listele();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            Temizle();
        }

        private void txtAra_TextChanged(object sender, EventArgs e)
        {
            Listele();
        }

        private void dgvUyeler_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            var uye = (Uye)dgvUyeler.Rows[e.RowIndex].DataBoundItem;
            _secilenId = uye.Id;
            _secilenKayitTarihi = uye.KayitTarihi;
            txtAd.Text = uye.Ad;
            txtSoyad.Text = uye.Soyad;
            txtTelefon.Text = uye.Telefon;
            txtEposta.Text = uye.Eposta;
        }
    }
}
