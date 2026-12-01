using BarcodeScanning;
using QrFurkan.Core.Qr;
using QrFurkan.Mobile.Services;

namespace QrFurkan.Mobile.Kamera;

/// <summary>
/// Canlı kamera tarama ekranı. Tarama Google ML Kit ile cihaz üzerinde yapılır (görüntü dışarı gönderilmez).
/// Tek mod: ilk kodda durur ve sonuç ekranına gider. Sürekli mod: her yeni kodu kaydeder, ekran açık kalır.
/// </summary>
public partial class TaramaSayfasi : ContentPage
{
    private readonly TaramaServisi _tarama;
    private readonly Ayarlar _ayar;
    private readonly Dictionary<string, DateTime> _sonGorulen = new();
    private readonly List<(string Metin, string Format)> _bekleyenSecim = new();
    private bool _animasyon, _bitti, _flas;
    private int _surekliSayac;

    public TaramaSayfasi(TaramaServisi tarama, Ayarlar ayar)
    {
        InitializeComponent();
        _tarama = tarama; _ayar = ayar;
        SurekliAnahtari.IsToggled = ayar.SurekliTarama;
        Kamera.BarcodeSymbologies = BarcodeFormats.All;
        Kamera.CaptureQuality = ayar.KameraKalitesi switch { "dusuk" => CaptureQuality.Low, "orta" => CaptureQuality.Medium, _ => CaptureQuality.High };
        Kamera.VibrationOnDetected = false;   // titreşim ayarlara göre servis tarafından yapılır
        Kamera.TapToFocusEnabled = true;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        try
        {
            if (await Permissions.CheckStatusAsync<Permissions.Camera>() != PermissionStatus.Granted)
            {
                await Navigation.PopModalAsync();
                return;
            }
            Kamera.CameraEnabled = true;
            Kamera.PauseScanning = false;
            if (_ayar.OtomatikFlas) FlasAyarla(true);
            try { Yakinlastirma.Maximum = Math.Clamp(Kamera.MaxZoomFactor, 2, 10); } catch { Yakinlastirma.Maximum = 5; }
            _animasyon = true;
            _ = CizgiAnimasyonu();
        }
        catch (Exception e)
        {
            HataKaydi.Yaz("Kamera açılışı", e);
            DurumEtiketi.Text = "Kamera açılamadı: " + e.Message;
        }
    }

    protected override void OnDisappearing()
    {
        _animasyon = false;
        try { Kamera.TorchOn = false; Kamera.CameraEnabled = false; } catch { }
        base.OnDisappearing();
    }

    private async Task CizgiAnimasyonu()
    {
        while (_animasyon)
        {
            if (_ayar.AzAnimasyon) { Cizgi.TranslationY = 120; await Task.Delay(500); continue; }
            await Cizgi.TranslateTo(0, 230, 1300, Easing.SinInOut);
            await Cizgi.TranslateTo(0, 0, 1300, Easing.SinInOut);
        }
    }

    private void Kamera_OnDetectionFinished(object sender, OnDetectionFinishedEventArg e)
    {
        if (_bitti) return;
        var bulunan = new List<(string Metin, string Format)>();
        foreach (var b in e.BarcodeResults)
        {
            var metin = string.IsNullOrEmpty(b.RawValue) ? b.DisplayValue : b.RawValue;
            if (string.IsNullOrEmpty(metin)) continue;
            var format = b.BarcodeFormat.ToString();
            if (!bulunan.Any(x => x.Metin == metin)) bulunan.Add((metin, format));
        }
        if (bulunan.Count == 0) return;
        MainThread.BeginInvokeOnMainThread(() => _ = Isle(bulunan));
    }

