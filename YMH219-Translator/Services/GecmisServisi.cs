using System.Text.Json;
using YMH219Translator.Models;

namespace YMH219Translator.Services;

/// <summary>
/// Çeviri geçmişini bellekte tutar ve JSON dosyasına kaydeder / dosyadan yükler.
/// </summary>
public class GecmisServisi
{
    private readonly List<CeviriKaydi> _kayitlar = new();
    private readonly string _dosyaYolu;

    private static readonly JsonSerializerOptions _secenekler = new()
    {
        WriteIndented = true,
        Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };

    public GecmisServisi(string dosyaYolu)
    {
        _dosyaYolu = dosyaYolu;
    }

    public IReadOnlyList<CeviriKaydi> Kayitlar => _kayitlar;

    public void Ekle(CeviriKaydi kayit) => _kayitlar.Insert(0, kayit); // en yeni en üstte

    public void Temizle() => _kayitlar.Clear();

    public void Kaydet()
    {
        string json = JsonSerializer.Serialize(_kayitlar, _secenekler);
        File.WriteAllText(_dosyaYolu, json);
    }

    /// <summary>Dosya varsa geçmişi yükler. Dosya bozuksa sessizce boş geçmişle devam eder.</summary>
    public void Yukle()
    {
        if (!File.Exists(_dosyaYolu)) return;
        try
        {
            var liste = JsonSerializer.Deserialize<List<CeviriKaydi>>(File.ReadAllText(_dosyaYolu));
            _kayitlar.Clear();
            if (liste != null) _kayitlar.AddRange(liste);
        }
        catch (JsonException)
        {
            // Bozuk dosya: geçmiş boş başlar.
        }
    }
}
