using System.Globalization;
using ButceTakip.Core;
using DevExpress.Drawing;
using DevExpress.Drawing.Printing;
using DevExpress.XtraPrinting;
using DevExpress.XtraReports.UI;

namespace ButceTakip.UI
{
    // Bir ayın PDF raporu. Veriyi hazır alır, sadece sayfaya yerleştirir
    public class AylikRapor : XtraReport
    {
        // Ölçüler inçin yüzde biri: A4 sayfa 827 geniş, iki yandan 60 boşluk kalınca 707
        private const int KenarBoslugu = 60;
        private const float Genislik = 707;

        // DevExpress deneme sürümü her sayfanın üstüne lisans yazısı basar, rapor onun altından başlasın
        private const int UstBosluk = 110;

        private const float SatirYuksekligi = 24;

        private static readonly CultureInfo Turkce = new("tr-TR");
        private static readonly Color BaslikRengi = Color.FromArgb(37, 125, 224);
        private static readonly Color AsimRengi = Color.FromArgb(200, 60, 20);

        private readonly ReportHeaderBand _ustBolum = new();

        // Üst bölümde sıradaki parçanın konacağı yükseklik
        private float _y;

        public AylikRapor(AylikOzet ozet, List<KategoriHarcama> harcamalar,
            List<ButceDurumu> butceler, List<Islem> islemler, AiAnaliz? analiz)
        {
            PaperKind = DXPaperKind.A4;
            Margins = new DXMargins(KenarBoslugu, KenarBoslugu, UstBosluk, KenarBoslugu);
            Font = new DXFont("Segoe UI", 10);

            string ay = new DateTime(ozet.Yil, ozet.Ay, 1).ToString("MMMM yyyy", Turkce);
            DisplayName = "Aylık Bütçe Raporu - " + ay;

            Bands.Add(_ustBolum);
            YaziEkle(DisplayName, 18, BaslikRengi);
            YaziEkle($"Hazırlanma tarihi: {DateTime.Now:dd.MM.yyyy HH:mm}", 9, Color.Gray);

            ToplamlariEkle(ozet);
            KategorileriEkle(harcamalar, ozet.ToplamGider);
            ButceleriEkle(butceler);
            AnaliziEkle(analiz);
            IslemleriEkle(islemler);
            SayfaNumarasiEkle();
        }

        private void ToplamlariEkle(AylikOzet ozet)
        {
            BaslikEkle("Özet");
            XRTable tablo = TabloEkle();
            SatirEkle(tablo, "Toplam gelir", ParaBicimi.Yaz(ozet.ToplamGelir));
            SatirEkle(tablo, "Toplam gider", ParaBicimi.Yaz(ozet.ToplamGider));
            KalinYap(SatirEkle(tablo, "Kalan", ParaBicimi.Yaz(ozet.Net)));
            TabloyuBitir(tablo);
        }

        private void KategorileriEkle(List<KategoriHarcama> harcamalar, decimal toplamGider)
        {
            BaslikEkle("Kategoriye göre gider");
            if (harcamalar.Count == 0)
            {
                YaziEkle("Bu ayda gider yok.", 10, Color.Black);
                return;
            }

            XRTable tablo = TabloEkle();
            BaslikSatiriYap(SatirEkle(tablo, "Kategori", "Tutar", "Payı"));
            foreach (KategoriHarcama harcama in harcamalar)
                SatirEkle(tablo, harcama.KategoriAdi, ParaBicimi.Yaz(harcama.Toplam),
                    YuzdeYaz(harcama.Toplam / toplamGider * 100));
            TabloyuBitir(tablo);
        }

        private void ButceleriEkle(List<ButceDurumu> butceler)
        {
            BaslikEkle("Bütçeler");
            if (butceler.Count == 0)
            {
                YaziEkle("Bu ay için bütçe konmamış.", 10, Color.Black);
                return;
            }

            XRTable tablo = TabloEkle();
            BaslikSatiriYap(SatirEkle(tablo, "Kategori", "Limit", "Harcanan", "Kullanım", "Durum"));
            foreach (ButceDurumu butce in butceler)
            {
                XRTableRow satir = SatirEkle(tablo, butce.KategoriAdi, ParaBicimi.Yaz(butce.Limit),
                    ParaBicimi.Yaz(butce.Harcanan), YuzdeYaz(butce.KullanimYuzdesi),
                    butce.Asildi ? "Aşıldı" : "Limit içinde");
                if (butce.Asildi)
                    satir.ForeColor = AsimRengi;
            }
            TabloyuBitir(tablo);
        }

        // Kayıtlı analiz yoksa bu bölüm rapora hiç konmaz
        private void AnaliziEkle(AiAnaliz? analiz)
        {
            if (analiz == null)
                return;

            BaslikEkle(analiz.Kaynak == "Gemini"
                ? "Aylık analiz (yapay zeka yazdı)"
                : "Aylık analiz (yapay zeka kullanılmadı)");
            YaziEkle(analiz.Metin, 10, Color.Black);
            YaziEkle($"Analiz tarihi: {analiz.Tarih:dd.MM.yyyy HH:mm}", 9, Color.Gray);
        }

