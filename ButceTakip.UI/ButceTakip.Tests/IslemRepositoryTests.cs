using ButceTakip.Core;
using ButceTakip.Data;

namespace ButceTakip.Tests;

public class IslemRepositoryTests : IDisposable
{
    private readonly TestVeritabani _test = new();

    public void Dispose() => _test.Dispose();

    [Fact]
    public void Listele_AyniGundeSonEklenenEnUstteGelir()
    {
        var islemler = new IslemRepository(_test.Db);
        DateTime bugun = new(2026, 12, 28);

        islemler.Ekle(new Gider(10, "Birinci", bugun) { KategoriId = 3, HesapId = 1 });
        islemler.Ekle(new Gider(20, "İkinci", bugun) { KategoriId = 3, HesapId = 1 });
        islemler.Ekle(new Gider(30, "Dünkü", bugun.AddDays(-1)) { KategoriId = 3, HesapId = 1 });

        Assert.Equal(["İkinci", "Birinci", "Dünkü"], islemler.Listele().Select(i => i.Aciklama));
    }
}
