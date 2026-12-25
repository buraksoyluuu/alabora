using UnityEngine;
using UnityEngine.UI;

namespace Alabora
{
    /// <summary>Ekrana yazilan her metin buradan gecer ve secili dile cevrilir. Ham: koddaki Turkce hali.</summary>
    public class DilMetin : Text
    {
        /// <summary>Oyuncunun yazdigi ad gibi cevrilmeyecek metin.</summary>
        public bool duz; string ham;
        public string Ham { get { return ham ?? ""; } }
        public override string text { get { return base.text; } set { if (ham != null && value == ham) return; ham = value ?? ""; base.text = duz ? ham : Dil.Cevir(ham); } }
        public void Yenile() { if (ham != null) base.text = duz ? ham : Dil.Cevir(ham); }
        public static void HepsiniYenile(Transform kok) { foreach (DilMetin m in kok.GetComponentsInChildren<DilMetin>(true)) m.Yenile(); }
        public static string HamMetin(Text t) { DilMetin m = t as DilMetin; return m != null ? m.Ham : t.text; }
        public static void Duz(Text t) { DilMetin m = t as DilMetin; if (m != null) { m.duz = true; m.Yenile(); } }
    }
}
