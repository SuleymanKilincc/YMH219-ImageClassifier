using GoruntuSiniflandirici.Models;
using Microsoft.ML;
using Microsoft.ML.Data;

namespace GoruntuSiniflandirici.Services
{
    /// <summary>
    /// Eğitilmiş modeli diskten yükler ve bir görüntü için tahmin üretir (modelin "tüketilmesi").
    /// ML.NET'in PredictionEngine'i tek bir iş parçacığında kullanılmak üzere tasarlanmıştır; bu servis de
    /// arayüz iş parçacığından çağrılır.
    /// </summary>
    public class GoruntuTahminServisi : IDisposable
    {
        private readonly MLContext _ml = new(seed: 1);
        private PredictionEngine<GoruntuGirdisi, GoruntuTahmini>? _motor;
        private List<string> _etiketler = new();

        public bool ModelYuklu => _motor != null;
        public IReadOnlyList<string> Etiketler => _etiketler;

        public void ModeliYukle(string modelYolu)
        {
            if (!File.Exists(modelYolu))
            {
                throw new SinifHatasi("Model dosyası bulunamadı. Önce \"Modeli Eğit\"e basarak bir model eğitin.");
            }

            try
            {
                ITransformer model = _ml.Model.Load(modelYolu, out _);
                var motor = _ml.Model.CreatePredictionEngine<GoruntuGirdisi, GoruntuTahmini>(model);

                // Score sütununun yuva adları (slot names) kategori adlarını verir: sıra Score dizisiyle aynıdır.
                var adlar = default(VBuffer<ReadOnlyMemory<char>>);
                motor.OutputSchema["Score"].GetSlotNames(ref adlar);

                _motor?.Dispose();
                _motor = motor;
                _etiketler = adlar.DenseValues().Select(a => a.ToString()).ToList();
            }
            catch (Exception ex) when (ex is IOException or InvalidOperationException or ArgumentException
                                          or InvalidDataException or FormatException)
            {
                throw new SinifHatasi("Model dosyası okunamadı (bozuk veya uyumsuz olabilir). Modeli yeniden eğitin.", ex);
            }
        }

        public TahminSonucu Tahmin(string goruntuYolu)
        {
            if (_motor == null)
            {
                throw new SinifHatasi("Model yüklü değil. Önce \"Modeli Eğit\"e basın.");
            }
            if (!File.Exists(goruntuYolu))
            {
                throw new SinifHatasi("Görüntü dosyası bulunamadı.");
            }

            GoruntuTahmini ham;
            try
            {
                ham = _motor.Predict(new GoruntuGirdisi { ImagePath = goruntuYolu });
            }
            catch (Exception ex) when (ex is ArgumentException or InvalidOperationException or OutOfMemoryException
                                          or System.Runtime.InteropServices.ExternalException)
            {
                // GDI+ geçerli bir görüntü olmayan dosyayı bu hatalardan biriyle reddeder.
                throw new SinifHatasi("Seçilen dosya geçerli bir görüntü değil veya okunamadı.", ex);
            }

            var skorlar = ham.Score
                .Select((s, i) => new SinifOlasiligi(i < _etiketler.Count ? _etiketler[i] : $"sınıf {i}", s))
                .OrderByDescending(x => x.Olasilik)
                .ToList();

            return new TahminSonucu(goruntuYolu, ham.PredictedLabel, skorlar[0].Olasilik, skorlar);
        }

        public void Dispose() => _motor?.Dispose();
    }
}
