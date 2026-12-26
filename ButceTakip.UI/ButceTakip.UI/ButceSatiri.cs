using ButceTakip.Core;

namespace ButceTakip.UI
{
    // Bütçeler tablosunun bir satırı
    public class ButceSatiri
    {
        public int Id { get; }
        public string Kategori { get; }
        public decimal Limit { get; }
        public decimal Harcanan { get; }
        public decimal Kalan { get; }
        public decimal KullanimYuzdesi { get; }
        public bool Asildi { get; }
        public string Durum => Asildi ? "Aşıldı" : "Limit içinde";

        public ButceSatiri(ButceDurumu durum)
        {
            Id = durum.ButceId;
            Kategori = durum.KategoriAdi;
            Limit = durum.Limit;
            Harcanan = durum.Harcanan;
            Kalan = durum.Kalan;
            KullanimYuzdesi = durum.KullanimYuzdesi;
            Asildi = durum.Asildi;
        }
    }
}
