# Test sonuçları

## 0.9.11 (iOS 1.0.4, derleme 205; Android kod 204) - 30.12.2026
- Kural testleri 76/76, motor testleri tam tur gecti, emulator gecti.
- Ilk tam turda ULTRA dugmesi dolunca buyurken bomba dugmesine degiyordu: yeri degisti, olcen test eklendi.
- Yeni: iPhone'da guncelleme adresi App Store, magaza puan istegi, reklam iznini degistirme, Turkce dil listesi.
- Olculmedi: gercek telefonda akicilik ve sesler; gercek Avrupa izin penceresi.

## 0.9.10 (iOS 1.0.3): ULTRA silahlar, yeni mağaza, kişisel bildirim

- Kural testleri: 75/75.
- Dört ULTRA gerçek bölümde denendi: hepsi düşman indiriyor, 8 saniyede bitiyor, asıl silah geri geliyor.
- Bot ölçümü (kariyer 10. akın, 150 sn, 5 tur): ultrasız 8 saniyede 4,6 düşman. POSEIDON 5,7; KASIRGA 6,5; ÇAPA 5,8 (ölçümden sonra güçlendirildi, yeniden ölçülmedi); ŞİMŞEK 7,4.
- 18 bölüm x 3 tur bot: 51/54 kazanma, takılan tur yok.
- Bildirim: 3.000 rastgele oyuncu durumunda günde en çok bir, 10-21 arası, tekrarsız, İngilizcesi tam.
- "Denize dök" görevi sayı dolmadan bitmiyor; hiç denize dökmeyen oyuncu dört takviyeden sonra yine de geçiyor.
- Ölçülmedi: gerçek telefonda kare hızı, ultra seslerinin hoparlörden duyuluşu.

## 0.9.9 / iOS 1.0.2 (2026-12-27)
- 0.9.8 bağımsız puanı (5 ajan, görüntü ve kurallarla, oynamadan; kıyas CoD Mobile): heyecan 7,4; eğlence 7,4; ödül 7,4; derinlik 7,0; memnuniyet 6,7; görsellik 6,4; hissiyat 6,2. Ortalama 6,9 (0.8.0: 6,6).
- Kural testleri 70/70, Unity oynanış testlerinin hepsi geçti.
- Bölüm başına en çok üç denemede bütün zayıf tipler 12/12 bölümü geçiyor.
- İlk denemede (iki ölçüm toplamı, 24 bölüm): kötü nişancı 17 -> 20. Eğmeyi keşfetmeyen 17 -> 18: örnek yatış galibiyeti ölçülebilir artırmıyor, amacı öğretmek (bot öğrenemez).
- USTA ve EFSANE (16 bölüm): Usta bot 12 ve 9, 16 yaş 10 ve 7.
- Yeni kapatma adları: EgmeOrnegi, OtoNisan, Efsane.
- iOS sürüm adı App Store'daki 1.0'dan büyük olmalı (beta.yml ios_surum); yoksa TestFlight'ta görünmez.

## 0.9.8 (2026-12-27)
- 0.9.7 mağazaya gitmedi: sanal telefonda bot 18. bölümde takıldı. Neden bulundu: oyuncu güvertenin altına düşüyor, bölüm bitmiyordu. Oyuncu artık bulunduğu yere geri konur (Y_GuverteAltinaDusen_GeriDoner). 18. bölüm ayrıca 40 kez oynandı: 39 galibiyet, takılma yok.
- 0.9.7'nin zayıf telefon çizimi bu sürümde. Sanal telefonda (yazılımla çizim) deniz 203 -> 127 ms, güverte 173 -> 104 ms, sahne 239 -> 119 ms.
- 13 yenilik, her biri `features_off` uzak ayarıyla kapatılabilir: VurusHissi, SonDusman, NisanYardimi, ZaferSirasi, Ustalik, AzKaldi, AkilliZorluk, AkinKarti, Huner, MermiIzi, KirikSandik, BuyukSicrama, BolumAcilisi.
- Kural testleri 67/67. Unity oynanış testleri 42/43 (tek hata: İngilizce kart başlığı), düzeltmeden sonra o test de geçti.
- Oyuncu tipleri, 1-12. bölüm (tek deneme, zorluk oyuncuya göre artarken): acemi 10/12, heyecanlı 11/12, 16 yaş 10/12, yetişkin 11/12, Usta 12/12, kötü nişancı 7/12, eğmeyi keşfetmeyen 5/12, hiç ateş etmeyen 5/12. İlk denemede acemi 8/12'ydi; akıllı zorluk yumuşatıldı.
- KUZEY (6 bölüm x 2): acemi 7, heyecanlı 10, 16 yaş 11, Usta 10, yetişkin 7. Sonra 9. ve 15. bölüm yumuşatıldı: acemi 5/6 ve 4/6.
- USTA zorluk sertleşti: Usta bot 15/15, 16 yaş 11/15.
- Kariyer, acemi bot 8'er koşu: yeniliklerle ortalama 10,3. akın, yeniliklersiz 7,6.
- Özel oyun botu: 112 tur, takılma yok.
- Ölçülmedi: gerçek telefonda kare hızı, eğim hissi, titreşim, ses; gerçek mağaza satın alması.

