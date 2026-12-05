namespace SonderborgLibrary;

public class EBook : MediaItem, IReadable
{
    private readonly string author;
    private readonly string language;
    private readonly int numberOfPages;
    private readonly int yearOfPublication;
    private readonly string isbn;

    public EBook(int id, string title, string author, string language,
                 int numberOfPages, int yearOfPublication, string isbn)
        : base(id, title)
    {
        if (numberOfPages <= 0)
            throw new ArgumentOutOfRangeException(nameof(numberOfPages), "Number of pages must be positive.");

        this.author = author;
        this.language = language;
        this.numberOfPages = numberOfPages;
        this.yearOfPublication = yearOfPublication;
        this.isbn = isbn;
    }

    public override string GetDetails() =>
        $"[E-Book] {Title} (id {Id})\n" +
        $"  Author: {author}\n" +
        $"  Language: {language}\n" +
        $"  Pages: {numberOfPages}\n" +
        $"  Year of publication: {yearOfPublication}\n" +
        $"  ISBN: {isbn}\n" +
        $"  Rating: {GetAverageRating():0.0}";

    public void Read() => Console.WriteLine($"Opening '{Title}' by {author} for reading...");

    public override void Download() => Console.WriteLine($"Downloading e-book '{Title}' ({numberOfPages} pages)...");
}
