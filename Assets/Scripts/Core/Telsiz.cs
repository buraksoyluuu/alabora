using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

namespace Alabora
{
    /// <summary>Bildirimlerin oyuncuya gore ayarlanmasi icin tutulan kisa kayit. Cihazdan cikmaz.</summary>
    public class TelsizKayit
    {
        public const int DonusGun = 14, DonusCp = 300, SessizSinir = 4;
        public readonly int[] saat = new int[24];                 // hangi saatte kac kez oynandi
        public int son = -1;                                      // son oynanan gun (GameRoot.Bugun)
        public int sessiz;                                        // ust uste karsiliksiz kalan mesaj
        public int kayipBolum = -1, kayipYuzde;                   // son kaybedilen ve hala gecilmemis bolum
        public string acan = "";                                  // en son islenen bildirim: ayni dokunus iki kez sayilmaz

        int sonSaat = -1;
        /// <summary>Ayni saat icindeki tekrar acilislar (reklam, odeme ekrani) bir sayilir.</summary>
        public void Oynadi(int s) { s = Mathf.Clamp(s, 0, 23); if (s == sonSaat) return; sonSaat = s; if (++saat[s] >= 40) for (int i = 0; i < 24; i++) saat[i] /= 2; }
        public void Kaybetti(int bolum, float oran) { kayipBolum = bolum; kayipYuzde = Mathf.Clamp(Mathf.FloorToInt(oran * 100f), 0, 99); }
        public void Kazandi(int bolum) { if (kayipBolum == bolum) { kayipBolum = -1; kayipYuzde = 0; } }

        /// <summary>
        /// Oyun acildi. gecen: son oynanan gunden beri giden mesaj sayisi, dokundu: oyuncu bildirime basarak geldi.
        /// Donen deger verilecek donus odulu (CP). Saat geri alinirsa hicbir sey olmaz.
        /// </summary>
        public int Geldi(int bugun, bool dokundu, int gecen)
        {
            if (dokundu) sessiz = 0; else sessiz = Mathf.Min(99, sessiz + Mathf.Max(0, gecen));
            int cp = son >= 0 && bugun - son >= DonusGun ? DonusCp : 0; if (bugun > son) son = bugun; return cp;
        }

        /// <summary>Oyuncunun alistigi saat; komsu saatler yarim sayilir. Az veri varsa aksam 19. Gece ve sabah erken mesaj gitmez.</summary>
        public int Saat()
        {
            int top = 0, en = 0, b = BildirimPlani.Saat; for (int i = 0; i < 24; i++) top += saat[i]; if (top < 4) return b;
            for (int i = 0; i < 24; i++) { int p = saat[i] * 2 + saat[(i + 23) % 24] + saat[(i + 1) % 24]; if (p > en) { en = p; b = i; } }
            return b < 6 ? BildirimPlani.SonSaat : Mathf.Clamp(b, BildirimPlani.IlkSaat, BildirimPlani.SonSaat);
        }

        public string Yaz()
        {
            CultureInfo c = CultureInfo.InvariantCulture; return string.Join(",", saat) + "|" + son.ToString(c) + "|" + sessiz.ToString(c) + "|" + kayipBolum.ToString(c) + "|" + kayipYuzde.ToString(c) + "|" + (acan ?? "").Replace(';', '_').Replace('|', '_').Replace('=', '_');
        }
        static int Oku(string s, int yok, int enAz, int enCok) { int v; return int.TryParse(s, NumberStyles.Integer, CultureInfo.InvariantCulture, out v) ? Mathf.Clamp(v, enAz, enCok) : yok; }
        public static TelsizKayit Oku(string s)
        {
            TelsizKayit t = new TelsizKayit(); string[] p = (s ?? "").Split('|'); if (p.Length < 6) return t; string[] h = p[0].Split(',');
            for (int i = 0; i < 24 && i < h.Length; i++) t.saat[i] = Oku(h[i], 0, 0, 999);
            t.son = Oku(p[1], -1, -1, 100000); t.sessiz = Oku(p[2], 0, 0, 99); t.kayipBolum = Oku(p[3], -1, -1, 999); t.kayipYuzde = Oku(p[4], 0, 0, 99); t.acan = p[5]; return t;
        }
    }

