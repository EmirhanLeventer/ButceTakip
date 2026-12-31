# ButceTakip

Yapay zeka destekli kişisel bütçe takip uygulaması. Gelir ve giderler kaydedilir, kategorilere aylık limit konur, limit aşılınca program uyarır. Yapay zeka harcamanın kategorisini önerir ve ayın harcamalarını yorumlar.

Fırat Üniversitesi YMH219 Nesne Tabanlı Programlama dersi dönem projesidir.

![Programın tanıtımı](docs/tanitim.gif)

Görüntülerdeki veriler örnektir.

## Özellikler

- Gelir ve gider ekleme, düzenleme, silme ve arama
- Kategori ve hesap yönetimi
- Kategoriye aylık bütçe koyma, aşılınca uyarı
- Ayın özeti, kategoriye göre gider ve son 6 ay grafikleri
- İşlem açıklamasına göre otomatik kategori önerisi
- Aylık harcama analizi
- Aylık raporu PDF olarak kaydetme
- Koyu ve açık tema

## Görünüm

Program koyu temayla açılır. Ana ekrandaki **Koyu / Açık** düğmesi temayı değiştirir. Arayüzde DevExpress'in WXI teması kullanılır; gelirler yeşil, giderler kırmızı yazılır, bütçelerin ne kadarının dolduğu tabloda çubukla gösterilir.

![Ana ekran](docs/ana-ekran.png)

![Özet ekranı](docs/ozet.png)

## Teknolojiler

| Teknoloji | Ne için |
|---|---|
| C#, .NET 10, Windows Forms | Masaüstü uygulaması |
| DevExpress WinForms 26.2 | Ribbon, tablo, grafik ve PDF raporu |
| SQLite ve Entity Framework Core 10 | Veritabanı |
| Google Gemini API | Kategori önerisi ve aylık analiz |
| xUnit | Birim testleri |

## Gerekenler

- Windows 10 veya 11
- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) ya da .NET 10 destekli Visual Studio 2026
- DevExpress WinForms 26.2.3 (deneme sürümü yeterli). Proje, kurulumla gelen NuGet paketlerini kullanır. DevExpress kurulu değilse arayüz projesi derlenmeyebilir.

Ayrı bir veritabanı sunucusu gerekmez.

## Kurulum ve çalıştırma

```
git clone https://github.com/EmirhanLeventer/ButceTakip.git
cd ButceTakip
dotnet build ButceTakip.UI/ButceTakip.UI.slnx
dotnet run --project ButceTakip.UI/ButceTakip.UI/ButceTakip.csproj
```

Visual Studio ile: `ButceTakip.UI/ButceTakip.UI.slnx` dosyasını açın, `ButceTakip` projesini başlangıç projesi yapın, F5'e basın.

Veritabanı ilk açılışta `%LOCALAPPDATA%\ButceTakip\butce.db` olarak, hazır kategoriler ve "Nakit" hesabıyla kendiliğinden oluşur.

DevExpress deneme sürümünde açılışta bir tanıtım penceresi çıkar, derlemede DX1000 uyarısı görünür ve PDF sayfalarının üstüne lisans yazısı basılır.

## Yapay zeka ayarı

Program anahtar olmadan da çalışır: kategori önerisini anahtar kelimelerle, analizi hazır cümlelerle yapar. Gemini kullanmak için:

1. [aistudio.google.com](https://aistudio.google.com) adresinden API anahtarı alın.
2. Programda **Ayarlar** düğmesine basıp anahtarı kaydedin.

Anahtar bu depoda yer almaz. Sadece bilgisayarınızda, `%LOCALAPPDATA%\ButceTakip\gemini_anahtar.txt` dosyasında şifrelenmeden saklanır. Anahtar girilince kategori önerisi için işlem açıklaması ve kategori adları, analiz için ayın toplamları, kategori toplamları ve bütçe limitleri Google'a gönderilir. İnternet yoksa ya da hata olursa program yedek yönteme geçer.

## Testler

```
dotnet test ButceTakip.UI/ButceTakip.UI.slnx
```

Testler bellekte geçici bir veritabanı kullanır, gerçek kayıtlara dokunmaz.

## Proje yapısı

| Proje | Görevi |
|---|---|
| `ButceTakip.Core` | Sınıflar ve iş kuralları (işlem, kategori, hesap, bütçe, özet, analiz) |
| `ButceTakip.Data` | Veritabanı erişimi, Gemini bağlantısı |
| `ButceTakip.UI` | Ekranlar ve PDF raporu |
| `ButceTakip.Tests` | Birim testleri |

Core diğer projelere bağlı değildir. Data Core'u, UI ise ikisini de kullanır.

## Geliştiren

Emirhan Leventer
