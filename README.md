# 🔷 QR FURKAN

> Reklamsız, hesapsız, çevrimdışı çalışan **QR ve barkod merkezi** — tara, oluştur, güvende kal.
> Android · .NET MAUI Blazor Hybrid · Türkçe

![Platform](https://img.shields.io/badge/platform-Android%208%2B-3DDC84) ![.NET](https://img.shields.io/badge/.NET-10%20MAUI-512BD4) ![Lisans](https://img.shields.io/badge/lisans-tüm%20hakları%20saklıdır-lightgreylue)

> ⚠️ Bağımsız, resmî olmayan bir hobi projesidir. Google, ZXing veya başka bir kuruluşla bağlantısı yoktur.

## ✨ Özellikler

| Alan | Neler var |
|---|---|
| 📷 **Tarama** | Kamera (ML Kit), 12 biçim: QR, EAN-13/8, UPC-A/E, Code 128/39/93, ITF, Codabar, PDF417, Data Matrix, Aztec · flaş · yakınlaştırma · sürekli tarama · tek karede çoklu kod · galeriden/dosyadan/paylaşılan görselden okuma |
| 🎨 **QR stüdyosu** | 11 içerik türü (URL, metin, telefon, Wi-Fi, e-posta, SMS, kartvizit, konum, Google Maps, etkinlik, WhatsApp) · renk, gradyan, 7 desen, 4+4 göz şekli, göz rengi, 5 çerçeve, uygulama logosu · 14 şablon · okunabilirlik puanı + **gerçek okuma testi** |
| 🏷️ **Barkod** | 13 tür, kontrol basamağı hesaplama/doğrulama, UPC-E → UPC-A açılımı, PNG/JPG/SVG/PDF |
| 📦 **Toplu üretim** | Metin / CSV / Excel (.xlsx) → ZIP (PNG, SVG veya tek PDF) + `hata_raporu.csv` · en fazla 2000 satır · iptal edilebilir |
| 🪪 **Kartvizit** | vCard 3.0 QR + 6 temalı kart görseli (fotoğraf yalnızca kartta), .vcf paylaşımı |
| 🛡️ **Güvenlik** | Çevrimdışı bağlantı analizi (kısaltıcı, IP, punycode, riskli TLD, çift uzantı, marka taklidi, oltalama kelimeleri…) · isteğe bağlı Google Safe Browsing (kendi anahtarınız, Keystore'da) · yönlendirme zinciri · açmadan önce onay · **kontrol edilemeyen bağlantı asla "güvenli" gösterilmez** |
| 📶 **Wi-Fi** | WPA/WPA2/WPA3/WEP/açık/gizli/WPA2-Kurumsal · Android 11+ sistem "ağı kaydet" penceresi (eski sürümlerde şifre panoya kopyalanır) · şifre varsayılan olarak **saklanmaz** |
| 🗂️ **Geçmiş & favoriler** | Arama, tür/güvenlik/tarih/etiket filtreleri, sıralama, toplu seçim (sil, favori, klasör, CSV), klasörler, notlar, etiketler |
| 📊 **İstatistik** | Günlük/haftalık/aylık grafikler, türlere göre dağılım, en çok taranan |
| 💾 **Yedekleme** | Manuel + otomatik (günlük/haftalık), AES-256 + HMAC şifreli, önizleme, SHA-256 bütünlük kontrolü, birleştir/değiştir, JSON dışa aktarma |
| 🔒 **Gizlilik** | PIN kilidi (PBKDF2, deneme sınırı), otomatik kilit, yerel SQLite, analitik yok |
| 📱 **Android** | Ana ekran widget'ı, uygulama kısayolları, paylaş menüsünden tarama, geri tuşu desteği |
| 🧭 **Diğer** | Tanıtım turu, yardım rehberi, ayrı ses/titreşim ayarları, hata günlüğü, GitHub güncelleme denetimi |

## 🚀 Hızlı başlangıç

1. **Visual Studio 2026** → *.NET Multi-platform App UI development* iş yükü kurulu olsun.
2. `QrFurkan.sln` dosyasını açın. Başlangıç projesi **QrFurkan.Mobile** olmalı.
3. Telefonu USB ile bağlayın (USB hata ayıklama açık) veya bir Android emülatörü seçin → ▶.
4. APK için: [docs/KURULUM.md](docs/KURULUM.md) → "APK üretme".

## 🧱 Mimari

```
src/QrFurkan.Core     → saf .NET 10 kütüphanesi: QR/barkod çizimi (SVG), içerik oluşturma/çözümleme,
                         güvenlik analizi, okunabilirlik, CSV/XLSX okuma, şifreli yedek paketi
src/QrFurkan.Mobile   → MAUI Blazor Hybrid uygulaması: sayfalar, servisler, SQLite, Android entegrasyonu
tests/QrFurkan.Tests  → xUnit: kodla → çiz → çöz gidiş-dönüş testleri, doğrulama, güvenlik, yedek
```
Ayrıntı: [docs/MIMARI.md](docs/MIMARI.md)

## 📚 Belgeler
[Kurulum ve APK](docs/KURULUM.md) · [Mimari](docs/MIMARI.md) · [Android sürümleri](docs/ANDROID_SURUMLERI.md) · [İzinler](docs/IZINLER.md) · [Güvenlik](docs/GUVENLIK.md) · [Gizlilik](docs/GIZLILIK.md) · [Test raporu](docs/TEST_RAPORU.md) · [Bilinen sınırlamalar](docs/BILINEN_SINIRLAMALAR.md) · [Değişiklik günlüğü](CHANGELOG.md) · [GitHub'a yükleme](docs/GITHUB_YUKLEME.md) · [Nasıl yaptım?](docs/NASIL_YAPTIM.md)

## 🔐 Gizli bilgiler
Depoda hiçbir API anahtarı, şifre veya imzalama anahtarı **yoktur ve olmamalıdır**. Safe Browsing anahtarı uygulama içinden girilir ve cihazın güvenli deposunda tutulur. `.keystore/.jks` dosyaları `.gitignore` ile dışlanmıştır.

## 📄 Lisans
Tüm hakları saklıdır © 2026 Furkan Baykal — üçüncü taraf bileşen lisansları uygulamanın *Hakkında* ekranında listelenir.

---

## 🔒 Kaynak kod ve lisans

Bu depo projenin **vitrin sürümüdür**. Arayüz katmanı, belgeler, ekran görüntüleri ve proje iskeleti paylaşılmıştır;
uygulamanın **çekirdek kodu** (iş mantığı, servisler, veri katmanı, algoritmalar ve testler) kapalı kaynaktır ve bu depoda yer almaz.

**© 2026 Furkan Baykal — Tüm hakları saklıdır.** İzinsiz kopyalama, dağıtım ve kullanım yasaktır ([LICENSE](LICENSE)).
Kodun tamamına erişim, kullanım izni veya iş birliği için [GitHub profilim](https://github.com/furkantr1923) üzerinden iletişime geçebilirsiniz.
