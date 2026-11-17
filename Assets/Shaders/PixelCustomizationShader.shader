Shader "Custom/PixelCustomizationShader"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _MaskTex ("Mask Texture (R:Hair, G:Clothes, B:Skin, A:Eye)", 2D) = "black" {}
        _LutTex ("Palette LUT Texture", 2D) = "white" {}
        
        [KeywordEnum(LUT, MaskRGBA)] _Mode ("Color Mode", Float) = 0
        _Color ("Tint", Color) = (1,1,1,1)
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
            #pragma shader_feature _MODE_LUT _MODE_MASKRGBA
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
            sampler2D _LutTex;

            UNITY_INSTANCING_BUFFER_START(Props)
                UNITY_DEFINE_INSTANCED_PROP(fixed4, _Color)
                UNITY_DEFINE_INSTANCED_PROP(float,  _PaletteRow)
                UNITY_DEFINE_INSTANCED_PROP(fixed4, _HairColor)
                UNITY_DEFINE_INSTANCED_PROP(fixed4, _ClothesColor)
                UNITY_DEFINE_INSTANCED_PROP(fixed4, _SkinColor)
                UNITY_DEFINE_INSTANCED_PROP(fixed4, _EyeColor)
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
                if (mainColor.a < 0.01) discard; // 투명 픽셀 처리

                fixed4 finalColor = mainColor;

                #if defined(_MODE_LUT)
                    // 1D LUT 방식: R 채널 인덱스를 기반으로 LUT 텍스처에서 색상 추출
                    float row = UNITY_ACCESS_INSTANCED_PROP(Props, _PaletteRow);
                    float2 lutUv = float2(mainColor.r, row);
                    finalColor = tex2D(_LutTex, lutUv);
                    finalColor.a *= mainColor.a;

                #elif defined(_MODE_MASKRGBA)
                    // RGBA 마스크 방식: Mask 텍스처 채널별로 인스턴싱 색상 곱함
                    fixed4 mask = tex2D(_MaskTex, IN.texcoord);

                    fixed4 hColor = UNITY_ACCESS_INSTANCED_PROP(Props, _HairColor);
                    fixed4 cColor = UNITY_ACCESS_INSTANCED_PROP(Props, _ClothesColor);
                    fixed4 sColor = UNITY_ACCESS_INSTANCED_PROP(Props, _SkinColor);
                    fixed4 eColor = UNITY_ACCESS_INSTANCED_PROP(Props, _EyeColor);

                    fixed3 tintedRgb = (mask.r * hColor.rgb) +
                                       (mask.g * cColor.rgb) +
                                       (mask.b * sColor.rgb) +
                                       (mask.a * eColor.rgb);

                    float isMasked = saturate(mask.r + mask.g + mask.b + mask.a);
                    finalColor.rgb = lerp(mainColor.rgb, mainColor.rgb * tintedRgb, isMasked);
                #endif

                fixed4 globalTint = UNITY_ACCESS_INSTANCED_PROP(Props, _Color);
                finalColor *= globalTint * IN.color;
                finalColor.rgb *= finalColor.a; // Pre-multiplied alpha

                return finalColor;
            }
            ENDCG
        }
    }
}