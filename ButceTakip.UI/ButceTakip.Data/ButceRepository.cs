using ButceTakip.Core;
using Microsoft.EntityFrameworkCore;

namespace ButceTakip.Data;

public class ButceRepository : Repository<Butce>
{
    public ButceRepository(ButceDbContext db) : base(db)
    {
    }

    // Bütçeleri kategori adıyla birlikte getirir
    public override List<Butce> Listele() =>
        _db.Butceler
            .Include(b => b.Kategori)
            .ToList();
}
