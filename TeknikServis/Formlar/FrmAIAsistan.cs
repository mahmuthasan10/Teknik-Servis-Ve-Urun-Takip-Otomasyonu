using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Configuration;
using TeknikServis.Services;

namespace TeknikServis.Formlar
{
    public partial class FrmAIAsistan : Form
    {
        private GeminiAIService _aiService;
        private DBTEKNIKSERVISEntities db = new DBTEKNIKSERVISEntities();

        public FrmAIAsistan()
        {
            InitializeComponent();
        }

        private void FrmAIAsistan_Load(object sender, EventArgs e)
        {
            // API anahtarını App.config'den al
            string apiKey = null;
            
            try
            {
                apiKey = ConfigurationManager.AppSettings["GeminiApiKey"];
            }
            catch
            {
                // ConfigurationManager çalışmazsa manuel oku
            }

            // Eğer boşsa, doğrudan config dosyasından okumayı dene
            if (string.IsNullOrEmpty(apiKey) || apiKey == "YOUR_API_KEY_HERE")
            {
                try
                {
                    string configPath = System.IO.Path.Combine(
                        System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location),
                        "TeknikServis.exe.config");
                    
                    if (System.IO.File.Exists(configPath))
                    {
                        var doc = new System.Xml.XmlDocument();
                        doc.Load(configPath);
                        var node = doc.SelectSingleNode("//appSettings/add[@key='GeminiApiKey']");
                        if (node != null)
                        {
                            apiKey = node.Attributes["value"]?.Value;
                        }
                    }
                }
                catch { }
            }

            if (string.IsNullOrEmpty(apiKey) || apiKey == "YOUR_API_KEY_HERE")
            {
                lblDurum.Text = "⚠️ API Anahtarı Ayarlanmamış!";
                lblDurum.ForeColor = Color.Red;
                MessageBox.Show(
                    "Google Gemini API anahtarı ayarlanmamış!\n\n" +
                    "Lütfen App.config dosyasında 'GeminiApiKey' değerini güncelleyin.\n\n" +
                    "API anahtarı almak için: https://aistudio.google.com/app/apikey",
                    "API Anahtarı Gerekli",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            else
            {
                _aiService = new GeminiAIService(apiKey);
                lblDurum.Text = "✅ Hazır - Google Gemini AI Aktif";
                lblDurum.ForeColor = Color.Green;
            }
        }

        #region Arıza Analizi

        private async void btnArizaAnalizEt_Click(object sender, EventArgs e)
        {
            if (_aiService == null)
            {
                MessageBox.Show("API anahtarı ayarlanmamış!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtUrunAdi.Text) || 
                string.IsNullOrWhiteSpace(txtArizaAciklama.Text))
            {
                MessageBox.Show(
                    "Lütfen en azından Ürün Adı ve Arıza Açıklaması alanlarını doldurun.",
                    "Eksik Bilgi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // UI'ı güncelle
                btnArizaAnalizEt.Enabled = false;
                progressBar1.Visible = true;
                lblDurum.Text = "🔄 AI analiz yapıyor...";
                lblDurum.ForeColor = Color.Blue;
                txtArizaSonuc.Text = "Analiz ediliyor, lütfen bekleyin...";

                // AI analizini yap
                var sonuc = await _aiService.ArizaAnaliziYap(
                    txtArizaAciklama.Text,
                    txtUrunAdi.Text,
                    txtUrunMarka.Text ?? "Belirtilmedi"
                );

                // Sonucu göster
                txtArizaSonuc.Text = sonuc.FormatliCikti();

                lblDurum.Text = "✅ Analiz tamamlandı!";
                lblDurum.ForeColor = Color.Green;
            }
            catch (Exception ex)
            {
                txtArizaSonuc.Text = $"❌ Hata oluştu:\n\n{ex.Message}";
                lblDurum.Text = "❌ Analiz başarısız!";
                lblDurum.ForeColor = Color.Red;
            }
            finally
            {
                btnArizaAnalizEt.Enabled = true;
                progressBar1.Visible = false;
            }
        }

        private void btnArizaTemizle_Click(object sender, EventArgs e)
        {
            txtUrunAdi.Text = "";
            txtUrunMarka.Text = "";
            txtArizaAciklama.Text = "";
            txtArizaSonuc.Text = "AI analiz sonuçları burada görünecek...";
        }

        #endregion

        #region Stok Tahmini

        private async void btnStokAnalizEt_Click(object sender, EventArgs e)
        {
            if (_aiService == null)
            {
                MessageBox.Show("API anahtarı ayarlanmamış!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                // UI'ı güncelle
                btnStokAnalizEt.Enabled = false;
                progressBar1.Visible = true;
                lblDurum.Text = "🔄 Stok analizi yapılıyor...";
                lblDurum.ForeColor = Color.Blue;
                txtStokSonuc.Text = "Veriler analiz ediliyor, lütfen bekleyin...";

                // Veritabanından ürün bilgilerini al
                var urunler = GetUrunStokBilgileri();

                if (urunler.Count == 0)
                {
                    txtStokSonuc.Text = "⚠️ Veritabanında ürün bulunamadı!";
                    return;
                }

                // AI analizini yap
                var sonuc = await _aiService.StokTahminiYap(urunler);

                // Sonucu göster
                txtStokSonuc.Text = sonuc.FormatliCikti();

                lblDurum.Text = "✅ Stok analizi tamamlandı!";
                lblDurum.ForeColor = Color.Green;
            }
            catch (Exception ex)
            {
                txtStokSonuc.Text = $"❌ Hata oluştu:\n\n{ex.Message}";
                lblDurum.Text = "❌ Analiz başarısız!";
                lblDurum.ForeColor = Color.Red;
            }
            finally
            {
                btnStokAnalizEt.Enabled = true;
                progressBar1.Visible = false;
            }
        }

        private List<UrunStokBilgisi> GetUrunStokBilgileri()
        {
            var urunler = new List<UrunStokBilgisi>();

            // Son 30 günün satışlarını hesapla
            var otuzGunOnce = DateTime.Now.AddDays(-30);

            var urunListesi = db.TBLURUNs.ToList();

            foreach (var urun in urunListesi)
            {
                // Son 30 günde bu üründen kaç adet satılmış
                var satirSayisi = db.TBLURUNSATISs
                    .Where(s => s.URUN == urun.ID && s.TARIH >= otuzGunOnce)
                    .Sum(s => (int?)s.ADET) ?? 0;

                urunler.Add(new UrunStokBilgisi
                {
                    UrunAdi = urun.AD ?? "İsimsiz",
                    Marka = urun.MARKA ?? "Belirtilmedi",
                    MevcutStok = urun.STOK ?? 0,
                    Son30GunSatis = satirSayisi
                });
            }

            return urunler;
        }

        private void btnStokTemizle_Click(object sender, EventArgs e)
        {
            txtStokSonuc.Text = "Stok analiz sonuçları burada görünecek...\n\nVeritabanındaki ürün stoklarını analiz etmek için \"Stok Analizi Yap\" butonuna tıklayın.";
        }

        #endregion
    }
}
