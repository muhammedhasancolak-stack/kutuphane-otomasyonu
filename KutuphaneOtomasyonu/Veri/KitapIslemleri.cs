using KutuphaneOtomasyonu.Models;
using Microsoft.Data.Sqlite;

namespace KutuphaneOtomasyonu.Veri
{
    /// <summary>
    /// Kitap ekleme, silme, güncelleme, listeleme ve arama işlemleri.
    /// </summary>
    public class KitapIslemleri
    {
        private readonly Veritabani _vt;

        // Kurucu: hangi veritabanıyla çalışacağını dışarıdan alır.
        public KitapIslemleri(Veritabani vt)
        {
            _vt = vt;
        }

        public void Ekle(Kitap kitap)
        {
            Dogrula(kitap);

            using var baglanti = _vt.BaglantiAc();
            using var komut = baglanti.CreateCommand();
            komut.CommandText = @"INSERT INTO Kitaplar (Ad, Yazar, Yayinevi, Isbn, BasimYili, Stok)
                                  VALUES (@ad, @yazar, @yayinevi, @isbn, @yil, @stok)";
            ParametreEkle(komut, kitap);
            komut.ExecuteNonQuery();
        }

        public void Guncelle(Kitap kitap)
        {
            Dogrula(kitap);

            using var baglanti = _vt.BaglantiAc();
            using var komut = baglanti.CreateCommand();
            komut.CommandText = @"UPDATE Kitaplar
                                  SET Ad=@ad, Yazar=@yazar, Yayinevi=@yayinevi, Isbn=@isbn, BasimYili=@yil, Stok=@stok
                                  WHERE Id=@id";
            ParametreEkle(komut, kitap);
            komut.Parameters.AddWithValue("@id", kitap.Id);
            komut.ExecuteNonQuery();
        }

        public void Sil(int kitapId)
        {
            using var baglanti = _vt.BaglantiAc();

            // Üyede olan (iade edilmemiş) bir kitap silinemez.
            using (var kontrol = baglanti.CreateCommand())
            {
                kontrol.CommandText = "SELECT COUNT(*) FROM Oduncler WHERE KitapId=@id AND IadeTarihi IS NULL";
                kontrol.Parameters.AddWithValue("@id", kitapId);
                long aktif = (long)kontrol.ExecuteScalar();
                if (aktif > 0)
                    throw new InvalidOperationException("Bu kitap şu anda bir üyede ödünçte. Önce iade alınmalı.");
            }

            using var komut = baglanti.CreateCommand();
            komut.CommandText = "DELETE FROM Kitaplar WHERE Id=@id";
            komut.Parameters.AddWithValue("@id", kitapId);
            komut.ExecuteNonQuery();
        }

        public List<Kitap> Listele()
        {
            return Ara("");
        }

        // Kitap adı, yazar, yayınevi veya ISBN içinde arama yapar.
        public List<Kitap> Ara(string aranan)
        {
            using var baglanti = _vt.BaglantiAc();
            using var komut = baglanti.CreateCommand();
            komut.CommandText = @"SELECT Id, Ad, Yazar, Yayinevi, Isbn, BasimYili, Stok FROM Kitaplar
                                  WHERE KUCUK(Ad) LIKE @a OR KUCUK(Yazar) LIKE @a
                                     OR KUCUK(Yayinevi) LIKE @a OR KUCUK(Isbn) LIKE @a
                                  ORDER BY Ad COLLATE TURKCE";
            komut.Parameters.AddWithValue("@a", "%" + aranan.Trim().ToLower(new System.Globalization.CultureInfo("tr-TR")) + "%");
            return Oku(komut);
        }

        // Ödünç verilebilecek (stokta olan) kitaplar
        public List<Kitap> StoktakiKitaplar()
        {
            using var baglanti = _vt.BaglantiAc();
            using var komut = baglanti.CreateCommand();
            komut.CommandText = "SELECT Id, Ad, Yazar, Yayinevi, Isbn, BasimYili, Stok FROM Kitaplar WHERE Stok > 0 ORDER BY Ad COLLATE TURKCE";
            return Oku(komut);
        }

        private static List<Kitap> Oku(SqliteCommand komut)
        {
            var liste = new List<Kitap>();
            using var okuyucu = komut.ExecuteReader();
            while (okuyucu.Read())
            {
                liste.Add(new Kitap(
                    okuyucu.GetInt32(0),
                    okuyucu.GetString(1),
                    okuyucu.GetString(2),
                    okuyucu.IsDBNull(3) ? "" : okuyucu.GetString(3),
                    okuyucu.IsDBNull(4) ? "" : okuyucu.GetString(4),
                    okuyucu.IsDBNull(5) ? 0 : okuyucu.GetInt32(5),
                    okuyucu.GetInt32(6)));
            }
            return liste;
        }

        private static void ParametreEkle(SqliteCommand komut, Kitap kitap)
        {
            komut.Parameters.AddWithValue("@ad", kitap.Ad.Trim());
            komut.Parameters.AddWithValue("@yazar", kitap.Yazar.Trim());
            komut.Parameters.AddWithValue("@yayinevi", kitap.Yayinevi.Trim());
            komut.Parameters.AddWithValue("@isbn", kitap.Isbn.Trim());
            komut.Parameters.AddWithValue("@yil", kitap.BasimYili);
            komut.Parameters.AddWithValue("@stok", kitap.Stok);
        }

        private static void Dogrula(Kitap kitap)
        {
            if (string.IsNullOrWhiteSpace(kitap.Ad))
                throw new ArgumentException("Kitap adı boş olamaz.");
            if (string.IsNullOrWhiteSpace(kitap.Yazar))
                throw new ArgumentException("Yazar boş olamaz.");
            if (kitap.Stok < 0)
                throw new ArgumentException("Stok negatif olamaz.");
        }
    }
}
