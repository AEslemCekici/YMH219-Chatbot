using System.Text.Json.Serialization;

namespace YMH219_Chatbot
{
    // Ollama API'sine giden ve gelen JSON yapıları
    public class OllamaMesaj
    {
        [JsonPropertyName("role")] public string Role { get; set; } = "";
        [JsonPropertyName("content")] public string Content { get; set; } = "";
    }

    public class OllamaChatIstegi
    {
        [JsonPropertyName("model")] public string Model { get; set; } = "";
        [JsonPropertyName("messages")] public List<OllamaMesaj> Messages { get; set; } = new();
        [JsonPropertyName("stream")] public bool Stream { get; set; } = true;
    }

    public class OllamaChatParcasi
    {
        [JsonPropertyName("message")] public OllamaMesaj? Message { get; set; }
        [JsonPropertyName("done")] public bool Done { get; set; }
        [JsonPropertyName("error")] public string? Error { get; set; }
    }

    public class OllamaModelBilgisi
    {
        [JsonPropertyName("name")] public string Name { get; set; } = "";
        [JsonPropertyName("size")] public long Size { get; set; }
    }

    public class OllamaModelListesi
    {
        [JsonPropertyName("models")] public List<OllamaModelBilgisi> Models { get; set; } = new();
    }
}