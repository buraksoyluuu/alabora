# KARARLAR

Soru sormadan, belirsizlikte en basit çözüm seçilerek verilen kararlar.

## Ortam
1. **Unity ve Xcode yoktu.** Çalışma ortamı Linux; Unity Editor kurulamıyor, Xcode yalnızca macOS'ta çalışır, bağlı bilgisayar Windows. Bu yüzden "derle, test et" adımı Unity yerine `Tools/Headless` ile yapıldı; Xcode projesi üretilemedi. Gerçek derleme ve testler GitHub hattında yapılacak. Ayrıntı: `DOGRULANAMAYANLAR.md`.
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
19. Düşman oyuncuya 8 m'den yakın doğmaz; oyuncu uzak uçtaysa yakın uçtan doğar.
20. İsabette 40 ms duraklama `Time.timeScale = 0` ile yapılır.

## Teknik
21. Tek sahne, tek `GameRoot` nesnesi; geri kalan her şey kodla kurulur.
22. NavMesh çalışma anında `NavMeshBuilder.BuildNavMeshData` ile üretilir (AI Navigation paketi yok).
23. Özel katman tanımlanmadı; hazır katmanlar kullanıldı (düşman = Water, oyuncu = Ignore Raycast).
24. `ParticleSystem` yerine havuzlanmış küpler; yağmur tek mesh. Sis `RenderSettings` ile.
25. Gökyüzü: düz sis rengi + eğimle dönen bulut katmanı.
26. URP varlığı editör scriptinde yansımayla kurulur (paket API'sine derleme bağımlılığı olmasın diye).
27. Titreşim `Handheld.Vibrate()` (tek tip). Farklı şiddetler için Core Haptics eklentisi gerekir, eklenmedi.
28. Kayıt `PlayerPrefs` içinde düz metin; bozuk veri varsayılana döner.
29. Deniz seviyesi -8 m: 18° eğimde dalgalarla birlikte deniz 40 m'lik güverteyi kesmesin diye (testle denetlenir).
30. Kod tanımlayıcıları İngilizce/ASCII, arayüz Türkçe.

## iOS + Android ve derleme hattı (sonradan eklendi)
31. Android desteği eklendi: IL2CPP, ARM64 (test APK'sında x86_64 de), en düşük API 24, hedef API 36.
32. Paket kimlikleri Minik Fabrika düzeninde: iOS `app.alabora.game`, Android `com.kilimgames.alabora`. Depo değişkeniyle değiştirilebilir.
33. Derleme hattı Minik Fabrika'nın `beta.yml` ve `Fastfile` dosyalarından uyarlandı (GameCI, Unity 6000.0.58f2, fastlane). Reklam, satın alma, Firebase adımları alınmadı.
34. İlk sürüm yalnız iPhone (Minik Fabrika'daki gibi; iPad testi ve ekran görüntüsü gerekmesin).
35. Hattaki Apple kimlikleri (anahtar, issuer, ekip) dosyaya yazılmadı; depo değişkeninden okunur.
36. Sürüm 0.1.0; derleme numarası çalıştırma numarasından gelir.

## Görsel paket (`gorsel` dalı)
37. Low-poly ve "dış varlık yok" kuralı korundu; hareketler hazır klip değil, koddan hesaplanan pozlar (`Core/Rig.cs`).
38. Oyun kuralları, çarpışma kapsülü ve hasar sayıları değişmedi; iskelet yalnızca görüntü.
39. Yürüyüş fazı gerçek hızdan türetilir, ayak yerde kaymaz.
40. Vurulan düşman 1,6 sn'de yığılıp kaybolur; o sürede çarpışması kapalıdır ve "aynı anda 8" sayısına girmez.
41. Küçük güverte eşyaları yalnız güverteyle çarpışır; oyuncuyu, düşmanı ve mermiyi etkilemez.
42. Şimşek tek ve yumuşak darbedir, en sık 9 sn'de bir; "Ekran sarsıntısı" kapalıysa parlama, kamera ve silah salınımı olmaz.
43. Finalde helikoptere binince 5 sn'lik kaçış sahnesi oynar, sonra "Kazandın" açılır. Platform döndürülmez; batma etkisi deniz yükseltilerek verilir.
44. Işık gölgesi: tek kademe, 1024, 40 m; 4x MSAA. 60 FPS tutmazsa önce bunlar düşürülür (`ProjectSetup.TuneUrp`).
45. Tabanca menzili 20 m, pompalı 12 m (ilk hâli 60/25 m idi). Gerçek Unity testinde bot düşmanları doğduğu anda vuruyordu, eğime gerek kalmıyordu.

## OYNA hatası (0.1.0 (1))
- Kök neden: mobil pakette motor kodu ayıklanınca kodla eklenen çarpıştırıcılar yok oluyordu, `Decor.Build` boş nesneye düşüyordu. Eski APK'da emülatörde birebir görüldü.
- Çözüm: `stripEngineCode=false`, `link.xml`, çarpıştırıcılar açıkça ekleniyor.
- Kural: APK emülatörde OYNA'ya basılıp geçmeden TestFlight'a ya da Google Play'e sürüm gitmez (`emu.yml`).

## 0.2.0: gercekci gorunum
- Butun bolumler 11 x 34 m tek platformda; isik ve golge onceden dokulara islenir, telefonda yalniz lamba parlamasi, fener ve namlu alevi canli hesaplanir. Her bolumun havasi ayridir.
- Ana silah 20 mermili tufek; hedef nisandayken durbune gecer, egerken gecmez.
- Yeni dusman: uzaktan ates eden asker (ates etmeden 0,7 sn once kirmizi parlar).
- Ust uste kaybedene gorunmeyen yardim: hasar azalir, ayni anda gelen dusman azalir, ikinci kayiptan sonra kalkan 14 onden isabette kirilir. Kazaninca sifirlanir.
- Egmeyi hic denemeyene dugme nabiz atar; kaybedince eksigine gore ipucu cikar.
- Telefon yavaslarsa cozunurluk kendiliginden duser.
- Prims ile kurulan eski gorunum, varliklar eksikse yedek olarak durur.


## 0.3.0: telefon kayitlarindan cikan duzeltmeler
- Ates ve durbun oyuncuda (sagda); otomatik ates Ayarlar'da, kapali gelir. EG solda: egerken sag el nisan alir.
- Bolum acilirken ekranda duran parmak yok sayilmaz; hizli kaydirma da sayilir.
- Sarjoru oyuncu doldurur (mermi kutusu); bos sarjor ve son 3 mermide 2,5 sn hedefsizlik kendiliginden doldurur.
- Pompali: 14 x 8 hasar, 30 m menzil, 11 m sonrasi azalan hasar (once 10 x 8 ve 12 m idi; asker 13 m'den ates ettigi icin ulasmiyordu).
- Can cubugu %45 ustu yesil, %25 ustu turuncu, alti kirmizi; ekran kenari yalniz %25 altinda kanlanir.
- Hedef kitle 13+: kan yerine toz, asker ates edince yer degistirir, denize dokmek sarjor ve can verir.

## 0.3.1: seri egim ve basparmak duzeni
- Egim sifiri artik basma ani degil, oyuncunun son 0,9 sn'deki dogal tutusu: basarken ya da hemen once yapilan yatis kaybolmaz.
- Belirgin yatis en az 10 dereceden baslar (asker 8'de kayar); tam egim 0,15 sn'de gelir; egerken zaman 0,5 yerine 0,75.
- EG basili ama telefon duzse 0,22 sn sonra platform en yakin dusmanin kenarina kendisi 13 derece yatar.
- DURBUN ATES'in sag ustunde; EG joystick basparmaginin yay cizdigi yerde; DOLDUR ve DEGISTIR sol tarafta. Dusman 3,2 m'ye girince durbun kendiliginden iner.

## 0.3.2: ekran sallanmasi, gorunur isabet, geri gelen dusman
- 0.3.1'deki esikten sicrama kaldirildi (kayitta EG basiliyken ekran saniyede 11-12 kez yon degistiriyordu). Bir basis = tek yon: titreme yok sayilir, yalniz belirgin ters yatis cevirir. En kisa basis 0,9 sn surer. Yatarken durbun iner.
- Isabette kucuk kan piyi (mesafeyle buyur, iz birakmaz), nisan altinda hedefin cani, buyuk isabet isareti.
- Sandiga dayanan dusman yandan siyrilir; kenari gecen geri cekilmez; devrilip kalkan kalkanli kalkansiz kalkar.

## 0.4.0: helikopter, kacis, hareketli dusman
- Helikopter kendi modelimiz (gercek bir modelin kopyasi degil): Tools/Prototip/oy8.py. Denizden gelir, frenler, iner; acik kapisi oyuncuya bakar.
- Kacis sahnesi: platform batarken helikopter ufuktaki adaya ucar. Ada sonraki kismin duragidir.
- LevelCfg.hareket (0-1): nisan alinan dusman yana kacar, kosucu zikzak cizer, asker beklerken yer degistirir. 1. bolum 0'dir (ogretici), 2. bolumden itibaren 0,75-1.

## 0.5.0: ada, techizat, gorevler
- 2. kisim ADA (bolum 7-12): ormanli koyda karaya oturup ikiye bolunmus yuk gemisi. Oyun alani ayni 11 x 34 m, EG gemide de gecerli. Uzak ada panorama, yakin kiyi arazi + agac kartlari (Tools/Prototip/ada_*.py).
- Yeni dusman: nisanci (kulede, lazer, egince tutunur) ve Kaptan (yari candan once denize dusmez). Kirmizi varil patlar. Buyuk dalga gemiyi kendiliginden yatirir.
- Gorevler: 2 ve 10 denize dok, 8 nisanci avi, 9 hayatta kal 60 sn, digerleri temizle. Butun dusman bitince de kazanilir.
- Techizat sozu: her bolum sonunda odul (Techizat.Tablo). Pompali 3, tabanca 5, hafif makineli 6, yelek 8, delici mermi 9, seckin tufek 11; digerleri uc karttan bir gelistirme. Satin alma yok.
- Asker menzili 4. dususten sonra 13 m'den 20+ m'ye acilir; isabet sansi mesafe, yana hiz, comelme ve ziplamaya bagli (AtisKurali).
- COMEL ve ZIPLA eklendi. EG'e basan parmak suruklenince yurutur.
- Art arda (9 sn icinde) egince asker ve kosucularin %60i, ucuncude %80i egim bitene kadar tutunur; vurulunca birakir (+100). Buyuk dalgaya tutunamaz. 4. bolum: karanlikta 45 sn hayatta kal.
- Puan, bolum rekoru, sonsuz mod (6. bolumden sonra) ve USTA zorlugu.
- Takilma: her isabetteki 0,04 sn durus yalniz oldurmede; dusman, silah ve helikopter modelleri bolum acilirken karartma altinda bir kez cizilir.
- "Ates yokken mermi sesi" gok gurultusu ve varil dususuydu: ikisi yeniden yapildi; varil dususu titresim vermez. Titresim iPhone'da dokunsal motor, Android'de 14-55 ms.

## 0.6.0 (Burak'in video geri bildirimi, 2026-12-24)
- Kariyer (eski sonsuz mod): 5 akinda bir kademe (Kolay, Normal, Zor, Usta); 3. akinda Komutan, 5. akinda seviyesi artan Kaptan. Rekor her akinda, duraklatinca ve cikarken kaydedilir. Puan birikir, rutbe olur (rutbe basina +3 can, yalniz kariyerde).
- Can kendiliginden saniyede 10 ve en cok %60'a kadar dolar. Denize dokmek sarjor doldurmaz: +3 can, +%8 EG enerjisi.
- Sarjor: cikar, tak (mermi burada gelir), kur; her adimin sesi var.
- Oyuncu arkasinda 6 m guverteyle baslar. Yandan ve arkadan gelen halatla tirmanir; tirmanirken vurulan ya da egimde kalan denize duser.
- DRON: 3 sn tepeden bakis (zaman x0,3), 20 sn sarj; bastan acik, DRON PILI karti uzatir. Dronda ates edilmez.
- Bolum basinda 2,8 sn kusbakisi; dokununca gecilir, tekrar denemede gosterilmez.
- Dalga uyarisi ayri yerde ve dalga gecene kadar gorunur; dusman dalgasina "akin" denir.
- OYNA ekrani: Devam et, Kariyer, Bolumler. Odul ve gelistirme kartlari donerek acilir.

## 0.7.0: sert arayüz
- Bütün arayüz tek malzeme: ıslak, yıpranmış çelik (`Arayuz/Celik.shader`, `Levha.cs`). Şeker renk, çıkartma kontur ve yuvarlak köşe kullanılmaz.
- EĞ, ATEŞ ve DRON göstergelerindeki sıvı kalan enerji, mermi ve şarjdır; geminin yatışıyla yatar. Ayrı enerji çubuğu kaldırıldı.
- Dron termal kameraya geçti: düşman ısısıyla parlar, kalkan soğuktur, tür adı yazar. Kuşbakışında yalnız görüntü büyür, çarpışma aynı kalır.
- Ödül fotoğrafları oyunun kendi modellerinden Cycles ile çekildi.
- Kariyer, ulaşılmış kademeden başlatılabilir; atlanan kademelerin komutan ödülleri verilir, puan sıfırdan başlar.
- Günlük görev cihazın gününe göre seçilir, internet istemez; ödülü yalnız rütbe puanıdır.
- Başlık yazı tipi Big Shoulders (SIL Open Font License 1.1).

## 0.8.0: ilerleme, donanım ve gelir
- Kancasız asker her zaman kayar; kancalı bir kez ip atar, ip vurulursa ya da eğim 2 sn sürerse düşer. Düşen Kaptan yakınındakileri çeker.
- Dürbün eğilirken de açık kalır, yalnız nişan salınır (0.7.0'daki "eğince iner" kuralı kaldırıldı).
- Sol başparmak hareket, sağ başparmak silah ve donanım; düğmeler taşınır ve büyütülür, kayıtta yalnız fark tutulur.
- İlk bölümde yalnız yürü, zıpla, EĞ, dürbün, ATEŞ var; bomba ve çömelme 2., dron 3. bölümde açılır.
- Satılan silahın gücü ölçülür: ölümsüz bot, kariyer 10. akın, 150 sn (`Olcum_Silahlar`). "Daha güçlü" etiketi yalnız ölçüm destekliyorsa kullanılır. Rastgele kutu yok.
- SDK'lar `Assets/Sdk` altında ayrı derlemede; SDK'sız oyun eksiksiz çalışır. Reklam 1.0'a kadar Google deneme birimleriyle.
- Firebase kapısı hazır ama kapalı (`AL_FIREBASE`): ayar dosyaları gelince `Tools/firebase/bagla.py` bağlar ve başka uygulamanın dosyasını reddeder.
- Tüfekli asker 4,8 m'den yakına girmez, yer değiştirir.

## 0.9.0: ÖZEL OYUN
- OYNA içinde ÖZEL OYUN: İSYAN, TEK MERMİ, SİLAH MERDİVENİ, KARARTMA. Her modun bölümü bitmez; ilk 10 görev elle yazıldı, sonrası `OzelKurali` ile üretilir ve aynı numara hep aynı bölümü verir.
- Her 5. bölüm Kaptan, 11., 21. ve 31. bölümde yeni kural (fırtına, gece, pusu), sonra karışımları. Zorluk 40. bölüm dolayında tavanda durur.
- Hikâye ilerlemesi ve yıldızlar özel oyundan etkilenmez. İlk geçiş 32-70 CP (Kaptan +60), tekrar 10 CP: aynı bölümü döndürmek kazanç yolu değildir.
- Silah merdiveni satılan silahları da ücretsiz denetir. Deneme bölümle sınırlıdır, envantere geçmez.
- Hasar sınırlı bölümde sınır aşılınca reklamla kalkma sunulmaz: kalkınca bölüm yine kaybedilirdi.
- Firebase ayarı depoya konmaz (depo herkese açık); `FIREBASE_ANDROID` ve `FIREBASE_IOS` gizli değişkenlerinden derlemede bağlanır.

## 0.9.1: kalan modlar ve Kaptan
- BATAN GEMİ: gemi kıça sürekli 4,5-6,5° yatar, su güvertede ilerler; pruvada hep 7 m kuru yer kalır. Pompa suyu 8 m çeker. Yatma, düşmanın kayma eşiğinin (8°) altındadır: tek başına kimseyi dökmez.
- FİTİL: süre bitince gemi hasar alır, üçüncüde bölüm kaybedilir. Söndürmek ya da EĞ ile denize yuvarlamak sayılır; vurup patlatmak sayılmaz ama tehlikeyi kaldırır.
- BORDA: gemi yalnız alçak konteyner sırasının olduğu yerlere yanaşır, köprüsü ve yakıtı güverteden görünür. Yakıta isabet 2,5 kat; el bombası ve kırmızı varil de işler.
- AKIN kartı kariyeri açar; ayrı ilerlemesi yoktur.
- Kaptan palto, kasket ve kürk yaka giyer: uzaktan siluetinden tanınır. Askerlerin tonu ısıtıldı, oyuncunun soğuk tonundan ayrılır.

## 0.9.2: KUZEY
- Üçüncü mekân: kutup ışığı altında buz tutmuş buz kıran. Özel oyunda her altı bölümün ikisi burada geçer; hikâye bölümleri sonra gelir.
- Buz kuralı: düşman 8° yerine 5,5°'de kayar; ayakta duran oyuncu 8°'den sonra kayar, çömelen tutunur. Eğmek daha güçlü ama bedeli var.
- Buz parçaları denizle birlikte yatar ve yükselir. Yağmur yerine ağır savrulan kar.

## 0.9.2: geri bildirim (0.8.0 sürümünden 12 madde)
- Kamera düğmesi göz / asker simgesi ve "1. ŞAHIS / 3. ŞAHIS" yazısı taşır; fotoğraf makinesi kalktı.
- Vitrindeki asker nişan pozunda değil, silahı göğsünde çapraz taşır (iki kol iki kemikli IK ile). 360° düzgün görünür.
- Eldiven artık askerin eline de boyanır; sekmesinde kamera ellere yaklaşır.
- Kilit üç durumdur: paralı (fiyat, doğrudan satın alma), başarı (kilit ve şart), mağazada yok (YAKINDA). Giyim ekranından bakılan set bölüm şartı olmadan alınır.
- Ad penceresi: harf anında görünür, yalnız KAYDET değiştirir, boş ad kaydedilmez.
- El bombası hedefe atılır: bakılan yere (en çok 22 m) düşer, yol kapalıysa aşırtılır, düşünce sekmez, 0,7 sn sonra patlar. Çizilen yay ile atılan bomba aynı değerdir.
- Mıknatıslı bot yalnız ayak bölgesinden söner (boyun %24-27'si; önceden %42-50).
- Denize dökme zincirinde enerji iadesi 6.'dan sonra yarıya, 11.'den sonra beşte bire iner: EĞ tek başına yetmesin.
- Soru pencerelerinde X vardır, boşluğa dokunmak da kapatır; hiçbir seçenek uygulanmaz.

## 0.9.3: KUZEY hikâyesi
- 13-18. bölümler: BUZ KIRAN, ZIPKIN, TİPİ, KUTUP GECESİ, SON HAT, AMİRAL. Kariyerin sıra numarası 60'a taşındı; eski kayıttaki rekor taşınır, Kaptan'ı yenmiş oyuncuya 13. bölüm açılır.
- Zıpkıncı (turuncu parka): görüşü varsa 1,15 sn nişan alıp halatlı zıpkın atar. Halat oyuncuyu 2,4 m/sn çeker (çömelince yarısından az), atan vurulunca kopar. Atan denize düşerse oyuncuyu da savurur: EĞ'den önce ipi kes.
- Tipi: görüş 15 metreye iner; dronun termali işe yarar.
- KUZEY dengesi: denize dökünce dönen enerji %40; askerlerin üçte biri kancalı, 17. bölümden sonra kramponlu. EĞ tek başına yetmez, silah ve bomba da gerekir.
- Amiral: 7-15 sn'de bir sirenle gemiyi buza vurur (15° yatış). Çömelen tutunur, ayaktaki kayar. Zıpkınını koparmak dört isabet ister. Sonunda helikopterle kaçış.
- Ödüller: KRAMPON (buzda 16°'ye kadar kaymaz), TERMAL YELEK (+20 can, can 1,2 sn erken dolar), KUTUP BEYAZI kaplama. Hepsi yalnız oynayarak.
- Bölüm seçimi: solda üç mekân, sağda altı bölüm.
- Emülatör denemesi ilk kez açılan mekânın doku yüklemesini süreye saymaz (yazılımla çözen emülatörde 9 dk sürüyor; telefonda değil).

## 0.9.4: kariyer KUZEY'e taşınır
- 11. akından (ZOR kademe) itibaren koşu sürerken yer değişir: 11-15 KUZEY, 16-20 ada, 21-25 KUZEY. Can, mermi, puan ve komutan ödülleri korunur. Geçiş yalnız akın arasında, güverte boşken olur.
- Kariyerin kuzeyinde ve özel oyunun 8. bölümünden sonraki kuzey bölümlerinde zıpkıncı gelir (İSYAN hariç: orada zaten kayıyorsun).
- Özel oyunun ileri bölümleri sertleşti: denizden dönen enerji %35'e kadar iner, düşman hasarı ve aynı anda gelen asker artar. Botlar 42. bölümü neredeyse hasarsız geçiyordu. Kaptan bölümleri aynı kaldı.
- EĞ ile silahın dengesi (test ekibinden: "eğerek neredeyse silahsız oynanıyor"): EĞ 4. bölümden sonra kendiliğinden 9, 7. bölümden sonra 13 saniyede dolar (önceden 6). Silahla indirmek %20, kafadan %32, bombayla %25 doldurur. Denizden dönen pay yarıya iner. İlk üç bölüm aynıdır.
- DÜMEN KİLİDİ: Mıknatıs, Gözcü, Kuşatma, Buz Kıran, Kutup Gecesi, Son Hat ve kariyerde bazı akınlar EĞ 15 saniye kilitli başlar.
- Üçüncü yıldız DENGE: düşmanların en az dörtte biri denize, en az dörtte biri silah ya da bombayla. Kazanılmış yıldızlar silinmez.
- Vitrinlerde iki yana çizim payı vardır: en uzun susturuculu silah bile 360° dönerken kesilmez.

## 0.9.5: bellek
- Yalnız içinde bulunulan mekân bellekte durur (dokular: platform 28, ada 46, KUZEY 43, ortak 44 MB; üçü birden 160 MB idi, artık en çok 90 MB). Mekân değişince eskisinin dokusu, ağı ve malzemesi atılır.
- Menünün arkasında açılışta en ileri gidilen, sonra son oynanan mekân görünür: bölümden çıkınca yeniden yükleme olmaz.
- KUZEY'in gökyüzü ve güverte dokularına öteki mekânlarla aynı sarma ve keskinlik ayarı verildi (unutulmuştu).

## 0.9.5: duyurular ve mağaza hazırlığı
- **Oyun içi yazılar tek yerden (`Duyuru`).** Üç tür: tehlike (şeritli kırmızı çelik), haber (ıslak çelik), ipucu (koyu cam). Kazanç satırı puanın yanında, nişanın sağ üstünde. Önemli olan yer alır, diğeri sırada bekler; hiçbir ekran boyunda iki yazı üst üste gelmez (`A_Duyuru`).
- **Test sürümünde satış:** sürüm 0.x iken bütün ürünler "TEST: BEDAVA" görünür ve parasız verilir. 1.0'da kendiliğinden kapanır.
- **Gizlilik sayfası** `site` dalında, GitHub Pages ile yayında.

- **Takılan asker (0.9.5):** kenarın dışında bir yere takılan asker vurulamaz durumda kalabiliyordu; bölüm bitmezdi. Kenar dışında 4 sn, kesintisiz kaymada 15 sn sınır var; süre dolunca denize sayılır.
- **Gerçek reklam kimlikleri (1.0):** AdMob'da iOS ve Android uygulaması, geçiş ve ödüllü birimler açıldı. 0.x sürümlerinde yine Google'ın test reklamı gösterilir; gerçek reklam 1.0 ile başlar.
- **İngilizce (1.0):** Metinler kodda Türkçe kalır, `Resources/Dil/en.txt` ile ekrana yazılırken çevrilir. Telefon Türkçe değilse oyun İngilizce açılır; Ayarlar'dan değişir.
