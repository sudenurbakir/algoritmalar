# Temel Veri Yapıları (Data Structures)

Veri yapıları, verilerin bilgisayar belleğinde nasıl saklanacağını ve organize edileceğini belirler. Yanlış veri yapısı seçimi algoritmaları yavaşlatırken, doğru seçim performansı katlar.

## Veri Yapıları Karşılaştırması

| Veri Yapısı | Boyut Esnekliği | Eleman Erişim Hızı | En Uygun Senaryo |
| :--- | :--- | :--- | :--- |
| **Array (Dizi)** | Sabit | Anında ($O(1)$) | Eleman sayısı baştan belli ve değişmeyen durumlar (Örn: Haftanın 7 günü) |
| **List (Dinamik Liste)** | Esnek (Dinamik) | Sıralı Erişim ($O(n)$) | Sürekli eleman eklenip çıkarılan listeler (Örn: Alışveriş sepeti) |
| **Dictionary (Hash Table)** | Esnek (Dinamik) | Key ile Anında ($O(1)$) | Anahtar-Değer eşleşmeleri (Örn: Müşteri ID -> Müşteri Bilgisi) |

---

## Detaylı Bakış

### 1. Array (Sabit Dizi)
* **Bellek Yapısı:** Bellekte yan yana (ardışık) kutularda saklanır.
* **Erişim:** Indeks numarası biliniyorsa elemana erişim anındadır.
* **Kısıtlama:** Oluşturulduktan sonra kapasitesi değiştirilemez (arttırılamaz veya azaltılamaz).

### 2. List (Dinamik Liste)
* **Esneklik:** Eleman eklendikçe arka planda kapasitesini otomatik olarak büyütür.
* **Kullanım Kolaylığı:** Eleman silmek, yeni eleman eklemek veya araya eleman koymak çok kolaydır.
* **Arka Plan Mantığı:** Arka planda esnek yönetilen bir Array yapısı kullanır.

### 3. Dictionary (Anahtar - Değer Yapısı)
* **Çalışma Şekli:** Veriler `Key` (Anahtar) ve `Value` (Değer) çifti olarak saklanır.
* **Benzersizlik:** Her `Key` eşsizdir (Unique) aynı anahtardan ikincisi olamaz.
* **Hız:** Liste içinde döngü kurup arama yapmadan, direkt `Key` verilerek ilgili veriye anında ulaşılır.

## Hangi Veri Yapısını Seçmeliyim? (Decision Tree)

```mermaid
graph TD
    A[Başla: Veri Saklama İhtiyacı] --> B{Eleman sayısı baştan kesin belli mi?}
    B -- Evet --> C[Array / Sabit Dizi Kullan]
    B -- Hayır --> D{Veriye benzersiz bir Key ile mi erişilecek?}
    D -- Evet --> E[Dictionary / Hash Table Kullan]
    D -- Hayır --> F[List / Dinamik Liste Kullan]
