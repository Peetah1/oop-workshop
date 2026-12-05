namespace SonderborgLibrary.Tests;

/// <summary>
/// Creates valid objects so each test only changes the one value it is testing.
/// </summary>
internal static class TestData
{
    public static EBook EBook(int id = 1, string title = "Dune", int pages = 412) =>
        new(id, title, "Frank Herbert", "English", pages, 1965, "978-0441013593");

    public static Song Song(TimeSpan duration) =>
        new(2, "Bohemian Rhapsody", "Freddie Mercury", "Queen", "Rock", "mp3", duration, "English");

    public static Podcast Podcast() =>
        new(3, "Tech Talk", 2024, new List<string> { "Anna" }, new List<string> { "Bo" }, 1, "Danish");

    public static Image Image(DateTime dateTaken) =>
        new(4, "Sunset", "1920x1080", "jpg", 2.5, dateTaken);
}
