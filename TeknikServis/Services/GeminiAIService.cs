using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace TeknikServis.Services
{
    /// <summary>
    /// Google Gemini AI API ile iletişim kuran servis sınıfı
    /// Arıza analizi ve stok tahmini özellikleri sunar
    /// </summary>
    public class GeminiAIService
    {
        private readonly string _apiKey;
        private readonly HttpClient _httpClient;
        private const string API_URL = "https://generativelanguage.googleapis.com/v1beta/models/gemini-2.0-flash:generateContent";

        public GeminiAIService(string apiKey)
        {
            _apiKey = apiKey;
            _httpClient = new HttpClient();
            _httpClient.Timeout = TimeSpan.FromSeconds(30);
        }

        /// <summary>
        /// Arıza açıklamasını analiz eder ve olası sorunları, çözümleri döndürür
        /// </summary>
        public async Task<ArizaAnalizSonucu> ArizaAnaliziYap(string arizaAciklamasi, string urunAdi, string urunMarka)
        {
            try
            {
                string prompt = $@"Sen bir teknik servis uzmanısın. Aşağıdaki arıza açıklamasını analiz et ve JSON formatında yanıt ver.

Ürün: {urunAdi}
Marka: {urunMarka}
Arıza Açıklaması: {arizaAciklamasi}

Yanıtı aşağıdaki JSON formatında ver (başka hiçbir şey yazma, sadece JSON):
{{
    ""olasi_sorunlar"": [
        {{""sorun"": ""sorun adı"", ""olasilik"": 45}},
        {{""sorun"": ""sorun adı 2"", ""olasilik"": 35}},
        {{""sorun"": ""sorun adı 3"", ""olasilik"": 20}}
    ],
    ""onerilen_islemler"": [""işlem 1"", ""işlem 2"", ""işlem 3""],
    ""tahmini_sure"": ""1-2 saat"",
    ""tahmini_maliyet_min"": 100,
    ""tahmini_maliyet_max"": 500,
    ""aciliyet"": ""Orta"",
    ""notlar"": ""Ek notlar varsa""
}}";

                var response = await SendGeminiRequest(prompt);
                return ParseArizaAnalizi(response);
            }
            catch (Exception ex)
            {
                return new ArizaAnalizSonucu
                {
                    Basarili = false,
                    HataMesaji = $"AI analizi yapılamadı: {ex.Message}"
                };
            }
        }

        /// <summary>
        /// Stok verilerini analiz eder ve tahminlerde bulunur
        /// </summary>
        public async Task<StokTahminSonucu> StokTahminiYap(List<UrunStokBilgisi> urunler)
        {
            try
            {
                var urunListesi = string.Join("\n", urunler.Select(u => 
                    $"- {u.UrunAdi} (Marka: {u.Marka}): Mevcut Stok: {u.MevcutStok}, Son 30 Gün Satış: {u.Son30GunSatis}"));

                string prompt = $@"Sen bir stok yönetimi uzmanısın. Aşağıdaki ürün stok verilerini analiz et ve JSON formatında yanıt ver.

Ürün Listesi:
{urunListesi}

Yanıtı aşağıdaki JSON formatında ver (başka hiçbir şey yazma, sadece JSON):
{{
    ""kritik_urunler"": [
        {{""urun_adi"": ""ürün"", ""mevcut_stok"": 5, ""tahmini_bitis_gun"": 10, ""onerilep_siparis_adedi"": 20}}
    ],
    ""genel_degerlendirme"": ""Genel stok durumu hakkında kısa değerlendirme"",
    ""oneriler"": [""öneri 1"", ""öneri 2""],
    ""en_cok_satan"": ""en çok satan ürün adı"",
    ""en_az_hareket"": ""en az hareket gören ürün""
}}";

                var response = await SendGeminiRequest(prompt);
                return ParseStokTahmini(response);
            }
            catch (Exception ex)
            {
                return new StokTahminSonucu
                {
                    Basarili = false,
                    HataMesaji = $"Stok tahmini yapılamadı: {ex.Message}"
                };
            }
        }

        /// <summary>
        /// Gemini API'ye istek gönderir
        /// </summary>
        private async Task<string> SendGeminiRequest(string prompt)
        {
            var requestBody = new
            {
                contents = new[]
                {
                    new
                    {
                        parts = new[]
                        {
                            new { text = prompt }
                        }
                    }
                },
                generationConfig = new
                {
                    temperature = 0.7,
                    maxOutputTokens = 1024
                }
            };

            var json = JsonConvert.SerializeObject(requestBody);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync($"{API_URL}?key={_apiKey}", content);
            var responseString = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                throw new Exception($"API Hatası: {response.StatusCode} - {responseString}");
            }

            // Gemini yanıtından text'i çıkar
            var jsonResponse = JObject.Parse(responseString);
            var text = jsonResponse["candidates"]?[0]?["content"]?["parts"]?[0]?["text"]?.ToString();

            if (string.IsNullOrEmpty(text))
            {
                throw new Exception("API'den boş yanıt alındı.");
            }

            return text;
        }

        /// <summary>
        /// Arıza analizi JSON yanıtını parse eder
        /// </summary>
        private ArizaAnalizSonucu ParseArizaAnalizi(string jsonResponse)
        {
            try
            {
                // JSON dışındaki karakterleri temizle
                var cleanJson = ExtractJson(jsonResponse);
                var data = JObject.Parse(cleanJson);

                var sonuc = new ArizaAnalizSonucu
                {
                    Basarili = true,
                    OlasıSorunlar = new List<OlasiSorun>(),
                    OnerilenIslemler = new List<string>(),
                    TahminiSure = data["tahmini_sure"]?.ToString() ?? "Belirtilmedi",
                    TahminiMaliyetMin = data["tahmini_maliyet_min"]?.Value<decimal>() ?? 0,
                    TahminiMaliyetMax = data["tahmini_maliyet_max"]?.Value<decimal>() ?? 0,
                    Aciliyet = data["aciliyet"]?.ToString() ?? "Orta",
                    Notlar = data["notlar"]?.ToString() ?? ""
                };

                if (data["olasi_sorunlar"] is JArray sorunlar)
                {
                    foreach (var sorun in sorunlar)
                    {
                        sonuc.OlasıSorunlar.Add(new OlasiSorun
                        {
                            Sorun = sorun["sorun"]?.ToString() ?? "",
                            Olasilik = sorun["olasilik"]?.Value<int>() ?? 0
                        });
                    }
                }

                if (data["onerilen_islemler"] is JArray islemler)
                {
                    foreach (var islem in islemler)
                    {
                        sonuc.OnerilenIslemler.Add(islem.ToString());
                    }
                }

                return sonuc;
            }
            catch (Exception ex)
            {
                return new ArizaAnalizSonucu
                {
                    Basarili = false,
                    HataMesaji = $"Yanıt ayrıştırılamadı: {ex.Message}"
                };
            }
        }

        /// <summary>
        /// Stok tahmini JSON yanıtını parse eder
        /// </summary>
        private StokTahminSonucu ParseStokTahmini(string jsonResponse)
        {
            try
            {
                var cleanJson = ExtractJson(jsonResponse);
                var data = JObject.Parse(cleanJson);

                var sonuc = new StokTahminSonucu
                {
                    Basarili = true,
                    KritikUrunler = new List<KritikUrun>(),
                    GenelDegerlendirme = data["genel_degerlendirme"]?.ToString() ?? "",
                    Oneriler = new List<string>(),
                    EnCokSatan = data["en_cok_satan"]?.ToString() ?? "",
                    EnAzHareket = data["en_az_hareket"]?.ToString() ?? ""
                };

                if (data["kritik_urunler"] is JArray kritikler)
                {
                    foreach (var urun in kritikler)
                    {
                        sonuc.KritikUrunler.Add(new KritikUrun
                        {
                            UrunAdi = urun["urun_adi"]?.ToString() ?? "",
                            MevcutStok = urun["mevcut_stok"]?.Value<int>() ?? 0,
                            TahminiBitisGun = urun["tahmini_bitis_gun"]?.Value<int>() ?? 0,
                            OnerilenSiparisAdedi = urun["onerilep_siparis_adedi"]?.Value<int>() ?? 0
                        });
                    }
                }

                if (data["oneriler"] is JArray oneriler)
                {
                    foreach (var oneri in oneriler)
                    {
                        sonuc.Oneriler.Add(oneri.ToString());
                    }
                }

                return sonuc;
            }
            catch (Exception ex)
            {
                return new StokTahminSonucu
                {
                    Basarili = false,
                    HataMesaji = $"Yanıt ayrıştırılamadı: {ex.Message}"
                };
            }
        }

        /// <summary>
        /// Metinden JSON kısmını çıkarır
        /// </summary>
        private string ExtractJson(string text)
        {
            int start = text.IndexOf('{');
            int end = text.LastIndexOf('}');
            if (start >= 0 && end > start)
            {
                return text.Substring(start, end - start + 1);
            }
            return text;
        }
    }

    #region Model Sınıfları

    public class ArizaAnalizSonucu
    {
        public bool Basarili { get; set; }
        public string HataMesaji { get; set; }
        public List<OlasiSorun> OlasıSorunlar { get; set; }
        public List<string> OnerilenIslemler { get; set; }
        public string TahminiSure { get; set; }
        public decimal TahminiMaliyetMin { get; set; }
        public decimal TahminiMaliyetMax { get; set; }
        public string Aciliyet { get; set; }
        public string Notlar { get; set; }

        public string FormatliCikti()
        {
            if (!Basarili)
                return $"❌ Hata: {HataMesaji}";

            var sb = new StringBuilder();
            sb.AppendLine("═══════════════════════════════════════════");
            sb.AppendLine("🔍 ARIZA ANALİZ SONUCU");
            sb.AppendLine("═══════════════════════════════════════════");
            sb.AppendLine();

            sb.AppendLine("📋 OLASI SORUNLAR:");
            sb.AppendLine("───────────────────────────────────────────");
            foreach (var sorun in OlasıSorunlar.OrderByDescending(s => s.Olasilik))
            {
                var bar = new string('█', sorun.Olasilik / 5);
                sb.AppendLine($"  • {sorun.Sorun}");
                sb.AppendLine($"    [{bar}] %{sorun.Olasilik}");
            }
            sb.AppendLine();

            sb.AppendLine("🔧 ÖNERİLEN İŞLEMLER:");
            sb.AppendLine("───────────────────────────────────────────");
            int i = 1;
            foreach (var islem in OnerilenIslemler)
            {
                sb.AppendLine($"  {i}. {islem}");
                i++;
            }
            sb.AppendLine();

            sb.AppendLine("📊 TAHMİNLER:");
            sb.AppendLine("───────────────────────────────────────────");
            sb.AppendLine($"  ⏱️  Tahmini Süre: {TahminiSure}");
            sb.AppendLine($"  💰 Tahmini Maliyet: {TahminiMaliyetMin:N0} - {TahminiMaliyetMax:N0} TL");
            sb.AppendLine($"  ⚠️  Aciliyet: {Aciliyet}");
            sb.AppendLine();

            if (!string.IsNullOrEmpty(Notlar))
            {
                sb.AppendLine("📝 NOTLAR:");
                sb.AppendLine("───────────────────────────────────────────");
                sb.AppendLine($"  {Notlar}");
            }

            sb.AppendLine("═══════════════════════════════════════════");

            return sb.ToString();
        }
    }

    public class OlasiSorun
    {
        public string Sorun { get; set; }
        public int Olasilik { get; set; }
    }

    public class StokTahminSonucu
    {
        public bool Basarili { get; set; }
        public string HataMesaji { get; set; }
        public List<KritikUrun> KritikUrunler { get; set; }
        public string GenelDegerlendirme { get; set; }
        public List<string> Oneriler { get; set; }
        public string EnCokSatan { get; set; }
        public string EnAzHareket { get; set; }

        public string FormatliCikti()
        {
            if (!Basarili)
                return $"❌ Hata: {HataMesaji}";

            var sb = new StringBuilder();
            sb.AppendLine("═══════════════════════════════════════════");
            sb.AppendLine("📦 STOK TAHMİN RAPORU");
            sb.AppendLine("═══════════════════════════════════════════");
            sb.AppendLine();

            sb.AppendLine("📊 GENEL DEĞERLENDİRME:");
            sb.AppendLine("───────────────────────────────────────────");
            sb.AppendLine($"  {GenelDegerlendirme}");
            sb.AppendLine();

            if (KritikUrunler != null && KritikUrunler.Count > 0)
            {
                sb.AppendLine("🚨 KRİTİK ÜRÜNLER (Stok Uyarısı):");
                sb.AppendLine("───────────────────────────────────────────");
                foreach (var urun in KritikUrunler)
                {
                    sb.AppendLine($"  ⚠️ {urun.UrunAdi}");
                    sb.AppendLine($"     Mevcut: {urun.MevcutStok} adet");
                    sb.AppendLine($"     Tahmini Bitiş: {urun.TahminiBitisGun} gün sonra");
                    sb.AppendLine($"     Önerilen Sipariş: {urun.OnerilenSiparisAdedi} adet");
                    sb.AppendLine();
                }
            }

            sb.AppendLine("📈 SATIŞ ANALİZİ:");
            sb.AppendLine("───────────────────────────────────────────");
            sb.AppendLine($"  🔥 En Çok Satan: {EnCokSatan}");
            sb.AppendLine($"  💤 En Az Hareket: {EnAzHareket}");
            sb.AppendLine();

            if (Oneriler != null && Oneriler.Count > 0)
            {
                sb.AppendLine("💡 ÖNERİLER:");
                sb.AppendLine("───────────────────────────────────────────");
                foreach (var oneri in Oneriler)
                {
                    sb.AppendLine($"  • {oneri}");
                }
            }

            sb.AppendLine("═══════════════════════════════════════════");

            return sb.ToString();
        }
    }

    public class KritikUrun
    {
        public string UrunAdi { get; set; }
        public int MevcutStok { get; set; }
        public int TahminiBitisGun { get; set; }
        public int OnerilenSiparisAdedi { get; set; }
    }

    public class UrunStokBilgisi
    {
        public string UrunAdi { get; set; }
        public string Marka { get; set; }
        public int MevcutStok { get; set; }
        public int Son30GunSatis { get; set; }
    }

    #endregion
}
