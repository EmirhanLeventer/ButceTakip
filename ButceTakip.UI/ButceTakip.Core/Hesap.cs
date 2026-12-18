using System;
using System.Collections.Generic;
using System.Text;

namespace ButceTakip.Core;

public class Hesap
{
    private string _ad = string.Empty;

    public int Id { get; set; }
    public decimal BaslangicBakiyesi { get; set; }
    public List<Islem> Islemler { get; } = new();

    public string Ad
    {
        get => _ad;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Hesap adı boş bırakılamaz.");
            _ad = value.Trim();
        }
    }
   
    public Hesap(string ad,decimal baslangicBakiyesi)
    {
        Ad = ad;
        BaslangicBakiyesi = baslangicBakiyesi;
    }

    public decimal GuncelBakiye() => BaslangicBakiyesi + Islemler.Sum(i => i.BakiyeEtkisi());
}
