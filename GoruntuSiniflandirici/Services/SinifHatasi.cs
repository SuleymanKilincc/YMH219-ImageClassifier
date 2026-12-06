namespace GoruntuSiniflandirici.Services
{
    /// <summary>
    /// Kullanıcıya olduğu gibi gösterilebilecek hata (model bulunamadı, veri seti geçersiz, görüntü okunamadı...).
    /// Servisler teknik ML.NET / IO hatalarını yakalayıp bunu fırlatır; form yalnızca bunu yakalar.
    /// </summary>
    public class SinifHatasi : Exception
    {
        public SinifHatasi(string mesaj, Exception? icHata = null) : base(mesaj, icHata)
        {
        }
    }
}
