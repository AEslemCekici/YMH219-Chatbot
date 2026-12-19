using System.Diagnostics;
using System.Drawing.Drawing2D;
using System.Text.Json;

namespace YMH219_Chatbot
{
    public partial class Form1 : Form
    {
        // Renk paleti
        private readonly Color renkVurgu = Color.FromArgb(79, 70, 229);
        private readonly Color renkMor = Color.FromArgb(124, 58, 237);
        private readonly Color renkYazi = Color.FromArgb(17, 24, 39);
        private readonly Color renkSoluk = Color.FromArgb(107, 114, 128);
        private readonly Color renkAsistan = Color.FromArgb(13, 148, 136);
        private readonly Color renkKullaniciZemin = Color.FromArgb(238, 242, 255);
        private readonly Color renkHata = Color.FromArgb(185, 28, 28);

        // Sohbet alanı yazı tipleri
        private readonly Font fontNormal = new Font("Segoe UI", 10.5f);
        private readonly Font fontKalin = new Font("Segoe UI", 11f, FontStyle.Bold);
        private readonly Font fontBaslik = new Font("Segoe UI", 8.5f, FontStyle.Bold);
        private readonly Font fontKucuk = new Font("Segoe UI", 8.5f);
        private readonly Font fontItalik = new Font("Segoe UI", 9.5f, FontStyle.Italic);

        private readonly ChatServisi servis = new ChatServisi();
        private readonly System.Windows.Forms.Timer sayac = new System.Windows.Forms.Timer { Interval = 1000 };
        private readonly Stopwatch beklemeSuresi = new Stopwatch();
        private CancellationTokenSource? iptalKaynagi;
        private string beklemeAsamasi = "Düşünüyor…";
        private TimeSpan? sonYanitSuresi;

        public Form1()
        {
            InitializeComponent();
            DoubleBuffered = true;

            Load += Form1_Load;
            Paint += Form1_Paint;
            Resize += (s, e) => Invalidate();
            FormClosing += Form1_FormClosing;
            sayac.Tick += (s, e) => DurumBekliyor($"● {beklemeAsamasi} {beklemeSuresi.Elapsed.TotalSeconds:0} sn");

            btnGonder.Click += BtnGonder_Click;
            txtMesaj.KeyDown += TxtMesaj_KeyDown;
            btnModelYenile.Click += async (s, e) => await ModelleriYukleAsync();
            cmbModel.SelectedIndexChanged += CmbModel_SelectedIndexChanged;
            cmbRol.SelectedIndexChanged += CmbRol_SelectedIndexChanged;
            btnKaydet.Click += BtnKaydet_Click;
            btnYukle.Click += BtnYukle_Click;
            btnTemizle.Click += (s, e) => GecmisiTemizle(true);
        }

        // ---------------- Açılış ----------------

        private async void Form1_Load(object? sender, EventArgs e)
        {
            // Ekran ölçeğinden bağımsız: form boyutunu kontrollere göre ayarla
            int sag = 0, alt = 0;
            foreach (Control c in Controls)
            {
                sag = Math.Max(sag, c.Right);
                alt = Math.Max(alt, c.Bottom);
            }
            ClientSize = new Size(sag + Olcekle(24), alt + Olcekle(36));
            MinimumSize = Size;

            lblDurum.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            rtbSohbet.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            txtMesaj.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            btnGonder.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;

            cmbRol.Items.AddRange(BotRolleri.Liste.ToArray());
            cmbRol.SelectedIndex = 0;

            HosgeldinYaz();
            BilgiGuncelle();
            ActiveControl = txtMesaj;

            await ModelleriYukleAsync();
        }

        private async Task ModelleriYukleAsync()
        {
            DurumBekliyor("● Bağlanıyor…");
            btnModelYenile.Enabled = false;
            List<string>? modeller = await servis.ModelleriGetirAsync();
            if (IsDisposed) return;
            btnModelYenile.Enabled = true;

            string onceki = cmbModel.SelectedItem?.ToString() ?? servis.Model;
            cmbModel.Items.Clear();

            if (modeller == null)
            {
                cmbModel.Items.Add(servis.Model);
                cmbModel.SelectedIndex = 0;
                DurumKapali();
                SistemNotuYaz(servis.SonHata, renkHata);
                return;
            }

            if (modeller.Count == 0)
            {
                cmbModel.Items.Add(servis.Model);
                SistemNotuYaz($"Ollama açık ama yüklü model yok. Komut isteminde: ollama pull {ChatServisi.VarsayilanModel}", renkHata);
            }
            else
            {
                cmbModel.Items.AddRange(modeller.ToArray());
            }

            int sira = cmbModel.Items.IndexOf(onceki);
            if (sira < 0) sira = cmbModel.Items.IndexOf(ChatServisi.VarsayilanModel);
            cmbModel.SelectedIndex = sira >= 0 ? sira : 0;
            DurumBagli();
        }

