<div align="center">

# 🌍 Translate

**Ücretsiz çeviri API'leriyle çalışan çok dilli komut satırı çeviri aracı**

![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=csharp&logoColor=white)
![.NET 8](https://img.shields.io/badge/.NET%208-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![REST API](https://img.shields.io/badge/REST-API-009688?style=for-the-badge)

</div>

---

## 📌 Genel Bakış

Translate, kaynak dili otomatik algılayarak metni istenen dile çeviren hafif bir konsol uygulamasıdır. Herhangi bir API anahtarı gerektirmeyen iki farklı açık servisle çalışır.

## ✨ Özellikler

- 🔍 **Otomatik dil algılama:** kaynak dilin belirtilmesi gerekmez
- 🔀 **İki servis seçeneği:** LibreTranslate (açık kaynak) ve MyMemory
- 🌐 **Çok dilli destek:** `en`, `tr`, `de`, `fr`, `es` ve daha fazlası
- 🛡️ **Hata yönetimi:** zaman aşımı ve servis hatalarında yönlendirici mesajlar

## 💻 Örnek Kullanım

```text
=== Ücretsiz Çoklu Dil Çeviri ===

Servis seçin (1-2): 1
Çevrilecek metni girin: Merhaba dünya
Hedef dili girin (ör: en, fr, de, es, tr): en

✅ Çeviri: Hello world
```

## 🚀 Kurulum ve Çalıştırma

```bash
git clone https://github.com/Meryemtekeli/Translate.git
cd Translate/Translate
dotnet run
```

## 🛠️ Kullanılan Teknolojiler

- **Dil:** C# (.NET 8)
- **HTTP:** HttpClient (async/await)
- **JSON:** Newtonsoft.Json
- **Servisler:** LibreTranslate API, MyMemory API
