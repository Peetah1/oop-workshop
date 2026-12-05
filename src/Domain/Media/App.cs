namespace SonderborgLibrary;

public class App : MediaItem, IExecutable
{
    private readonly string version;
    private readonly string publisher;
    private readonly List<string> supportedPlatforms;
    private readonly double fileSizeMB;

    public App(int id, string title, string version, string publisher,
               List<string> supportedPlatforms, double fileSizeMB)
        : base(id, title)
    {
        if (fileSizeMB <= 0)
            throw new ArgumentOutOfRangeException(nameof(fileSizeMB), "File size must be positive.");

        this.version = version;
        this.publisher = publisher;
        this.supportedPlatforms = supportedPlatforms;
        this.fileSizeMB = fileSizeMB;
    }

    public override string GetDetails() =>
        $"[App] {Title} (id {Id})\n" +
        $"  Version: {version}\n" +
        $"  Publisher: {publisher}\n" +
        $"  Platforms: {string.Join(", ", supportedPlatforms)}\n" +
        $"  File size: {fileSizeMB:0.##} MB\n" +
        $"  Rating: {GetAverageRating():0.0}";

    public void Execute() => Console.WriteLine($"Running '{Title}' v{version}...");

    public override void Download() => Console.WriteLine($"Downloading app '{Title}' ({fileSizeMB:0.##} MB)...");
}
