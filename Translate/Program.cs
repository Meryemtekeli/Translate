using System;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;
using System.Web;

class Program
{
    static async Task Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.WriteLine("=== Ücretsiz Çoklu Dil Çeviri ===\n");

        Console.WriteLine("Kullanılabilir Servisler:");
        Console.WriteLine("1 - LibreTranslate (Önerilen)");
        Console.WriteLine("2 - MyMemory");
        Console.Write("\nServis seçin (1-2): ");
        string? serviceChoice = Console.ReadLine();

        Console.Write("\nÇevrilecek metni girin: ");
        string? text = Console.ReadLine();

        Console.Write("Hedef dili girin (ör: en, fr, de, es, tr): ");
        string? targetLang = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(text) || string.IsNullOrWhiteSpace(targetLang))
        {
            Console.WriteLine("\n❌ Hata: Metin veya hedef dil boş olamaz!");
            return;
        }

        try
        {
            string translated = serviceChoice == "2"
                ? await TranslateWithMyMemoryAsync(text, targetLang)
                : await TranslateWithLibreAsync(text, targetLang);

            Console.WriteLine($"\n✅ Çeviri: {translated}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\n❌ Hata: {ex.Message}");
            Console.WriteLine("\n💡 İpucu: Farklı bir servis deneyin veya internet bağlantınızı kontrol edin.");
        }

        Console.WriteLine("\nDevam etmek için bir tuşa basın...");
        Console.ReadKey();
    }

    // LibreTranslate API (Ücretsiz ve açık kaynak)
    static async Task<string> TranslateWithLibreAsync(string text, string targetLang)
    {
        using HttpClient client = new HttpClient();
        client.Timeout = TimeSpan.FromSeconds(30);

        var jsonBody = new JObject
        {
            ["q"] = text,
            ["source"] = "auto",
            ["target"] = targetLang,
            ["format"] = "text"
        };

        var content = new StringContent(jsonBody.ToString(), Encoding.UTF8, "application/json");

        // Ücretsiz LibreTranslate instance'ları
        string[] endpoints = new[]
        {
            "https://libretranslate.com/translate",
            "https://translate.terraprint.co/translate",
            "https://translate.fedilab.app/translate"
        };

        foreach (var endpoint in endpoints)
        {
            try
            {
                Console.WriteLine($"🔄 Deneniyor: {new Uri(endpoint).Host}...");
                HttpResponseMessage response = await client.PostAsync(endpoint, content);
                response.EnsureSuccessStatusCode();

                string result = await response.Content.ReadAsStringAsync();
                var json = JObject.Parse(result);
                return json["translatedText"]!.ToString();
            }
            catch
            {
                continue; // Sonraki endpoint'i dene
            }
        }

        throw new Exception("Tüm LibreTranslate servisleri erişilemez durumda.");
    }

    // MyMemory API (Ücretsiz, günlük 5000 karakter limiti)
    static async Task<string> TranslateWithMyMemoryAsync(string text, string targetLang)
    {
        using HttpClient client = new HttpClient();
        client.Timeout = TimeSpan.FromSeconds(30);

        string sourceLang = "auto";
        string encodedText = HttpUtility.UrlEncode(text);
        string url = $"https://api.mymemory.translated.net/get?q={encodedText}&langpair={sourceLang}|{targetLang}";

        HttpResponseMessage response = await client.GetAsync(url);
        response.EnsureSuccessStatusCode();

        string result = await response.Content.ReadAsStringAsync();
        var json = JObject.Parse(result);

        return json["responseData"]?["translatedText"]?.ToString()
            ?? throw new Exception("Çeviri alınamadı.");
    }
}