## 0.9.6 (2026-12-26)
- 0.9.5 mağazaya gitmedi. İlk denemede sanal telefonda bot 18. bölümde takıldı; ikincide bot bütün bölümleri bitirdi ama oyunun ilk açılışı öne gelmedi.
- 18. bölüm Unity'de 37 kez oynandı: 36 galibiyet, takılma yok. Takılmanın kesin nedeni yinelenemedi; kenar dışında kalan askerin bölümü kilitleyebildiği bulundu ve düzeltildi (A_KenardaTakilan_BolumuKilitlemez).
- İngilizce: 9 ekran ve oynanış testi ikinci dilde geçti, çevrilmemiş metin kalmadı.
- Actions 51867465499: kural testleri 60/60, Unity oynanış testleri, Android emülatörü ve paket testi geçti; Play iç test ve TestFlight'a yüklendi, Play kapalı testi incelemede.
- iOS 1.0 (derleme 141, Actions 51867491914): Unity 41/45, 4 test elle çalıştırıldığı için atlandı; TestFlight'ta.
- Ölçülmedi: gerçek telefonda kare hızı, eğim hissi, titreşim, ses; gerçek mağaza satın alması.

## 0.9.0 (2026-12-25, Actions 51743129253)
- Kural testleri 54/54, Unity oynanış testleri 22/22, Linux paket testi ve Android emülatörü geçti. Google Play iç testte.
- Özel oyun botu: dört moddan sekiz bölüm, ikişer tur; hiçbiri takılmadı.

## 0.8.0 (2026-12-25)
- Kural testleri 52/52.
- Oyuncu tipleri (12 bölüm x 2 tur): ateş edip eğen altı tip 142/144; eğmeyi keşfetmeyen 11/24; hiç ateş etmeyen 12/24. USTA zorluk 30/30.
- Kariyer: 13 yaş acemi 15., 16 yaş hızlı 15., Usta 25. akın (önceki koşuda 8, 25, 20).
- Unity oynanış testleri 20/20; Linux paket testi geçti. Android emülatörü: doğum yılı, OYNA, DEVAM ET, dürbün, ateş ve bot 12 bölüm hatasız (menü tanıma denetimi çentik payı yüzünden yanlış alarm verdi, düzeltildi; görüntüler gözle doğrulandı).
- Bağımsız değerlendirme (5 ajan, ekran görüntüsü ve kurallarla, oynamadan): heyecan 7,0; eğlence 7,0; görsellik 6,9; derinlik 6,6; memnuniyet 6,4; ödül 6,2; hissiyat 6,1. En çok yinelenen sorun: iki mekân az.
- Ölçülmedi: gerçek telefonda kare hızı, eğim hissi, titreşim, ses; gerçek mağaza satın alması.

## 0.7.0 (2026-12-24)
- Kural testleri 49/49, Unity oynanış testleri 17/17, Android emülatör ve paket testi geçti.
- Oyuncu tipleri: ateş edip eğen altı tip 144/144; eğmeyi keşfetmeyen 11/24; hiç ateş etmeyen 12/24. USTA zorlukta 29/30.
- Kariyer: acemi 10., 16 yaş 15. akında bitti; Usta bot 240 sn (gerçek) sınırında 32. akında hâlâ ayaktaydı.
- Önceki turda acemi bot 8. bölümde bir kez takıldı; 40 tekrarda yinelenmedi, kesin nedeni bulunamadı. Bot artık siperde kalan hedefi arıyor, akın sayacına güvence eklendi.
- Ölçülmedi: gerçek telefonda kare hızı, su ve ışığın telefon yatışına tepkisi, titreşim.

