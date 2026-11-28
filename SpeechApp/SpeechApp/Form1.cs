using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace SpeechApp
{
    public partial class Form1 : Form
    {
        private readonly MetinOkuyucu okuyucu = new MetinOkuyucu();
        private readonly KonusmaTaniyici taniyici = new KonusmaTaniyici();

        private readonly TextBox txtOkunacak = MetinKutusu();
        private readonly Button btnOku = Dugme("Başlat");
        private readonly Button btnDuraklat = Dugme("Duraklat");
        private readonly Button btnOkumaDurdur = Dugme("Durdur");
        private readonly Button btnOkumaTemizle = Dugme("Temizle");

        private readonly TextBox txtTaninan = MetinKutusu();
        private readonly Button btnDinle = Dugme("Dinlemeyi Başlat");
        private readonly Button btnDinlemeDurdur = Dugme("Durdur");
        private readonly Button btnDinlemeTemizle = Dugme("Temizle");

        private readonly Label lblDurum = new Label
        { Dock = DockStyle.Bottom, AutoSize = true, Padding = new Padding(8), Text = "Hazır" };
        private bool duraklatildi;

        public Form1()
        {
            InitializeComponent();
            Text = "Konuşma Uygulaması";
            ClientSize = new Size(800, 500);

            var sekmeler = new TabControl { Dock = DockStyle.Fill };
            sekmeler.TabPages.Add(Sayfa("Metinden Sese", txtOkunacak,
                btnOku, btnDuraklat, btnOkumaDurdur, btnOkumaTemizle));
            sekmeler.TabPages.Add(Sayfa("Sesten Metne", txtTaninan,
                btnDinle, btnDinlemeDurdur, btnDinlemeTemizle));
            Controls.Add(sekmeler);
            Controls.Add(lblDurum);

            btnOku.Click += btnOku_Click;
            btnDuraklat.Click += btnDuraklat_Click;
            btnOkumaDurdur.Click += (s, e) => OkumayiBitir("Okuma durduruldu.");
            btnOkumaTemizle.Click += (s, e) =>
            {
                OkumayiBitir("Metin temizlendi.");
                txtOkunacak.Clear();
            };
            btnDinle.Click += btnDinle_Click;
            btnDinlemeDurdur.Click += (s, e) => taniyici.Durdur();
            btnDinlemeTemizle.Click += (s, e) => txtTaninan.Clear();

            okuyucu.Bitti += () => Arayuzde(() => OkumayiBitir("Okuma tamamlandı."));
            okuyucu.Hata += m => Arayuzde(() =>
            {
                OkumayiBitir("Okuma hatası.");
                MessageBox.Show("Ses çalınamadı: " + m);
            });
            taniyici.MetinTanindi += m => Arayuzde(() =>
                txtTaninan.AppendText($"[{DateTime.Now:HH:mm:ss}] {m}{Environment.NewLine}"));
            taniyici.Durdu += hata => Arayuzde(() =>
            {
                DinlemeDurumu(false);
                if (hata != null)
                    MessageBox.Show("Mikrofon hatası: " + hata.Message);
            });
            FormClosing += (s, e) =>
            {
                okuyucu.Durdur();
                if (btnDinlemeDurdur.Enabled)
                    taniyici.Durdur();
            };

            OkumayiBitir("Hazır");
            btnDinlemeDurdur.Enabled = false;
        }

        private static Button Dugme(string yazi) => new Button { Text = yazi, AutoSize = true };

        private static TextBox MetinKutusu() => new TextBox
        { Multiline = true, Dock = DockStyle.Fill, ScrollBars = ScrollBars.Vertical };

        private static TabPage Sayfa(string baslik, TextBox kutu, params Button[] dugmeler)
        {
            var sayfa = new TabPage(baslik);
            var panel = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true };
            panel.Controls.AddRange(dugmeler);
            sayfa.Controls.Add(kutu);
            sayfa.Controls.Add(panel);
            return sayfa;
        }

        private void Arayuzde(Action islem)
        {
            if (!IsDisposed && IsHandleCreated)
                BeginInvoke(islem);
        }

        private async void btnOku_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtOkunacak.Text))
            {
                MessageBox.Show("Okunacak metni yazın.");
                return;
            }

            btnOku.Enabled = false;
            try
            {
                await okuyucu.OkuAsync(txtOkunacak.Text);
                btnDuraklat.Enabled = true;
                btnOkumaDurdur.Enabled = true;
                lblDurum.Text = "● Metin okunuyor";
            }
            catch (Exception ex)
            {
                OkumayiBitir("Okuma hatası.");
                MessageBox.Show("Konuşma servisine erişilemedi: " + ex.Message);
            }
        }

        private void btnDuraklat_Click(object? sender, EventArgs e)
        {
            duraklatildi = !duraklatildi;
            if (duraklatildi)
                okuyucu.Duraklat();
            else
                okuyucu.DevamEt();

            btnDuraklat.Text = duraklatildi ? "Devam Et" : "Duraklat";
            lblDurum.Text = duraklatildi ? "Okuma duraklatıldı" : "● Metin okunuyor";
        }

        private void OkumayiBitir(string durum)
        {
            okuyucu.Durdur();
            duraklatildi = false;
            btnDuraklat.Text = "Duraklat";
            btnOku.Enabled = true;
            btnDuraklat.Enabled = false;
            btnOkumaDurdur.Enabled = false;
            lblDurum.Text = durum;
        }

        private void btnDinle_Click(object? sender, EventArgs e)
        {
            try
            {
                if (!taniyici.ModelHazir)
                {
                    using var pencere = new FolderBrowserDialog
                    { Description = "vosk-model-small-tr-0.3 klasörünü seçin", UseDescriptionForTitle = true };
                    if (pencere.ShowDialog() != DialogResult.OK)
                        return;
                    taniyici.ModelYukle(pencere.SelectedPath);
                }

                taniyici.Baslat();
                DinlemeDurumu(true);
            }
            catch (Exception ex)
            {
                DinlemeDurumu(false);
                MessageBox.Show("Dinleme başlatılamadı: " + ex.Message);
            }
        }

        private void DinlemeDurumu(bool dinliyor)
        {
            btnDinle.Enabled = !dinliyor;
            btnDinlemeDurdur.Enabled = dinliyor;
            lblDurum.Text = dinliyor ? "● Mikrofon dinleniyor, konuşun" : "Dinleme durdu";
        }
    }
}