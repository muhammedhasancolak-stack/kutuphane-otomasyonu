using System.Data;
using KutuphaneOtomasyonu.Models;

namespace KutuphaneOtomasyonu.Veri
{
    /// <summary>
    /// Ödünç verme ve iade alma işlemleri.
    /// Ödünç verilince kitabın stoğu 1 azalır, iade alınınca 1 artar.
    /// </summary>
    public class OduncIslemleri
    {
        private readonly Veritabani _vt;

        public OduncIslemleri(Veritabani vt)
        {
            _vt = vt;
        }

        public void OduncVer(Odunc odunc)
        {
            using var baglanti = _vt.BaglantiAc();
            using var islem = baglanti.BeginTransaction();   // iki işlem birlikte başarılı olmalı

            // 1) Stok kontrolü
            using (var komut = baglanti.CreateCommand())
            {
                komut.Transaction = islem;
                komut.CommandText = "SELECT Stok FROM Kitaplar WHERE Id=@id";
                komut.Parameters.AddWithValue("@id", odunc.KitapId);
                object sonuc = komut.ExecuteScalar();
                if (sonuc == null)
                    throw new InvalidOperationException("Kitap bulunamadı.");
                if ((long)sonuc <= 0)
                    throw new InvalidOperationException("Bu kitabın stokta kopyası kalmadı.");
            }

            // 2) Aynı üye aynı kitabı iade etmeden tekrar alamaz.
            using (var komut = baglanti.CreateCommand())
            {
                komut.Transaction = islem;
                komut.CommandText = "SELECT COUNT(*) FROM Oduncler WHERE KitapId=@k AND UyeId=@u AND IadeTarihi IS NULL";
                komut.Parameters.AddWithValue("@k", odunc.KitapId);
                komut.Parameters.AddWithValue("@u", odunc.UyeId);
                if ((long)komut.ExecuteScalar() > 0)
                    throw new InvalidOperationException("Bu üye bu kitabı zaten ödünç almış ve henüz iade etmemiş.");
            }

            // 3) Ödünç kaydını ekle
            using (var komut = baglanti.CreateCommand())
            {
                komut.Transaction = islem;
                komut.CommandText = @"INSERT INTO Oduncler (KitapId, UyeId, OduncTarihi, SonTeslimTarihi)
                                      VALUES (@k, @u, @ot, @st)";
                komut.Parameters.AddWithValue("@k", odunc.KitapId);
                komut.Parameters.AddWithValue("@u", odunc.UyeId);
                komut.Parameters.AddWithValue("@ot", Veritabani.TarihYaz(odunc.OduncTarihi));
                komut.Parameters.AddWithValue("@st", Veritabani.TarihYaz(odunc.SonTeslimTarihi));
                komut.ExecuteNonQuery();
            }

            // 4) Stoğu azalt
            using (var komut = baglanti.CreateCommand())
            {
                komut.Transaction = islem;
                komut.CommandText = "UPDATE Kitaplar SET Stok = Stok - 1 WHERE Id=@id";
                komut.Parameters.AddWithValue("@id", odunc.KitapId);
                komut.ExecuteNonQuery();
            }

            islem.Commit();
        }

        public void IadeAl(int oduncId)
        {
            using var baglanti = _vt.BaglantiAc();
            using var islem = baglanti.BeginTransaction();

            long kitapId;
            using (var komut = baglanti.CreateCommand())
            {
                komut.Transaction = islem;
                komut.CommandText = "SELECT KitapId, IadeTarihi FROM Oduncler WHERE Id=@id";
                komut.Parameters.AddWithValue("@id", oduncId);
                using var okuyucu = komut.ExecuteReader();
                if (!okuyucu.Read())
                    throw new InvalidOperationException("Ödünç kaydı bulunamadı.");
                if (!okuyucu.IsDBNull(1))
                    throw new InvalidOperationException("Bu kitap zaten iade edilmiş.");
                kitapId = okuyucu.GetInt64(0);
            }

            using (var komut = baglanti.CreateCommand())
            {
                komut.Transaction = islem;
                komut.CommandText = "UPDATE Oduncler SET IadeTarihi=@t WHERE Id=@id";
                komut.Parameters.AddWithValue("@t", Veritabani.TarihYaz(DateTime.Today));
                komut.Parameters.AddWithValue("@id", oduncId);
                komut.ExecuteNonQuery();
            }

            using (var komut = baglanti.CreateCommand())
            {
                komut.Transaction = islem;
                komut.CommandText = "UPDATE Kitaplar SET Stok = Stok + 1 WHERE Id=@id";
                komut.Parameters.AddWithValue("@id", kitapId);
                komut.ExecuteNonQuery();
            }

            islem.Commit();
        }

        // Ödünç kayıtlarını kitap ve üye adlarıyla birlikte tablo olarak döndürür.
        public DataTable Listele(bool sadeceIadeEdilmeyenler)
        {
            string sql = @"SELECT o.Id AS 'No', k.Ad AS 'Kitap', k.Yazar AS 'Yazar',
                                  u.Ad || ' ' || u.Soyad AS 'Üye',
                                  o.OduncTarihi AS 'Ödünç Tarihi', o.SonTeslimTarihi AS 'Son Teslim',
                                  IFNULL(o.IadeTarihi, '-') AS 'İade Tarihi'
                           FROM Oduncler o
                           JOIN Kitaplar k ON k.Id = o.KitapId
                           JOIN Uyeler u ON u.Id = o.UyeId";
            if (sadeceIadeEdilmeyenler)
                sql += " WHERE o.IadeTarihi IS NULL";
            sql += " ORDER BY o.OduncTarihi DESC, o.Id DESC";

            using var baglanti = _vt.BaglantiAc();
            using var komut = baglanti.CreateCommand();
            komut.CommandText = sql;

            var tablo = new DataTable();
            using var okuyucu = komut.ExecuteReader();
            tablo.Load(okuyucu);
            return tablo;
        }
    }
}
