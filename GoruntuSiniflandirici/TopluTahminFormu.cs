using System.Text;
using GoruntuSiniflandirici.Models;
using GoruntuSiniflandirici.Services;

namespace GoruntuSiniflandirici
{
    /// <summary>
    /// Bir klasördeki (ve alt klasörlerindeki) tüm görüntüleri tahmin eder, sonuçları listeler ve .csv olarak kaydedebilir.
    /// Görüntüler, adı modelin bir kategorisiyle aynı olan bir klasörün içindeyse (ör. test\daire\...) o klasör adı
    /// "beklenen" kabul edilir ve doğruluk da hesaplanır.
    /// </summary>
    public partial class TopluTahminFormu : Form
    {
        private static readonly string[] Uzantilar = { ".png", ".jpg", ".jpeg", ".bmp" };

        private readonly GoruntuTahminServisi _tahminci;
        private readonly List<(TahminSonucu? Sonuc, string Dosya, string? Beklenen)> _satirlar = new();

        public TopluTahminFormu(GoruntuTahminServisi tahminci)
        {
            _tahminci = tahminci;
            InitializeComponent();
        }

        private async void btnKlasorTahmin_Click(object sender, EventArgs e)
        {
            using var dialog = new FolderBrowserDialog
            {
                Description = "Tahmin edilecek görüntülerin bulunduğu klasörü seçin.",
                SelectedPath = Directory.Exists(Yollar.TestKlasoru) ? Yollar.TestKlasoru : Yollar.AppKlasoru
            };
            if (dialog.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            List<string> dosyalar;
            try
            {
                dosyalar = Directory.GetFiles(dialog.SelectedPath, "*.*", SearchOption.AllDirectories)
                    .Where(d => Uzantilar.Contains(Path.GetExtension(d).ToLowerInvariant()))
                    .OrderBy(d => d, StringComparer.CurrentCultureIgnoreCase)
                    .ToList();
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                MessageBox.Show($"Klasör okunamadı: {ex.Message}", "Toplu tahmin", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (dosyalar.Count == 0)
            {
                MessageBox.Show("Seçilen klasörde görüntü (.png, .jpg, .jpeg, .bmp) bulunamadı.", "Toplu tahmin",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            await TahminEt(dosyalar, dialog.SelectedPath);
        }

        private async Task TahminEt(List<string> dosyalar, string kok)
        {
            btnKlasorTahmin.Enabled = false;
            btnCsvKaydet.Enabled = false;
            lvSonuc.Items.Clear();
            _satirlar.Clear();
            pbIlerleme.Maximum = dosyalar.Count;
            pbIlerleme.Value = 0;

            for (int i = 0; i < dosyalar.Count; i++)
            {
                string dosya = dosyalar[i];
                string klasorAdi = Path.GetFileName(Path.GetDirectoryName(dosya) ?? "");
                string? beklenen = _tahminci.Etiketler.Contains(klasorAdi) ? klasorAdi : null;

                TahminSonucu? sonuc = null;
                string tahminMetni, guvenMetni;
                try
                {
                    sonuc = _tahminci.Tahmin(dosya);
                    tahminMetni = sonuc.Etiket;
                    guvenMetni = sonuc.GuvenYuzdesi;
                }
                catch (SinifHatasi)
                {
                    tahminMetni = "(okunamadı)";     // bir dosya bozuksa diğerleri yine de tahmin edilir
                    guvenMetni = "-";
                }

                _satirlar.Add((sonuc, dosya, beklenen));
                var satir = new ListViewItem(Path.GetRelativePath(kok, dosya));
                satir.SubItems.Add(beklenen ?? "-");
                satir.SubItems.Add(tahminMetni);
                satir.SubItems.Add(guvenMetni);
                if (sonuc == null) satir.ForeColor = Color.Firebrick;
                else if (beklenen != null && beklenen != sonuc.Etiket) satir.ForeColor = Color.DarkOrange;   // yanlış tahmin
                lvSonuc.Items.Add(satir);

                pbIlerleme.Value = i + 1;
                if (i % 5 == 0)
                {
                    await Task.Yield();      // arayüz donmasın: sıradaki mesajlar işlensin
                }
            }

            OzetiYaz();
            btnKlasorTahmin.Enabled = true;
            btnCsvKaydet.Enabled = _satirlar.Count > 0;
        }

        private void OzetiYaz()
        {
            int hata = _satirlar.Count(s => s.Sonuc == null);
            var dagilim = _satirlar.Where(s => s.Sonuc != null)
                                   .GroupBy(s => s.Sonuc!.Etiket)
                                   .OrderBy(g => g.Key)
                                   .Select(g => $"{g.Key}: {g.Count()}");

            var bilinenler = _satirlar.Where(s => s.Sonuc != null && s.Beklenen != null).ToList();
            string dogruluk = bilinenler.Count > 0
                ? $" · doğruluk %{100.0 * bilinenler.Count(s => s.Sonuc!.Etiket == s.Beklenen) / bilinenler.Count:0.0} " +
                  $"({bilinenler.Count(s => s.Sonuc!.Etiket == s.Beklenen)}/{bilinenler.Count})"
                : "";

            lblOzet.Text = $"{_satirlar.Count} görüntü · {string.Join(", ", dagilim)}{dogruluk}" +
                           (hata > 0 ? $" · {hata} dosya okunamadı" : "");
        }

        private void btnCsvKaydet_Click(object sender, EventArgs e)
        {
            using var dialog = new SaveFileDialog
            {
                Title = "Tahmin sonuçlarını kaydet",
                Filter = "CSV dosyası (*.csv)|*.csv",
                FileName = $"tahminler-{DateTime.Now:yyyyMMdd-HHmmss}.csv"
            };
            if (dialog.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            try
            {
                // Türkçe Excel noktalı virgülle ayrılmış dosyaları doğrudan sütunlara böler; UTF-8 BOM Türkçe karakterleri korur.
                using var yazici = new StreamWriter(dialog.FileName, append: false, new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
                yazici.WriteLine("Dosya;Beklenen;Tahmin;Guven;" + string.Join(";", _tahminci.Etiketler));
                foreach (var (sonuc, dosya, beklenen) in _satirlar)
                {
                    if (sonuc == null)
                    {
                        yazici.WriteLine($"{dosya};{beklenen};okunamadi;;");
                        continue;
                    }
                    var olasiliklar = _tahminci.Etiketler.Select(
                        etiket => sonuc.Skorlar.First(s => s.Etiket == etiket).Olasilik.ToString("0.0000"));
                    yazici.WriteLine($"{dosya};{beklenen};{sonuc.Etiket};{sonuc.Guven:0.0000};{string.Join(";", olasiliklar)}");
                }
                lblOzet.Text += "  ·  Kaydedildi.";
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                MessageBox.Show($"Dosya yazılamadı:\n{ex.Message}", "Kaydet", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
