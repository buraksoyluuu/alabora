"""App Store Connect: uygulama içi satın alma ürünlerini listele / oluştur (API anahtarıyla, tarayıcısız).

Kullanım (CI): python asc_iap.py list | create | screenshots <png>
Ortam: APPSTORE_KEY_ID, APPSTORE_ISSUER_ID, APPSTORE_P8 (base64 ya da düz PEM)
"""
import base64, json, os, sys, time, hashlib
import jwt, requests

BUNDLE = "app.alabora.game"
PLAY = "com.kilimgames.alabora"
ONEK = "app.alabora."
API = "https://api.appstoreconnect.apple.com"
LOC = ("tr", "en-US")
# kod: (kalici mi, USD, [(ad <=30, aciklama <=45) tr, en]) -> Core/Cephane.cs Urunler ile ayni
PRODUCTS = {
    "baslangic": (True, "1.99", [("Başlangıç paketi", "2.000 CP, 4x dürbün, Pas kaplama"), ("Starter pack", "2,000 CP, 4x scope, Rust finish")]),
    "reklamsiz": (True, "4.99", [("Reklamsız", "Bölüm arası reklamları kaldırır"), ("No ads", "Removes ads between chapters")]),
    "cp_1000": (False, "0.99", [("1.000 CP", "Silah, eklenti ve giyim almak için"), ("1,000 CP", "For weapons, parts and outfits")]),
    "cp_6000": (False, "4.99", [("6.000 CP", "Silah, eklenti ve giyim almak için"), ("6,000 CP", "For weapons, parts and outfits")]),
    "cp_14000": (False, "9.99", [("14.000 CP", "Silah, eklenti ve giyim almak için"), ("14,000 CP", "For weapons, parts and outfits")]),
    "silah_mizrak": (True, "2.99", [("MIZRAK", "Arka arkaya üç düşmanı delen tüfek"), ("MIZRAK rifle", "Pierces up to three enemies")]),
    "silah_lodos": (True, "2.99", [("LODOS", "Kalabalığı iten geniş saçmalı pompalı"), ("LODOS shotgun", "Wide spread, pushes crowds")]),
    "silah_akrep": (True, "3.99", [("AKREP", "Tutuşturan ağır toplu tabanca"), ("AKREP revolver", "Heavy revolver that burns")]),
    "silah_firtina": (True, "4.99", [("FIRTINA", "75 mermili makineli tüfek"), ("FIRTINA machine gun", "75-round machine gun")]),
    "silah_kraken": (True, "4.99", [("KRAKEN", "Patlayan mermi atan bombaatar"), ("KRAKEN launcher", "Fires exploding rounds")]),
    "silah_kasirga": (True, "5.99", [("KASIRGA", "ULTRA: altı namlulu döner makineli"), ("KASIRGA minigun", "ULTRA: six-barrel rotary gun")]),
    "silah_capa": (True, "5.99", [("ÇAPA", "ULTRA: düşmanı denize çeken zıpkın topu"), ("ÇAPA harpoon", "ULTRA: hauls enemies overboard")]),
    "silah_simsek": (True, "5.99", [("ŞİMŞEK", "ULTRA: herkesi delen elektromanyetik top"), ("ŞİMŞEK railgun", "ULTRA: pierces everyone in line")]),
    "ultra_paket": (True, "12.99", [("ULTRA PAKETİ", "KASIRGA, ÇAPA ve ŞİMŞEK birlikte"), ("ULTRA PACK", "KASIRGA, ÇAPA and ŞİMŞEK together")]),
    "set_komando": (True, "2.99", [("Fırtına Komandosu", "Kamuflaj, maske, ağır zırh, eldiven"), ("Storm Commando", "Camo, mask, heavy armor, gloves")]),
}
REVIEW_NOTE = "Main menu > CEPHANELIK (Armory) > MAGAZA (Shop). Some items appear after chapter 3 or 12. No loot boxes."


def token():
    import re
    raw = os.environ["APPSTORE_P8"].strip()
    if "PRIVATE KEY" not in raw:
        raw = base64.b64decode(raw).decode()
    body = re.sub(r"\s+", "", re.sub(r"-----(BEGIN|END) PRIVATE KEY-----", "", raw))
    p8 = "-----BEGIN PRIVATE KEY-----\n" + "\n".join(body[i:i + 64] for i in range(0, len(body), 64)) + "\n-----END PRIVATE KEY-----\n"
    now = int(time.time())
    return jwt.encode({"iss": os.environ["APPSTORE_ISSUER_ID"], "iat": now, "exp": now + 1100, "aud": "appstoreconnect-v1"},
                      p8, algorithm="ES256", headers={"kid": os.environ["APPSTORE_KEY_ID"], "typ": "JWT"})


S = requests.Session()


def call(method, path, body=None, params=None):
    r = S.request(method, API + path, headers={"Authorization": "Bearer " + token(), "Content-Type": "application/json"},
                  data=json.dumps(body) if body is not None else None, params=params, timeout=60)
    if r.status_code >= 400:
        print("HATA", method, path, r.status_code, r.text[:1500])
        r.raise_for_status()
    return r.json() if r.text else {}


def app_id():
    d = call("GET", "/v1/apps", params={"filter[bundleId]": BUNDLE})
    return d["data"][0]["id"]


def existing(aid):
    out = {}
    d = call("GET", f"/v1/apps/{aid}/inAppPurchasesV2", params={"limit": 200})
    for x in d["data"]:
        out[x["attributes"]["productId"]] = x
    return out


def list_():
    aid = app_id()
    for pid, x in existing(aid).items():
        a = x["attributes"]
        print(pid, a.get("state"), a.get("name"), x["id"])