    /// <summary>
    /// Yerel bildirim plani. Oyuncu gelmezse 30 gunde 12 mesaj; ust uste 4 mesaj karsiliksiz kaldiysa haftada bir.
    /// Gunde en cok bir, oyuncunun oynadigi saatte, 10-21 arasi. Her mesaj gonderildigi gun de dogru olmak zorunda.
    /// </summary>
    public static class BildirimPlani
    {
        public static readonly int[] Gunler = { 1, 2, 3, 4, 5, 6, 7, 9, 11, 14, 21, 30 }, Seyrek = { 7, 14, 21, 30 }, Eskisi = { 1, 2, 4, 6, 9, 14 };
        public const int Saat = 19, Dakika = 12, IlkSaat = 10, SonSaat = 20, AzCp = 400, AzOlum = 40;
        public struct Mesaj { public DateTime zaman; public string baslik, metin, kod; }

        public static int[] Takvim(TelsizKayit t) { return !Yenilik.Acik(Yeni.Telsiz) ? Eskisi : t.sessiz >= TelsizKayit.SessizSinir ? Seyrek : Gunler; }
        /// <summary>Son oynanan gunun planindan su ana kadar giden mesaj.</summary>
        public static int Giden(TelsizKayit t, int bugun, int saat)
        {
            if (t.son < 0) return 0; int n = 0; foreach (int g in Takvim(t)) if (t.son + g < bugun || t.son + g == bugun && saat > t.Saat()) n++; return n;
        }

        struct Aday { public string kod, baslik, metin; public Aday(string k, string b, string m) { kod = k; baslik = b; metin = m; } }

        /// <summary>bugun: GameRoot.Bugun ile ayni gun sayisi.</summary>
        public static Mesaj[] Kur(SaveData s, DateTime simdi, int bugun, int bolumSayisi)
        {
            int[] gun = Takvim(s.telsiz); int saat = Yenilik.Acik(Yeni.Telsiz) ? s.telsiz.Saat() : Saat; Mesaj[] r = new Mesaj[gun.Length]; List<Aday> l = Ozel(s, bolumSayisi); HashSet<string> verilen = new HashSet<string>();
            for (int i = 0; i < gun.Length; i++)
            {
                int d = gun[i]; Aday a;
                if (i == gun.Length - 1) a = new Aday("son", "Son telsiz", d >= TelsizKayit.DonusGun && Yenilik.Acik(Yeni.Telsiz) ? "Son mesaj bu, asker. " + TelsizKayit.DonusCp + " CP ve gemi yerinde duruyor." : "Son mesaj bu, asker. Dönmek istersen gemi yerinde.");
                else if (d == TelsizKayit.DonusGun && Yenilik.Acik(Yeni.Telsiz)) a = new Aday("donus", "Gemi hâlâ yüzüyor", "Dönersen " + TelsizKayit.DonusCp + " CP senin.");
                else a = Sec(l, verilen, s, bugun, bugun + d);
                r[i] = new Mesaj { zaman = simdi.Date.AddDays(d).AddHours(saat).AddMinutes(Dakika), baslik = a.baslik, metin = a.metin, kod = a.kod + "." + d + "." + bugun };
            }
            return r;
        }

        static Aday Sec(List<Aday> l, HashSet<string> verilen, SaveData s, int bugun, int gun)
        {
            if (l[0].kod == "azkaldi" && verilen.Add("azkaldi")) return l[0];   // az farkla kaybedilen bolum her zaman ilk mesaj
            // hafta degisince eski sandik kaybolur: yalniz ayni hafta icinde hatirlatilir
            int n = s.iler.BekleyenBasari + (Hafta(gun) == s.iler.hafta ? HaftalikBekleyen(s.iler) : 0); if (n > 0 && verilen.Add("odul")) return new Aday("odul", "Ödülün duruyor", n + " ödül almanı bekliyor.");
            if (Hafta(gun) > Hafta(bugun) && (gun + 3) % 7 < 2 && verilen.Add("hafta")) return new Aday("hafta", "Yeni hafta", "Haftalık üç yeni görev geldi. Sonunda sandık var.");
            foreach (Aday a in l) if (verilen.Add(a.kod)) return a;
            return new Aday("gunluk", "Görev listesi", "Yeni üç görev geldi. İlki kısa sürer.");
        }
        static int Hafta(int gun) { return (int)Mathf.Floor((gun + 3) / 7f); }
        static int HaftalikBekleyen(Ilerleme i) { int n = i.SandikHazir ? 1 : 0; for (int k = 0; k < 3; k++) if (i.HaftaBitti(k) && !i.haftaAl[k]) n++; return n; }

