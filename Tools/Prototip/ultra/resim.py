import sys; sys.path.insert(0,'Tools/Prototip/ultra')
from bak import *
G='/home/claude/Alabora/Assets/Resources/Gercek/'; O='Tools/Prototip/ultra/out/'
ADL=["tabanca","pompali","tufek","hafif","golge","cekic","ari","mizrak","lodos","firtina","kraken","akrep","poseidon","kasirga","capa","simsek"]; BOY=[1.35,1.2,1.25,1.3,1.5,1.5,1.5,1.6,1.6,1.6,1.6,1.5,1.9,1.9,1.9,1.9]
i=int(sys.argv[1]); a=ADL[i]; par=[a]+(['sarjor'] if i==2 else [])+PAR.get(a,[a])[1:]
v=np.vstack([oku_yol(G+p+'.bytes')[0] for p in par]); z0,z1=v[:,2].min(),v[:,2].max(); y0,y1=v[:,1].min(),v[:,1].max(); c=((z0+z1)/2,(y0+y1)/2); L=max(z1-z0,(y1-y0)*1.9); d=L*2.35
cek(a,par,G,G,O+f'silah_{i}.png',768,384,(-d*.90,c[0]+d*.42,c[1]+d*.24),(0,c[0],c[1]),27,40,BOY[i]*(1.25 if i<12 else 1))
