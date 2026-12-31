#!/usr/bin/env python3
"""ALABORA App Store sayfası: metinler, ekran görüntüleri, yaş anketi. İncelemeye GÖNDERMEZ.
Kullanım (CI): python asc_sayfa.py durum | metin | gorsel | yas | genel"""
import glob, hashlib, json, os, sys
import requests
from asc_urun import call, app_id
B = os.path.dirname(os.path.abspath(__file__))
SURUM = "1.0.4"   # App Store'a hazirlanan sürüm
SITE = "https://buraksoyluuu.github.io/alabora/"
YAS = {"violenceRealistic": "FREQUENT_OR_INTENSE", "violenceCartoonOrFantasy": "NONE", "violenceRealisticProlongedGraphicOrSadistic": "NONE",
       "gunsOrOtherWeapons": "FREQUENT_OR_INTENSE", "profanityOrCrudeHumor": "NONE", "matureOrSuggestiveThemes": "NONE", "horrorOrFearThemes": "NONE",
       "medicalOrTreatmentInformation": "NONE", "alcoholTobaccoOrDrugUseOrReferences": "NONE", "gamblingSimulated": "NONE", "sexualContentOrNudity": "NONE",
       "sexualContentGraphicAndNudity": "NONE", "contests": "NONE", "gambling": False, "unrestrictedWebAccess": False, "lootBox": False,
       "advertising": True, "userGeneratedContent": False, "messagingAndChat": False, "parentalControls": False, "ageAssurance": False, "healthOrWellnessTopics": False,
       "datingAndRelationships": False, "sharedLocation": False, "socialMedia": False, "socialMediaAgeRestricted": False}


def surum(aid):
    v = call("GET", f"/v1/apps/{aid}/appStoreVersions", params={"limit": 5, "filter[platform]": "IOS"})["data"]
    for x in v:
        print("sürüm", x["attributes"]["versionString"], x["attributes"].get("appStoreState"))
    return [x for x in v if x["attributes"].get("appStoreState") in ("PREPARE_FOR_SUBMISSION", "DEVELOPER_REJECTED", "METADATA_REJECTED", "REJECTED")][0]["id"]


def bilgi(aid):
    d = call("GET", f"/v1/apps/{aid}/appInfos")["data"]
    return [x for x in d if x["attributes"].get("appStoreState") != "READY_FOR_SALE"][0]


def dosyalar():
    return [json.load(open(p, encoding="utf-8")) for p in sorted(glob.glob(B + "/metin/*.json"))]


def durum():
    aid = app_id(); vid = surum(aid); i = bilgi(aid)
    print("yaş:", i["attributes"].get("appStoreAgeRating"), i["attributes"].get("australiaAgeRating"), i["attributes"].get("brazilAgeRatingV2"))
    for x in call("GET", f"/v1/appInfos/{i['id']}/appInfoLocalizations")["data"]:
        print("bilgi", {k: x["attributes"].get(k) for k in ("locale", "name", "subtitle", "privacyPolicyUrl")})
    for x in call("GET", f"/v1/appStoreVersions/{vid}/appStoreVersionLocalizations")["data"]:
        a = x["attributes"]; print("sayfa", a["locale"], "açıklama", len(a.get("description") or ""), "anahtar", a.get("keywords"), a.get("supportUrl"))
        for s in call("GET", f"/v1/appStoreVersionLocalizations/{x['id']}/appScreenshotSets")["data"]:
            n = call("GET", f"/v1/appScreenshotSets/{s['id']}/appScreenshots")["data"]
            print("  görsel", s["attributes"]["screenshotDisplayType"], [q["attributes"]["assetDeliveryState"]["state"] for q in n])
    print("anket", json.dumps(call("GET", f"/v1/appInfos/{i['id']}/ageRatingDeclaration")["data"]["attributes"]))


def yaz(tur, ust_tur, ust, mevcut, loc, attr):
    if loc in mevcut:
        call("PATCH", f"/v1/{tur}/{mevcut[loc]}", {"data": {"type": tur, "id": mevcut[loc], "attributes": attr}}); return mevcut[loc]
    ad = ust_tur[:-1]
    return call("POST", f"/v1/{tur}", {"data": {"type": tur, "attributes": {"locale": loc, **attr}, "relationships": {ad: {"data": {"type": ust_tur, "id": ust}}}}})["data"]["id"]



