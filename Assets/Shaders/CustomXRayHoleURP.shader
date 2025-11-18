Shader "Custom/XRayHoleURP"
{
    Properties
    {
        _BaseColor("Base Color", Color) = (0.7, 0.7, 0.7, 1)
        _LensRadius("Lens Radius", Float) = 0.1
        _Softness("Edge Softness", Float) = 0.01
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalRenderPipeline" "Queue"="Geometry" }
        LOD 100

        Pass
        {
            Name "ForwardLitLikeUnlit"
            Tags { "LightMode"="UniversalForward" }

            Cull Back
            ZWrite On
            ZTest LEqual

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS   : NORMAL;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
            };

            CBUFFER_START(UnityPerMaterial)
                float4 _BaseColor;
                float  _LensRadius;
                float  _Softness;
                float3 _LensWorldPos;
            CBUFFER_END

            Varyings vert (Attributes IN)
            {
                Varyings OUT;
                float3 posWS = TransformObjectToWorld(IN.positionOS.xyz);
                OUT.positionWS = posWS;
                OUT.positionCS = TransformWorldToHClip(posWS);
                return OUT;
            }

            half4 frag (Varyings IN) : SV_Target
            {
                // Distance from this pixel to the lens center (in world space)
                float d = distance(IN.positionWS, _LensWorldPos);

                // Hard clip inside the lens:
                // if (d < _LensRadius) discard;

                // Soft fade near the boundary (looks nicer):
                float edge0 = _LensRadius - _Softness;   // inner
                float edge1 = _LensRadius + _Softness;   // outer
                float alpha = smoothstep(edge0, edge1, d);

                // If you want fully punched out lens, uncomment discard above and set alpha = 1;
                // Otherwise a translucent rim looks good:
                if (alpha < 0.001) discard;

                return half4(_BaseColor.rgb, 1.0) * alpha + half4(_BaseColor.rgb, 0) * (1 - alpha);
            }
            ENDHLSL
        }
    }
}