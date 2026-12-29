
bool devam = true;
void MenuyuGoster()
{
    Console.WriteLine("=== STOK VE SİPARİŞ ===");
    Console.WriteLine("1 - Ürün ekle");
    Console.WriteLine("2 - Ürünleri listele");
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
        devam = false;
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


