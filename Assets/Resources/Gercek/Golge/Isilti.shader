Shader "Alabora/Isilti"
{
    Properties
    {
        _Doku ("Doku", 2D) = "white" {}
        _Ek ("0 karisim, 1 isik ekler", Float) = 0
        _Sol ("Gorunurluk", Float) = 1
    }
    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Transparent" }
        Pass
        {
            Cull Off ZWrite Off Blend One OneMinusSrcAlpha
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.5
            #include "AlaboraOrtak.cginc"
            TEX(_Doku)
            float _Ek, _Sol;
            struct R1 { float4 vertex : POSITION; float4 color : COLOR; float2 uv : TEXCOORD0; };
            struct R2 { float4 pos : SV_POSITION; float4 c : COLOR; float2 uv : TEXCOORD0; };
            R2 vert(R1 v) { R2 o; o.pos = UnityObjectToClipPos(v.vertex); o.c = v.color; o.uv = v.uv; return o; }
            float4 frag(R2 i) : SV_Target
            {
                float4 t = T2(_Doku, i.uv) * i.c; t.a *= _Sol;
                float3 c = t.rgb;
            #if !defined(ONIZLEME) && !defined(UNITY_COLORSPACE_GAMMA)
                c = Ac(c);
            #endif
                return float4(c * t.a, t.a * (1 - _Ek));
            }
            ENDHLSL
        }
    }
}
