using ButceTakip.Core;

namespace ButceTakip.UI
{
    // Kategoriler tablosunun bir satırı. Kategorinin kopyasıdır, düzenlemeden vazgeçilirse tablo bozulmaz
    public class KategoriSatiri
    {
        public int Id { get; }
        public string Ad { get; }
        public string Tur { get; }

        public KategoriSatiri(Kategori kategori)
        {
            Id = kategori.Id;
            Ad = kategori.Ad;
            Tur = kategori.Tur == KategoriTuru.Gelir ? "Gelir" : "Gider";
        }
    }
}
