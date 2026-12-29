using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StokSiparis
{
    internal class Musteri
    {
        public int Id { get; set; }
        public string AdSoyad { get; set; }
        public string TelefonNo { get; set; }
        public Musteri(int id, string adSoyad, string telefonNo)
        {
            Id = id;
            AdSoyad = adSoyad;
            TelefonNo = telefonNo;
        }
    }
}
