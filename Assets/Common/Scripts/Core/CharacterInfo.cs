using System.Collections.Generic;
using UnityEngine;

// Who every character is, so the story screen can introduce them before a puzzle starts
// ("Meet the suspects"): their role, a few words about them, and a "hello" line with its voice.
// To add a new character, add one line to the list below and a greeting voice in
// Common/Resources/Greetings (generate_puzzle_voices.py makes it).
public static class CharacterInfo
{
    // Everything the introduction card shows about one person
    public class Info
    {
        public string role;      // e.g. "The school watchman"
        public string about;     // one or two short sentences about them
        public string greeting;  // what they say when the player clicks "Say hello"
        public string voiceFile; // their greeting voice in Resources/Greetings, e.g. "gopal"
    }

    // Every character in the game, by the name shown on their label
    static readonly Dictionary<string, Info> people = new Dictionary<string, Info>
    {
        // The family (kitchen and garden)
        { "Rohan", new Info { role = "Meera's brother", voiceFile = "rohan",
            about = "Cricket and football are his favourite things. He is always in a hurry to go and play.",
            greeting = "Hi! I'm Rohan. Want to play cricket after this?" } },
        { "Meera", new Info { role = "Rohan's sister", voiceFile = "meera",
            about = "Kind and clever. She loves animals, books and science experiments.",
            greeting = "Hello! I'm Meera. I love cats, books and science!" } },
        { "Dad", new Info { role = "Rohan and Meera's dad", voiceFile = "dad",
            about = "Loves his morning coffee, his newspaper and the cricket scores.",
            greeting = "Hello there! I'm Dad. Has anyone seen my coffee?" } },
        { "Raju", new Info { role = "The family's gardener", voiceFile = "raju",
            about = "Gentle and hard-working. He looks after every plant like a baby.",
            greeting = "Namaste! I'm Raju. I look after the garden." } },

        // School Day Secrets
        { "Aarav", new Info { role = "Rohan's best friend", voiceFile = "aarav",
            about = "Football-mad and always in a hurry. His school bag is a big mess!",
            greeting = "Hey! I'm Aarav. Football is the best game ever!" } },
        { "Priya", new Info { role = "Class monitor, Meera's friend", voiceFile = "priya",
            about = "Loves art and drawing. She wears her monitor badge with pride.",
            greeting = "Hi, I'm Priya, the class monitor. And I love to draw!" } },
        { "Mrs. Sharma", new Info { role = "Class teacher of 5B", voiceFile = "sharma",
            about = "Kind but strict. Never without her cup of tea and her red pen.",
            greeting = "Good morning, children. I am Mrs. Sharma, your class teacher." } },
        { "Mr. Kapoor", new Info { role = "The Principal", voiceFile = "kapoor",
            about = "Tall, strict but fair. He carries the big bunch of school keys.",
            greeting = "Hello. I am Mr. Kapoor, the principal of this school." } },
        { "Gopal", new Info { role = "The school watchman", voiceFile = "gopal",
            about = "Guards the gate, rings the school bell and writes everything in his register.",
            greeting = "Namaste! I'm Gopal, the watchman. Nothing gets past my gate!" } },
    };

    // The information about one person, or null if they are not in the list
    public static Info Get(string name)
    {
        return people.TryGetValue(name, out Info info) ? info : null;
    }

    // Greeting voices already loaded (so each file is only loaded once)
    static readonly Dictionary<string, AudioClip> greetingVoices = new Dictionary<string, AudioClip>();

    // The recorded "hello" of one person (null if there is none: then only the text is shown)
    public static AudioClip GreetingVoice(string name)
    {
        Info info = Get(name);
        if (info == null) return null;
        if (!greetingVoices.TryGetValue(name, out AudioClip clip))
        {
            clip = Voices.Load("Greetings/" + info.voiceFile);
            greetingVoices[name] = clip;
        }
        return clip;
    }
}
