using System.Data;

namespace KutuphaneOtomasyonu.Veri
{
    /// <summary>
    /// Raporlar: filtrelenmiş ödünç listesi ve en çok ödünç alınan kitaplar.
    /// </summary>
    public class RaporIslemleri
    {
        // Rapor ekranındaki "Durum" filtresinin seçenekleri
        public enum OduncDurumu
        {
            Tumu,
            IadeEdilmemis,
            IadeEdilmis,
            Gecikmis
        }

        private readonly Veritabani _vt;

        public RaporIslemleri(Veritabani vt)
        {
            _vt = vt;
        }

        /// <summary>
        /// Ödünç kayıtlarını filtreler.
        /// </summary>
        /// <param name="baslangic">Ödünç tarihi en erken bu gün olsun</param>
        /// <param name="bitis">Ödünç tarihi en geç bu gün olsun</param>
        /// <param name="uyeId">0 ise tüm üyeler</param>
        /// <param name="kitapAranan">Kitap adı / yazar içinde aranacak metin (boş olabilir)</param>
        /// <param name="durum">İade durumu filtresi</param>
        public DataTable OduncRaporu(DateTime baslangic, DateTime bitis, int uyeId, string kitapAranan, OduncDurumu durum)
        {
            string sql = @"SELECT o.Id AS 'No', k.Ad AS 'Kitap', k.Yazar AS 'Yazar',
                                  u.Ad || ' ' || u.Soyad AS 'Üye',
                                  o.OduncTarihi AS 'Ödünç Tarihi', o.SonTeslimTarihi AS 'Son Teslim',
                                  IFNULL(o.IadeTarihi, '-') AS 'İade Tarihi',
                                  CASE
                                      WHEN o.IadeTarihi IS NOT NULL THEN 'İade edildi'
                                      WHEN o.SonTeslimTarihi < @bugun THEN 'Gecikmiş'
                                      ELSE 'Üyede'
                                  END AS 'Durum'
                           FROM Oduncler o
                           JOIN Kitaplar k ON k.Id = o.KitapId
                           JOIN Uyeler u ON u.Id = o.UyeId
                           WHERE o.OduncTarihi BETWEEN @bas AND @bit
                             AND (KUCUK(k.Ad) LIKE @kitap OR KUCUK(k.Yazar) LIKE @kitap)";

            if (uyeId > 0)
                sql += " AND o.UyeId = @uye";

            switch (durum)
            {
                case OduncDurumu.IadeEdilmemis:
                    sql += " AND o.IadeTarihi IS NULL";
                    break;
                case OduncDurumu.IadeEdilmis:
                    sql += " AND o.IadeTarihi IS NOT NULL";
                    break;
                case OduncDurumu.Gecikmis:
                    sql += " AND o.IadeTarihi IS NULL AND o.SonTeslimTarihi < @bugun";
                    break;
            }

            sql += " ORDER BY o.OduncTarihi DESC, o.Id DESC";

            using var baglanti = _vt.BaglantiAc();
            using var komut = baglanti.CreateCommand();
            komut.CommandText = sql;
            komut.Parameters.AddWithValue("@bas", Veritabani.TarihYaz(baslangic));
            komut.Parameters.AddWithValue("@bit", Veritabani.TarihYaz(bitis));
            komut.Parameters.AddWithValue("@bugun", Veritabani.TarihYaz(DateTime.Today));
            komut.Parameters.AddWithValue("@kitap", "%" + kitapAranan.Trim().ToLower(new System.Globalization.CultureInfo("tr-TR")) + "%");
            komut.Parameters.AddWithValue("@uye", uyeId);

            var tablo = new DataTable();
            using var okuyucu = komut.ExecuteReader();
            tablo.Load(okuyucu);
            return tablo;
        }

        /// <summary>
        /// Verilen tarih aralığında en çok ödünç alınan kitapları sıralar.
        /// </summary>
        public DataTable EnCokOduncAlinanlar(DateTime baslangic, DateTime bitis, int adet)
        {
            const string sql = @"SELECT k.Ad AS 'Kitap', k.Yazar AS 'Yazar', COUNT(o.Id) AS 'Ödünç Sayısı'
                                 FROM Oduncler o
                                 JOIN Kitaplar k ON k.Id = o.KitapId
                                 WHERE o.OduncTarihi BETWEEN @bas AND @bit
                                 GROUP BY k.Id, k.Ad, k.Yazar
                                 ORDER BY COUNT(o.Id) DESC, k.Ad COLLATE TURKCE
                                 LIMIT @adet";

            using var baglanti = _vt.BaglantiAc();
            using var komut = baglanti.CreateCommand();
            komut.CommandText = sql;
            komut.Parameters.AddWithValue("@bas", Veritabani.TarihYaz(baslangic));
            komut.Parameters.AddWithValue("@bit", Veritabani.TarihYaz(bitis));
            komut.Parameters.AddWithValue("@adet", adet);

            var tablo = new DataTable();
            using var okuyucu = komut.ExecuteReader();
            tablo.Load(okuyucu);
            return tablo;
        }
    }
}
