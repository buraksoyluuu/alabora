Shader "Alabora/Sabit"
{
    Properties
    {
        _Renk ("Renk", 2D) = "gray" {}
        _Puruz ("Puruz", 2D) = "gray" {}
        _Isik ("Isik", 2D) = "gray" {}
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
            TEX(_Renk) TEX(_Puruz) TEX(_Isik)
            Ara vert(Gir v) { return Dik(v); }
            float4 frag(Ara i) : SV_Target
            {
            #ifdef AL_HAFIF
                float3 alb = Ac(T2(_Renk, i.uv).rgb), lm = HdrAc(T2(_Isik, i.uv).rgb), v = _WorldSpaceCameraPos - i.p; float d = length(v);
                float f = Fres(dot(normalize(i.n), v / d));
                return Cik(Sisle(alb * (lm + IsiklarHafif(i.p, normalize(i.n), 0)) + lm * (0.03 + 0.12 * f), d), 1);
            #else
                float3 alb = Ac(T2(_Renk, i.uv).rgb), lm = HdrAc(T2(_Isik, i.uv).rgb);
                float r = T2(_Puruz, i.uv).r;
                float3 v = _WorldSpaceCameraPos - i.p; float d = length(v); v /= d;
                float3 n = normalize(i.n), dif, sp;
                float gol = smoothstep(0.02, 0.22, dot(lm, float3(0.33, 0.33, 0.33)));
                Isiklar(i.p, n, v, max(r, 0.18), 0, gol, dif, sp);
                float f = 0.045 + 0.6 * Fres(dot(n, v)) * (1 - r);
                float3 c = alb * (lm + dif) + (Ortam(reflect(-v, n), r) * (0.35 + 0.65 * gol) + sp) * f;
                return Cik(Sisle(c, d), 1);
            #endif
            }
            ENDHLSL
        }
    }
}
