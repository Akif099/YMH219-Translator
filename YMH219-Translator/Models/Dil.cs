namespace YMH219Translator.Models;

/// <summary>
/// Bir dili temsil eder. Kod: API'ye gönderilen ISO kodu (ör. "tr"), Ad: ekranda görünen isim.
/// </summary>
public class Dil
{
    public string Kod { get; }
    public string Ad { get; }

    public Dil(string kod, string ad)
    {
        Kod = kod;
        Ad = ad;
    }

    // ComboBox içinde dilin adı görünsün diye ToString ezildi.
    public override string ToString() => $"{Ad} ({Kod})";

    /// <summary>Uygulamada seçilebilen hazır dil listesi.</summary>
    public static IReadOnlyList<Dil> HazirListe { get; } = new List<Dil>
    {
        new("tr", "Türkçe"),
        new("en", "İngilizce"),
        new("de", "Almanca"),
        new("fr", "Fransızca"),
        new("es", "İspanyolca"),
        new("it", "İtalyanca"),
        new("ru", "Rusça"),
        new("ar", "Arapça"),
        new("ja", "Japonca"),
        new("zh-CN", "Çince"),
        new("pt", "Portekizce"),
        new("nl", "Felemenkçe"),
    };
}
