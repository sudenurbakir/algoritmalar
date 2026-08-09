# Binary Search (İkili Arama)

Binary Search, sıralı bir veri kümesini her adımda ikiye bölerek arama yapan yüksek performanslı bir algoritmadır.

## Ön Koşul
Veri setinin **küçükten büyüğe (veya tersi) sıralı** olması şarttır.

## Akış Şeması (Flowchart)

```mermaid
graph TD
    A[Başla: Sıralı Liste ve Aranan Değer] --> B[Sol = 0, Sağ = Son Indeks]
    B --> C{Sol <= Sağ?}
    C -- Evet --> D[Orta = Sol + Sağ / 2]
    D --> E{Orta Eleman == Aranan Değer?}
    E -- Evet --> F[Bulundu! Indeks: Orta]
    E -- Hayır --> G{Orta Eleman > Aranan Değer?}
    G -- Evet --> H[Sağ = Orta - 1]
    G -- Hayır --> I[Sol = Orta + 1]
    H --> C
    I --> C
    C -- Hayır --> J[Eleman Bulunamadı]
    F --> K[Bitiş]
    J --> K[Bitiş]
