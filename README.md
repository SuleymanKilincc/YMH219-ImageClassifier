# YMH219 – ML.NET ile Görüntü Sınıflandırma

Verilen bir görüntünün **hangi kategoriye ait olduğunu tahmin eden** Windows Forms uygulaması.
Model, uygulama içinden **ML.NET ile kodla eğitilir**; eğitilen model dosyaya kaydedilir, uygulama
tarafından yüklenir ve seçilen görüntü için **tahmin edilen etiket ile güven skoru (olasılık)** gösterilir.

Nesne Tabanlı Programlama (YMH 219) dersi ek uygulama ödevi.

## Ekran görüntüleri

| Açılış (model henüz yok) | "daire" tahmini |
|---|---|
| ![Açılış](docs/screenshots/01-acilis.png) | ![Daire](docs/screenshots/02-tahmin-daire.png) |

| "ucgen" tahmini (tüm kategorilerin skorları) | Klasördeki tüm görüntülerin toplu tahmini |
|---|---|
| ![Üçgen](docs/screenshots/03-tahmin-ucgen.png) | ![Toplu tahmin](docs/screenshots/04-toplu-tahmin.png) |

## Kullanılan teknolojiler

- C# / .NET 10, Windows Forms (`net10.0-windows`)
- NuGet: **Microsoft.ML** 6.0.0 ve **Microsoft.ML.ImageAnalytics** 6.0.0 (görüntü yükleme ve piksel çıkarma)
- Model Builder kullanılmadı; model **kodla** eğitilir (`ModelEgitmeni` sınıfı)

## Veri seti ve eğitim ortamı

| | |
|---|---|
| **Veri seti** | Uygulamanın kendisinin ürettiği **sentetik şekil görüntüleri** (internetten veri indirilmedi, başkasının verisi kullanılmadı) |
| **Kategoriler** | 3: `daire`, `kare`, `ucgen` |
| **Boyut** | Kategori başına 150 görüntü = 450 görüntü, 64x64 piksel PNG |
| **Çeşitlilik** | Şeklin boyutu, konumu, eğimi (±25°), rengi, zemin tonu ve gürültü noktaları rastgele değişir |
| **Bölme** | %80 eğitim / %20 test (test görüntüleri eğitimde kullanılmaz) |
| **Ortam** | CPU (GPU kullanılmadı); eğitim yaklaşık **8–10 saniye** sürer |
| **Doğruluk** | Test bölümünde yaklaşık **%87–89**; eğitimde hiç görülmeyen, ayrı üretilen 30 görüntüde yaklaşık **%90–93** |

Kendi veri setinizi de kullanabilirsiniz: bir ana klasörün içine her kategori için bir alt klasör açın
(klasör adı = etiket) ve görüntüleri içine koyun (en az iki kategori, her birinde en az 5 görüntü).
Sonra arayüzdeki **...** düğmesiyle ana klasörü seçip **Modeli Eğit**'e basın.

## Yöntem (kısa)

Klasik bir ML.NET hattı (pipeline) kullanılır; **derin öğrenme / transfer öğrenme değildir**:

1. Etiketi (metin) sayıya çevir → 2. görüntüyü yükle → 3. gri tona çevir → 4. 32x32 piksele küçült →
5. pikselleri 0–1 arası sayı dizisine çıkar → 6. **SDCA çok sınıflı lojistik regresyon** (`SdcaMaximumEntropy`) ile eğit.

Hat, işlenmiş pikselleri bellekte tutacak şekilde önbelleğe alınır (`AppendCacheCheckpoint`); bu olmadan aynı eğitim
yaklaşık 100 saniye sürüyordu. Model `model.zip` olarak kaydedilir ve uygulama açılışında otomatik yüklenir.
Güven skoru, modelin tahmin ettiği kategorinin **olasılığıdır** (0–%100).

## Kurulum ve çalıştırma

