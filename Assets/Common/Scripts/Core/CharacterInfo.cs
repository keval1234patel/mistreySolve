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

        // Mystery at the Birthday Party
        { "Mom", new Info { role = "Rohan and Meera's mom", voiceFile = "mom",
            about = "She planned the whole party - and she never stops rushing about!",
            greeting = "Hello, everyone! Welcome to Meera's birthday party!" } },
        { "Dadi", new Info { role = "Rohan and Meera's grandma", voiceFile = "dadi",
            about = "Sweet and wise. She loves knitting, old stories and secret toffees.",
            greeting = "Hello, my dears! Come and give your Dadi a big hug." } },
        { "Mr. Mystico", new Info { role = "The party magician", voiceFile = "mystico",
            about = "Cape, top hat and a toy rabbit. He loves surprises and silly tricks!",
            greeting = "Ta-daaa! I am the Great Mystico, master of magic!" } },
    };

    // Some people are introduced differently in some places. For example, at the birthday party Meera is
    // "the birthday girl" and Priya is not wearing her monitor badge. The key is the category's PlaceName.
    // Anyone not listed for a place uses their normal information from the list above.
    // A place greeting has its own voice file, named "<who>_<place>" (e.g. "meera_party").
    static readonly Dictionary<string, Dictionary<string, Info>> placeVersions = new Dictionary<string, Dictionary<string, Info>>
    {
        { "party", new Dictionary<string, Info>
            {
                { "Meera", new Info { role = "The birthday girl!", voiceFile = "meera_party",
                    about = "Kind and clever. Today is her birthday, and she can't wait to open her presents!",
                    greeting = "Hello! I'm Meera, and today is my birthday!" } },
                { "Dad", new Info { role = "Rohan and Meera's dad", voiceFile = "dad_party",
                    about = "Loves taking photos of everything - and he's great at keeping surprises.",
                    greeting = "Hello there! I'm Dad. Smile, everyone - say cheese!" } },
                { "Aarav", new Info { role = "Rohan's best friend", voiceFile = "aarav_party",
                    about = "Football-mad and always in a hurry. He came to the party in his lucky number-10 shirt!",
                    greeting = "Hey! I'm Aarav. Happy birthday, Meera! Let's play musical chairs!" } },
                { "Priya", new Info { role = "Class monitor, Meera's friend", voiceFile = "priya_party",
                    about = "Loves art and organising everything. She even brought her monitor badge to the party!",
                    greeting = "Hi, I'm Priya! I made Meera a birthday card with glitter on it!" } },
            }
        },
    };

    // The information about one person in a place (e.g. "party"), or null if they are not in the list.
    // If the place has its own version of the person, that one is used.
    public static Info Get(string name, string place = null)
    {
        if (place != null && placeVersions.TryGetValue(place, out Dictionary<string, Info> placePeople)
            && placePeople.TryGetValue(name, out Info placeInfo))
            return placeInfo;
        return people.TryGetValue(name, out Info info) ? info : null;
    }

    // Greeting voices already loaded, by file name (so each file is only loaded once)
    static readonly Dictionary<string, AudioClip> greetingVoices = new Dictionary<string, AudioClip>();

    // The recorded "hello" of one person in a place (null if there is none: then only the text is shown)
    public static AudioClip GreetingVoice(string name, string place = null)
    {
        Info info = Get(name, place);
        if (info == null) return null;
        if (!greetingVoices.TryGetValue(info.voiceFile, out AudioClip clip))
        {
            clip = Voices.Load("Greetings/" + info.voiceFile);
            greetingVoices[info.voiceFile] = clip;
        }
        return clip;
    }
}