def inceleme():
    """Yalniz okur: gonderimlerin ve icindeki kalemlerin durumu. Ret gerekcesini API vermez."""
    aid = app_id()
    for x in call("GET", f"/v1/apps/{aid}/appStoreVersions", params={"limit": 5, "filter[platform]": "IOS"})["data"]:
        print("sürüm mağaza", x["attributes"]["versionString"], x["attributes"]["appStoreState"])
    for r in call("GET", "/v1/reviewSubmissions", params={"filter[app]": aid, "limit": 5})["data"]:
        a = r["attributes"]; print("sürüm gönderim", a.get("submittedDate"), a.get("state"))
        d = call("GET", f"/v1/reviewSubmissions/{r['id']}/items", params={"limit": 50, "include": "appStoreVersion"})
        for x in d["data"]:
            print("sürüm   kalem", x["attributes"], [k for k, v in x.get("relationships", {}).items() if (v or {}).get("data")])
    for x in call("GET", f"/v1/apps/{aid}/inAppPurchasesV2", params={"limit": 50})["data"]:
        print("sürüm   ürün", x["attributes"].get("productId"), x["attributes"].get("state"))


def metin():
    aid = app_id(); vid = surum(aid); iid = bilgi(aid)["id"]
    m1 = {x["attributes"]["locale"]: x["id"] for x in call("GET", f"/v1/appInfos/{iid}/appInfoLocalizations")["data"]}
    m2 = {x["attributes"]["locale"]: x["id"] for x in call("GET", f"/v1/appStoreVersions/{vid}/appStoreVersionLocalizations")["data"]}
    for d in dosyalar():
        assert len(d["subtitle"]) <= 30 and len(d["keywords"]) <= 100 and len(d["promotionalText"]) <= 170 and len(d["description"]) <= 4000, d["locale"]
        tr = d["locale"] == "tr"
        a = {"subtitle": d["subtitle"], "privacyPolicyUrl": SITE + ("gizlilik/" if tr else "privacy/")}
        if d["locale"] not in m1:
            a["name"] = "ALABORA"
        yaz("appInfoLocalizations", "appInfos", iid, m1, d["locale"], a)
        yaz("appStoreVersionLocalizations", "appStoreVersions", vid, m2, d["locale"], {"description": d["description"], "keywords": d["keywords"], "promotionalText": d["promotionalText"], "supportUrl": SITE, "marketingUrl": SITE, **({"whatsNew": d["whatsNew"]} if d.get("whatsNew") else {})})
        print("metin yazıldı:", d["locale"])
    call("PATCH", f"/v1/appInfos/{iid}", {"data": {"type": "appInfos", "id": iid, "relationships": {"primaryCategory": {"data": {"type": "appCategories", "id": "GAMES"}}, "primarySubcategoryOne": {"data": {"type": "appCategories", "id": "GAMES_ACTION"}}}}})
    durum()


def yas():
    aid = app_id(); iid = bilgi(aid)["id"]; d = call("GET", f"/v1/appInfos/{iid}/ageRatingDeclaration")["data"]
    a = {k: v for k, v in YAS.items() if k in d["attributes"]}
    print("ankette olup bizde olmayan:", [k for k in d["attributes"] if k not in YAS])
    call("PATCH", f"/v1/ageRatingDeclarations/{d['id']}", {"data": {"type": "ageRatingDeclarations", "id": d["id"], "attributes": a}})
    durum()


