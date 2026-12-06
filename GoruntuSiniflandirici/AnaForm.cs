using GoruntuSiniflandirici.Models;
using GoruntuSiniflandirici.Services;

namespace GoruntuSiniflandirici
{
    /// <summary>
    /// Ana pencere: veri setini hazırlar, modeli eğitir, seçilen görüntüyü gösterip tahmin eder.
    /// Ağır işi servisler yapar (VeriSetiUreticisi, ModelEgitmeni, GoruntuTahminServisi);
    /// form yalnızca ekranı yönetir ve SinifHatasi'nı kullanıcıya bildirir.
    /// </summary>
    public partial class AnaForm : Form
    {
        private readonly ModelEgitmeni _egitmen = new();
        private readonly GoruntuTahminServisi _tahminci = new();
        private bool _mesgul;       // eğitim veya veri üretimi sürerken arayüzü kilitlemek için

        public AnaForm()
        {
            InitializeComponent();
        }

        private void AnaForm_Load(object sender, EventArgs e)
        {
            BosGoruntuGoster();
            ModeliYuklemeyiDene();
            ArayuzuGuncelle();
        }

        private void AnaForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            _tahminci.Dispose();
            pbGoruntu.Image?.Dispose();
        }

        // ---------------------------------------------------------------
        // Model: açılışta yükleme
        // ---------------------------------------------------------------

        /// <summary>Daha önce eğitilmiş bir model dosyası varsa açılışta yükler.</summary>
        private void ModeliYuklemeyiDene()
        {
            if (!File.Exists(Yollar.ModelYolu))
            {
                lblModel.Text = "Model henüz yok. Önce bir veri seti hazırlayın (\"Örnek Veri Seti Üret\" veya kendi klasörünüz) " +
                                "ve \"Modeli Eğit\"e basın.";
                DurumYaz("Model bulunamadı: önce eğitin.");
                return;
            }

            try
            {
                _tahminci.ModeliYukle(Yollar.ModelYolu);
                lblModel.Text = $"Kayıtlı model yüklendi. Kategoriler: {string.Join(", ", _tahminci.Etiketler)}.";
                DurumYaz("Kayıtlı model yüklendi.");
            }
            catch (SinifHatasi ex)
            {
                lblModel.Text = ex.Message;
                DurumYaz("Model yüklenemedi.");
            }
        }

        // ---------------------------------------------------------------
        // Veri seti
        // ---------------------------------------------------------------

        private void btnKlasorSec_Click(object sender, EventArgs e)
        {
            using var dialog = new FolderBrowserDialog
            {
                Description = "Veri seti klasörünü seçin: içinde her kategori için bir alt klasör (klasör adı = etiket) olmalı.",
                SelectedPath = Directory.Exists(txtVeriKlasoru.Text) ? txtVeriKlasoru.Text : Yollar.AppKlasoru
            };
            if (dialog.ShowDialog(this) == DialogResult.OK)
            {
                txtVeriKlasoru.Text = dialog.SelectedPath;
            }
        }

        private async void btnVeriUret_Click(object sender, EventArgs e)
        {
            Mesgul(true, "Örnek veri seti üretiliyor...");
            try
            {
                // Eğitim verisi ve modelin hiç görmeyeceği deneme görüntüleri farklı tohumlarla üretilir.
                await Task.Run(() =>
                {
                    if (Directory.Exists(Yollar.VeriKlasoru)) Directory.Delete(Yollar.VeriKlasoru, recursive: true);
                    if (Directory.Exists(Yollar.TestKlasoru)) Directory.Delete(Yollar.TestKlasoru, recursive: true);
                    VeriSetiUreticisi.Uret(Yollar.VeriKlasoru, kategoriBasinaAdet: 150, tohum: 42);
                    VeriSetiUreticisi.Uret(Yollar.TestKlasoru, kategoriBasinaAdet: 10, tohum: 7);
                });
                txtVeriKlasoru.Clear();     // boş = örnek veri seti kullanılır
                lblModel.Text = "Örnek veri seti hazır: 3 kategori (daire, kare, ucgen) × 150 görüntü. " +
                                "Ayrıca 30 deneme görüntüsü üretildi. Şimdi \"Modeli Eğit\"e basın.";
                DurumYaz("Örnek veri seti üretildi.");
            }
            catch (Exception ex) when (ex is SinifHatasi or IOException or UnauthorizedAccessException)
            {
                MessageBox.Show(ex.Message, "Veri seti", MessageBoxButtons.OK, MessageBoxIcon.Error);
                DurumYaz("Veri seti üretilemedi.");
            }
            finally
            {
                Mesgul(false);
            }
        }

        // ---------------------------------------------------------------
        // Eğitim
        // ---------------------------------------------------------------

