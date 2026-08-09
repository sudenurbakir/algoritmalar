using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== 1. ARRAY (SABİT DİZİ) ÖRNEĞİ ===");
        // Boyutu baştan 3 olarak belirlenmiştir, değiştirilemez.
        string[] haftaninGunleri = new string[3] { "Pazartesi", "Salı", "Çarşamba" };
        
        // Indeks ile anında erişim (0. indeks)
        Console.WriteLine($"İlk Gün: {haftaninGunleri[0]}");
        Console.WriteLine($"Eleman Sayısı: {haftaninGunleri.Length}\n");


        Console.WriteLine("=== 2. LIST (DİNAMİK LİSTE) ÖRNEĞİ ===");
        // Boyut belirtmeye gerek yoktur, eleman eklendikçe dinamik olarak büyür.
        List<string> alisverisSepeti = new List<string>();
        
        // Eleman ekleme
        alisverisSepeti.Add("Elma");
        alisverisSepeti.Add("Süt");
        alisverisSepeti.Add("Ekmek");

        // Eleman çıkarma
        alisverisSepeti.Remove("Süt");

        Console.WriteLine($"Sepetteki Ürün Sayısı: {alisverisSepeti.Count}");
        foreach (var urun in alisverisSepeti)
        {
            Console.WriteLine($"- {urun}");
        }
        Console.WriteLine();


        Console.WriteLine("=== 3. DICTIONARY (KEY-VALUE / HASH TABLE) ÖRNEĞİ ===");
        // Key: Müşteri ID (int), Value: Müşteri Adı (string)
        Dictionary<int, string> musteriler = new Dictionary<int, string>();

        // Veri Ekleme
        musteriler.Add(101, "Ahmet Yılmaz");
        musteriler.Add(102, "Ayşe Kaya");
        musteriler.Add(103, "Mehmet Demir");

        // Key üzerinden döngü kurmadan doğrudan anında erişim
        int arananMusteriId = 102;
        if (musteriler.ContainsKey(arananMusteriId))
        {
            Console.WriteLine($"Müşteri ID: {arananMusteriId} -> Adı: {musteriler[arananMusteriId]}");
        }
    }
}
