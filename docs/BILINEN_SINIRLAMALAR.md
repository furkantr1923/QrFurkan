# ⚠️ Bilinen Sınırlamalar

- **Derleme ortamı:** Proje Visual Studio 2026 + .NET 10 MAUI için yazıldı. Paket sürümleri (`BarcodeScanning.Native.Maui 2.*`) zamanla API değiştirebilir; derleme hatası olursa hata mesajıyla birlikte bildirin.
- **Yalnızca Android:** iOS/Windows hedefleri eklenmedi (Android'e özel widget, SAF, JobScheduler kullanılıyor).
- **Otomatik yedek:** Android `JobScheduler` ile çalışır; sistem pil tasarrufu için geciktirebilir. Cihaz yeniden başlatıldıktan sonra zamanlama, uygulama ilk açıldığında yenilenir.
- **Çevrimiçi özellikler:** Safe Browsing kullanıcı API anahtarı gerektirir; harita karoları ve adres arama internet ister (Nominatim kullanım sınırları geçerlidir).
- **Güvenlik analizi kesin değildir:** Yeni/hedefli oltalama sayfaları tespit edilemeyebilir.
- **Logo:** Güvenlik ve marka hakları nedeniyle yalnızca QR FURKAN logosu eklenebilir.
- **Excel:** Yalnızca `.xlsx` (ilk sayfa); `.xls` ve formül hesaplama desteklenmez (hücrede kayıtlı son değer okunur).
- **Toplu üretim:** En fazla 2000 satır; PNG rasterleme WebView canvas ile yapıldığından büyük boyutlarda süre uzar.
- **Wi-Fi WEP/Kurumsal:** Android 11+ öneri API'si desteklemediği için şifre panoya kopyalanıp ayarlar açılır.
