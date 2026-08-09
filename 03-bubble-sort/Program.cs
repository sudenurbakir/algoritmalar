using System;

class Program
{
    static void Main()
    {
        int[] sayilar = { 5, 2, 8, 1 };

        Console.WriteLine("Sıralamadan Önce: " + string.Join(", ", sayilar));

        BubbleSort(sayilar);

        Console.WriteLine("Sıralamadan Sonra: " + string.Join(", ", sayilar));
    }

    /// <summary>
    /// Bubble Sort (Baloncuk Sıralaması) Algoritması
    /// </summary>
    static void BubbleSort(int[] dizi)
    {
        int n = dizi.Length;

        // Dış döngü: Kaç tur atılacağını belirler
        for (int i = 0; i < n - 1; i++)
        {
            // İç döngü: Yan yana olan elemanları karşılaştırır
            for (int j = 0; j < n - i - 1; j++)
            {
                // Soldaki eleman sağdakinden büyükse yer değiştir (Swap)
                if (dizi[j] > dizi[j + 1])
                {
                    int gecici = dizi[j];
                    dizi[j] = dizi[j + 1];
                    dizi[j + 1] = gecici;
                }
            }
        }
    }
}
