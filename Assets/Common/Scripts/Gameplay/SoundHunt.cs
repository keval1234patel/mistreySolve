using System.Collections.Generic;
using UnityEngine;

// SoundHunt runs a "Sound Detective" game: one sound at a time plays from somewhere in the place, getting louder as
// the player walks closer. A "hot and cold" line at the top of the screen helps too (it works even with the sound off).
// When the player clicks the thing making the sound (a FindSpot), it stops, and the next sound starts.
public class SoundHunt : MonoBehaviour
{
    // ---------- Sound ----------
    const float LoudDistance = 1.2f;     // full volume this close (metres)
    const float QuietDistance = 14f;     // silent this far away
    const float NextSoundDelay = 2f;     // a short pause before the next sound starts

    // ---------- Hot and cold (distances in metres) ----------
    const float VeryHot = 1.6f, Hot = 3f, Warm = 5f;

    // One sound: the spot to find, and the audio playing from it
    struct Sound
    {
        public FindSpot spot;
        public AudioSource source;
        public string name;
    }

    readonly List<Sound> sounds = new List<Sound>();
    int current;
    float nextStart = -1f;
    bool started;

    // Add the next sound (in order). The clip plays from "position" in a loop while it is the sound being looked for.
    public void AddSound(FindSpot spot, AudioClip clip, string soundName)
    {
        AudioSource source = spot.gameObject.AddComponent<AudioSource>();
        source.clip = clip;
        source.loop = true;
        source.playOnAwake = false;
        source.spatialBlend = 1f;                       // 3D: it comes from that spot
        source.rolloffMode = AudioRolloffMode.Linear;   // gets clearly louder as you walk closer
        source.minDistance = LoudDistance;
        source.maxDistance = QuietDistance;
        spot.Active = false;
        spot.canBeRedone = false; // a quick listening game: it starts fresh rather than half way
        int index = sounds.Count;
        spot.found += () => SoundFound(index);
        sounds.Add(new Sound { spot = spot, source = source, name = soundName });
    }

    // Start the sound being looked for
    void StartSound(int index)
    {
        current = index;
        sounds[index].spot.Active = true;
        sounds[index].source.Play();
    }

    // The player found the thing making the sound: stop it, and start the next one in a moment
    void SoundFound(int index)
    {
        sounds[index].source.Stop();
        if (index + 1 < sounds.Count) nextStart = Time.time + NextSoundDelay;
        else GameManager.Instance.TaskNote = "";
    }

    // Every frame: start the first sound when the game starts, the next one after a pause, and update the hot/cold line
    void Update()
    {
        GameManager game = GameManager.Instance;
        if (game == null || sounds.Count == 0) return;

        if (!started)
        {
            if (game.State != GameState.Playing) return;
            started = true;
            StartSound(0);
        }
        if (nextStart > 0f && Time.time >= nextStart)
        {
            nextStart = -1f;
            StartSound(current + 1);
        }

        // Hot or cold: how close is the player to the sound?
        Sound sound = sounds[current];
        if (sound.spot.IsFound || game.Player == null) return;
        float distance = Vector3.Distance(game.Player.transform.position, sound.spot.transform.position);
        string heat = distance < VeryHot ? "VERY HOT!!" : distance < Hot ? "Hot!" : distance < Warm ? "Warm..." : "Cold";
        game.TaskNote = "Listen: " + sound.name + "   " + heat;
    }
}