## 0.6.0 (GitHub Actions 51577481005, 2026-12-24, `main` d2f553c)
| Denetim | Sonuç |
|---|---|
| EditMode | 47 / 47 |
| PlayMode (motor) | 17 / 17 |
| Android emülatörü: OYNA, DEVAM ET, kuşbakışı, ateş; bot 12 bölüm | geçti |
| Google Play iç test | yüklendi |

- Ateş eden ve eğen altı tip: 144 turun 144'ü (12 bölüm x 2 tur). Aynı dengeyle önceki koşuda 13 yaş acemi 22/24, yetişkin 23/24.
- Eğmeyi keşfetmeyen 9/24, hiç ateş etmeyen 12/24.
- Kariyerde ulaşılan akın: 13 yaş acemi 4, 10 ve 12 (üç koşu); 16 yaş hızlı 16-20; Usta 13-25. Hepsi sonunda yenildi.
- Ölçülmedi: Kaptan'ı indirme süresi, gerçek telefonda dron ve halat hissi, kalp sesinin hoparlörde duyulması.

## 0.5.0 (GitHub Actions 51466728726, 2026-12-24, `main` 2e8703e)
| Denetim | Sonuç |
|---|---|
| EditMode | 44 / 44 |
| PlayMode (motor) | 15 / 15 |
| Android emülatörü: OYNA'ya dokunma, YÜKLENİYOR, oyun, ateş; bot 12 bölüm | geçti (görüntüler gözle bakıldı) |
| Google Play iç test | yüklendi |

Yapay oyuncu tipleri (tip başına 12 bölüm x 2 tur):
- 13 yaş acemi, 13 yaş heyecanlı, 16 yaş hızlı, Usta, yetişkin, kötü nişancı: 24/24.
- Eğmeyi keşfetmeyen: 9/24 (3-7 ve 9. bölümü geçemez).
- Hiç ateş etmeyen (yeni): 12/24; 5, 6, 8, 10, 11 ve 12. bölümü geçemez.
- Sonsuz mod: acemi ve hızlı tip yenilir, Usta süre sonuna kadar dayanır.
- USTA zorluğu: iki tip de 15/15; hâlâ kolay.

Bağımsız ajanlar, 3. tur (13, 15, 17, 24, 41 yaş): heyecan 7 / 6,5 / 6,5 / 6,5 / 6,5 (ort. 6,6), derinlik 5,5 / 5 / 6 / 5,5 / 5 (ort. 5,4). Elle oynamadılar; kural, ölçüm ve görüntüyle puanladılar. Puanlar son düzeltmelerden öncedir.

Bilinen: önceki koşuda emülatör denetimi menüde kalan oyunu yanlışlıkla geçirdi; denetim düğme rengine çevrildi.
Ölçülemeyen: gerçek telefonda ada akıcılığı, eğme hissi, titreşim.

## Gerçek Unity (GitHub Actions, Unity 6000.0.58f2, 2026-12-22, `gorsel` a94a0be)
| Denetim | Sonuç |
|---|---|
| Unity derleme hatası | 0 |
| EditMode testleri | 28 / 28 geçti |
| PlayMode testleri (fizik, NavMesh, geçişler, 7 ekran x 3 cihaz ölçüsü) | 7 / 7 geçti |
| Bot, 6 bölüm x 10 tur | 60 tur kazanmayla bitti, takılma yok |
| Android APK | üretildi |
| iOS Xcode projesi | üretildi; Xcode'da imzalı derleme, App Store Connect kaydı olmadığı için yapılmadı |

Bot bulgusu: tur başına denize düşen düşman ortalaması 0 ile 1,1 arasında ve bot neredeyse hiç can kaybetmiyor. Bu ayarla eğim kazanmak için gerekli değil.
Görüntüler ve `bot.csv`: `ci-cikti-gorsel` dalı.

