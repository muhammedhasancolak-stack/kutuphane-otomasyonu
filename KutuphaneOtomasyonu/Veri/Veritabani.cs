using Microsoft.Data.Sqlite;

namespace KutuphaneOtomasyonu.Veri
{
    /// <summary>
    /// SQLite veritabanı bağlantısını yöneten sınıf.
    /// Nesne oluşturulduğunda (kurucu çalıştığında) veritabanı dosyası ve tablolar hazırlanır.
    /// </summary>
    public class Veritabani
    {
        private static readonly System.Globalization.CultureInfo TurkceKultur = new System.Globalization.CultureInfo("tr-TR");

        private readonly string _baglantiCumlesi;

        public string DosyaYolu { get; }

        // Varsayılan kurucu: program klasöründeki "kutuphane.db" dosyasını kullanır.
        public Veritabani() : this(Path.Combine(AppContext.BaseDirectory, "kutuphane.db"))
        {
        }

        // Parametreli kurucu: istenen dosya yolunu kullanır.
        public Veritabani(string dosyaYolu)
        {
            DosyaYolu = dosyaYolu;

            var builder = new SqliteConnectionStringBuilder
            {
                DataSource = dosyaYolu,
                ForeignKeys = true   // ilişkili tabloların kurallarını (FOREIGN KEY) aktif eder
            };
            _baglantiCumlesi = builder.ToString();

            TablolariOlustur();
        }

        // Açık bir bağlantı döndürür. Kullanan yer "using" ile kapatmalıdır.
        public SqliteConnection BaglantiAc()
        {
            var baglanti = new SqliteConnection(_baglantiCumlesi);
            baglanti.Open();

            // SQL içinde kullanılabilecek Türkçe küçük harfe çevirme fonksiyonu.
            // (SQLite'ın LIKE'ı Ç, Ş, İ gibi harflerde büyük/küçük harf ayrımı yapar.)
            baglanti.CreateFunction("KUCUK", (string metin) => metin?.ToLower(TurkceKultur));

            // ORDER BY ... COLLATE TURKCE ile Türk alfabesine göre sıralama (Ç, İ, Ö, Ş, Ü doğru yerde olur).
            baglanti.CreateCollation("TURKCE", (a, b) =>
                string.Compare(a, b, TurkceKultur, System.Globalization.CompareOptions.IgnoreCase));

            return baglanti;
        }

        // Tablolar yoksa oluşturur (Kitaplar, Uyeler, Oduncler).
        private void TablolariOlustur()
        {
            const string sql = @"
                CREATE TABLE IF NOT EXISTS Kitaplar (
                    Id        INTEGER PRIMARY KEY AUTOINCREMENT,
                    Ad        TEXT    NOT NULL,
                    Yazar     TEXT    NOT NULL,
                    Yayinevi  TEXT,
                    Isbn      TEXT,
                    BasimYili INTEGER,
                    Stok      INTEGER NOT NULL DEFAULT 1 CHECK (Stok >= 0)
                );

                CREATE TABLE IF NOT EXISTS Uyeler (
                    Id          INTEGER PRIMARY KEY AUTOINCREMENT,
                    Ad          TEXT NOT NULL,
                    Soyad       TEXT NOT NULL,
                    Telefon     TEXT,
                    Eposta      TEXT,
                    KayitTarihi TEXT NOT NULL
                );

                CREATE TABLE IF NOT EXISTS Oduncler (
                    Id              INTEGER PRIMARY KEY AUTOINCREMENT,
                    KitapId         INTEGER NOT NULL,
                    UyeId           INTEGER NOT NULL,
                    OduncTarihi     TEXT NOT NULL,
                    SonTeslimTarihi TEXT NOT NULL,
                    IadeTarihi      TEXT NULL,
                    FOREIGN KEY (KitapId) REFERENCES Kitaplar(Id) ON DELETE CASCADE,
                    FOREIGN KEY (UyeId)   REFERENCES Uyeler(Id)   ON DELETE CASCADE
                );";

            using var baglanti = BaglantiAc();
            using var komut = baglanti.CreateCommand();
            komut.CommandText = sql;
            komut.ExecuteNonQuery();
        }

        // Tarihleri veritabanına hep aynı biçimde yazmak için yardımcı metotlar.
        public static string TarihYaz(DateTime tarih)
        {
            return tarih.ToString("yyyy-MM-dd");
        }

        public static DateTime TarihOku(string metin)
        {
            return DateTime.ParseExact(metin, "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);
        }
    }
}
