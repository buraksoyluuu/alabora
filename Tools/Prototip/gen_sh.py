D='/home/claude/Alabora/Assets/Resources/Gercek/Golge/'
def sh(ad,props,tags,durum,govde):
    open(D+ad+'.shader','w').write('''Shader "Alabora/%s"
{
    Properties
    {
%s
    }
    SubShader
    {
        Tags { %s }
        Pass
        {
            %s
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.5
            #include "AlaboraOrtak.cginc"
%s
            ENDHLSL
        }
    }
}
'''%(ad,'\n'.join('        '+p for p in props),tags,durum,'\n'.join('            '+l if l else '' for l in govde.strip('\n').split('\n'))))
OP='"RenderType"="Opaque" "Queue"="Geometry"'
sh('Sabit',['_Renk ("Renk", 2D) = "gray" {}','_Puruz ("Puruz", 2D) = "gray" {}','_Isik ("Isik", 2D) = "gray" {}'],OP,'Cull Back ZWrite On','''
TEX(_Renk) TEX(_Puruz) TEX(_Isik)
Ara vert(Gir v) { return Dik(v); }
float4 frag(Ara i) : SV_Target
{
    float3 alb = Ac(T2(_Renk, i.uv).rgb), lm = HdrAc(T2(_Isik, i.uv).rgb);
    float r = T2(_Puruz, i.uv).r;
    float3 v = _WorldSpaceCameraPos - i.p; float d = length(v); v /= d;
    float3 n = normalize(i.n), dif, sp;
    float gol = smoothstep(0.02, 0.22, dot(lm, float3(0.33, 0.33, 0.33)));
    Isiklar(i.p, n, v, max(r, 0.18), 0, gol, dif, sp);
    float f = 0.045 + 0.6 * Fres(dot(n, v)) * (1 - r);
    float3 c = alb * (lm + dif) + (Ortam(reflect(-v, n), r) * (0.35 + 0.65 * gol) + sp) * f;
    return Cik(Sisle(c, d), 1);
}
''')
sh('Guverte',['_Renk ("Renk", 2D) = "gray" {}','_Puruz ("Puruz", 2D) = "gray" {}','_Isik ("Isik", 2D) = "gray" {}','_Desen ("Baklava desen", 2D) = "gray" {}','_Dalga ("Su dalgasi", 2D) = "gray" {}'],OP,'Cull Back ZWrite On','''
TEX(_Renk) TEX(_Puruz) TEX(_Isik) TEX(_Desen) TEX(_Dalga)
Ara vert(Gir v) { return Dik(v); }
float4 frag(Ara i) : SV_Target
{
    float4 des = T2(_Desen, i.p.xz * 1.6667);
    float3 alb = Ac(T2(_Renk, i.uv).rgb) * (0.72 + 0.56 * des.a), lm = HdrAc(T2(_Isik, i.uv).rgb);
    float r = T2(_Puruz, i.uv).r, su = saturate(1 - r * 3.2);
    float3 v = _WorldSpaceCameraPos - i.p; float d = length(v); v /= d;
    float2 dn = (des.xy * 2 - 1) * (1 - su) * saturate(1.15 - d * 0.06);
    float2 z = i.p.xz * 0.9;                                           // yagmurun birikintide kopardigi halkalar
    float2 h1 = T2(_Dalga, z + float2(_AlZaman.x * 0.07, _AlZaman.x * 0.05)).xy, h2 = T2(_Dalga, z.yx * 1.7 - float2(_AlZaman.x * 0.09, -_AlZaman.x * 0.06)).xy;
    float2 wn = (h1 + h2 - 1) * (0.03 + 0.05 * su) * saturate(1.2 - d * 0.03);
    float3 n = normalize(float3(dn.x * 0.26 + wn.x, 1, dn.y * 0.26 + wn.y)), dif, sp;
    if (i.n.y < 0.5) n = normalize(i.n);
    float pr = lerp(max(r, 0.2), 0.05, su), gol = smoothstep(0.015, 0.16, dot(lm, float3(0.33, 0.33, 0.33)));
    Isiklar(i.p, n, v, max(pr, 0.10), 0, gol, dif, sp);
    float3 R = reflect(-v, n); R.y = abs(R.y);
    // yansimayi sahnenin olcusune gore kaydir (kutu izdusumu)
    float3 ip = i.p - float3(0, 1.5, -4);
    float3 kb = (float3(8.2, 14, 30) * sign(R) - ip) / (R + 1e-4 * sign(R) + 1e-5); float kt = min(min(kb.x, kb.y), kb.z);
    float3 Rk = normalize(ip + R * kt);
    float f = lerp(0.05, 0.03, su) + (lerp(0.55, 0.97, su)) * Fres(dot(n, v)) ;
    float3 c = alb * (lm + dif) * (1 - su * 0.35) + Ortam(Rk, pr * 0.8) * f * lerp(0.75, 1.0, su) + sp * lerp(f, 0.06, 0.5);
    return Cik(Sisle(c, d), 1);
}
''')
sh('Canli',['_Renk ("Renk", 2D) = "gray" {}','_Normal ("Normal", 2D) = "bump" {}','_Puruz ("Puruz", 2D) = "white" {}','_Ayar ("puruz carpani, yansima, normal gucu, gorus carpani", Vector) = (0.5,0.05,1,1)','_Boya ("Boya", Color) = (1,1,1,1)'],OP,'Cull Back ZWrite On','''
TEX(_Renk) TEX(_Normal) TEX(_Puruz)
float4 _Ayar, _Boya;
Ara vert(Gir v) { Ara o = Dik(v); o.pos.xy *= _Ayar.w; return o; }
float4 frag(Ara i) : SV_Target
{
    float3 alb = Ac(T2(_Renk, i.uv).rgb) * _Boya.rgb, pz = T2(_Puruz, i.uv).rgb;
    float3 v = _WorldSpaceCameraPos - i.p; float d = length(v); v /= max(d, 1e-3);
    float3 n = HaritaNormal(normalize(i.n), i.p, i.uv, (T2(_Normal, i.uv).xyz * 2 - 1) * float3(_Ayar.z, _Ayar.z, 1)), dif, sp;
    float r = saturate(pz.r * _Ayar.x), ao = pz.g;
    Isiklar(i.p, n, v, max(r, 0.2), 1, 1, dif, sp);
    float3 gok = lerp(float3(0.055, 0.046, 0.038), float3(0.24, 0.285, 0.32), n.y * 0.5 + 0.5) + _AlSis.a * 0.5;
    float f = _Ayar.y + (1 - r) * 0.55 * Fres(dot(n, v));
    float3 c = alb * (gok * ao + dif * (0.4 + 0.6 * ao)) + (Ortam(reflect(-v, n), max(r, 0.25)) * ao + sp) * f;
    return Cik(Sisle(c, d), 1);
}
''')
sh('Gok',['_Gok ("Gok", 2D) = "gray" {}'],'"RenderType"="Background" "Queue"="Background"','Cull Off ZWrite Off','''
TEX(_Gok)
struct G2 { float4 pos : SV_POSITION; float3 d : TEXCOORD0; };
G2 vert(Gir v) { G2 o; o.pos = UnityObjectToClipPos(v.vertex); o.d = v.vertex.xyz; return o; }
float4 frag(G2 i) : SV_Target
{
    float3 c = HdrAc(T2L(_Gok, Pano(normalize(i.d)), 0).rgb);
    c = lerp(c, _AlSis.rgb, 0.55) + _AlSis.a * 1.2;
    return Cik(c, 1);
}
''')
sh('Deniz',['_Gok ("Gok", 2D) = "gray" {}','_Kopuk ("Kopuk", 2D) = "gray" {}','_Dalga ("Su dalgasi", 2D) = "gray" {}'],OP,'Cull Off ZWrite On','''
TEX(_Gok) TEX(_Kopuk) TEX(_Dalga)
struct S2 { float4 pos : SV_POSITION; float3 p : TEXCOORD0; float3 l : TEXCOORD1; float3 n : TEXCOORD2; float k : TEXCOORD3; };
static const float4 DAL[8] = { float4(0.76, 0.65, 46, 0.62), float4(0.98, 0.20, 31, 0.44), float4(0.35, 0.94, 21, 0.33), float4(0.87, -0.5, 14, 0.24),
                               float4(0.55, 0.83, 9.1, 0.16), float4(-0.3, 0.95, 6.3, 0.11), float4(0.99, 0.1, 4.2, 0.075), float4(0.45, -0.89, 2.9, 0.05) };
S2 vert(Gir v)
{
    S2 o; float3 q = v.vertex.xyz, a = q; float3 n = float3(0, 1, 0); float jk = 0, u = length(q.xz);
    [unroll] for (int i = 0; i < 8; i++)
    {
        float k = 6.2831853 / DAL[i].z, g = saturate(1.3 - u / (DAL[i].z * 22 + 40)), am = DAL[i].w * g;
        float f = k * dot(DAL[i].xy, q.xz) - sqrt(9.81 * k) * _AlZaman.x, s = sin(f), c = cos(f);
        a.y += am * s; a.xz += DAL[i].xy * am * 0.9 * c;
        n.xz -= DAL[i].xy * am * k * c; jk += am * k * s;
    }
    o.pos = UnityObjectToClipPos(float4(a, 1)); o.p = mul(unity_ObjectToWorld, float4(a, 1)).xyz; o.l = a; o.n = n; o.k = jk;
    return o;
}
float4 frag(S2 i) : SV_Target
{
    float3 v = _WorldSpaceCameraPos - i.p; float d = length(v); v /= d;
    float3 vl = normalize(mul(v, (float3x3)unity_ObjectToWorld));       // yatmis denizin kendi eksenine
    float t = _AlZaman.x, ya = saturate(1.1 - d / 130);
    float2 a = T2(_Dalga, i.l.xz * 0.11 + float2(t * 0.03, t * 0.021)).xy + T2(_Dalga, i.l.zx * 0.29 - float2(t * 0.05, t * 0.037)).xy - 1;
    float3 n = normalize(float3(i.n.x + a.x * 0.55 * ya, 1, i.n.z + a.y * 0.55 * ya));
    float3 R = reflect(-vl, n); R.y = abs(R.y);
    float f = 0.02 + 0.98 * Fres(dot(n, vl));
    float3 c = float3(0.008, 0.026, 0.032) + float3(0.01, 0.05, 0.05) * saturate(i.k * 0.8 + 0.15);
    c = lerp(c, HdrAc(T2L(_Gok, Pano(R), 3).rgb) * 0.95, saturate(f));
    float kp = T2(_Kopuk, i.l.xz * 0.16 + a * 0.05).r * 0.65 + T2(_Kopuk, i.l.zx * 0.047 - t * 0.004).r * 0.5;
    float w = smoothstep(0.72, 1.02, kp + saturate(i.k * 1.5 - 0.12) * 0.55);
    c = lerp(c, float3(0.34, 0.39, 0.42), w * 0.85 * saturate(1.2 - d / 260));
    float3 dif, sp; Isiklar(i.p, normalize(mul((float3x3)unity_ObjectToWorld, n)), v, 0.2, 0.3, 0.6, dif, sp);
    c += sp * 0.03 + dif * 0.02;
    c = lerp(Sisle(c, d), _AlSis.rgb * 1.12 + _AlSis.a, smoothstep(60, 620, d) * 0.8);
    return Cik(c, 1);
}
''')
sh('Isilti',['_Doku ("Doku", 2D) = "white" {}','_Ek ("0 karisim, 1 isik ekler", Float) = 0'],'"RenderType"="Transparent" "Queue"="Transparent"','Cull Off ZWrite Off Blend One OneMinusSrcAlpha','''
TEX(_Doku)
float _Ek;
struct R1 { float4 vertex : POSITION; float4 color : COLOR; float2 uv : TEXCOORD0; };
struct R2 { float4 pos : SV_POSITION; float4 c : COLOR; float2 uv : TEXCOORD0; };
R2 vert(R1 v) { R2 o; o.pos = UnityObjectToClipPos(v.vertex); o.c = v.color; o.uv = v.uv; return o; }
float4 frag(R2 i) : SV_Target
{
    float4 t = T2(_Doku, i.uv) * i.c;
    float3 c = t.rgb;
#if !defined(ONIZLEME) && !defined(UNITY_COLORSPACE_GAMMA)
    c = Ac(c);
#endif
    return float4(c * t.a, t.a * (1 - _Ek));
}
''')
