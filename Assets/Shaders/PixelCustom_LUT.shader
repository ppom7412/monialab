Shader "Custom/PixelCustom_Part_LUT"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _LutTex ("Part LUT Texture", 2D) = "white" {}
        _Color ("Global Tint", Color) = (1,1,1,1)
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
            sampler2D _LutTex;

            UNITY_INSTANCING_BUFFER_START(Props)
                UNITY_DEFINE_INSTANCED_PROP(fixed4, _Color)
                UNITY_DEFINE_INSTANCED_PROP(float,  _PaletteRow)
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

                // 단일 파츠 원본 도트의 R 채널값(X축)과 인스턴스 팔레트 행(Y축)으로 LUT 색상 조회
                float row = UNITY_ACCESS_INSTANCED_PROP(Props, _PaletteRow);
                float2 lutUv = float2(mainColor.r, row);
                
                fixed4 finalColor = tex2D(_LutTex, lutUv);
                finalColor.a *= mainColor.a;

                // 글로벌 틴트 및 버텍스 컬러 연산
                fixed4 globalTint = UNITY_ACCESS_INSTANCED_PROP(Props, _Color);
                finalColor *= globalTint * IN.color;
                finalColor.rgb *= finalColor.a; // Pre-multiplied Alpha

                return finalColor;
            }
            ENDCG
        }
    }
}