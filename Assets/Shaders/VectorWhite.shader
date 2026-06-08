Shader "Unlit/VectorWhite"
{
    Properties
    {
        [PerRendererData] _MainTex("Sprite Texture", 2D) = "white" {}
        _Color("Tint", Color) = (1,1,1,1)
        [MaterialToggle] PixelSnap("Pixel snap", Float) = 0
        [HideInInspector] _RendererColor("RendererColor", Color) = (1,1,1,1)
        [HideInInspector] _Flip("Flip", Vector) = (1,1,1,1)
        [PerRendererData] _AlphaTex("External Alpha", 2D) = "white" {}
        [PerRendererData] _EnableExternalAlpha("Enable External Alpha", Float) = 0
    }

        SubShader
        {
            Tags
            {
                "Queue" = "Transparent"
                "IgnoreProjector" = "True"
                "RenderType" = "Transparent"
                "PreviewType" = "Plane"
                "CanUseSpriteAtlas" = "True"
            }

            Cull Off
            Lighting Off
            ZWrite Off
            Blend One OneMinusSrcAlpha

            Pass
            {
            CGPROGRAM
                #pragma vertex VectorVert
                #pragma fragment CustomFrag
                #pragma target 2.0
                #pragma multi_compile_instancing
                #pragma multi_compile _ PIXELSNAP_ON
                #pragma multi_compile _ ETC1_EXTERNAL_ALPHA
                #include "UnitySprites.cginc"

                v2f VectorVert(appdata_t IN)
                {
                    v2f OUT;

                    UNITY_SETUP_INSTANCE_ID(IN);
                    UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(OUT);

                    // Handle sprite flipping
                    OUT.vertex = UnityFlipSprite(IN.vertex, _Flip);
                    OUT.vertex = UnityObjectToClipPos(OUT.vertex);
                    OUT.texcoord = IN.texcoord;

                    // Always output solid white color with original alpha
                    OUT.color = fixed4(1.0, 1.0, 1.0, IN.color.a);

                    #ifdef PIXELSNAP_ON
                    OUT.vertex = UnityPixelSnap(OUT.vertex);
                    #endif

                    return OUT;
                }

                fixed4 CustomFrag(v2f IN) : SV_Target
                {
                    // Sample the main texture
                    fixed4 texColor = tex2D(_MainTex, IN.texcoord);

                // Apply external alpha texture if enabled
                #ifdef ETC1_EXTERNAL_ALPHA
                if (_EnableExternalAlpha)
                {
                    texColor.a = tex2D(_AlphaTex, IN.texcoord).r;
                }
                #endif

                // Output solid white with the texture's alpha
                return fixed4(1.0, 1.0, 1.0, texColor.a) * IN.color;
            }
        ENDCG
        }
        }
}