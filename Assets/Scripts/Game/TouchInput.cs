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
    /// EG dugmesi: basiliyken egim; sensor yoksa/kapaliysa dugmeden surukleme ayni isi yapar.
    /// </summary>
    public class TouchInput : MonoBehaviour, IGameInput
    {
        public RectTransform tiltButton;
        public readonly List<RectTransform> blockers = new List<RectTransform>();
        public SaveData save;
        public GameConfig cfg;

        const int None = -99;
        int joyId = None, aimId = None, tiltId = None;
        Vector2 joyOrigin, joyPos, aimLast, tiltOrigin, tiltPos, look;
        Vector3 gravity = new Vector3(0f, -1f, 0f);
        bool swap, keyTilt;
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
                return Vector2.ClampMagnitude(new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical")), 1f);
            }
        }

        public Vector2 ConsumeLook()
        {
            float k = cfg.player.lookDegPerPt * (save != null ? save.sensitivity : 1f);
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

        public bool ConsumeSwap() { bool s = swap; swap = false; return s; }
        public void PressSwap() { swap = true; }

        public void ResetTouches()
        {
            joyId = aimId = tiltId = None;
            look = Vector2.zero; swap = false; keyTilt = false;
        }

        void Update()
        {
            // Ivmeolcer: Unity degeri ekran yonune gore verir; hafifce yumusatilir
            Vector3 a = Input.acceleration;
            if (a.sqrMagnitude > 0.01f) gravity = Vector3.Lerp(gravity, a, Mathf.Clamp01(12f * Time.unscaledDeltaTime));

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
        }

        bool Over(RectTransform r, Vector2 p)
        {
            return r != null && r.gameObject.activeInHierarchy && RectTransformUtility.RectangleContainsScreenPoint(r, p, null);
        }

        void Handle(int id, Vector2 p, TouchPhase phase)
        {
            if (phase == TouchPhase.Began)
            {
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
                else if (id == tiltId) tiltPos = p;
            }
            else
            {
                if (id == joyId) joyId = None;
                if (id == aimId) aimId = None;
                if (id == tiltId) tiltId = None;
            }
        }
    }
}