        // ---------------- Mesaj gönderme ----------------

        private async void BtnGonder_Click(object? sender, EventArgs e)
        {
            if (servis.Mesgul)
                iptalKaynagi?.Cancel();     // "Durdur"
            else
                await GonderAsync();
        }

        private async void TxtMesaj_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && !e.Shift)
            {
                e.SuppressKeyPress = true;
                if (!servis.Mesgul)
                    await GonderAsync();
            }
        }

        private async Task GonderAsync()
        {
            string metin = txtMesaj.Text.Trim();
            if (metin.Length == 0)
            {
                txtMesaj.Focus();
                return;
            }

            if (metin.Equals("/temizle", StringComparison.OrdinalIgnoreCase))
            {
                txtMesaj.Clear();
                GecmisiTemizle(false);
                return;
            }

            servis.Gecmis.SistemTalimati = txtSistem.Text;
            servis.Model = cmbModel.SelectedItem?.ToString() ?? ChatServisi.VarsayilanModel;

            txtMesaj.Clear();
            KullaniciMesajiYaz(metin, DateTime.Now);
            AsistanBasligiYaz(DateTime.Now);

            MesgulModu(true);
            iptalKaynagi = new CancellationTokenSource();
            var ilerleme = new AnindaIlerleme(parca =>
            {
                beklemeAsamasi = "Yazıyor…";
                Yaz(parca.Replace("\r\n", "\n"), fontNormal, renkYazi);
            });

            ChatCevabi sonuc = await servis.MesajGonderAsync(metin, ilerleme, iptalKaynagi.Token);
            if (IsDisposed) return;

            iptalKaynagi.Dispose();
            iptalKaynagi = null;
            MesgulModu(false);

            if (sonuc.Basarili)
            {
                if (sonuc.Iptal)
                    Yaz("  (durduruldu)", fontItalik, renkSoluk);
                Yaz($"\n{sonuc.Sure.TotalSeconds:0.0} sn\n\n", fontKucuk, renkSoluk);
                sonYanitSuresi = sonuc.Sure;
                DurumBagli();
            }
            else if (sonuc.Iptal)
            {
                Yaz("(yanıt durduruldu)\n\n", fontItalik, renkSoluk);
                DurumBagli();
            }
            else
            {
                Yaz("Hata: ", fontKalin, renkHata);
                Yaz(sonuc.Hata + "\n\n", fontNormal, renkHata);
                if (txtMesaj.TextLength == 0)
                    txtMesaj.Text = metin;   // tekrar gönderebilsin

                List<string>? kontrol = await servis.ModelleriGetirAsync();
                if (IsDisposed) return;
                if (kontrol == null) DurumKapali(); else DurumBagli();
            }

            BilgiGuncelle();
            txtMesaj.Focus();
            txtMesaj.SelectionStart = txtMesaj.TextLength;
        }

        private void MesgulModu(bool mesgul)
        {
            btnGonder.Text = mesgul ? "■  Durdur" : "Gönder";
            btnGonder.BackColor = mesgul ? Color.FromArgb(220, 38, 38) : renkVurgu;

            cmbModel.Enabled = !mesgul;
            btnModelYenile.Enabled = !mesgul;
            cmbRol.Enabled = !mesgul;
            txtSistem.ReadOnly = mesgul;
            btnKaydet.Enabled = !mesgul;
            btnYukle.Enabled = !mesgul;
            btnTemizle.Enabled = !mesgul;

            if (mesgul)
            {
                beklemeAsamasi = "Düşünüyor…";
                beklemeSuresi.Restart();
                DurumBekliyor($"● {beklemeAsamasi}");
                sayac.Start();
            }
            else
            {
                sayac.Stop();
                beklemeSuresi.Stop();
            }
        }

        // ---------------- Model / rol ----------------

        private void CmbModel_SelectedIndexChanged(object? sender, EventArgs e)
        {
            servis.Model = cmbModel.SelectedItem?.ToString() ?? ChatServisi.VarsayilanModel;
            BilgiGuncelle();
        }

        private void CmbRol_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (cmbRol.SelectedItem is BotRolu rol)
            {
                txtSistem.Text = rol.Talimat;
                if (rol.Talimat.Length == 0)
                    txtSistem.Focus();
            }
        }

        private void RolSec(string talimat)
        {
            int sira = BotRolleri.Liste.FindIndex(r => r.Talimat.Length > 0 && r.Talimat == talimat);
            if (sira < 0) sira = BotRolleri.Liste.Count - 1;   // Özel
            cmbRol.SelectedIndex = sira;
            txtSistem.Text = talimat;
        }

        // ---------------- Kaydet / Aç / Temizle ----------------

        private void BtnKaydet_Click(object? sender, EventArgs e)
        {
            if (servis.Gecmis.Sayi == 0)
            {
                MessageBox.Show("Kaydedilecek mesaj yok.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var pencere = new SaveFileDialog
            {
                Title = "Sohbeti kaydet",
                Filter = "Sohbet dosyası (*.json)|*.json",
                FileName = $"sohbet-{DateTime.Now:yyyyMMdd-HHmm}.json",
                InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments)
            };
            if (pencere.ShowDialog(this) != DialogResult.OK) return;

            try
            {
                servis.Gecmis.SistemTalimati = txtSistem.Text;
                servis.Gecmis.DosyayaKaydet(pencere.FileName, servis.Model);
                SistemNotuYaz($"Sohbet kaydedildi: {Path.GetFileName(pencere.FileName)}", renkSoluk);
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                MessageBox.Show("Dosya kaydedilemedi:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnYukle_Click(object? sender, EventArgs e)
        {
            using var pencere = new OpenFileDialog
            {
                Title = "Sohbet aç",
                Filter = "Sohbet dosyası (*.json)|*.json",
                InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments)
            };
            if (pencere.ShowDialog(this) != DialogResult.OK) return;

            try
            {
                SohbetDosyasi dosya = servis.Gecmis.DosyadanYukle(pencere.FileName);
                RolSec(dosya.SistemTalimati);

                int sira = cmbModel.Items.IndexOf(dosya.Model);
                if (sira >= 0) cmbModel.SelectedIndex = sira;

                sonYanitSuresi = null;
                SohbetiYenidenCiz();
                SistemNotuYaz($"'{Path.GetFileName(pencere.FileName)}' yüklendi ({servis.Gecmis.Sayi} mesaj). Bot bu geçmişi hatırlayarak devam eder.", renkSoluk);
                BilgiGuncelle();
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException ||
                                       ex is JsonException || ex is InvalidDataException)
            {
                MessageBox.Show("Dosya açılamadı:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void GecmisiTemizle(bool onaySor)
        {
            if (onaySor && servis.Gecmis.Sayi > 0)
            {
                DialogResult cevap = MessageBox.Show("Konuşma geçmişi silinsin mi?\nBot önceki mesajları unutacak.",
                    "Geçmişi temizle", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (cevap != DialogResult.Yes) return;
            }

            servis.Gecmis.Temizle();
            sonYanitSuresi = null;
            rtbSohbet.Clear();
            HosgeldinYaz();
            SistemNotuYaz("Geçmiş temizlendi. Yeni bir konuşma başladı.", renkSoluk);
            BilgiGuncelle();
        }

        // ---------------- Sohbet alanına yazma ----------------

        private void HosgeldinYaz()
        {
            ParagrafAyarla(HorizontalAlignment.Center, Olcekle(40), Olcekle(40));
            Yaz("Merhaba! Ben yerel bir dil modeliyle çalışan sohbet botuyum.\n", fontKalin, renkYazi);
            Yaz("Soldan rolümü seçebilir, aşağıya mesajını yazabilirsin. Önceki mesajları hatırlarım.\n" +
                "Geçmişi silmek için /temizle yazabilirsin.\n\n", fontKucuk, renkSoluk);
        }

        private void KullaniciMesajiYaz(string metin, DateTime zaman)
        {
            ParagrafAyarla(HorizontalAlignment.Right, Olcekle(120), 0);
            Yaz($"Sen · {zaman:HH:mm}\n", fontBaslik, renkVurgu);
            Yaz(" " + metin.Replace("\r\n", "\n") + " ", fontNormal, renkYazi, renkKullaniciZemin);
            Yaz("\n\n", fontNormal, renkYazi);
        }

        private void AsistanBasligiYaz(DateTime zaman)
        {
            ParagrafAyarla(HorizontalAlignment.Left, 0, Olcekle(80));
            Yaz($"Asistan · {zaman:HH:mm}\n", fontBaslik, renkAsistan);
        }

        private void SohbetiYenidenCiz()
        {
            rtbSohbet.Clear();
            foreach (Mesaj m in servis.Gecmis.Mesajlar)
            {
                if (m.Rol == MesajRolleri.Kullanici)
                {
                    KullaniciMesajiYaz(m.Icerik, m.Zaman);
                }
                else
                {
                    AsistanBasligiYaz(m.Zaman);
                    Yaz(m.Icerik.Replace("\r\n", "\n") + "\n\n", fontNormal, renkYazi);
                }
            }
        }

        private void SistemNotuYaz(string metin, Color renk)
        {
            ParagrafAyarla(HorizontalAlignment.Center, Olcekle(40), Olcekle(40));
            Yaz(metin + "\n\n", fontItalik, renk);
        }

        private void ParagrafAyarla(HorizontalAlignment hiza, int solGirinti, int sagGirinti)
        {
            rtbSohbet.Select(rtbSohbet.TextLength, 0);
            rtbSohbet.SelectionAlignment = hiza;
            rtbSohbet.SelectionIndent = solGirinti;
            rtbSohbet.SelectionRightIndent = sagGirinti;
        }

        private void Yaz(string metin, Font font, Color renk, Color? zemin = null)
        {
            rtbSohbet.Select(rtbSohbet.TextLength, 0);
            rtbSohbet.SelectionFont = font;
            rtbSohbet.SelectionColor = renk;
            rtbSohbet.SelectionBackColor = zemin ?? Color.White;
            rtbSohbet.SelectedText = metin;
            rtbSohbet.SelectionStart = rtbSohbet.TextLength;
            rtbSohbet.ScrollToCaret();
        }

        // ---------------- Durum ve bilgi ----------------

        private void BilgiGuncelle()
        {
            string bilgi = $"{servis.Gecmis.Sayi} mesaj · bağlam: son {servis.Gecmis.BaglamdakiMesajSayisi} mesaj";
            if (sonYanitSuresi != null)
                bilgi += $"\nSon yanıt: {sonYanitSuresi.Value.TotalSeconds:0.0} sn";
            lblBilgi.Text = bilgi;
        }

        private void DurumBagli() => DurumGoster("● Ollama bağlı", Color.FromArgb(220, 252, 231), Color.FromArgb(21, 128, 61));
        private void DurumKapali() => DurumGoster("● Ollama kapalı", Color.FromArgb(254, 226, 226), renkHata);
        private void DurumBekliyor(string metin) => DurumGoster(metin, Color.FromArgb(254, 243, 199), Color.FromArgb(146, 64, 14));

        private void DurumGoster(string metin, Color zemin, Color yazi)
        {
            lblDurum.Text = metin;
            lblDurum.BackColor = zemin;
            lblDurum.ForeColor = yazi;
        }

        // ---------------- Çizim (kartlar ve logo) ----------------

        private void Form1_Paint(object? sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            int p = Olcekle(16);

            Rectangle logo = new Rectangle(Olcekle(24), lblBaslik.Top + Olcekle(4), Olcekle(44), Olcekle(44));
            using (var firca = new LinearGradientBrush(logo, renkVurgu, renkMor, 45f))
                g.FillEllipse(firca, logo);
            using (var font = new Font("Segoe UI", 12f, FontStyle.Bold))
                TextRenderer.DrawText(g, "AI", font, logo, Color.White,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);

            Rectangle solKart = Rectangle.FromLTRB(lblModel.Left - p, lblModel.Top - p, btnTemizle.Right + p, btnTemizle.Bottom + p);
            Rectangle sohbetKart = Rectangle.FromLTRB(rtbSohbet.Left - p, rtbSohbet.Top - p, rtbSohbet.Right + p, rtbSohbet.Bottom + p);
            Rectangle girisKart = Rectangle.FromLTRB(txtMesaj.Left - p, btnGonder.Top - Olcekle(12), btnGonder.Right + p, btnGonder.Bottom + Olcekle(12));

            KartCiz(g, solKart);
            KartCiz(g, sohbetKart);
            KartCiz(g, girisKart);
        }

        private void KartCiz(Graphics g, Rectangle r)
        {
            int yaricap = Olcekle(14);

            using (GraphicsPath golge = YuvarlakDortgen(new Rectangle(r.X, r.Y + Olcekle(3), r.Width, r.Height), yaricap))
            using (var golgeFirca = new SolidBrush(Color.FromArgb(18, 17, 24, 39)))
                g.FillPath(golgeFirca, golge);

            using (GraphicsPath yol = YuvarlakDortgen(r, yaricap))
            using (var kalem = new Pen(Color.FromArgb(229, 231, 235)))
            {
                g.FillPath(Brushes.White, yol);
                g.DrawPath(kalem, yol);
            }
        }

        private static GraphicsPath YuvarlakDortgen(Rectangle r, int yaricap)
        {
            int d = yaricap * 2;
            var yol = new GraphicsPath();
            yol.AddArc(r.X, r.Y, d, d, 180, 90);
            yol.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            yol.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            yol.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            yol.CloseFigure();
            return yol;
        }

        private int Olcekle(int deger) => (int)Math.Round(deger * DeviceDpi / 96.0);

        // ---------------- Kapanış ----------------

        private void Form1_FormClosing(object? sender, FormClosingEventArgs e)
        {
            iptalKaynagi?.Cancel();
            sayac.Stop();
        }

        // Yanıt parçalarını beklemeden (aynı iş parçacığında) arayüze yazar
        private sealed class AnindaIlerleme : IProgress<string>
        {
            private readonly Action<string> eylem;
            public AnindaIlerleme(Action<string> eylem) { this.eylem = eylem; }
            public void Report(string deger) => eylem(deger);
        }
    }
}