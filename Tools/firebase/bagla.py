"""Firebase ayar dosyalarini projeye baglar: bagla.py <google-services.json> <GoogleService-Info.plist>
Paket kimlikleri ALABORA'nin degilse durur: baska uygulamanin olcumu karismasin."""
import json, plistlib, shutil, sys, os
j, p = sys.argv[1:3]; d = json.load(open(j)); c = [x for x in d["client"] if x["client_info"]["android_client_info"]["package_name"] == "com.kilimgames.alabora"]
assert c, "google-services.json ALABORA'nin degil"; q = plistlib.load(open(p, "rb")); assert q["BUNDLE_ID"] == "app.alabora.game", "plist ALABORA'nin degil"; assert q["PROJECT_ID"] == d["project_info"]["project_id"], "iki dosya ayri projeden"
kok = os.path.join(os.path.dirname(__file__), "..", ".."); hedef = os.path.join(kok, "Assets/Plugins/Android/FirebaseApp.androidlib"); shutil.copytree(os.path.join(os.path.dirname(__file__), "FirebaseApp.androidlib"), hedef, dirs_exist_ok=True); os.makedirs(hedef + "/res/values", exist_ok=True)
k = c[0]["api_key"][0]["current_key"]; pi = d["project_info"]; v = {"gcm_defaultSenderId": pi["project_number"], "google_storage_bucket": pi.get("storage_bucket", ""), "project_id": pi["project_id"], "google_api_key": k, "google_crash_reporting_api_key": k, "google_app_id": c[0]["client_info"]["mobilesdk_app_id"]}
open(hedef + "/res/values/google-services.xml", "w").write('<?xml version="1.0" encoding="utf-8"?>\n<resources>\n' + "".join(f'  <string name="{a}" translatable="false">{b}</string>\n' for a, b in v.items()) + "</resources>\n")
shutil.copy(j, os.path.join(kok, "Assets/google-services.json")); shutil.copy(p, os.path.join(kok, "Assets/GoogleService-Info.plist")); open(os.path.join(kok, "Assets/csc.rsp"), "w").write("-define:AL_ADMOB;AL_IAP;AL_NOTIF;AL_FIREBASE\n"); print("baglandi", pi["project_id"])
