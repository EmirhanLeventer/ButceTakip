using System;
using System.Collections.Generic;
using System.Text;

namespace ButceTakip.Core;

public class Gelir : Islem
{
    public Gelir(decimal tutar, string aciklama, DateTime tarih)
        : base(tutar, aciklama, tarih)
    {
    }

    public override decimal BakiyeEtkisi() => Tutar;
}
