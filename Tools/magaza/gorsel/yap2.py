import sys; sys.path.insert(0,'.')
import cv2,numpy as np,os
from PIL import Image,ImageDraw,ImageFont
A='/home/claude/Alabora/Assets/Resources/'; S='/tmp/m/TestSonuclari/m3_'
def F(n): return ImageFont.truetype(A+'Yazi/BigShoulders.ttf',n)
serit=Image.open(A+'Arayuz/serit.png').convert('RGB')
def celik(w,h,seed):
    q=2; W,H=w//q,h//q; r=np.random.default_rng(seed); n=cv2.GaussianBlur(r.random((H,W)).astype(np.float32),(0,0),sigmaX=20,sigmaY=.8); n=(n-n.mean())/n.std(); m=cv2.GaussianBlur(r.random((H,W)).astype(np.float32),(0,0),24); m=(m-m.mean())/m.std()
    b=np.array([30,35,39],np.float32)[None,None]*(1+.07*n+.10*m)[...,None]*np.linspace(1.35,.8,H,dtype=np.float32)[:,None,None]; return Image.fromarray(np.clip(b,0,255).astype(np.uint8)).resize((w,h),Image.BICUBIC)
K=['oyun_b7_egim2','duyuru_12_0_tehlike','amiral_1','cep_tam','dron_b_termal','ozel_batan_3_icinde','heli_3_indi']
T={'tr':['GEMİYİ YATIR, DÜŞMANI DENİZE DÖK','KUTUP GECESİNDE BUZ GİBİ SAVAŞ','18 BÖLÜM, HER MEKÂNDA BİR KOMUTAN','SİLAHINI PARÇA PARÇA KUR','DRONU KALDIR, YUKARIDAN VUR','GEMİ BATARKEN HAYATTA KAL','HELİKOPTER GELENE KADAR DAYAN'],
'en-US':['TILT THE SHIP, SINK THE ENEMY','FIGHT THROUGH THE POLAR NIGHT','18 CHAPTERS, A COMMANDER IN EVERY PLACE','BUILD YOUR WEAPON PART BY PART','SEND UP THE DRONE, STRIKE FROM ABOVE','SURVIVE WHILE THE SHIP GOES DOWN','HOLD OUT UNTIL THE HELICOPTER LANDS']}
def yap(dil,W,H,gh,out):
    os.makedirs(out,exist_ok=True)
    for i,(n,t) in enumerate(zip(K,T[dil]),1):
        g=Image.open(S+('en_' if dil!='tr' else '')+n+'.png').convert('RGB'); im=celik(W,H,i); w=round(gh*g.width/g.height)
        if w>=W: w=W; h=round(W*g.height/g.width); g=g.resize((w,h),Image.LANCZOS)
        else: h=gh; g=g.resize((w,h),Image.LANCZOS)
        y=H-h; x=(W-w)//2; ust=y-round(H*.0185); d=ImageDraw.Draw(im)
        sh=round(H*.0185); s=serit.resize((round(sh*25.6),round(sh*12.8))); c=s.crop((0,round(sh*5),s.width,round(sh*6)))
        for q in range(0,W,c.width): im.paste(c,(q,ust))
        im.paste(g,(x,y))
        if w<W: d.rectangle((x-6,y,x-1,H),fill=(12,14,16)); d.rectangle((x+w,y,x+w+5,H),fill=(12,14,16))
        k=round(ust*.80)
        while d.textlength(t,font=F(k))>W*.92: k-=2
        f=F(k); b=d.textbbox((0,0),t,font=f); tx=(W-(b[2]-b[0]))//2-b[0]; ty=(ust-(b[3]-b[1]))//2-b[1]; d.text((tx+4,ty+6),t,font=f,fill=(5,6,7)); d.text((tx,ty),t,font=f,fill=(236,230,216)); im.save(f'{out}/{i}.jpg',quality=92)
for dil in T: yap(dil,2796,1290,1060,f'ios/{dil}'); yap(dil,1920,1080,888,f'play/{dil}')
def sheet(p,o):
    q=Image.new('RGB',(1500,1500)); 
    for i in range(7): m=Image.open(f'{p}/{i+1}.jpg'); m.thumbnail((740,360)); q.paste(m,(i%2*750,i//2*370))
    q.save(o)
sheet('ios/en-US','k1.jpg'); sheet('play/en-US','k2.jpg')
