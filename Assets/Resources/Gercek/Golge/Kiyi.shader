Shader "Alabora/Kiyi"
{
    Properties
    {
        _Renk ("Isigi islenmis renk", 2D) = "gray" {}
        _Ayrinti ("Kaya ayrintisi", 2D) = "gray" {}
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
            #include "AlaboraOrtak.cginc"
            TEX(_Renk) TEX(_Ayrinti)
            Ara vert(Gir v) { return Dik(v); }
            float4 frag(Ara i) : SV_Target
            {
                float3 c = HdrAc(T2(_Renk, i.uv).rgb);
                // Renk yukaridan islendi: dik kaya yuzunde uzayan lekeyi yandan sarilan ayrinti kirar
                float3 n = normalize(i.n); float dik = smoothstep(0.35, 0.8, 1 - abs(n.y)); float2 q = abs(n.x) > abs(n.z) ? i.p.zy : i.p.xy;
                c *= lerp(1, 2.0 * T2(_Ayrinti, q * 0.22).r, dik * 0.9);
                return Cik(Sisle(c, length(_WorldSpaceCameraPos - i.p)), 1);
            }
            ENDHLSL
        }
    }
}
