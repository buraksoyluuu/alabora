"""Google Play vitrin simgesi: yalniz simge, var olan butun dillerde. Kaydedince Google incelemesine gider."""
import json, os, sys
from google.oauth2 import service_account
from google.auth.transport.requests import AuthorizedSession
D = os.path.dirname(os.path.abspath(__file__)); PKG = "com.kilimgames.alabora"
s = AuthorizedSession(service_account.Credentials.from_service_account_info(json.loads(os.environ["GOOGLE_PLAY_JSON"]), scopes=["https://www.googleapis.com/auth/androidpublisher"]))
B = f"https://androidpublisher.googleapis.com/androidpublisher/v3/applications/{PKG}/edits"; U = B.replace("com/androidpublisher", "com/upload/androidpublisher")
def bak(r, ne):
    print("görsel", ne, r.status_code, "" if r.ok else r.text[:500])
    if not r.ok: sys.exit(1)
    return r.json() if r.text else {}
e = bak(s.post(B, json={}), "taslak")["id"]
for x in bak(s.get(f"{B}/{e}/listings"), "diller")["listings"]:
    l = x["language"]
    bak(s.delete(f"{B}/{e}/listings/{l}/icon"), l + " eski silindi")
    bak(s.post(f"{U}/{e}/listings/{l}/icon", params={"uploadType": "media"}, data=open(D + "/gorsel/ikon.png", "rb").read(), headers={"Content-Type": "image/png"}), l + " yeni simge")
bak(s.post(f"{B}/{e}:commit"), "kayıt")
