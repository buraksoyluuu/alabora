# ALABORA

Batan platformda geçen, yatay ekran, çevrimdışı mobil FPS. Unity 6 LTS (6000.0.58f2), URP, C#. iOS 16+ ve Android 7+ (API 24).

> **Durum:** Bu proje Unity ve Xcode bulunmayan bir ortamda yazıldı. Unity'de hiç açılmadı, Xcode projesi üretilmedi.
> Neyin doğrulandığı: `TEST_SONUCLARI.md`. Neyin doğrulanamadığı: `DOGRULANAMAYANLAR.md`. Verilen kararlar: `KARARLAR.md`.

## Telefona kurulum (GitHub hattı — Kilim ve Minik Fabrika ile aynı düzen)

Mac gerekmez. Hat `.github/workflows/beta.yml` içinde hazır; depo açılınca çalışır.

1. Boş `buraksoyluuu/alabora` deposunu aç, bu klasörü `main` dalına gönder.
2. Depoya Minik Fabrika'daki değerleri ekle:
   - Secrets: `UNITY_LICENSE`, `UNITY_EMAIL`, `UNITY_PASSWORD`, `APPSTORE_P8`, `APPLE_DIST_CERT`; isteğe bağlı `ANDROID_SIGNING`, `GOOGLE_PLAY_JSON`
   - Variables: `APPSTORE_KEY_ID`, `APPSTORE_ISSUER_ID`, `APPLE_TEAM_ID`
3. App Store Connect'te `app.alabora.game` uygulamasını aç (TestFlight için şart).
4. Actions > Beta build > Run workflow:
   - **Android:** `al-android-apk-N` çıktısındaki APK'yı telefona kur. Play dahili test için `aab` işaretle (Play Console'da `com.kilimgames.alabora` ve `ANDROID_SIGNING` gerekir).
   - **iOS:** derleme TestFlight'a düşer; TestFlight uygulamasından kur.
5. Dallar: `main` = yalnız testler, `qa-build` = Android APK, `release` ya da `v*` etiketi = iki platform.

Her çalıştırmada `unity-tests` işi gerçek Unity'de EditMode + PlayMode testlerini koşar
(`al-unity-tests-N` çıktısı: test sonuçları, `bot.csv`, `ekran_*.png`).

## Elle kurulum (Mac varsa)

1. Unity Hub ile klasörü Unity 6000.0.58f2'de aç. Proje kendini kurar; kurulmazsa menü **Alabora > 1 - Projeyi Kur**.
2. Play ile dene (fare: sol yarı joystick, sağ yarı nişan; WASD; Boşluk = EĞ, ok tuşları = eğim yönü; Q = silah).
3. iOS: **Alabora > 2 - iOS Xcode projesi üret** → `build/iOS/Alabora/Unity-iPhone.xcodeproj`; Xcode'da Team seç, cihaza Run.
4. Android: **Alabora > 3 - Android APK üret** → `build/Android/Alabora.apk`.

## Unity olmadan denetim

`Tools/Headless/check.sh` (.NET 8 SDK): tüm C# dosyalarını elle yazılmış Unity API taklitlerine karşı derler,
kural testlerini ve kural simülasyonunu çalıştırır. Unity derlemesinin yerini tutmaz.

## Yapı

| Yol | İçerik |
|---|---|
| `Assets/Scripts/Core` | Kurallar ve sayılar: `GameConfig` (ScriptableObject), eğim, enerji, silah, can, kayma, dalga, kayıt, ekran akışı, ses sentezi |
| `Assets/Scripts/Game` | Unity katmanı: `GameRoot`, bölüm ve NavMesh üretimi, oyuncu, düşman, eğim dünyası, arayüz, girdi, bot, efekt, ses |
| `Assets/Editor` | `ProjectSetup`: sahne, varlık, URP. `BuildScript`: oyuncu ayarları, iOS ve Android derleme |
| `.github`, `fastlane` | Derleme hattı: testler, Android APK/AAB, TestFlight |
| `Assets/Tests` | EditMode (kurallar) ve PlayMode (fizik, NavMesh, bot, ekranlar) testleri |
| `Tools/Headless` | Unity'siz denetim |

Tüm sayılar `Assets/Resources/GameConfig.asset` içinde değiştirilir (kurulumda üretilir; varsayılanlar `GameConfig.cs`'te).
