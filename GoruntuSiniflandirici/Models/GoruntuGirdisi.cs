namespace GoruntuSiniflandirici.Models
{
    /// <summary>
    /// Modele verilen bir örnek: görüntü dosyasının yolu ve (eğitimde) doğru kategori etiketi.
    /// ML.NET sütun adlarını bu özelliklerin adlarından alır.
    /// </summary>
    public class GoruntuGirdisi
    {
        public string ImagePath { get; set; } = "";
        public string Label { get; set; } = "";
    }
}
