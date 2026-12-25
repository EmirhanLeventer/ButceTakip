using ButceTakip.Core;

namespace ButceTakip.UI
{
    // Hesaplar tablosunun bir satırı: güncel bakiye işlemlerden hesaplanmış halde durur
    public class HesapSatiri
    {
        public int Id { get; }
        public string Ad { get; }
        public decimal BaslangicBakiyesi { get; }
        public decimal GuncelBakiye { get; }

        public HesapSatiri(Hesap hesap)
        {
            Id = hesap.Id;
            Ad = hesap.Ad;
            BaslangicBakiyesi = hesap.BaslangicBakiyesi;
            GuncelBakiye = hesap.GuncelBakiye();
        }
    }
}