---
Aşağısı Unity'siz ön denetimdir.

## Ön denetim (Unity'siz)

Tarih: 2026-12-22. Ortam: Linux, .NET 8 SDK. **Unity ve Xcode yok.**
Aşağıdakiler yalnızca `Tools/Headless/check.sh` çıktısıdır; gerçek Unity sonuçları yukarıdadır.

## 1. Derleme denetimi (Unity API taklitlerine karşı)
Kapsam: `Assets/` altındaki 28 C# dosyasının tamamı (Core, Game, Editor, EditMode ve PlayMode testleri), C# 9.
Sonuç: **hata 0.**
Sınır: Taklitler elle yazıldı. Yazım, tip ve imza tutarlılığını yakalar; gerçek Unity API'siyle farkı yakalamaz.

## 2. Kural testleri (Assets/Tests/EditMode/CoreTests.cs, gerçekten çalıştırıldı)
```
GECTI   Egim_OluBolgeAltiYokSayilir
GECTI   Egim_EnFazla18Derece
GECTI   Egim_BasmaAnindakiDurusSifirdir
GECTI   Egim_YercekimiYonuAciKadarDoner_GeometriDonmez
GECTI   Enerji_4SaniyeKullanim
GECTI   Enerji_6SaniyedeDolar_BitinceBirakmadanCalismaz
GECTI   Zaman_EgerkenYariHiz
GECTI   Kayma_Kosucu8Derece
GECTI   Kayma_Kalkanli14Derece
GECTI   Kayma_MiknatisliAncakIkiAyakIsabetindenSonra
GECTI   Silah_Tabanca
GECTI   Silah_Pompali
GECTI   Hasar_KalkanOndenKorur
GECTI   Oyuncu_CanVeYenilenme
GECTI   Dusman_SayilarTasarimaUyar
GECTI   Bolumler_DusmanSayilari
GECTI   Dalga_AyniAndaEnFazla8_VeHepsiDogar
GECTI   Dalga_DogamazsaTekrarDener
GECTI   Kayit_YazOku
GECTI   Kayit_BozukVeriVarsayilanaDoner_KilitSinirlari
GECTI   Gecis_TumAkis
GECTI   Gecis_IzinsizlerReddedilir
GECTI   Poz_TumDurumlarGecerli_AyakZemineBasar
GECTI   Animasyon_AyakKaymaz_AdimHizaUyar
GECTI   Silah_GorunumuDinlenmedeSabit_DolumdaHareketli
GECTI   Deniz_DalgaSinirli_GuverteyiAsmaz
GECTI   Simsek_TekDarbe
GECTI   Ses_HerSesAyriVeGecerli
Kural testleri: 28 gecti, 0 kaldi
```
Kapsam: eğim (ölü bölge, 18° sınır, basma anı sıfırı, yerçekimi yönü), enerji (4 sn / 6 sn), kayma eşikleri (8°, 14°, 2 ayak isabeti),
hasar (silah sayıları, kalkan, can yenilenmesi), kayıt (yaz-oku, bozuk veri), geçişler, dalgalar (en fazla 8, bölüm sayıları), ses üretimi.

## 3. Kural simülasyonu (bot, her bölüm 10 tur)
Gerçek oyun değildir: Unity fiziği ve NavMesh yerine basit 2B hareket kullanır; yalnızca Core kurallarını oynatır.
```
Bolum 1: 10 turda 10 kazanma, 0 kaybetme, ort. sure 34 sn
Bolum 2: 10 turda 10 kazanma, 0 kaybetme, ort. sure 47 sn
Bolum 3: 10 turda 10 kazanma, 0 kaybetme, ort. sure 50 sn
Bolum 4: 10 turda 10 kazanma, 0 kaybetme, ort. sure 57 sn
Bolum 5: 10 turda 10 kazanma, 0 kaybetme, ort. sure 51 sn
Bolum 6: 10 turda 10 kazanma, 0 kaybetme, ort. sure 93 sn
Simulasyon: takilan tur = 0
```
60 turun hepsi kazanma ya da kaybetmeyle bitti, takılan yok. Tur dökümü: `TestSonuclari/kural_simulasyonu.csv`.
Not: Bot bu modelde hep kazanıyor; bu, gerçek oyunun zorluğu hakkında bir şey söylemez.

