# 🧱 Mimari

```
┌─────────────────────────── QrFurkan.Mobile (net10.0-android) ───────────────────────────┐
│  Blazor sayfaları (Components/Pages)  ──►  Servisler (Services)  ──►  Android (Platforms) │
│  MainLayout · 20+ sayfa · ortak bileşenler     KayitDeposu (SQLite)        CameraX/ML Kit   │
│  wwwroot: qf.css (tasarım sistemi), qf.js      TaramaServisi, Guvenlik…    Widget, JobService│
│  (SVG→PNG rasterleme, karo harita)             YedekServisi, KilitServisi  SAF, PdfDocument  │
└────────────────────────────────────────────┬──────────────────────────────────────────────┘
                                             ▼
┌──────────────────────── QrFurkan.Core (net10.0, platformdan bağımsız) ──────────────────┐
│ Qr/       QrMatris (ZXing kodlayıcı) · QrCizici (SVG: desen, göz, gradyan, çerçeve, logo) │
│           QrTasarim + 14 şablon · Okunabilirlik (puan) · KodCozucu (ZXing çoklu okuma)    │
│ Barkod/   13 tür · GS1 kontrol basamağı · UPC-E açılımı · SVG çizim                      │
│ Icerik/   IcerikOlusturucu (Wi-Fi kaçışları, vCard, VEVENT…) · IcerikCozumleyici          │
│ Guvenlik/ CevrimdisiAnaliz · SafeBrowsingIstemcisi · YonlendirmeCozucu                    │
│ Toplu/    CsvOkuyucu · XlsxOkuyucu (OpenXML, harici paket yok) · TopluGirdi                │
│ Yedek/    YedekPaketi: ZIP + PBKDF2-SHA256 → AES-256-CBC + HMAC-SHA256, SHA-256 bütünlük   │
└──────────────────────────────────────────────────────────────────────────────────────────┘
```

## Temel kararlar
- **Tüm çizimler SVG** olarak Core'da üretilir → önizleme, PNG/JPG (JS canvas), PDF (Android `PdfDocument`) ve SVG dışa aktarma aynı kaynaktan gelir. Her SVG'nin `id`'leri benzersiz önekle üretilir (aynı sayfada birden çok QR çakışmaz).
- **Canlı tarama** ML Kit (hızlı, çoklu algılama); **görselden tarama** ZXing.Net (çevrimdışı, ek bağımlılık yok).
- **Veritabanı**: sqlite-net-pcl, `PRAGMA user_version` ile şema sürümü ve geçişler.
- **Gizli veriler**: PIN özeti ve Safe Browsing anahtarı `SecureStorage` (Android Keystore) içinde; `Preferences` yalnızca sıradan ayarlar için.
- **Arayüz**: Blazor Hybrid; tek CSS tasarım sistemi (cam efekti, neon vurgular, koyu/açık tema, 4 vurgu rengi, "animasyonları azalt").
- **Yönlendirme**: Android intent'leri (widget, kısayol, paylaş) `Yonlendirme` olay köprüsüyle Blazor rotalarına aktarılır; geri tuşu `GeriTusu` yığınıyla önce açık paneli kapatır.

## Rotalar
`/` · `/tara` · `/coklu-sonuc` · `/paylasilan-gorsel` · `/sonuc/{id}` · `/kayit/{id}` · `/olustur` · `/studyo/{tur}` · `/kartvizit` · `/barkod` · `/toplu` · `/gecmis` · `/favoriler` · `/istatistik` · `/sablonlar` · `/ayarlar` · `/guvenlik` · `/yedekleme` · `/izinler` · `/yardim` · `/gizlilik` · `/hakkinda`
