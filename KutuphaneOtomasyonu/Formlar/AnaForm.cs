using KutuphaneOtomasyonu.Veri;

namespace KutuphaneOtomasyonu.Formlar
{
    /// <summary>
    /// Programın açılış formu. Diğer formlara buradan geçilir.
    /// </summary>
    public partial class AnaForm : Form
    {
        // Tüm formların ortak kullandığı veritabanı nesnesi
        private readonly Veritabani _vt;

        public AnaForm()
        {
            InitializeComponent();
            _vt = new Veritabani();   // kurucu çalışır: dosya ve tablolar hazırlanır
        }

        private void btnKitap_Click(object sender, EventArgs e)
        {
            using var form = new KitapForm(_vt);
            form.ShowDialog();
        }

        private void btnUye_Click(object sender, EventArgs e)
        {
            using var form = new UyeForm(_vt);
            form.ShowDialog();
        }

        private void btnOdunc_Click(object sender, EventArgs e)
        {
            using var form = new OduncForm(_vt);
            form.ShowDialog();
        }

        private void btnRapor_Click(object sender, EventArgs e)
        {
            using var form = new RaporForm(_vt);
            form.ShowDialog();
        }

        private void btnCikis_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
