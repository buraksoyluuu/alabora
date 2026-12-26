// Gercekci gorunumun ortak isik kurallari. Dokularin tumu "dogrusal" alinir, renkler burada acilir;
// boylece proje renk uzayindan bagimsiz ayni goruntu cikar.
#ifndef ALABORA_ORTAK
#define ALABORA_ORTAK
#ifdef ONIZLEME
  #define TEX(n) Texture2D n; SamplerState sampler##n;
  #define T2(n,uv) n.Sample(sampler##n,uv)
  #define T2L(n,uv,l) n.SampleLevel(sampler##n,uv,l)
#else
  #include "UnityCG.cginc"
  #define TEX(n) sampler2D n;
  #define T2(n,uv) tex2D(n,uv)
  #define T2L(n,uv,l) tex2Dlod(n,float4(uv,0,l))
#endif

float4 _AlLamba[4];      // konum, yon isareti kullanilmaz
float4 _AlLambaYon[4];   // yon, kosinus dis aci
float4 _AlLambaRenk[4];  // guc / (4 pi^2)
float4 _AlFener;         // konum, siddet
float4 _AlFenerYon;
float4 _AlAlev;          // namlu alevi konumu, siddet
float4 _AlSis;           // renk, simsek katkisi
float4 _AlZaman;         // x: sn
float4 _AlTon;           // bolumun havasi (isik carpani)
float4 _AlGok;           // canlilarin gokten aldigi isik carpani, w: sis yogunlugu
float4 _AlYer;           // yerden yansiyan isik carpani
float4 _AlDeniz;         // denizin derin rengi, w: dalga yuksekligi carpani
float4 _AlDenizTepe;     // dalga tepesinin rengi, w: kopuk miktari
float4 _AlKopukRenk;
float4 _AlTermal;        // x: termal goruntu payi, y: dron kamerasi (soluk, sert) payi, z: karanlikta kamera kazanci
TEX(_AlOrtam)

float3 Ac(float3 c) { return c * c * (c * 0.305306011 + 0.682171111) + c * 0.012522878; }
float3 HdrAc(float3 c) { return c * c * 6.0; }

float3 Ton(float3 c)
{
    c = max(c, 0) * 1.12 * _AlTon.rgb;
    c = saturate((c * (2.51 * c + 0.03)) / (c * (2.43 * c + 0.59) + 0.14));
    c = pow(c, 1.0 / 2.2);
    float l = dot(c, float3(0.333, 0.333, 0.333));
    c = l + (c - l) * 0.94;
    return c * lerp(float3(0.96, 1.01, 1.06), float3(1.04, 1.0, 0.96), l);
}

// Termal kamera: cansiz her sey soguk mavi-gri, canli beden isi kadar yanar
float3 Termal(float3 c, float isi)
{
    float l = dot(c, float3(0.30, 0.59, 0.11)); l = saturate((l - 0.04) * 1.2);
    float3 s = lerp(float3(0.055, 0.075, 0.095), float3(0.50, 0.58, 0.62), l) * (isi < 0 ? 0.42 : 1);   // deniz guverteden soguk
    float t = saturate(max(isi, 0) * (0.62 + 0.55 * l)); float3 h = lerp(float3(0.42, 0.04, 0.16), float3(0.98, 0.34, 0.05), saturate(t * 2.6)); h = lerp(h, float3(1.0, 0.80, 0.30), saturate(t * 2.6 - 1.0)); h = lerp(h, float3(1.0, 0.99, 0.90), saturate(t * 2.8 - 1.9));
    return lerp(s, h, saturate(isi * 6.0));
}

float4 CikIsi(float3 c, float a, float isi)
{
    c = Ton(c * (1 + _AlTermal.y * _AlTermal.z)); float dl = dot(c, float3(0.30, 0.59, 0.11)); float3 dk = lerp(float3(dl, dl, dl), c, 0.42); dk = saturate((dk - 0.05) * 1.34) * float3(0.93, 1.02, 1.0);
    c = lerp(c, dk, _AlTermal.y); c = lerp(c, Termal(c, isi), _AlTermal.x);
#if !defined(ONIZLEME) && !defined(UNITY_COLORSPACE_GAMMA)
    c = Ac(c);
#endif
    return float4(c, a);
}

float4 Cik(float3 c, float a) { return CikIsi(c, a, 0); }

float3 Sisle(float3 c, float d)
{
    float k = saturate(pow(saturate((d - 5.0) / 170.0), 0.8) * _AlGok.w);
    return lerp(c, _AlSis.rgb + _AlSis.a, k);
}

float2 Pano(float3 d)     // Unity yonu -> Blender esdikdortgen goruntusu (kamera -Y'ye bakar = Unity +Z)
{
    return float2(atan2(d.x, d.z) * 0.15915494 + 0.5, asin(clamp(d.y, -0.9999, 0.9999)) * 0.31830989 + 0.5);
}
float3 Ortam(float3 d, float puruz) { return HdrAc(T2L(_AlOrtam, Pano(d), puruz * 8.0).rgb); }

