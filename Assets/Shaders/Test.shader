Shader "Custom/Test"
{
    Properties
    {
        [Header(Textures)]
        [MainColor] _BaseColor("Base Color", Color) = (1, 1, 1, 1)
        [MainTexture] _BaseMap("Base Map", 2D) = "white" {}
    }

    SubShader
    {
        Tags { 
            "RenderType" = "Opaque"
            "RenderPipeline" = "UniversalPipeline" 
        }

        HLSLINCLUDE
            //预处理指令、头文件、常量定义、函数定义
            #pragma multi_compile _MAIN_LIGHT_SHADOWS //主光源阴影
            #pragma multi_compile _MAIN_LIGHT_SHADOWS_CASCADE //主光源阴影级联
            #pragma multi_compile _MAIN_LIGHT_SHADOWS_SCREEN //主光源阴影屏幕空间

            #pragma multi_compile_fragment _LIGHT_LAYERS //光照层
            #pragma multi_compile_fragment _LIGHT_COOKIES //光照饼干
            #pragma multi_compile_fragment _SCREEN_SPACE_OCCLUSION //Screen space occlusion
            #pragma multi_compile_fragment _ADDITIONAL_LIGHT_SHADOWS //Additional light shadow
            #pragma multi_compile_fragment _SHADOWS_SOFT //Soft shadow

            #include "Packages/com.unity.render-pipelines.universal/shaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            CBUFFER_START(UnityPerMaterial)
                sampler2D _BaseMap;
            CBUFFER_END
            
        ENDHLSL

        Pass
        {
            Name "UniversalForward"
            Tags {
                "LightMode" = "UniversalForward"
            }
            
            HLSLPROGRAM
                // Claim vertex and fragment shader
                #pragma vertex vertexMain
                #pragma fragment fragMain

                // Vertex shader input parameters
                struct Attributes {
                    float4 positionOS : POSITION; // local (object space) position
                    float2 coordUV0 : TEXCOORD0; // uv coordinates
                    float3 normalOS : NORMAL; // local normal
                };
                
                // Fragment shader input parameters, returned by vertex shader
                struct Varyings {
                    float4 positionCS : SV_POSITION; // clopping space vertex position
                    float2 coordUV0 : TEXCOORD0; // first texture coordinate
                    float3 normalWS : TEXCOORD1; // world space normal
                };


                // Vertex Shader: Return clipping space info, pass them to fragment shader
                Varyings vertexMain(Attributes input) {
                    Varyings output; // define the return value (as struct)

                    // Position
                    VertexPositionInputs vertexPositionInput = GetVertexPositionInputs(input.positionOS.xyz);
                    output.positionCS = vertexPositionInput.positionCS;
                    
                    // UV Coordinate
                    output.coordUV0 = input.coordUV0;

                    // Normal
                    VertexNormalInputs vertexNormalInputs = GetVertexNormalInputs(input.normalOS);
                    output.normalWS = vertexNormalInputs.normalWS;

                    return output;
                }

                // Fragment Shader: Return final RGBA color
                half4 fragMain(Varyings input) : SV_TARGET{
                    Light light = GetMainLight(); // extract light info (direction,    )
                    
                    // Normalize Vector
                    half3 N = normalize(input.normalWS);
                    half3 L = normalize(light.direction);
                    half NdotL = dot(N, L);

                    // Textures Info
                    half4 baseMap = tex2D(_BaseMap, input.coordUV0); // sample from texture map



                    // Lambert
                    half lambert = max(0, NdotL);

                    // Toon
                    half toon = step(0.5, NdotL);
                    half smoothToon = smoothstep(0.35, 0.65, NdotL);



                    // Merge Color
                    half3 finalColor = baseMap.rgb * smoothToon;

                    return half4(finalColor,1);
                }

            ENDHLSL
        }
    }
}
