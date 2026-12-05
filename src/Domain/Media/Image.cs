namespace SonderborgLibrary;

public class Image : MediaItem, IDisplayable
{
    private readonly string resolution;
    private readonly string fileFormat;
    private readonly double fileSizeMB;
    private readonly DateTime dateTaken;

    public Image(int id, string title, string resolution, string fileFormat,
                 double fileSizeMB, DateTime dateTaken)
        : base(id, title)
    {
        if (fileSizeMB <= 0)
            throw new ArgumentOutOfRangeException(nameof(fileSizeMB), "File size must be positive.");
        if (dateTaken > DateTime.Now)
            throw new ArgumentOutOfRangeException(nameof(dateTaken), "Date taken cannot be in the future.");

        this.resolution = resolution;
        this.fileFormat = fileFormat.ToUpper();
        this.fileSizeMB = fileSizeMB;
        this.dateTaken = dateTaken;
    }

    public override string GetDetails() =>
        $"[Image] {Title} (id {Id})\n" +
        $"  Resolution: {resolution}\n" +
        $"  File format: {fileFormat}\n" +
        $"  File size: {fileSizeMB:0.##} MB\n" +
        $"  Date taken: {dateTaken:yyyy-MM-dd}\n" +
        $"  Rating: {GetAverageRating():0.0}";

    public void Display() => Console.WriteLine($"Displaying '{Title}' ({resolution}, {fileFormat})...");

    public override void Download() => Console.WriteLine($"Downloading image '{Title}' ({fileSizeMB:0.##} MB)...");
}
