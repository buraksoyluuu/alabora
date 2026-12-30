using System;
using System.Collections.Generic;
using UnityEngine;

namespace Alabora
{
    // Oyunun dis dunyayla konustugu kapilar. SDK'lar Assets/Sdk altinda, ayri derlemede durur ve acilista buraya takilir.
    // SDK olmadan (editor, testler, internetsiz telefon) oyun eksiksiz calisir.

    public static class Reklam
    {
        public interface ISaglayici { bool OdulluHazir { get; } bool GecisHazir { get; } void Basla(YasGrubu yas); void Odullu(Action<bool> bitti); void Gecis(Action bitti); bool IzinAyari { get; } void IzinAc(); }
        public static ISaglayici P; public static bool Var { get { return P != null && P.OdulluHazir; } }
    }
    public enum AlimSonuc { Tamam, Vazgecti, Bekliyor, Hata }
    public static class Magaza
    {
        /// <summary>Fiyat: magazanin yerel fiyat yazisi; urun yoksa bos.</summary>
        public interface ISaglayici { string Fiyat(string kod); void Al(string kod, Action<AlimSonuc> bitti); void GeriYukle(Action<bool> bitti); }
        public static ISaglayici P;
    }
    /// <summary>Kullanim olaylari. Kisi bilgisi, konum ve cihaz kimligi gonderilmez.</summary>
    public static class Olcum
    {
        public static Action<string, (string k, object v)[]> Hat; public static Action<string, string> Ozellik; public static readonly List<string> Gorulen = new List<string>();
        public static void Olay(string ad, params (string k, object v)[] p) { if (GameRoot.BotMode) return; if (Gorulen.Count < 2000) Gorulen.Add(ad); try { if (Hat != null) Hat(ad, p); } catch (Exception) { } }
        public static void Oz(string k, string v) { try { if (Ozellik != null) Ozellik(k, v); } catch (Exception) { } }
    }
    public static class Bildirim
    {
        public interface ISaglayici { void Kur(BildirimPlani.Mesaj[] m); void Izin(Action<bool> bitti); string Acan { get; } }
        public static ISaglayici P;
    }

    /// <summary>Reklam, magaza, bildirim ve uzaktan ayarin oyundaki akisi.</summary>
    public class Gelir
    {
        readonly GameRoot g; public readonly UzakAyar uzak = new UzakAyar(); public readonly ReklamKurali kural = new ReklamKurali(); public bool mesgul; public static string SurumZorla;
        public Gelir(GameRoot root) { g = root; }
        public static string Surum { get { return SurumZorla ?? Application.version; } }
        public bool GuncellemeSart { get { return uzak.Zorunlu(Surum); } } public bool GuncellemeOneri { get { return !oneriGecildi && uzak.Onerilen(Surum); } } public bool oneriGecildi;

        public void Basla()
        {
            Olcum.Olay("session_open", ("level", Level.Hesap(g.save.kariyer)), ("chapter", g.save.unlocked)); Olcum.Oz("player_level", Level.Hesap(g.save.kariyer).ToString()); Olcum.Oz("chapter", g.save.unlocked.ToString());
            Geldi(); YasBelli();
        }
        public YasGrubu Yas_ { get { return Yas.Grup(g.save.dogum, DateTime.Now.Year); } }
        public void YasBelli() { YasGrubu y = Yas_; if (y == YasGrubu.Bilinmiyor) return; Olcum.Oz("age_band", y == YasGrubu.Onuc ? "u13" : y == YasGrubu.Genc ? "13_17" : "18"); if (Reklam.P != null) Reklam.P.Basla(y); }
        public void UzakGeldi(IDictionary<string, string> v) { uzak.Uygula(v); kural.enAzBolum = uzak.reklamBolum; kural.herKazanma = uzak.reklamKazanma; kural.enAzSure = uzak.reklamSure; g.ui.Guncelle(); }

        // ---------- Reklam ----------

        public bool OdulluVar { get { return uzak.reklam && !mesgul && Reklam.Var; } }
        /// <summary>Oyuncu istedi: izlerse odul. yer: olcum icin.</summary>
        public void Odullu(string yer, Action odul)
        {
            if (!OdulluVar) return; mesgul = true; Olcum.Olay("ad_reward_start", ("place", yer)); float ses = AudioListener.volume; AudioListener.volume = 0f;
            Reklam.P.Odullu(ok => { mesgul = false; AudioListener.volume = ses; Olcum.Olay(ok ? "ad_reward_done" : "ad_reward_skip", ("place", yer)); if (ok) { kural.OdulluIzlendi(Time.realtimeSinceStartup); odul(); } else g.ui.Bilgi("Reklam tamamlanmadı, ödül verilmedi"); });
        }
        /// <summary>Bolum arasi gecis reklami: yalniz kazanip odul alindiktan sonra, sonraki bolum acilmadan.</summary>
        public void BolumArasi(string yer, Action devam)
        {
            if (!uzak.reklam || mesgul || Reklam.P == null || !Reklam.P.GecisHazir || !kural.Goster(Techizat.Biten(g.save), g.save.env.reklamsiz, Time.realtimeSinceStartup)) { devam(); return; }
            mesgul = true; float ses = AudioListener.volume; AudioListener.volume = 0f; Olcum.Olay("ad_inter", ("place", yer)); Reklam.P.Gecis(() => { mesgul = false; AudioListener.volume = ses; devam(); });
        }

        // ---------- Magaza ----------

