# 🛡️ Güvenlik

## Bağlantı analizi
1. **Çevrimdışı (her zaman):** URL kısaltıcılar, IP adresli bağlantılar, punycode/IDN taklidi, riskli üst alan adları, çift uzantılı/çalıştırılabilir dosyalar, `@` ile kullanıcı bilgisi gizleme, aşırı alt alan adı, marka adı taklidi, oltalama kelimeleri, `http` (şifresiz), `javascript:`/`data:` şemaları.
2. **Çevrimiçi (isteğe bağlı, varsayılan kapalı):** Google Safe Browsing v4. Kullanıcı kendi API anahtarını girer; anahtar `SecureStorage`'da tutulur.
3. **Yönlendirme kontrolü (her seferinde onay):** `HEAD` istekleriyle en fazla 6 yönlendirme izlenir; sayfa içeriği çalıştırılmaz.

**Durumlar:** `Kontrol edilemedi` · `Bilinen tehdit bulunamadı` · `Şüpheli` · `Tehlikeli (doğrulandı)`. Hiçbir koşulda kontrol edilmemiş bir bağlantı "güvenli" etiketi almaz; en iyi sonuç bile "bilinen tehdit bulunamadı" olarak ifade edilir.

## Veri koruma
- **PIN:** 16 bayt tuz + PBKDF2 özeti, sabit zamanlı karşılaştırma, 5 hatadan sonra artan bekleme.
- **Yedek şifreleme:** PBKDF2-SHA256 (210.000 tur) → AES-256-CBC + HMAC-SHA256 (önce şifrele sonra doğrula); SHA-256 içerik özeti ile bütünlük kontrolü.
- **Wi-Fi şifreleri:** varsayılan olarak geçmişe `••••••` maskesiyle yazılır.
- **Kodda gizli bilgi yok:** API anahtarı, şifre, imzalama anahtarı depoda bulunmaz; hata günlüğüne taranan içerik yazılmaz.

## Güvenlik açığı bildirimi
Lütfen herkese açık issue yerine GitHub'daki **Security → Report a vulnerability** (özel bildirim) özelliğini kullanın.
