Shader "Hidden/ReplayDistortion"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        _ChromaticAberration ("Chromatic Aberration", Range(0, 1)) = 0.3
        _Vignette ("Vignette", Range(0, 1)) = 0.5
        _TintColor ("Tint Color", Color) = (0.7, 0.8, 1, 0.3)
    }
    
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        LOD 100
        
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            
            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };
            
            struct v2f
            {
                float2 uv : TEXCOORD0;
                float4 vertex : SV_POSITION;
            };
            
            sampler2D _MainTex;
            float _ChromaticAberration;
            float _Vignette;
            float4 _TintColor;
            
            v2f vert (appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                return o;
            }
            
            fixed4 frag (v2f i) : SV_Target
            {
                float2 uv = i.uv;
                float2 center = float2(0.5, 0.5);
                float2 dir = uv - center;
                
                // Chromatic Aberration
                float offset = _ChromaticAberration * 0.01;
                float r = tex2D(_MainTex, uv + dir * offset).r;
                float g = tex2D(_MainTex, uv).g;
                float b = tex2D(_MainTex, uv - dir * offset).b;
                fixed4 col = fixed4(r, g, b, 1);
                
                // Vignette
                float dist = length(dir);
                float vignette = 1.0 - (dist * _Vignette * 1.5);
                col.rgb *= vignette;
                
                // Color Tint
                col.rgb = lerp(col.rgb, col.rgb * _TintColor.rgb, _TintColor.a);
                
                return col;
            }
            ENDCG
        }
    }
}
