using System;
using System.Collections.Generic;
using System.Text;

namespace ButceTakip.Core;

public interface IRepository<T> where T : class
{
    List<T> Listele();
    T? Getir(int id);
    void Ekle(T kayit);
    void Guncelle(T kayit);
    void Sil(int id);
}
