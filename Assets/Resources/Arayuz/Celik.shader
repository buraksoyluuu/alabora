// Butun butonlar, kartlar, gostergeler: islak, yipranmis celik. Isik ve sivi, geminin ya da telefonun yatisiyla (_Su) kayar.
Shader "Alabora/Celik"
{
    Properties
    {
        [PerRendererData] _MainTex ("Foto", 2D) = "white" {}
        _Celik ("Celik: normal, asinma, puruz", 2D) = "gray" {}
        _Damla ("Damla: normal, maske, kir", 2D) = "gray" {}
        _StencilComp ("Stencil Comparison", Float) = 8
        _Stencil ("Stencil ID", Float) = 0
        _StencilOp ("Stencil Operation", Float) = 0
        _StencilWriteMask ("Stencil Write Mask", Float) = 255
        _StencilReadMask ("Stencil Read Mask", Float) = 255
        _ColorMask ("Color Mask", Float) = 15
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent" "PreviewType"="Plane" }
        Stencil { Ref [_Stencil] Comp [_StencilComp] Pass [_StencilOp] ReadMask [_StencilReadMask] WriteMask [_StencilWriteMask] }
        Cull Off ZWrite Off ZTest [unity_GUIZTestMode] Blend One OneMinusSrcAlpha ColorMask [_ColorMask]
        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.5
            #ifdef ONIZLEME
              #define TEX(n) Texture2D n; SamplerState sampler##n;
              #define T2(n,uv) n.Sample(sampler##n,uv)
            #else
              #include "UnityCG.cginc"
              #define TEX(n) sampler2D n;
              #define T2(n,uv) tex2D(n,uv)
            #endif
            TEX(_MainTex) TEX(_Celik) TEX(_Damla)
            float4 _Su;   // x: yatis (tan), y: calkanti, z: sn
            struct G { float4 vertex : POSITION; float4 color : COLOR; float4 t0 : TEXCOORD0; float4 t1 : TEXCOORD1; float4 t2 : TEXCOORD2; float4 t3 : TEXCOORD3; };
            struct A { float4 pos : SV_POSITION; float4 c : COLOR; float4 k : TEXCOORD0; float4 a : TEXCOORD1; float4 b : TEXCOORD2; float4 d : TEXCOORD3; };
            // k: yer, boy (pt)   a: kesik kose, foto orani, duzey, islaklik   b: basili, calkanti, faz, tur (0 levha, 1 gosterge, 2 cubuk, 3 foto kart, 4 koyu cam)   d: asinma, doluluk, isik yarigi, karartma
            A vert(G v) { A o; o.pos = UnityObjectToClipPos(v.vertex); o.c = v.color; o.k = v.t0; o.a = v.t1; o.b = v.t2; o.d = v.t3; return o; }

            float Kapla(float d, float fw) { return saturate(0.5 - d / fw); }
            float Levha(float2 p, float2 y, float c)   // iki kosesi kesik dikdortgen
            {
                float2 q = abs(p) - y; float k = max(q.x, q.y), s = (p.x + p.y) * (abs(p.x - p.y) < abs(y.x - y.y) ? 1 : 1);
                return max(k, (abs(p.x + p.y) - (y.x + y.y) + c) * 0.70710678);
            }
            // karanlik atolye: ustte soguk serit lamba, solda turuncu yansima
            float3 Cevre(float2 n, float r, float yat)
            {
                float a = n.y * 0.95 - n.x * 0.55, w = 0.10 + r * 0.34;
                float s = (a - 0.34 - yat * 0.7) / w, u = (n.x + 0.62 - yat * 0.5) / (w * 1.1), g = (a + 0.42) / (w * 1.6);
                return float3(0.62, 0.78, 0.92) * exp(-s * s) * (0.30 / (0.16 + r)) + float3(1.0, 0.42, 0.13) * exp(-u * u) * 0.34 + float3(0.35, 0.45, 0.55) * exp(-g * g) * 0.16 + lerp(0.055, 0.17, saturate(n.y * 0.5 + 0.5)) * float3(0.85, 0.96, 1.08);
            }

            float4 frag(A i) : SV_Target
            {
                float3 ana = i.c.rgb;
            #if !defined(ONIZLEME) && !defined(UNITY_COLORSPACE_GAMMA)
                ana = LinearToGammaSpace(ana);
            #endif
                float3 kap = ana; float2 p = i.k.xy, boy = i.k.zw, y = boy * 0.5; float fw = max(fwidth(i.k.x), 1e-3), tur = i.b.w, bas = i.b.x, faz = i.b.z, t = _Su.z, yat = _Su.x;
                bool yuvarlak = tur > 0.5 && tur < 1.5; p.y += bas * 1.5;
                float d = yuvarlak ? length(p) - y.x : Levha(p, y, i.a.x);
                float2 gr = float2(ddx(d), ddy(d)); gr /= max(length(gr), 1e-4); gr *= float2(sign(ddx(i.k.x) + 1e-9), sign(ddy(i.k.y) + 1e-9));   // disari bakan yon
                float2 gol = p + float2(-1.5, 4); float dg = yuvarlak ? length(gol) - y.x : Levha(gol, y, i.a.x);
                float4 z = float4(0, 0, 0, saturate(0.5 - dg / 11.0)); z.a *= z.a * 0.85;

                float2 uv = i.k.xy / 230.0 + faz * float2(0.37, 0.73); float4 ce = T2(_Celik, uv), da = T2(_Damla, uv * 1.35 + 0.21);
                float2 n0 = (ce.xy * 2 - 1) * 0.75; float asi = ce.z, r = ce.w;
                if (yuvarlak || (tur > 1.5 && tur < 2.5)) ana = float3(0.17, 0.195, 0.215); float ka = tur > 3.5 ? 0 : (tur > 1.5 && tur < 2.5 ? 2.0 : (yuvarlak ? 3.0 : 2.4)), pah = smoothstep(-ka, -ka * 0.15, d);
                float2 nb = gr * pah * 1.05;
                float3 h; float ah = 1;

                // boya: kenardan ve ciziklerden dokulur, altindan pas ve celik cikar
                float q = asi + saturate(1 + d / 16) * 0.20 + (T2(_Celik, uv * 2.7).z - 0.5) * 0.16, T = 1.02 - i.d.x * 0.52;
                float boya = 1 - smoothstep(T - 0.012, T + 0.012, q), pas = smoothstep(T - 0.03, T + 0.02, q) * (1 - smoothstep(T + 0.02, T + 0.13, q));
                float2 nk = float2(ddx(boya), ddy(boya)) * 0.9 * float2(1, sign(ddy(i.k.y) + 1e-9));
                float su = da.z * i.a.w; float2 n = lerp(n0 * lerp(1, 0.55, boya) + nb - clamp(nk, -0.5, 0.5), (da.xy * 2 - 1) * 1.25 + nb * 0.5, su);
                float rr = lerp(lerp(r, 0.50 + r * 0.3, boya), 0.04, su);
                float3 ce_ = Cevre(n, rr, yat); float isik = saturate(0.42 + n.y * 0.55 - n.x * 0.30) * (0.80 + 0.35 * saturate(i.k.y / boy.y + 0.5));
                float3 metal = ce_ * float3(0.80, 0.86, 0.92) * 0.62 + 0.012, renk = ana * (0.28 + 0.92 * isik) * (0.80 + 0.35 * da.w) + ce_ * 0.13;
                h = lerp(metal, renk, boya); h = lerp(h, float3(0.20, 0.085, 0.035) * (0.5 + isik), pas * 0.85); 
                float2 dn = da.xy * 2 - 1;                // damla: altinda isik toplanir, ustunde lamba parlar
                h *= 1 + su * (dot(dn, float2(0.75, -1.1)) * 1.1 - 0.22); h += su * float3(0.80, 0.92, 1.0) * smoothstep(0.80, 0.97, dot(normalize(float3(dn * 1.4, 0.55)), normalize(float3(-0.42 + yat, 0.62, 0.55)))) * 0.85;
                float bant = (p.x * 0.55 + p.y * 1.3) / 95.0 - 0.25 - yat * 1.6; h += (boya * 0.5 + 0.5) * float3(0.55, 0.72, 0.88) * exp(-bant * bant * 2.4) * (1.15 - rr) * 0.12;   // genis lamba yansimasi, yatisla kayar

                if (tur > 2.5 && tur < 3.5)              // foto kart: celik cercevenin icinde karanlik fotograf
                {
                    float ic = Levha(p, y - 5, max(0, i.a.x - 3)); float2 f = p / boy; float o = boy.x / boy.y, fo = i.a.y; f *= o > fo ? float2(1, fo / o) : float2(o / fo, 1);
                    float3 ft = T2(_MainTex, f + 0.5).rgb;
                #if !defined(ONIZLEME) && !defined(UNITY_COLORSPACE_GAMMA)
                    ft = LinearToGammaSpace(ft);
                #endif
                    ft *= lerp(0.16, 1, smoothstep(-0.46, -0.02, p.y / boy.y + i.d.w)); ft *= 0.55 + 0.45 * smoothstep(0, -26, ic); ft = lerp(ft, dot(ft, float3(0.3, 0.6, 0.1)) * 0.5, saturate(i.d.y < 0.5 ? 0.85 : 0)); ft *= i.d.y < 0.5 ? 0.85 : 1;
                    ft *= lerp(0.35, 1, smoothstep(0, -5, ic - (gr.y > 0.5 ? 0 : -2)));   // cercevenin golgesi
                    h = lerp(h, ft, Kapla(ic, fw)); h *= lerp(1, 0.25, Kapla(abs(ic) - 0.6, fw));
                }
                else if (tur > 3.5)                      // koyu cam zemin
                {
                    h = float3(0.022, 0.030, 0.036) + 0.05 * saturate(p.y / boy.y + 0.3) * float3(0.7, 0.9, 1.0) + ce_ * 0.02; h = lerp(h, float3(0.34, 0.39, 0.43), Kapla(abs(d + 0.7) - 0.5, fw) * 0.7); ah = i.c.a;
                }
                else if (tur > 1.5)                      // cubuk: celik yuvada yanan dilimler
                {
                    float ic = Levha(p, y - 3, max(0, i.a.x - 2)), x = p.x + y.x - 3, L = (boy.x - 6), dolu = step(x, L * i.d.y), di = abs(frac(x / 9.0) - 0.5) * 9.0 - 0.9;
                    float3 cb = lerp(float3(0.018, 0.024, 0.028), kap * (0.62 + 0.55 * saturate(p.y / boy.y + 0.5)), dolu * saturate(di / fw + 0.5)); cb += kap * 0.10 * dolu; h = lerp(h, cb, Kapla(ic, fw));
                }
                else if (yuvarlak)                       // gosterge: celik bilezik, koyu cam, yatan sivi
                {
                    float R = y.x, kb = clamp(R * 0.13, 4.5, 8), l = length(p), ic = l - (R - kb), an = atan2(p.y, p.x) / 6.2831853;
                    float ge = _Su.y * 0.6 + i.b.y, yz = -R + 2 * R * i.a.z + yat * 0.85 * p.x + (0.5 + 3.0 * ge) * (sin(p.x * 0.085 + t * 1.7 + faz) + 0.4 * sin(p.x * 0.19 - t * 2.6)); if (i.a.z > 0.995) yz = 1e4; if (i.a.z < 0.005) yz = -1e4;
                    float s = p.y - yz, sv = Kapla(s, fw); float3 cam = lerp(float3(0.020, 0.028, 0.033), float3(0.065, 0.085, 0.098), saturate(p.y / R * 0.5 + 0.5));
                    float3 si = kap * (0.52 + 0.55 * exp(max(min(s, 0), -400) / (R * 0.60)) + 0.42 * saturate(1 - length(p + float2(0, R * 0.45)) / (R * 1.1))); si += kap * 0.60 * exp(-min(abs(s), 40) / 1.4); h = lerp(h, lerp(cam, si, sv), Kapla(ic, fw)); float camA = lerp(0.70, 0.93, sv);
                    float ci = abs(frac(an * (R > 40 ? 60 : 36)) - 0.5), uz = R > 40 ? 5 : 3.5, ct = saturate((ci - 0.36) * 40) * Kapla(abs(ic + uz * 0.5 + 1.5) - uz * 0.5, fw); h = lerp(h, float3(0.75, 0.80, 0.82), ct * 0.55);
                    float yan = length(p - float2(-R * 0.10, -R * 0.32) + float2(yat * R * 0.5, 0)) - R * 1.02, par = Kapla(ic + 2, fw) * smoothstep(-R * 0.02, R * 0.14, yan) * saturate(p.y / R); h += par * 0.13;   // camdaki yansima
                    h *= lerp(1, lerp(0.45, 1, smoothstep(0, -7, ic)), Kapla(ic, fw)); ah = lerp(1, camA, Kapla(ic, fw)); h += kap * bas * 0.35 * Kapla(ic, fw);
                }
                if (i.d.z > 0.001 && !yuvarlak)          // yanan yarik: ana islem
                {
                    float2 e = p - float2(-y.x + 9, 0); float s = max(abs(e.x) - 1.4, abs(e.y) - (y.y - 11)); float nf = 0.86 + 0.14 * sin(t * 2.1 + faz);
                    h *= lerp(1, 0.15, Kapla(s - 1.6, fw)); h += i.d.z * nf * (float3(1.0, 0.52, 0.16) * Kapla(s, fw) * 1.25 + float3(1.0, 0.34, 0.06) * exp(-max(s, 0) / 7.0) * 0.42 * (1 + bas));
                }
                h *= 1 - 0.25 * bas * (yuvarlak ? 0 : 1);
                h *= lerp(1, 0.10, Kapla(abs(d) - 0.5, fw) * (tur > 3.5 ? 0 : 1));
                float a = Kapla(d, fw); z.rgb = lerp(z.rgb, h, a); z.a = lerp(z.a, ah, a) * (tur > 3.5 ? 1 : i.c.a);
                z.rgb = saturate(z.rgb);
            #if !defined(ONIZLEME) && !defined(UNITY_COLORSPACE_GAMMA)
                z.rgb = GammaToLinearSpace(z.rgb);
            #endif
                return float4(z.rgb * z.a, z.a);
            }
            ENDHLSL
        }
    }
}
