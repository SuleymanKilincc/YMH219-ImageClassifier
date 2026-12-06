using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

namespace GoruntuSiniflandirici.Services
{
    /// <summary>
    /// Örnek veri seti üretici: daire, kare ve üçgen çizilmiş küçük görüntüler üretir ve her kategoriyi
    /// ayrı bir klasöre koyar (klasör adı = etiket). Şekillerin boyutu, konumu, eğimi, rengi ve gürültüsü
    /// rastgele değiştirilir; aynı tohum (seed) aynı veri setini üretir.
    /// </summary>
    public static class VeriSetiUreticisi
    {
        public static readonly string[] Kategoriler = { "daire", "kare", "ucgen" };
        public const int Boyut = 64;

        public static void Uret(string hedefKlasor, int kategoriBasinaAdet, int tohum)
        {
            try
            {
                var rastgele = new Random(tohum);
                foreach (string kategori in Kategoriler)
                {
                    string klasor = Path.Combine(hedefKlasor, kategori);
                    Directory.CreateDirectory(klasor);
                    for (int i = 0; i < kategoriBasinaAdet; i++)
                    {
                        using Bitmap resim = SekilCiz(kategori, rastgele);
                        resim.Save(Path.Combine(klasor, $"{kategori}-{i:000}.png"), ImageFormat.Png);
                    }
                }
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                throw new SinifHatasi($"Veri seti üretilemedi: {ex.Message}", ex);
            }
        }

        private static Bitmap SekilCiz(string kategori, Random r)
        {
            var resim = new Bitmap(Boyut, Boyut);
            using Graphics g = Graphics.FromImage(resim);
            g.SmoothingMode = SmoothingMode.AntiAlias;

            // Açık, hafif renk değişen arka plan; koyu şekil: model piksel parlaklıklarından öğrenir.
            int zemin = r.Next(205, 250);
            g.Clear(Color.FromArgb(zemin, Math.Max(0, zemin - r.Next(0, 12)), Math.Max(0, zemin - r.Next(0, 12))));

            Color renk = Color.FromArgb(r.Next(10, 110), r.Next(10, 110), r.Next(10, 110));
            using var firca = new SolidBrush(renk);

            float boyut = r.Next(26, 38);                          // şeklin kenar / çap uzunluğu
            float merkezX = Boyut / 2f + r.Next(-5, 6);
            float merkezY = Boyut / 2f + r.Next(-5, 6);
            float aci = r.Next(-25, 26);                           // hafif eğim

            g.TranslateTransform(merkezX, merkezY);
            g.RotateTransform(aci);

            switch (kategori)
            {
                case "daire":
                    g.FillEllipse(firca, -boyut / 2, -boyut / 2, boyut, boyut);
                    break;
                case "kare":
                    g.FillRectangle(firca, -boyut / 2, -boyut / 2, boyut, boyut);
                    break;
                case "ucgen":
                    g.FillPolygon(firca, new[]
                    {
                        new PointF(0, -boyut / 2),
                        new PointF(boyut / 2, boyut / 2),
                        new PointF(-boyut / 2, boyut / 2)
                    });
                    break;
            }
            g.ResetTransform();

            // Seyrek gürültü noktaları
            for (int i = 0; i < 40; i++)
            {
                int gri = r.Next(80, 230);
                resim.SetPixel(r.Next(Boyut), r.Next(Boyut), Color.FromArgb(gri, gri, gri));
            }
            return resim;
        }
    }
}
