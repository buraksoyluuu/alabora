Shader "Alabora/Guverte"
{
    Properties
    {
        _Renk ("Renk", 2D) = "gray" {}
        _Puruz ("Puruz", 2D) = "gray" {}
        _Isik ("Isik", 2D) = "gray" {}
        _Desen ("Baklava desen", 2D) = "gray" {}
        _Dalga ("Su dalgasi", 2D) = "gray" {}
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "Queue"="Geometry" }
        Pass
        {
            Cull Back ZWrite On
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.5
            #pragma multi_compile_fragment _ AL_HAFIF
            #include "AlaboraOrtak.cginc"
            TEX(_Renk) TEX(_Puruz) TEX(_Isik) TEX(_Desen) TEX(_Dalga)
            Ara vert(Gir v) { return Dik(v); }
            float4 frag(Ara i) : SV_Target
            {
            #ifdef AL_HAFIF
                float4 des = T2(_Desen, i.p.xz * 1.6667);
                float3 alb = Ac(T2(_Renk, i.uv).rgb) * (0.72 + 0.56 * des.a), lm = HdrAc(T2(_Isik, i.uv).rgb);
                float r = T2(_Puruz, i.uv).r, su = saturate(1 - r * 3.2);
                float3 v = _WorldSpaceCameraPos - i.p; float d = length(v); v /= d;
                float2 wn = (T2(_Dalga, i.p.xz * 1.2 + _AlZaman.x * float2(0.07, 0.05)).xy * 2 - 1) * (0.03 + 0.05 * su) * saturate(1.2 - d * 0.03) + (des.xy * 2 - 1) * (0.26 * (1 - su) * saturate(1.15 - d * 0.06));
                float3 n = i.n.y < 0.5 ? normalize(i.n) : normalize(float3(wn.x, 1, wn.y));
                float3 R = reflect(-v, n); R.y = abs(R.y);
                float f = lerp(0.05, 0.03, su) + lerp(0.55, 0.97, su) * Fres(dot(n, v));
                float3 c = alb * (lm + IsiklarHafif(i.p, n, 0)) * (1 - su * 0.35) + Ortam(R, lerp(max(r, 0.2), 0.05, su) * 0.8) * f * lerp(0.75, 1.0, su);
                return Cik(Sisle(c, d), 1);
            #else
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
            #endif
            }
            ENDHLSL
        }
    }
}
