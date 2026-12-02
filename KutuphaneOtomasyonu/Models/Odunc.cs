namespace KutuphaneOtomasyonu.Models
{
    /// <summary>
    /// Oduncler tablosundaki bir kaydı (bir kitabın bir üyeye verilmesi) temsil eden sınıf.
    /// </summary>
    public class Odunc
    {
        public int Id { get; set; }
        public int KitapId { get; set; }
        public int UyeId { get; set; }
        public DateTime OduncTarihi { get; set; }
        public DateTime SonTeslimTarihi { get; set; }
        public DateTime? IadeTarihi { get; set; }   // null ise kitap henüz iade edilmemiştir

        // Kitap iade edildi mi?
        public bool IadeEdildi
        {
            get { return IadeTarihi.HasValue; }
        }

        // Kitap iade edilmemiş ve son teslim tarihi geçmişse gecikmiştir.
        public bool Gecikti
        {
            get { return !IadeEdildi && DateTime.Today > SonTeslimTarihi; }
        }

        // 1) Yeni ödünç kaydı için kurucu
        public Odunc(int kitapId, int uyeId, DateTime oduncTarihi, DateTime sonTeslimTarihi)
        {
            if (sonTeslimTarihi.Date < oduncTarihi.Date)
                throw new ArgumentException("Son teslim tarihi, ödünç tarihinden önce olamaz.");

            KitapId = kitapId;
            UyeId = uyeId;
            OduncTarihi = oduncTarihi.Date;
            SonTeslimTarihi = sonTeslimTarihi.Date;
            IadeTarihi = null;
        }

        // 2) Ödünç süresi gün olarak verilirse son teslim tarihini kendisi hesaplar.
        public Odunc(int kitapId, int uyeId, int gunSayisi)
            : this(kitapId, uyeId, DateTime.Today, DateTime.Today.AddDays(gunSayisi))
        {
        }
    }
}
