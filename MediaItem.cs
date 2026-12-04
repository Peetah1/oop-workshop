namespace SonderborgLibrary;

// Base class from diagram 4.1 – included because Library, Loan and Rating depend on it.
public abstract class MediaItem
{
    private readonly int id;
    private readonly string title;
    private readonly List<Rating> ratings = new();

    protected MediaItem(int id, string title)
    {
        if (id <= 0)
            throw new ArgumentOutOfRangeException(nameof(id), "Id must be positive.");
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Title cannot be empty.", nameof(title));

        this.id = id;
        this.title = title.Trim();
    }

    public int Id => id;
    public string Title => title;

    public void AddRating(Rating rating)
    {
        ratings.Add(rating ?? throw new ArgumentNullException(nameof(rating)));
    }

    public double GetAverageRating() => ratings.Count == 0 ? 0 : ratings.Average(r => r.Score);

    public abstract string GetDetails();
}
