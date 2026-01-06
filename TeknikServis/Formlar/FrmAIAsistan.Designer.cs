namespace TeknikServis.Formlar
{
    partial class FrmAIAsistan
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
            this.panelHeader = new System.Windows.Forms.Panel();
            this.lblBaslik = new System.Windows.Forms.Label();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabArizaAnalizi = new System.Windows.Forms.TabPage();
            this.panelArizaInput = new System.Windows.Forms.Panel();
            this.btnArizaTemizle = new System.Windows.Forms.Button();
            this.btnArizaAnalizEt = new System.Windows.Forms.Button();
            this.txtArizaAciklama = new System.Windows.Forms.TextBox();
            this.lblArizaAciklama = new System.Windows.Forms.Label();
            this.txtUrunMarka = new System.Windows.Forms.TextBox();
            this.lblUrunMarka = new System.Windows.Forms.Label();
            this.txtUrunAdi = new System.Windows.Forms.TextBox();
            this.lblUrunAdi = new System.Windows.Forms.Label();
            this.txtArizaSonuc = new System.Windows.Forms.RichTextBox();
            this.tabStokTahmini = new System.Windows.Forms.TabPage();
            this.panelStokButtons = new System.Windows.Forms.Panel();
            this.btnStokTemizle = new System.Windows.Forms.Button();
            this.btnStokAnalizEt = new System.Windows.Forms.Button();
            this.txtStokSonuc = new System.Windows.Forms.RichTextBox();
            this.lblStokBilgi = new System.Windows.Forms.Label();
            this.panelFooter = new System.Windows.Forms.Panel();
            this.lblDurum = new System.Windows.Forms.Label();
            this.progressBar1 = new System.Windows.Forms.ProgressBar();
            this.panelHeader.SuspendLayout();
            this.tabControl1.SuspendLayout();
            this.tabArizaAnalizi.SuspendLayout();
            this.panelArizaInput.SuspendLayout();
            this.tabStokTahmini.SuspendLayout();
            this.panelStokButtons.SuspendLayout();
            this.panelFooter.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelHeader
            // 
            this.panelHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(122)))), ((int)(((byte)(204)))));
            this.panelHeader.Controls.Add(this.lblBaslik);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Location = new System.Drawing.Point(0, 0);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(800, 60);
            this.panelHeader.TabIndex = 0;
            // 
            // lblBaslik
            // 
            this.lblBaslik.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblBaslik.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblBaslik.ForeColor = System.Drawing.Color.White;
            this.lblBaslik.Location = new System.Drawing.Point(0, 0);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new System.Drawing.Size(800, 60);
            this.lblBaslik.TabIndex = 0;
            this.lblBaslik.Text = "🤖 Yapay Zeka Asistanı";
            this.lblBaslik.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabArizaAnalizi);
            this.tabControl1.Controls.Add(this.tabStokTahmini);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.tabControl1.Location = new System.Drawing.Point(0, 60);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(800, 470);
            this.tabControl1.TabIndex = 1;
            // 
            // tabArizaAnalizi
            // 
            this.tabArizaAnalizi.Controls.Add(this.txtArizaSonuc);
            this.tabArizaAnalizi.Controls.Add(this.panelArizaInput);
            this.tabArizaAnalizi.Location = new System.Drawing.Point(4, 29);
            this.tabArizaAnalizi.Name = "tabArizaAnalizi";
            this.tabArizaAnalizi.Padding = new System.Windows.Forms.Padding(10);
            this.tabArizaAnalizi.Size = new System.Drawing.Size(792, 437);
            this.tabArizaAnalizi.TabIndex = 0;
            this.tabArizaAnalizi.Text = "🔧 Arıza Analizi";
            this.tabArizaAnalizi.UseVisualStyleBackColor = true;
            // 
            // panelArizaInput
            // 
            this.panelArizaInput.Controls.Add(this.btnArizaTemizle);
            this.panelArizaInput.Controls.Add(this.btnArizaAnalizEt);
            this.panelArizaInput.Controls.Add(this.txtArizaAciklama);
            this.panelArizaInput.Controls.Add(this.lblArizaAciklama);
            this.panelArizaInput.Controls.Add(this.txtUrunMarka);
            this.panelArizaInput.Controls.Add(this.lblUrunMarka);
            this.panelArizaInput.Controls.Add(this.txtUrunAdi);
            this.panelArizaInput.Controls.Add(this.lblUrunAdi);
            this.panelArizaInput.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelArizaInput.Location = new System.Drawing.Point(10, 10);
            this.panelArizaInput.Name = "panelArizaInput";
            this.panelArizaInput.Size = new System.Drawing.Size(772, 170);
            this.panelArizaInput.TabIndex = 0;
            // 
            // btnArizaTemizle
            // 
            this.btnArizaTemizle.BackColor = System.Drawing.Color.Gray;
            this.btnArizaTemizle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnArizaTemizle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnArizaTemizle.ForeColor = System.Drawing.Color.White;
            this.btnArizaTemizle.Location = new System.Drawing.Point(653, 125);
            this.btnArizaTemizle.Name = "btnArizaTemizle";
            this.btnArizaTemizle.Size = new System.Drawing.Size(110, 35);
            this.btnArizaTemizle.TabIndex = 7;
            this.btnArizaTemizle.Text = "🗑️ Temizle";
            this.btnArizaTemizle.UseVisualStyleBackColor = false;
            this.btnArizaTemizle.Click += new System.EventHandler(this.btnArizaTemizle_Click);
            // 
            // btnArizaAnalizEt
            // 
            this.btnArizaAnalizEt.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(122)))), ((int)(((byte)(204)))));
            this.btnArizaAnalizEt.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnArizaAnalizEt.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnArizaAnalizEt.ForeColor = System.Drawing.Color.White;
            this.btnArizaAnalizEt.Location = new System.Drawing.Point(507, 125);
            this.btnArizaAnalizEt.Name = "btnArizaAnalizEt";
            this.btnArizaAnalizEt.Size = new System.Drawing.Size(140, 35);
            this.btnArizaAnalizEt.TabIndex = 6;
            this.btnArizaAnalizEt.Text = "🔍 Analiz Et";
            this.btnArizaAnalizEt.UseVisualStyleBackColor = false;
            this.btnArizaAnalizEt.Click += new System.EventHandler(this.btnArizaAnalizEt_Click);
            // 
            // txtArizaAciklama
            // 
            this.txtArizaAciklama.Location = new System.Drawing.Point(130, 65);
            this.txtArizaAciklama.Multiline = true;
            this.txtArizaAciklama.Name = "txtArizaAciklama";
            this.txtArizaAciklama.Size = new System.Drawing.Size(633, 50);
            this.txtArizaAciklama.TabIndex = 5;
            // 
            // lblArizaAciklama
            // 
            this.lblArizaAciklama.AutoSize = true;
            this.lblArizaAciklama.Location = new System.Drawing.Point(10, 68);
            this.lblArizaAciklama.Name = "lblArizaAciklama";
            this.lblArizaAciklama.Size = new System.Drawing.Size(114, 20);
            this.lblArizaAciklama.TabIndex = 4;
            this.lblArizaAciklama.Text = "Arıza Açıklaması:";
            // 
            // txtUrunMarka
            // 
            this.txtUrunMarka.Location = new System.Drawing.Point(480, 25);
            this.txtUrunMarka.Name = "txtUrunMarka";
            this.txtUrunMarka.Size = new System.Drawing.Size(283, 27);
            this.txtUrunMarka.TabIndex = 3;
            // 
            // lblUrunMarka
            // 
            this.lblUrunMarka.AutoSize = true;
            this.lblUrunMarka.Location = new System.Drawing.Point(420, 28);
            this.lblUrunMarka.Name = "lblUrunMarka";
            this.lblUrunMarka.Size = new System.Drawing.Size(51, 20);
            this.lblUrunMarka.TabIndex = 2;
            this.lblUrunMarka.Text = "Marka:";
            // 
            // txtUrunAdi
            // 
            this.txtUrunAdi.Location = new System.Drawing.Point(130, 25);
            this.txtUrunAdi.Name = "txtUrunAdi";
            this.txtUrunAdi.Size = new System.Drawing.Size(270, 27);
            this.txtUrunAdi.TabIndex = 1;
            // 
            // lblUrunAdi
            // 
            this.lblUrunAdi.AutoSize = true;
            this.lblUrunAdi.Location = new System.Drawing.Point(10, 28);
            this.lblUrunAdi.Name = "lblUrunAdi";
            this.lblUrunAdi.Size = new System.Drawing.Size(68, 20);
            this.lblUrunAdi.TabIndex = 0;
            this.lblUrunAdi.Text = "Ürün Adı:";
            // 
            // txtArizaSonuc
            // 
            this.txtArizaSonuc.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.txtArizaSonuc.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtArizaSonuc.Font = new System.Drawing.Font("Consolas", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtArizaSonuc.ForeColor = System.Drawing.Color.LightGreen;
            this.txtArizaSonuc.Location = new System.Drawing.Point(10, 180);
            this.txtArizaSonuc.Name = "txtArizaSonuc";
            this.txtArizaSonuc.ReadOnly = true;
            this.txtArizaSonuc.Size = new System.Drawing.Size(772, 247);
            this.txtArizaSonuc.TabIndex = 1;
            this.txtArizaSonuc.Text = "AI analiz sonuçları burada görünecek...";
            // 
            // tabStokTahmini
            // 
            this.tabStokTahmini.Controls.Add(this.txtStokSonuc);
            this.tabStokTahmini.Controls.Add(this.panelStokButtons);
            this.tabStokTahmini.Controls.Add(this.lblStokBilgi);
            this.tabStokTahmini.Location = new System.Drawing.Point(4, 29);
            this.tabStokTahmini.Name = "tabStokTahmini";
            this.tabStokTahmini.Padding = new System.Windows.Forms.Padding(10);
            this.tabStokTahmini.Size = new System.Drawing.Size(792, 437);
            this.tabStokTahmini.TabIndex = 1;
            this.tabStokTahmini.Text = "📦 Stok Tahmini";
            this.tabStokTahmini.UseVisualStyleBackColor = true;
            // 
            // panelStokButtons
            // 
            this.panelStokButtons.Controls.Add(this.btnStokTemizle);
            this.panelStokButtons.Controls.Add(this.btnStokAnalizEt);
            this.panelStokButtons.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelStokButtons.Location = new System.Drawing.Point(10, 40);
            this.panelStokButtons.Name = "panelStokButtons";
            this.panelStokButtons.Size = new System.Drawing.Size(772, 50);
            this.panelStokButtons.TabIndex = 1;
            // 
            // btnStokTemizle
            // 
            this.btnStokTemizle.BackColor = System.Drawing.Color.Gray;
            this.btnStokTemizle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStokTemizle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnStokTemizle.ForeColor = System.Drawing.Color.White;
            this.btnStokTemizle.Location = new System.Drawing.Point(653, 8);
            this.btnStokTemizle.Name = "btnStokTemizle";
            this.btnStokTemizle.Size = new System.Drawing.Size(110, 35);
            this.btnStokTemizle.TabIndex = 1;
            this.btnStokTemizle.Text = "🗑️ Temizle";
            this.btnStokTemizle.UseVisualStyleBackColor = false;
            this.btnStokTemizle.Click += new System.EventHandler(this.btnStokTemizle_Click);
            // 
            // btnStokAnalizEt
            // 
            this.btnStokAnalizEt.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(150)))), ((int)(((byte)(136)))));
            this.btnStokAnalizEt.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStokAnalizEt.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnStokAnalizEt.ForeColor = System.Drawing.Color.White;
            this.btnStokAnalizEt.Location = new System.Drawing.Point(470, 8);
            this.btnStokAnalizEt.Name = "btnStokAnalizEt";
            this.btnStokAnalizEt.Size = new System.Drawing.Size(177, 35);
            this.btnStokAnalizEt.TabIndex = 0;
            this.btnStokAnalizEt.Text = "📊 Stok Analizi Yap";
            this.btnStokAnalizEt.UseVisualStyleBackColor = false;
            this.btnStokAnalizEt.Click += new System.EventHandler(this.btnStokAnalizEt_Click);
            // 
            // txtStokSonuc
            // 
            this.txtStokSonuc.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.txtStokSonuc.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtStokSonuc.Font = new System.Drawing.Font("Consolas", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtStokSonuc.ForeColor = System.Drawing.Color.Cyan;
            this.txtStokSonuc.Location = new System.Drawing.Point(10, 90);
            this.txtStokSonuc.Name = "txtStokSonuc";
            this.txtStokSonuc.ReadOnly = true;
            this.txtStokSonuc.Size = new System.Drawing.Size(772, 337);
            this.txtStokSonuc.TabIndex = 2;
            this.txtStokSonuc.Text = "Stok analiz sonuçları burada görünecek...\n\nVeritabanındaki ürün stoklarını analiz etmek için \"Stok Analizi Yap\" butonuna tıklayın.";
            // 
            // lblStokBilgi
            // 
            this.lblStokBilgi.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblStokBilgi.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblStokBilgi.ForeColor = System.Drawing.Color.DimGray;
            this.lblStokBilgi.Location = new System.Drawing.Point(10, 10);
            this.lblStokBilgi.Name = "lblStokBilgi";
            this.lblStokBilgi.Size = new System.Drawing.Size(772, 30);
            this.lblStokBilgi.TabIndex = 0;
            this.lblStokBilgi.Text = "💡 Veritabanındaki ürün stok bilgilerini AI ile analiz ederek tahminler oluşturur.";
            // 
            // panelFooter
            // 
            this.panelFooter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.panelFooter.Controls.Add(this.progressBar1);
            this.panelFooter.Controls.Add(this.lblDurum);
            this.panelFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelFooter.Location = new System.Drawing.Point(0, 530);
            this.panelFooter.Name = "panelFooter";
            this.panelFooter.Size = new System.Drawing.Size(800, 30);
            this.panelFooter.TabIndex = 2;
            // 
            // lblDurum
            // 
            this.lblDurum.AutoSize = true;
            this.lblDurum.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblDurum.ForeColor = System.Drawing.Color.DimGray;
            this.lblDurum.Location = new System.Drawing.Point(10, 7);
            this.lblDurum.Name = "lblDurum";
            this.lblDurum.Size = new System.Drawing.Size(184, 15);
            this.lblDurum.TabIndex = 0;
            this.lblDurum.Text = "✅ Hazır - Google Gemini AI Aktif";
            // 
            // progressBar1
            // 
            this.progressBar1.Location = new System.Drawing.Point(650, 5);
            this.progressBar1.Name = "progressBar1";
            this.progressBar1.Size = new System.Drawing.Size(140, 20);
            this.progressBar1.Style = System.Windows.Forms.ProgressBarStyle.Marquee;
            this.progressBar1.TabIndex = 1;
            this.progressBar1.Visible = false;
            // 
            // FrmAIAsistan
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 560);
            this.Controls.Add(this.tabControl1);
            this.Controls.Add(this.panelFooter);
            this.Controls.Add(this.panelHeader);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FrmAIAsistan";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Yapay Zeka Asistanı - Teknik Servis";
            this.Load += new System.EventHandler(this.FrmAIAsistan_Load);
            this.panelHeader.ResumeLayout(false);
            this.tabControl1.ResumeLayout(false);
            this.tabArizaAnalizi.ResumeLayout(false);
            this.panelArizaInput.ResumeLayout(false);
            this.panelArizaInput.PerformLayout();
            this.tabStokTahmini.ResumeLayout(false);
            this.panelStokButtons.ResumeLayout(false);
            this.panelFooter.ResumeLayout(false);
            this.panelFooter.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabArizaAnalizi;
        private System.Windows.Forms.TabPage tabStokTahmini;
        private System.Windows.Forms.Panel panelArizaInput;
        private System.Windows.Forms.TextBox txtUrunAdi;
        private System.Windows.Forms.Label lblUrunAdi;
        private System.Windows.Forms.TextBox txtUrunMarka;
        private System.Windows.Forms.Label lblUrunMarka;
        private System.Windows.Forms.TextBox txtArizaAciklama;
        private System.Windows.Forms.Label lblArizaAciklama;
        private System.Windows.Forms.Button btnArizaAnalizEt;
        private System.Windows.Forms.Button btnArizaTemizle;
        private System.Windows.Forms.RichTextBox txtArizaSonuc;
        private System.Windows.Forms.Panel panelFooter;
        private System.Windows.Forms.Label lblDurum;
        private System.Windows.Forms.ProgressBar progressBar1;
        private System.Windows.Forms.Label lblStokBilgi;
        private System.Windows.Forms.Panel panelStokButtons;
        private System.Windows.Forms.Button btnStokAnalizEt;
        private System.Windows.Forms.Button btnStokTemizle;
        private System.Windows.Forms.RichTextBox txtStokSonuc;
    }
}