## 4. PlayMode test listesi (gerçek Unity'de çalıştırıldı)
`Assets/Tests/PlayMode/PlayTests.cs`:
- `Bot_HerBolumu10KezOynar_Takilmaz`
- `Egim_KosucuKayarDenizeDuser_OyuncuVeGeometriSabit`
- `Egim_BitinceDusmanNavMesheDoner`
- `Enerji_4SaniyedeBiter_EgimKendiligindenBiter`
- `Gecisler_Duraklatma_Kayit`
- `Ekranlar_TasmaVeUstUsteBinmeYok_GoruntuAlinir`

Çalıştırma komutları `README.md` içinde.

## 0.2.0: oyuncu tipi botlar (gercek Unity, tip basina bolum basina 4 oyun)
```
tip                     B1            B2            B3            B4            B5            B6        
8 yas acemi          4/4  30s d39% 4/4  47s d20% 2/4  52s d42% 3/4  70s d36% 2/4  61s d27% 1/4  85s d31%
10 yas heyecanli     4/4  26s d32% 4/4  45s d14% 3/4  49s d46% 3/4  59s d43% 4/4  66s d37% 2/4 103s d29%
12 yas hizli         4/4  24s d10% 4/4  42s d 6% 4/4  49s d29% 3/4  55s d19% 4/4  62s d12% 4/4  98s d12%
15 yas usta          4/4  23s d10% 4/4  39s d 2% 4/4  52s d20% 4/4  55s d10% 4/4  61s d10% 4/4  96s d16%
Yetiskin ara sira    4/4  26s d 3% 4/4  43s d10% 3/4  55s d37% 4/4  64s d31% 3/4  62s d18% 2/4  79s d24%
Egmeyi kesfetmeyen   4/4  26s d 0% 4/4  45s d 0% 1/4  34s d 0% 1/4  35s d 0% 1/4  57s d 0% 1/4  47s d 0%
Yalniz egen          4/4  33s d57% 4/4  47s d58% 3/4  53s d69% 1/4  54s d62% 2/4  67s d51% 1/4  80s d50%
```
kazanma/oyun, ortalama sure, denize dokulen dusman payi. Botlar oynayis bicimini taklit eder; begeniyi olcmez.

## 0.3.0: oyuncu tipi botlar (13+ hedefiyle yeni tipler)
```
tip                     B1            B2            B3            B4            B5            B6        
13 yas acemi         4/4  43s d37% 4/4  62s d33% 4/4  76s d40% 4/4  76s d50% 2/4  70s d30% 3/4  93s d31%
13 yas heyecanli     4/4  40s d39% 4/4  61s d30% 4/4  73s d37% 3/4  72s d39% 4/4  77s d26% 4/4 101s d42%
16 yas hizli         4/4  40s d25% 4/4  58s d11% 4/4  69s d29% 4/4  68s d33% 4/4  74s d22% 4/4  97s d21%
Usta                 4/4  37s d16% 4/4  55s d 8% 4/4  67s d15% 4/4  68s d18% 4/4  74s d12% 4/4  91s d19%
Yetiskin ara sira    4/4  42s d18% 4/4  61s d16% 4/4  74s d36% 3/4  78s d35% 3/4  74s d20% 2/4  78s d29%
Egmeyi kesfetmeyen   4/4  44s d 0% 4/4  62s d 0% 1/4  44s d 0% 1/4  43s d 0% 1/4  62s d 0% 1/4  49s d 0%
Yalniz egen          4/4  49s d64% 4/4  64s d58% 3/4  63s d72% 3/4  75s d63% 3/4  75s d62% 1/4  71s d59%
```

## 0.9.1 ve 0.9.2 (25 Aralık)
- 0.9.1 ayrı yüklenmedi; içeriği (BATAN GEMİ, FİTİL, BORDA) 0.9.2 ile çıkar.
- `B_GeriBildirim_092`: 12 geri bildirimin ekran ve davranış testi. Geçti.
- El bombası: çizilen daire ile patlama yeri arası 4,0 m'de 0,20 m; 7,5 m'de 0,39 m; 10,1 m'de 0,42 m; 21,8 m'de 0,35 m.
- `A_Kuzey_BuzdaKayma`, `Bot_OzelOyun_HicbirBolumTakilmaz`, `Bot_HerBolumuOynar_Takilmaz`: geçti.
- Ölçülmedi: gerçek telefonda kare hızı, eğme ve titreşim hissi, ses, gerçek satın alma, Android klavyesi.