def gorsel():
    """gorsel/ios/<dil>/*.jpg (2796x1290) -> APP_IPHONE_67; eskiler silinir."""
    aid = app_id(); vid = surum(aid)
    for x in call("GET", f"/v1/appStoreVersions/{vid}/appStoreVersionLocalizations")["data"]:
        fs = sorted(glob.glob(f"{B}/gorsel/ios/{x['attributes']['locale']}/*.jpg"))
        if not fs:
            continue
        sets = {s["attributes"]["screenshotDisplayType"]: s["id"] for s in call("GET", f"/v1/appStoreVersionLocalizations/{x['id']}/appScreenshotSets")["data"]}
        sid = sets.get("APP_IPHONE_67") or call("POST", "/v1/appScreenshotSets", {"data": {"type": "appScreenshotSets", "attributes": {"screenshotDisplayType": "APP_IPHONE_67"},
            "relationships": {"appStoreVersionLocalization": {"data": {"type": "appStoreVersionLocalizations", "id": x["id"]}}}}})["data"]["id"]
        for q in call("GET", f"/v1/appScreenshotSets/{sid}/appScreenshots")["data"]:
            call("DELETE", f"/v1/appScreenshots/{q['id']}")
        for f in fs:
            data = open(f, "rb").read()
            r = call("POST", "/v1/appScreenshots", {"data": {"type": "appScreenshots", "attributes": {"fileName": os.path.basename(f), "fileSize": len(data)},
                "relationships": {"appScreenshotSet": {"data": {"type": "appScreenshotSets", "id": sid}}}}})["data"]
            for op in r["attributes"]["uploadOperations"]:
                requests.request(op["method"], op["url"], data=data[op["offset"]:op["offset"] + op["length"]], headers={h["name"]: h["value"] for h in op["requestHeaders"]}, timeout=120).raise_for_status()
            call("PATCH", f"/v1/appScreenshots/{r['id']}", {"data": {"type": "appScreenshots", "id": r["id"], "attributes": {"uploaded": True, "sourceFileChecksum": hashlib.md5(data).hexdigest()}}})
            print("yüklendi", x["attributes"]["locale"], os.path.basename(f))



def genel():
    """Telif, içerik hakkı, ücretsiz fiyat, ülkeler (Çin ana kara hariç), inceleme notu. İletişim bilgisi hesaptaki başka bir uygulamadan alınır, günlüğe yazılmaz."""
    aid = app_id(); vid = surum(aid)
    call("PATCH", f"/v1/appStoreVersions/{vid}", {"data": {"type": "appStoreVersions", "id": vid, "attributes": {"copyright": "2026 Burak Soylu", "releaseType": "MANUAL"}}})
    call("PATCH", f"/v1/apps/{aid}", {"data": {"type": "apps", "id": aid, "attributes": {"contentRightsDeclaration": "USES_THIRD_PARTY_CONTENT"}}})
    print("metin: telif, içerik hakkı, elle yayın tamam")
    try:
        var = bool(call("GET", f"/v1/apps/{aid}/appPriceSchedule").get("data"))
    except requests.HTTPError:
        var = False
    if not var:
        pp = call("GET", f"/v1/apps/{aid}/appPricePoints", params={"filter[territory]": "USA", "limit": 50})["data"]
        sifir = [p["id"] for p in pp if float(p["attributes"]["customerPrice"]) == 0][0]
        call("POST", "/v1/appPriceSchedules", {"data": {"type": "appPriceSchedules", "relationships": {"app": {"data": {"type": "apps", "id": aid}}, "baseTerritory": {"data": {"type": "territories", "id": "USA"}},
            "manualPrices": {"data": [{"type": "appPrices", "id": "${p0}"}]}}}, "included": [{"type": "appPrices", "id": "${p0}", "attributes": {"startDate": None}, "relationships": {"appPricePoint": {"data": {"type": "appPricePoints", "id": sifir}}}}]})
    print("metin: ücretsiz")
    try:
        var = bool(call("GET", f"/v1/apps/{aid}/appAvailabilityV2").get("data"))
    except requests.HTTPError:
        var = False
    if not var:
        terr = [t["id"] for t in call("GET", "/v1/territories", params={"limit": 200})["data"]]
        call("POST", "/v2/appAvailabilities", {"data": {"type": "appAvailabilities", "attributes": {"availableInNewTerritories": True}, "relationships": {"app": {"data": {"type": "apps", "id": aid}},
            "territoryAvailabilities": {"data": [{"type": "territoryAvailabilities", "id": "${%s}" % t} for t in terr]}}},
            "included": [{"type": "territoryAvailabilities", "id": "${%s}" % t, "attributes": {"available": t != "CHN"}, "relationships": {"territory": {"data": {"type": "territories", "id": t}}}} for t in terr]})
        print("metin: ülke", len(terr) - 1)
    kisi = None
    for x in call("GET", "/v1/apps", params={"limit": 50})["data"]:
        if x["id"] == aid or kisi:
            continue
        for v in call("GET", f"/v1/apps/{x['id']}/appStoreVersions", params={"limit": 3})["data"]:
            d = (call("GET", f"/v1/appStoreVersions/{v['id']}/appStoreReviewDetail").get("data") or {}).get("attributes") or {}
            if d.get("contactPhone") and d.get("contactEmail"):
                kisi = {k: d[k] for k in ("contactFirstName", "contactLastName", "contactPhone", "contactEmail")}; break
    print("metin: iletişim bilgisi", "bulundu" if kisi else "YOK")
    if kisi:
        a = {**kisi, "demoAccountRequired": False, "notes": NOT}
        d = call("GET", f"/v1/appStoreVersions/{vid}/appStoreReviewDetail").get("data")
        if d:
            call("PATCH", f"/v1/appStoreReviewDetails/{d['id']}", {"data": {"type": "appStoreReviewDetails", "id": d["id"], "attributes": a}})
        else:
            call("POST", "/v1/appStoreReviewDetails", {"data": {"type": "appStoreReviewDetails", "attributes": a, "relationships": {"appStoreVersion": {"data": {"type": "appStoreVersions", "id": vid}}}}})
        print("metin: inceleme bilgisi yazıldı")


