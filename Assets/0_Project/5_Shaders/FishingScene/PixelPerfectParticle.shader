Shader "Custom/PixelPerfectParticle" {
    Properties {
        _MainTex ("Particle Texture", 2D) = "white" {}
        // _PixelSize : 한 픽셀의 크기 (예, 1/해상도 또는 기준 PPU에 따른 값)
        _PixelSize ("Pixel Size", Vector) = (1,1,0,0)
    }
    SubShader {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True" }
        LOD 100
        Blend SrcAlpha OneMinusSrcAlpha
        Cull Off
        Lighting Off

        Pass {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            float4 _MainTex_ST;
            float2 _PixelSize; // 예: (1,1) 또는 (px,py) 값

            struct appdata {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
                fixed4 color : COLOR;
            };

            struct v2f {
                float4 vertex : SV_POSITION;
                float2 uv : TEXCOORD0;
                fixed4 color : COLOR;
            };

            // 픽셀 스냅: 화면 좌표를 계산 후 픽셀 단위로 반올림
            v2f vert (appdata v) {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);

                // clip space 좌표 -> NDC (-1~1) -> 화면 픽셀 좌표
                float2 ndcPos = o.vertex.xy / o.vertex.w;
                float2 screenPos = (ndcPos * 0.5 + 0.5) * _ScreenParams.xy;
                
                // 픽셀 스냅
                screenPos = floor(screenPos / _PixelSize) * _PixelSize + _PixelSize * 0.5;

                // 다시 NDC로 변환
                ndcPos = (screenPos / _ScreenParams.xy - 0.5) * 2.0;
                o.vertex.xy = ndcPos * o.vertex.w;
                
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                o.color = v.color;
                return o;
            }

            fixed4 frag (v2f i) : SV_Target {
                fixed4 col = tex2D(_MainTex, i.uv) * i.color;
                return col;
            }
            ENDCG
        }
    }
    Fallback "Diffuse"
}
