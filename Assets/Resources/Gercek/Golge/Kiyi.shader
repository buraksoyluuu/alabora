Shader "Alabora/Kiyi"
{
    Properties
    {
        _Renk ("Isigi islenmis renk", 2D) = "gray" {}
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
            TEX(_Renk)
            Ara vert(Gir v) { return Dik(v); }
            float4 frag(Ara i) : SV_Target
            {
                float3 c = HdrAc(T2(_Renk, i.uv).rgb);
                return Cik(Sisle(c, length(_WorldSpaceCameraPos - i.p)), 1);
            }
            ENDHLSL
        }
    }
}
