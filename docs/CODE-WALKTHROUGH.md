# Kod anlatım notları

## Başlangıç akışı

`Program.Main` Windows Forms altyapısını başlatır. Normal kullanımda `MainForm` gösterilir. `--self-test` işlev kontrollerini; `--screenshots docs` arayüzün iki durumunu üretir. Ekran görüntüsü modu üretim uygulamasının kendi kontrollerini çizer.

## Sorumluluklar

| Sınıf | Görev |
|---|---|
| `FaceService` | Haar algılama, 160×160 gri/eşitlenmiş yüz hazırlığı, LBPH eğitim/tahmin ve örnek saklama. |
| `FaceResult` | Yüz dikdörtgeni, etiket ve uzaklık sonucu. |
| `MainForm` | Kamera yaşam döngüsü, PictureBox, eğitim ve durum göstergesi. |

## Açıklayabilmen gereken noktalar

- Formdaki olayların iş mantığına nasıl aktarıldığını göster.
- Durum alanlarını ve bu alanların hangi metotlarda değiştiğini açıkla.
- Hata yakalama ile kullanıcıya durum mesajı verme arasındaki ilişkiyi göster.
- `IDisposable` kaynakların neden kapatıldığını açıkla.
- `SelfTests.Run` içindeki bir kontrolü çalıştır ve hangi bozulmayı yakaladığını anlat.
- Küçük bir özellik değişikliği yapıp derlemeyi ve ilgili testi yeniden çalıştır.

## Gereksinim eşleştirmesi

- Kamera başlat/durdur ve görüntü dosyası seçimi
- Yüzlerin dikdörtgenle işaretlenmesi
- LBPH ile etiket tahmini ve uzaklık skoru
- Eşik üstündeki yüzler için Bilinmeyen sonucu
- Sentetik-A ve Sentetik-B adlı iki hazır yerel demo sınıfı
- İzin onaylı yerel örnek ekleme ve yeniden eğitim
- Kamera, model, bozuk dosya ve örnek etiketi hata kontrolleri
- Bir görüntüde birden fazla yüzü işaretleme

Uygulamayı anlatmadan önce README'deki elle kontrol listesini kendi bilgisayarında uygula.
