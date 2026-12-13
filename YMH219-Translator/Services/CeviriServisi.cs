using System.Net.Http;
using System.Text.Json;

namespace YMH219Translator.Services;

/// <summary>
/// MyMemory çeviri API'si ile konuşan servis sınıfı.
/// Form bu sınıfın içini bilmez; sadece CevirAsync metodunu çağırır (kapsülleme).
/// API anahtarsızdır: https://mymemory.translated.net/doc/spec.php
/// </summary>
public class CeviriServisi
{
    private const string TemelAdres = "https://api.mymemory.translated.net/get";

    /// <summary>MyMemory'nin anahtarsız kullanımda izin verdiği en fazla metin uzunluğu (bayt).</summary>
    public const int AzamiBayt = 500;

    // HttpClient her istekte yeniden oluşturulmamalı; tek nesne paylaşılır.
    private static readonly HttpClient _http = new()
    {
        Timeout = TimeSpan.FromSeconds(15)
    };

    /// <summary>
    /// Metni kaynak dilden hedef dile asenkron olarak çevirir.
    /// </summary>
    /// <exception cref="CeviriHatasi">Girdi, ağ veya servis hatasında anlaşılır mesajla fırlatılır.</exception>
    public async Task<string> CevirAsync(string metin, string kaynakDil, string hedefDil)
    {
        // 1) Girdi kontrolleri
        if (string.IsNullOrWhiteSpace(metin))
            throw new CeviriHatasi("Lütfen çevrilecek bir metin girin.");

        if (kaynakDil == hedefDil)
            throw new CeviriHatasi("Kaynak ve hedef dil aynı olamaz.");

        if (System.Text.Encoding.UTF8.GetByteCount(metin) > AzamiBayt)
            throw new CeviriHatasi($"Metin çok uzun. Ücretsiz servis en fazla {AzamiBayt} bayt kabul ediyor.");

        string adres = $"{TemelAdres}?q={Uri.EscapeDataString(metin)}" +
                       $"&langpair={Uri.EscapeDataString(kaynakDil + "|" + hedefDil)}";

        // 2) İstek gönder (await sayesinde arayüz donmaz)
        string json;
        try
        {
            using HttpResponseMessage cevap = await _http.GetAsync(adres);

            if (!cevap.IsSuccessStatusCode)
                throw new CeviriHatasi($"Çeviri servisi hata döndürdü (HTTP {(int)cevap.StatusCode}). Daha sonra tekrar deneyin.");

            json = await cevap.Content.ReadAsStringAsync();
        }
        catch (HttpRequestException ex)
        {
            throw new CeviriHatasi("Sunucuya bağlanılamadı. İnternet bağlantınızı kontrol edin.", ex);
        }
        catch (TaskCanceledException ex)
        {
            throw new CeviriHatasi("İstek zaman aşımına uğradı. Bağlantınız yavaş olabilir, tekrar deneyin.", ex);
        }

        // 3) JSON cevabını çözümle
        return CevabiCozumle(json);
    }

    /// <summary>
    /// MyMemory cevabından çevrilmiş metni çıkarır. Örnek cevap:
    /// { "responseData": { "translatedText": "Merhaba" }, "responseStatus": 200, "responseDetails": "" }
    /// </summary>
    private static string CevabiCozumle(string json)
    {
        try
        {
            using JsonDocument belge = JsonDocument.Parse(json);
            JsonElement kok = belge.RootElement;

            // responseStatus bazen sayı (200), bazen metin ("403") olarak gelebiliyor.
            int durum = 0;
            if (kok.TryGetProperty("responseStatus", out JsonElement durumEl))
            {
                if (durumEl.ValueKind == JsonValueKind.Number)
                    durum = durumEl.GetInt32();
                else if (durumEl.ValueKind == JsonValueKind.String)
                    int.TryParse(durumEl.GetString(), out durum);
            }

            if (durum != 200)
            {
                string detay = kok.TryGetProperty("responseDetails", out JsonElement d) ? d.ToString() : "";
                if (durum == 429 || detay.Contains("LIMIT", StringComparison.OrdinalIgnoreCase))
                    throw new CeviriHatasi("Günlük ücretsiz çeviri limiti doldu. Yarın tekrar deneyin.");
                throw new CeviriHatasi($"Servis çeviriyi yapamadı: {detay}");
            }

            string? sonuc = kok.GetProperty("responseData").GetProperty("translatedText").GetString();
            if (string.IsNullOrWhiteSpace(sonuc))
                throw new CeviriHatasi("Servis boş bir çeviri döndürdü.");

            return System.Net.WebUtility.HtmlDecode(sonuc);
        }
        catch (Exception ex) when (ex is JsonException or KeyNotFoundException or InvalidOperationException)
        {
            throw new CeviriHatasi("Servisten beklenmeyen bir cevap geldi.", ex);
        }
    }
}
