using UnityEngine;
#if UNITY_IOS && !UNITY_EDITOR
using System.Runtime.InteropServices;
#endif

namespace Alabora
{
    /// <summary>Kisa dokunsal geri bildirim. Eskiden kullanilan Handheld.Vibrate yarim saniye tam guc titretiyordu.</summary>
    public static class Titresim
    {
#if UNITY_IOS && !UNITY_EDITOR
        [DllImport("__Internal")] static extern void _AlTitre(int guc);
        public static void Ver(int guc) { _AlTitre(guc); }
#elif UNITY_ANDROID && !UNITY_EDITOR
        static AndroidJavaObject aygit; static bool denendi; static int surum;
        public static void Ver(int guc)
        {
            try
            {
                if (!denendi)
                {
                    denendi = true;
                    using (AndroidJavaClass u = new AndroidJavaClass("com.unity3d.player.UnityPlayer")) using (AndroidJavaObject a = u.GetStatic<AndroidJavaObject>("currentActivity")) aygit = a.Call<AndroidJavaObject>("getSystemService", "vibrator");
                    using (AndroidJavaClass v = new AndroidJavaClass("android.os.Build$VERSION")) surum = v.GetStatic<int>("SDK_INT");
                }
                if (aygit == null) return; long ms = guc == 0 ? 14L : (guc == 1 ? 28L : 55L);
                if (surum >= 26) { using (AndroidJavaClass e = new AndroidJavaClass("android.os.VibrationEffect")) using (AndroidJavaObject o = e.CallStatic<AndroidJavaObject>("createOneShot", ms, guc == 0 ? 60 : (guc == 1 ? 130 : 230))) aygit.Call("vibrate", o); }
                else aygit.Call("vibrate", ms);
            }
            catch (System.Exception) { }   // titresim olmayan aygit
        }
        /// <summary>Hic cagrilmaz: Unity, titresim iznini bu cagriyi gorunce bildirime ekler.</summary>
        public static void Izin() { Handheld.Vibrate(); }
#else
        public static void Ver(int guc) { }
#endif
    }
}
