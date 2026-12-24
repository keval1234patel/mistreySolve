using UnityEngine;

// DripDrops makes something look like it is really dripping: a drop of water (or melted ice cream) swells under the
// tap, falls to the floor and makes a little splash ring in the puddle, again and again - drip... drip... drip.
// Use DripDrops.Make(...) to put one in a place.
public class DripDrops : MonoBehaviour
{
    // How long one drip takes: the drop swells, then falls, then the splash ring spreads
    const float SwellTime = 0.7f;
    const float SplashTime = 0.35f;
    const float Gravity = 9.8f;

    Transform drop, ring;
    Vector3 dropSize;
    float fallHeight, fallTime, ringSize, timer;

    // Make a dripping spot. top = where the drop forms (under the tap, the freezer's edge...), maxFall = how far it can
    // fall: it stops sooner if it hits something solid below (a sink, a basin, the floor). size = how big one drop is.
    public static DripDrops Make(Vector3 top, float maxFall, Color color, float size = 0.035f, Transform parent = null)
    {
        float fallHeight = maxFall;
        Physics.SyncTransforms(); // the place was only just built
        if (Physics.Raycast(top, Vector3.down, out RaycastHit hit, maxFall, ~0, QueryTriggerInteraction.Ignore)) fallHeight = hit.distance;

        GameObject holder = new GameObject("Drip Drops");
        holder.transform.SetParent(parent, false);
        holder.transform.position = top;
        DripDrops drip = holder.AddComponent<DripDrops>();
        drip.fallHeight = Mathf.Max(0.02f, fallHeight);
        drip.fallTime = Mathf.Sqrt(2f * drip.fallHeight / Gravity);
        drip.dropSize = new Vector3(size, size * 1.3f, size); // a drop is a little taller than it is wide
        drip.drop = Shapes.Part(PrimitiveType.Sphere, "Water Drip", Vector3.zero, Vector3.zero, color, holder.transform, false, 1f).transform;
        drip.ringSize = size * 4f;
        drip.ring = Shapes.Part(PrimitiveType.Cylinder, "Drip Splash Ring", new Vector3(0f, -drip.fallHeight + 0.006f, 0f), Vector3.zero, color, holder.transform, false, 1f).transform;
        drip.timer = Random.value * SwellTime; // drips placed at the same time don't all fall together
        return drip;
    }

    // Update runs every frame: move the drop on through swell -> fall -> splash
    void Update()
    {
        timer += Time.deltaTime;
        float cycle = SwellTime + fallTime + SplashTime;
        if (timer > cycle) timer -= cycle;

        if (timer < SwellTime)
        {
            // The drop slowly swells, hanging at the top
            float grow = timer / SwellTime;
            drop.localPosition = new Vector3(0f, -dropSize.y * 0.3f * grow, 0f);
            drop.localScale = dropSize * (0.3f + 0.7f * grow);
            ring.localScale = Vector3.zero;
        }
        else if (timer < SwellTime + fallTime)
        {
            // The drop falls, faster and faster
            float t = timer - SwellTime;
            drop.localPosition = new Vector3(0f, -dropSize.y * 0.3f - 0.5f * Gravity * t * t, 0f);
            drop.localScale = new Vector3(dropSize.x * 0.85f, dropSize.y * 1.2f, dropSize.z * 0.85f); // stretched as it falls
            ring.localScale = Vector3.zero;
        }
        else
        {
            // Splash: the drop is gone and a flat ring spreads out on the floor
            float t = (timer - SwellTime - fallTime) / SplashTime;
            drop.localScale = Vector3.zero;
            float width = ringSize * (0.3f + 0.7f * t) * (1f - 0.3f * t);
            ring.localScale = new Vector3(width, 0.002f, width);
        }
    }
}
