namespace YMH219_Chatbot
{
    public class ChatCevabi
    {
        public bool Basarili { get; private set; }
        public bool Iptal { get; private set; }
        public string Metin { get; private set; } = "";
        public string Hata { get; private set; } = "";
        public TimeSpan Sure { get; private set; }

        public static ChatCevabi Basari(string metin, TimeSpan sure, bool yarimKaldi = false)
        {
            return new ChatCevabi { Basarili = true, Metin = metin, Sure = sure, Iptal = yarimKaldi };
        }

        public static ChatCevabi Hatali(string hata)
        {
            return new ChatCevabi { Basarili = false, Hata = hata };
        }

        public static ChatCevabi Durduruldu()
        {
            return new ChatCevabi { Basarili = false, Iptal = true, Hata = "Yanıt durduruldu." };
        }
    }
}