using System.Diagnostics;
using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;

namespace YMH219_Chatbot
{
    public class ChatServisi : IDisposable
    {
        public const string VarsayilanAdres = "http://localhost:11434";
        public const string VarsayilanModel = "qwen2.5:3b";

        private readonly HttpClient istemci;

        public KonusmaGecmisi Gecmis { get; } = new KonusmaGecmisi();
        public string Model { get; set; } = VarsayilanModel;
        public bool Mesgul { get; private set; }
        public string SonHata { get; private set; } = "";

        public ChatServisi(string adres = VarsayilanAdres)
        {
            istemci = new HttpClient
            {
                BaseAddress = new Uri(adres),
                Timeout = TimeSpan.FromMinutes(3)
            };
        }

        // Ollama'daki yüklü modelleri getirir; erişilemezse null döner
        public async Task<List<string>?> ModelleriGetirAsync()
        {
            try
            {
                using var zamanAsimi = new CancellationTokenSource(TimeSpan.FromSeconds(5));
                OllamaModelListesi? liste =
                    await istemci.GetFromJsonAsync<OllamaModelListesi>("/api/tags", zamanAsimi.Token);
                SonHata = "";
                return liste?.Models.Select(m => m.Name).OrderBy(a => a).ToList() ?? new List<string>();
            }
            catch (Exception ex)
            {
                SonHata = HataAciklamasi(ex);
                return null;
            }
        }

        // Mesajı geçmişle birlikte modele gönderir; yanıt parça parça (stream) gelir
        public async Task<ChatCevabi> MesajGonderAsync(string metin, IProgress<string>? parcaBildir, CancellationToken iptal)
        {
            metin = metin.Trim();
            if (metin.Length == 0)
                return ChatCevabi.Hatali("Boş mesaj gönderilemez.");
            if (Mesgul)
                return ChatCevabi.Hatali("Önceki yanıt hâlâ bekleniyor.");

            Mesgul = true;
            Gecmis.Ekle(MesajRolleri.Kullanici, metin);
            var yanit = new StringBuilder();
            var kronometre = Stopwatch.StartNew();

            try
            {
                var govde = new OllamaChatIstegi
                {
                    Model = Model,
                    Messages = Gecmis.ModeleGidecekMesajlar(),
                    Stream = true
                };

                using var istek = new HttpRequestMessage(HttpMethod.Post, "/api/chat")
                {
                    Content = JsonContent.Create(govde)
                };

                using HttpResponseMessage cevap =
                    await istemci.SendAsync(istek, HttpCompletionOption.ResponseHeadersRead, iptal);

                if (!cevap.IsSuccessStatusCode)
                {
                    string hataGovdesi = await cevap.Content.ReadAsStringAsync(iptal);
                    Gecmis.SonuncuyuSil();
                    return ChatCevabi.Hatali(SunucuHatasi(cevap.StatusCode, hataGovdesi));
                }

                using Stream akis = await cevap.Content.ReadAsStreamAsync(iptal);
                using var okuyucu = new StreamReader(akis, Encoding.UTF8);

                string? satir;
                while ((satir = await okuyucu.ReadLineAsync(iptal)) != null)
                {
                    if (string.IsNullOrWhiteSpace(satir))
                        continue;

                    OllamaChatParcasi? parca = JsonSerializer.Deserialize<OllamaChatParcasi>(satir);
                    if (parca == null)
                        continue;

                    if (!string.IsNullOrEmpty(parca.Error))
                        throw new InvalidOperationException(parca.Error);

                    string icerik = parca.Message?.Content ?? "";
                    if (icerik.Length > 0)
                    {
                        yanit.Append(icerik);
                        parcaBildir?.Report(icerik);
                    }

                    if (parca.Done)
                        break;
                }

                kronometre.Stop();
                string tamYanit = yanit.ToString().Trim();
                if (tamYanit.Length == 0)
                {
                    Gecmis.SonuncuyuSil();
                    return ChatCevabi.Hatali("Model boş bir yanıt döndürdü.");
                }

                Gecmis.Ekle(MesajRolleri.Asistan, tamYanit);
                return ChatCevabi.Basari(tamYanit, kronometre.Elapsed);
            }
            catch (OperationCanceledException) when (iptal.IsCancellationRequested)
            {
                // Kullanıcı "Durdur"a bastı
                kronometre.Stop();
                string kismiYanit = yanit.ToString().Trim();
                if (kismiYanit.Length > 0)
                {
                    Gecmis.Ekle(MesajRolleri.Asistan, kismiYanit + " …");
                    return ChatCevabi.Basari(kismiYanit, kronometre.Elapsed, true);
                }
                Gecmis.SonuncuyuSil();
                return ChatCevabi.Durduruldu();
            }
            catch (Exception ex)
            {
                Gecmis.SonuncuyuSil();
                return ChatCevabi.Hatali(HataAciklamasi(ex));
            }
            finally
            {
                Mesgul = false;
            }
        }

        private string SunucuHatasi(HttpStatusCode kod, string govde)
        {
            if (kod == HttpStatusCode.NotFound)
                return $"'{Model}' modeli bulunamadı. Komut isteminde şunu çalıştır: ollama pull {Model}";

            string ayrinti = govde;
            try
            {
                using JsonDocument belge = JsonDocument.Parse(govde);
                if (belge.RootElement.TryGetProperty("error", out JsonElement hata))
                    ayrinti = hata.GetString() ?? govde;
            }
            catch (JsonException) { }

            return $"Sunucu hatası ({(int)kod}): {ayrinti}";
        }

        public static string HataAciklamasi(Exception ex)
        {
            return ex switch
            {
                HttpRequestException =>
                    "Ollama'ya bağlanılamadı. Ollama uygulamasının açık olduğundan emin ol " +
                    "(sağ alttaki simge) veya komut isteminde 'ollama serve' çalıştır.",
                TaskCanceledException =>
                    "Model zamanında yanıt vermedi (zaman aşımı). Tekrar dene veya daha küçük bir model seç.",
                JsonException =>
                    "Sunucudan gelen yanıt okunamadı (geçersiz JSON).",
                InvalidOperationException =>
                    "Model hatası: " + ex.Message,
                _ =>
                    "Beklenmeyen hata: " + ex.Message
            };
        }

        public void Dispose()
        {
            istemci.Dispose();
        }
    }
}