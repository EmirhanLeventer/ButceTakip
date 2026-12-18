using System;
using System.Collections.Generic;
using System.Text;

namespace ButceTakip.Core;

public abstract class Islem
{
    private decimal _tutar;
    private string _aciklama = string.Empty;

    public int Id { get; set; }
    public DateTime Tarih { get; set; }
    public int KategoriId { get; set; }
    public Kategori? Kategori { get; set; }
    public int HesapId { get; set; }
    public Hesap? Hesap { get; set; }

    public decimal Tutar
    {
        get => _tutar;
        set
        {
            if (value <= 0)
                throw new ArgumentException("Tutar sıfırdan büyük olmalıdır.");
            _tutar = value;
        }
    }

    public string Aciklama
    {
        get => _aciklama;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Açıklama boş bırakılmaz.");
            _aciklama = value.Trim();
        }
    }

    protected Islem(decimal tutar, string aciklama,DateTime tarih)
    {
        Tutar = tutar;
        Aciklama = aciklama;
        Tarih = tarih;
    }

    // Bakiyeye Etkisi: gelirde artı, giderde eksi

    public abstract decimal BakiyeEtkisi();
}
