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

        // Carnival Capers
        { "Mr. Singh", new Info { role = "Owner of the carnival", voiceFile = "singh",
            about = "Big-hearted and always busy. He runs every ride and wants every child to have fun.",
            greeting = "Welcome, welcome! I am Mr. Singh. Enjoy the rides!" } },
        { "Bubbles", new Info { role = "The carnival clown", voiceFile = "bubbles",
            about = "Red nose, giant shoes and a hundred silly jokes. He makes balloon animals for everyone.",
            greeting = "Honk honk! I'm Bubbles the Clown! Want a balloon dog?" } },
        { "Auntie Rosa", new Info { role = "Candy floss and popcorn seller", voiceFile = "rosa",
            about = "Always smiling and chatting. She knows everything that happens at the fair.",
            greeting = "Hello, darling! I'm Auntie Rosa. Candy floss or popcorn?" } },

        // Beach Holiday Mysteries
        { "Kiran", new Info { role = "The beach lifeguard", voiceFile = "kiran",
            about = "Sporty, quick and always watching the water. She keeps every swimmer safe.",
            greeting = "Hi! I'm Kiran, the lifeguard. Always swim between the flags!" } },
        { "Uncle Joe", new Info { role = "The ice-cream man", voiceFile = "joe",
            about = "Round, jolly and always laughing. His van sells the best ice cream on the beach.",
            greeting = "Hello, hello! I'm Uncle Joe. Who wants a strawberry cone?" } },
        { "Captain Pinto", new Info { role = "The old fisherman", voiceFile = "pinto",
            about = "He has fished this sea for fifty years - and he tells the tallest tales you've ever heard!",
            greeting = "Ahoy there! I'm Captain Pinto. Did I ever tell you about the giant whale?" } },

        // Railway Station Riddles
        { "Mr. Bose", new Info { role = "The station master", voiceFile = "bose",
            about = "Smart, proud and always on time. His whistle and his green flag tell every train when to go.",
            greeting = "Good morning! I am Mr. Bose, the station master. Trains leave on time at MY station!" } },
        { "Lata", new Info { role = "Runs the chai stall", voiceFile = "lata",
            about = "Warm, chatty and quick. Her chai and her hot samosas are the best in town.",
            greeting = "Namaste! I'm Lata. One hot chai coming up!" } },
        { "Mr. Fernandes", new Info { role = "The engine driver", voiceFile = "fernandes",
            about = "Jolly and covered in soot. He loves his old steam engine, Little Star, like a pet.",
            greeting = "Hello there! I'm Mr. Fernandes. I drive Little Star, the finest steam engine in the land!" } },

        // Space Station Secrets
        { "Commander Asha", new Info { role = "Commander of Star Base Seven", voiceFile = "asha",
            about = "Calm, kind and in charge of everything on the station. She has walked in space twenty times!",
            greeting = "Welcome aboard Star Base Seven! I'm Commander Asha." } },
        { "Dr. Osei", new Info { role = "The station scientist", voiceFile = "osei",
            about = "Curious about absolutely everything. He grows tomatoes in space and studies real moon rocks.",
            greeting = "Hello! I'm Dr. Osei, the scientist. Did you know a day on Venus is longer than its year?" } },
        { "Chef Marco", new Info { role = "The space cook", voiceFile = "marco",
            about = "Loud, cheerful and very proud of his space food. His space pizza is famous across the galaxy!",
            greeting = "Ciao! I'm Chef Marco. Who's hungry for space pizza?" } },

        // Zoo Day Mysteries
        { "Keeper Tara", new Info { role = "The zookeeper", voiceFile = "tara",
            about = "Cheerful, brave and kind. She feeds every animal in the zoo and knows them all by name.",
            greeting = "Hello! I'm Keeper Tara. Have you said hello to the penguins yet?" } },
        { "Mr. Gupta", new Info { role = "Runs the gift shop", voiceFile = "gupta",
            about = "Chatty and jolly. His little shop is full of cuddly toys, hats and zoo T-shirts.",
            greeting = "Namaste! I'm Mr. Gupta. Would you like a cuddly penguin?" } },
        { "Leo", new Info { role = "The zoo guide", voiceFile = "leo",
            about = "Young, friendly and full of animal facts. He gives the zoo tours every day.",
            greeting = "Hi! I'm Leo, your zoo guide. Did you know a giraffe's tongue is purple?" } },

        // Museum Mysteries
        { "Mr. Das", new Info { role = "The museum guard", voiceFile = "das",
            about = "Careful and kind, and a little sleepy after lunch. He knows every corner of the museum.",
            greeting = "Hello! I'm Mr. Das, the museum guard. Please don't touch the dinosaur!" } },
        { "Dr. Iyer", new Info { role = "The curator", voiceFile = "iyer",
            about = "Clever and calm. She looks after every treasure in the museum and knows all their stories.",
            greeting = "Hello! I'm Dr. Iyer. I look after every treasure in this museum." } },
        { "Nina", new Info { role = "The museum guide", voiceFile = "nina",
            about = "Young, bubbly and full of fun facts. She loves dinosaurs most of all.",
            greeting = "Hi! I'm Nina, your museum guide. Did you know Rexy had 60 teeth?" } },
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
        { "carnival", new Dictionary<string, Info>
            {
                { "Mom", new Info { role = "Rohan and Meera's mom", voiceFile = "mom_carnival",
                    about = "She planned the family's night at the carnival - and she keeps everyone together!",
                    greeting = "Stay together, everyone! Hello, I'm Mom. Who wants popcorn?" } },
            }
        },
        { "space station", new Dictionary<string, Info>
            {
                { "Mom", new Info { role = "Rohan and Meera's mom", voiceFile = "mom_space",
                    about = "She has always dreamed of seeing the Earth from space - and she's brought the camera!",
                    greeting = "Hello, I'm Mom! Look, everyone - you can see our house from here! Well, nearly." } },
            }
        },
        { "museum", new Dictionary<string, Info>
            {
                { "Mom", new Info { role = "Rohan and Meera's mom", voiceFile = "mom_museum",
                    about = "She planned the family's day at the museum, and she wants to see everything!",
                    greeting = "Hello, I'm Mom! Let's go and see the mummy first!" } },
            }
        },
        { "zoo", new Dictionary<string, Info>
            {
                { "Mom", new Info { role = "Rohan and Meera's mom", voiceFile = "mom_zoo",
                    about = "She planned the family's day at the zoo - with sun hats, snacks and her camera!",
                    greeting = "Hello, I'm Mom! Who wants to see the elephants first?" } },
            }
        },
        { "railway station", new Dictionary<string, Info>
            {
                { "Mom", new Info { role = "Rohan and Meera's mom", voiceFile = "mom_railway",
                    about = "She has the tickets, the snacks and the timetable - and she does NOT want to miss the train!",
                    greeting = "Hello, I'm Mom! Has everyone got their tickets?" } },
            }
        },
        { "beach", new Dictionary<string, Info>
            {
                { "Mom", new Info { role = "Rohan and Meera's mom", voiceFile = "mom_beach",
                    about = "She packed the picnic for the whole family - sandwiches, fruit and LOTS of sun cream!",
                    greeting = "Sun cream, everyone! Hello, I'm Mom. Who wants a sandwich?" } },
                { "Meera", new Info { role = "Rohan's sister", voiceFile = "meera_beach",
                    about = "Kind and clever. Today she's building the best sandcastle on the beach - and playing pirates!",
                    greeting = "Hello! I'm Meera. Want to see my sandcastle?" } },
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
