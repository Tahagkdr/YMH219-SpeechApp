# YMH219-SpeechApp

Metni sese ve konuşmayı metne çeviren bir Windows Forms uygulamasıdır.

## Kullanılan Teknolojiler / NuGet Paketleri

- C# / .NET (Windows Forms)
- Windows.Media.SpeechSynthesis (metinden sese)
- Vosk 0.3.38 (sesten metne, internetsiz)
- NAudio 2.2.1 (mikrofon kaydı)

## Kurulum ve Çalıştırma

1. `git clone https://github.com/Tahagkdr/YMH219-SpeechApp.git`
2. https://alphacephei.com/vosk/models/vosk-model-small-tr-0.3.zip adresinden Türkçe modeli indirip bir klasöre ayıklayın.
3. `SpeechApp` klasöründeki çözüm dosyasını Visual Studio ile açın ve `F5` tuşuna basın.
4. İlk dinlemede, içinde `am` klasörü bulunan model klasörünü seçin.

## Temel Özellikler

- Metni sesli okutma, duraklatma, durdurma ve temizleme
- Mikrofondan alınan konuşmayı zaman damgasıyla metne aktarma
- Aktif işlemi gösteren durum çubuğu
- Model, mikrofon ve ses hatalarında kullanıcıya bilgi verme

## Ekran Görüntüleri

![Metinden sese](ekran1.png)

![Sesten metne](ekran2.png)

## Bilinen Sınırlamalar / Geliştirme Notları

- Küçük Türkçe model kullanıldığı için tanıma hataları olabilir.
- Türkçe okuma için Windows'ta Türkçe ses paketi kurulu olmalıdır.
- Model depoya dahil değildir, ayrıca indirilmelidir.

## Öğrenci

- **Ad Soyad:** Muhammed Taha Gökdere
- **Öğrenci Numarası:** 250541092