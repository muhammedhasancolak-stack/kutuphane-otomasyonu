using KutuphaneOtomasyonu.Models;
using Microsoft.Data.Sqlite;

namespace KutuphaneOtomasyonu.Veri
{
    /// <summary>
    /// Üye kaydı, güncelleme, silme, listeleme ve arama işlemleri.
    /// </summary>
    public class UyeIslemleri
    {
        private readonly Veritabani _vt;

        public UyeIslemleri(Veritabani vt)
        {
            _vt = vt;
        }

        public void Ekle(Uye uye)
        {
            Dogrula(uye);

            using var baglanti = _vt.BaglantiAc();
            using var komut = baglanti.CreateCommand();
            komut.CommandText = @"INSERT INTO Uyeler (Ad, Soyad, Telefon, Eposta, KayitTarihi)
                                  VALUES (@ad, @soyad, @tel, @eposta, @tarih)";
            ParametreEkle(komut, uye);
            komut.ExecuteNonQuery();
        }

        public void Guncelle(Uye uye)
        {
            Dogrula(uye);

            using var baglanti = _vt.BaglantiAc();
            using var komut = baglanti.CreateCommand();
            komut.CommandText = @"UPDATE Uyeler SET Ad=@ad, Soyad=@soyad, Telefon=@tel, Eposta=@eposta, KayitTarihi=@tarih
                                  WHERE Id=@id";
            ParametreEkle(komut, uye);
            komut.Parameters.AddWithValue("@id", uye.Id);
            komut.ExecuteNonQuery();
        }

        public void Sil(int uyeId)
        {
            using var baglanti = _vt.BaglantiAc();

            // Elinde iade etmediği kitap olan üye silinemez.
            using (var kontrol = baglanti.CreateCommand())
            {
                kontrol.CommandText = "SELECT COUNT(*) FROM Oduncler WHERE UyeId=@id AND IadeTarihi IS NULL";
                kontrol.Parameters.AddWithValue("@id", uyeId);
                long aktif = (long)kontrol.ExecuteScalar();
                if (aktif > 0)
                    throw new InvalidOperationException("Bu üyenin iade etmediği kitap var. Önce iade alınmalı.");
            }

            using var komut = baglanti.CreateCommand();
            komut.CommandText = "DELETE FROM Uyeler WHERE Id=@id";
            komut.Parameters.AddWithValue("@id", uyeId);
            komut.ExecuteNonQuery();
        }

        public List<Uye> Listele()
        {
            return Ara("");
        }

        // Ad, soyad, telefon veya e-posta içinde arama yapar.
        public List<Uye> Ara(string aranan)
        {
            using var baglanti = _vt.BaglantiAc();
            using var komut = baglanti.CreateCommand();
            komut.CommandText = @"SELECT Id, Ad, Soyad, Telefon, Eposta, KayitTarihi FROM Uyeler
                                  WHERE KUCUK(Ad || ' ' || Soyad) LIKE @a
                                     OR KUCUK(Telefon) LIKE @a OR KUCUK(Eposta) LIKE @a
                                  ORDER BY Ad COLLATE TURKCE, Soyad COLLATE TURKCE";
            komut.Parameters.AddWithValue("@a", "%" + aranan.Trim().ToLower(new System.Globalization.CultureInfo("tr-TR")) + "%");

            var liste = new List<Uye>();
            using var okuyucu = komut.ExecuteReader();
            while (okuyucu.Read())
            {
                liste.Add(new Uye(
                    okuyucu.GetInt32(0),
                    okuyucu.GetString(1),
                    okuyucu.GetString(2),
                    okuyucu.IsDBNull(3) ? "" : okuyucu.GetString(3),
                    okuyucu.IsDBNull(4) ? "" : okuyucu.GetString(4),
                    Veritabani.TarihOku(okuyucu.GetString(5))));
            }
            return liste;
        }

        private static void ParametreEkle(SqliteCommand komut, Uye uye)
        {
            komut.Parameters.AddWithValue("@ad", uye.Ad.Trim());
            komut.Parameters.AddWithValue("@soyad", uye.Soyad.Trim());
            komut.Parameters.AddWithValue("@tel", uye.Telefon.Trim());
            komut.Parameters.AddWithValue("@eposta", uye.Eposta.Trim());
            komut.Parameters.AddWithValue("@tarih", Veritabani.TarihYaz(uye.KayitTarihi));
        }

        private static void Dogrula(Uye uye)
        {
            if (string.IsNullOrWhiteSpace(uye.Ad))
                throw new ArgumentException("Üye adı boş olamaz.");
            if (string.IsNullOrWhiteSpace(uye.Soyad))
                throw new ArgumentException("Üye soyadı boş olamaz.");
        }
    }
}
