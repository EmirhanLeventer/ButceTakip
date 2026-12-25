using ButceTakip.Core;

namespace ButceTakip.UI
{
    // İşlemler tablosunun bir satırı: işlemin ekranda görünen hali
    public class IslemSatiri
    {
        public int Id { get; }
        public DateTime Tarih { get; }
        public string Tur { get; }
        public string Aciklama { get; }
        public string Kategori { get; }
        public string Hesap { get; }

        // Gelir artı, gider eksi görünür. Alttaki toplam da böylece net tutarı verir
        public decimal Tutar { get; }

        public IslemSatiri(Islem islem)
        {
            Id = islem.Id;
            Tarih = islem.Tarih;
            Tur = islem is Gelir ? "Gelir" : "Gider";
            Aciklama = islem.Aciklama;
            Kategori = islem.Kategori?.Ad ?? "";
            Hesap = islem.Hesap?.Ad ?? "";
            Tutar = islem.BakiyeEtkisi();
        }
    }
}
