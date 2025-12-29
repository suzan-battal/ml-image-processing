# El Yazısı Rakam Tanıma Projesi

**Handwritten Digit Recognition with ML.NET**

Bu proje, C# WinForms kullanarak el yazısı rakamları tanıyan bir makine öğrenmesi uygulamasıdır.

## 🎯 Özellikler

- Çizim alanında rakam çizme (0-9)
- Görüntü işleme (grayscale, normalizasyon, yeniden boyutlandırma)
- ML.NET ile rakam tanıma
- Tahmin sonuçlarını gösterme
- Matematiksel görüntü işleme algoritmaları

## 🏗️ Mimari

### 1️⃣ Model Katmanı
- `DigitData.cs` - Giriş verisi için model
- `DigitPrediction.cs` - Tahmin sonuçları için model

### 2️⃣ Servis Katmanı
- `ImageProcessor.cs` - Görüntü işleme (resize, grayscale, normalizasyon)
- `DigitRecognitionService.cs` - ML.NET ile tahmin yapma

### 3️⃣ UI Katmanı
- `MainForm.cs` - WinForms arayüzü (çizim alanı, butonlar, sonuç gösterimi)

## 🔧 Kullanılan Teknolojiler

- C# .NET 6.0+
- Windows Forms
- ML.NET
- System.Drawing (görüntü işleme)

## 📊 Matematiksel İşlemler

1. **Grayscale Dönüşümü**
   ```
   Gray = 0.299*R + 0.587*G + 0.114*B
   ```

2. **Normalizasyon**
   ```
   normalized_pixel = pixel_value / 255.0
   ```

3. **Bicubic Interpolation** (yeniden boyutlandırma için)

## 🚀 Nasıl Çalıştırılır

1. Projeyi Visual Studio'da aç
2. NuGet'ten ML.NET paketlerini yükle:
   ```
   Microsoft.ML
   Microsoft.ML.Vision
   ```
3. F5 ile çalıştır
4. Çizim alanında rakam çiz
5. "Tanı" butonuna bas
6. Sonucu gör!

## 📝 Örnek Kullanım

```csharp
// Görüntü işleme
var processor = new ImageProcessor();
float[] pixels = processor.ProcessImage(bitmap);

// Tahmin
var service = new DigitRecognitionService();
var result = service.Predict(pixels);
```

## 📌 Notlar

- Model MNIST dataset ile eğitilmiş
- 28x28 piksel görüntüler kullanılır
- %95+ doğruluk oranı beklenir
