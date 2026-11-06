namespace DisasterSafetyMatch.Models;

public sealed class DisasterCard : Card
{
    public DisasterCard(string title, string description, string pairId)
        : base(title, description, pairId) { }

    public override string GetCardType() => "DISASTER";
}
