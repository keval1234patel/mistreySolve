// The camera's finishing touches, used by CameraLook.cs (it is in a Resources folder, so it is
// always included in a built game):
//   pass 0 - keep only the brightest parts of the picture (for the glow) and make it half size
//   pass 1 - make the picture half size again (blurring it)
//   pass 2 - grow it back up, adding it on top (a soft glow)
//   pass 3 - the final picture: add the glow, warm up the colours, richer colours and contrast,
//            and a soft darkening at the corners (vignette)
Shader "Hidden/SolveMystery/CameraLook"
{
    Properties
    {
        _MainTex ("Picture", 2D) = "white" {}
    }

    CGINCLUDE
    #include "UnityCG.cginc"

    sampler2D _MainTex;
    float4 _MainTex_TexelSize;
    sampler2D _GlowTex;
    float _Threshold;      // how bright something must be to glow (0 to 1)
    float _Knee;           // how softly the glow starts
    float _GlowStrength;   // how strong the glow is
    float _Warmth;         // 0 = neutral, more = more golden
    float _Saturation;     // 1 = normal colours, more = richer colours
    float _Contrast;       // 1 = normal, more = a little more contrast
    float _Vignette;       // how dark the corners get

    struct v2f
    {
        float4 pos : SV_POSITION;
        float2 uv : TEXCOORD0;
    };

    v2f vert(appdata_img v)
    {
        v2f o;
        o.pos = UnityObjectToClipPos(v.vertex);
        o.uv = v.texcoord;
        return o;
    }

    // The average of four nearby pixels (a small blur)
    half3 Box(float2 uv, float delta)
    {
        float4 o = _MainTex_TexelSize.xyxy * float2(-delta, delta).xxyy;
        half3 s = tex2D(_MainTex, uv + o.xy).rgb + tex2D(_MainTex, uv + o.zy).rgb
                + tex2D(_MainTex, uv + o.xw).rgb + tex2D(_MainTex, uv + o.zw).rgb;
        return s * 0.25;
    }

    // Keep only the bright parts, fading in softly instead of with a hard edge
    half3 BrightPart(half3 c)
    {
        half brightness = max(c.r, max(c.g, c.b));
        half soft = clamp(brightness - _Threshold + _Knee, 0, 2 * _Knee);
        soft = soft * soft / (4 * _Knee + 0.00001);
        half contribution = max(soft, brightness - _Threshold) / max(brightness, 0.00001);
        return c * contribution;
    }
    ENDCG

    SubShader
    {
        Cull Off ZWrite Off ZTest Always

        // 0: bright parts, half size
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            half4 frag(v2f i) : SV_Target
            {
                return half4(BrightPart(Box(i.uv, 1)), 1);
            }
            ENDCG
        }

        // 1: half size again
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            half4 frag(v2f i) : SV_Target
            {
                return half4(Box(i.uv, 1), 1);
            }
            ENDCG
        }

        // 2: back up one size, added on top of what is there
        Pass
        {
            Blend One One
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            half4 frag(v2f i) : SV_Target
            {
                return half4(Box(i.uv, 0.5), 1);
            }
            ENDCG
        }

        // 3: the final picture
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            half4 frag(v2f i) : SV_Target
            {
                half3 c = tex2D(_MainTex, i.uv).rgb;
                c += tex2D(_GlowTex, i.uv).rgb * _GlowStrength;

                // Warmer light: a little more red and yellow, a little less blue
                c *= half3(1 + _Warmth, 1 + _Warmth * 0.35, 1 - _Warmth * 0.8);

                // Richer colours and a touch more contrast
                half grey = dot(c, half3(0.299, 0.587, 0.114));
                c = lerp(grey.xxx, c, _Saturation);
                c = (c - 0.5) * _Contrast + 0.5;

                // Soft darkening towards the corners, so the eye goes to the middle
                float2 fromMiddle = i.uv - 0.5;
                c *= saturate(1 - dot(fromMiddle, fromMiddle) * _Vignette);
                return half4(saturate(c), 1);
            }
            ENDCG
        }
    }
    FallBack Off
}
