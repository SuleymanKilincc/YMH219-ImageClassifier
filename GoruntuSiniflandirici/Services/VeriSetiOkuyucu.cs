using GoruntuSiniflandirici.Models;

namespace GoruntuSiniflandirici.Services
{
    /// <summary>
    /// Etiketli veri setini okur. Beklenen yapı: ana klasörün içinde her kategori için bir alt klasör
    /// (klasör adı = etiket) ve içinde o kategorinin görüntüleri: veri/daire/*.png, veri/kare/*.png ...
    /// </summary>
    public static class VeriSetiOkuyucu
    {
        public const int KategoriBasinaEnAz = 5;
        private static readonly string[] Uzantilar = { ".png", ".jpg", ".jpeg", ".bmp" };

        public static List<GoruntuGirdisi> Oku(string veriKlasoru)
        {
            if (string.IsNullOrWhiteSpace(veriKlasoru) || !Directory.Exists(veriKlasoru))
            {
                throw new SinifHatasi("Veri seti klasörü bulunamadı. Bir klasör seçin veya \"Örnek Veri Seti Üret\"e basın.");
            }

            var girdiler = new List<GoruntuGirdisi>();
            int kategoriSayisi = 0;
            try
            {
                foreach (string klasor in Directory.GetDirectories(veriKlasoru))
                {
                    string etiket = Path.GetFileName(klasor);
                    List<string> dosyalar = Directory.GetFiles(klasor)
                        .Where(d => Uzantilar.Contains(Path.GetExtension(d).ToLowerInvariant()))
                        .ToList();

                    if (dosyalar.Count < KategoriBasinaEnAz)
                    {
                        continue;     // çok az görüntüsü olan klasörleri kategori sayma
                    }
                    kategoriSayisi++;
                    girdiler.AddRange(dosyalar.Select(d => new GoruntuGirdisi { ImagePath = d, Label = etiket }));
                }
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                throw new SinifHatasi($"Veri seti klasörü okunamadı: {ex.Message}", ex);
            }

            if (kategoriSayisi < 2)
            {
                throw new SinifHatasi("Veri setinde en az iki kategori gerekir: her kategori için bir alt klasör ve içinde " +
                                      $"en az {KategoriBasinaEnAz} görüntü olmalı (ör. veri\\daire, veri\\kare).");
            }
            return girdiler;
        }
    }
}
