namespace SonderborgLibrary;

public class Loan
{
    private readonly Borrower borrower;
    private readonly MediaItem item;
    private readonly DateTime loanDate;

    public Loan(Borrower borrower, MediaItem item)
    {
        this.borrower = borrower ?? throw new ArgumentNullException(nameof(borrower));
        this.item = item ?? throw new ArgumentNullException(nameof(item));
        loanDate = DateTime.Now;
    }

    public Borrower Borrower => borrower;
    public MediaItem Item => item;
    public DateTime LoanDate => loanDate;
}
