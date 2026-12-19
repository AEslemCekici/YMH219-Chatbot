namespace YMH219_Chatbot
{
    public static class MesajRolleri
    {
        public const string Sistem = "system";
        public const string Kullanici = "user";
        public const string Asistan = "assistant";
    }

    public class Mesaj
    {
        public string Rol { get; set; } = MesajRolleri.Kullanici;
        public string Icerik { get; set; } = "";
        public DateTime Zaman { get; set; } = DateTime.Now;

        public Mesaj() { }

        public Mesaj(string rol, string icerik)
        {
            Rol = rol;
            Icerik = icerik;
            Zaman = DateTime.Now;
        }
    }
}