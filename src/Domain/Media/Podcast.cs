namespace SonderborgLibrary;

public class Podcast : MediaItem, IListenable, ICompletable
{
    private readonly int releaseYear;
    private readonly List<string> hosts;
    private readonly List<string> guests;
    private readonly int episodeNumber;
    private readonly string language;

    public Podcast(int id, string title, int releaseYear, List<string> hosts,
                   List<string> guests, int episodeNumber, string language)
        : base(id, title)
    {
        if (episodeNumber <= 0)
            throw new ArgumentOutOfRangeException(nameof(episodeNumber), "Episode number must be positive.");

        this.releaseYear = releaseYear;
        this.hosts = hosts;
        if (this.hosts.Count == 0)
            throw new ArgumentException("A podcast needs at least one host.", nameof(hosts));

        // The menu lets the user type "None" when there are no guests
        this.guests = guests
            .Where(g => !g.Equals("None", StringComparison.OrdinalIgnoreCase))
            .ToList();
        this.episodeNumber = episodeNumber;
        this.language = language;
    }

    public bool IsCompleted { get; private set; }

    public override string GetDetails() =>
        $"[Podcast] {Title} – episode {episodeNumber} (id {Id})\n" +
        $"  Release year: {releaseYear}\n" +
        $"  Hosts: {string.Join(", ", hosts)}\n" +
        $"  Guests: {string.Join(", ", guests)}\n" +
        $"  Language: {language}\n" +
        $"  Completed: {(IsCompleted ? "Yes" : "No")}\n" +
        $"  Rating: {GetAverageRating():0.0}";

    public void Listen() => Console.WriteLine($"Now listening to '{Title}', episode {episodeNumber}...");

    public void Complete()
    {
        if (IsCompleted)
        {
            Console.WriteLine($"Episode {episodeNumber} of '{Title}' is already completed.");
            return;
        }

        IsCompleted = true;
        Console.WriteLine($"Episode {episodeNumber} of '{Title}' marked as completed.");
    }

    public override void Download() => Console.WriteLine($"Downloading podcast '{Title}', episode {episodeNumber}...");
}