def derleme(ad=SURUM):
    """Reddedilen sürümün adını `ad` yapar, o adın en yeni derlemesini ve inceleme notunu bağlar. İncelemeye GÖNDERMEZ."""
    import time
    aid = app_id(); vid = surum(aid)
    for _ in range(60):
        b = call("GET", "/v1/builds", params={"filter[app]": aid, "filter[preReleaseVersion.version]": ad, "sort": "-uploadedDate", "limit": 1})["data"]
        if b and b[0]["attributes"]["processingState"] == "VALID":
            break
        print("sürüm işleniyor", [x["attributes"]["processingState"] for x in b], flush=True); time.sleep(30)
    else:
        raise SystemExit("derleme hazır değil")
    b = b[0]; print("sürüm derleme", ad, b["attributes"]["version"], "şifreleme beyanı", b["attributes"].get("usesNonExemptEncryption"))
    call("PATCH", f"/v1/appStoreVersions/{vid}", {"data": {"type": "appStoreVersions", "id": vid, "attributes": {"versionString": ad, "releaseType": "MANUAL"}}})
    call("PATCH", f"/v1/appStoreVersions/{vid}/relationships/build", {"data": {"type": "builds", "id": b["id"]}})
    d = call("GET", f"/v1/appStoreVersions/{vid}/appStoreReviewDetail")["data"]
    call("PATCH", f"/v1/appStoreReviewDetails/{d['id']}", {"data": {"type": "appStoreReviewDetails", "id": d["id"], "attributes": {"notes": NOT}}})
    v = call("GET", f"/v1/appStoreVersions/{vid}")["data"]["attributes"]
    n = call("GET", f"/v1/appStoreVersions/{vid}/appStoreReviewDetail")["data"]["attributes"].get("notes") or ""
    print("sürüm son durum", v["versionString"], v.get("appStoreState"), v.get("releaseType"), "derleme", call("GET", f"/v1/appStoreVersions/{vid}/build")["data"]["attributes"]["version"], "not", len(n), n == NOT)


def yeni():
    """Canlı sürümün üstüne SURUM adlı taslağı açar (varsa dokunmaz), metinleri yazar. GÖNDERMEZ."""
    aid = app_id()
    v = call("GET", f"/v1/apps/{aid}/appStoreVersions", params={"limit": 10, "filter[platform]": "IOS"})["data"]
    if not [x for x in v if x["attributes"]["versionString"] == SURUM]:
        call("POST", "/v1/appStoreVersions", {"data": {"type": "appStoreVersions", "attributes": {"platform": "IOS", "versionString": SURUM, "releaseType": "MANUAL", "copyright": "2026 Burak Soylu"},
            "relationships": {"app": {"data": {"type": "apps", "id": aid}}}}}); print("sürüm açıldı", SURUM)
    metin()


