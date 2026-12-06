namespace GoruntuSiniflandirici
{
    partial class AnaForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            tlpAna = new TableLayoutPanel();
            tlpSol = new TableLayoutPanel();
            pbGoruntu = new PictureBox();
            pnlKomutlar = new FlowLayoutPanel();
            btnGoruntuSec = new Button();
            btnTopluTahmin = new Button();
            tlpSag = new TableLayoutPanel();
            grpModel = new GroupBox();
            lblModel = new Label();
            pbEgitim = new ProgressBar();
            pnlModelButonlari = new FlowLayoutPanel();
            btnVeriUret = new Button();
            btnEgit = new Button();
            tlpVeri = new TableLayoutPanel();
            lblVeri = new Label();
            txtVeriKlasoru = new TextBox();
            btnKlasorSec = new Button();
            grpTahmin = new GroupBox();
            lvSkorlar = new ListView();
            colKategori = new ColumnHeader();
            colOlasilik = new ColumnHeader();
            pbGuven = new ProgressBar();
            lblGuven = new Label();
            lblTahmin = new Label();
            statusStrip = new StatusStrip();
            lblDurum = new ToolStripStatusLabel();
            tlpAna.SuspendLayout();
            tlpSol.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pbGoruntu).BeginInit();
            pnlKomutlar.SuspendLayout();
            tlpSag.SuspendLayout();
            grpModel.SuspendLayout();
            pnlModelButonlari.SuspendLayout();
            tlpVeri.SuspendLayout();
            grpTahmin.SuspendLayout();
            statusStrip.SuspendLayout();
            SuspendLayout();
            //
            // tlpAna
            //
            tlpAna.ColumnCount = 2;
            tlpAna.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55F));
            tlpAna.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));
            tlpAna.Controls.Add(tlpSol, 0, 0);
            tlpAna.Controls.Add(tlpSag, 1, 0);
            tlpAna.Dock = DockStyle.Fill;
            tlpAna.Name = "tlpAna";
            tlpAna.Padding = new Padding(8);
            tlpAna.RowCount = 1;
            tlpAna.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpAna.TabIndex = 0;
            //
            // tlpSol
            //
            tlpSol.ColumnCount = 1;
            tlpSol.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpSol.Controls.Add(pbGoruntu, 0, 0);
            tlpSol.Controls.Add(pnlKomutlar, 0, 1);
            tlpSol.Dock = DockStyle.Fill;
            tlpSol.Name = "tlpSol";
            tlpSol.RowCount = 2;
            tlpSol.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpSol.RowStyles.Add(new RowStyle(SizeType.Absolute, 58F));
            tlpSol.TabIndex = 0;
            //
            // pbGoruntu
            //
            pbGoruntu.BackColor = Color.FromArgb(32, 34, 40);
            pbGoruntu.Dock = DockStyle.Fill;
            pbGoruntu.Name = "pbGoruntu";
            pbGoruntu.SizeMode = PictureBoxSizeMode.Zoom;
            pbGoruntu.TabIndex = 0;
            pbGoruntu.TabStop = false;
            //
            // pnlKomutlar
            //
            pnlKomutlar.Controls.Add(btnGoruntuSec);
            pnlKomutlar.Controls.Add(btnTopluTahmin);
            pnlKomutlar.Dock = DockStyle.Fill;
            pnlKomutlar.Name = "pnlKomutlar";
            pnlKomutlar.Padding = new Padding(0, 8, 0, 0);
            pnlKomutlar.TabIndex = 1;
            //
            // btnGoruntuSec
            //
            btnGoruntuSec.Name = "btnGoruntuSec";
            btnGoruntuSec.Size = new Size(230, 42);
            btnGoruntuSec.TabIndex = 0;
            btnGoruntuSec.Text = "Görüntü Seç ve Tahmin Et";
            btnGoruntuSec.UseVisualStyleBackColor = true;
            btnGoruntuSec.Click += btnGoruntuSec_Click;
            //
            // btnTopluTahmin
            //
            btnTopluTahmin.Name = "btnTopluTahmin";
            btnTopluTahmin.Size = new Size(250, 42);
            btnTopluTahmin.TabIndex = 1;
            btnTopluTahmin.Text = "Klasördeki Tümünü Tahmin Et";
            btnTopluTahmin.UseVisualStyleBackColor = true;
            btnTopluTahmin.Click += btnTopluTahmin_Click;
            //
            // tlpSag
            //
            tlpSag.ColumnCount = 1;
            tlpSag.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpSag.Controls.Add(grpModel, 0, 0);
            tlpSag.Controls.Add(grpTahmin, 0, 1);
            tlpSag.Dock = DockStyle.Fill;
            tlpSag.Name = "tlpSag";
            tlpSag.RowCount = 2;
            tlpSag.RowStyles.Add(new RowStyle(SizeType.Absolute, 250F));
            tlpSag.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpSag.TabIndex = 1;
            //
            // grpModel
            //
            grpModel.Controls.Add(lblModel);
            grpModel.Controls.Add(pbEgitim);
            grpModel.Controls.Add(pnlModelButonlari);
            grpModel.Controls.Add(tlpVeri);
            grpModel.Dock = DockStyle.Fill;
            grpModel.Name = "grpModel";
            grpModel.Padding = new Padding(8);
            grpModel.TabIndex = 0;
            grpModel.TabStop = false;
            grpModel.Text = "1. Model (veri seti ve eğitim)";
            //
            // lblModel
            //
            lblModel.Dock = DockStyle.Fill;
            lblModel.Name = "lblModel";
            lblModel.TabIndex = 3;
            lblModel.Text = "Model henüz yok.";
            //
            // pbEgitim
            //
            pbEgitim.Dock = DockStyle.Top;
            pbEgitim.MarqueeAnimationSpeed = 25;
            pbEgitim.Name = "pbEgitim";
            pbEgitim.Size = new Size(200, 14);
            pbEgitim.TabIndex = 2;
            //
            // pnlModelButonlari
            //
            pnlModelButonlari.Controls.Add(btnVeriUret);
            pnlModelButonlari.Controls.Add(btnEgit);
            pnlModelButonlari.Dock = DockStyle.Top;
            pnlModelButonlari.Name = "pnlModelButonlari";
            pnlModelButonlari.Size = new Size(200, 48);
            pnlModelButonlari.TabIndex = 1;
            //
            // btnVeriUret
            //
            btnVeriUret.Name = "btnVeriUret";
            btnVeriUret.Size = new Size(190, 38);
            btnVeriUret.TabIndex = 0;
            btnVeriUret.Text = "Örnek Veri Seti Üret";
            btnVeriUret.UseVisualStyleBackColor = true;
            btnVeriUret.Click += btnVeriUret_Click;
            //
            // btnEgit
            //
            btnEgit.Name = "btnEgit";
            btnEgit.Size = new Size(150, 38);
            btnEgit.TabIndex = 1;
            btnEgit.Text = "Modeli Eğit";
            btnEgit.UseVisualStyleBackColor = true;
            btnEgit.Click += btnEgit_Click;
            //
            // tlpVeri
            //
            tlpVeri.ColumnCount = 3;
            tlpVeri.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130F));
            tlpVeri.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpVeri.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 44F));
            tlpVeri.Controls.Add(lblVeri, 0, 0);
            tlpVeri.Controls.Add(txtVeriKlasoru, 1, 0);
            tlpVeri.Controls.Add(btnKlasorSec, 2, 0);
            tlpVeri.Dock = DockStyle.Top;
            tlpVeri.Name = "tlpVeri";
            tlpVeri.RowCount = 1;
            tlpVeri.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            tlpVeri.Size = new Size(200, 38);
            tlpVeri.TabIndex = 0;
            //
            // lblVeri
            //
            lblVeri.Dock = DockStyle.Fill;
            lblVeri.Name = "lblVeri";
            lblVeri.TabIndex = 0;
            lblVeri.Text = "Veri seti klasörü:";
            lblVeri.TextAlign = ContentAlignment.MiddleLeft;
            //
            // txtVeriKlasoru
            //
            txtVeriKlasoru.Dock = DockStyle.Fill;
            txtVeriKlasoru.Margin = new Padding(3, 6, 3, 3);
            txtVeriKlasoru.Name = "txtVeriKlasoru";
            txtVeriKlasoru.PlaceholderText = "Örnek veri seti (varsayılan) veya kendi klasörünüz";
            txtVeriKlasoru.TabIndex = 1;
            //
            // btnKlasorSec
            //
            btnKlasorSec.Dock = DockStyle.Fill;
            btnKlasorSec.Name = "btnKlasorSec";
            btnKlasorSec.TabIndex = 2;
            btnKlasorSec.Text = "...";
            btnKlasorSec.UseVisualStyleBackColor = true;
            btnKlasorSec.Click += btnKlasorSec_Click;
            //
            // grpTahmin
            //
            grpTahmin.Controls.Add(lvSkorlar);
            grpTahmin.Controls.Add(pbGuven);
            grpTahmin.Controls.Add(lblGuven);
            grpTahmin.Controls.Add(lblTahmin);
            grpTahmin.Dock = DockStyle.Fill;
            grpTahmin.Name = "grpTahmin";
            grpTahmin.Padding = new Padding(8);
            grpTahmin.TabIndex = 1;
            grpTahmin.TabStop = false;
            grpTahmin.Text = "2. Tahmin sonucu";
            //
            // lvSkorlar
            //
            lvSkorlar.Columns.AddRange(new ColumnHeader[] { colKategori, colOlasilik });
            lvSkorlar.Dock = DockStyle.Fill;
            lvSkorlar.FullRowSelect = true;
            lvSkorlar.GridLines = true;
            lvSkorlar.Name = "lvSkorlar";
            lvSkorlar.TabIndex = 3;
            lvSkorlar.UseCompatibleStateImageBehavior = false;
            lvSkorlar.View = View.Details;
            //
            // colKategori
            //
            colKategori.Text = "Kategori";
            colKategori.Width = 200;
            //
            // colOlasilik
            //
            colOlasilik.Text = "Olasılık";
            colOlasilik.Width = 120;
            //
            // pbGuven
            //
            pbGuven.Dock = DockStyle.Top;
            pbGuven.Name = "pbGuven";
            pbGuven.Size = new Size(200, 22);
            pbGuven.Style = ProgressBarStyle.Continuous;
            pbGuven.TabIndex = 2;
            //
            // lblGuven
            //
            lblGuven.Dock = DockStyle.Top;
            lblGuven.Font = new Font("Segoe UI", 11F);
            lblGuven.Name = "lblGuven";
            lblGuven.Size = new Size(200, 32);
            lblGuven.TabIndex = 1;
            lblGuven.Text = "Güven: -";
            lblGuven.TextAlign = ContentAlignment.MiddleLeft;
            //
            // lblTahmin
            //
            lblTahmin.Dock = DockStyle.Top;
            lblTahmin.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblTahmin.Name = "lblTahmin";
            lblTahmin.Size = new Size(200, 62);
            lblTahmin.TabIndex = 0;
            lblTahmin.Text = "Tahmin: -";
            lblTahmin.TextAlign = ContentAlignment.MiddleLeft;
            //
            // statusStrip
            //
            statusStrip.ImageScalingSize = new Size(20, 20);
            statusStrip.Items.AddRange(new ToolStripItem[] { lblDurum });
            statusStrip.Name = "statusStrip";
            statusStrip.TabIndex = 1;
            //
            // lblDurum
            //
            lblDurum.Name = "lblDurum";
            lblDurum.Size = new Size(50, 20);
            lblDurum.Text = "Hazır.";
            //
            // AnaForm
            //
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1200, 720);
            Controls.Add(tlpAna);
            Controls.Add(statusStrip);
            MinimumSize = new Size(1000, 640);
            Name = "AnaForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Görüntü Sınıflandırıcı (ML.NET) — YMH219";
            Load += AnaForm_Load;
            FormClosing += AnaForm_FormClosing;
            tlpAna.ResumeLayout(false);
            tlpSol.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pbGoruntu).EndInit();
            pnlKomutlar.ResumeLayout(false);
            tlpSag.ResumeLayout(false);
            grpModel.ResumeLayout(false);
            pnlModelButonlari.ResumeLayout(false);
            tlpVeri.ResumeLayout(false);
            tlpVeri.PerformLayout();
            grpTahmin.ResumeLayout(false);
            statusStrip.ResumeLayout(false);
            statusStrip.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TableLayoutPanel tlpAna;
        private TableLayoutPanel tlpSol;
        private PictureBox pbGoruntu;
        private FlowLayoutPanel pnlKomutlar;
        private Button btnGoruntuSec;
        private Button btnTopluTahmin;
        private TableLayoutPanel tlpSag;
        private GroupBox grpModel;
        private Label lblModel;
        private ProgressBar pbEgitim;
        private FlowLayoutPanel pnlModelButonlari;
        private Button btnVeriUret;
        private Button btnEgit;
        private TableLayoutPanel tlpVeri;
        private Label lblVeri;
        private TextBox txtVeriKlasoru;
        private Button btnKlasorSec;
        private GroupBox grpTahmin;
        private ListView lvSkorlar;
        private ColumnHeader colKategori;
        private ColumnHeader colOlasilik;
        private ProgressBar pbGuven;
        private Label lblGuven;
        private Label lblTahmin;
        private StatusStrip statusStrip;
        private ToolStripStatusLabel lblDurum;
    }
}
