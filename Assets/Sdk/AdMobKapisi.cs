// AdMob. Oyun derlemesi eklentiye bagimli olmasin diye Assembly-CSharp'ta durur, sahneden once Reklam.P'ye takilir.
// 13 altı: çocuk etiketi, rıza yaşı altı, "G" içerik, kişiselleştirme yok. 13-17: kişiselleştirme yok. 18+: Avrupa'da Google'ın izin penceresi (UMP).
#if AL_ADMOB && (UNITY_ANDROID || UNITY_IOS)
using System;
using System.Collections;
using GoogleMobileAds.Api;
using GoogleMobileAds.Ump.Api;
using UnityEngine;

namespace Alabora.Sdk
{
    public sealed class AdMobKapisi : Reklam.ISaglayici
    {
#if UNITY_ANDROID
        private const string TestInter = "ca-app-pub-3940256099942544/1033173712", TestReward = "ca-app-pub-3940256099942544/5224354917", Plat = "android_";
#else
        private const string TestInter = "ca-app-pub-3940256099942544/4411468910", TestReward = "ca-app-pub-3940256099942544/1712485313", Plat = "ios_";
#endif
        private InterstitialAd _inter; private RewardedAd _reward; private bool _begun, _inited, _loadI, _loadR; private int _failI, _failR; private YasGrubu _band;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Boot() { if (!Application.isEditor) Reklam.P = new AdMobKapisi(); }

        /// <summary>Kendi gerçek reklamına dokunmak politikaya aykırı: test sürümlerinde ve reklam.json "live" değilken Google'ın test birimleri.</summary>
        private static bool Live => Cfg("live") == "true" && !Gelir.TestSurumu(Application.version);   // 0.x: her zaman test reklami
        private static string Cfg(string key) { var t = Resources.Load<TextAsset>("reklam"); if (t == null) return null; var m = System.Text.RegularExpressions.Regex.Match(t.text, "\"" + key + "\"\\s*:\\s*\"?([^\",}]+)\"?"); return m.Success ? m.Groups[1].Value.Trim() : null; }

        public void Basla(YasGrubu band)
        {
            if (_begun) return; _begun = true; _band = band; if (_band != YasGrubu.Yetiskin) { Init(); return; }
            try { ConsentInformation.Update(new ConsentRequestParameters { TagForUnderAgeOfConsent = false }, e => { if (e != null) { Debug.LogWarning("[Ads] izin bilgisi: " + e.Message); Init(); return; } ConsentForm.LoadAndShowConsentFormIfRequired(e2 => { if (e2 != null) Debug.LogWarning("[Ads] izin penceresi: " + e2.Message); if (ConsentInformation.CanRequestAds()) Init(); }); }); }
            catch (Exception e) { Debug.LogWarning("[Ads] izin: " + e.Message); Init(); }
        }
        private void Init()
        {
            bool kid = _band == YasGrubu.Onuc, minor = _band != YasGrubu.Yetiskin;
#pragma warning disable 618
            MobileAds.RaiseAdEventsOnUnityMainThread = true;
#pragma warning restore 618
            MobileAds.SetRequestConfiguration(new RequestConfiguration { TagForChildDirectedTreatment = kid ? TagForChildDirectedTreatment.True : TagForChildDirectedTreatment.False, TagForUnderAgeOfConsent = minor ? TagForUnderAgeOfConsent.True : TagForUnderAgeOfConsent.False, MaxAdContentRating = kid ? MaxAdContentRating.G : minor ? MaxAdContentRating.PG : MaxAdContentRating.T });
            MobileAds.Initialize(_ => { _inited = true; LoadInter(); LoadReward(); });
        }
        /// <summary>iPhone'da takip izni istenmez, App Store gizlilik formunda "takip yok" denir: herkese kisisellestirilmemis reklam. Android'de yetiskin izin verdiyse kisisellestirilir.</summary>
        private AdRequest Request() { var r = new AdRequest(); if (_band != YasGrubu.Yetiskin || Application.platform == RuntimePlatform.IPhonePlayer) r.Extras.Add("npa", "1"); return r; }
        private static void Later(int n, Action a) { if (GameRoot.I != null) GameRoot.I.StartCoroutine(Wait(Mathf.Min(120f, 5f * (1 << Mathf.Min(n, 5))), a)); }
        private static IEnumerator Wait(float s, Action a) { yield return new WaitForSecondsRealtime(s); a(); }

        private void LoadInter()
        {
            if (!_inited || _loadI || _inter != null) return; _loadI = true;
            InterstitialAd.Load(Live ? Cfg(Plat + "interstitial") ?? TestInter : TestInter, Request(), (ad, err) => { _loadI = false; if (err == null && ad != null) { _inter = ad; _failI = 0; return; } Debug.LogWarning("[Ads] geçiş yüklenemedi: " + err?.GetMessage()); Later(_failI++, LoadInter); });
        }
        private void LoadReward()
        {
            if (!_inited || _loadR || _reward != null) return; _loadR = true;
            RewardedAd.Load(Live ? Cfg(Plat + "rewarded") ?? TestReward : TestReward, Request(), (ad, err) => { _loadR = false; if (err == null && ad != null) { _reward = ad; _failR = 0; return; } Debug.LogWarning("[Ads] ödüllü yüklenemedi: " + err?.GetMessage()); Later(_failR++, LoadReward); });
        }
        /// <summary>Avrupa'da verilen reklam izni sonradan degistirilebilsin: Ayarlar > GIZLILIK.</summary>
        public bool IzinAyari { get { try { return ConsentInformation.PrivacyOptionsRequirementStatus == PrivacyOptionsRequirementStatus.Required; } catch (Exception) { return false; } } }
        public void IzinAc() { try { ConsentForm.ShowPrivacyOptionsForm(e => { if (e != null) Debug.LogWarning("[Ads] izin ayari: " + e.Message); else if (!_inited && ConsentInformation.CanRequestAds()) Init(); }); } catch (Exception e) { Debug.LogWarning("[Ads] izin ayari: " + e.Message); } }
        public bool GecisHazir => _inter != null && _inter.CanShowAd(); public bool OdulluHazir => _reward != null && _reward.CanShowAd();
        private static void Paid(string kind, AdValue v) { if (v != null) Olcum.Olay("ad_paid", ("kind", kind), ("value", v.Value / 1000000.0), ("currency", v.CurrencyCode ?? "")); }

        public void Gecis(Action done)
        {
            var ad = _inter; _inter = null; if (ad == null || !ad.CanShowAd()) { LoadInter(); done(); return; } bool fired = false; void End() { if (fired) return; fired = true; ad.Destroy(); LoadInter(); done(); }
            ad.OnAdFullScreenContentClosed += End; ad.OnAdFullScreenContentFailed += _ => End(); ad.OnAdPaid += v => Paid("inter", v); ad.Show();
        }
        public void Odullu(Action<bool> done)
        {
            var ad = _reward; _reward = null; if (ad == null || !ad.CanShowAd()) { LoadReward(); done(false); return; } bool earned = false, fired = false; void End() { if (fired) return; fired = true; ad.Destroy(); LoadReward(); done(earned); }
            ad.OnAdFullScreenContentClosed += End; ad.OnAdFullScreenContentFailed += _ => End(); ad.OnAdPaid += v => Paid("reward", v); ad.Show(_ => earned = true);
        }
    }
}
#endif
