# 🔑 İzinler

| İzin | Ne zaman istenir | Neden |
|---|---|---|
| `CAMERA` | Kamera taraması başlatılınca | Kod okumak |
| `INTERNET`, `ACCESS_NETWORK_STATE` | Otomatik (çalışma anı izni değil) | Yalnızca isteğe bağlı çevrimiçi özellikler |
| `VIBRATE` | Otomatik | Tarama geri bildirimi |
| `ACCESS_FINE/COARSE_LOCATION` | Konum QR'ında "Konumum"a basınca | Bulunduğunuz yeri doldurmak (isteğe bağlı) |
| `POST_NOTIFICATIONS` (13+) | Tehlike bildirimi açılınca | Zararlı içerik uyarısı |
| `READ_EXTERNAL_STORAGE` (≤ Android 9) | Galeriden seçim | Eski sürümlerde görsel okuma |

Depolamaya yazma izni **istenmez**: dosyalar sistem "Kaydet" penceresi (Storage Access Framework) ile kaydedilir. İzin reddedilirse uygulama çökmez; açıklayıcı mesaj ve "Ayarları aç" düğmesi gösterilir.
