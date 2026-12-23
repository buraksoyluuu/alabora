Shader "Alabora/Gok"
{
    Properties
    {
        _Gok ("Gok", 2D) = "gray" {}
    }
    SubShader
    {
        Tags { "RenderType"="Background" "Queue"="Background" }
        Pass
        {
            Cull Off ZWrite Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.5
            #include "AlaboraOrtak.cginc"
            TEX(_Gok)
            struct G2 { float4 pos : SV_POSITION; float3 d : TEXCOORD0; };
            G2 vert(Gir v) { G2 o; o.pos = UnityObjectToClipPos(v.vertex); o.d = v.vertex.xyz; return o; }
            float4 frag(G2 i) : SV_Target
            {
                float3 c = HdrAc(T2L(_Gok, Pano(normalize(i.d)), 0).rgb);
                c = lerp(c, _AlSis.rgb, _AlKopukRenk.w) + _AlSis.a * 1.2;
                return Cik(c, 1);
            }
            ENDHLSL
        }
    }
}
