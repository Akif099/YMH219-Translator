using System.Globalization;
using System.Speech.Synthesis;
using YMH219Translator.Models;
using YMH219Translator.Services;

namespace YMH219Translator;

public partial class AnaForm : Form
{
    private readonly CeviriServisi _ceviriServisi = new();
    private readonly GecmisServisi _gecmisServisi;
    private readonly SpeechSynthesizer _konusmaci = new();

    public AnaForm()
    {
        InitializeComponent();

        // Geçmiş, exe'nin yanındaki "gecmis.json" dosyasında tutulur.
        string yol = Path.Combine(AppContext.BaseDirectory, "gecmis.json");
        _gecmisServisi = new GecmisServisi(yol);
    }

    // ---------------- Form olayları ----------------

    private void AnaForm_Load(object? sender, EventArgs e)
    {
        // Hazır dil listesini iki ComboBox'a da doldur (her biri kendi kopyasını alır).
        cmbKaynak.Items.AddRange(Dil.HazirListe.ToArray<object>());
        cmbHedef.Items.AddRange(Dil.HazirListe.ToArray<object>());
        cmbKaynak.SelectedIndex = 1; // İngilizce
        cmbHedef.SelectedIndex = 0;  // Türkçe

        _gecmisServisi.Yukle();
        GecmisListesiniYenile();
    }

    private void AnaForm_FormClosing(object? sender, FormClosingEventArgs e)
    {
        // Kapanırken geçmişi otomatik kaydetmeyi dene; hata olursa kapanmayı engelleme.
        try { _gecmisServisi.Kaydet(); } catch { /* yok say */ }
    }

    // ---------------- Çeviri ----------------

    private async void btnCevir_Click(object? sender, EventArgs e)
    {
        await CeviriYapAsync();
    }

    private async void txtKaynak_KeyDown(object? sender, KeyEventArgs e)
    {
        // Ctrl+Enter kısayolu
        if (e.Control && e.KeyCode == Keys.Enter)
        {
            e.SuppressKeyPress = true;
            await CeviriYapAsync();
        }
    }

