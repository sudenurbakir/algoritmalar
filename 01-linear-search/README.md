# Linear Search (Doğrusal Arama)

Linear Search, veri kümesi sıralı olsun ya da olmasın çalışan en basit arama algoritmasıdır.

## Akış Şeması (Flowchart)

```mermaid
graph TD
    A[Başla: Aranan Değer ve Liste] --> B[İlk Elemana Git: i = 0]
    B --> C{i < Liste Uzunluğu?}
    C -- Evet --> D{Mevcut Eleman == Aranan Değer?}
    D -- Evet --> E[Bulundu! Indeks: i]
    D -- Hayır --> F[i değerini 1 arttır]
    F --> C
    C -- Hayır --> G[Eleman Bulunamadı]
    E --> H[Bitiş]
    G --> H[Bitiş]
