using System;

class Program
{
    static void Main()
    {
        // Binary Search için dizinin MUTLAKA sıralı olması gerekir
        int[] siraliSayilar = { 10, 20, 30, 40, 50, 60, 70 };
        int arananSayi = 20;

        int bulunanIndeks = BinarySearch(siraliSayilar, arananSayi);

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
    /// Binary Search (İkili Arama) Algoritması
    /// </summary>
    static int BinarySearch(int[] dizi, int aranan)
    {
        int sol = 0;
        int sag = dizi.Length - 1;

        while (sol <= sag)
        {
            // Ortadaki elemanın indeksini buluyoruz
            int orta = sol + (sag - sol) / 2;

            // Aradığımız sayı tam ortadaysa indeksi dön
            if (dizi[orta] == aranan)
            {
                return orta;
            }

            // Aradığımız sayı ortadaki değerden küçükse sağ sınırı sola çek
            if (dizi[orta] > aranan)
            {
                sag = orta - 1;
            }
            // Aradığımız sayı ortadaki değerden büyükse sol sınırı sağa çek
            else
            {
                sol = orta + 1;
            }
        }

        return -1; // Bulunamadı
    }
}
