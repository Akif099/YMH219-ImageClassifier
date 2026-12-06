# YMH219-ImageClassifier — ML.NET ile Görüntü Sınıflandırma

Nesne Tabanlı Programlama (YMH 219) ek uygulama ödevi.

Seçilen bir görüntünün **hangi geometrik şekle ait olduğunu** (Daire, Kare, Üçgen, Yıldız) tahmin eden bir Windows Forms uygulaması. Model, ML.NET ile **kodla** eğitilir. Eğitilen model (`ShapeModel.zip`) uygulamaya eklenir ve tahminler bu modelden alınır. Uygulama tahmin edilen kategoriyi, güven skorunu ve tüm sınıfların olasılıklarını gösterir.

**Öğrenci:** Ahmet Akif Yılmaz — 250542011

---

## Ekran görüntüleri

| Tek görüntü tahmini | Klasörü toplu tahmin etme |
|---|---|
| ![Tek görüntü tahmini](docs/screenshots/01_tek_tahmin.png) | ![Toplu tahmin](docs/screenshots/02_toplu_tahmin.png) |

Toplu tahminde `samples/bozuk_dosya.png` gerçek bir görüntü değildir. Uygulama bu dosyayı atlar ve geçmiş tablosunda hata olarak gösterir.

---

## Kullanılan teknolojiler / NuGet paketleri

| Teknoloji | Sürüm | Kullanım |
|---|---|---|
| .NET / C# | 10.0 | Tüm projeler |
| Windows Forms | .NET 10 | Arayüz (`ImageClassifier.App`) |
| `Microsoft.ML` | 6.0.0 | Eğitim, değerlendirme, model kaydetme/yükleme, `PredictionEngine` |
| `Microsoft.ML.ImageAnalytics` | 6.0.0 | `LoadImages`, `ResizeImages`, `ConvertToGrayscale`, `ExtractPixels` |
| `System.Drawing.Common` | 10.0.0 | Eğitim veri setini çizerek üretmek (`ImageClassifier.Training`) |
| Visual Studio | 2026 | Geliştirme ortamı |

## Proje yapısı

```
YMH219-ImageClassifier.slnx
├── src/
│   ├── ImageClassifier.Core/          # Sınıf kütüphanesi: ML.NET'e dair her şey
│   │   ├── ModelInput.cs              #   Modele giren satır (ImagePath, Label)
│   │   ├── ModelOutput.cs             #   Modelin ham çıktısı (PredictedLabel, Score[])
│   │   ├── PredictionResult.cs        #   Arayüzün kullandığı yorumlanmış sonuç + ClassScore
│   │   ├── ImageClassifierService.cs  #   Modeli yükler, tek/toplu tahmin yapar, dosyayı doğrular
│   │   ├── ModelTrainer.cs            #   Eğitim hattı (pipeline), train/test ayrımı, metrikler
│   │   ├── CsvResultWriter.cs         #   Sonuçları CSV'ye yazar
│   │   ├── ImageSettings.cs           #   Ortak sabitler (32x32, desteklenen uzantılar)
│   │   └── Exceptions.cs              #   ModelLoadException, InvalidImageException
│   ├── ImageClassifier.Training/      # Konsol: veri setini üretir, modeli eğitir ve kaydeder
│   │   ├── ShapeImageGenerator.cs
│   │   └── Program.cs
│   └── ImageClassifier.App/           # WinForms arayüzü
│       ├── MainForm.cs / MainForm.Designer.cs
│       └── Model/ShapeModel.zip       # Eğitilmiş model (çıktı klasörüne kopyalanır)
├── samples/                           # Eğitimde kullanılmamış deneme görüntüleri (+ 1 bozuk dosya)
└── docs/                              # Ekran görüntüleri ve eğitim raporu
```

