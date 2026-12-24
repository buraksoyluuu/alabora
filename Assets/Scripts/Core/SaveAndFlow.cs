using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

namespace Alabora
{
    public interface ISaveStore
    {
        string Load();
        void Save(string data);
    }

    public class MemoryStore : ISaveStore
    {
        public string data = "";
        public string Load() { return data; }
        public void Save(string d) { data = d; }
    }

    /// <summary>Cihazda saklanan ilerleme ve ayarlar. Bozuk veri varsayilana doner.</summary>
    public class SaveData
    {
        public int unlocked = 1;
        public float sensitivity = 1f;   // 0.3 .. 2
        public float volume = 0.8f;      // 0 .. 1
        public bool haptics = true;
        public bool sensor = true;
        public bool shake = true;
        public int[] yildiz = new int[0];   // bolum basina en iyi yildiz
        public int[] yildizUsta = new int[0]; public bool usta;   // zorluk: Usta ve o zorluktaki yildizlar
        public int[] Yildizlar { get { return usta ? yildizUsta : yildiz; } }
        public int[] rekor = new int[GameConfig.SonsuzNo + 1];
        public bool RekorMu(int i, int p) { if (i < 0 || i >= rekor.Length || p <= rekor[i]) return false; rekor[i] = p; return true; }
        public int kariyer, enIyiAkin;   // kariyerde biriken puan (rutbe) ve ulasilan en ileri akin
        public int basKademe, gun, gunSayac, gunSeri; public bool gunBitti; public GunTur gunTur;   // kariyerin baslangic kademesi ve gunluk gorev
        public int Rutbe { get { return KariyerKurali.Rutbe(kariyer); } }
        public int[] guc = new int[Techizat.GucSayisi];   // secilen gelistirmeler
        public bool autoFire = false;    // hedefe gelince silah kendi ateslesin mi

        public string Serialize()
        {
            CultureInfo ci = CultureInfo.InvariantCulture;
            return "v=1;unlocked=" + unlocked.ToString(ci) +
                   ";bakis=" + sensitivity.ToString("0.###", ci) +
                   ";vol=" + volume.ToString("0.###", ci) +
                   ";haptics=" + (haptics ? "1" : "0") +
                   ";sensor=" + (sensor ? "1" : "0") +
                   ";shake=" + (shake ? "1" : "0") +
                   ";oto=" + (autoFire ? "1" : "0") + ";yildiz=" + string.Concat(yildiz) + ";rekor=" + string.Join(",", rekor) + ";kariyer=" + kariyer.ToString(ci) + ";akin=" + enIyiAkin.ToString(ci) + ";bas=" + basKademe.ToString(ci) + ";gun=" + string.Join(",", new[] { gun, (int)gunTur, gunSayac, gunSeri, gunBitti ? 1 : 0 }) + ";guc=" + string.Concat(guc) + ";yusta=" + string.Concat(yildizUsta) + ";usta=" + (usta ? "1" : "0");
        }

        public static SaveData Parse(string s, int levelCount)
        {
            SaveData d = new SaveData(); d.yildiz = new int[Mathf.Max(1, levelCount)]; d.yildizUsta = new int[Mathf.Max(1, levelCount)]; bool eski = true, kar = false;
            if (string.IsNullOrEmpty(s)) return d;
            CultureInfo ci = CultureInfo.InvariantCulture;
            string[] parts = s.Split(';');
            for (int i = 0; i < parts.Length; i++)
            {
                int eq = parts[i].IndexOf('=');
                if (eq <= 0) continue;
                string k = parts[i].Substring(0, eq), v = parts[i].Substring(eq + 1);
                int iv; float fv;
                switch (k)
                {
                    case "unlocked": if (int.TryParse(v, NumberStyles.Integer, ci, out iv)) d.unlocked = iv; break;
                    case "bakis": if (float.TryParse(v, NumberStyles.Float, ci, out fv)) d.sensitivity = fv; break;
                    case "vol": if (float.TryParse(v, NumberStyles.Float, ci, out fv)) d.volume = fv; break;
                    case "haptics": d.haptics = v == "1"; break;
                    case "sensor": d.sensor = v == "1"; break;
                    case "oto": d.autoFire = v == "1"; break;
                    case "yildiz": eski = false; for (int k2 = 0; k2 < v.Length && k2 < d.yildiz.Length; k2++) d.yildiz[k2] = Mathf.Clamp(v[k2] - '0', 0, 3); break;
                    case "usta": d.usta = v == "1"; break;
                    case "yusta": for (int k4 = 0; k4 < v.Length && k4 < d.yildizUsta.Length; k4++) d.yildizUsta[k4] = Mathf.Clamp(v[k4] - '0', 0, 3); break;
                    case "rekor": string[] rp = v.Split(','); for (int k5 = 0; k5 < rp.Length && k5 < d.rekor.Length; k5++) if (int.TryParse(rp[k5], NumberStyles.Integer, ci, out iv)) d.rekor[k5] = Mathf.Max(0, iv); break;
                    case "kariyer": if (int.TryParse(v, NumberStyles.Integer, ci, out iv)) { d.kariyer = Mathf.Max(0, iv); kar = true; } break;
                    case "akin": if (int.TryParse(v, NumberStyles.Integer, ci, out iv)) d.enIyiAkin = Mathf.Max(0, iv); break;
                    case "bas": if (int.TryParse(v, NumberStyles.Integer, ci, out iv)) d.basKademe = Mathf.Clamp(iv, 0, KariyerKurali.SonKademe); break;
                    case "gun":
                        string[] gp = v.Split(','); int[] gi = new int[5]; bool iyi = gp.Length == 5; for (int k6 = 0; k6 < 5 && iyi; k6++) iyi = int.TryParse(gp[k6], NumberStyles.Integer, ci, out gi[k6]) && gi[k6] >= 0;
                        if (iyi && gi[1] < 6) { d.gun = gi[0]; d.gunTur = (GunTur)gi[1]; d.gunSayac = gi[2]; d.gunSeri = gi[3]; d.gunBitti = gi[4] == 1; } break;
                    case "guc": for (int k3 = 0; k3 < v.Length && k3 < d.guc.Length; k3++) d.guc[k3] = Mathf.Clamp(v[k3] - '0', 0, Techizat.EnCok); break;
                    case "shake": d.shake = v == "1"; break;
                }
            }
            if (!kar) d.kariyer = d.rekor[GameConfig.SonsuzNo];   // eski sonsuz rekoru rutbeye sayilir
            if (eski && d.unlocked == 6) d.unlocked = 7;   // ada gelmeden once son bolume ulasmis oyuncu adaya gecebilsin
            d.unlocked = Mathf.Clamp(d.unlocked, 1, Mathf.Max(1, levelCount));
            d.sensitivity = Mathf.Clamp(d.sensitivity, 0.3f, 2f);
            d.volume = Mathf.Clamp01(d.volume);
            return d;
        }

