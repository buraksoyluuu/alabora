import cv2,numpy as np
from PIL import Image,ImageDraw,ImageFont,ImageFilter,ImageEnhance
A='/home/claude/Alabora/Assets/Resources/'; S='/tmp/km/TestSonuclari/'
def F(n): return ImageFont.truetype(A+'Yazi/BigShoulders.ttf',n)
kir=Image.open(A+'Arayuz/kahraman.png').convert('RGBA'); logo=Image.open(A+'Arayuz/logo.png').convert('RGBA'); serit=Image.open(A+'Arayuz/serit.png').convert('RGB')
def celik(w,h,seed=1):
    r=np.random.default_rng(seed); n=cv2.GaussianBlur(r.random((h,w)).astype(np.float32),(0,0),sigmaX=26,sigmaY=.8); n=(n-n.mean())/n.std(); m=cv2.GaussianBlur(r.random((h,w)).astype(np.float32),(0,0),30); m=(m-m.mean())/m.std()
    b=np.array([30,35,39],np.float32)[None,None]*(1+.07*n+.10*m)[...,None]*np.linspace(1.35,.8,h,dtype=np.float32)[:,None,None]; return Image.fromarray(np.clip(b,0,255).astype(np.uint8))
L=[('oyun_b7_egim2','GEMİYİ YATIR, DÜŞMANI DENİZE DÖK'),('../../kc/TestSonuclari/duyuru_12_0_tehlike','KUTUP GECESİNDE BUZ GİBİ SAVAŞ'),('amiral_1','18 BÖLÜM, HER MEKÂNDA BİR KOMUTAN'),('cep_tam','SİLAHINI PARÇA PARÇA KUR'),('dron_b_termal','DRONU KALDIR, YUKARIDAN VUR'),('ozel_batan_3_icinde','GEMİ BATARKEN HAYATTA KAL'),('heli_3_indi','HELİKOPTER GELENE KADAR DAYAN')]
for i,(n,t) in enumerate(L,1):
    im=celik(1920,1080,i); g=Image.open(S+n+'.png').convert('RGB'); h=int(1920*g.height/g.width); g=g.resize((1920,h),Image.LANCZOS); y=1080-h; im.paste(g,(0,y)); d=ImageDraw.Draw(im)
    s=serit.resize((512,256)); st=Image.new('RGB',(1920,20)); [st.paste(s.crop((0,100,512,120)),(x,0)) for x in range(0,1920,512)]; im.paste(st,(0,y-20))
    k=128
    while d.textlength(t,font=F(k))>1760: k-=2
    f=F(k); b=d.textbbox((0,0),t,font=f); x=(1920-(b[2]-b[0]))//2-b[0]; yy=(y-20-(b[3]-b[1]))//2-b[1]; d.text((x+3,yy+5),t,font=f,fill=(5,6,7)); d.text((x,yy),t,font=f,fill=(236,230,216)); im.save(f'ekran_{i}.jpg',quality=92)
# tanitim gorseli
W,H=1024,500; z=Image.open(S+'kz_18_foto.png').convert('RGB'); z=z.rotate(-7,Image.BICUBIC); k=1.42*W/z.width; z=z.resize((int(z.width*k),int(z.height*k)),Image.LANCZOS); x0=(z.width-W)//2-20; y0=(z.height-H)//2+10; z=z.crop((x0,y0,x0+W,y0+H)); z=ImageEnhance.Brightness(z).enhance(.80)
a=np.array(z).astype(np.float32); xx=np.linspace(0,1,W)[None,:,None]; a*=1-.45*np.clip((xx-.35)*1.6,0,1); z=Image.fromarray(a.astype(np.uint8)).convert('RGBA')
s=kir.resize((int(kir.width*560/kir.height),560),Image.LANCZOS); z.alpha_composite(s,(-6,H-535))
l=logo.resize((610,int(logo.height*610/logo.width)),Image.LANCZOS); g=Image.new('RGBA',z.size); g.paste((0,0,0,200),(392,112),l.split()[3]); z.alpha_composite(g.filter(ImageFilter.GaussianBlur(10))); z.alpha_composite(l,(386,104))
d=ImageDraw.Draw(z); f=F(46); t='GEMİYİ YATIR, DENİZE DÖK'; w=d.textlength(t,font=f); x=386+(610-w)/2; d.text((x+2,360+3),t,font=f,fill=(0,0,0)); d.text((x,360),t,font=f,fill=(236,230,216)); z.convert('RGB').save('tanitim.jpg',quality=94)
