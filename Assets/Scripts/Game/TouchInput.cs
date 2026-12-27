using System.Collections.Generic;
using UnityEngine;

namespace Alabora
{
    public class PlayerPrefsStore : ISaveStore
    {
        const string Key = "alabora.kayit";
        public string Load() { return PlayerPrefs.GetString(Key, ""); }
        public void Save(string data) { PlayerPrefs.SetString(Key, data); PlayerPrefs.Save(); }
    }

    /// <summary>
    /// Sol yari: sanal joystick. Sag yari: surukleyerek nisan.
    /// ATES ve DURBUN dugmelerine basan parmak suruklenince de bakar; bir parmakla hem nisan alinir hem ates edilir.
    /// EG dugmesi (solda): basiliyken egim; sensor yoksa/kapaliysa dugmeden surukleme ayni isi yapar.
    /// </summary>
    public class TouchInput : MonoBehaviour, IGameInput
    {
        public RectTransform tiltButton, fireButton, aimButton, jumpButton, crouchButton, dronButton, bombButton, ultraButton;
        public readonly List<RectTransform> blockers = new List<RectTransform>();
        public SaveData save;
        public GameConfig cfg;

        const int None = -99;
        int joyId = None, aimId = None, tiltId = None, fireId = None, aimBtnId = None, bombaId = None;
        readonly HashSet<int> basili = new HashSet<int>();   // basisi islenmis parmaklar
        Vector2 fireLast, aimBtnLast; bool durbun; int ekranW;
        Vector2 joyOrigin, joyPos, aimLast, tiltOrigin, tiltPos, look;
        Vector3 gravity = new Vector3(0f, -1f, 0f);
        bool swap, keyTilt, zipla, comel, dron, ultraB;
        Vector2 keyDrag;

        public float PtScale { get { return Mathf.Max(0.1f, Screen.height / 390f); } }
        public bool JoyActive { get { return joyId != None; } }
        public Vector2 JoyOrigin { get { return joyOrigin; } }
        public Vector2 JoyPos { get { return joyPos; } }

