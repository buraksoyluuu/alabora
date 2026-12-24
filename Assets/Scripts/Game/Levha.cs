using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Alabora
{
    public enum LevhaTur { Plaka, Gosterge, Cubuk, Foto, Cam }

    /// <summary>
    /// Arayuzun tek malzemesi: islak, yipranmis celik. Golgelendirici (Arayuz/Celik) her olcude keskin cizer;
    /// butun levhalar ayni malzemeyi paylasir, ayarlar kose verisinde tasinir.
    /// </summary>
    [RequireComponent(typeof(CanvasRenderer))]
    public class Levha : MaskableGraphic
    {
        public LevhaTur tur; public float kesik = 10f, islak = 0.8f, asinma = 0.5f, isik, karartma, faz; public bool acik = true;
        Texture2D foto; float duzey, duzeyHedef, dolu = 1f, bas, calk; bool basili; float kayma;
        static Material mal;

        static Material Mal
        {
            get
            {
                if (mal != null) return mal;
                Shader s = Resources.Load<Shader>("Arayuz/Celik"); if (s == null) return null;
                mal = new Material(s); mal.SetTexture("_Celik", Resources.Load<Texture2D>("Arayuz/celik")); mal.SetTexture("_Damla", Resources.Load<Texture2D>("Arayuz/damla")); return mal;
            }
        }

        public static Levha Koy(string ad, Transform ust, LevhaTur t, Color c, float kesik = 10f, bool dokun = false)
        {
            Levha l = UIKit.Rect(ad, ust).gameObject.AddComponent<Levha>(); l.tur = t; l.kesik = kesik; l.color = c; l.raycastTarget = dokun; if (Mal != null) l.material = Mal;
            l.faz = (sayac++ * 0.618f) % 1f * 6f; return l;
        }
        static int sayac;

        public override Texture mainTexture { get { return foto != null ? foto : Texture2D.whiteTexture; } }
        public void Foto(string ad) { Texture2D t = Resources.Load<Texture2D>("Arayuz/" + ad); if (t == foto) return; foto = t; SetMaterialDirty(); SetVerticesDirty(); }
        /// <summary>Gostergedeki sivi (0-1); yumusak yukselir.</summary>
        public void Duzey(float v) { duzeyHedef = Mathf.Clamp01(v); }
        public void Doluluk(float v) { v = Mathf.Clamp01(v); if (Mathf.Abs(v - dolu) < 0.002f) return; dolu = v; SetVerticesDirty(); }
        public void Basili(bool v) { if (v && !basili) calk = 1f; basili = v; }
        public void Isik(float v) { if (Mathf.Abs(v - isik) < 0.01f) return; isik = v; SetVerticesDirty(); }
        public void Renk(Color c) { if (color != c) color = c; }

        void Update()
        {
            float dt = Mathf.Min(0.05f, Time.unscaledDeltaTime), h = basili ? 1f : 0f; bool k = false;
            if (bas != h) { bas = Mathf.MoveTowards(bas, h, dt * 12f); Kaydir(-1.5f * bas); k = true; }
            if (calk > 0f) { calk = calk < 0.02f ? 0f : calk * Mathf.Exp(-2.4f * dt); k = true; }
            if (duzey != duzeyHedef) { duzey = Mathf.Abs(duzey - duzeyHedef) < 0.003f ? duzeyHedef : Mathf.Lerp(duzey, duzeyHedef, 1f - Mathf.Exp(-9f * dt)); k = true; }
            if (k) SetVerticesDirty();
        }
        protected override void OnDisable() { base.OnDisable(); basili = false; bas = calk = 0f; Kaydir(0f); }
        /// <summary>Basilinca yazi ve simgeler de levhayla iner.</summary>
        void Kaydir(float y) { float f = y - kayma; if (f == 0f) return; kayma = y; for (int i = 0; i < transform.childCount; i++) { RectTransform r = transform.GetChild(i) as RectTransform; if (r != null) r.anchoredPosition += new Vector2(0f, f); } }

        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear(); Rect r = rectTransform.rect; Vector2 o = r.center; float m = 14f, x = r.width * 0.5f + m, y = r.height * 0.5f + m;
            UIVertex v = UIVertex.simpleVert; v.color = color;
            v.uv1 = new Vector4(kesik, foto != null ? (float)foto.width / foto.height : 1f, tur == LevhaTur.Gosterge ? duzey : 0f, islak);
            v.uv2 = new Vector4(bas, calk, faz, (float)(int)tur);
            v.uv3 = new Vector4(asinma, tur == LevhaTur.Foto ? (acik ? 1f : 0f) : dolu, isik, karartma);
            for (int i = 0; i < 4; i++)
            {
                float px = i == 0 || i == 3 ? -x : x, py = i < 2 ? -y : y;
                v.position = new Vector3(o.x + px, o.y + py, 0f); v.uv0 = new Vector4(px, py, r.width, r.height); vh.AddVert(v);
            }
            vh.AddTriangle(0, 2, 1); vh.AddTriangle(0, 3, 2);
        }
    }

    /// <summary>Unity dugmesi basilinca levhayi indirir.</summary>
    public class Basma : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
    {
        public Levha l; public Button b;
        public void OnPointerDown(PointerEventData e) { if (b == null || b.interactable) l.Basili(true); }
        public void OnPointerUp(PointerEventData e) { l.Basili(false); }
        public void OnPointerExit(PointerEventData e) { l.Basili(false); }
    }

    /// <summary>Gostergelerdeki sivi ve celikteki isik: oyunda geminin, menude telefonun yatisiyla salinir.</summary>
    public static class Su
    {
        static float e, h, t; public static float Egim { get { return e; } }
        public static void Tick(GameRoot g, bool oyunda, float dt)
        {
            dt = Mathf.Min(0.05f, dt); t += dt; float hedef = 0.035f * Mathf.Sin(t * 0.7f);
            if (oyunda && g.world != null && g.player != null) { Vector3 v = g.world.GravityDir, sag = Quaternion.Euler(0f, g.player.yaw, 0f) * Vector3.right; hedef += Mathf.Clamp(v.x * sag.x + v.y * sag.y + v.z * sag.z, -0.4f, 0.4f) * 1.3f; }
            else if (g.touch != null) hedef += Mathf.Clamp(g.touch.DeviceGravity.x, -0.6f, 0.6f) * 0.45f;
            h += ((hedef - e) * 38f - h * 3.4f) * dt; e += h * dt;   // sonumlu yay: durunca da biraz calkalanir
            Shader.SetGlobalVector("_Su", new Vector4(e, Mathf.Clamp01(Mathf.Abs(h) * 0.7f), t, 0f));
        }
    }
}
