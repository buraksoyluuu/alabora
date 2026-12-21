# ALABORA

Batan platformda geçen, yatay ekran, çevrimdışı mobil FPS. Unity 6 LTS (6000.0.x), URP, C#, iOS 16+.

> **Durum:** Bu proje Unity ve Xcode bulunmayan bir ortamda yazıldı. Unity'de hiç açılmadı, Xcode projesi üretilmedi.
> Neyin doğrulandığı: `TEST_SONUCLARI.md`. Neyin doğrulanamadığı: `DOGRULANAMAYANLAR.md`. Verilen kararlar: `KARARLAR.md`.

## Telefona kurulum

Gereken: Mac, Unity Hub + Unity 6000.0 LTS (iOS Build Support modülüyle), Xcode 15+, Apple kimliği.

1. Unity Hub > Add > bu klasörü seç, Unity 6000.0.x ile aç. İlk açılışta paketler iner.
2. Proje kendini kurar (sahne, ayar varlığı, malzemeler, URP, oyuncu ayarları). Kurulmazsa: menü **Alabora > 1 - Projeyi Kur**.
3. Konsolda kırmızı hata olmadığını gör. `Assets/Scenes/Alabora.unity` açıkken Play ile dene
   (fare: sol yarı joystick, sağ yarı nişan; WASD; Boşluk = EĞ, ok tuşları = eğim yönü; Q = silah).
4. File > Build Profiles > iOS > Switch Platform.
5. Menü **Alabora > 2 - iOS Xcode Projesi Üret** → `Build/iOS/Unity-iPhone.xcodeproj`.
6. Xcode'da aç. Unity-iPhone hedefi > Signing & Capabilities > Team seç (Automatic signing açık). Gerekirse Bundle Identifier'ı değiştir (`com.alabora.oyun`).
7. iPhone'u kabloyla bağla, hedef cihaz olarak seç, Run (⌘R).
8. Telefonda: Ayarlar > Genel > VPN ve Aygıt Yönetimi > geliştirici sertifikasına güven. Oyunu aç.

## Komut satırıyla doğrulama (Mac)

```bash
U="/Applications/Unity/Hub/Editor/6000.0.XXf1/Unity.app/Contents/MacOS/Unity"
P="$(pwd)"
"$U" -batchmode -quit -projectPath "$P" -executeMethod Alabora.EditorTools.ProjectSetup.Setup -logFile -
"$U" -batchmode -projectPath "$P" -runTests -testPlatform EditMode -testResults TestSonuclari/editmode.xml -logFile -
"$U" -batchmode -projectPath "$P" -runTests -testPlatform PlayMode -testResults TestSonuclari/playmode.xml -logFile -
"$U" -batchmode -projectPath "$P" -buildTarget iOS -executeMethod Alabora.EditorTools.ProjectSetup.BuildIOS -logFile -
xcodebuild -project Build/iOS/Unity-iPhone.xcodeproj -scheme Unity-iPhone -configuration Release -sdk iphoneos -allowProvisioningUpdates build
```

PlayMode testleri `TestSonuclari/bot.csv` (bot: 6 bölüm × 10 tur) ve `TestSonuclari/ekran_*.png` (7 ekran) üretir.
Ekran görüntüsü için `-nographics` kullanma.

## Unity olmadan denetim

`Tools/Headless/check.sh` (.NET 8 SDK): tüm C# dosyalarını elle yazılmış Unity API taklitlerine karşı derler,
kural testlerini ve kural simülasyonunu çalıştırır. Unity derlemesinin yerini tutmaz.

## Yapı

| Yol | İçerik |
|---|---|
| `Assets/Scripts/Core` | Kurallar ve sayılar: `GameConfig` (ScriptableObject), eğim, enerji, silah, can, kayma, dalga, kayıt, ekran akışı, ses sentezi |
| `Assets/Scripts/Game` | Unity katmanı: `GameRoot`, bölüm ve NavMesh üretimi, oyuncu, düşman, eğim dünyası, arayüz, girdi, bot, efekt, ses |
| `Assets/Editor` | `ProjectSetup`: sahne, varlık, URP, oyuncu ayarları, iOS derleme |
| `Assets/Tests` | EditMode (kurallar) ve PlayMode (fizik, NavMesh, bot, ekranlar) testleri |
| `Tools/Headless` | Unity'siz denetim |

Tüm sayılar `Assets/Resources/GameConfig.asset` içinde değiştirilir (kurulumda üretilir; varsayılanlar `GameConfig.cs`'te).
