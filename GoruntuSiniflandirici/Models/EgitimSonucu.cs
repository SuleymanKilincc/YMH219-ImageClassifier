namespace GoruntuSiniflandirici.Models
{
    /// <summary>Bir eğitimin özeti: kaç görüntüyle eğitildi, test doğruluğu ne, ne kadar sürdü.</summary>
    public record EgitimSonucu(
        IReadOnlyList<string> Kategoriler,
        int EgitimSayisi,
        int TestSayisi,
        double Dogruluk,
        TimeSpan Sure)
    {
        public string Ozet =>
            $"{Kategoriler.Count} kategori ({string.Join(", ", Kategoriler)}) · {EgitimSayisi} eğitim + {TestSayisi} test görüntüsü · " +
            $"test doğruluğu %{Dogruluk * 100:0.0} · {Sure.TotalSeconds:0.0} sn";
    }
}
