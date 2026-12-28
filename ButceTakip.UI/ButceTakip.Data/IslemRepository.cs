using System;
using System.Collections.Generic;
using System.Text;
using ButceTakip.Core;
using Microsoft.EntityFrameworkCore;

namespace ButceTakip.Data;

public class IslemRepository : Repository<Islem>
{
    public IslemRepository(ButceDbContext db) : base(db)
    {
    }

    // İşlemleri kategori ve hesap bilgisiyle, en yeniden eskiye getirir
    public override List<Islem> Listele() =>
        _db.Islemler
            .Include(i => i.Kategori)
            .Include(i => i.Hesap)
            .OrderByDescending(i => i.Tarih)
            // Aynı gün içinde son eklenen üstte olsun
            .ThenByDescending(i => i.Id)
            .ToList();
}