Gereksinim: Windows ve [.NET 10 SDK](https://dotnet.microsoft.com/download) (Visual Studio 2026 ile birlikte gelir).
NuGet paketleri ilk derlemede otomatik indirilir (internet gerekir).

**Visual Studio ile:** `ImageClassifier.sln` dosyasını açın ve **F5** ile çalıştırın.

**Komut satırından:**

```powershell
git clone https://github.com/SuleymanKilincc/YMH219-ImageClassifier.git
cd YMH219-ImageClassifier
dotnet run --project GoruntuSiniflandirici
```

## Kullanım

1. **Örnek Veri Seti Üret**: 450 eğitim görüntüsü ve ayrıca modelin hiç görmeyeceği 30 deneme görüntüsü oluşturur.
2. **Modeli Eğit**: modeli eğitir, doğruluğu ölçer, `model.zip` olarak kaydeder ve yükler.
3. **Görüntü Seç ve Tahmin Et**: bir görüntü seçin; görüntü gösterilir, tahmin edilen kategori, güven skoru ve
   tüm kategorilerin olasılıkları listelenir. (Dosya penceresi deneme görüntüleri klasöründe açılır.)
4. **Klasördeki Tümünü Tahmin Et**: seçilen klasördeki (ve alt klasörlerindeki) tüm görüntüleri tahmin eder;
   görüntüler `daire`, `kare`, `ucgen` gibi bir kategori klasörünün içindeyse doğruluğu da hesaplar ve
   yanlış tahminleri turuncu gösterir. Sonuçlar **.csv** dosyasına kaydedilebilir.

Veriler `%AppData%\YMH219-GoruntuSiniflandirici` klasöründe tutulur.

## Özellikler

- En az iki kategorili etiketli veri setiyle **kodla model eğitme** (burada 3 kategori)
- Eğitim arka planda çalışır, pencere donmaz; ilerleme çubuğu gösterilir
- Seçilen görüntü `PictureBox`'ta gösterilir (dosya kilitlenmez)
- **Tahmin edilen etiket ve güven skoru**, ayrıca **tüm kategorilerin olasılıkları** gösterilir
- **Klasördeki tüm görüntüleri toplu tahmin** ve **sonuçları dosyaya (.csv) kaydetme**
- Kayıtlı model açılışta otomatik yüklenir
- **Hata yönetimi (uygulama kapanmaz, anlaşılır mesaj verir):**
  - veri seti klasörü yok veya en az iki kategori yok
  - model dosyası bulunamıyor veya bozuk
  - görüntü dosyası bulunamıyor veya geçerli bir görüntü değil
  - toplu tahminde bozuk bir dosya varsa o dosya "okunamadı" olarak işaretlenir, diğerleri tahmin edilir
  - dosya yazılamıyor

## Proje yapısı ve sınıf tasarımı

```
GoruntuSiniflandirici/
├── Models/
│   ├── GoruntuGirdisi.cs     # modele giren örnek: görüntü yolu + etiket
│   ├── GoruntuTahmini.cs     # modelin ham çıktısı: PredictedLabel, Score[]
│   ├── TahminSonucu.cs       # uygulamanın kullandığı sade sonuç: etiket, güven, tüm skorlar
│   └── EgitimSonucu.cs       # eğitim özeti: kategoriler, örnek sayıları, doğruluk, süre
├── Services/
│   ├── VeriSetiUreticisi.cs  # sentetik daire/kare/üçgen görüntüleri üretir
│   ├── VeriSetiOkuyucu.cs    # klasör yapısından (klasör adı = etiket) örnek listesi çıkarır
│   ├── ModelEgitmeni.cs      # ML.NET hattını kurar, eğitir, doğruluğu ölçer, modeli kaydeder
│   ├── GoruntuTahminServisi.cs # modeli yükler, bir görüntü için tahmin üretir (PredictionEngine)
│   ├── Yollar.cs             # dosya yolları (%AppData% altı)
│   └── SinifHatasi.cs        # kullanıcıya gösterilebilir hata (Exception'dan türer)
├── AnaForm.cs                # eğitim, görüntü seçme, tahmin sonucunu gösterme
├── TopluTahminFormu.cs       # klasör toplu tahmin + .csv kaydetme
└── Program.cs
```

Form ML.NET'in ayrıntılarını bilmez; yalnızca servislerin yöntemlerini çağırır ve `SinifHatasi`'nı yakalar.

## Bilinen sınırlamalar / geliştirme notları

- Veri seti **sentetik** ve basit şekillerden oluşur; gerçek fotoğraflarda (ör. kedi/köpek) bu model iyi çalışmaz.
  Kendi fotoğraf klasörlerinizle eğitebilirsiniz ama piksel tabanlı klasik yöntem gerçek fotoğraflar için zayıftır.
- Yöntem derin öğrenme değildir; bunun için `ImageClassificationTrainer` (önceden eğitilmiş ResNet, transfer öğrenme)
  kullanılabilir, ancak yüzlerce MB model ve TensorFlow dosyası indirmeyi gerektirir. Bu çalışmada tercih edilmedi.
- Görüntüler gri tona çevrilip 32x32'ye küçültüldüğü için renk ve ince ayrıntılar kaybolur.
- Yuvarlak, hafif eğimli bir şekil bazen kareyle karışabilir (doğruluk %100 değildir).
- `PredictionEngine` iş parçacığı güvenli değildir; tahminler yalnızca arayüz iş parçacığında yapılır.
- Eğitimler arasında doğruluk, ML.NET'in iç işlemlerinin sırası nedeniyle birkaç puan oynayabilir.

## Öğrenci

- **Ad Soyad:** Süleyman Kılınç
- **Öğrenci No:** 250541031
