using UnityEngine;

// CameraLook gives the player's camera a gentle "finished game" look (like a photo filter):
// bright things (lamps, sunlit windows, the sky) softly glow, colours are a little richer and warmer,
// and the corners of the screen are slightly darker so the eye goes to the middle.
// Everything is kept gentle on purpose, so the game stays clear and easy to look at.
// It uses Common/Resources/CameraLook.shader. If that shader cannot be used, the camera simply shows the normal picture.
[RequireComponent(typeof(Camera))]
public class CameraLook : MonoBehaviour
{
    // ---------- The look (all gentle) ----------
    const float GlowThreshold = 0.88f;  // only quite bright things glow
    const float GlowKnee = 0.12f;       // the glow fades in softly
    const float GlowStrength = 0.35f;   // a soft glow, never blinding
    const float Saturation = 1.12f;     // colours 12% richer
    const float Contrast = 1.05f;       // a touch more contrast
    const float Vignette = 0.55f;       // corners a little darker
    const int GlowSteps = 5;            // how many times the glow picture is halved (more = wider glow)

    // How warm the light looks (set from the category's PlaceMood)
    public float warmth = 0.04f;

    Material material;

    // Start runs once: make the material from the shader (or switch off if the shader is missing)
    void Start()
    {
        Shader shader = Shader.Find("Hidden/SolveMystery/CameraLook");
        if (shader == null || !shader.isSupported)
        {
            enabled = false;
            return;
        }
        material = new Material(shader) { hideFlags = HideFlags.HideAndDontSave };
    }

    // Unity calls this after the camera has drawn the picture: we change it, then show it
    void OnRenderImage(RenderTexture source, RenderTexture destination)
    {
        if (material == null)
        {
            Graphics.Blit(source, destination);
            return;
        }

        material.SetFloat("_Threshold", GlowThreshold);
        material.SetFloat("_Knee", GlowKnee);
        material.SetFloat("_GlowStrength", GlowStrength);
        material.SetFloat("_Warmth", warmth);
        material.SetFloat("_Saturation", Saturation);
        material.SetFloat("_Contrast", Contrast);
        material.SetFloat("_Vignette", Vignette);

        // The glow: keep the bright parts, shrink the picture a few times (blurring it), then grow it back
        RenderTexture[] steps = new RenderTexture[GlowSteps];
        int width = source.width / 2, height = source.height / 2;
        RenderTexture current = RenderTexture.GetTemporary(width, height, 0, source.format);
        Graphics.Blit(source, current, material, 0);
        steps[0] = current;
        int used = 1;
        for (; used < GlowSteps; used++)
        {
            width /= 2;
            height /= 2;
            if (width < 2 || height < 2) break;
            RenderTexture smaller = RenderTexture.GetTemporary(width, height, 0, source.format);
            Graphics.Blit(current, smaller, material, 1);
            steps[used] = smaller;
            current = smaller;
        }
        for (int i = used - 2; i >= 0; i--)
        {
            Graphics.Blit(current, steps[i], material, 2); // adds the smaller, blurrier glow on top
            current = steps[i];
        }

        // The final picture with the glow and the colour touches
        material.SetTexture("_GlowTex", current);
        Graphics.Blit(source, destination, material, 3);

        for (int i = 0; i < used; i++) RenderTexture.ReleaseTemporary(steps[i]);
    }

    // Free the material when the camera goes away
    void OnDestroy()
    {
        if (material != null) Destroy(material);
    }
}
