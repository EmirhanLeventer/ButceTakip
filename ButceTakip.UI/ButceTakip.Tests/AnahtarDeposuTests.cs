using ButceTakip.Data;

namespace ButceTakip.Tests;

// Gerçek anahtar dosyasına dokunmaz, her test kendi geçici klasörünü kullanır
public class AnahtarDeposuTests : IDisposable
{
    private readonly string _klasor = Path.Combine(Path.GetTempPath(), "ButceTakipTest_" + Guid.NewGuid());
    private readonly AnahtarDeposu _depo;

    public AnahtarDeposuTests() => _depo = new AnahtarDeposu(_klasor);

    public void Dispose() => Directory.Delete(_klasor, true);

    [Fact]
    public void AnahtarYoksaBosDoner()
    {
        Assert.Equal("", _depo.Oku());
    }

    [Fact]
    public void KaydedilenAnahtarBoslukTemizlenerekOkunur()
    {
        _depo.Kaydet("  test-anahtar_1\n");

        Assert.Equal("test-anahtar_1", new AnahtarDeposu(_klasor).Oku());
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("iki kelime")]
    [InlineData("şifre")]
    public void GecersizAnahtarEskisiniBozmaz(string anahtar)
    {
        _depo.Kaydet("eski");

        Assert.Throws<ArgumentException>(() => _depo.Kaydet(anahtar));
        Assert.Equal("eski", _depo.Oku());
    }

    [Fact]
    public void SilinenAnahtarBosOkunur()
    {
        _depo.Kaydet("test");
        _depo.Sil();
        _depo.Sil(); // dosya yokken de hata vermez

        Assert.Equal("", _depo.Oku());
    }
}
