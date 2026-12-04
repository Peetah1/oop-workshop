namespace SonderborgLibrary;

public class Borrower : User
{
    private readonly Library library;

    public Borrower(int id, string name, int age, string socialSecurityNumber, Library library)
        : base(id, name, age, socialSecurityNumber)
    {
        this.library = library ?? throw new ArgumentNullException(nameof(library));
    }

    public override Role Role => Role.Borrower;

    public Loan Borrow(MediaItem item)
    {
        var loan = new Loan(this, item);
        library.RegisterLoan(loan);
        return loan;
    }

    // FR-09: a rating is only allowed for items the borrower has borrowed.
    public void Rate(MediaItem item, int score)
    {
        if (item == null)
            throw new ArgumentNullException(nameof(item));
        if (!HasBorrowed(item))
            throw new InvalidOperationException("You can only rate items you have borrowed.");

        item.AddRating(new Rating(this, score));
    }

    public bool HasBorrowed(MediaItem item) => library.HasBorrowed(this, item);
}
