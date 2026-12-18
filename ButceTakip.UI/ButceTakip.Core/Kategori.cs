using System;
using System.Collections.Generic;
using System.Text;

namespace ButceTakip.Core;

public enum KategoriTuru
{
    Gelir,
    Gider,
}
public class Kategori
{
    private string _ad = string.Empty;

    public int Id { get; set; }
    public KategoriTuru Tur { get; set; }

    public string Ad
    {
        get => _ad;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Kategori adı boş bırakılmaz.");
            _ad = value.Trim();
        }
    }

    public Kategori(string ad, KategoriTuru tur)
    {
        Ad = ad;
        Tur = tur;
    }
}
