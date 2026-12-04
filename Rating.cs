namespace SonderborgLibrary;

public class Rating
{
    public const int MinScore = 1;
    public const int MaxScore = 5;

    private readonly Borrower borrower;
    private readonly int score;
    private readonly DateTime date;

    public Rating(Borrower borrower, int score)
    {
        if (score < MinScore || score > MaxScore)
            throw new ArgumentOutOfRangeException(nameof(score), $"Score must be between {MinScore} and {MaxScore}.");

        this.borrower = borrower ?? throw new ArgumentNullException(nameof(borrower));
        this.score = score;
        date = DateTime.Now;
    }

    public Borrower Borrower => borrower;
    public int Score => score;
    public DateTime Date => date;
}
