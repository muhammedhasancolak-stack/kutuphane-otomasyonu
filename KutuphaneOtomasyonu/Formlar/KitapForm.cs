using KutuphaneOtomasyonu.Models;
using KutuphaneOtomasyonu.Veri;

namespace KutuphaneOtomasyonu.Formlar
{
    /// <summary>
    /// Kitap ekleme, silme, güncelleme ve arama formu.
    /// </summary>
    public partial class KitapForm : Form
    {
        private readonly KitapIslemleri _kitapIslemleri;
        private int _secilenId = 0;   // 0 = listeden kitap seçilmedi

        // Kurucu: Ana formdan gelen veritabanı nesnesiyle işlem sınıfını oluşturur.
        public KitapForm(Veritabani vt)
        {
            InitializeComponent();
            _kitapIslemleri = new KitapIslemleri(vt);
            numBasimYili.Maximum = DateTime.Now.Year;
        }

        // Form ekrana gelirken liste doldurulur.
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            Listele();
            Temizle();
        }

        private void Listele()
        {
            dgvKitaplar.DataSource = _kitapIslemleri.Ara(txtAra.Text);

            if (!dgvKitaplar.Columns.Contains("Id"))
                return;
            dgvKitaplar.Columns["Id"].HeaderText = "No";
            dgvKitaplar.Columns["Ad"].HeaderText = "Kitap Adı";
            dgvKitaplar.Columns["Yayinevi"].HeaderText = "Yayınevi";
            dgvKitaplar.Columns["Isbn"].HeaderText = "ISBN";
            dgvKitaplar.Columns["BasimYili"].HeaderText = "Basım Yılı";
            dgvKitaplar.Columns["Id"].Width = 45;
        }

        // Formdaki kutulardan bir Kitap nesnesi oluşturur (kurucu fonksiyon kullanılarak).
        private Kitap FormdanKitapOlustur()
        {
            return new Kitap(_secilenId, txtAd.Text, txtYazar.Text, txtYayinevi.Text, txtIsbn.Text,
                             (int)numBasimYili.Value, (int)numStok.Value);
        }

        private void Temizle()
        {
            _secilenId = 0;
            txtAd.Clear();
            txtYazar.Clear();
            txtYayinevi.Clear();
            txtIsbn.Clear();
            numBasimYili.Value = DateTime.Now.Year;
            numStok.Value = 1;
            dgvKitaplar.ClearSelection();
            txtAd.Focus();
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            try
            {
                var kitap = FormdanKitapOlustur();
                _kitapIslemleri.Ekle(kitap);
                MessageBox.Show("Kitap eklendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                MessageBox.Show("Lütfen listeden güncellenecek kitabı seçin.", "Uyarı");
                return;
            }

            try
            {
                _kitapIslemleri.Guncelle(FormdanKitapOlustur());
                MessageBox.Show("Kitap güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                MessageBox.Show("Lütfen listeden silinecek kitabı seçin.", "Uyarı");
                return;
            }

            var cevap = MessageBox.Show(
                $"\"{txtAd.Text}\" silinsin mi?\nBu kitabın geçmiş ödünç kayıtları da silinecek.",
                "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (cevap != DialogResult.Yes)
                return;

            try
            {
                _kitapIslemleri.Sil(_secilenId);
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

        // Arama kutusuna yazıldıkça liste filtrelenir.
        private void txtAra_TextChanged(object sender, EventArgs e)
        {
            Listele();
        }

        // Listeden bir satıra tıklanınca bilgiler kutulara doldurulur.
        private void dgvKitaplar_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            var kitap = (Kitap)dgvKitaplar.Rows[e.RowIndex].DataBoundItem;
            _secilenId = kitap.Id;
            txtAd.Text = kitap.Ad;
            txtYazar.Text = kitap.Yazar;
            txtYayinevi.Text = kitap.Yayinevi;
            txtIsbn.Text = kitap.Isbn;
            numBasimYili.Value = Math.Clamp(kitap.BasimYili, (int)numBasimYili.Minimum, (int)numBasimYili.Maximum);
            numStok.Value = Math.Clamp(kitap.Stok, (int)numStok.Minimum, (int)numStok.Maximum);
        }
    }
}
