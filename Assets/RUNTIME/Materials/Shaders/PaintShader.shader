Shader "Painter/Paint"
{
    Properties
    {
        _MainTex("Base Map", 2D) = "white" {}
        _BrushTex("Brush Texture", 2D) = "white" {}
        _BrushSize("Brush Size", Float) = 0.05
        _BrushHardness("Brush Hardness", Float) = 0.5
        _BrushStrength("Brush Strength", Float) = 1.0
        _PaintPos("Paint Pos", Vector) = (0,0,0,0)
        _PaintColor("Paint Color", Color) = (1,0,0,1)
    }

    SubShader
    {
        Tags { "RenderPipeline"="UniversalRenderPipeline" "RenderType"="Opaque" }

        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            // Texture and Property Declarations
            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);

            TEXTURE2D(_BrushTex);
            SAMPLER(sampler_BrushTex);

            float _BrushSize;
            float _BrushHardness;
            float _BrushStrength;
            float3 _PaintPos;
            float4 _PaintColor;

            // Data Layout
            struct VertexInput
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct FragInput
            {
                float4 vertex : SV_POSITION;
                float2 uv : TEXCOORD0;
                float3 worldPos : TEXCOORD1;
            };

            // Mask Function
            float Mask(float3 position, float3 center, float radius, float hardness)
            {
                float distanceValue = distance(center, position);
                return 1 - smoothstep(radius * hardness, radius, distanceValue);
            }

            // Vertex Shader
            FragInput vert(VertexInput input)
            {


                // This code is not working properly. only works for world space coordinates in range (-1,1). 
                // Needs altering to convert the coordinates from worldspace to texture space properly
                FragInput output;
				output.worldPos = TransformObjectToWorld(input.vertex.xyz);
                output.uv = input.uv;
				float4 uv = float4(0, 0, 0, 1);
                
                uv.xy = (input.uv.xy * 2-1) * float2(1, _ProjectionParams.x);
				output.vertex = uv; 
                return output;
            }

            // Fragment Shader
            half4 frag(FragInput input) : SV_Target
            {
                // Sample the base texture
                float4 baseColor = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, input.uv);

                float distanceValue = distance(input.worldPos.xy, _PaintPos.xy);

                //float distanceValue = Mask(input.worldPos,_PaintPos,_BrushSize,_BrushHardness);

                if (distanceValue < _BrushSize)
                {
                    return lerp(baseColor, _PaintColor, _PaintColor.a);
                }else
                {
                    return baseColor;
                }

                // Blend the base color with the paint color
                //return lerp(baseColor, _PaintColor, edge);
                
            
            
              
            
            }

            ENDHLSL
        }
    }
}
 