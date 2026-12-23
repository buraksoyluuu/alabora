Shader "Alabora/Kart"
{
    Properties
    {
        _Renk ("Agac atlasi", 2D) = "gray" {}
    }
    SubShader
    {
        Tags { "RenderType"="TransparentCutout" "Queue"="AlphaTest" }
        Pass
        {
            Cull Off ZWrite On
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.5
            #include "AlaboraOrtak.cginc"
            TEX(_Renk)
            // normal.x: faz, normal.y: salinim payi (ucta 1)
            Ara vert(Gir v)
            {
                float t = _AlZaman.x, f = v.normal.x * 6.2831853;
                v.vertex.x += v.normal.y * (sin(t * 1.1 + f) * 0.16 + sin(t * 2.7 + f * 3.0) * 0.05);
                v.vertex.z += v.normal.y * sin(t * 0.9 + f * 2.0) * 0.08;
                return Dik(v);
            }
            float4 frag(Ara i) : SV_Target
            {
                float4 k = T2(_Renk, i.uv);
                clip(k.a - 0.42);
                return Cik(Sisle(HdrAc(k.rgb), length(_WorldSpaceCameraPos - i.p)), 1);
            }
            ENDHLSL
        }
    }
}
