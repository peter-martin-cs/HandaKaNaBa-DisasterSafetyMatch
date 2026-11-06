namespace DisasterSafetyMatch.Models;

public sealed class SafetyActionCard : Card
{
    public SafetyActionCard(string title, string description, string pairId)
        : base(title, description, pairId) { }

    public override string GetCardType() => "SAFETY ACTION";
}