        private async void btnEgit_Click(object sender, EventArgs e)
        {
            // Kutu boşsa varsayılan örnek veri seti kullanılır; doluysa kullanıcının seçtiği klasör.
            string klasor = string.IsNullOrWhiteSpace(txtVeriKlasoru.Text) ? Yollar.VeriKlasoru : txtVeriKlasoru.Text.Trim();
            Mesgul(true, "Model eğitiliyor... (birkaç on saniye sürebilir)");
            try
            {
                // Eğitim uzun sürdüğü için arka plan iş parçacığında çalışır; pencere donmaz.
                EgitimSonucu sonuc = await Task.Run(() => _egitmen.Egit(klasor, Yollar.ModelYolu));
                _tahminci.ModeliYukle(Yollar.ModelYolu);
                lblModel.Text = "Eğitim tamamlandı.\n" + sonuc.Ozet;
                DurumYaz("Model eğitildi ve yüklendi.");
            }
            catch (SinifHatasi ex)
            {
                MessageBox.Show(ex.Message, "Model eğitimi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                DurumYaz("Model eğitilemedi.");
            }
            finally
            {
                Mesgul(false);
            }
        }

        // ---------------------------------------------------------------
        // Tahmin
        // ---------------------------------------------------------------

        private void btnGoruntuSec_Click(object sender, EventArgs e)
        {
            using var dialog = new OpenFileDialog
            {
                Title = "Sınıflandırılacak görüntüyü seçin",
                Filter = "Görüntü dosyaları (*.png;*.jpg;*.jpeg;*.bmp)|*.png;*.jpg;*.jpeg;*.bmp",
                InitialDirectory = Directory.Exists(Yollar.TestKlasoru) ? Yollar.TestKlasoru : ""
            };
            if (dialog.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }
            TahminYap(dialog.FileName);
        }

        private void TahminYap(string dosya)
        {
            try
            {
                // Önce görüntüyü göster (dosyayı kilitlememek için bellekte kopyalayarak), sonra tahmin et.
                GoruntuGoster(dosya);
                TahminSonucu sonuc = _tahminci.Tahmin(dosya);
                SonucuGoster(sonuc);
                DurumYaz($"Tahmin: {sonuc}");
            }
            catch (SinifHatasi ex)
            {
                SonucuTemizle();
                MessageBox.Show(ex.Message, "Tahmin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                DurumYaz("Tahmin yapılamadı.");
            }
        }

        private void btnTopluTahmin_Click(object sender, EventArgs e)
        {
            if (!_tahminci.ModelYuklu)
            {
                MessageBox.Show("Model yüklü değil. Önce \"Modeli Eğit\"e basın.", "Toplu tahmin",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            using var form = new TopluTahminFormu(_tahminci);
            form.ShowDialog(this);
        }

        // ---------------------------------------------------------------
        // Ekran güncelleme
        // ---------------------------------------------------------------

        /// <summary>Görüntüyü dosyayı kilitlemeden PictureBox'ta gösterir. Geçersiz dosyada SinifHatasi fırlatır.</summary>
        private void GoruntuGoster(string dosya)
        {
            try
            {
                using var akis = File.OpenRead(dosya);
                using var kaynak = Image.FromStream(akis);
                var kopya = new Bitmap(kaynak);
                Image? eski = pbGoruntu.Image;
                pbGoruntu.Image = kopya;
                eski?.Dispose();
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException or OutOfMemoryException)
            {
                throw new SinifHatasi("Seçilen dosya açılamadı veya geçerli bir görüntü değil.", ex);
            }
        }

        private void SonucuGoster(TahminSonucu sonuc)
        {
            lblTahmin.Text = $"Tahmin: {sonuc.Etiket}";
            lblTahmin.ForeColor = sonuc.Guven >= 0.7f ? Color.SeaGreen : Color.DarkOrange;
            lblGuven.Text = $"Güven skoru: {sonuc.GuvenYuzdesi}";
            pbGuven.Value = (int)Math.Round(sonuc.Guven * 100);

            lvSkorlar.BeginUpdate();
            lvSkorlar.Items.Clear();
            foreach (SinifOlasiligi skor in sonuc.Skorlar)
            {
                var satir = new ListViewItem(skor.Etiket);
                satir.SubItems.Add(skor.Yuzde);
                lvSkorlar.Items.Add(satir);
            }
            lvSkorlar.EndUpdate();
        }

        private void SonucuTemizle()
        {
            lblTahmin.Text = "Tahmin: -";
            lblTahmin.ForeColor = SystemColors.ControlText;
            lblGuven.Text = "Güven: -";
            pbGuven.Value = 0;
            lvSkorlar.Items.Clear();
        }

        private void BosGoruntuGoster()
        {
            var bmp = new Bitmap(480, 480);
            using (Graphics g = Graphics.FromImage(bmp))
            using (var yazi = new Font("Segoe UI", 15F))
            {
                g.Clear(Color.FromArgb(32, 34, 40));
                const string metin = "Bir görüntü seçin";
                SizeF olcu = g.MeasureString(metin, yazi);
                g.DrawString(metin, yazi, Brushes.Gainsboro, (bmp.Width - olcu.Width) / 2, (bmp.Height - olcu.Height) / 2);
            }
            pbGoruntu.Image = bmp;
        }

        /// <summary>Eğitim / veri üretimi sürerken düğmeleri kapatır ve ilerleme çubuğunu çalıştırır.</summary>
        private void Mesgul(bool mesgul, string? durum = null)
        {
            _mesgul = mesgul;
            pbEgitim.Style = mesgul ? ProgressBarStyle.Marquee : ProgressBarStyle.Continuous;
            if (durum != null)
            {
                DurumYaz(durum);
            }
            ArayuzuGuncelle();
        }

        private void ArayuzuGuncelle()
        {
            btnVeriUret.Enabled = !_mesgul;
            btnEgit.Enabled = !_mesgul;
            btnKlasorSec.Enabled = !_mesgul;
            txtVeriKlasoru.Enabled = !_mesgul;
            btnGoruntuSec.Enabled = !_mesgul;
            btnTopluTahmin.Enabled = !_mesgul;
        }

        private void DurumYaz(string mesaj)
        {
            lblDurum.Text = mesaj;
        }
    }
}
