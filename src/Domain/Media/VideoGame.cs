namespace SonderborgLibrary;

public class VideoGame : MediaItem, IPlayable, ICompletable
{
    private readonly string genre;
    private readonly string publisher;
    private readonly int releaseYear;
    private readonly List<string> supportedPlatforms;

    public VideoGame(int id, string title, string genre, string publisher,
                     int releaseYear, List<string> supportedPlatforms)
        : base(id, title)
    {
        this.genre = genre;
        this.publisher = publisher;
        this.releaseYear = releaseYear;
        this.supportedPlatforms = supportedPlatforms;
    }

    public bool IsCompleted { get; private set; }

    public override string GetDetails() =>
        $"[Video Game] {Title} (id {Id})\n" +
        $"  Genre: {genre}\n" +
        $"  Publisher: {publisher}\n" +
        $"  Release year: {releaseYear}\n" +
        $"  Platforms: {string.Join(", ", supportedPlatforms)}\n" +
        $"  Completed: {(IsCompleted ? "Yes" : "No")}\n" +
        $"  Rating: {GetAverageRating():0.0}";

    public void Play() => Console.WriteLine($"Launching '{Title}'...");

    public void Complete()
    {
        if (IsCompleted)
        {
            Console.WriteLine($"'{Title}' is already completed.");
            return;
        }

        IsCompleted = true;
        Console.WriteLine($"'{Title}' marked as completed.");
    }

    public override void Download() => Console.WriteLine($"Downloading game '{Title}'...");
}
