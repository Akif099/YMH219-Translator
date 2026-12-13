namespace YMH219Translator.Services;

/// <summary>
/// Çeviri sırasında oluşan ve kullanıcıya gösterilebilecek anlaşılır mesaj taşıyan özel hata sınıfı.
/// </summary>
public class CeviriHatasi : Exception
{
    public CeviriHatasi(string mesaj) : base(mesaj) { }
    public CeviriHatasi(string mesaj, Exception icHata) : base(mesaj, icHata) { }
}
