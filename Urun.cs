using StokSiparis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StokSiparis
{
    internal class Urun
    {
        public int Id {  get; set; }
        public string Ad {  get; set; }
        public decimal Fiyat { get; set; }
        public int Stok {  get; set; }

        public Urun(int id, string ad, decimal fiyat, int stok ) 
        { 
            Id = id;
            Ad = ad;
            Fiyat = fiyat;
            Stok = stok;
        }
    }

}
