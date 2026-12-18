using System;
using System.Collections.Generic;
using System.Text;

namespace ButceTakip.Core;

public class Gider : Islem
{
    public Gider(decimal tutar,string aciklama,DateTime tarih)
        : base(tutar, aciklama, tarih)
    {
    }

    public override decimal BakiyeEtkisi() => -Tutar;

}