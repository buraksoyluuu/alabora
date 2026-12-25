using UnityEngine;

namespace Alabora
{
    /// <summary>Dusman govdesinin ortak yuzu: sade (kutulu) ve gercekci govde ayni kurallarla surulur.</summary>
    public abstract class RigBase
    {
        public abstract void Reset(float phase);
        public abstract void Flinch(Vector3 localDir, float amount);
        public abstract void Tick(PoseState st, float t, float speed, float maxSpeed, Vector2 slide, float dt);
        /// <summary>Manyetik botlarin isigi: kalan / toplam. 0 kalinca bot tamamen soner.</summary>
        public virtual void BotDurum(int kalan, int toplam) { }
        public virtual void Kanca(bool v) { } public virtual void Zipkin(bool v) { } public virtual void Amiral(bool v) { }
        public virtual void ShieldBroken(bool v) { }
        public virtual Vector3 Muzzle(Transform t, float h) { return t.TransformPoint(new Vector3(0f, h * 0.55f, 0.6f)); }
    }

    /// <summary>Gercek hareket yakalamayla oynayan asker govdesi.</summary>
    public class AskerRig : RigBase
    {
        readonly Oynatici o;
        readonly Transform model, golge;
        readonly GameObject kalkan; readonly GameObject[] bot = new GameObject[2];
        Vector2 sarsil; float egilY, egilX;
        PoseState son; Vector3 silahP; Quaternion silahQ; float yan = 1f;
        const float KosuHizi = 3.77f;   // klip 1 hizda oynarken m/sn

        public AskerRig(EnemyKind kind, EnemyCfg c, Transform root)
        {
            model = new GameObject("Model").transform; model.SetParent(root, false);
            float s = kind == EnemyKind.Kaptan ? 1.28f : kind == EnemyKind.Komutan ? 1.14f : kind == EnemyKind.Miknatisli ? 1.1f : (kind == EnemyKind.Kalkanli ? 1.04f : 1f);
            olcek = kind == EnemyKind.Miknatisli || kind == EnemyKind.Kaptan ? new Vector3(s + 0.1f, s, s + 0.1f) : Vector3.one * s; model.localScale = olcek;
            o = Gercek.Govde("asker", "asker_anim", model, Gercek.Asker((int)kind));
            GameObject g = Gercek.Dortgen("Golge", root, "leke", false, new Color(0f, 0f, 0f, 0.62f));
            golge = g.transform; golge.localRotation = Quaternion.Euler(90f, 0f, 0f); golge.localScale = new Vector3(1.25f, 1.25f, 1f); golge.localPosition = new Vector3(0f, 0.02f, 0f);
            if (kind == EnemyKind.Kalkanli)
            {
                Material m = Gercek.Malzeme("kalkan", "Canli", "_Renk", "kalkan_renk", "_Normal", "duz_normal", "_Puruz", "kalkan_puruz");
                m.SetVector("_Ayar", new Vector4(1f, 0.07f, 1f, 1f)); m.SetColor("_Boya", new Color(1.5f, 1.5f, 1.5f));
                kalkan = Gercek.Koy("kalkan", model, m);
                kalkan.transform.localPosition = new Vector3(0.03f, 1.0f, 0.66f); kalkan.transform.localRotation = Quaternion.Euler(-4f, 6f, 0f);
                o.kemik[o.set.kemik - 1].localScale = Vector3.zero;   // kalkanlida tufek yok
            }
            if (kind == EnemyKind.Kaptan)   // palto, sapka, kurk yaka: uzaktan bile siluetinden taninir
            {
                Material m = Gercek.Malzeme("kaptan", "Canli", "_Renk", "kaptan_renk", "_Normal", "duz_normal", "_Puruz", "kaptan_puruz"); m.SetVector("_Ayar", new Vector4(1f, 0.05f, 1f, 1f)); m.SetColor("_Boya", new Color(1.7f, 1.7f, 1.75f)); m.SetFloat("_Isi", 0.55f); kapM = m;
                Giydir("kap_bas", 5, m); Giydir("kap_ust", 3, m); Giydir("kap_etek", 0, m);
                GameObject y = Gercek.Dortgen("KaptanIsigi", o.kemik[3], "isilti", true, new Color(1f, 0.16f, 0.05f, 1f)); y.transform.localPosition = o.set.bind[3].MultiplyPoint3x4(new Vector3(0.215f, 1.60f, -0.03f)); y.transform.localScale = Vector3.one * 0.55f; y.AddComponent<Parilti>();
            }
            if (kind == EnemyKind.Komutan)   // altin isaret: kalabalikta once onu bul
            {
                GameObject y = Gercek.Dortgen("KomutanIsareti", root, "isilti", true, new Color(1f, 0.74f, 0.15f, 1f)); y.transform.localPosition = new Vector3(0f, c.height + 0.32f, 0f); y.transform.localScale = Vector3.one * 0.9f; y.AddComponent<Parilti>();
            }
            if (kind == EnemyKind.Miknatisli || kind == EnemyKind.Kaptan || kind == EnemyKind.Komutan)
                for (int i = 0; i < 2; i++)
                {
                    bot[i] = Gercek.Dortgen("BotIsigi", root, "isilti", true, new Color(0.25f, 0.65f, 1f, 1f));
                    bot[i].transform.localPosition = new Vector3(i == 0 ? -0.16f : 0.16f, 0.16f, 0.12f); bot[i].transform.localScale = Vector3.one * 1.05f; bot[i].AddComponent<Parilti>();
                }
        }

