using KutuphaneOtomasyonu.Models;
using KutuphaneOtomasyonu.Veri;

namespace KutuphaneOtomasyonu.Formlar
{
    /// <summary>
    /// Raporlar formu: ödünç kayıtlarını filtreleme ve en çok ödünç alınan kitaplar.
    /// </summary>
    public partial class RaporForm : Form
    {
        private readonly RaporIslemleri _raporIslemleri;
        private readonly UyeIslemleri _uyeIslemleri;

        public RaporForm(Veritabani vt)
        {
            InitializeComponent();
            _raporIslemleri = new RaporIslemleri(vt);
            _uyeIslemleri = new UyeIslemleri(vt);
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            // Üye listesinin başına "tüm üyeler" seçeneği eklenir (Id = 0).
            var uyeler = new List<Uye> { new Uye(0, "(Tüm üyeler)", "", "", "", DateTime.Today) };
            uyeler.AddRange(_uyeIslemleri.Listele());
            cmbUye.DataSource = uyeler;

            cmbDurum.Items.AddRange(new object[] { "Tümü", "İade edilmemiş (üyede)", "İade edilmiş", "Gecikmiş" });

            FiltreleriSifirla();
            RaporlariGetir();
        }

        private void FiltreleriSifirla()
        {
            dtpBaslangic.Value = DateTime.Today.AddYears(-1);
            dtpBitis.Value = DateTime.Today;
            cmbUye.SelectedIndex = 0;
            cmbDurum.SelectedIndex = 0;
            txtKitap.Clear();
        }

        private void RaporlariGetir()
        {
            DateTime baslangic = dtpBaslangic.Value.Date;
            DateTime bitis = dtpBitis.Value.Date;

            if (bitis < baslangic)
            {
                MessageBox.Show("Bitiş tarihi, başlangıç tarihinden önce olamaz.", "Uyarı");
                return;
            }

            int uyeId = (cmbUye.SelectedItem as Uye)?.Id ?? 0;
            var durum = (RaporIslemleri.OduncDurumu)Math.Max(cmbDurum.SelectedIndex, 0);

            // 1) Filtrelenmiş ödünç listesi
            dgvRapor.DataSource = _raporIslemleri.OduncRaporu(baslangic, bitis, uyeId, txtKitap.Text, durum);
            if (dgvRapor.Columns.Contains("No"))
                dgvRapor.Columns["No"].Width = 45;
            lblKayitSayisi.Text = $"Kayıt sayısı: {dgvRapor.Rows.Count}";

            // 2) Aynı tarih aralığında en çok ödünç alınan kitaplar
            dgvEnCok.DataSource = _raporIslemleri.EnCokOduncAlinanlar(baslangic, bitis, (int)numAdet.Value);
        }

        private void btnFiltrele_Click(object sender, EventArgs e)
        {
            RaporlariGetir();
        }

        private void btnSifirla_Click(object sender, EventArgs e)
        {
            FiltreleriSifirla();
            RaporlariGetir();
        }

        private void numAdet_ValueChanged(object sender, EventArgs e)
        {
            // Form yüklenmeden önce tetiklenirse bir şey yapma
            if (cmbDurum.Items.Count > 0)
                RaporlariGetir();
        }
    }
}
