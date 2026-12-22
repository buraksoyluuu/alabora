# Doğrulanamayanlar

Unity derlemesi, testler, bot ve ekran görüntüleri doğrulandı (bkz. `TEST_SONUCLARI.md`). Kalanlar:

- Xcode'da imzalı derleme ve TestFlight: App Store Connect kaydı bekliyor.
- Telefonda hiç çalıştırılmadı; iPhone 12'de 60 FPS ölçülmedi.
- Kaçış sahnesinin görüntüsü alınmadı (bot sahneyi hatasız tamamladı).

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
