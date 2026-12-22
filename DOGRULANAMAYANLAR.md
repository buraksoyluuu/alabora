# Doğrulanamayanlar

## Bu ortamda hiç yapılamayanlar (Bitti Tanımı'nın karşılanmayan maddeleri)
| Madde | Durum |
|---|---|
| Unity'de derleme hatası 0 | **Doğrulanmadı.** Proje Unity'de hiç açılmadı. Yalnızca Unity API taklitlerine karşı derlendi. |
| Çalışma anı istisnası 0 | **Doğrulanmadı.** Oyun hiç çalıştırılmadı. |
| PlayMode testleri (gerçek fizik, NavMesh, geçişler) | **Yazıldı, çalıştırılmadı.** |
| Bot her bölümü 10 kez oynar | **Gerçek oyunda çalıştırılmadı.** Yalnızca kural simülasyonunda (Unity fiziği ve NavMesh olmadan) çalıştı. |
| Her ekranın görüntüsü, taşma düzeltmesi | **Görüntü alınmadı.** Yerleşim elle hesaplandı; otomatik denetim testi yazıldı ama çalıştırılmadı. |
| Xcode projesi hatasız derlenir | **Xcode projesi üretilmedi.** Teslimde yok. |
| iPhone 12'de 60 FPS | **Ölçülmedi.** |
| Android sürümü | **Derlenmedi.** Ayarlar ve derleme adımı yazıldı. |
| GitHub derleme hattı | **Hiç çalıştırılmadı.** Minik Fabrika'nın çalışan hattından uyarlandı; depo ve gizli değerler olmadan denenemez. |

## Unity'de ilk açılışta bakılacak riskler
1. **URP kurulumu** (`ProjectSetup.SetupUrp`) yansımayla yazıldı. Çalışmazsa nesneler pembe görünür: URP varlığını elle üretip Graphics ve Quality ayarlarına ata.
2. **Paket sürümleri** (`Packages/manifest.json`): URP 17.0.3, uGUI 2.0.0, Test Framework 1.4.5. Editör kendi sürümüne çekebilir.
3. **Unity 6 adları**: `PhysicsMaterial`, `Rigidbody.linearVelocity/linearDamping`. Unity 2022'de derlenmez.
4. **NavMesh**: Sandıkların "Not Walkable" (alan 1) kaynağı olarak oyulması ve ajanın kenara 0,4 m mesafesi.
5. **Düşmanın Rigidbody ↔ NavMeshAgent geçişi**: geçiş anında titreme ya da zıplama olabilir.
6. **Kalkanlı'nın devrilmesi** ve devrikken kapsülün kayma davranışı.
7. **Yazı tipi**: `LegacyRuntime.ttf` içinde Türkçe harfler (İ, Ğ, Ş) ve cihazdaki yedek yazı tipi.
8. **Sis**: derlemede sis shader varyantlarının atılmaması için sahnede sis açık kaydediliyor.

## Yalnızca gerçek cihazda doğrulanabilenler
1. **Eğim yönleri**: telefonu sağa/ileri yatırınca düşmanların beklenen yöne kayması. Tersse `tilt.invertRoll` / `tilt.invertPitch`.
2. Yatay sol ve yatay sağ tutuşta ivmeölçer eksenleri; telefonu düz ya da dik tutarken basma anı sıfırlaması.
3. 3° ölü bölge ve 18° sınırın elde verdiği his; sensör gürültüsü.
4. Çoklu dokunma: joystick + nişan + EĞ aynı anda; dokunma alanlarının parmağa uygunluğu.
5. Çentik/Dynamic Island güvenli alanı; iPhone SE ve farklı Android ekran oranları.
12. Android: ivmeölçer eksenleri ve örnekleme hızı cihazdan cihaza değişir; düşük uçlu cihazlarda kare hızı; titreşim izni.
6. Titreşim (`Handheld.Vibrate`) ve sessiz moddaki davranış.
7. Arama gelince duraklama (`OnApplicationPause`); arka plandan dönüş.
8. Ses: üretilen seslerin hoparlörde duyulurluğu, döngü dikişleri, ses kısma.
9. 60 FPS, ısınma, pil; 8 düşman + yağmur + efektlerle kare süresi.
10. 40 ms isabet duraklaması ve yarı hız geçişinin hissi; nişan hassasiyeti varsayılanı.
11. İmzalama, kurulum, ilk açılış süresi.

## Görsel paket (`gorsel` dalı)
- Düşman pozları Unity dışında çizilip gözle bakıldı. Deniz, gölge, silah, dekor, su sıçraması ve kaçış sahnesi **hiç görülmedi**.
- Hareketin akıcılığı ve pozlar arası geçişler yalnız çalışan oyunda değerlendirilebilir.
- Kare hızı: düşman başına yaklaşık 20 parça, gölge ve her kare güncellenen deniz yükü ölçülmedi.
