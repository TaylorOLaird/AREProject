Shader "Unlit/XRayLens"
{
    SubShader
    {
        Tags { "RenderType"="Opaque" "Queue"="Geometry-1" }
        ZWrite Off
        // dont write anything to the color buffer
        ColorMask 0
        
        // always write 1 to the stencil buffer
        Stencil
        {
            Ref 1
            Comp Always
            Pass Replace
        }

        Pass {}
    }
}