float Fres(float nv) { float f = 1.0 - saturate(nv); f *= f; return f * f * (1.0 - saturate(nv)); }

float Parla(float3 n, float3 v, float3 l, float r)
{
    float3 h = normalize(l + v);
    float a = max(r * r, 0.012), a2 = a * a, nh = saturate(dot(n, h)), lh = saturate(dot(l, h));
    float d = nh * nh * (a2 - 1.0) + 1.0;
    return min(a2 / (max(0.12, lh * lh) * (r + 0.5) * 4.0 * d * d), 60.0) * saturate(dot(n, l));
}

// Lambalar + fener + namlu alevi. dif: yayinik, sp: parlak. lambaDif = 0 ise lambalarin yayinik payi zaten dokuda islidir.
void Isiklar(float3 p, float3 n, float3 v, float r, float lambaDif, float golge, out float3 dif, out float3 sp)
{
    dif = 0; sp = 0;
    [unroll] for (int i = 0; i < 4; i++)
    {
        float3 L = _AlLamba[i].xyz - p; float d2 = dot(L, L); L *= rsqrt(d2);
        float k = smoothstep(_AlLambaYon[i].w, _AlLambaYon[i].w + 0.22, dot(-L, _AlLambaYon[i].xyz)) / d2;
        float3 c = _AlLambaRenk[i].rgb * k;
        dif += c * saturate(dot(n, L)) * lambaDif;
        sp += c * Parla(n, v, L, r) * golge;
    }
    float3 F = _AlFener.xyz - p; float f2 = dot(F, F); F *= rsqrt(f2);
    float fk = _AlFener.w * smoothstep(0.93, 1.0, dot(-F, _AlFenerYon.xyz)) * smoothstep(1.0, 20.0, f2) / max(f2, 1.0);   // yakin duvarda parlak daire olmasin
    dif += float3(0.9, 0.95, 1.0) * fk * saturate(dot(n, F)); sp += float3(0.9, 0.95, 1.0) * fk * Parla(n, v, F, r);
    float3 A = _AlAlev.xyz - p; float a2 = dot(A, A) + 0.05; A *= rsqrt(a2);
    float ak = _AlAlev.w / a2;
    dif += float3(1.0, 0.6, 0.24) * ak * saturate(dot(n, A) * 0.8 + 0.2); sp += float3(1.0, 0.6, 0.24) * ak * Parla(n, v, A, r);
}

// Zayif telefon: ayni isiklar, parlama hesabi olmadan. lambaDif = 0 ise lamba dongusu tamamen duser.
float3 IsiklarHafif(float3 p, float3 n, float lambaDif)
{
    float3 dif = 0;
    if (lambaDif > 0) [unroll] for (int i = 0; i < 4; i++)
    {
        float3 L = _AlLamba[i].xyz - p; float d2 = dot(L, L); L *= rsqrt(d2);
        dif += _AlLambaRenk[i].rgb * (smoothstep(_AlLambaYon[i].w, _AlLambaYon[i].w + 0.22, dot(-L, _AlLambaYon[i].xyz)) / d2 * saturate(dot(n, L)) * lambaDif);
    }
    float3 F = _AlFener.xyz - p; float f2 = dot(F, F); F *= rsqrt(f2);
    dif += float3(0.9, 0.95, 1.0) * (_AlFener.w * smoothstep(0.93, 1.0, dot(-F, _AlFenerYon.xyz)) * smoothstep(1.0, 20.0, f2) / max(f2, 1.0) * saturate(dot(n, F)));
    float3 A = _AlAlev.xyz - p; float a2 = dot(A, A) + 0.05;
    return dif + float3(1.0, 0.6, 0.24) * (_AlAlev.w / a2 * saturate(dot(n, A) * rsqrt(a2) * 0.8 + 0.2));
}

// Teget verisi olmadan normal haritasi
float3 HaritaNormal(float3 n, float3 p, float2 uv, float3 t)
{
    float3 dp1 = ddx(p), dp2 = ddy(p); float2 du1 = ddx(uv), du2 = ddy(uv);
    float3 a = cross(dp2, n), b = cross(n, dp1);
    float3 T = a * du1.x + b * du2.x, B = a * du1.y + b * du2.y;
    float m = rsqrt(max(max(dot(T, T), dot(B, B)), 1e-20));
    return normalize(T * m * t.x + B * m * t.y + n * t.z);
}

struct Gir { float4 vertex : POSITION; float3 normal : NORMAL; float2 uv : TEXCOORD0; };
struct Ara { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; float3 p : TEXCOORD1; float3 n : TEXCOORD2; };
Ara Dik(Gir v)
{
    Ara o;
    o.pos = UnityObjectToClipPos(v.vertex);
    o.p = mul(unity_ObjectToWorld, v.vertex).xyz;
    o.n = mul((float3x3)unity_ObjectToWorld, v.normal);
    o.uv = v.uv;
    return o;
}
#endif
