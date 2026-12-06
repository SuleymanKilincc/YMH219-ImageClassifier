namespace GoruntuSiniflandirici.Models
{
    /// <summary>Bir kategorinin tahmin olasılığı (0 ile 1 arası).</summary>
    public record SinifOlasiligi(string Etiket, float Olasilik)
    {
        public string Yuzde => $"%{Olasilik * 100:0.0}";
    }

    /// <summary>Uygulamanın kullandığı sade tahmin sonucu: en olası etiket, güveni ve tüm kategorilerin skorları.</summary>
    public class TahminSonucu
    {
        public string GoruntuYolu { get; }
        public string Etiket { get; }

        /// <summary>Tahmin edilen kategorinin olasılığı (0-1).</summary>
        public float Guven { get; }

        /// <summary>Tüm kategoriler, olasılığa göre çoktan aza sıralı.</summary>
        public IReadOnlyList<SinifOlasiligi> Skorlar { get; }

        public TahminSonucu(string goruntuYolu, string etiket, float guven, IReadOnlyList<SinifOlasiligi> skorlar)
        {
            GoruntuYolu = goruntuYolu;
            Etiket = etiket;
            Guven = guven;
            Skorlar = skorlar;
        }

        public string GuvenYuzdesi => $"%{Guven * 100:0.0}";

        public override string ToString() => $"{Etiket} ({GuvenYuzdesi})";
    }
}