        /// <summary>Magaza ekrani testleri gercek fiyati ister.</summary>
        public static bool GercekSatis;
        public const string TestBedava = "TEST: BEDAVA";
        /// <summary>0.x test surumlerinde, testci ve magaza inceleyicisi her urunu bedava dener. 1.0'da kendiliginden kapanir.</summary>
        public static bool TestSurumu(string surum) { return surum != null && surum.StartsWith("0."); }
        public string Fiyat(Cephane.Urun u) { if (Magaza.P == null) return ""; if (!GercekSatis && TestSurumu(Application.version)) return TestBedava; string s = Magaza.P.Fiyat(u.kod); if (string.IsNullOrEmpty(s)) return ""; Dil.Aynen.Add(s); return s; }
        /// <summary>Oyuncuda zaten var: satin alinmis, CP ile alinmis ya da paketin tamami toplanmis.</summary>
        public bool Sahip(Cephane.Urun u) { if (u.tukenir) return false; Envanter e = g.save.env; if (e.Var(u.kod) || u.silah >= 0 && e.silah[u.silah]) return true; if (u.silahlar.Length == 0) return false; foreach (int s in u.silahlar) if (!e.silah[s]) return false; return true; }
        /// <summary>Paketten bir silahi olan icin kalanlari tek tek almak daha ucuzdur: paket satilmaz.</summary>
        public bool PaketPahali(Cephane.Urun u) { if (u.silahlar.Length == 0 || Sahip(u)) return false; foreach (int s in u.silahlar) if (g.save.env.silah[s]) return true; return false; }
        /// <summary>Urun bu oyuncuya gosterilsin mi: bolum kosulu ve tek seferlik urunler.</summary>
        public bool Goster(Cephane.Urun u) { SaveData s = g.save; if (!uzak.teklif && u.kod == "baslangic") return false; if (Sahip(u) || PaketPahali(u)) return false; return Techizat.Biten(s) >= u.acilanBolum; }
        public void SatinAl(string kod, Action<AlimSonuc> bitti)
        {
            Cephane.Urun u = Cephane.UrunBul(kod); if (u == null || mesgul) return; if (Magaza.P == null || Fiyat(u) == "") { g.ui.Bilgi("Mağaza şu an kapalı. İnternetini kontrol edip yeniden dene"); return; }
            if (Fiyat(u) == TestBedava) { Alindi(kod, "test-" + DateTime.UtcNow.Ticks); if (bitti != null) bitti(AlimSonuc.Tamam); return; }
            mesgul = true; Olcum.Olay("iap_start", ("item", kod)); Magaza.P.Al(kod, r => { mesgul = false; Olcum.Olay("iap_result", ("item", kod), ("result", r.ToString())); if (r == AlimSonuc.Hata) g.ui.Bilgi("Satın alma tamamlanmadı"); else if (r == AlimSonuc.Bekliyor) g.ui.Bilgi("Onay bekleniyor. Onaylanınca ürün kendiliğinden gelir"); if (bitti != null) bitti(r); });
        }
        /// <summary>Magaza onayladi: urun verilir ve hemen kaydedilir. Ayni islem iki kez verilmez.</summary>
        public void Alindi(string kod, string islem) { if (g.save.env.UrunVer(kod, islem)) { g.Kaydet(); g.ui.Yenile(); g.audioHub.Play(Sfx.Odul, 0.9f); } }

        // ---------- Bildirim ----------

        public void BildirimKur()
        {
            if (Bildirim.P == null) return; BildirimPlani.Mesaj[] ml = g.save.bildirim ? BildirimPlani.Kur(g.save, DateTime.Now, GameRoot.Bugun, g.cfg.levels.Length) : new BildirimPlani.Mesaj[0];
            for (int i = 0; i < ml.Length; i++) { ml[i].baslik = Dil.Cevir(ml[i].baslik); ml[i].metin = Dil.Cevir(ml[i].metin); } Bildirim.P.Kur(ml);
        }
        /// <summary>Oyun acildi ya da one geldi: bildirimle mi gelindi, kac mesaj karsiliksiz kaldi, donus odulu var mi.</summary>
        public void Geldi()
        {
            TelsizKayit t = g.save.telsiz; string a = Bildirim.P != null ? Bildirim.P.Acan : ""; bool dokundu = !string.IsNullOrEmpty(a) && a != t.acan; DateTime n = DateTime.Now;
            int gecen = g.save.bildirim ? BildirimPlani.Giden(t, GameRoot.Bugun, n.Hour) : 0; if (dokundu) { t.acan = a; string[] p = a.Split('.'); Olcum.Olay("push_open", ("key", p[0]), ("day", p.Length > 1 ? p[1] : "")); }
            if (gecen > 0) Olcum.Olay("push_return", ("sent", gecen), ("tapped", dokundu)); int cp = t.Geldi(GameRoot.Bugun, dokundu, gecen); t.Oynadi(n.Hour);
            if (cp > 0) { g.save.env.cp += cp; Olcum.Olay("comeback", ("cp", cp)); g.ui.Bilgi("Güverteye hoş geldin. +" + cp + " CP"); g.ui.Yenile(); }
            g.Kaydet(); BildirimKur();
        }
        /// <summary>Izin, 3. bolumden sonra ve once oyunun kendi sorusuyla istenir.</summary>
        public bool BildirimSor { get { return Bildirim.P != null && !g.save.bildirimSoruldu && Techizat.Biten(g.save) >= 3; } }
        public void BildirimAc(bool ac) { g.save.bildirimSoruldu = true; if (!ac || Bildirim.P == null) { g.save.bildirim = false; g.Kaydet(); BildirimKur(); Olcum.Olay("push_choice", ("on", false)); return; } Bildirim.P.Izin(ok => { g.save.bildirim = ok; g.Kaydet(); BildirimKur(); Olcum.Olay("push_choice", ("on", ok)); g.ui.Yenile(); if (!ok) g.ui.Bilgi("Bildirim izni kapalı. Telefon ayarlarından açabilirsin"); }); }
    }
}