def price_point(iap_id, usd):
    url = f"/v2/inAppPurchases/{iap_id}/pricePoints"
    params = {"filter[territory]": "USA", "limit": 200}
    while True:
        d = call("GET", url, params=params)
        for p in d["data"]:
            if p["attributes"]["customerPrice"] in (usd, usd + "0"):
                return p["id"]
        nxt = d.get("links", {}).get("next")
        if not nxt:
            break
        url, params = nxt.replace(API, ""), None
    raise SystemExit("fiyat noktası yok: " + usd)


def create():
    aid = app_id()
    have = existing(aid)
    terr = [t["id"] for t in call("GET", "/v1/territories", params={"limit": 200})["data"]]
    for key, (forever, usd, texts) in PRODUCTS.items():
        pid = ONEK + key; ref = texts[0][0]
        if pid in have:
            st = have[pid]["attributes"].get("state")
            print("var:", pid, st)
            if st in ("WAITING_FOR_REVIEW", "IN_REVIEW", "APPROVED", "PENDING_BINARY_APPROVAL"):
                continue   # incelemedeki ürün değiştirilemez
            iid = have[pid]["id"]
        else:
            d = call("POST", "/v2/inAppPurchases", {"data": {"type": "inAppPurchases", "attributes": {
                "name": ref, "productId": pid, "inAppPurchaseType": "NON_CONSUMABLE" if forever else "CONSUMABLE", "reviewNote": REVIEW_NOTE, "familySharable": False},
                "relationships": {"app": {"data": {"type": "apps", "id": aid}}}}})
            iid = d["data"]["id"]
            print("oluştu:", pid, iid)
        # yerelleştirmeler
        locs = {x["attributes"]["locale"] for x in call("GET", f"/v2/inAppPurchases/{iid}/inAppPurchaseLocalizations")["data"]}
        for loc, (n, dsc) in zip(LOC, texts):
            if loc in locs:
                continue
            call("POST", "/v1/inAppPurchaseLocalizations", {"data": {"type": "inAppPurchaseLocalizations",
                "attributes": {"locale": loc, "name": n, "description": dsc},
                "relationships": {"inAppPurchaseV2": {"data": {"type": "inAppPurchases", "id": iid}}}}})
            print("  yerel:", loc)
        # fiyat (ABD tabanlı, diğer ülkeler otomatik eşdeğer)
        try:
            call("GET", f"/v2/inAppPurchases/{iid}/iapPriceSchedule")
            sched = True
        except Exception:
            sched = False
        if not sched:
            pp = price_point(iid, usd)
            call("POST", "/v1/inAppPurchasePriceSchedules", {
                "data": {"type": "inAppPurchasePriceSchedules",
                         "relationships": {"inAppPurchase": {"data": {"type": "inAppPurchases", "id": iid}},
                                           "baseTerritory": {"data": {"type": "territories", "id": "USA"}},
                                           "manualPrices": {"data": [{"type": "inAppPurchasePrices", "id": "${p0}"}]}}},
                "included": [{"type": "inAppPurchasePrices", "id": "${p0}",
                              "attributes": {"startDate": None},
                              "relationships": {"inAppPurchasePricePoint": {"data": {"type": "inAppPurchasePricePoints", "id": pp}}}}]})
            print("  fiyat:", usd)
        # tüm ülkelerde satış
        try:
            call("GET", f"/v2/inAppPurchases/{iid}/inAppPurchaseAvailability")
            avail = True
        except Exception:
            avail = False
        if not avail:
            call("POST", "/v1/inAppPurchaseAvailabilities", {"data": {"type": "inAppPurchaseAvailabilities",
                "attributes": {"availableInNewTerritories": True},
                "relationships": {"inAppPurchase": {"data": {"type": "inAppPurchases", "id": iid}},
                                  "availableTerritories": {"data": [{"type": "territories", "id": t} for t in terr]}}}})
            print("  ülkeler:", len(terr))


def screenshots(png):
    """İnceleme ekran görüntüsü (her ürüne aynı ebeveyn kartı görseli)."""
    data = open(png, "rb").read()
    aid = app_id()
    for pid, x in existing(aid).items():
        iid = x["id"]
        try:
            cur = call("GET", f"/v2/inAppPurchases/{iid}/appStoreReviewScreenshot")
            if cur.get("data"):
                print("ekran var:", pid); continue
        except Exception:
            pass
        r = call("POST", "/v1/inAppPurchaseAppStoreReviewScreenshots", {"data": {"type": "inAppPurchaseAppStoreReviewScreenshots",
            "attributes": {"fileName": "review.png", "fileSize": len(data)},
            "relationships": {"inAppPurchaseV2": {"data": {"type": "inAppPurchases", "id": iid}}}}})
        sid = r["data"]["id"]
        for op in r["data"]["attributes"]["uploadOperations"]:
            chunk = data[op["offset"]:op["offset"] + op["length"]]
            requests.request(op["method"], op["url"], data=chunk, headers={h["name"]: h["value"] for h in op["requestHeaders"]}, timeout=120).raise_for_status()
        call("PATCH", f"/v1/inAppPurchaseAppStoreReviewScreenshots/{sid}", {"data": {"type": "inAppPurchaseAppStoreReviewScreenshots", "id": sid,
            "attributes": {"uploaded": True, "sourceFileChecksum": hashlib.md5(data).hexdigest()}}})
        print("ekran yüklendi:", pid)


if __name__ == "__main__":
    cmd = sys.argv[1] if len(sys.argv) > 1 else "list"
    {"list": list_, "create": create}.get(cmd, lambda: screenshots(sys.argv[2]))()
    if cmd != "list":
        list_()
