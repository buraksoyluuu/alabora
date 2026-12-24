// Unity IAP. Verme işi Gelir.Alindi'da: kalıcı ürün zaten varsa, tükenen ürünün işlemi zaten işlendiyse ikinci kez verilmez.
#if AL_IAP && (UNITY_ANDROID || UNITY_IOS)
using System;
using UnityEngine;
using UnityEngine.Purchasing;
using UnityEngine.Purchasing.Extension;

namespace Alabora.Sdk
{
    public sealed class IapProvider : Magaza.ISaglayici, IDetailedStoreListener
    {
        private const string Prefix = "app.alabora."; private IStoreController _c; private IExtensionProvider _x; private Action<AlimSonuc> _done; private static IapProvider _i;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)] private static void Boot() { if (!Application.isEditor) Magaza.P = _i = new IapProvider(); }
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)] private static void Open() => _i?.Init();
        private void Init()
        {
            try { var b = ConfigurationBuilder.Instance(StandardPurchasingModule.Instance()); foreach (Cephane.Urun u in Cephane.Urunler) b.AddProduct(Prefix + u.kod, u.tukenir ? ProductType.Consumable : ProductType.NonConsumable); UnityPurchasing.Initialize(this, b); }
            catch (Exception e) { Debug.LogWarning("[Shop] açılamadı: " + e.Message); }
        }
        private static string KeyOf(Product p) { var id = p?.definition?.id ?? ""; return id.StartsWith(Prefix) ? id.Substring(Prefix.Length) : ""; }
        private Product Of(string key) => _c?.products.WithID(Prefix + key);
        public string Fiyat(string key) { var p = Of(key); return p != null && p.availableToPurchase ? p.metadata?.localizedPriceString ?? "" : ""; }
        public void Al(string key, Action<AlimSonuc> done) { var p = Of(key); if (p == null || !p.availableToPurchase) { done(AlimSonuc.Hata); return; } _done = done; _c.InitiatePurchase(p.definition.id); }
        private void Finish(AlimSonuc r) { var d = _done; _done = null; d?.Invoke(r); }
        /// <summary>Makbuzu olan kalıcı ürünler (yeni telefon, geri yükleme) verilir.</summary>
        private void Sync() { if (_c == null || GameRoot.I == null || GameRoot.I.gelir == null) return; foreach (var p in _c.products.all) if (p != null && p.hasReceipt && p.definition.type == ProductType.NonConsumable) GameRoot.I.gelir.Alindi(KeyOf(p), p.transactionID); }
        public void GeriYukle(Action<bool> done)
        {
            if (_x == null) { done(false); return; } Action<bool, string> cb = (ok, _) => { Sync(); done(ok); };
            if (Application.platform == RuntimePlatform.IPhonePlayer) _x.GetExtension<IAppleExtensions>().RestoreTransactions(cb); else _x.GetExtension<IGooglePlayStoreExtensions>().RestoreTransactions(cb);
        }
        public void OnInitialized(IStoreController c, IExtensionProvider x) { _c = c; _x = x; try { if (Application.platform == RuntimePlatform.IPhonePlayer) x.GetExtension<IAppleExtensions>().RegisterPurchaseDeferredListener(_ => Finish(AlimSonuc.Bekliyor)); } catch (Exception e) { Debug.LogWarning("[Shop] " + e.Message); } Sync(); }
        public void OnInitializeFailed(InitializationFailureReason e) => Debug.LogWarning("[Shop] " + e); public void OnInitializeFailed(InitializationFailureReason e, string m) => Debug.LogWarning("[Shop] " + e + " " + m);
        public PurchaseProcessingResult ProcessPurchase(PurchaseEventArgs e)
        {
            var p = e.purchasedProduct; if (GameRoot.I == null || GameRoot.I.gelir == null) return PurchaseProcessingResult.Pending; /* sonraki açılışta yine gelir */ if (_done != null) Olcum.Olay("iap_purchase", ("item", KeyOf(p)), ("value", (double)(p.metadata?.localizedPrice ?? 0)), ("currency", p.metadata?.isoCurrencyCode ?? "")); GameRoot.I.gelir.Alindi(KeyOf(p), p.transactionID); Finish(AlimSonuc.Tamam); return PurchaseProcessingResult.Complete;
        }
        public void OnPurchaseFailed(Product p, PurchaseFailureReason r) => Failed(p, r); public void OnPurchaseFailed(Product p, PurchaseFailureDescription d) => Failed(p, d.reason);
        private void Failed(Product p, PurchaseFailureReason r)
        {
            Debug.LogWarning("[Shop] " + r); if (r == PurchaseFailureReason.DuplicateTransaction && p != null && p.definition.type == ProductType.NonConsumable) { GameRoot.I?.gelir.Alindi(KeyOf(p), p.transactionID); Finish(AlimSonuc.Tamam); return; } Finish(r == PurchaseFailureReason.UserCancelled ? AlimSonuc.Vazgecti : AlimSonuc.Hata);
        }
    }
}
#endif