        public static SaveData Load(ISaveStore store, int levelCount)
        {
            string s = null;
            try { s = store.Load(); } catch (Exception) { s = null; }
            return Parse(s, levelCount);
        }

        public void Store(ISaveStore store) { store.Save(Serialize()); }

        /// <summary>levelIndex 0 tabanli. Kazaninca sonraki bolum acilir.</summary>
        public void CompleteLevel(int levelIndex, int levelCount)
        {
            unlocked = Mathf.Clamp(Mathf.Max(unlocked, levelIndex + 2), 1, levelCount);
        }

        public void YildizVer(int levelIndex, int n) { int[] y = Yildizlar; if (levelIndex >= 0 && levelIndex < y.Length) y[levelIndex] = Mathf.Max(y[levelIndex], n); }
        public int YildizAl(int i) { int[] y = Yildizlar; return i >= 0 && i < y.Length ? y[i] : 0; }
        public int ToplamYildiz { get { int t = 0; int[] y = Yildizlar; for (int i = 0; i < y.Length; i++) t += y[i]; return t; } }

        public bool IsUnlocked(int levelIndex) { return levelIndex < unlocked; }
    }

    public enum ScreenId { MainMenu, LevelSelect, Settings, Game, Pause, Win, Lose, Gelistir, Oyna }

    /// <summary>Ekran gecisleri. Izin verilmeyen gecis reddedilir.</summary>
    public class ScreenFlow
    {
        static readonly Dictionary<ScreenId, ScreenId[]> allowed = new Dictionary<ScreenId, ScreenId[]>
        {
            { ScreenId.MainMenu, new[] { ScreenId.Oyna, ScreenId.LevelSelect, ScreenId.Settings, ScreenId.Game, ScreenId.Gelistir } },
            { ScreenId.Oyna, new[] { ScreenId.MainMenu, ScreenId.LevelSelect, ScreenId.Game } },
            { ScreenId.LevelSelect, new[] { ScreenId.Oyna, ScreenId.MainMenu, ScreenId.Game } },
            { ScreenId.Settings, new ScreenId[0] },
            { ScreenId.Gelistir, new ScreenId[0] },
            { ScreenId.Game, new[] { ScreenId.Pause, ScreenId.Win, ScreenId.Lose } },
            { ScreenId.Pause, new[] { ScreenId.Game, ScreenId.Settings, ScreenId.MainMenu, ScreenId.Lose } },
            { ScreenId.Win, new[] { ScreenId.Game, ScreenId.MainMenu, ScreenId.LevelSelect, ScreenId.Gelistir } },
            { ScreenId.Lose, new[] { ScreenId.Game, ScreenId.MainMenu } },
        };

        public ScreenId Current = ScreenId.MainMenu;
        ScreenId settingsReturn = ScreenId.MainMenu;
        public event Action<ScreenId> Changed;

        public bool CanGo(ScreenId to) { return Array.IndexOf(allowed[Current], to) >= 0; }

        public bool Go(ScreenId to)
        {
            if (!CanGo(to)) return false;
            if (to == ScreenId.Settings || to == ScreenId.Gelistir) settingsReturn = Current;
            Current = to;
            if (Changed != null) Changed(to);
            return true;
        }

        /// <summary>Ayarlar ekranindan geldigi yere doner.</summary>
        public bool Back()
        {
            if (Current != ScreenId.Settings && Current != ScreenId.Gelistir) return false;
            Current = settingsReturn;
            if (Changed != null) Changed(Current);
            return true;
        }
    }
}
