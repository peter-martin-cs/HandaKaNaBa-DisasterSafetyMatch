namespace DisasterSafetyMatch.Models;

public abstract class Card
{
    protected Card(string title, string description, string pairId)
    {
        Title = title;
        Description = description;
        PairId = pairId;
    }

    public string Title { get; }
    public string Description { get; }
    public string PairId { get; }
    public bool IsMatched { get; private set; }

    public void MarkMatched() => IsMatched = true;

    public abstract string GetCardType();

    public bool BelongsWith(Card other) =>
        PairId == other.PairId && GetCardType() != other.GetCardType();
}
