using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StokSiparis
{
    internal class Kategori
    {
        public int Id { get; set; }
        public string Ad { get; set; }

        public Kategori(int id, string ad)
        {
            Id = id;
            Ad = ad;
        }
    }
}
