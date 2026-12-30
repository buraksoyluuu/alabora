using System.Globalization;
using UnityEngine;

namespace Alabora
{
    public enum Dugme { Eg, Zipla, Comel, Ates, Durbun, Bomba, Dron, Degistir, Mermi, Ultra }

    /// <summary>
    /// Dugme yerleri: sol basparmak HAREKET (cubugun cevresinde yay), sag basparmak SILAH VE DONANIM.
    /// Oyuncu Ayarlar'dan tasir ve buyutur; kayitta yalniz fark tutulur.
    /// </summary>
    public static class DugmeDuzeni
    {
        public const int Adet = 10; public static readonly string[] Ad = { "EĞ", "ZIPLA", "ÇÖMEL", "ATEŞ", "DÜRBÜN", "BOMBA", "DRON", "DEĞİŞTİR", "MERMİ", "ULTRA" };
        /// <summary>Merkez (pt): x eksi ise sag kenardan, y alttan. Son iki deger genislik ve yukseklik.</summary>
        static readonly float[,] yer = { { 70f, 236f, 104f, 104f }, { 172f, 214f, 64f, 64f }, { 226f, 136f, 64f, 64f }, { -91f, 89f, 118f, 118f }, { -57f, 200f, 82f, 82f }, { -146f, 188f, 66f, 66f }, { -57f, 284f, 66f, 66f }, { -222f, 111f, 124f, 46f }, { -222f, 53f, 124f, 54f }, { -146f, 260f, 70f, 70f } };
        public static readonly Vector2 Cubuk = new Vector2(116f, 104f);
        public static Vector2 Boy(int i) { return new Vector2(yer[i, 2], yer[i, 3]); }
        public static bool Sagda(int i) { return yer[i, 0] < 0f; }

        public static float[] Oku(string s, int i)
        {
            float[] r = { 0f, 0f, 1f }; foreach (string p in (s ?? "").Split('/')) { string[] a = p.Split(':'); int n; if (a.Length != 4 || !int.TryParse(a[0], out n) || n != i) continue; for (int k = 0; k < 3; k++) { float f; if (float.TryParse(a[k + 1], NumberStyles.Float, CultureInfo.InvariantCulture, out f)) r[k] = f; } }
            r[2] = Mathf.Clamp(r[2], 0.75f, 1.5f); return r;
        }
        public static string Yaz(string s, int i, Vector2 d, float olcek)
        {
            System.Text.StringBuilder b = new System.Text.StringBuilder(); foreach (string p in (s ?? "").Split('/')) if (p.Length > 0 && !p.StartsWith(i + ":")) b.Append(p).Append('/');
            CultureInfo c = CultureInfo.InvariantCulture; if (d.sqrMagnitude > 0.5f || Mathf.Abs(olcek - 1f) > 0.01f) b.Append(i).Append(':').Append(Mathf.Round(d.x).ToString(c)).Append(':').Append(Mathf.Round(d.y).ToString(c)).Append(':').Append(olcek.ToString("0.##", c)); return b.ToString().TrimEnd('/');
        }
        public static Vector2 Asil(int i) { return new Vector2(yer[i, 0], yer[i, 1]); }
        public static void Koy(RectTransform r, int i, string kayit) { float[] k = Oku(kayit, i); Vector2 a = new Vector2(Sagda(i) ? 1f : 0f, 0f); r.anchorMin = r.anchorMax = a; r.pivot = new Vector2(0.5f, 0.5f); r.sizeDelta = Boy(i) * k[2]; r.anchoredPosition = Asil(i) + new Vector2(k[0], k[1]); }
    }
}