**Tasarım notu:** Arayüz ML.NET'i doğrudan kullanmaz, yalnızca `ImageClassifierService` sınıfıyla konuşur. Böylece model veya kütüphane değişse bile form kodu değişmez. Hatalar özel istisna sınıflarıyla (`ModelLoadException`, `InvalidImageException`) ayrılır ve arayüzde anlaşılır mesajlara dönüştürülür.

---

## Veri seti ve eğitim

- **Veri seti:** Kodla üretilen etiketli şekil görüntüleri (`ShapeImageGenerator`). Her görüntü 64x64 PNG'dir. Şekiller rastgele renk, boyut (30–54 px), merkez kayması (±5 px) ve dönme açısıyla (±20°) çizilir. Açık renkli arka plana piksel gürültüsü eklenir.
- **Kategori sayısı:** 4 (Daire, Kare, Üçgen, Yıldız). Her kategoride 500 görüntü var, toplam 2000.
- **Ayrım:** %80 eğitim / %20 test (`TrainTestSplit`).
- **Eğitim hattı:**
  `MapValueToKey → LoadImages → ResizeImages(32x32) → ConvertToGrayscale → ExtractPixels → NormalizeGlobalContrast → LbfgsMaximumEntropy → MapKeyToValue`
  Her görüntünün kendi içinde kontrast-normalize edilmesi, renk ve parlaklık farklarını etkisiz bırakıp şeklin öne çıkmasını sağlar. Bu adım olmadan ham RGB piksellerle doğruluk %47'de kalmıştı.
- **Eğitim ortamı:** CPU (GPU gerekmez). Windows 11, eğitim süresi yaklaşık 2–3 saniye.
- **Sonuç (test kümesi, 415 görüntü):** Micro doğruluk **%95,18**, Macro doğruluk %95,23, Log-loss 0,173. Karışıklık matrisinin tamamı [docs/egitim_sonucu.txt](docs/egitim_sonucu.txt) dosyasındadır.

Veri seti (`data/`) depoya eklenmez. Aynı seed ile her seferinde birebir aynısı yeniden üretilir.

---

## Kurulum ve çalıştırma

