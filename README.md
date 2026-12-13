# YMH219-Translator — Çok Dilli Sözlük & Çeviri Uygulaması

Nesne Tabanlı Programlama (YMH 219) dersi ek uygulama ödevi.
Kullanıcının girdiği metni bir çeviri web servisine (API) göndererek seçilen dile çeviren bir Windows Forms uygulamasıdır.
İstekler **async/await** ile yapıldığı için çeviri sürerken arayüz donmaz.

**Öğrenci:** Ahmet Akif Yılmaz — 250542011

## Kullanılan Teknolojiler

| Teknoloji | Açıklama |
|---|---|
| C# / .NET 8 | Programlama dili ve çatı (`net8.0-windows`) |
| Windows Forms | Masaüstü arayüz |
| `HttpClient` | Web API'ye istek gönderme |
| `System.Text.Json` | JSON cevabını çözümleme, geçmişi dosyaya kaydetme |
| `System.Speech` (NuGet) | Çevrilen metni sesli okutma |
| **MyMemory API** | Ücretsiz, **anahtarsız** çeviri servisi — <https://mymemory.translated.net> |

> **API tercihi:** Anahtar gerektirmeyen MyMemory API kullanıldı. Bu yüzden projede gizli bir API anahtarı yoktur.
> İleride anahtarlı bir servise geçilirse anahtar `appsettings.Local.json` gibi bir yerel dosyada tutulmalı; bu dosya `.gitignore` ile repoya yüklenmez.

## Kurulum ve Çalıştırma

1. Gereksinimler: Windows, **Visual Studio 2022** (".NET masaüstü geliştirme" iş yükü) veya .NET 8 SDK, internet bağlantısı.
2. Depoyu klonlayın:
   ```
   git clone https://github.com/Akif099/YMH219-Translator.git
   ```
3. `YMH219-Translator.sln` dosyasını Visual Studio ile açın.
4. **F5** ile çalıştırın. (NuGet paketi `System.Speech` ilk derlemede otomatik indirilir.)

Komut satırından: `dotnet run --project YMH219-Translator`

## Temel Özellikler

- Hazır dil listesinden (12 dil) kaynak ve hedef dil seçimi
- ⇄ butonu ile dilleri (ve metinleri) yer değiştirme
- Asenkron çeviri: istek sürerken durum çubuğunda yükleniyor animasyonu, arayüz donmaz
- **Ctrl+Enter** kısayolu ile çeviri
- Karakter/bayt sayacı (servis sınırı 500 bayt, aşılınca kırmızı olur)
- Çeviriyi panoya kopyalama
- Çevrilen metni sesli okutma (hedef dile uygun Windows sesi yüklüyse onu kullanır)
- Çeviri geçmişi: listeleme, çift tıklayarak tekrar açma, `gecmis.json` dosyasına kaydetme ve açılışta yükleme
- Hata yönetimi: internet yok, zaman aşımı, servis hatası, günlük limit, boş metin, aynı dil seçimi gibi durumlarda anlaşılır mesaj; uygulama kapanmaz

## Proje Yapısı

```
YMH219-Translator/
├── Program.cs               Uygulama giriş noktası
├── AnaForm.cs               Form olayları (arayüz mantığı)
├── AnaForm.Designer.cs      Form kontrolleri
├── Models/
│   ├── Dil.cs               Dil kodu + adı, hazır dil listesi
│   └── CeviriKaydi.cs       Geçmişteki tek bir çeviri
└── Services/
    ├── CeviriServisi.cs     API çağrısı + JSON çözümleme (kapsüllenmiş)
    ├── CeviriHatasi.cs      Kullanıcıya gösterilecek özel hata tipi
    └── GecmisServisi.cs     Geçmişi tutma, dosyaya kaydetme/yükleme
```

Form, API'nin detaylarını bilmez; yalnızca `CeviriServisi.CevirAsync(metin, kaynak, hedef)` metodunu çağırır.
Servis, ağ/JSON hatalarını yakalayıp anlaşılır mesajlı `CeviriHatasi` fırlatır; form bunu yakalayıp kullanıcıya gösterir.

## Ekran Görüntüleri

**Ana ekran — İngilizce → Türkçe çeviri ve geçmiş listesi**

![Ana ekran - başarılı çeviri](screenshots/ana-ekran.png)

**Geçmişten bir kaydın (Türkçe → Almanca) çift tıklanarak tekrar açılması**

![Geçmişten kayıt açma](screenshots/gecmis.png)

**İnternet bağlantısı yokken gösterilen hata mesajı (uygulama kapanmaz)**

![Çevrimdışı hata mesajı](screenshots/cevrimdisi-hata.png)

## Bilinen Sınırlamalar / Geliştirme Notları

- MyMemory anahtarsız kullanımda tek istekte en fazla **500 bayt** metin kabul eder ve günlük kelime limiti vardır.
- Çeviri kalitesi servise bağlıdır; bazı ifadeler kelimesi kelimesine çevrilebilir.
- Otomatik dil algılama yoktur; kaynak dil elle seçilir.
- Sesli okuma için hedef dilin Windows ses paketi yüklü olmalıdır; yoksa varsayılan ses okur.
- Uygulama internet bağlantısı gerektirir.
