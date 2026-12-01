using System.Globalization;
using BarcodeScanning;
using Microsoft.Extensions.Logging;
using QrFurkan.Mobile.Services;

namespace QrFurkan.Mobile;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var tr = new CultureInfo("tr-TR");
        CultureInfo.DefaultThreadCurrentCulture = tr;
        CultureInfo.DefaultThreadCurrentUICulture = tr;
        CultureInfo.CurrentCulture = tr;
        CultureInfo.CurrentUICulture = tr;

        HataKaydi.Kur();

        var builder = MauiApp.CreateBuilder();
        builder.UseMauiApp<App>().UseBarcodeScanning();
        builder.Services.AddMauiBlazorWebView();
#if DEBUG
        builder.Services.AddBlazorWebViewDeveloperTools();
        builder.Logging.AddDebug();
#endif
        var s = builder.Services;
        s.AddSingleton<Ayarlar>();
        s.AddSingleton<Arayuz>();
        s.AddSingleton<Veritabani>();
        s.AddSingleton<KayitDeposu>();
        s.AddSingleton<GuvenlikServisi>();
        s.AddSingleton<SesServisi>();
        s.AddSingleton<TaramaServisi>();
        s.AddSingleton<DisariServisi>();
        s.AddSingleton<YedekServisi>();
        s.AddSingleton<KilitServisi>();
        s.AddSingleton<GuncellemeServisi>();
        s.AddSingleton<UygulamaYasamDongusu>();
        return builder.Build();
    }
}
