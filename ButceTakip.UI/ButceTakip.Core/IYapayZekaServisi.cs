namespace ButceTakip.Core;

// Yapay zeka işini yapan sınıfların uyacağı sözleşme
public interface IYapayZekaServisi
{
    // Açıklamaya uyan kategoriyi verilen listeden seçer, bulamazsa null döner
    Task<Kategori?> KategoriOnerAsync(string aciklama, List<Kategori> kategoriler);

    // Ayın toplamlarına bakıp kısa bir yorum ve öneri yazar
    Task<AiAnaliz> AylikAnalizAsync(AylikOzet ozet, List<KategoriHarcama> harcamalar, List<ButceDurumu> butceler);
}