        // İşlemler veriye bağlanır: Detail bandı listedeki her işlem için bir kez basılır
        private void IslemleriEkle(List<Islem> islemler)
        {
            BaslikEkle("İşlemler");

            DataSource = islemler.OrderBy(i => i.Tarih).ThenBy(i => i.Id).Select(i => new IslemSatiri(i)).ToList();

            // Sütun başlıkları yeni sayfada tekrar yazılsın
            var baslik = new GroupHeaderBand { HeightF = SatirYuksekligi, RepeatEveryPage = true };
            XRTable baslikTablosu = YeniTablo(0);
            BaslikSatiriYap(IslemSatiriEkle(baslikTablosu, "Tarih", "Açıklama", "Kategori", "Hesap", "Tutar"));
            baslik.Controls.Add(baslikTablosu);

            var detay = new DetailBand { HeightF = SatirYuksekligi };
            XRTable tablo = YeniTablo(0);
            XRTableRow satir = IslemSatiriEkle(tablo, "", "", "", "", "");
            Bagla(satir.Cells[0], nameof(IslemSatiri.Tarih), "{0:dd.MM.yyyy}");
            Bagla(satir.Cells[1], nameof(IslemSatiri.Aciklama));
            Bagla(satir.Cells[2], nameof(IslemSatiri.Kategori));
            Bagla(satir.Cells[3], nameof(IslemSatiri.Hesap));
            Bagla(satir.Cells[4], nameof(IslemSatiri.Tutar), "{0:n2} TL");
            detay.Controls.Add(tablo);

            Bands.AddRange(new Band[] { baslik, detay });
        }

        private void SayfaNumarasiEkle()
        {
            var sayfa = new XRPageInfo
            {
                PageInfo = PageInfo.NumberOfTotal,
                TextFormatString = "Sayfa {0} / {1}",
                BoundsF = new RectangleF(0, 5, Genislik, 20),
                TextAlignment = TextAlignment.MiddleRight,
                ForeColor = Color.Gray
            };

            var altBolum = new BottomMarginBand();
            altBolum.Controls.Add(sayfa);
            Bands.Add(altBolum);
        }

        // Hücrede satır sınıfının hangi özelliğinin yazılacağını söyler
        private static void Bagla(XRTableCell hucre, string ozellik, string bicim = "")
        {
            hucre.ExpressionBindings.Add(new ExpressionBinding("BeforePrint", "Text", $"[{ozellik}]"));
            hucre.TextFormatString = bicim;
        }

        private void BaslikEkle(string metin)
        {
            _y += 14;
            YaziEkle(metin, 13, BaslikRengi);
        }

        // Metin uzunsa yazı kendiliğinden büyür, altındakiler aşağı kayar
        private void YaziEkle(string metin, float boyut, Color renk)
        {
            float yukseklik = boyut * 2.2f;
            _ustBolum.Controls.Add(new XRLabel
            {
                Text = metin,
                Font = new DXFont("Segoe UI", boyut),
                ForeColor = renk,
                BoundsF = new RectangleF(0, _y, Genislik, yukseklik),
                Multiline = true,
                CanGrow = true
            });
            _y += yukseklik;
        }

        private XRTable TabloEkle()
        {
            XRTable tablo = YeniTablo(_y);
            // Satırlar eklenirken tablo yükseklikleri kendisi değiştirmesin
            tablo.BeginInit();
            _ustBolum.Controls.Add(tablo);
            return tablo;
        }

        private void TabloyuBitir(XRTable tablo)
        {
            tablo.HeightF = tablo.Rows.Count * SatirYuksekligi;
            tablo.EndInit();
            _y += tablo.HeightF;
        }

        private static XRTable YeniTablo(float y) => new()
        {
            BoundsF = new RectangleF(0, y, Genislik, SatirYuksekligi),
            Borders = BorderSide.Bottom,
            BorderColor = Color.LightGray,
            Padding = new PaddingInfo(4, 4, 2, 2)
        };

        // İlk sütun sola, diğerleri sağa yaslanır
        private static XRTableRow SatirEkle(XRTable tablo, params string[] yazilar)
        {
            var satir = new XRTableRow { HeightF = SatirYuksekligi };
            foreach (string yazi in yazilar)
                satir.Cells.Add(new XRTableCell
                {
                    Text = yazi,
                    Weight = 1,
                    TextAlignment = satir.Cells.Count == 0 ? TextAlignment.MiddleLeft : TextAlignment.MiddleRight
                });
            tablo.Rows.Add(satir);
            return satir;
        }

        // İşlemlerde yalnız tutar sağa yaslanır, açıklama sütunu daha geniştir
        private static XRTableRow IslemSatiriEkle(XRTable tablo, params string[] yazilar)
        {
            double[] genislikler = { 1, 2.4, 1.2, 1.2, 1.3 };

            XRTableRow satir = SatirEkle(tablo, yazilar);
            for (int i = 0; i < satir.Cells.Count; i++)
            {
                satir.Cells[i].Weight = genislikler[i];
                if (i < satir.Cells.Count - 1)
                    satir.Cells[i].TextAlignment = TextAlignment.MiddleLeft;
            }
            return satir;
        }

        private static void KalinYap(XRTableRow satir) =>
            satir.Font = new DXFont("Segoe UI", 10, DXFontStyle.Bold);

        private static void BaslikSatiriYap(XRTableRow satir)
        {
            KalinYap(satir);
            satir.BackColor = Color.FromArgb(232, 240, 250);
        }

        private static string YuzdeYaz(decimal yuzde) => "%" + yuzde.ToString("0.#", Turkce);
    }
}
