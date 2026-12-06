namespace GoruntuSiniflandirici.Models
{
    /// <summary>ML.NET modelinin ham çıktısı: tahmin edilen etiket ve her kategori için olasılık (Score).</summary>
    public class GoruntuTahmini
    {
        public string PredictedLabel { get; set; } = "";
        public float[] Score { get; set; } = Array.Empty<float>();
    }
}