    private async Task Isle(List<(string Metin, string Format)> kodlar)
    {
        FormatEtiketi.IsVisible = true;
        FormatEtiketi.Text = "Algılanan: " + string.Join(", ", kodlar.Select(k => KodCozucu.FormatAdi(k.Format)).Distinct());

        if (SurekliAnahtari.IsToggled)
        {
            var simdi = DateTime.UtcNow;
            foreach (var (metin, format) in kodlar)
            {
                if (_sonGorulen.TryGetValue(metin, out var t) && simdi - t < TimeSpan.FromSeconds(4)) continue;
                _sonGorulen[metin] = simdi;
                await _tarama.Isle(metin, format, "Kamera", gezin: false);
                _surekliSayac++;
                SayacEtiketi.Text = $"{_surekliSayac} kod kaydedildi";
                SonucListesi.IsVisible = true;
                SonucListesi.Children.Insert(0, new Label { Text = "✓ " + Core.Ortak.S.Kisalt(metin, 48), TextColor = Color.FromArgb("#C9D3E6"), FontSize = 12 });
                while (SonucListesi.Children.Count > 3) SonucListesi.Children.RemoveAt(SonucListesi.Children.Count - 1);
            }
            return;
        }

        Kamera.PauseScanning = true;
        if (kodlar.Count > 1 && _ayar.CokluAlgilama)
        {
            SecimGoster(kodlar);
            return;
        }
        await Bitir(kodlar[0]);
    }

    private void SecimGoster(List<(string Metin, string Format)> kodlar)
    {
        _bekleyenSecim.Clear();
        _bekleyenSecim.AddRange(kodlar);
        SecimBasligi.Text = $"{kodlar.Count} kod bulundu — birini seçin";
        SecimListesi.Children.Clear();
        foreach (var k in kodlar)
        {
            var secilen = k;
            var d = new Button
            {
                Text = $"{KodCozucu.FormatAdi(k.Format)} · {Core.Ortak.S.Kisalt(k.Metin, 42)}",
                BackgroundColor = Color.FromArgb("#1A22E4FF"), TextColor = Colors.White, CornerRadius = 14, FontSize = 13
            };
            d.Clicked += async (_, _) => await Bitir(secilen);
            SecimListesi.Children.Add(d);
        }
        SecimKatmani.IsVisible = true;
    }

    private async Task Bitir((string Metin, string Format) kod)
    {
        if (_bitti) return;
        _bitti = true;
        var id = await _tarama.Isle(kod.Metin, kod.Format, "Kamera", gezin: false);
        await Navigation.PopModalAsync();
        _tarama.SonucaGit(id, kod.Metin, kod.Format);
    }

    private async void HepsiniKaydet_Clicked(object? sender, EventArgs e)
    {
        if (_bitti) return;
        _bitti = true;
        foreach (var k in _bekleyenSecim) await _tarama.Isle(k.Metin, k.Format, "Kamera", gezin: false);
        await Navigation.PopModalAsync();
        Yonlendirme.Iste("gecmis");
    }

    private void Devam_Clicked(object? sender, EventArgs e)
    {
        SecimKatmani.IsVisible = false;
        Kamera.PauseScanning = false;
    }

    private void FlasAyarla(bool acik)
    {
        _flas = acik;
        try { Kamera.TorchOn = acik; } catch { }
        FlasDugmesi.BackgroundColor = acik ? Color.FromArgb("#CC22E4FF") : Color.FromArgb("#33FFFFFF");
    }

    private void Flas_Clicked(object? sender, EventArgs e) => FlasAyarla(!_flas);

    private void Yakinlastirma_ValueChanged(object? sender, ValueChangedEventArgs e)
    {
        ZoomEtiketi.Text = $"{e.NewValue:0.0}×";
        try { Kamera.RequestZoomFactor = (float)e.NewValue; } catch { }
    }

    private void Surekli_Toggled(object? sender, ToggledEventArgs e)
    {
        _ayar.SurekliTarama = e.Value;
        SayacEtiketi.Text = e.Value ? "Her kod kaydedilir, ekran açık kalır" : "İlk koddan sonra sonuç gösterilir";
        if (!e.Value && _surekliSayac > 0) Yonlendirme.Iste("gecmis");
    }

    private async void Kapat_Clicked(object? sender, EventArgs e)
    {
        _bitti = true;
        await Navigation.PopModalAsync();
        if (_surekliSayac > 0) Yonlendirme.Iste("gecmis");
    }

    private async void Galeri_Clicked(object? sender, EventArgs e)
    {
        _bitti = true;
        await Navigation.PopModalAsync();
        await _tarama.GaleridenTara();
    }

    private async void Gecmis_Clicked(object? sender, EventArgs e)
    {
        _bitti = true;
        await Navigation.PopModalAsync();
        Yonlendirme.Iste("gecmis");
    }

    protected override bool OnBackButtonPressed()
    {
        if (SecimKatmani.IsVisible) { Devam_Clicked(null, EventArgs.Empty); return true; }
        Kapat_Clicked(null, EventArgs.Empty);
        return true;
    }
}
