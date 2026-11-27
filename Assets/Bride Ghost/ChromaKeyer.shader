Shader "Custom/ChromaKeyer"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        _Border("Border",Range(0,1000)) = 1000
        _KeyColor("KeyColor", Color) = (0,1,0)
        _Near("ColorFeathering", Range(0, 2)) = 0.01
        _Opacity("Opacity", Range(0,1)) = 1.0 // NEW
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" }
        LOD 100
        Cull Off
        ZWrite Off
        Blend SrcAlpha OneMinusSrcAlpha // Enable blending

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fog
            
            #include "UnityCG.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float2 uv : TEXCOORD0;
                UNITY_FOG_COORDS(1)
                float4 vertex : SV_POSITION;
            };

            sampler2D _MainTex;
            float4 _MainTex_ST;
            half _Border;
            fixed4 _KeyColor;
            half _Near;
            float _Opacity; // NEW

            fixed2 bound(fixed2 st, float i)
            {
                return floor(st) + i;
            }

            v2f vert (appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                UNITY_TRANSFER_FOG(o, o.vertex);
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                fixed4 col = tex2D(_MainTex, i.uv);

                // Chroma Key (samples around UV edge pixels)
                fixed4 c1 = tex2D(_MainTex, bound(i.uv * _Border, 1) / _Border);
                clip(distance(_KeyColor, c1) - _Near);

                fixed4 c2 = tex2D(_MainTex, bound(i.uv * _Border, 0) / _Border);
                clip(distance(_KeyColor, c2) - _Near);

                // Apply opacity to alpha
                col.a *= _Opacity;

                // Apply fog
                UNITY_APPLY_FOG(i.fogCoord, col);
                return col;
            }
            ENDCG
        }
    }
}
