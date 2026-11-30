using UnityEngine;

// Party puzzle 3 (easy): the music stopped in the middle of musical chairs!
// Dad unplugged the speaker to charge his phone (it was beeping with a low battery).
// Three clues: the speaker's plug pulled out, Dad's phone charging in that socket, and his car keys beside it.
public class MusicStoppedPuzzle : PartyPuzzle
{
    protected override string VoiceFolder => "MusicStopped/";

    public override string Title => "The Music Stopped!";

    public override string Story =>
        "Everyone was playing musical chairs when the music suddenly stopped - right in the middle of the game! " +
        "Now nobody knows who won.\n\n" +
        "Who stopped the music? Find all 3 clues.";

    public override string Question => "Who stopped the music?";

    public override string Culprit => PartyPeople.Dad;

    public override string SolvedText =>
        "Correct! Dad's phone was beeping with a low battery, so he pulled out the speaker's plug to charge it - " +
        "without noticing the music stopped. Oops, Dad!";

    // A wrong answer explains why that person did not do it
    public override string WrongTextFor(string suspectName)
    {
        switch (suspectName)
        {
            case PartyPeople.Rohan: return "Not Rohan! He was winning the game - why would he stop the music?";
            case PartyPeople.Aarav: return "Not Aarav! The phone in the socket isn't his, and he was busy dancing.";
            case PartyPeople.Meera: return "Not Meera! She heard the phone beeping - she is a helpful witness.";
            default: return WrongText;
        }
    }

    public override CastSpot[] Cast => new[]
    {
        new CastSpot(PartyPeople.Dad, DiningByArch),
        new CastSpot(PartyPeople.Rohan, BehindTheChairs),
        new CastSpot(PartyPeople.Aarav, ByTheTv),
        new CastSpot(PartyPeople.Meera, BySofa),
    };

    // Set up the party for this puzzle
    public override void Build(PuzzleScene scene)
    {
        // What each person says (in PartyPuzzles/Resources/MusicStopped)
        Say(Person(scene, PartyPeople.Dad), "dad", "The music stopped? Strange. I've just been taking photos of everyone!");
        Say(Person(scene, PartyPeople.Rohan), "rohan", "I was winning musical chairs! Then the music just... stopped.");
        Say(Person(scene, PartyPeople.Aarav), "aarav", "I didn't touch the speaker. I was dancing!");
        Say(Person(scene, PartyPeople.Meera), "meera", "Somebody's phone was beeping really loudly before the music stopped.");

        // The 3 clues (the Hints panel lists them in this order)
        BuildUnpluggedClue();
        BuildPhoneClue();
        BuildCarKeysClue();
    }

    // Clue 1: the speaker's plug, pulled out of the wall and lying on the floor
    static void BuildUnpluggedClue()
    {
        PartyBuilder.SpeakerCable.gameObject.SetActive(false);
        Vector3 plug = new Vector3(-0.95f, F + 0.02f, 8.35f);
        Transform clue = ClueBuilder.MakeClueArea("Clue - Unplugged Speaker", null, plug, new Vector3(0.35f, 0.2f, 0.35f), new Vector3(0f, 0.05f, 0f));
        Transform cable = new GameObject("Loose Speaker Cable").transform; // (in room positions, so it lies on the floor)
        PartyBuilder.Cable(cable, PartyBuilder.SpeakerSpot + new Vector3(0.12f, 0.1f, 0.05f), plug);
        Shapes.Part(PrimitiveType.Cube, "Plug", new Vector3(0f, 0f, 0f), new Vector3(0.04f, 0.04f, 0.05f), Color.white, new Vector3(0f, 40f, 0f), clue, false, 0.5f);
        for (int pin = -1; pin <= 1; pin += 2)
            Shapes.Part(PrimitiveType.Cube, "Plug Pin", new Vector3(pin * 0.01f, 0f, 0.035f), new Vector3(0.005f, 0.012f, 0.02f), new Color(0.85f, 0.7f, 0.3f), new Vector3(0f, 40f, 0f), clue, false, 0.9f);

        ClueBuilder.AddClue(clue.gameObject,
            "The music speaker's plug has been pulled out of the wall socket. It's lying on the floor!",
            "Why would the music stop? Follow the speaker's cable.");
    }

