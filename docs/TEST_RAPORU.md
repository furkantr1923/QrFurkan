# ✅ Test Raporu

## Otomatik testler (`tests/QrFurkan.Tests`, xUnit)
| Dosya | Kapsam |
|---|---|
| `QrVeBarkodTestleri.cs` | QR kodla → SVG çiz → piksele dök → ZXing ile çöz (gidiş-dönüş) · benzersiz SVG id'leri · okunabilirlik kuralları · GS1 kontrol basamakları (`400638133393→1`, `9638507→4`, `03600029145→2`) · UPC-E→UPC-A · 1B/2B barkod gidiş-dönüş |
| `IcerikVeGuvenlikTestleri.cs` | Wi-Fi özel karakter kaçışları · vCard · VEVENT · içerik türü algılama · kısaltıcı/IP/punycode/oltalama tespiti · "kontrol edilemedi" hiçbir zaman "güvenli" olmaz |
| `YedekVeTopluTestleri.cs` | Şifreli/şifresiz yedek gidiş-dönüş · yanlış şifre · bozulmuş dosya · CSV ayraç/tırnak · XLSX okuma · benzersiz dosya adları |

Toplam 30 test. Çalıştırma: Visual Studio → Test Gezgini → Tümünü çalıştır.

## Taranabilirlik doğrulaması (geliştirme sırasında)
Tüm desen × göz kombinasyonları (7 × 4 × 4), 14 şablon ve logolu/uzun içerikli örnekler SVG→PNG'ye dökülüp bağımsız bir ZXing tabanlı okuyucuyla 600, 240 ve 140 px boyutlarında **başarıyla okundu**.

## Elle test listesi (cihazda)
- [ ] Kamera izni: ver / reddet / kalıcı reddet → doğru mesajlar
- [ ] 12 biçimden en az birer örnek tarama; flaş, yakınlaştırma, sürekli tarama
- [ ] Galeriden çok kodlu görsel → seçim ekranı
- [ ] Her içerik türü için QR oluştur → başka bir telefonla tara
- [ ] Wi-Fi QR → Android 11+ "ağı kaydet" penceresi
- [ ] Toplu: 100 satırlık CSV → ZIP + hata raporu
- [ ] Şifreli yedek al → tüm verileri sil → geri yükle
- [ ] PIN: yanlış 5 deneme → bekleme; "PIN'imi unuttum"
- [ ] Widget ve uygulama kısayolları
- [ ] Koyu/açık tema, "animasyonları azalt"
