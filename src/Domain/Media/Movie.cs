namespace SonderborgLibrary;

public class Movie : MediaItem, IWatchable
{
    private readonly string director;
    private readonly List<string> genres;
    private readonly int releaseYear;
    private readonly string language;
    private readonly TimeSpan duration;

    public Movie(int id, string title, string director, List<string> genres,
                 int releaseYear, string language, TimeSpan duration)
        : base(id, title)
    {
        if (duration <= TimeSpan.Zero)
            throw new ArgumentOutOfRangeException(nameof(duration), "Duration must be positive.");

        this.director = director;
        this.genres = genres;
        this.releaseYear = releaseYear;
        this.language = language;
        this.duration = duration;
    }

    public override string GetDetails() =>
        $"[Movie] {Title} (id {Id})\n" +
        $"  Director: {director}\n" +
        $"  Genres: {string.Join(", ", genres)}\n" +
        $"  Release year: {releaseYear}\n" +
        $"  Language: {language}\n" +
        $"  Duration: {(int)duration.TotalHours}h {duration.Minutes}m\n" +
        $"  Rating: {GetAverageRating():0.0}";

    public void Watch() => Console.WriteLine($"Now watching '{Title}', directed by {director}...");

    public override void Download() => Console.WriteLine($"Downloading movie '{Title}'...");
}