    // Clue 2: Dad's phone, charging from the socket where the speaker was plugged in
    static void BuildPhoneClue()
    {
        Vector3 socket = PartyBuilder.SocketSpot;
        Vector3 phoneSpot = new Vector3(socket.x + 0.15f, F + 0.005f, socket.z - 0.35f);
        Transform clue = ClueBuilder.MakeClueArea("Clue - Charging Phone", null, phoneSpot, new Vector3(0.35f, 0.25f, 0.35f), new Vector3(0f, 0.08f, 0f));

        // The charger in the socket and its cable down to the phone on the floor
        Transform charger = new GameObject("Phone Charger").transform; // (in room positions)
        Shapes.Part(PrimitiveType.Cube, "Charger Plug", socket + new Vector3(0f, 0f, -0.035f), new Vector3(0.045f, 0.05f, 0.05f), Color.white, charger, false, 0.5f);
        PartyBuilder.Cable(charger, socket + new Vector3(0f, -0.03f, -0.06f), phoneSpot + new Vector3(0f, 0.005f, 0.07f));

        // The phone, face up, with its screen lit: "Dad's phone - charging"
        Shapes.Part(PrimitiveType.Cube, "Phone", new Vector3(0f, 0.005f, 0f), new Vector3(0.075f, 0.01f, 0.15f), new Color(0.1f, 0.1f, 0.12f), clue, false, 0.8f);
        GameObject screen = Shapes.Part(PrimitiveType.Cube, "Phone Screen", new Vector3(0f, 0.0105f, 0f), new Vector3(0.065f, 0.001f, 0.13f), new Color(0.25f, 0.45f, 0.75f), clue, false, 0.9f);
        Shapes.Glow(screen, new Color(0.12f, 0.2f, 0.35f));
        Transform words = SchoolProps.FlatOn(clue, "Phone Words", new Vector3(0f, 0.012f, 0f), 0f); // readable from the room
        SchoolProps.Write(words, "DAD\n\nCharging\n5%", Vector2.zero, 0.012f, Color.white);

        ClueBuilder.AddClue(clue.gameObject,
            "A phone is charging from the wall socket - the same socket the speaker was using! Its screen says \"DAD - Charging - 5%\".",
            "What is plugged into the socket now?");
    }

    // Clue 3: Dad's car keys, with his "No. 1 DAD" keyring, on the TV unit right next to the socket
    static void BuildCarKeysClue()
    {
        Vector3 spot = new Vector3(-1.75f, F + 0.54f, 8.6f);
        Transform clue = ClueBuilder.MakeClueArea("Clue - Car Keys", null, spot, new Vector3(0.25f, 0.12f, 0.25f), new Vector3(0f, 0.03f, 0f));
        Shapes.Part(PrimitiveType.Cylinder, "Key Ring", new Vector3(0f, 0.004f, 0f), new Vector3(0.045f, 0.002f, 0.045f), new Color(0.8f, 0.8f, 0.85f), clue, false, 0.9f);
        for (int i = 0; i < 2; i++)
            Shapes.Part(PrimitiveType.Cube, "Car Key", new Vector3(0.04f + i * 0.01f, 0.005f, -0.02f + i * 0.03f), new Vector3(0.06f, 0.006f, 0.02f), new Color(0.15f, 0.15f, 0.15f), new Vector3(0f, 20f - i * 35f, 0f), clue, false, 0.7f);
        Shapes.Part(PrimitiveType.Cylinder, "Keyring Badge", new Vector3(-0.045f, 0.005f, 0.01f), new Vector3(0.055f, 0.004f, 0.055f), new Color(0.85f, 0.15f, 0.2f), clue, false, 0.6f);
        Transform words = SchoolProps.FlatOn(clue, "Keyring Words", new Vector3(-0.045f, 0.008f, 0.01f), 0f);
        SchoolProps.Write(words, "No.1\nDAD", Vector2.zero, 0.011f, Color.white);

        ClueBuilder.AddClue(clue.gameObject,
            "Car keys with a \"No. 1 DAD\" keyring are lying on the TV unit, right next to the socket. Someone put them down while plugging something in!",
            "Who left their keys near the socket?");
    }
}
