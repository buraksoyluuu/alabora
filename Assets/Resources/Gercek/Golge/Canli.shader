Shader "Alabora/Canli"
{
    Properties
    {
        _Renk ("Renk", 2D) = "gray" {}
        _Normal ("Normal", 2D) = "bump" {}
        _Puruz ("Puruz", 2D) = "white" {}
        _Ayar ("puruz carpani, yansima, normal gucu, gorus carpani", Vector) = (0.5,0.05,1,1)
        _Boya ("Boya", Color) = (1,1,1,1)
        _Isi ("Termal isi", Float) = 0
        _Desen ("Kaplama deseni", 2D) = "white" {}
        _DesenRenk ("Kaplama rengi", Color) = (1,1,1,1)
        _Kor ("Kor: a 1 maskeli, 2 butun yuzey", Color) = (0,0,0,0)
        _DesenAyar ("guc, sikllik, taban, ten koru", Vector) = (0,3,0.03,0)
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
            TEX(_Renk) TEX(_Normal) TEX(_Puruz) TEX(_Desen)
            float4 _Ayar, _Boya, _DesenRenk, _DesenAyar, _Kor; float _Isi;
            float3 Kor(float2 uv, float nv) { return _Kor.a < 0.5 ? 0 : _Kor.rgb * (_Kor.a > 1.5 ? 0.25 + 0.75 * nv : smoothstep(0.45, 0.85, T2(_Puruz, uv).b)); }
            Ara vert(Gir v) { Ara o = Dik(v); o.pos.xy *= _Ayar.w; return o; }
            float4 frag(Ara i) : SV_Target
            {
            #ifdef AL_HAFIF
                float3 dok = Ac(T2(_Renk, i.uv).rgb), alb = dok * _Boya.rgb;
                float ten = saturate((dok.r - dok.b * 1.7) * 14.0) * _DesenAyar.w;
                alb = lerp(alb, T2(_Desen, i.uv * _DesenAyar.y).rgb * _DesenRenk.rgb * (_DesenAyar.z + dot(dok, float3(0.33, 0.34, 0.33))), _DesenAyar.x * (1.0 - ten));
                float3 v = _WorldSpaceCameraPos - i.p; float d = length(v); v /= max(d, 1e-3);
                float3 n = normalize(i.n); float nv = saturate(dot(n, v)), yari = n.y * 0.5 + 0.5;
                float3 gok = lerp(float3(0.055, 0.046, 0.038) * _AlYer.rgb, float3(0.24, 0.285, 0.32) * _AlGok.rgb, yari) + _AlSis.a * 0.5;
                float met = 1 - saturate(_Boya.a);   // cilali metal: yansima kendi renginde
                float3 isl = IsiklarHafif(i.p, n, 1), c = alb * (1 - 0.6 * met) * (gok + isl) + lerp(gok * (yari * (_Ayar.y + 0.35 * (1 - saturate(_Ayar.x)) + 0.45 * Fres(nv))), (gok * (0.8 + 1.6 * yari) + isl * 0.5 * nv) * _DesenRenk.rgb, met);
                return CikIsi(Sisle(c, d) + Kor(i.uv, nv), 1, _Isi * (0.35 + 0.65 * nv * nv));
            #else
                float3 dok = Ac(T2(_Renk, i.uv).rgb), pz = T2(_Puruz, i.uv).rgb, alb = dok * _Boya.rgb;
                float ten = saturate((dok.r - dok.b * 1.7) * 14.0) * _DesenAyar.w;   // yuz boyanmaz
                alb = lerp(alb, T2(_Desen, i.uv * _DesenAyar.y).rgb * _DesenRenk.rgb * (_DesenAyar.z + dot(dok, float3(0.33, 0.34, 0.33))), _DesenAyar.x * (1.0 - ten));
                float3 v = _WorldSpaceCameraPos - i.p; float d = length(v); v /= max(d, 1e-3);
                float3 n = HaritaNormal(normalize(i.n), i.p, i.uv, (T2(_Normal, i.uv).xyz * 2 - 1) * float3(_Ayar.z, _Ayar.z, 1)), dif, sp;
                float r = saturate(pz.r * _Ayar.x), ao = pz.g;
                Isiklar(i.p, n, v, max(r, 0.2), 1, 1, dif, sp);
                float3 gok = lerp(float3(0.055, 0.046, 0.038) * _AlYer.rgb, float3(0.24, 0.285, 0.32) * _AlGok.rgb, n.y * 0.5 + 0.5) + _AlSis.a * 0.5;
                float f = _Ayar.y + (1 - r) * 0.55 * Fres(dot(n, v));
                float met = 1 - saturate(_Boya.a);   // cilali metal: yansima kendi renginde
                float3 c = alb * (1 - 0.6 * met) * (gok * ao + dif * (0.4 + 0.6 * ao)) + (Ortam(reflect(-v, n), max(r, 0.25)) * ao + sp) * lerp(f.xxx, _DesenRenk.rgb * (0.85 + 0.4 * Fres(dot(n, v))), met);
                float nv = saturate(dot(normalize(i.n), v)); return CikIsi(Sisle(c, d) + Kor(i.uv, nv), 1, _Isi * (0.35 + 0.65 * nv * nv));
            #endif
            }
            ENDHLSL
        }
    }
}
