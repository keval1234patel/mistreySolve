using UnityEngine;

// Spinner turns an object round and round, like a ceiling fan.
// Add it to the part that should spin (for example the fan's blades).
public class Spinner : MonoBehaviour
{
    // How fast it turns, in degrees every second (360 = one full turn per second)
    public float degreesPerSecond = 300f;

    // Update runs every frame: turn a little bit around the object's own up axis
    void Update()
    {
        transform.Rotate(0f, degreesPerSecond * Time.deltaTime, 0f, Space.Self);
    }
}
