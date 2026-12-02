namespace KutuphaneOtomasyonu.Models
{
    /// <summary>
    /// Uyeler tablosundaki bir kaydı temsil eden sınıf.
    /// </summary>
    public class Uye
    {
        public int Id { get; set; }
        public string Ad { get; set; }
        public string Soyad { get; set; }
        public string Telefon { get; set; }
        public string Eposta { get; set; }
        public DateTime KayitTarihi { get; set; }

        // Ad ve soyadı birleştiren salt okunur özellik.
        public string AdSoyad
        {
            get { return Ad + " " + Soyad; }
        }

        // 1) Parametresiz kurucu
        public Uye()
        {
            Ad = "";
            Soyad = "";
            Telefon = "";
            Eposta = "";
            KayitTarihi = DateTime.Today;
        }

        // 2) Yeni üye kaydı için kurucu: kayıt tarihi otomatik olarak bugün atanır.
        public Uye(string ad, string soyad, string telefon, string eposta)
        {
            Ad = ad;
            Soyad = soyad;
            Telefon = telefon;
            Eposta = eposta;
            KayitTarihi = DateTime.Today;
        }

        // 3) Veritabanından okunan üye için kurucu.
        public Uye(int id, string ad, string soyad, string telefon, string eposta, DateTime kayitTarihi)
            : this(ad, soyad, telefon, eposta)
        {
            Id = id;
            KayitTarihi = kayitTarihi;
        }

        public override string ToString()
        {
            return AdSoyad;
        }
    }
}
