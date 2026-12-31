
using StokSiparis;

List<Urun> urunler = new List<Urun>();
urunler.Add(new Urun(1, "Telefon", 30000m, 45));
urunler.Add(new Urun(2, "Tablet", 25000m, 30));

bool devam = true;
void MenuyuGoster()
{
    Console.WriteLine("=== STOK VE SİPARİŞ ===");
    Console.WriteLine("1 - Ürün ekle");
    Console.WriteLine("2 - Ürünleri listele");
    Console.WriteLine("3 - Sipariş oluştur");
    Console.WriteLine("0 - Çıkış");
    Console.Write("Seçimin: ");         
}

while (devam)
{
    MenuyuGoster();
    string? secim = Console.ReadLine();
    if (secim == "1")
    {
        Console.Write("Ürün adı: ");
        string ad = Console.ReadLine() ?? "";
        Console.Write("Stok: ");
        string? stokGirdi = Console.ReadLine();
        Console.Write("Fiyat: ");
        string? fiyatGirdi = Console.ReadLine();
        if (int.TryParse(stokGirdi, out int stok) && decimal.TryParse(fiyatGirdi, out decimal fiyat))
        {
            int yeniId = urunler.Count + 1;
            urunler.Add(new Urun(yeniId, ad, fiyat, stok ));
            Console.WriteLine("Ürün eklendi.");
        } 
        else 
        {
            Console.WriteLine("Fiyat ve stok sayı olmalı."); 
        }

    }
    else if (secim == "2")
    {
        foreach(Urun urn in urunler)
        {
            Console.WriteLine($"{urn.Id} - {urn.Ad} | {urn.Fiyat} TL | Stok: {urn.Stok}");
        }
    }
    else if (secim == "3")
    {
        Console.WriteLine("Yakında");
    }
    else if (secim == "0")
    {
        devam = false;
        Console.WriteLine("Görüşürüz!");
    }
    else
    {
        Console.WriteLine("Geçersiz seçim");
    }
}




