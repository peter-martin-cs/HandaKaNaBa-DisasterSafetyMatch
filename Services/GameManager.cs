using DisasterSafetyMatch.Models;

namespace DisasterSafetyMatch.Services;

public sealed class GameManager
{
    public Board Board { get; } = new();
    public Player Player { get; } = new();
    public Card? FirstCard { get; private set; }
    public Card? SecondCard { get; private set; }

    public void StartNewGame()
    {
        Player.Reset();
        Board.CreateNewBoard();
        ClearSelection();
    }

    public MatchResult SelectCard(Card card)
    {
        if (card.IsMatched)
        {
            return MatchResult.AlreadyMatched;
        }

        if (FirstCard is null)
        {
            FirstCard = card;
            return MatchResult.AlreadyMatched;
        }

        SecondCard = card;
        bool isCorrect = FirstCard.BelongsWith(SecondCard);

        if (isCorrect)
        {
            FirstCard.MarkMatched();
            SecondCard.MarkMatched();
            Board.RegisterMatch();
            Player.CorrectMatch();
        }
        else
        {
            Player.WrongMatch();
        }

        return isCorrect ? MatchResult.Correct : MatchResult.Wrong;
    }

    public void ClearSelection()
    {
        FirstCard = null;
        SecondCard = null;
    }

    public bool HasWon => Board.MatchedPairs == Board.TotalPairs;
    public bool HasLost => Player.Hearts <= 0;
}