    private async Task CeviriYapAsync()
    {
        if (cmbKaynak.SelectedItem is not Dil kaynak || cmbHedef.SelectedItem is not Dil hedef)
        {
            MessageBox.Show("Lütfen kaynak ve hedef dili seçin.", "Uyarı",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        string metin = txtKaynak.Text.Trim();

        MesgulModu(true);
        try
        {
            // await: istek sürerken arayüz donmaz, kullanıcı pencereyi taşıyabilir.
            string ceviri = await _ceviriServisi.CevirAsync(metin, kaynak.Kod, hedef.Kod);
            txtSonuc.Text = ceviri;

            _gecmisServisi.Ekle(new CeviriKaydi
            {
                Tarih = DateTime.Now,
                KaynakDil = kaynak.Kod,
                HedefDil = hedef.Kod,
                KaynakMetin = metin,
                CevrilmisMetin = ceviri
            });
            GecmisListesiniYenile();
            DurumYaz("Çeviri tamamlandı.");
        }
        catch (CeviriHatasi ex)
        {
            // Beklenen hatalar: anlaşılır mesaj göster, uygulama çalışmaya devam etsin.
            DurumYaz("Hata: " + ex.Message);
            MessageBox.Show(ex.Message, "Çeviri yapılamadı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            // Beklenmeyen hatalar da uygulamayı kapatmasın.
            DurumYaz("Beklenmeyen hata.");
            MessageBox.Show("Beklenmeyen bir hata oluştu:\n" + ex.Message, "Hata",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            MesgulModu(false);
        }
    }

    /// <summary>İstek sürerken butonları kilitler ve yükleniyor çubuğunu gösterir.</summary>
    private void MesgulModu(bool mesgul)
    {
        btnCevir.Enabled = !mesgul;
        btnDegistir.Enabled = !mesgul;
        prgYukleniyor.Visible = mesgul;
        btnCevir.Text = mesgul ? "Çevriliyor..." : "Çevir";
        UseWaitCursor = mesgul;
        if (mesgul) DurumYaz("Çeviri servisine istek gönderiliyor...");
    }

    private void DurumYaz(string mesaj) => lblDurum.Text = mesaj;

    // ---------------- Diğer butonlar ----------------

    private void btnDegistir_Click(object? sender, EventArgs e)
    {
        (cmbKaynak.SelectedIndex, cmbHedef.SelectedIndex) = (cmbHedef.SelectedIndex, cmbKaynak.SelectedIndex);

        // Çeviri varsa metinleri de yer değiştir.
        if (txtSonuc.TextLength > 0)
            (txtKaynak.Text, txtSonuc.Text) = (txtSonuc.Text, txtKaynak.Text);
    }

    private void txtKaynak_TextChanged(object? sender, EventArgs e)
    {
        int bayt = System.Text.Encoding.UTF8.GetByteCount(txtKaynak.Text);
        lblKarakter.Text = $"{bayt} / {CeviriServisi.AzamiBayt} bayt";
        lblKarakter.ForeColor = bayt > CeviriServisi.AzamiBayt ? Color.Red : Color.Gray;
    }

    private void btnTemizle_Click(object? sender, EventArgs e)
    {
        txtKaynak.Clear();
        txtSonuc.Clear();
        txtKaynak.Focus();
        DurumYaz("Hazır");
    }

    private void btnKopyala_Click(object? sender, EventArgs e)
    {
        if (txtSonuc.TextLength == 0)
        {
            DurumYaz("Kopyalanacak çeviri yok.");
            return;
        }
        Clipboard.SetText(txtSonuc.Text);
        DurumYaz("Çeviri panoya kopyalandı.");
    }

    private void btnSesli_Click(object? sender, EventArgs e)
    {
        if (txtSonuc.TextLength == 0)
        {
            DurumYaz("Okunacak çeviri yok.");
            return;
        }

        try
        {
            _konusmaci.SpeakAsyncCancelAll();

            // Hedef dile uygun bir ses yüklüyse onu seç, yoksa varsayılan ses okur.
            if (cmbHedef.SelectedItem is Dil hedef)
            {
                var ses = _konusmaci.GetInstalledVoices()
                    .FirstOrDefault(v => v.Enabled &&
                        v.VoiceInfo.Culture.TwoLetterISOLanguageName == hedef.Kod[..2]);
                if (ses != null)
                    _konusmaci.SelectVoice(ses.VoiceInfo.Name);
                else
                    DurumYaz($"{hedef.Ad} için ses yüklü değil, varsayılan ses kullanılıyor.");
            }

            _konusmaci.SpeakAsync(txtSonuc.Text);
        }
        catch (Exception ex)
        {
            MessageBox.Show("Sesli okuma yapılamadı: " + ex.Message, "Hata",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    // ---------------- Geçmiş ----------------

    private void GecmisListesiniYenile()
    {
        lstGecmis.BeginUpdate();
        lstGecmis.Items.Clear();
        foreach (var kayit in _gecmisServisi.Kayitlar)
            lstGecmis.Items.Add(kayit);
        lstGecmis.EndUpdate();
    }

    private void lstGecmis_DoubleClick(object? sender, EventArgs e)
    {
        if (lstGecmis.SelectedItem is not CeviriKaydi kayit) return;

        DiliSec(cmbKaynak, kayit.KaynakDil);
        DiliSec(cmbHedef, kayit.HedefDil);
        txtKaynak.Text = kayit.KaynakMetin;
        txtSonuc.Text = kayit.CevrilmisMetin;
        DurumYaz("Geçmişten kayıt açıldı.");
    }

    private static void DiliSec(ComboBox cmb, string kod)
    {
        for (int i = 0; i < cmb.Items.Count; i++)
        {
            if (cmb.Items[i] is Dil d && d.Kod == kod)
            {
                cmb.SelectedIndex = i;
                return;
            }
        }
    }

    private void btnGecmisKaydet_Click(object? sender, EventArgs e)
    {
        try
        {
            _gecmisServisi.Kaydet();
            DurumYaz($"Geçmiş kaydedildi ({_gecmisServisi.Kayitlar.Count} kayıt) → gecmis.json");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            MessageBox.Show("Geçmiş dosyaya kaydedilemedi: " + ex.Message, "Hata",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnGecmisTemizle_Click(object? sender, EventArgs e)
    {
        if (_gecmisServisi.Kayitlar.Count == 0) return;

        var cevap = MessageBox.Show("Tüm çeviri geçmişi silinsin mi?", "Onay",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (cevap != DialogResult.Yes) return;

        _gecmisServisi.Temizle();
        GecmisListesiniYenile();
        DurumYaz("Geçmiş silindi.");
    }
}
