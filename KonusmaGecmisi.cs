using System.Text.Encodings.Web;
using System.Text.Json;

namespace YMH219_Chatbot
{
    public class SohbetDosyasi
    {
        public string Model { get; set; } = "";
        public string SistemTalimati { get; set; } = "";
        public DateTime KayitZamani { get; set; }
        public List<Mesaj> Mesajlar { get; set; } = new();
    }

    public class KonusmaGecmisi
    {
        // Modele en fazla son 20 mesaj gönderilir (bağlam penceresi)
        public const int BaglamMesajSiniri = 20;

        private readonly List<Mesaj> mesajlar = new();

        private static readonly JsonSerializerOptions secenekler = new()
        {
            WriteIndented = true,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        };

        public string SistemTalimati { get; set; } = "";
        public IReadOnlyList<Mesaj> Mesajlar => mesajlar;
        public int Sayi => mesajlar.Count;
        public int BaglamdakiMesajSayisi => Math.Min(mesajlar.Count, BaglamMesajSiniri);

        public void Ekle(string rol, string icerik)
        {
            mesajlar.Add(new Mesaj(rol, icerik));
        }

        public void SonuncuyuSil()
        {
            if (mesajlar.Count > 0)
                mesajlar.RemoveAt(mesajlar.Count - 1);
        }

        public void Temizle()
        {
            mesajlar.Clear();
        }

        public List<OllamaMesaj> ModeleGidecekMesajlar()
        {
            var liste = new List<OllamaMesaj>();

            if (!string.IsNullOrWhiteSpace(SistemTalimati))
                liste.Add(new OllamaMesaj { Role = MesajRolleri.Sistem, Content = SistemTalimati.Trim() });

            int baslangic = Math.Max(0, mesajlar.Count - BaglamMesajSiniri);
            foreach (Mesaj m in mesajlar.Skip(baslangic))
                liste.Add(new OllamaMesaj { Role = m.Rol, Content = m.Icerik });

            return liste;
        }

        public void DosyayaKaydet(string yol, string model)
        {
            var dosya = new SohbetDosyasi
            {
                Model = model,
                SistemTalimati = SistemTalimati,
                KayitZamani = DateTime.Now,
                Mesajlar = mesajlar.ToList()
            };
            File.WriteAllText(yol, JsonSerializer.Serialize(dosya, secenekler));
        }

        public SohbetDosyasi DosyadanYukle(string yol)
        {
            string json = File.ReadAllText(yol);
            SohbetDosyasi? dosya = JsonSerializer.Deserialize<SohbetDosyasi>(json);

            if (dosya == null || dosya.Mesajlar == null)
                throw new InvalidDataException("Dosya geçerli bir sohbet kaydı değil.");

            mesajlar.Clear();
            foreach (Mesaj m in dosya.Mesajlar)
            {
                if (m.Rol == MesajRolleri.Kullanici || m.Rol == MesajRolleri.Asistan)
                    mesajlar.Add(m);
            }
            SistemTalimati = dosya.SistemTalimati ?? "";
            return dosya;
        }
    }
}