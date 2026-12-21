# KARARLAR

Soru sormadan, belirsizlikte en basit çözüm seçilerek verilen kararlar.

## Ortam
1. **Unity ve Xcode yoktu.** Çalışma ortamı Linux; Unity Editor kurulamıyor, Xcode yalnızca macOS'ta çalışır, bağlı bilgisayar Windows. Bu yüzden "derle, test et" adımı Unity yerine `Tools/Headless` ile yapıldı; Xcode projesi üretilemedi. Ayrıntı: `DOGRULANAMAYANLAR.md`.
2. Kural mantığı Unity'den bağımsız `Core` katmanına ayrıldı ki Unity olmadan gerçekten çalıştırılıp test edilebilsin.

## Kontrol
3. Sensör olarak **ivmeölçer** (`Input.acceleration`, yumuşatılmış) kullanıldı; Unity bu değeri ekran yönüne göre verir. Jiroskop kullanılmadı.
4. Enerji ve eğim **gerçek zamanla** ölçülür (yavaş çekimden etkilenmez): 4 sn kullanım, 6 sn dolum. Enerji bitince EĞ'yi bırakıp yeniden basmak gerekir.
5. Sensör açıkken sürükleme yok sayılır; sensör yoksa/kapalıysa EĞ'den 80 pt sürükleme = 18°.
6. Joystick sol yarıda dokunulan yerde belirir (yüzen joystick).
7. Nişan yardımı Mıknatıslı'da gövde ve ayak noktasından nişana yakın olanı seçer.
8. Eski Input Manager kullanıldı (ek paket yok).

## Oynanış
9. **Oyuncu kenardan düşmez**; hareket güverte sınırına kırpılır. Kenarlar düşmanlar ve variller için açıktır.
10. **Bölüm süresi:** Verilen düşman sayılarıyla 2–3 dk tutmuyor (kural simülasyonunda ortalama 34–93 sn). Düşman sayıları öncelikli tutuldu; doğma aralığı `waves[].interval` ile ayarlanır.
11. Kalkan öndeki ±60°'yi korur. Kalkanlı kayarken/devrilmişken korumaz.
12. "Ayak isabeti" = boyun alt %30'una isabet. Bir atış en fazla 1 ayak isabeti sayılır (pompalı tek atışta 2 saymaz).
13. Kayma ivmesi his için 3 katına çıkarıldı (`tilt.slideBoost`); yoksa 4 sn'lik enerji geniş güvertede düşmanı kenara taşımaya yetmiyor.
14. Eğim bittikten sonra 5 sn içinde NavMesh'e dönemeyen düşman düşmüş sayılır (takılma önlemi).
15. Variller hızla çarptığı düşmanı 1,2 sn kaydırır; oyuncuya hasar vermez.
16. Pompalı 4. bölümde verilir, sonraki bölümlerde de kalır.
17. Helikopter 5 sn'de iner; 3 m yarıçaplı piste giren oyuncu kazanır. Süre sınırı yok.
18. Ölünce "Kaybettin" ekranı çıkar; "Tekrar Dene" bölümü baştan başlatır.
19. Oyuncu denize yakın doğan düşmanla karşılaşmasın diye düşman oyuncuya 8 m'den yakın doğmaz; uzak uç doluysa yakın uçtan doğar.
20. İsabette 40 ms duraklama `Time.timeScale = 0` ile yapılır.

## Teknik
21. Tek sahne, tek `GameRoot` nesnesi; geri kalan her şey kodla kurulur.
22. NavMesh çalışma anında `NavMeshBuilder.BuildNavMeshData` ile üretilir (AI Navigation paketi yok).
23. Özel katman tanımlanmadı; hazır katmanlar kullanıldı (düşman = Water, oyuncu = Ignore Raycast).
24. `ParticleSystem` yerine havuzlanmış küpler; yağmur tek mesh. Sis `RenderSettings` ile.
25. Gökyüzü: düz sis rengi + eğimle dönen bulut ve ufuk bandı.
26. URP varlığı editör scriptinde yansımayla kurulur (paket API'sine derleme bağımlılığı olmasın diye).
27. Titreşim `Handheld.Vibrate()` (tek tip). Farklı şiddetler için Core Haptics eklentisi gerekir, eklenmedi.
28. Kayıt `PlayerPrefs` içinde düz metin; bozuk veri varsayılana döner.
29. Deniz seviyesi -7 m: 18° eğimde deniz düzlemi 40 m'lik güverteyi kesmesin diye.
30. Kod tanımlayıcıları İngilizce/ASCII, arayüz Türkçe. iPad de desteklenir.