## 0.9.3 (25 Aralık)
- 0.9.2 mağazaya çıkmadı: emülatör denemesi KUZEY'in ilk doku yüklemesini takılma saydı (yanlış alarm). İçeriği 0.9.3'te.
- `A_KuzeyHikaye`, `B_GeriBildirim_092` ve altı eski ekran/oynanış testi geçti. `Bot_HerBolumuOynar`: 18 bölüm, 3 tur, takılma yok.
- Oyuncu tipi botlar, KUZEY (kazanma, ortalama alınan hasar, denize dökülen payı):
```
13 yas acemi           2/2 h84 d67%| 2/2 h79 d71%| 1/2 h82 d85%| 1/2 h92 d78%| 2/2 h89 d82%| 1/2 h200 d76%|
13 yas heyecanli       2/2 h5 d87%| 2/2 h0 d96%| 2/2 h12 d86%| 2/2 h0 d90%| 2/2 h147 d83%| 2/2 h152 d84%|
16 yas hizli           2/2 h11 d71%| 2/2 h18 d74%| 2/2 h55 d82%| 2/2 h12 d76%| 2/2 h27 d78%| 2/2 h90 d61%|
Usta                   2/2 h0 d60%| 2/2 h0 d62%| 2/2 h12 d72%| 2/2 h0 d76%| 2/2 h6 d65%| 2/2 h10 d56%|
Yetiskin ara sira      2/2 h45 d60%| 2/2 h36 d81%| 1/2 h137 d81%| 2/2 h33 d83%| 1/2 h187 d76%| 2/2 h185 d65%|
Egmeyi kesfetmeyen     1/2 h143 d30%| 0/2 h209 d30%| 0/2 h223 d15%| 2/2 h75 d26%| 0/2 h185 d38%| 0/2 h252 d11%|
Kotu nisanci, cok egen 2/2 h0 d98%| 2/2 h0 d99%| 2/2 h18 d97%| 2/2 h54 d99%| 1/2 h146 d91%| 0/2 h219 d98%|
Hic ates etmeyen       2/2 h5 d99%| 2/2 h0 d99%| 2/2 h18 d99%| 0/2 h186 d99%| 0/2 h693 d99%| 0/2 h260 d99%|
```
Botlar oynayış biçimini taklit eder; beğeniyi ölçmez.

