namespace GoruntuSiniflandirici.Services
{
    /// <summary>Uygulamanın dosyalarını koyduğu yerler (hepsi kullanıcının %AppData% klasörü altında).</summary>
    public static class Yollar
    {
        public static string AppKlasoru { get; } = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "YMH219-GoruntuSiniflandirici");

        /// <summary>Örnek eğitim veri setinin üretildiği yer (alt klasörler = kategoriler).</summary>
        public static string VeriKlasoru => Path.Combine(AppKlasoru, "veri");

        /// <summary>Modelin eğitimde görmediği, ayrıca üretilen deneme görüntüleri.</summary>
        public static string TestKlasoru => Path.Combine(AppKlasoru, "test-goruntuleri");

        /// <summary>Eğitilmiş modelin kaydedildiği dosya.</summary>
        public static string ModelYolu => Path.Combine(AppKlasoru, "model.zip");
    }
}
