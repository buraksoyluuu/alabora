namespace Alabora
{
    /// <summary>Telefon yetismezse gorunumu kademe kademe hafifletir. 0-1: tam isik hesabi, 2 ve sonrasi: hafif golgelendirici, kenar yumusatma yok.</summary>
    public class KaliteKurali
    {
        public static readonly float[] Oran = { 1f, 0.85f, 0.85f, 0.70f, 0.55f };
        public const int IlkHafif = 2, Zayif = 3;
        public int kademe; int ilk = -1; float onceki;
        /// <summary>kilit: karar verildi, artik degismez. otuz: 60'a yetisemiyor, duzenli 30 kare takilarak giden 40'tan iyidir.</summary>
        public bool kilit, otuz;
        public bool Hafif { get { return kademe >= IlkHafif; } }
        public static int Sinirla(int k) { return k < 0 ? 0 : k >= Oran.Length ? Oran.Length - 1 : k; }

        /// <summary>Dort saniyelik ortalamayi alir; ayar degistiyse true.</summary>
        public bool Olc(float fps)
        {
            if (kilit) return false;
            if (onceki > 0f && fps < onceki * 1.08f && kademe >= IlkHafif)
            {
                // Dusuk guc modu ekrani 30'a kilitler: hafifletmek bosuna, basa don
                if (Otuzda(fps) && Otuzda(onceki)) kademe = ilk; else { if (kademe > IlkHafif) kademe--; otuz = fps < 40f; }
                kilit = true; onceki = 0f; return true;
            }
            onceki = 0f; if (fps >= 44f) return false;
            if (kademe < Oran.Length - 1) { if (ilk < 0) ilk = kademe; onceki = fps; kademe++; return true; }
            kilit = true; otuz = fps < 40f; return otuz;
        }
        static bool Otuzda(float f) { return f > 28.4f && f < 31f; }

        /// <summary>Zayif telefon ilk saniyeden hafif baslar; oyuncu once takilmayi gormez.</summary>
        public static int Baslangic(string gpu, int bellekMb)
        {
            if (bellekMb > 0 && bellekMb <= 3300) return Zayif; string g = (gpu ?? "").ToLowerInvariant();
            int i = g.IndexOf("adreno"); if (i >= 0) { int n = Sayi(g, i); return n > 0 && n < 616 && n != 530 && n != 540 ? Zayif : 0; }
            if (g.Contains("mali-4") || g.Contains("mali-t") || g.Contains("mali-g31") || g.Contains("mali-g51") || g.Contains("mali-g52") || g.Contains("powervr")) return Zayif;
            return 0;
        }
        static int Sayi(string s, int i) { int n = 0; bool v = false; for (; i < s.Length; i++) { char c = s[i]; if (c >= '0' && c <= '9') { n = n * 10 + (c - '0'); v = true; } else if (v) break; } return n; }
    }
}
