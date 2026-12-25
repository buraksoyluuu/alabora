"""Google Play İngilizce mağaza sayfası: metin, ikon, tanıtım görseli, ekran görüntüleri. Değişikliği taslak bırakır, incelemeye GÖNDERMEZ."""
import glob, json, os, sys
from google.oauth2 import service_account
from google.auth.transport.requests import AuthorizedSession
D = os.path.dirname(os.path.abspath(__file__)); PKG = "com.kilimgames.alabora"; L = "en-US"
s = AuthorizedSession(service_account.Credentials.from_service_account_info(json.loads(os.environ["GOOGLE_PLAY_JSON"]), scopes=["https://www.googleapis.com/auth/androidpublisher"]))
B = f"https://androidpublisher.googleapis.com/androidpublisher/v3/applications/{PKG}/edits"; U = B.replace("com/androidpublisher", "com/upload/androidpublisher")
def bak(r, ne):
    print(ne, r.status_code, "" if r.ok else r.text[:500])
    if not r.ok: sys.exit(1)
    return r.json() if r.text else {}
e = bak(s.post(B, json={}), "taslak")["id"]
t = json.load(open(D + "/metin/en-US.json", encoding="utf8"))
kisa = "Offline ship shooter: hold TILT and send the enemy into the sea."
assert len(kisa) <= 80
bak(s.put(f"{B}/{e}/listings/{L}", json={"language": L, "title": "ALABORA: Ship Shooter", "shortDescription": kisa, "fullDescription": t["description"]}), "metin")
for tur, ds in (("icon", [D + "/gorsel/ikon.png"]), ("featureGraphic", [D + "/gorsel/play/en-US/tanitim.jpg"]), ("phoneScreenshots", sorted(glob.glob(D + "/gorsel/play/en-US/[0-9].jpg")))):
    bak(s.delete(f"{B}/{e}/listings/{L}/{tur}"), "sil " + tur)
    for f in ds:
        bak(s.post(f"{U}/{e}/listings/{L}/{tur}", params={"uploadType": "media"}, data=open(f, "rb").read(), headers={"Content-Type": "image/png" if f.endswith("png") else "image/jpeg"}), tur + " " + os.path.basename(f))
r = s.post(f"{B}/{e}:commit", params={"changesNotSentForReview": "true"})
if not r.ok and "changesNotSentForReview" in r.text:
    print(r.text[:300]); r = s.post(f"{B}/{e}:commit")
bak(r, "kayıt")
