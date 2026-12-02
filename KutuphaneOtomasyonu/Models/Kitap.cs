namespace KutuphaneOtomasyonu.Models
{
    /// <summary>
    /// Kitaplar tablosundaki bir kaydı temsil eden sınıf.
    /// </summary>
    public class Kitap
    {
        public int Id { get; set; }
        public string Ad { get; set; }
        public string Yazar { get; set; }
        public string Yayinevi { get; set; }
        public string Isbn { get; set; }
        public int BasimYili { get; set; }
        public int Stok { get; set; }

        // 1) Parametresiz kurucu: boş bir kitap nesnesi oluşturur.
        public Kitap()
        {
            Ad = "";
            Yazar = "";
            Yayinevi = "";
            Isbn = "";
            BasimYili = DateTime.Now.Year;
            Stok = 1;
        }

        // 2) Yeni kitap eklerken kullanılan kurucu (Id veritabanı tarafından verilir).
        public Kitap(string ad, string yazar, string yayinevi, string isbn, int basimYili, int stok)
        {
            Ad = ad;
            Yazar = yazar;
            Yayinevi = yayinevi;
            Isbn = isbn;
            BasimYili = basimYili;
            Stok = stok;
        }

        // 3) Veritabanından okunan kitap için kurucu. "this(...)" ile 2. kurucuyu çağırır.
        public Kitap(int id, string ad, string yazar, string yayinevi, string isbn, int basimYili, int stok)
            : this(ad, yazar, yayinevi, isbn, basimYili, stok)
        {
            Id = id;
        }

        // ComboBox gibi kontrollerde kitabın nasıl görüneceğini belirler.
        public override string ToString()
        {
            return $"{Ad} - {Yazar} (Stok: {Stok})";
        }
    }
}
