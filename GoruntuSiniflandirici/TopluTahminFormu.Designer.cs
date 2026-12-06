namespace GoruntuSiniflandirici
{
    partial class TopluTahminFormu
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pnlUst = new FlowLayoutPanel();
            btnKlasorTahmin = new Button();
            btnCsvKaydet = new Button();
            lblOzet = new Label();
            pbIlerleme = new ProgressBar();
            lvSonuc = new ListView();
            colDosya = new ColumnHeader();
            colBeklenen = new ColumnHeader();
            colTahmin = new ColumnHeader();
            colGuven = new ColumnHeader();
            pnlUst.SuspendLayout();
            SuspendLayout();
            //
            // pnlUst
            //
            pnlUst.Controls.Add(btnKlasorTahmin);
            pnlUst.Controls.Add(btnCsvKaydet);
            pnlUst.Dock = DockStyle.Top;
            pnlUst.Name = "pnlUst";
            pnlUst.Padding = new Padding(8, 8, 8, 0);
            pnlUst.Size = new Size(820, 54);
            pnlUst.TabIndex = 0;
            //
            // btnKlasorTahmin
            //
            btnKlasorTahmin.Name = "btnKlasorTahmin";
            btnKlasorTahmin.Size = new Size(260, 38);
            btnKlasorTahmin.TabIndex = 0;
            btnKlasorTahmin.Text = "Klasör Seç ve Hepsini Tahmin Et";
            btnKlasorTahmin.UseVisualStyleBackColor = true;
            btnKlasorTahmin.Click += btnKlasorTahmin_Click;
            //
            // btnCsvKaydet
            //
            btnCsvKaydet.Enabled = false;
            btnCsvKaydet.Name = "btnCsvKaydet";
            btnCsvKaydet.Size = new Size(230, 38);
            btnCsvKaydet.TabIndex = 1;
            btnCsvKaydet.Text = "Sonuçları .csv Olarak Kaydet";
            btnCsvKaydet.UseVisualStyleBackColor = true;
            btnCsvKaydet.Click += btnCsvKaydet_Click;
            //
            // lblOzet
            //
            lblOzet.Dock = DockStyle.Bottom;
            lblOzet.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblOzet.Name = "lblOzet";
            lblOzet.Padding = new Padding(8, 0, 0, 0);
            lblOzet.Size = new Size(820, 36);
            lblOzet.TabIndex = 3;
            lblOzet.Text = "Bir klasör seçin: içindeki (ve alt klasörlerdeki) tüm görüntüler tahmin edilir.";
            lblOzet.TextAlign = ContentAlignment.MiddleLeft;
            //
            // pbIlerleme
            //
            pbIlerleme.Dock = DockStyle.Bottom;
            pbIlerleme.Name = "pbIlerleme";
            pbIlerleme.Size = new Size(820, 12);
            pbIlerleme.TabIndex = 2;
            //
            // lvSonuc
            //
            lvSonuc.Columns.AddRange(new ColumnHeader[] { colDosya, colBeklenen, colTahmin, colGuven });
            lvSonuc.Dock = DockStyle.Fill;
            lvSonuc.FullRowSelect = true;
            lvSonuc.GridLines = true;
            lvSonuc.Name = "lvSonuc";
            lvSonuc.TabIndex = 1;
            lvSonuc.UseCompatibleStateImageBehavior = false;
            lvSonuc.View = View.Details;
            //
            // colDosya
            //
            colDosya.Text = "Dosya";
            colDosya.Width = 300;
            //
            // colBeklenen
            //
            colBeklenen.Text = "Klasör (beklenen)";
            colBeklenen.Width = 150;
            //
            // colTahmin
            //
            colTahmin.Text = "Tahmin";
            colTahmin.Width = 140;
            //
            // colGuven
            //
            colGuven.Text = "Güven";
            colGuven.Width = 100;
            //
            // TopluTahminFormu
            //
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(820, 560);
            Controls.Add(lvSonuc);
            Controls.Add(pbIlerleme);
            Controls.Add(lblOzet);
            Controls.Add(pnlUst);
            MinimizeBox = false;
            MinimumSize = new Size(700, 420);
            Name = "TopluTahminFormu";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Toplu Tahmin";
            pnlUst.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private FlowLayoutPanel pnlUst;
        private Button btnKlasorTahmin;
        private Button btnCsvKaydet;
        private Label lblOzet;
        private ProgressBar pbIlerleme;
        private ListView lvSonuc;
        private ColumnHeader colDosya;
        private ColumnHeader colBeklenen;
        private ColumnHeader colTahmin;
        private ColumnHeader colGuven;
    }
}
