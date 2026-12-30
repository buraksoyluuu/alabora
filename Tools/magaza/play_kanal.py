"""Google Play kanallari: IS=play-kanal yalniz gosterir; IS=play-alfa ic testteki surumu kapali teste (alpha) ilerletir. Uretime dokunmaz."""
import json, os, sys
from google.oauth2 import service_account
from google.auth.transport.requests import AuthorizedSession
PKG = "com.kilimgames.alabora"
s = AuthorizedSession(service_account.Credentials.from_service_account_info(json.loads(os.environ["GOOGLE_PLAY_JSON"]), scopes=["https://www.googleapis.com/auth/androidpublisher"]))
B = f"https://androidpublisher.googleapis.com/androidpublisher/v3/applications/{PKG}/edits"
def bak(r, ne):
    if not r.ok: print("sürüm HATA", ne, r.status_code, r.text[:500]); sys.exit(1)
    return r.json() if r.text else {}
e = bak(s.post(B, json={}), "taslak")["id"]
K = {t["track"]: t.get("releases", []) for t in bak(s.get(f"{B}/{e}/tracks"), "kanallar").get("tracks", [])}
for k, v in K.items():
    for r in v: print("sürüm", k, r.get("name"), r.get("versionCodes"), r.get("status"))
if os.environ.get("IS") != "play-alfa": bak(s.delete(f"{B}/{e}"), "taslak sil"); sys.exit(0)
enb = lambda l: max([int(c) for r in l for c in r.get("versionCodes", [])] or [0])
ic = max(K.get("internal", []), key=lambda r: enb([r])); kod = enb([ic])
if kod <= enb(K.get("alpha", [])): print("sürüm alpha zaten güncel", kod); bak(s.delete(f"{B}/{e}"), "taslak sil"); sys.exit(0)
yeni = {"name": ic.get("name"), "versionCodes": [str(kod)], "status": "completed", "releaseNotes": [
    {"language": "tr-TR", "text": "Dört yeni ULTRA silah: su topu POSEIDON, döner namlulu KASIRGA, zıpkın topu ÇAPA ve elektromanyetik ŞİMŞEK. Yeni mağaza, kişiye özel hatırlatmalar, küçük ekranda düzelen düğme ve yazılar."},
    {"language": "en-US", "text": "Four new ULTRA weapons: POSEIDON water cannon, KASIRGA minigun, ÇAPA harpoon cannon and ŞİMŞEK railgun. New shop, personal reminders, and cleaner buttons and text on small screens."}]}
bak(s.put(f"{B}/{e}/tracks/alpha", json={"track": "alpha", "releases": [yeni]}), "alpha")
bak(s.post(f"{B}/{e}:commit"), "kayıt"); print("sürüm alpha ilerletildi", kod)
