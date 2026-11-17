Shader "Custom/PixelCustom_Part_SingleColor"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _MaskTex ("Part Mask", 2D) = "black" {}
        _Color ("Global Tint", Color) = (1,1,1,1)

        [HDR] _PartColor ("Part Color", Color) = (1,1,1,1)
    }

    SubShader
    {
        Tags
        {
            "Queue"="Transparent"
            "IgnoreProjector"="True"
            "RenderType"="Transparent"
            "PreviewType"="Plane"
            "CanUseSpriteAtlas"="True"
        }

        Cull Off
        Lighting Off
        ZWrite Off
        Blend One OneMinusSrcAlpha

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            #include "UnityCG.cginc"

            struct appdata_t
            {
                float4 vertex   : POSITION;
                float4 color    : COLOR;
                float2 texcoord : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct v2f
            {
                float4 vertex   : SV_POSITION;
                fixed4 color    : COLOR;
                float2 texcoord : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            sampler2D _MainTex;
            sampler2D _MaskTex;

            UNITY_INSTANCING_BUFFER_START(Props)
                UNITY_DEFINE_INSTANCED_PROP(fixed4, _Color)
                UNITY_DEFINE_INSTANCED_PROP(fixed4, _PartColor)
            UNITY_INSTANCING_BUFFER_END(Props)

            v2f vert(appdata_t IN)
            {
                v2f OUT;
                UNITY_SETUP_INSTANCE_ID(IN);
                UNITY_TRANSFER_INSTANCE_ID(IN, OUT);

                OUT.vertex = UnityObjectToClipPos(IN.vertex);
                OUT.texcoord = IN.texcoord;
                OUT.color = IN.color;
                return OUT;
            }

            fixed4 frag(v2f IN) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(IN);

                fixed4 mainColor = tex2D(_MainTex, IN.texcoord);
                if (mainColor.a < 0.01) discard;

                fixed4 mask = tex2D(_MaskTex, IN.texcoord);

                // 단일 파츠 색상 추출
                fixed4 partColor = UNITY_ACCESS_INSTANCED_PROP(Props, _PartColor);

                // 마스크 채널(R, G, B, A) 중 하나라도 존재하는 영역의 세기를 계산 (0 ~ 1)
                float isMasked = saturate(mask.r + mask.g + mask.b + mask.a);
                
                fixed4 finalColor = mainColor;
                // 마스크 영역에 단일 색상(partColor.rgb) 틴트 적용
                finalColor.rgb = lerp(mainColor.rgb, mainColor.rgb * partColor.rgb, isMasked);

                // 글로벌 틴트 및 버텍스 컬러 연산
                fixed4 globalTint = UNITY_ACCESS_INSTANCED_PROP(Props, _Color);
                finalColor *= globalTint * IN.color;
                finalColor.rgb *= finalColor.a;

                return finalColor;
            }
            ENDCG
        }
    }
}