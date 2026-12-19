# 🤖 YMH219-Chatbot — LLM ile Sohbet Botu

![.NET](https://img.shields.io/badge/.NET-10-512BD4?logo=dotnet&logoColor=white)
![C#](https://img.shields.io/badge/C%23-WinForms-239120?logo=csharp&logoColor=white)
![Windows Forms](https://img.shields.io/badge/UI-Windows%20Forms-0078D6?logo=windows&logoColor=white)
![Ollama](https://img.shields.io/badge/LLM-Ollama%20(yerel)-000000?logo=ollama&logoColor=white)
![Model](https://img.shields.io/badge/Model-qwen2.5%3A3b-7C3AED)
![API anahtarı](https://img.shields.io/badge/API%20anahtar%C4%B1-gerekmez-22C55E)

Bilgisayarda **yerel olarak çalışan bir büyük dil modeline (LLM)** bağlanıp kullanıcıyla sohbet eden bir Windows Forms uygulaması. Konuşma geçmişini tutarak bağlamı korur, yanıtı kelime kelime (stream) gösterir ve tüm sohbet mantığını `ChatServisi` sınıfında kapsüller.

> Nesne Tabanlı Programlama (YMH 219) — Ek Uygulama Ödevi: *Chatbot with LLMs*

---

## 📸 Ekran Görüntüleri

| 💬 Sohbet (ders asistanı rolü) | ⚠️ Ollama kapalıyken hata mesajı |
|:---:|:---:|
| <img src="screenshots/sohbet.png" width="430"> | <img src="screenshots/hata-mesaji.png" width="430"> |

| 🗑️ Geçmişi temizleme onayı |
|:---:|
| <img src="screenshots/temizleme-onayi.png" width="430"> |

---

## 🧠 Model Tercihi

| | |
|---|---|
| **Çalışma şekli** | Yerel model — **Ollama** (ücretsiz, internet ve API anahtarı gerekmez) |
| **Varsayılan model** | `qwen2.5:3b` (~1,9 GB) |
| **Uç nokta** | `POST http://localhost:11434/api/chat` (sohbet), `GET /api/tags` (model listesi) |
| **Diğer modeller** | Ollama'ya indirilen her model uygulamadaki listeden seçilebilir |

Bulut API kullanılmadığı için repoda hiçbir API anahtarı bulunmaz.

---

## ✨ Özellikler

**Asgari gereksinimler**
- 💬 Mesaj yazıp gönderme (Gönder düğmesi veya **Enter**; **Shift+Enter** yeni satır), yanıtın sohbet alanında görünmesi
- 🧵 **Konuşma geçmişi** — önceki mesajlar her istekle modele gönderilir, bot bağlamı hatırlar (son 20 mesaj)
- ⚡ **async/await** ile istek — arayüz donmaz; yanıt **parça parça (stream)** ekrana yazılır
- 🛡️ **Hata yönetimi** — Ollama kapalıysa, model yüklü değilse, zaman aşımında veya hatalı JSON'da anlaşılır mesaj; uygulama çökmez
- 🧩 Sohbet mantığı ayrı **`ChatServisi`** sınıfında kapsüllenmiştir

**İsteğe bağlı geliştirmeler (4/4)**
- 🎭 **Sistem talimatı / rol** — Ders asistanı (NTP / C#), Genel asistan, İngilizce pratik, Kısa cevap veya kendi yazdığın talimat
- 💾 **Sohbeti dosyaya kaydetme / açma** (JSON) — açılan sohbet kaldığı yerden devam eder
- 🔀 **Model seçme** — Ollama'daki yüklü modeller listelenir, ↻ ile yenilenir
- 🗑️ **Geçmişi temizleme** — düğme (onaylı) veya sohbete **`/temizle`** komutu

**Kullanıcı deneyimi**
- 🟢 Durum rozeti: *Ollama bağlı / kapalı / Düşünüyor… / Yazıyor… (saniye sayacı)*
- ⏹️ Yanıt beklerken **Durdur** düğmesi (CancellationToken)
- ⏱️ Her yanıtın süresi, mesaj sayısı ve bağlam bilgisi
- 🎨 Modern düz tasarım: gölgeli yuvarlak kartlar, tutarlı renk paleti, ekran ölçeğine (%125 vb.) uyumlu boyut

---

## 🛠️ Kullanılan Teknolojiler

| Teknoloji | Kullanım |
|---|---|
| C# / .NET 10 / Windows Forms | Uygulama ve arayüz |
| `HttpClient` + `System.Net.Http.Json` | Ollama'ya POST isteği, JSON gövde |
| `System.Text.Json` | JSON serileştirme / çözümleme, sohbet dosyası |
| `async/await`, `CancellationToken` | Donmayan arayüz, yanıtı durdurma |
| Ollama | Yerel LLM sunucusu |

**NuGet paketi:** Ek paket yoktur; .NET'in yerleşik kütüphaneleri kullanılmıştır.

---

## 🧱 Proje Yapısı (Nesne Tabanlı Tasarım)

| Dosya | Görev |
|---|---|
| `ChatServisi.cs` | Ollama ile iletişim, mesaj gönderme (stream), model listesi, hata yönetimi |
| `KonusmaGecmisi.cs` | Mesajları `List<Mesaj>` ile tutar, bağlam penceresi, JSON kaydet/aç |
| `Mesaj.cs` | Tek mesaj (rol, içerik, zaman) ve rol sabitleri |
| `ChatCevabi.cs` | İstek sonucu (başarılı / hata / durduruldu, süre) |
| `BotRolu.cs` | Hazır bot rolleri ve sistem talimatları |
| `OllamaModelleri.cs` | API'ye giden/gelen JSON sınıfları |
| `Form1.cs` | Arayüz olayları ve çizim |

---

## 🚀 Kurulum ve Çalıştırma

1. **Ollama'yı kurun:** https://ollama.com/download → Windows sürümünü indirip kurun.
2. **Modeli indirin** (Komut İstemi):

        ollama pull qwen2.5:3b

3. Ollama'nın çalıştığından emin olun (görev çubuğunun sağında lama simgesi). Çalışmıyorsa Başlat menüsünden **Ollama**'yı açın veya:

        ollama serve

4. Depoyu klonlayın:

        git clone https://github.com/AEslemCekici/YMH219-Chatbot.git

5. `YMH219-Chatbot.sln` dosyasını **Visual Studio** ile açın ve **F5** ile çalıştırın.
6. Sağ üstte **● Ollama bağlı** görününce soldan rolü seçip mesaj yazabilirsiniz.

---

## ⚠️ Bilinen Sınırlamalar / Geliştirme Notları

- `qwen2.5:3b` küçük bir modeldir; Türkçede zaman zaman tutarsız cevaplar verebilir. Daha büyük bir model (ör. `gemma3:4b`) indirilip listeden seçilebilir.
- Modele en fazla **son 20 mesaj** gönderilir; çok uzun sohbetlerde en eski mesajlar unutulur.
- Modelin Markdown biçimlendirmesi (ör. `**kalın**`) düz metin olarak görünür.
- İlk mesajda model belleğe yüklendiği için yanıt birkaç saniye gecikebilir; yanıt hızı bilgisayarın donanımına bağlıdır.
- Uygulama, Ollama'nın varsayılan adresi `localhost:11434` üzerinde çalıştığını varsayar.

---

## 👩‍💻 Öğrenci

| Ad Soyad | Öğrenci No |
|---|---|
| Ayşe Eslem Çekici | 250541026 |