        /// <summary>Oyuncunun kendi durumundan cikan mesajlar, guclu olandan zayifa. Sayilar oyuncu donene kadar degismez.</summary>
        static List<Aday> Ozel(SaveData s, int bolumSayisi)
        {
            List<Aday> l = new List<Aday>(); TelsizKayit t = s.telsiz; int biten = Techizat.Biten(s), b = Mathf.Clamp(s.unlocked, 1, bolumSayisi); bool bitti = biten >= Techizat.Tablo.Length;
            if (t.kayipBolum >= biten && t.kayipBolum < bolumSayisi && t.kayipYuzde >= 50) l.Add(new Aday("azkaldi", "Az kalmıştı", (t.kayipBolum + 1) + ". bölümde %" + t.kayipYuzde + " tamamdı. Bitir şu işi."));
            SilahTanim hedef = null; foreach (SilahTanim x in Cephane.Silahlar) if (x.yol == Edinme.Cp && !s.env.silah[x.no] && (hedef == null || x.fiyat < hedef.fiyat)) hedef = x;
            if (hedef != null) { int k = hedef.fiyat - s.env.cp; if (k <= 0) l.Add(new Aday("silah", "Yeni silah", "CP'n yetiyor: " + hedef.ad + " cephanelikte seni bekliyor.")); else if (k <= AzCp) l.Add(new Aday("silah", "Yeni silah", hedef.ad + " için " + k + " CP kaldı.")); }
            int en = -1, az = int.MaxValue; for (int i = 0; i < s.iler.silahOlum.Length && i < Cephane.Silahlar.Length; i++) { int o = s.iler.silahOlum[i], k = UstalikKurali.Kademe(o); if (o <= 0 || k >= UstalikKurali.Esik.Length) continue; int kalan = UstalikKurali.Esik[k] - o; if (kalan < az) { az = kalan; en = i; } }
            if (en >= 0 && az <= AzOlum) l.Add(new Aday("ustalik", "Ustalık", Cephane.Silahlar[en].ad + " ile " + az + " düşman daha: " + UstalikKurali.Ad[UstalikKurali.Kademe(s.iler.silahOlum[en]) + 1] + "."));
            if (!bitti) l.Add(new Aday("bolum", "ALABORA", b == bolumSayisi ? "Son bölüm açık. Bitirmeden bırakma." : b + ". bölüm açık. Gemi seni bekliyor."));
            if (s.enIyiAkin > 1) l.Add(new Aday("rekor", "Rekorun", "Kariyerde en iyin " + s.enIyiAkin + ". akın. Bir akın daha dayanabilir misin?"));
            int od = Techizat.Siradaki(biten); if (od >= 0) l.Add(new Aday("techizat", "Sıradaki ödül", Techizat.Ad(Techizat.Tablo[od]) + ", " + (od + 1) + ". bölümün sonunda."));
            if (bitti) { l.Add(new Aday("ozeloyun", "Özel oyun", "Özel Oyun'da sıradaki bölüm açık. Her biri bir dakika.")); l.Add(new Aday("usta", "Daha serti var", "Aynı gemi, daha sert düşman. USTA seviyesini dene.")); }
            l.Add(new Aday("gunluk", "Görev listesi", "Yeni üç görev geldi. İlki kısa sürer."));
            if (s.env.cp >= 400 && hedef != null && hedef.fiyat - s.env.cp > AzCp) l.Add(new Aday("atolye", "Atölye", s.env.cp + " CP duruyor. Atölyede silahına bir parça tak."));
            l.Add(new Aday("deniz", "Dalga yükseliyor", "Deniz sakin değil. Gemiyi yatır, güverteyi temizle."));
            l.Add(new Aday("kalkan", "Taktik", "Kalkanlıya mermi harcama. Gemiyi yatır, denize dök."));
            l.Add(new Aday("bosluk", "Güverte boş", "Telsiz sessiz. Güvertede kimse kalmadı sanıyorlar."));
            l.Add(new Aday("dron", "Taktik", "Dronu kaldır, saklananı işaretle, sonra ateş et."));
            l.Add(new Aday("bomba", "Taktik", "El bombasını basılı tut, düşeceği yeri gör."));
            l.Add(new Aday("varil", "Taktik", "Kırmızı varile ateş et. Yanındakiler de gider."));
            return l;
        }
    }
}
