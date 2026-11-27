# Face Lab

OpenCvSharp ile Haar yüz algılama ve yerel LBPH etiket tanıma gösterimi. İki sentetik sınıf hazır gelir; gönüllü yerel örneklerle genişletilebilir.

**Ders:** YMH 219 - Nesne Tabanlı Programlama  
**Öğrenci:** Efecan Önal  
**Öğrenci numarası:** 250541093

## Teknolojiler

C# · .NET 10 · Windows Forms · Windows x64

NuGet: OpenCvSharp4.Windows 4.13.0.20261107.

## Kurulum ve çalıştırma

Windows 10/11 x64 ve .NET 10 SDK gerekir. Visual Studio kullanacaksan .NET 10 destekleyen bir sürümde **.NET masaüstü geliştirme** iş yükü kurulu olmalı.

```powershell
git clone https://github.com/efecan10/YMH219-FaceRecognition.git
cd YMH219-FaceRecognition
dotnet restore
dotnet build -c Release
dotnet run --project src/FaceRecognition/FaceRecognition.csproj -c Release
```

Visual Studio'da `YMH219-FaceRecognition.sln` dosyasını aç; `FaceRecognition` projesini başlangıç projesi seç ve F5 ile çalıştır. NuGet sürümleri `packages.lock.json` içinde sabitlenmiştir. `bin/`, `obj/` ve `.vs/` depoya dahil edilmez.

## Temel özellikler

- Kamera başlat/durdur ve görüntü dosyası seçimi
- Yüzlerin dikdörtgenle işaretlenmesi
- LBPH ile etiket tahmini ve uzaklık skoru
- Eşik üstündeki yüzler için Bilinmeyen sonucu
- Sentetik-A ve Sentetik-B adlı iki hazır yerel demo sınıfı
- İzin onaylı yerel örnek ekleme ve yeniden eğitim
- Kamera, model, bozuk dosya ve örnek etiketi hata kontrolleri
- Bir görüntüde birden fazla yüzü işaretleme

## Kullanım

1. Başlangıçta iki sentetik örnekle model eğitilir ve Demo A gösterilir. Demo B ile ikinci etiketi dene.
2. Görüntü seç ile JPG/PNG/BMP aç; yüz bölgesi ve tahmin sağda görünür.
3. Kamera numarasını seç (genellikle 0); Kamera başlat ve Durdur düğmelerini kullan.
4. Kendi yüzün veya gönüllü izinli bir kişinin tek yüz içeren görüntüsünü aç.
5. Etiket yaz, izin kutusunu işaretle ve Örnek ekle düğmesine bas. Her etiket için farklı ışık/açılarda birkaç örnek ekle.
6. Modeli eğit düğmesi iki demo klasörünü ve yerel örnek klasörünü yeniden okur. Ayrı görüntülerle dene.

## Nesne tabanlı tasarım

| Sınıf | Sorumluluk |
|---|---|
| `FaceService` | Haar algılama, 160×160 gri/eşitlenmiş yüz hazırlığı, LBPH eğitim/tahmin ve örnek saklama. |
| `FaceResult` | Yüz dikdörtgeni, etiket ve uzaklık sonucu. |
| `MainForm` | Kamera yaşam döngüsü, PictureBox, eğitim ve durum göstergesi. |
| `StudioForm / Ui` | Ortak görünüm, durum bildirimi ve arayüz yardımcıları. |
| `SelfTests` | Donanıma bağlı olmayan temel davranışların doğrulanması. |

## Ekran görüntüleri

Gerçek Windows Forms arayüzünden uygulamanın ekran görüntüsü modu ile alınmıştır.

![Ana ekran](docs/screen-1.png)

![İkinci durum](docs/screen-2.png)

## Doğrulama

```powershell
powershell -ExecutionPolicy Bypass -File scripts/verify.ps1
```

Betik Release derlemesini ve `--self-test` kontrollerini çalıştırır. Sonuç `test-results.txt` dosyasına yazılır; başarısızlıkta sıfırdan farklı çıkış kodu döner. Doğrulama kapsamı ve ortamı [test raporunda](docs/TEST-REPORT.md) açıklanmıştır.

### Elle kontrol listesi

- [ ] Demo A ve Demo B için farklı doğru etiketleri gör.
- [ ] Yüz içermeyen görüntüde 0 yüz sonucunu kontrol et.
- [ ] Kamera başlat/durdur ve görüntü seç işlevlerini dene.
- [ ] İzin kutusu kapalıyken örnek ekleme işleminin engellendiğini gör.
- [ ] Geçerli bir etiketle tek yüz örneği ekle; modelin örnek sayısı artmalı.
- [ ] Eksik model/kamera için hata mesajını kontrol et.

## Bilinen sınırlamalar / geliştirme notları

LBPH uzaklığı olasılık veya yüzde güven değildir; daha düşük değer daha yakın eşleşmedir. Varsayılan eşik 70, arayüzden değiştirilebilir. Hazır portreler yapay üretilmiş kurgusal yüzlerdir. Aynı örneğin geri tanınması gerçek kişilere genellenebilir doğruluk kanıtı değildir. Föyün gönüllü/kendi yüzünle gösterimi için yerel veri ekleme ekranından gerçek izinli örnekler ekleyebilirsin. Bu örnekler %LOCALAPPDATA%/YMH219/FaceRecognition/samples altında tutulur, depoya gönderilmez. İzinsiz takip/gizli görüntü toplama için kullanılmaz. Eğitimde sıfır veya birden fazla yüz içeren dosyalar atlanır. Kamera erişimi ve ışık koşulları donanıma bağlıdır.

Kaynak kodda yorum satırı kullanılmamıştır. İşleyiş açıklamaları bu README ve [kod anlatım notlarında](docs/CODE-WALKTHROUGH.md) yer alır.

## Geliştirme geçmişi

Commitler çözüm iskeleti, temel işlevler, düzeltmeler ve teslim belgeleri aşamalarında oluşturulmuştur. Commit zamanları gerçek geliştirme zamanlarıdır.
