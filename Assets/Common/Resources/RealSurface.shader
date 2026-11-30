// RealSurface gives a coloured shape a real texture (brick, wood, grass, cloth...) without needing
// texture coordinates. It projects the picture onto the object from three sides ("triplanar"),
// measured in real metres of the object, so a long wall gets many bricks, a small box only a few,
// and nothing is ever stretched. The texture moves with the object (a character's sleeve stays put).
//
// The object keeps its own colour: the picture only adds its light and dark detail (and, if wanted,
// some of its own colours). The normal map adds little bumps that catch the light.
// SurfaceDresser sets everything up; this file is in a Resources folder so it is always in the built game.
Shader "SolveMystery/RealSurface"
{
    Properties
    {
        _Color ("Colour", Color) = (1, 1, 1, 1)
        _MainTex ("Picture", 2D) = "white" {}
        _BumpTex ("Bumps (normal map, imported as a normal picture)", 2D) = "white" {}
        _TexAverage ("Average colour of the picture", Color) = (0.5, 0.5, 0.5, 1)
        _TileSize ("Metres covered by one copy of the picture", Float) = 1
        _Strength ("Detail strength", Range(0, 1.5)) = 1
        _Desaturate ("Use only light and dark of the picture", Range(0, 1)) = 0
        _BumpStrength ("Bump strength", Range(0, 2)) = 1
        _Glossiness ("Smoothness", Range(0, 1)) = 0.15
        _Metallic ("Metallic", Range(0, 1)) = 0
    }
    SubShader
    {
        Tags { "RenderType" = "Opaque" }
        LOD 300

        CGPROGRAM
        #pragma surface surf Standard fullforwardshadows vertex:vert
        #pragma target 3.0

        sampler2D _MainTex;
        sampler2D _BumpTex;
        fixed4 _Color;
        fixed4 _TexAverage;
        float _TileSize;
        float _Strength;
        float _Desaturate;
        float _BumpStrength;
        half _Glossiness;
        half _Metallic;

        struct Input
        {
            float3 scaledPos;     // the point on the object, in the object's own directions but in real metres
            float3 scaledNormal;  // the surface direction there, in the same space
            float3 worldNormal;
            INTERNAL_DATA
        };

        // How much the object is stretched along each of its own axes
        float3 ObjectScale()
        {
            return float3(length(unity_ObjectToWorld._m00_m10_m20),
                          length(unity_ObjectToWorld._m01_m11_m21),
                          length(unity_ObjectToWorld._m02_m12_m22));
        }

        void vert(inout appdata_full v, out Input o)
        {
            UNITY_INITIALIZE_OUTPUT(Input, o);
            float3 scale = ObjectScale();
            o.scaledPos = v.vertex.xyz * scale;
            o.scaledNormal = normalize(v.normal / scale);
        }

        // Light and dark only (grey), used when the picture's own colours are not wanted
        float3 Desaturated(float3 c)
        {
            float grey = dot(c, float3(0.299, 0.587, 0.114));
            return lerp(c, grey.xxx, _Desaturate);
        }

        // A normal map pixel turned back into a direction. The picture is imported as an ordinary
        // (colour) picture, so in a linear-colour project it must first be turned back to its stored values.
        float3 ReadBumps(float2 uv)
        {
            float3 c = tex2D(_BumpTex, uv).rgb;
            #ifndef UNITY_COLORSPACE_GAMMA
            c = LinearToGammaSpace(c);
            #endif
            float3 n = c * 2.0 - 1.0;
            n.xy *= _BumpStrength;
            return n;
        }

        // Turn a world direction into the surface's own (tangent) directions, which is what o.Normal wants
        float3 WorldToTangentNormal(Input IN, float3 worldNormal)
        {
            float3 t2w0 = WorldNormalVector(IN, float3(1, 0, 0));
            float3 t2w1 = WorldNormalVector(IN, float3(0, 1, 0));
            float3 t2w2 = WorldNormalVector(IN, float3(0, 0, 1));
            float3x3 tangentToWorld = float3x3(t2w0, t2w1, t2w2);
            return normalize(mul(tangentToWorld, worldNormal));
        }

        void surf(Input IN, inout SurfaceOutputStandard o)
        {
            float3 n = normalize(IN.scaledNormal);

            // How much each of the three projections counts (the side the surface faces counts most)
            float3 blend = pow(abs(n), 4.0);
            blend /= max(dot(blend, float3(1, 1, 1)), 0.0001);

            // The picture seen from the side (X), from above (Y) and from the front (Z)
            float3 p = IN.scaledPos / _TileSize;
            float2 uvX = p.zy, uvY = p.xz, uvZ = p.xy;

            float3 picture = tex2D(_MainTex, uvX).rgb * blend.x
                           + tex2D(_MainTex, uvY).rgb * blend.y
                           + tex2D(_MainTex, uvZ).rgb * blend.z;

            // Detail = how much lighter or darker than average the picture is here; the colour stays the object's own
            float3 detail = Desaturated(picture) / max(Desaturated(_TexAverage.rgb), 0.02);
            detail = lerp(float3(1, 1, 1), detail, _Strength);
            o.Albedo = saturate(_Color.rgb * detail);
            o.Metallic = _Metallic;
            o.Smoothness = _Glossiness;
            o.Alpha = 1;

            // Bumps: each projection's normal map, swizzled onto its side and blended ("whiteout" blend)
            float3 bumpX = ReadBumps(uvX);
            float3 bumpY = ReadBumps(uvY);
            float3 bumpZ = ReadBumps(uvZ);
            bumpX = float3(bumpX.xy + n.zy, abs(bumpX.z) * n.x);
            bumpY = float3(bumpY.xy + n.xz, abs(bumpY.z) * n.y);
            bumpZ = float3(bumpZ.xy + n.xy, abs(bumpZ.z) * n.z);
            float3 bumpedScaled = normalize(bumpX.zyx * blend.x + bumpY.xzy * blend.y + bumpZ.xyz * blend.z);

            // From the object's (scaled) space to the world: only the object's turning is left to apply
            float3 bumpedWorld = normalize(mul((float3x3)unity_ObjectToWorld, bumpedScaled / ObjectScale()));
            o.Normal = WorldToTangentNormal(IN, bumpedWorld);
        }
        ENDCG
    }
    FallBack "Diffuse"
}
