namespace DisasterSafetyMatch.Models;

public sealed class Player
{
    public const int StartingHearts = 3;

    public int Hearts { get; private set; } = StartingHearts;
    public int Score { get; private set; }
    public int Combo { get; private set; }
    public int BestCombo { get; private set; }

    public void CorrectMatch()
    {
        Combo++;
        BestCombo = Math.Max(BestCombo, Combo);
        Score += 100 + (Combo * 25);
    }

    public void WrongMatch()
    {
        Hearts--;
        Combo = 0;
    }

    public void Reset()
    {
        Hearts = StartingHearts;
        Score = 0;
        Combo = 0;
        BestCombo = 0;
    }
}
