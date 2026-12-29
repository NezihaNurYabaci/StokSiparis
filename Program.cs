
using StokSiparis;

Urun urun1 = new Urun(1, "telefon", 30000m, 45);
Console.WriteLine($"Ad: {urun1.Ad} , Fiyat: {urun1.Fiyat} TL , Stok: {urun1.Stok}");
Urun urun2 = new Urun(2, "tablet", 25000m, 30);
Console.WriteLine($"Ad: {urun2.Ad} , Fiyat: {urun2.Fiyat} TL , Stok: {urun2.Stok}");
urun1.Stok = urun1.Stok - 1;
Console.WriteLine(urun1.Stok);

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
        Console.WriteLine("Yakında");
    }
    else if (secim == "2")
    {
        Console.WriteLine("Yakında");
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




