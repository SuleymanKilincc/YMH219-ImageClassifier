using System.Diagnostics;
using GoruntuSiniflandirici.Models;
using Microsoft.ML;

namespace GoruntuSiniflandirici.Services
{
    /// <summary>
    /// ML.NET ile görüntü sınıflandırma modelini eğitir. Hat (pipeline) şu adımlardan oluşur:
    ///  etiketi sayıya çevir → görüntüyü yükle → gri tona çevir → 32x32'ye küçült → pikselleri sayı dizisine çıkar
    ///  → SDCA (çok sınıflı lojistik regresyon) ile eğit.
    /// Veri %80 eğitim / %20 test olarak bölünür; doğruluk, modelin hiç görmediği test görüntüleriyle ölçülür.
    /// </summary>
    public class ModelEgitmeni
    {
        public const int OzellikBoyutu = 32;     // görüntüler 32x32 piksele küçültülür

        public EgitimSonucu Egit(string veriKlasoru, string modelYolu)
        {
            List<GoruntuGirdisi> girdiler = VeriSetiOkuyucu.Oku(veriKlasoru);
            var saat = Stopwatch.StartNew();

            try
            {
                var ml = new MLContext(seed: 1);
                IDataView veri = ml.Data.LoadFromEnumerable(girdiler);
                DataOperationsCatalog.TrainTestData bolunmus = ml.Data.TrainTestSplit(veri, testFraction: 0.2, seed: 1);

                var hat = ml.Transforms.Conversion.MapValueToKey("Label", nameof(GoruntuGirdisi.Label))
                    .Append(ml.Transforms.LoadImages("Goruntu", "", nameof(GoruntuGirdisi.ImagePath)))
                    .Append(ml.Transforms.ConvertToGrayscale("Goruntu"))
                    .Append(ml.Transforms.ResizeImages("Goruntu", OzellikBoyutu, OzellikBoyutu))
                    .Append(ml.Transforms.ExtractPixels("Features", "Goruntu", scaleImage: 1f / 255f))
                    .AppendCacheCheckpoint(ml)      // işlenmiş pikselleri belleğe al: eğitim turlarında görüntüler diskten tekrar okunmaz
                    .Append(ml.MulticlassClassification.Trainers.SdcaMaximumEntropy("Label", "Features"))
                    .Append(ml.Transforms.Conversion.MapKeyToValue("PredictedLabel"));

                ITransformer model = hat.Fit(bolunmus.TrainSet);

                IDataView tahminler = model.Transform(bolunmus.TestSet);
                var olcum = ml.MulticlassClassification.Evaluate(tahminler, labelColumnName: "Label");

                string? klasor = Path.GetDirectoryName(modelYolu);
                if (!string.IsNullOrEmpty(klasor))
                {
                    Directory.CreateDirectory(klasor);
                }
                ml.Model.Save(model, veri.Schema, modelYolu);

                saat.Stop();
                int testSayisi = (int)ml.Data.CreateEnumerable<GoruntuGirdisi>(bolunmus.TestSet, reuseRowObject: false).Count();
                List<string> kategoriler = girdiler.Select(g => g.Label).Distinct().OrderBy(k => k).ToList();
                return new EgitimSonucu(kategoriler, girdiler.Count - testSayisi, testSayisi, olcum.MicroAccuracy, saat.Elapsed);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                throw new SinifHatasi($"Model dosyası kaydedilemedi: {ex.Message}", ex);
            }
            catch (Exception ex) when (ex is ArgumentException or InvalidOperationException or OutOfMemoryException)
            {
                // Bozuk bir görüntü dosyası gibi, eğitim sırasında ML.NET / GDI+ kaynaklı hatalar.
                throw new SinifHatasi($"Model eğitilemedi. Veri setindeki bir görüntü okunamıyor olabilir.\n({ex.Message})", ex);
            }
        }
    }
}
