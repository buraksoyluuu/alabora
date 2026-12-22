# Test sonuçları

Tarih: 2026-12-22. Ortam: Linux, .NET 8 SDK. **Unity ve Xcode yok.**
Aşağıdakiler yalnızca `Tools/Headless/check.sh` çıktısıdır; Unity içinde hiçbir test çalıştırılmadı.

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

## 4. Yazıldı ama çalıştırılmadı (Unity gerekir)
`Assets/Tests/PlayMode/PlayTests.cs`:
- `Bot_HerBolumu10KezOynar_Takilmaz`
- `Egim_KosucuKayarDenizeDuser_OyuncuVeGeometriSabit`
- `Egim_BitinceDusmanNavMesheDoner`
- `Enerji_4SaniyedeBiter_EgimKendiligindenBiter`
- `Gecisler_Duraklatma_Kayit`
- `Ekranlar_TasmaVeUstUsteBinmeYok_GoruntuAlinir`

Çalıştırma komutları `README.md` içinde.