**Gereksinimler:** Windows 10/11, [.NET 10 SDK](https://dotnet.microsoft.com/download), Visual Studio 2026 (".NET masaüstü geliştirme" iş yüküyle).

### Visual Studio ile
1. Depoyu klonlayın:
   ```
   git clone https://github.com/Akif099/YMH219-ImageClassifier.git
   ```
2. `YMH219-ImageClassifier.slnx` dosyasını açın. NuGet paketleri otomatik olarak geri yüklenir.
3. `ImageClassifier.App` projesini başlangıç projesi yapın ve **F5** ile çalıştırın.
   Eğitilmiş model depoda bulunduğu için yeniden eğitmeniz gerekmez.

### Komut satırı ile
```
dotnet run --project src/ImageClassifier.App
```

### Modeli yeniden eğitmek (isteğe bağlı)
```
dotnet run --project src/ImageClassifier.Training
```
Bu komut `data/shapes` klasörünü yoksa üretir, modeli eğitir, metrikleri yazdırır ve `src/ImageClassifier.App/Model/ShapeModel.zip` dosyasının üzerine yazar.
- `-- --regenerate` veri setini silip yeniden üretir.
- `-- --data <klasör>` kendi veri setinizle eğitir. Klasör yapısı `<klasör>/<KategoriAdı>/*.png` şeklinde olmalıdır.

---

## Uygulamanın temel özellikleri

- **Görüntü seçme:** `Görüntü Seç…` düğmesi, Ctrl+O kısayolu, PictureBox'a tıklama veya dosyayı pencereye sürükleyip bırakma.
- **Görüntüyü gösterme:** Seçilen görüntü PictureBox'ta orantılı (Zoom) gösterilir. Dosya belleğe kopyalandığı için kilitli kalmaz.
- **Tahmin ve güven skoru:** Tahmin edilen kategori büyük yazıyla, güven yüzdesi renkli olarak (yeşil/turuncu/kırmızı) ve kısa bir yorumla gösterilir.
- **Tüm sınıfların olasılıkları:** Her kategori için yüzde ve yatay çubuk gösterilir *(isteğe bağlı geliştirme)*.
- **Toplu tahmin:** Bir klasördeki tüm görüntüler arka planda (`Task.Run`) tahmin edilir. Bu sırada ilerleme çubuğu güncellenir ve arayüz donmaz. Klasör sürükle-bırak ile de verilebilir *(isteğe bağlı geliştirme)*.
- **Geçmiş tablosu:** Yapılan bütün tahminler listelenir. Bir satıra tıklayınca o görüntü ve skorları üst panelde açılır.
- **CSV'ye kaydetme:** Geçmiş; dosya adı, tahmin, güven ve her sınıfın olasılığıyla birlikte CSV'ye yazılır. Dosya UTF-8 (BOM'lu) ve `;` ayırıcılı olduğu için Excel'de düzgün açılır *(isteğe bağlı geliştirme)*.
- **Model seçme:** `Model Seç…` ile farklı bir ML.NET `.zip` modeli yüklenebilir. Kategoriler modelden otomatik okunur.
- **4 kategori** *(isteğe bağlı geliştirme: "üç veya daha fazla kategori")*.

### Hata yönetimi
| Durum | Davranış |
|---|---|
| Model dosyası yok | Açıklayıcı mesaj gösterilir, tahmin düğmeleri pasif kalır, `Model Seç…` ile çözülebilir |
| Model dosyası bozuk/uyumsuz | `ModelLoadException` fırlatılır, önceki model (varsa) kullanılmaya devam edilir |
| Dosya bulunamadı / desteklenmeyen uzantı | Uyarı gösterilir, geçmişe hata satırı eklenir |
| Uzantısı `.png` ama içi görüntü değil (`samples/bozuk_dosya.png`) | ML.NET ile çözülmeye çalışılır, başarısız olursa uyarı gösterilir |
| Toplu tahminde bozuk dosya | İşlem durmaz, dosya tabloda kırmızı satır olarak işaretlenir |
| Klasörde görüntü yok | Uyarı gösterilir |
| CSV dosyası başka programda açık | "Kaydedilemedi" mesajı gösterilir |

---

## Bilinen sınırlamalar / geliştirme notları

- Model ham piksellerle çalışan doğrusal bir sınıflandırıcıdır (çok sınıflı lojistik regresyon). Sentetik şekillerde %95 doğruluk verir, ancak gerçek fotoğraflarda (karmaşık arka plan, perspektif, birden fazla nesne) başarılı olması beklenmez. Bunun için ML.NET'in `ImageClassificationTrainer`'ı (ResNet ile transfer learning) veya Model Builder kullanılabilir. Bu yol TensorFlow çalışma zamanı ve daha uzun bir eğitim gerektirdiği için ödevin "küçük model" kapsamında tercih edilmedi.
- Test kümesinde en sık yapılan hatalar Yıldız → Daire/Kare (küçük ve dönmüş yıldızlar) ile Kare → Daire'dir. Deneme klasöründe de bir yıldız görüntüsü Üçgen olarak tahmin edildi (bkz. toplu tahmin ekran görüntüsündeki özet).
- Model açık arka plan üzerindeki koyu şekillerle eğitildi. Koyu arka planda açık renkli şekillerde başarı düşer.
- Bir görüntüde tek bir şekil olduğu varsayılır.
- Veri seti üretimi `System.Drawing` kullandığı için eğitim projesi yalnızca Windows'ta çalışır. Core kütüphanesi platformdan bağımsızdır.
- Geliştirme fikirleri: veri artırma (augmentation), CNN tabanlı transfer learning, kamera görüntüsünden tahmin, karışıklık matrisini arayüzde gösterme.
