// Yerel hatirlatmalar: sunucu, kimlik ve takip yok. Plan ve metinler Core/Ilerleme.cs'te.
#if AL_NOTIF && (UNITY_ANDROID || UNITY_IOS)
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
#if UNITY_ANDROID
using Unity.Notifications.Android;
#elif UNITY_IOS
using Unity.Notifications.iOS;
#endif

namespace Alabora.Sdk
{
    public sealed class BildirimKapisi : Bildirim.ISaglayici
    {
        private const string Channel = "oyun";
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)] private static void Boot() { if (!Application.isEditor) Bildirim.P = new BildirimKapisi(); }
        public void Kur(BildirimPlani.Mesaj[] all)
        {
            const string channel = "Telsiz";
#if UNITY_ANDROID
            AndroidNotificationCenter.RegisterNotificationChannel(new AndroidNotificationChannel(Channel, channel, channel, Importance.Default)); AndroidNotificationCenter.CancelAllScheduledNotifications();
            foreach (var m in all) AndroidNotificationCenter.SendNotification(new AndroidNotification { Title = m.baslik, Text = m.metin, FireTime = m.zaman, SmallIcon = "al_small", IntentData = m.kod }, Channel);
#elif UNITY_IOS
            iOSNotificationCenter.RemoveAllScheduledNotifications(); iOSNotificationCenter.ApplicationBadge = 0; int i = 0;
            foreach (var m in all) iOSNotificationCenter.ScheduleNotification(new iOSNotification { Identifier = "al_" + i++, Title = m.baslik, Body = m.metin, Data = m.kod, ShowInForeground = false, Trigger = new iOSNotificationCalendarTrigger { Year = m.zaman.Year, Month = m.zaman.Month, Day = m.zaman.Day, Hour = m.zaman.Hour, Minute = m.zaman.Minute, Repeats = false } });
#endif
        }
        public void Izin(Action<bool> done) => GameRoot.I.StartCoroutine(Go(done));
        private static IEnumerator Go(Action<bool> done)
        {
#if UNITY_ANDROID
            var r = new PermissionRequest(); while (r.Status == PermissionStatus.RequestPending) yield return null; done(r.Status == PermissionStatus.Allowed);
#elif UNITY_IOS
            using (var r = new AuthorizationRequest(AuthorizationOption.Alert | AuthorizationOption.Sound, false)) { while (!r.IsFinished) yield return null; done(r.Granted); }
#else
            yield return null; done(true);
#endif
        }
        public string Acan
        {
            get
            {
                try
                {
#if UNITY_ANDROID
                    var d = AndroidNotificationCenter.GetLastNotificationIntent(); return d == null ? "" : d.Notification.IntentData;
#elif UNITY_IOS
                    var n = iOSNotificationCenter.GetLastRespondedNotification(); return n == null ? "" : n.Data;
#endif
                }
                catch (Exception e) { Debug.LogWarning("[Push] " + e.Message); } return "";
            }
        }
    }
}
#endif
