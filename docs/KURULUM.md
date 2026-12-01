# 🛠️ Kurulum, çalıştırma ve APK üretme

## Gereksinimler
- Windows 10/11 + **Visual Studio 2026** (Community yeterli)
- Visual Studio Installer → **.NET Multi-platform App UI development** iş yükü (Android SDK ve emülatör dahil gelir)
- .NET 10 SDK (iş yüküyle birlikte kurulur)
- Android telefon (Android 8.0+) veya emülatör

## Çalıştırma
1. Zip'i bir klasöre çıkarın (yolda Türkçe karakter/boşluk olmaması önerilir, ör. `C:\Projeler\QrFurkan`).
2. `QrFurkan.sln` → Visual Studio ile açın. İlk açılışta NuGet paketleri otomatik iner (internet gerekir).
3. Üstte başlangıç projesi **QrFurkan.Mobile**, hedef **Android** olmalı.
4. Telefonda *Geliştirici seçenekleri → USB hata ayıklama* açın, USB ile bağlayın, izin isteğini onaylayın.
5. Cihaz listesinden telefonunuzu seçip ▶ basın. İlk derleme 5–10 dk sürebilir.

## APK üretme (yayın)
1. Üst menüden yapılandırmayı **Release** yapın.
2. Çözüm Gezgini → **QrFurkan.Mobile** sağ tık → **Publish…** (Yayımla).
3. **Distribution channel: Ad Hoc** → **Create** ile yeni bir imzalama anahtarı oluşturun (şifreyi siz belirleyin, bir yere not edin).
4. **Save As** ile APK'yı kaydedin. Proje `AndroidPackageFormat=apk` ayarlı olduğundan çıktı doğrudan `.apk`'dır.

> 🔐 İmzalama anahtarı (`.keystore`) ve şifresi **asla** GitHub'a yüklenmez (`.gitignore` bunları dışlar). Anahtarı kaybederseniz aynı uygulamayı güncelleyemezsiniz; güvenli bir yerde yedekleyin.

## Testleri çalıştırma
Visual Studio → **Test → Test Gezgini** → *Tümünü çalıştır*. (`QrFurkan.Tests` yalnızca `QrFurkan.Core`'u test eder; Android cihaz gerekmez.)

## Sık karşılaşılan derleme sorunları
| Belirti | Çözüm |
|---|---|
| `NU1101 paket bulunamadı` | İnternet bağlantısını kontrol edin, *Araçlar → NuGet → Önbelleği temizle*, yeniden derleyin |
| `XA5207 Android SDK bulunamadı` | *Araçlar → Android → Android SDK Manager* → API 35/36 platformunu kurun |
| Telefon listede yok | USB kablosunu (veri kablosu) değiştirin, telefonda "Bu bilgisayara güven"i onaylayın |
| `BarcodeScanning…` API hatası | `QrFurkan.Mobile.csproj` içinde paket sürümünü `2.*` olarak bırakın; ayrıntı `BILINEN_SINIRLAMALAR.md` |
| Hata satırı Razor dosyasında | Hata listesindeki dosya/satırı ve tam mesajı bildirin |
