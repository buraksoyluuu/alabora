using UnityEngine;

namespace Alabora
{
    /// <summary>Botun vurulabilen parcasi.</summary>
    public class BotParca : MonoBehaviour
    {
        public OzelMotor o; public float kat = 1f;
        public bool Vur(float hasar, Vector3 p) { if (o == null) return false; if (kat > 1f) GameRoot.I.fx.Burst(p, Pal.Warn, 4, 4f); return o.BotHasar(hasar * kat); }
    }

    /// <summary>BORDA: denizde yanasan devriye botu. Denizle birlikte yatar; damindaki yakit varilleri zayif yeridir.</summary>
    public class BotGemi
    {
        const float Olcek = 2f; GameRoot g; OzelMotor o; GameObject go; Transform yakit, duman; float t, dumanT;
        /// <summary>Yanastigi yer: o yandaki alcak konteyner sirasinin arkasi; kopru ve yakit ustunden gorunur.</summary>
        public static float YanZ(float yan) { return yan > 0f ? 8f : -4f; }
        public Vector3 Yakit { get { return yakit.position; } }

        public static BotGemi Kur(GameRoot g, OzelMotor o)
        {
            BotGemi b = new BotGemi { g = g, o = o }; b.go = new GameObject("DusmanBotu"); Transform tr = b.go.transform; tr.SetParent(g.world.pivot, false); tr.localScale = Vector3.one * Olcek;
            Rigidbody rb = b.go.AddComponent<Rigidbody>(); rb.isKinematic = true;
            if (Gercek.Var) { Material m = Gercek.Malzeme("bot", "Canli", "_Renk", "bot_renk", "_Normal", "duz_normal", "_Puruz", "bot_puruz"); m.SetVector("_Ayar", new Vector4(1f, 0.05f, 1f, 1f)); m.SetColor("_Boya", new Color(1.5f, 1.5f, 1.55f)); Gercek.Koy("bot", tr, m); }
            else Prims.Make(PrimitiveType.Cube, "Govde", tr, new Vector3(0f, 1f, 0f), new Vector3(4f, 3f, 14f), Pal.Metal);
            b.Kutu("Govde", new Vector3(0f, 0.7f, -1.2f), new Vector3(4.2f, 2f, 12.6f), 1f); b.Kutu("Kopru", new Vector3(0f, 3.5f, 0.2f), new Vector3(2.9f, 3.8f, 3.6f), 1f); b.yakit = b.Kutu("Yakit", new Vector3(-0.35f, 5.85f, -0.75f), new Vector3(1.7f, 1.1f, 1.5f), 2.5f); b.Yerles(0f, 0f); b.go.SetActive(false); return b;
        }
        Transform Kutu(string ad, Vector3 p, Vector3 s, float kat) { GameObject k = new GameObject(ad); k.transform.SetParent(go.transform, false); k.transform.localPosition = p; BoxCollider c = k.AddComponent<BoxCollider>(); c.size = s; BotParca b = k.AddComponent<BotParca>(); b.o = o; b.kat = kat; return k.transform; }
        public void Sil() { if (go != null) { go.SetActive(false); Object.Destroy(go); go = null; } }

        void Yerles(float yakin, float bat)
        {
            BordaModel b = o.borda; float e = yakin * yakin * (3f - 2f * yakin); bool git = b.hal == BordaModel.Hal.Ayriliyor; float z = git ? Mathf.Lerp(75f, YanZ(b.Yan), e) : Mathf.Lerp(-75f, YanZ(b.Yan), 1f - (1f - yakin) * (1f - yakin)), x = b.Yan * (g.level.halfW + Mathf.Lerp(15f, 7.4f, e)); float y = g.cfg.feel.seaLevel + 0.12f * Mathf.Sin(t * 1.3f) - 11f * bat * bat;
            go.transform.localPosition = new Vector3(x, y, z); go.transform.localRotation = Quaternion.Euler(1.6f * Mathf.Sin(t * 1.1f) - 24f * bat, git || yakin < 1f ? b.Yan * -6f * Mathf.Sin(yakin * Mathf.PI) : 0f, 2.2f * Mathf.Sin(t * 0.9f) - b.Yan * 30f * bat);
        }

        public void Tick(float dt)
        {
            BordaModel b = o.borda; bool v = b.hal != BordaModel.Hal.Yok; if (go.activeSelf != v) go.SetActive(v); if (!v) return; t += dt; float bat = b.hal == BordaModel.Hal.Batiyor ? 1f - b.t / BordaModel.Bat : 0f; Yerles(b.Yakin, bat);
            float oran = b.Can / b.canMax; if (oran > 0.6f) return; dumanT -= dt; if (dumanT > 0f) return; dumanT = b.hal == BordaModel.Hal.Batiyor ? 0.12f : Mathf.Lerp(0.18f, 0.5f, oran); g.fx.Burst(yakit.position + Random.insideUnitSphere * 0.6f, Random.value < 0.4f ? Pal.Warn : Pal.Metal, 3, 2.5f);
        }
    }
}
