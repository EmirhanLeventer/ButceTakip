using ButceTakip.Core;
using System;
using System.Collections.Generic;
using System.Text;


namespace ButceTakip.Data;

public class Repository<T> : IRepository<T> where T : class
{
    protected readonly ButceDbContext _db;

    public Repository(ButceDbContext db)
    {
        _db = db;
    }

    public virtual List<T> Listele() => _db.Set<T>().ToList();

    public T? Getir(int id)
    {
        // Henüz kaydedilmemiş değişiklikleri fark ettir, yoksa yeni kayıt okunurken kaybolabiliyor
        _db.ChangeTracker.DetectChanges();
        return _db.Set<T>().Find(id);
    }

    public void Ekle(T kayit)
    {
        _db.Set<T>().Add(kayit);
        _db.SaveChanges();
    }

    public void Guncelle(T kayit)
    {
        _db.Set<T>().Update(kayit);
        _db.SaveChanges();
    }

    public void Sil(int id)
    {
        T? kayit = Getir(id);
        if (kayit == null)
            throw new InvalidOperationException("Silinecek kayıt bulunamadı.");

        _db.Set<T>().Remove(kayit);
        _db.SaveChanges();
    }
}