        public override void Reset(float phase)
        {
            sarsil = Vector2.zero; egilX = egilY = 0f; son = PoseState.Move;
            o.Gec("kosu", 0f, true); o.zaman = phase; o.Ilerle(0f, 1f);
            model.localRotation = Quaternion.identity; model.localPosition = Vector3.zero; model.localScale = olcek;
            BotDurum(1, 1); Kanca(false);
        }

        void Giydir(string ad, int b, Material m) { GameObject q = Gercek.Koy(ad, o.kemik[b], m); palto.Add(q.GetComponentInChildren<Renderer>()); Transform t = q.transform; Matrix4x4 k = o.set.bind[b]; t.localPosition = k.GetColumn(3); t.localRotation = k.rotation; }
        readonly System.Collections.Generic.List<Renderer> palto = new System.Collections.Generic.List<Renderer>(); Material kapM, govdeM; SkinnedMeshRenderer govde; GameObject zipkinBel;
        /// <summary>Amiral: kirli beyaz palto; Kaptan'dan ilk bakista ayrilir.</summary>
        public override void Amiral(bool v)
        {
            if (kapM == null) return; Material m = kapM; if (v) { m = Gercek.Malzeme("amiral", "Canli", "_Renk", "kaptan_renk", "_Normal", "duz_normal", "_Puruz", "kaptan_puruz"); m.SetVector("_Ayar", new Vector4(1f, 0.05f, 1f, 1f)); m.SetColor("_Boya", new Color(6.0f, 6.0f, 6.1f)); m.SetFloat("_Isi", 0.4f); }
            foreach (Renderer r in palto) if (r != null) r.sharedMaterial = m;
            if (govde == null) { govde = model.GetComponentInChildren<SkinnedMeshRenderer>(); govdeM = govde.sharedMaterial; }
            Material b = govdeM; if (v) { b = Gercek.Malzeme("amiral_govde", "Canli", "_Renk", "asker_renk", "_Normal", "asker_normal"); b.SetFloat("_Isi", 1f); b.SetTexture("_Puruz", Texture2D.whiteTexture); b.SetVector("_Ayar", new Vector4(0.68f, 0.03f, 0.8f, 1f)); b.SetColor("_Boya", new Color(5.6f, 5.9f, 6.4f)); } govde.sharedMaterial = b;
        }
        /// <summary>Zipkinci: is guvenligi turuncusu parka ve belinde iri halat kangali.</summary>
        public override void Zipkin(bool v)
        {
            if (govde == null) { govde = model.GetComponentInChildren<SkinnedMeshRenderer>(); govdeM = govde.sharedMaterial; }
            if (kapM != null) return; Material m = govdeM; if (v) { m = Gercek.Malzeme("zipkinci", "Canli", "_Renk", "asker_renk", "_Normal", "asker_normal"); m.SetFloat("_Isi", 1f); m.SetTexture("_Puruz", Texture2D.whiteTexture); m.SetVector("_Ayar", new Vector4(0.68f, 0.03f, 0.8f, 1f)); m.SetColor("_Boya", new Color(7.5f, 2.3f, 0.7f)); } govde.sharedMaterial = m;
            if (zipkinBel == null) { if (!v) return; zipkinBel = Gercek.Koy("kancabel", o.kemik[0], SilahModel.Kapla("dusman_parca", "parca", 2.2f, Cephane.Ilk(GiysiTur.Kaplama))); Matrix4x4 b = o.set.bind[0]; zipkinBel.transform.localPosition = b.MultiplyPoint3x4(new Vector3(-0.235f, 0.96f, 0.05f)); zipkinBel.transform.localRotation = b.rotation * Quaternion.Euler(0f, 180f, 6f); zipkinBel.transform.localScale = Vector3.one * 2.6f; }
            zipkinBel.SetActive(v);
        }
        readonly Vector3 olcek; GameObject kancaBel;
        /// <summary>Kemerdeki halat kangali ve kanca: bu asker tutunabilir.</summary>
        public override void Kanca(bool v)
        {
            if (kancaBel == null) { if (!v) return; kancaBel = Gercek.Koy("kancabel", o.kemik[0], SilahModel.Kapla("dusman_parca", "parca", 2.2f, Cephane.Ilk(GiysiTur.Kaplama))); Matrix4x4 b = o.set.bind[0]; kancaBel.transform.localPosition = b.MultiplyPoint3x4(new Vector3(0.235f, 0.94f, 0.03f)); kancaBel.transform.localRotation = b.rotation * Quaternion.Euler(0f, 0f, 6f); kancaBel.transform.localScale = Vector3.one * 1.7f; }
            kancaBel.SetActive(v);
        }

