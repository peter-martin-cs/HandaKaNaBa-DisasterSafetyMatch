namespace DisasterSafetyMatch.Models;

public sealed class Board
{
    private readonly Random random = new();

    public List<Card> Cards { get; } = new();
    public int MatchedPairs { get; private set; }
    public int TotalPairs => Cards.Count / 2;

    public void CreateNewBoard()
    {
        Cards.Clear();
        MatchedPairs = 0;

        AddPair("flood",
            "FLOOD",
            "Heavy rain raises water levels.",
            "MOVE TO HIGHER GROUND",
            "Go uphill and avoid moving flood water.");
        AddPair("earthquake",
            "EARTHQUAKE",
            "The ground is shaking.",
            "DROP, COVER, HOLD",
            "Protect your head under sturdy furniture.");
        AddPair("fire",
            "FIRE",
            "Smoke and flames are spreading.",
            "STOP, DROP, ROLL",
            "Do not run; cover flames and call for help.");
        AddPair("typhoon",
            "TYPHOON",
            "Strong winds and rain are arriving.",
            "STAY INDOORS",
            "Stay away from windows and prepare supplies.");
        AddPair("landslide",
            "LANDSLIDE",
            "Soil and rocks are moving downhill.",
            "LEAVE THE SLOPE",
            "Move away from steep areas immediately.");
        AddPair("tsunami",
            "TSUNAMI",
            "A powerful wave may reach the coast.",
            "GO INLAND",
            "Travel to higher ground away from the shore.");
        AddPair("lightning",
            "LIGHTNING",
            "Thunderstorms are overhead.",
            "AVOID OPEN AREAS",
            "Go inside and avoid isolated tall objects.");
        AddPair("heat",
            "EXTREME HEAT",
            "The temperature is dangerously high.",
            "DRINK WATER",
            "Hydrate and rest in a cool place.");

        Cards.Sort((_, _) => random.Next(-1, 2));
    }

    public void RegisterMatch()
    {
        MatchedPairs++;
    }

    private void AddPair(
        string pairId,
        string disasterTitle,
        string disasterDescription,
        string actionTitle,
        string actionDescription)
    {
        Cards.Add(new DisasterCard(disasterTitle, disasterDescription, pairId));
        Cards.Add(new SafetyActionCard(actionTitle, actionDescription, pairId));
    }
}
