namespace SonderborgLibrary.Tests;

/// <summary>
/// Unit tests for the media classes: MediaItem (tested through EBook, since it is abstract)
/// and the validation specific to some of the media types.
/// </summary>
public class MediaTests
{
    // ---- Id: partitions are id <= 0 (invalid) and id >= 1 (valid) ----

    [Theory]
    [InlineData(0)]    // boundary: just below valid
    [InlineData(-1)]
    public void Constructor_IdNotPositive_Throws(int id)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => TestData.EBook(id: id));
    }

    [Fact]
    public void Constructor_IdOne_IsAccepted()   // boundary: smallest valid id
    {
        Assert.Equal(1, TestData.EBook(id: 1).Id);
    }

    // ---- Title: partitions are null/empty/whitespace (invalid) and text (valid) ----

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_TitleEmpty_Throws(string? title)
    {
        Assert.Throws<ArgumentException>(() => TestData.EBook(title: title!));
    }

    [Fact]
    public void Constructor_TitleWithSpaces_IsTrimmed()
    {
        Assert.Equal("Dune", TestData.EBook(title: "  Dune  ").Title);
    }

    // ---- Ratings: partitions are no ratings and several ratings ----

    [Fact]
    public void GetAverageRating_NoRatings_ReturnsZero()
    {
        Assert.Equal(0, TestData.EBook().GetAverageRating());
    }

    [Fact]
    public void GetAverageRating_TwoRatings_ReturnsAverage()
    {
        var book = TestData.EBook();
        var library = new Library();
        library.AddItem(book);
        var borrower = new Borrower(100, "Tala", 20, "010190-1234", library);
        borrower.Borrow(book);

        borrower.Rate(book, 5);
        borrower.Rate(book, 4);

        Assert.Equal(4.5, book.GetAverageRating());
    }

    [Fact]
    public void Rate_WithoutBorrowing_Throws()   // spec: only borrowers who borrowed may rate
    {
        var book = TestData.EBook();
        var library = new Library();
        library.AddItem(book);
        var borrower = new Borrower(100, "Tala", 20, "010190-1234", library);

        Assert.Throws<InvalidOperationException>(() => borrower.Rate(book, 5));
    }

    // ---- Media-specific validation ----

    [Theory]
    [InlineData(0)]    // boundary
    [InlineData(-10)]
    public void EBook_PagesNotPositive_Throws(int pages)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => TestData.EBook(pages: pages));
    }

    [Fact]
    public void Song_ZeroDuration_Throws()   // boundary
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => TestData.Song(TimeSpan.Zero));
    }

    [Fact]
    public void Image_DateInFuture_Throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => TestData.Image(DateTime.Now.AddDays(1)));
    }

    // ---- ICompletable ----

    [Fact]
    public void Podcast_Complete_CalledTwice_StaysCompleted()
    {
        var podcast = TestData.Podcast();
        Assert.False(podcast.IsCompleted);

        podcast.Complete();
        podcast.Complete();   // second call should not throw

        Assert.True(podcast.IsCompleted);
    }
}
