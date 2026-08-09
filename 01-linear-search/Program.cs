using System;

class Program
{
    static void Main()
    {
        // Örnek veri kümemiz (sıralı olması şart değil)
        int[] sayilar = { 12, 45, 67, 23, 89, 34, 90 };
        int arananSayi = 23;

        // Algoritmayı çalıştırıyoruz
        int bulunanIndeks = LinearSearch(sayilar, arananSayi);

        // Sonucu ekrana yazdırıyoruz
        if (bulunanIndeks != -1)
        {
            Console.WriteLine($"Sayı bulundu! Dizi indeksi: {bulunanIndeks}");
        }
        else
        {
            Console.WriteLine("Sayı listede bulunamadı.");
        }
    }

    /// <summary>
    /// Linear Search (Doğrusal Arama) Algoritması
    /// </summary>
    /// <param name="dizi">Arama yapılacak dizi</param>
    /// <param name="aranan">Aranan hedef değer</param>
    /// <returns>Bulunursa indeksi, bulunparaamazsa -1 döner.</returns>
    static int LinearSearch(int[] dizi, int aranan)
    {
        // Dizinin ilk elemanından (0. indeks) son elemanına kadar sırayla geziyoruz
        for (int i = 0; i < dizi.Length; i++)
        {
            // Mevcut eleman aradığımız sayıya eşit mi?
            if (dizi[i] == aranan)
            {
                return i; // Bulunduğu indeks numarasını geri döndür ve aramayı bitir
            }
        }

        return -1; // Döngü bitti ama sayı bulunamadıysa -1 döndür
    }
}
