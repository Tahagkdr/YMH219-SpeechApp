using System;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using NAudio.Wave;
using Vosk;
using Windows.Media.Core;
using Windows.Media.Playback;
using Windows.Media.SpeechSynthesis;

namespace SpeechApp
{
    // Metni sese çevirir
    public class MetinOkuyucu
    {
        private readonly SpeechSynthesizer sentez = new SpeechSynthesizer();
        private readonly MediaPlayer oynatici = new MediaPlayer();
        private SpeechSynthesisStream? akis;

        public event Action? Bitti;
        public event Action<string>? Hata;

        public MetinOkuyucu()
        {
            var turkce = SpeechSynthesizer.AllVoices
                .FirstOrDefault(v => v.Language.StartsWith("tr"));
            if (turkce != null)
                sentez.Voice = turkce;

            oynatici.MediaEnded += (s, e) => Bitti?.Invoke();
            oynatici.MediaFailed += (s, e) => Hata?.Invoke(e.ErrorMessage);
        }

        public async Task OkuAsync(string metin)
        {
            Durdur();
            akis = await sentez.SynthesizeTextToStreamAsync(metin);
            oynatici.Source = MediaSource.CreateFromStream(akis, akis.ContentType);
            oynatici.Play();
        }

        public void Duraklat() => oynatici.Pause();
        public void DevamEt() => oynatici.Play();

        public void Durdur()
        {
            oynatici.Pause();
            oynatici.Source = null;
            akis?.Dispose();
            akis = null;
        }
    }

    // Mikrofondan gelen konuşmayı metne çevirir
    public class KonusmaTaniyici
    {
        private Model? model;
        private VoskRecognizer? tanima;
        private WaveInEvent? mikrofon;

        public event Action<string>? MetinTanindi;
        public event Action<Exception?>? Durdu;
        public bool ModelHazir => model != null;

        public void ModelYukle(string klasor)
        {
            if (!File.Exists(Path.Combine(klasor, "am", "final.mdl")) &&
                !File.Exists(Path.Combine(klasor, "final.mdl")))
                throw new DirectoryNotFoundException("Seçilen klasörde Vosk modeli bulunamadı.");

            model = new Model(klasor);
        }

        public void Baslat()
        {
            if (model == null)
                throw new InvalidOperationException("Önce model yüklenmeli.");

            tanima = new VoskRecognizer(model, 16000f);
            mikrofon = new WaveInEvent { WaveFormat = new WaveFormat(16000, 16, 1) };

            mikrofon.DataAvailable += (s, e) =>
            {
                if (tanima.AcceptWaveform(e.Buffer, e.BytesRecorded))
                    Yayinla(tanima.Result());
            };

            mikrofon.RecordingStopped += (s, e) =>
            {
                if (e.Exception == null)
                    Yayinla(tanima.FinalResult());

                mikrofon.Dispose();
                tanima.Dispose();
                Durdu?.Invoke(e.Exception);
            };

            mikrofon.StartRecording();
        }

        public void Durdur() => mikrofon?.StopRecording();

        private void Yayinla(string json)
        {
            using JsonDocument belge = JsonDocument.Parse(json);
            string? metin = belge.RootElement.GetProperty("text").GetString();

            if (!string.IsNullOrWhiteSpace(metin))
                MetinTanindi?.Invoke(metin);
        }
    }
}