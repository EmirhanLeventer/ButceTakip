namespace ButceTakip.Core;

// Yapay zeka işini yapan sınıfların uyacağı sözleşme
public interface IYapayZekaServisi
{
    // Açıklamaya uyan kategoriyi verilen listeden seçer, bulamazsa null döner
    Task<Kategori?> KategoriOnerAsync(string aciklama, List<Kategori> kategoriler);
}
