namespace SonderborgLibrary;

public class Song : MediaItem, IPlayable
{
    private readonly string composer;
    private readonly string singer;
    private readonly string genre;
    private readonly string fileType;
    private readonly TimeSpan duration;
    private readonly string language;

    public Song(int id, string title, string composer, string singer, string genre,
                string fileType, TimeSpan duration, string language)
        : base(id, title)
    {
        if (duration <= TimeSpan.Zero)
            throw new ArgumentOutOfRangeException(nameof(duration), "Duration must be positive.");

        this.composer = composer;
        this.singer = singer;
        this.genre = genre;
        this.fileType = fileType.ToUpper();
        this.duration = duration;
        this.language = language;
    }

    public override string GetDetails() =>
        $"[Song] {Title} (id {Id})\n" +
        $"  Singer: {singer}\n" +
        $"  Composer: {composer}\n" +
        $"  Genre: {genre}\n" +
        $"  File type: {fileType}\n" +
        $"  Duration: {(int)duration.TotalMinutes}:{duration.Seconds:00}\n" +
        $"  Language: {language}\n" +
        $"  Rating: {GetAverageRating():0.0}";

    public void Play() => Console.WriteLine($"Now playing '{Title}' by {singer}...");

    public override void Download() => Console.WriteLine($"Downloading song '{Title}' ({fileType})...");
}
