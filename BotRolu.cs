namespace YMH219_Chatbot
{
    public class BotRolu
    {
        public string Ad { get; }
        public string Talimat { get; }

        public BotRolu(string ad, string talimat)
        {
            Ad = ad;
            Talimat = talimat;
        }

        public override string ToString() => Ad;
    }

    public static class BotRolleri
    {
        public static readonly List<BotRolu> Liste = new()
        {
            new BotRolu("Ders asistanı (NTP / C#)",
                "Sen Nesne Tabanlı Programlama (YMH 219) dersi için bir ders asistanısın. " +
                "Öğrencilere C#, .NET ve Windows Forms konularında yardım et. " +
                "Her zaman Türkçe, kısa ve anlaşılır cevap ver. Gerekirse küçük C# kod örnekleri kullan."),
            new BotRolu("Genel asistan",
                "Sen yardımsever bir asistansın. Her zaman Türkçe ve kibar cevap ver."),
            new BotRolu("İngilizce pratik",
                "You are a friendly English teacher. Reply in simple English. " +
                "If the user makes a mistake, gently correct it first, then continue the conversation."),
            new BotRolu("Kısa cevap",
                "Sen kısa cevap veren bir asistansın. Her zaman Türkçe ve en fazla iki cümle ile cevap ver."),
            new BotRolu("Özel (kendin yaz)", "")
        };
    }
}