## 0.9.4 (25 Aralık)
- `A_Vitrin_360_SilahKesilmez`, `A_Kariyer_KuzeyeGecer`, `Bot_OzelOyun` (105 oyun) geçti.
- EĞ dengesi, ilk 12 bölüm (kazanma, alınan hasar, denize dökülen %):
```
13 yas acemi           1/1 h21 d49| 1/1 h28 d44| 1/1 h71 d66| 1/1 h14 d81| 1/1 h77 d66| 1/1 h24 d81| 1/1 h21 d74| 1/1 h44 d57| 1/1 h51 d75| 1/1 h67 d60| 1/1 h115 d78| 1/1 h108 d61|
13 yas heyecanli       1/1 h0 d91| 1/1 h0 d66| 1/1 h0 d83| 1/1 h0 d70| 1/1 h0 d53| 1/1 h21 d59| 1/1 h14 d83| 1/1 h7 d68| 1/1 h14 d80| 1/1 h42 d82| 1/1 h103 d78| 1/1 h73 d67|
16 yas hizli           1/1 h7 d66| 1/1 h0 d49| 1/1 h0 d49| 1/1 h0 d74| 0/1 h127 d37| 1/1 h24 d45| 1/1 h7 d62| 1/1 h21 d33| 1/1 h28 d79| 1/1 h24 d66| 1/1 h10 d69| 1/1 h21 d38|
Usta                   1/1 h0 d49| 1/1 h0 d33| 1/1 h0 d44| 1/1 h0 d52| 1/1 h64 d46| 1/1 h0 d40| 1/1 h0 d58| 1/1 h28 d66| 1/1 h7 d80| 1/1 h0 d53| 1/1 h10 d78| 1/1 h35 d41|
Yetiskin ara sira      1/1 h84 d8| 1/1 h28 d53| 1/1 h35 d49| 1/1 h14 d74| 1/1 h108 d39| 1/1 h51 d36| 1/1 h42 d70| 1/1 h14 d66| 1/1 h14 d77| 1/1 h17 d60| 1/1 h126 d72| 1/1 h90 d61|
Egmeyi kesfetmeyen     1/1 h63 d0| 1/1 h70 d5| 0/1 h100 d0| 0/1 h107 d24| 0/1 h124 d16| 0/1 h125 d0| 0/1 h152 d27| 1/1 h105 d12| 0/1 h200 d23| 0/1 h165 d12| 1/1 h169 d51| 0/1 h154 d18|
Kotu nisanci, cok egen 1/1 h0 d99| 1/1 h0 d99| 1/1 h35 d94| 1/1 h7 d93| 0/1 h141 d77| 1/1 h20 d72| 1/1 h7 d95| 1/1 h65 d78| 1/1 h14 d93| 1/1 h20 d82| 1/1 h162 d87| 0/1 h196 d82|
Hic ates etmeyen       1/1 h0 d99| 1/1 h0 d99| 1/1 h7 d99| 1/1 h7 d99| 0/1 h340 d99| 0/1 h290 d99| 0/1 h129 d99| 0/1 h270 d99| 1/1 h30 d99| 0/1 h490 d99| 0/1 h300 d99| 0/1 h210 d99|
SONSUZ 13 yas acemi 13 0/1 180 sn
SONSUZ 16 yas hizli 13 0/1 292 sn
SONSUZ Usta 13 0/1 398 sn
USTA zorluk 16 yas hizli 10 3/3 37 sn
USTA zorluk 16 yas hizli 12 2/3 60.3333 sn
USTA zorluk 16 yas hizli 3 3/3 45.3333 sn
USTA zorluk 16 yas hizli 6 3/3 59 sn
USTA zorluk 16 yas hizli 8 3/3 38 sn
USTA zorluk Usta 10 3/3 43.6667 sn
USTA zorluk Usta 12 3/3 65.6667 sn
USTA zorluk Usta 3 3/3 45.3333 sn
USTA zorluk Usta 6 3/3 56.3333 sn
USTA zorluk Usta 8 3/3 36.6667 sn
```
- KUZEY:
```
13 yas acemi           2/2 h73 d67%| 1/2 h72 d83%| 2/2 h43 d87%| 1/2 h82 d65%| 1/2 h191 d74%| 1/2 h165 d80%|
13 yas heyecanli       2/2 h56 d78%| 2/2 h6 d85%| 2/2 h36 d82%| 2/2 h52 d72%| 1/2 h122 d75%| 0/2 h237 d80%|
16 yas hizli           2/2 h16 d60%| 2/2 h12 d62%| 2/2 h55 d77%| 2/2 h44 d52%| 2/2 h110 d71%| 2/2 h187 d72%|
Usta                   2/2 h48 d46%| 2/2 h0 d73%| 2/2 h0 d76%| 2/2 h19 d57%| 2/2 h63 d67%| 2/2 h52 d69%|
Yetiskin ara sira      1/2 h93 d66%| 2/2 h0 d73%| 2/2 h37 d83%| 2/2 h123 d61%| 1/2 h189 d73%| 1/2 h153 d79%|
Egmeyi kesfetmeyen     1/2 h149 d28%| 1/2 h211 d33%| 0/2 h163 d26%| 2/2 h142 d23%| 0/2 h240 d35%| 0/2 h179 d22%|
Kotu nisanci, cok egen 2/2 h88 d89%| 2/2 h0 d99%| 1/2 h94 d95%| 0/2 h175 d85%| 0/2 h202 d81%| 0/2 h247 d90%|
Hic ates etmeyen       1/2 h164 d99%| 2/2 h0 d99%| 0/2 h167 d99%| 0/2 h205 d99%| 0/2 h453 d99%| 0/2 h471 d99%|
```
