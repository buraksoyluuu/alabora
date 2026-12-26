Shader "Alabora/Deniz"
{
    Properties
    {
        _Gok ("Gok", 2D) = "gray" {}
        _Kopuk ("Kopuk", 2D) = "gray" {}
        _Dalga ("Su dalgasi", 2D) = "gray" {}
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "Queue"="Geometry" }
        Pass
        {
            Cull Off ZWrite On
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.5
            #pragma multi_compile_fragment _ AL_HAFIF
            #include "AlaboraOrtak.cginc"
            TEX(_Gok) TEX(_Kopuk) TEX(_Dalga)
            struct S2 { float4 pos : SV_POSITION; float3 p : TEXCOORD0; float3 l : TEXCOORD1; float3 n : TEXCOORD2; float k : TEXCOORD3; };
            static const float4 DAL[8] = { float4(0.76, 0.65, 46, 0.62), float4(0.98, 0.20, 31, 0.44), float4(0.35, 0.94, 21, 0.33), float4(0.87, -0.5, 14, 0.24),
                                           float4(0.55, 0.83, 9.1, 0.16), float4(-0.3, 0.95, 6.3, 0.11), float4(0.99, 0.1, 4.2, 0.075), float4(0.45, -0.89, 2.9, 0.05) };
            S2 vert(Gir v)
            {
                S2 o; float3 q = v.vertex.xyz, a = q; float3 n = float3(0, 1, 0); float jk = 0, u = length(q.xz);
                [unroll] for (int i = 0; i < 8; i++)
                {
                    float k = 6.2831853 / DAL[i].z, g = saturate(1.3 - u / (DAL[i].z * 22 + 40)), am = DAL[i].w * g * _AlDeniz.w;
                    float f = k * dot(DAL[i].xy, q.xz) - sqrt(9.81 * k) * _AlZaman.x, s = sin(f), c = cos(f);
                    a.y += am * s; a.xz += DAL[i].xy * am * 0.9 * c;
                    n.xz -= DAL[i].xy * am * k * c; jk += am * k * s;
                }
                o.pos = UnityObjectToClipPos(float4(a, 1)); o.p = mul(unity_ObjectToWorld, float4(a, 1)).xyz; o.l = a; o.n = n; o.k = jk;
                return o;
            }
            float4 frag(S2 i) : SV_Target
            {
            #ifdef AL_HAFIF
                float3 v = _WorldSpaceCameraPos - i.p; float d = length(v); v /= d;
                float3 vl = normalize(mul(v, (float3x3)unity_ObjectToWorld));
                float t = _AlZaman.x; float2 a = T2(_Dalga, i.l.xz * 0.17 + float2(t * 0.04, t * 0.03)).xy * 2 - 1;
                float3 n = normalize(float3(i.n.x + a.x * 0.5 * saturate(1.1 - d / 130), 1, i.n.z + a.y * 0.5 * saturate(1.1 - d / 130)));
                float3 R = reflect(-vl, n); R.y = abs(R.y);
                float3 c = lerp(_AlDeniz.rgb + _AlDenizTepe.rgb * saturate(i.k * 0.8 + 0.15), HdrAc(T2L(_Gok, Pano(R), 4).rgb) * 0.95, saturate(0.02 + 0.98 * Fres(dot(n, vl))));
                float w = smoothstep(0.72, 1.02, T2(_Kopuk, i.l.xz * 0.12 + a * 0.05).r * 1.12 + saturate(i.k * 1.5 - 0.12) * 0.55);
                c = lerp(c, _AlKopukRenk.rgb, w * 0.85 * _AlDenizTepe.w * saturate(1.2 - d / 260));
                c = lerp(Sisle(c, d), _AlSis.rgb * 1.12 + _AlSis.a, smoothstep(60, 620, d) * 0.8);
                return CikIsi(c, 1, -1);
            #else
                float3 v = _WorldSpaceCameraPos - i.p; float d = length(v); v /= d;
                float3 vl = normalize(mul(v, (float3x3)unity_ObjectToWorld));       // yatmis denizin kendi eksenine
                float t = _AlZaman.x, ya = saturate(1.1 - d / 130);
                float2 a = T2(_Dalga, i.l.xz * 0.11 + float2(t * 0.03, t * 0.021)).xy + T2(_Dalga, i.l.zx * 0.29 - float2(t * 0.05, t * 0.037)).xy - 1;
                float3 n = normalize(float3(i.n.x + a.x * 0.55 * ya, 1, i.n.z + a.y * 0.55 * ya));
                float3 R = reflect(-vl, n); R.y = abs(R.y);
                float f = 0.02 + 0.98 * Fres(dot(n, vl));
                float3 c = _AlDeniz.rgb + _AlDenizTepe.rgb * saturate(i.k * 0.8 + 0.15);
                c = lerp(c, HdrAc(T2L(_Gok, Pano(R), 3).rgb) * 0.95, saturate(f));
                float kp = T2(_Kopuk, i.l.xz * 0.16 + a * 0.05).r * 0.65 + T2(_Kopuk, i.l.zx * 0.047 - t * 0.004).r * 0.5;
                float w = smoothstep(0.72, 1.02, kp + saturate(i.k * 1.5 - 0.12) * 0.55);
                c = lerp(c, _AlKopukRenk.rgb, w * 0.85 * _AlDenizTepe.w * saturate(1.2 - d / 260));
                float3 dif, sp; Isiklar(i.p, normalize(mul((float3x3)unity_ObjectToWorld, n)), v, 0.2, 0.3, 0.6, dif, sp);
                c += sp * 0.03 + dif * 0.02;
                c = lerp(Sisle(c, d), _AlSis.rgb * 1.12 + _AlSis.a, smoothstep(60, 620, d) * 0.8);
                return CikIsi(c, 1, -1);
            #endif
            }
            ENDHLSL
        }
    }
}
