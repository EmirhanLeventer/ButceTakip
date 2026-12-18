using System;
using System.Collections.Generic;
using System.Text;

namespace ButceTakip.Core;

public class Butce
{
    private decimal _limit;
    private int _ay;

    public int Id { get; set; }
    public int KategoriId { get; set; }
    public Kategori? kategori { get; set; }
    public int Yil { get; set; }

    public int Ay
    {
        get => _ay;
        set
        {
            if (value < 1 || value > 12)
                throw new ArgumentException("Ay 1 ile 12 arasında olmalıdır.");
            _ay = value;
        }
    }

    public decimal Limit
    {
        get => _limit;
        set
        {
            if(value<=0)
            
                throw new ArgumentException("Limit sıfırdan büyük olmalıdır.");
            _limit = value;
        }
    }

    public Butce(int kategoriId,int yil,int ay,decimal limit)
    {
        KategoriId = kategoriId;
        Yil = yil;
        Ay = ay;
        Limit = limit;
    }

    public bool AsildiMi(decimal harcanan) => harcanan > Limit;
}
