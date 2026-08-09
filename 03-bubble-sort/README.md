# Bubble Sort (Baloncuk Sıralaması)

Bubble Sort, komşu elemanları karşılaştırıp yer değiştirerek çalışan temel bir sıralama algoritmasıdır.

## Akış Şeması (Flowchart)

```mermaid
graph TD
    A[Başla: Düzensiz Dizi] --> B[Dizi Başından Başla: i = 0]
    B --> C{i < Dizi Uzunluğu - 1?}
    C -- Evet --> D{Soldaki Eleman > Sağdaki Eleman?}
    D -- Evet --> E[Elemanların Yerini Değiştir]
    D -- Hayır --> F[i = i + 1]
    E --> F
    F --> C
    C -- Hayır --> G{Bu turda hiç yer değişti mi?}
    G -- Evet --> B
    G -- Hayır --> H[Sıralama Tamamlandı]
    H --> I[Bitiş]