def gonder():
    """SURUM taslağını ve READY_TO_SUBMIT ürünleri incelemeye gönderir. Onaydan sonra yayın elle yapılır."""
    aid = app_id(); vid = surum(aid); v = call("GET", f"/v1/appStoreVersions/{vid}")["data"]["attributes"]
    assert v["versionString"] == SURUM and v["releaseType"] == "MANUAL", v; assert call("GET", f"/v1/appStoreVersions/{vid}/build")["data"], "derleme bağlı değil"
    for x in call("GET", f"/v1/apps/{aid}/inAppPurchasesV2", params={"limit": 50})["data"]:
        if x["attributes"]["state"] == "READY_TO_SUBMIT":
            call("POST", "/v1/inAppPurchaseSubmissions", {"data": {"type": "inAppPurchaseSubmissions", "relationships": {"inAppPurchaseV2": {"data": {"type": "inAppPurchases", "id": x["id"]}}}}}); print("sürüm ürün gönderildi", x["attributes"]["productId"])
    ac = [r for r in call("GET", "/v1/reviewSubmissions", params={"filter[app]": aid, "filter[state]": "READY_FOR_REVIEW", "limit": 5})["data"]]
    rid = ac[0]["id"] if ac else call("POST", "/v1/reviewSubmissions", {"data": {"type": "reviewSubmissions", "attributes": {"platform": "IOS"}, "relationships": {"app": {"data": {"type": "apps", "id": aid}}}}})["data"]["id"]
    if not call("GET", f"/v1/reviewSubmissions/{rid}/items")["data"]:
        call("POST", "/v1/reviewSubmissionItems", {"data": {"type": "reviewSubmissionItems", "relationships": {"reviewSubmission": {"data": {"type": "reviewSubmissions", "id": rid}}, "appStoreVersion": {"data": {"type": "appStoreVersions", "id": vid}}}}})
    r = call("PATCH", f"/v1/reviewSubmissions/{rid}", {"data": {"type": "reviewSubmissions", "id": rid, "attributes": {"submitted": True}}}); print("sürüm gönderildi", r["data"]["attributes"].get("state")); inceleme()


NOT = """1. Screen recording
A recording captured on a physical iPhone was attached to our reply in App Store Connect for version 1.0.2. It starts with launching the app and shows the first-launch birth year question, the main menu, two full chapters, the ARMORY, the SHOP, two in-app purchases (1,000 CP and 14,000 CP) and the SETTINGS screen. The RESTORE button is visible at the bottom right of the SHOP. The game language in the recording is Turkish; it can be switched to English in SETTINGS.
- That recording was reviewed with version 1.0.2, which is approved and live. Version 1.0.4 keeps the same launch, menu and purchase flows. It adds four ULTRA weapons, a redesigned SHOP layout and more local reminder notifications.
- Accounts: the app has no registration, login or account, so there is no account deletion flow.
- User-generated content: none. There is no chat, sharing or multiplayer.
- Paid content: shown in the recording under main menu > ARMORY > SHOP.

2. Purpose and audience
ALABORA is a single-player first-person action game for players aged 13 and over. The player defends a ship and can tilt the whole deck so that enemies slide into the sea. It offers short missions of about one minute that can be played offline.

3. How to access the main features
No login or sample files are needed. The game is landscape only.
- Tap PLAY, choose the story mode and start chapter 1.
- Left thumb moves, right thumb looks, the FIRE button shoots.
- Hold TILT on the left side to lean the ship. The phone itself does not need to be tilted.
- ARMORY contains weapons, outfits and the SHOP. Some shop items unlock after chapter 3 or chapter 12.
- ULTRA weapons: main menu > ARMORY > SHOP. The first one (POSEIDON) is earned free after chapter 6; in battle, the ULTRA button on the right lights up when it is charged.

4. External services
- Apple In-App Purchase (StoreKit): all payments.
- Google AdMob: ads. On iOS they are non-personalized. We do not use the IDFA and do not track.
- Google Firebase: Analytics, Crashlytics and Remote Config.
There is no authentication service, no other payment processor and no AI service in the app.

5. Regional differences
The app works the same way in all regions where it is available. The interface is in Turkish and English.

6. Regulated industry or protected material
The app is not in a regulated industry. Third-party assets are used under their licenses: Microsoft Rocketbox character models (MIT License), Unity FPS Sample arms (Unity Companion License) and open-licensed fonts (SIL Open Font License).

7. In-app purchases
- Consumable: 1,000 / 6,000 / 14,000 CP, the in-game currency, which can also be earned by playing.
- Non-consumable: Starter Pack, Remove Ads (removes ads between chapters), five weapons (Mizrak, Lodos, Akrep, Firtina, Kraken), one outfit set and, new in this version, three ULTRA weapons (Kasirga, Capa, Simsek) and an ULTRA bundle of all three.
There are no subscriptions, loot boxes or random paid rewards."""

if __name__ == "__main__":
    {"durum": durum, "inceleme": inceleme, "metin": metin, "gorsel": gorsel, "yas": yas, "genel": genel, "derleme": derleme, "yeni": yeni, "gonder": gonder}[sys.argv[1]]()