        public Vector2 Move
        {
            get
            {
                if (joyId != None)
                    return Vector2.ClampMagnitude((joyPos - joyOrigin) / (cfg.player.joystickRadiusPt * PtScale), 1f);
                // EG'e basan parmak suruklenince de yurutur (sensor acikken): egerken kacilabilir
                if (tiltId != None && UseSensor)
                { // Telefonu yatirirken basparmak dugmede kendiliginden 15-25 pt kayar; eskiden bu, oyuncuyu yurutuyor ve "ben kayiyorum" gibi gorunuyordu
                  Vector2 v = (tiltPos - tiltOrigin) / PtScale; float m = v.magnitude; return m < EgOlu ? Vector2.zero : v / m * Mathf.Clamp01((m - EgOlu) / 45f); }
                return Vector2.ClampMagnitude(new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical")), 1f);
            }
        }

        public const float EgOlu = 42f;
        public bool BombaTut { get { return bombaId != None || Input.GetKey(KeyCode.G); } } public bool BombaIptal { get { return false; } }
        // Dron: ekranin bos yeri kamerayi gezdirir, iki parmak yakinlastirir
        public bool DronModu; Vector2 gez; float yaklas = 1f; int g1 = None, g2 = None; Vector2 p1, p2;
        public Vector2 ConsumeGez() { Vector2 v = gez; gez = Vector2.zero; return v; } public float ConsumeYaklas() { float y = yaklas; yaklas = 1f; return y; }
        void DronDokun(int id, Vector2 p, TouchPhase f)
        {
            if (f == TouchPhase.Began) { for (int i = 0; i < blockers.Count; i++) if (Over(blockers[i], p)) return; if (g1 == None) { g1 = id; p1 = p; } else if (g2 == None) { g2 = id; p2 = p; } return; }
            if (f == TouchPhase.Ended || f == TouchPhase.Canceled) { if (id == g1) { g1 = g2; p1 = p2; g2 = None; } else if (id == g2) g2 = None; return; }
            if (id != g1 && id != g2) return; float u0 = (p1 - p2).magnitude; Vector2 d = p - (id == g1 ? p1 : p2); if (id == g1) p1 = p; else p2 = p; if (g2 == None) gez += d / PtScale; else { gez += d * 0.5f / PtScale; float u1 = (p1 - p2).magnitude; if (u0 > 10f && u1 > 10f) yaklas *= u1 / u0; }
        }

        public bool AimActive { get { return aimId != None; } }
        public Vector2 AimPos { get { return aimLast; } }

        /// <summary>Yavas surukleme ince ayar, hizli surukleme genis donus yapar.</summary>
        public Vector2 ConsumeLook()
        {
            float hiz = look.magnitude / Mathf.Max(0.004f, Time.unscaledDeltaTime);   // pt/sn
            float k = cfg.player.lookDegPerPt * (save != null ? save.sensitivity : 1f) * Mathf.Lerp(0.85f, 1.8f, Mathf.InverseLerp(120f, 1300f, hiz));
            Vector2 v = new Vector2(look.x * k, -look.y * k * 0.7f);
            look = Vector2.zero;
            return v;
        }

        public bool TiltHeld { get { return tiltId != None || keyTilt; } }
        public bool UseSensor { get { return save != null && save.sensor && SystemInfo.supportsAccelerometer && !keyTilt; } }
        public Vector3 DeviceGravity { get { return gravity; } }

        public Vector2 TiltDrag
        {
            get
            {
                if (keyTilt) return keyDrag;
                if (tiltId == None) return Vector2.zero;
                return (tiltPos - tiltOrigin) / (cfg.tilt.dragFullPt * PtScale) * cfg.tilt.maxAngle;
            }
        }

        public bool Fire { get { return fireId != None || Input.GetKey(KeyCode.LeftControl); } }
        public bool Aim { get { return durbun; } }
        public void DurbunKapat() { durbun = false; }

        public bool ConsumeSwap() { bool s = swap; swap = false; return s; }
        public void PressSwap() { swap = true; }
        public bool ConsumeDron() { bool d = dron; dron = false; return d; }
        public bool ConsumeUltra() { bool u = ultraB; ultraB = false; return u; }
        public bool ConsumeJump() { bool z = zipla; zipla = false; return z; }
        public bool Crouch { get { return comel; } }
        public void AyagaKalk() { comel = false; }

        public void ResetTouches()
        {
            joyId = aimId = tiltId = fireId = aimBtnId = bombaId = g1 = g2 = None; gez = Vector2.zero; yaklas = 1f; durbun = comel = zipla = dron = ultraB = false; basili.Clear();
            look = Vector2.zero; swap = false; keyTilt = false;
        }

        void Update()
        {
            // Ivmeolcer: Unity degeri ekran yonune gore verir; hafifce yumusatilir
            Vector3 a = Input.acceleration;
            if (a.sqrMagnitude > 0.01f) gravity = Vector3.Lerp(gravity, a, Mathf.Clamp01(15f * Time.unscaledDeltaTime));

            // Cozunurluk degisirse eski parmak konumlari gecersizdir
            if (ekranW != Screen.width) { ekranW = Screen.width; joyId = aimId = tiltId = fireId = aimBtnId = bombaId = g1 = g2 = None; basili.Clear(); }
            // Bazi telefonlarda parmagin kalktigi bildirilmez: ekranda olmayan parmagin gorevi dusurulur, bakis kilitlenmez
            if (Input.touchCount > 0 || !Input.GetMouseButton(0)) { Dusur(ref joyId); Dusur(ref aimId); Dusur(ref tiltId); Dusur(ref fireId); Dusur(ref aimBtnId); Dusur(ref bombaId); Dusur(ref g1); Dusur(ref g2); }

            if (Input.touchCount > 0)
            {
                for (int i = 0; i < Input.touchCount; i++)
                {
                    Touch t = Input.GetTouch(i);
                    Handle(t.fingerId, t.position, t.phase);
                }
            }
            else
            {
                // Editorde fare ile deneme
                if (Input.GetMouseButtonDown(0)) Handle(-1, Input.mousePosition, TouchPhase.Began);
                else if (Input.GetMouseButton(0)) Handle(-1, Input.mousePosition, TouchPhase.Moved);
                else if (Input.GetMouseButtonUp(0)) Handle(-1, Input.mousePosition, TouchPhase.Ended);
            }

            // Editorde klavye: Bosluk = EG, ok tuslari = egim yonu, Q = silah degistir
            keyTilt = Input.GetKey(KeyCode.Space);
            if (keyTilt)
            {
                float x = (Input.GetKey(KeyCode.RightArrow) ? 1f : 0f) - (Input.GetKey(KeyCode.LeftArrow) ? 1f : 0f);
                float y = (Input.GetKey(KeyCode.UpArrow) ? 1f : 0f) - (Input.GetKey(KeyCode.DownArrow) ? 1f : 0f);
                keyDrag = new Vector2(x, y) * cfg.tilt.maxAngle;
            }
            if (Input.GetKeyDown(KeyCode.Q)) swap = true;
            if (Input.GetKeyDown(KeyCode.F)) durbun = !durbun;
            if (Input.GetKeyDown(KeyCode.E)) dron = true; if (Input.GetKeyDown(KeyCode.R)) ultraB = true;
            if (Input.GetKeyDown(KeyCode.V)) zipla = true; if (Input.GetKeyDown(KeyCode.C)) comel = !comel;
        }

        static void Dusur(ref int id)
        {
            if (id == None) return;
            for (int i = 0; i < Input.touchCount; i++) if (Input.GetTouch(i).fingerId == id) return;
            if (id == -1 && Input.GetMouseButtonUp(0)) return;
            id = None;
        }

        bool Over(RectTransform r, Vector2 p)
        {
            return r != null && r.gameObject.activeInHierarchy && RectTransformUtility.RectangleContainsScreenPoint(r, p, null);
        }

        void Handle(int id, Vector2 p, TouchPhase phase)
        {
            // Bolum acilirken ekranda duran ya da basisi kacirilan parmak: ilk goruldugu yerde basmis sayilir.
            // (Eskiden kaldirip yeniden basana kadar yok sayiliyor, sag taraf "calismiyor" gorunuyordu.)
            if ((phase == TouchPhase.Moved || phase == TouchPhase.Stationary) && !basili.Contains(id)) phase = TouchPhase.Began;
            if (phase == TouchPhase.Began) basili.Add(id);
            if (DronModu) { if (phase == TouchPhase.Ended || phase == TouchPhase.Canceled) basili.Remove(id); DronDokun(id, p, phase); return; }
            if (phase == TouchPhase.Began)
            {
                // Ayni numarayla yeni basis: eski gorev unutulur
                if (id == joyId) joyId = None; if (id == aimId) aimId = None; if (id == tiltId) tiltId = None; if (id == fireId) fireId = None; if (id == aimBtnId) aimBtnId = None; if (id == bombaId) bombaId = None;
                if (Over(bombButton, p)) { if (bombaId == None) { bombaId = id; aimBtnLast = p; } return; }
                if (Over(fireButton, p)) { if (fireId == None) { fireId = id; fireLast = p; } return; }
                if (Over(dronButton, p)) { dron = true; return; } if (Over(ultraButton, p)) { ultraB = true; return; }
                if (Over(jumpButton, p)) { zipla = true; comel = false; return; }
                if (Over(crouchButton, p)) { comel = !comel; return; }
                if (Over(aimButton, p)) { durbun = !durbun; if (aimBtnId == None) { aimBtnId = id; aimBtnLast = p; } return; }
                if (Over(tiltButton, p))
                {
                    if (tiltId == None) { tiltId = id; tiltOrigin = tiltPos = p; }
                    return;
                }
                for (int i = 0; i < blockers.Count; i++) if (Over(blockers[i], p)) return;
                if (p.x < Screen.width * 0.5f)
                {
                    if (joyId == None) { joyId = id; joyOrigin = joyPos = p; }
                }
                else if (aimId == None) { aimId = id; aimLast = p; }
            }
            else if (phase == TouchPhase.Moved || phase == TouchPhase.Stationary)
            {
                if (id == joyId) joyPos = p;
                else if (id == aimId) { look += (p - aimLast) / PtScale; aimLast = p; }
                else if (id == fireId) { look += (p - fireLast) / PtScale; fireLast = p; }
                else if (id == aimBtnId || id == bombaId) { look += (p - aimBtnLast) / PtScale; aimBtnLast = p; }
                else if (id == tiltId) tiltPos = p;
            }
            else
            {
                basili.Remove(id);
                // Hizli kaydirma iki kareye sigarsa son hareket de sayilsin
                if (id == aimId) look += (p - aimLast) / PtScale; else if (id == fireId) look += (p - fireLast) / PtScale; else if (id == aimBtnId || id == bombaId) look += (p - aimBtnLast) / PtScale;
                if (id == joyId) joyId = None;
                if (id == aimId) aimId = None;
                if (id == tiltId) tiltId = None;
                if (id == fireId) fireId = None;
                if (id == aimBtnId) aimBtnId = None;
                if (id == bombaId) bombaId = None;
            }
        }
    }
}