        public override void BotDurum(int kalan, int toplam) { for (int i = 0; i < 2; i++) if (bot[i] != null) bot[i].SetActive(kalan > 0 && (i == 0 || kalan * 2 > toplam)); }

        public override void ShieldBroken(bool v) { if (kalkan != null) kalkan.SetActive(!v); }

        public override void Flinch(Vector3 d, float a) { sarsil = Vector2.ClampMagnitude(sarsil + new Vector2(d.x, d.z) * a, 1f); }

        public override Vector3 Muzzle(Transform t, float h) { return model.TransformPoint(new Vector3(0.09f, 1.45f, 0.85f)); }

        public override void Tick(PoseState st, float t, float speed, float maxSpeed, Vector2 slide, float dt)
        {
            sarsil = Vector2.MoveTowards(sarsil, Vector2.zero, dt * 4f);
            float hiz = 1f, hx = 0f, hy = 0f, y = 0f; bool ucar = false;
            switch (st)
            {
                case PoseState.Dying:
                    if (son != st) { Transform s0 = o.kemik[o.set.kemik - 1]; silahP = s0.position; silahQ = s0.rotation; yan = Random.value < 0.5f ? -1f : 1f; }
                    o.Gec("dus", 0.14f, son != st);
                    hiz = 0.35f; y = t * t * (3f - 2f * t); break;
                case PoseState.Stumble: case PoseState.Limp:
                    o.Gec("sendele", 0.15f, false); hiz = 1.7f; hx = slide.x * 24f; hy = slide.y * 24f; break;
                case PoseState.Fall:
                    o.Gec("sendele", 0.1f, false); hiz = 2.6f; hy = 38f; ucar = true; break;
                case PoseState.Windup: case PoseState.Strike:
                    o.Gec("nisan", 0.14f, false); if (st == PoseState.Strike) hy = -7f * (1f - t); break;
                default:
                    if (speed > 0.5f) { o.Gec("kosu", 0.16f, false); hiz = Mathf.Clamp(speed / KosuHizi, 0.45f, 1.5f); }
                    else o.Gec("nisan", 0.2f, false);
                    break;
            }
            son = st;
            o.Ilerle(dt, hiz);
            float k = 1f - Mathf.Exp(-9f * dt);
            egilX = Mathf.Lerp(egilX, hx + sarsil.x * 16f, k); egilY = Mathf.Lerp(egilY, hy + sarsil.y * 16f, k);
            // Yigilma: dizler cozulur, govde geriye devrilir
            model.localRotation = Quaternion.Euler(egilY - y * 88f, 0f, -egilX);
            model.localRotation *= Quaternion.Euler(0f, 0f, st == PoseState.Dying ? yan * y * 14f : 0f);
            model.localPosition = new Vector3(0f, y * 0.13f, y * 0.35f);
            if (st == PoseState.Dying)   // tufek elden kayip yana duser
            {
                Transform s0 = o.kemik[o.set.kemik - 1], r0 = model.parent; float u = Mathf.Clamp01(t * 1.35f);
                Vector3 yer = r0.TransformPoint(new Vector3(yan * 0.75f, 0.05f, 0.35f));
                s0.position = Vector3.Lerp(silahP, yer, u) + Vector3.up * (Mathf.Sin(u * Mathf.PI) * 0.12f - (1f - u) * u * 0.3f);
                s0.rotation = Quaternion.Slerp(silahQ, r0.rotation * Quaternion.Euler(0f, yan * 55f, yan * 90f), u);
            }
            if (golge.gameObject.activeSelf == ucar) golge.gameObject.SetActive(!ucar);
        }
    }
}
