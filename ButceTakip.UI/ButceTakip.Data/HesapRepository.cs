using ButceTakip.Core;
using Microsoft.EntityFrameworkCore;

namespace ButceTakip.Data;

public class HesapRepository : Repository<Hesap>
{
    public HesapRepository(ButceDbContext db) : base(db)
    {
    }

    // Hesapları işlemleriyle birlikte getirir, güncel bakiye bunlardan hesaplanır
    public override List<Hesap> Listele() =>
        _db.Hesaplar
            .Include(h => h.Islemler)
            .ToList();
}
